# RFC-002 — Empréstimo e Devolução de Livros

> **Registro histórico.** A fonte da verdade do sistema hoje é o código e os testes.
> Padrões globais (stack, camadas, `ProblemDetails`, nomenclatura, testes) vivem em [`AGENTS.md`](../../../AGENTS.md) — não repita aqui.
>
> 📌 **Esta RFC está `Aprovado` e ainda NÃO foi implementada.** Ela serve como exemplo de uma spec
> pronta para execução com IA (Fase 2 do SDD) e como exercício prático para membros da CPE Jr.

| Campo | Valor |
| --- | --- |
| **Status** | `Aprovado` |
| **Autor(es)** | @dev-cpe |
| **Revisor(es)** | @dev-lider |
| **Data** | 19/12/2026 |
| **Card** | #2 |
| **Depende de** | `RFC-001` |
| **Altera** | `RFC-001` (`DELETE /api/books/{id}` passa a bloquear exclusão de livro com empréstimo ativo) |

---

## 1. Objetivo
Permitir que o bibliotecário registre empréstimos e devoluções de exemplares do catálogo, controlando
automaticamente a disponibilidade (`AvailableCopies`) e os limites por leitor.

## 2. Escopo e Não-Objetivos
- **Dentro do escopo (IN):**
  - Registrar empréstimo de 1 exemplar de um livro para um leitor (`POST /api/books/{bookId}/loans`).
  - Registrar devolução de um empréstimo ativo (`POST /api/loans/{loanId}/return`).
  - Listar empréstimos com filtro opcional por status (`active` | `returned`) e por e-mail do leitor (`GET /api/loans`).
  - Impedir a exclusão de um livro que possua empréstimos ativos (`DELETE /api/books/{id}` → `409 Conflict`).
- **Fora do escopo (OUT / Não-Objetivos):**
  - Renovação de empréstimo e fila de reserva.
  - Cálculo de multa financeira por atraso.
  - Envio de e-mails ou lembretes de vencimento.

---

## 3. Requisitos

### Requisitos Funcionais (`RF`)
- **RF-01:** O sistema deve registrar um empréstimo vinculando `bookId` e `borrowerEmail`, definindo `BorrowedAtUtc` (agora em UTC) e `DueAtUtc` (`BorrowedAtUtc + 14 dias`).
- **RF-02:** O sistema deve registrar a devolução de um empréstimo pelo `loanId`, preenchendo `ReturnedAtUtc` (agora em UTC) e indicando se houve atraso (`IsOverdue`).
- **RF-03:** O sistema deve listar empréstimos ordenados do mais recente (`BorrowedAtUtc`) para o mais antigo, aceitando filtros opcionais `?status=active|returned` e `?borrowerEmail=...`.
- **RF-04:** O sistema deve impedir a exclusão (`DELETE /api/books/{id}`) de livros que tenham ao menos um empréstimo ativo.

### Regras de Negócio (`RN`)
- **RN-01:** Só é possível emprestar um livro se `AvailableCopies > 0`. Caso contrário, retornar `409 Conflict`.
- **RN-02:** Emprestar decrementa `AvailableCopies` do livro em `1`; devolver incrementa `AvailableCopies` em `1` (usando `Book.WithBorrowedCopy()` e `Book.WithReturnedCopy()`).
- **RN-03:** Um mesmo leitor (`borrowerEmail`, comparação case-insensitive) pode ter no máximo **3 empréstimos ativos simultâneos** e **não pode ter 2 empréstimos ativos do mesmo livro**. Violar qualquer um dos limites retorna `409 Conflict`.
- **RN-04:** `borrowerEmail` é obrigatório, normalizado em minúsculas e sem espaços nas pontas, devendo conter `@` com texto antes e depois (validação simples). Um empréstimo já devolvido não pode ser devolvido novamente (`409 Conflict`).
- **RN-05:** *(Altera a `RFC-001`)* Um livro com ao menos um empréstimo ativo (`ReturnedAtUtc == null`) não pode ser excluído (`409 Conflict`). Se todos os empréstimos anteriores do livro já foram devolvidos, a exclusão é permitida (`204 No Content`).

### Requisitos Não Funcionais (`RNF`)
- **RNF-01 (Concorrência):** A verificação de `AvailableCopies > 0`, dos limites do leitor (`RN-03`), o decremento de `AvailableCopies` e a criação do `Loan` devem ocorrer sob o mesmo mecanismo de sincronização (`lock`), impedindo que duas requisições simultâneas emprestem o último exemplar disponível.

### Casos de Borda
- Tentar emprestar um livro inexistente (`bookId` não encontrado) → `404 Not Found`.
- Tentar devolver um empréstimo inexistente (`loanId` não encontrado) → `404 Not Found`.
- Leitor com `"Maria@CPE.org"` e `"maria@cpe.org"` → devem ser tratados como o **mesmo leitor** na contagem de limites (`RN-03`).
- Leitor devolve 1 livro quando estava no limite de 3 ativos → passa a ter 2 ativos e pode pegar novo livro emprestado.
- Filtro `?status=invalido` em `GET /api/loans` → `400 Bad Request` em `ProblemDetails`.
- Livro teve 1 empréstimo no passado, já devolvido → `DELETE /api/books/{id}` deve funcionar (`204`).

---

## 4. Design Técnico

### Visão Geral e Arquivos
Seguindo as 4 camadas do `AGENTS.md`:
- **Domain:**
  - `[NEW] src/LibraryApi/Domain/Loan.cs` — Entidade `Loan` (`Create`, `MarkAsReturned`, `IsActive`, `IsOverdue(DateTime nowUtc)`).
- **Application:**
  - `[NEW] src/LibraryApi/Application/ILoanRepository.cs` — contrato de persistência de empréstimos.
  - `[NEW] src/LibraryApi/Application/LoanDtos.cs` — `CreateLoanRequest`, `LoanResponse`.
  - `[NEW] src/LibraryApi/Application/LoanService.cs` — orquestra empréstimo, devolução e listagem com sincronização (`RNF-01`).
  - `[MODIFY] src/LibraryApi/Application/BookService.cs` — injeta `ILoanRepository` para checar `RN-05` no `Delete`.
- **Infrastructure:**
  - `[NEW] src/LibraryApi/Infrastructure/InMemoryLoanRepository.cs` — armazenamento em memória thread-safe.
- **Endpoints & Setup:**
  - `[NEW] src/LibraryApi/Endpoints/LoanEndpoints.cs` — rotas de empréstimo e devolução.
  - `[MODIFY] src/LibraryApi/Program.cs` — registra `ILoanRepository`, `LoanService` e `app.MapLoanEndpoints()`.

### Modelo de Dados
```text
Loan (Entidade)
- Id: Guid
- BookId: Guid
- BorrowerEmail: string (normalizado: trim + lowercase)
- BorrowedAtUtc: DateTime
- DueAtUtc: DateTime (BorrowedAtUtc + 14 dias)
- ReturnedAtUtc: DateTime? (null enquanto ativo)
- IsActive => ReturnedAtUtc is null
```

### Contratos de API

- `POST /api/books/{bookId}/loans`
  - Entrada: `{ "borrowerEmail": "maria@cpe.org" }`
  - `201 Created` (header `Location: /api/loans/{id}`):
    `{ "id": "...", "bookId": "...", "borrowerEmail": "maria@cpe.org", "borrowedAtUtc": "...", "dueAtUtc": "...", "returnedAtUtc": null, "isActive": true, "isOverdue": false }`
  - Erros: `400` (e-mail inválido), `404` (livro não encontrado), `409` (sem exemplares, limite de 3 ativos ou livro duplicado para o mesmo leitor)

- `POST /api/loans/{loanId}/return`
  - Sem corpo obrigatório
  - `200 OK`: `LoanResponse` (com `returnedAtUtc` preenchido e `isActive: false`)
  - Erros: `404` (empréstimo não encontrado), `409` (empréstimo já devolvido)

- `GET /api/loans?status=active|returned&borrowerEmail=...`
  - `200 OK`: lista de `LoanResponse` (mais recentes primeiro)
  - Erros: `400` (`status` fora de `active`/`returned`)

- `DELETE /api/books/{id}` *(alterado da `RFC-001`)*
  - Passa a retornar `409 Conflict` se houver empréstimo ativo para o livro.

### Decisões Técnicas (`D`) e Alternativas
- **D-01:** Usar um único objeto de coordenação (ou `lock` compartilhado em um serviço singleton/repositório coordenador) para executar o empréstimo e a atualização de `Book.AvailableCopies` de forma atômica, atendendo `RNF-01`. *(Alternativa descartada: atualizar livro e empréstimo em locks separados, que abriria janela de corrida para o último exemplar.)*
- **D-02:** `Book.WithBorrowedCopy()` e `Book.WithReturnedCopy()` já existem em `Domain/Book.cs` (da `RFC-001`) e devem ser reutilizados em vez de manipular `AvailableCopies` fora da entidade.
- **D-03:** `IsOverdue` é calculado comparando `ReturnedAtUtc ?? DateTime.UtcNow` com `DueAtUtc`, sem precisar de job em background.

---

## 5. Plano de Tarefas (`T`)

| ID | Tarefa | Origem | Depende de | Concluída quando |
| --- | --- | --- | --- | --- |
| T-01 | Criar entidade `Loan` com validações de e-mail, prazo de 14 dias e `MarkAsReturned` | RF-01, RF-02, RN-04, D-03 | — | Testes unitários `CT-U01` a `CT-U05` passam |
| T-02 | Criar `ILoanRepository` e `InMemoryLoanRepository` | RF-01..RF-04, RNF-01 | T-01 | Repositório consulta ativos por livro e por leitor |
| T-03 | Criar `LoanDtos` e `LoanService` (empréstimo, devolução, listagem e lock atômico) | RF-01..RF-03, RN-01..RN-04, RNF-01, D-01, D-02 | T-02 | Regras `RN-01` a `RN-04` respeitadas |
| T-04 | Atualizar `BookService.Delete` para bloquear livro com empréstimo ativo | RF-04, RN-05 | T-02 | `CT-I08` e `CT-I09` passam |
| T-05 | Criar `LoanEndpoints` e registrar dependências em `Program.cs` | RF-01..RF-03 | T-03, T-04 | Testes de integração `CT-I01` a `CT-I12` passam |
| T-06 | Rodar `dotnet test`, verificar regressão da `RFC-001` e marcar RFC como `Implementado` | `AGENTS.md` | T-05 | Todos os testes (RFC-001 + RFC-002) verdes |

---

## 6. Notas de Implementação
- (Preencher ao finalizar a implementação.)
