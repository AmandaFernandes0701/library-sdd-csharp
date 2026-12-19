# RFC-001 — Catálogo de Livros (CRUD)

> **Registro histórico.** A fonte da verdade do sistema hoje é o código e os testes.
> Padrões globais (stack, camadas, `ProblemDetails`, nomenclatura, testes) vivem em [`AGENTS.md`](../../../AGENTS.md) — não repita aqui.

| Campo | Valor |
| --- | --- |
| **Status** | `Implementado` |
| **Autor(es)** | @dev-cpe |
| **Revisor(es)** | @dev-lider |
| **Data** | 19/12/2026 |
| **Card** | #1 |
| **Depende de** | — |
| **Altera** | — |

---

## 1. Objetivo
Permitir que o bibliotecário cadastre, consulte, atualize e remova livros do catálogo da Biblioteca
CPE, garantindo a integridade do ISBN e da quantidade de exemplares.

## 2. Escopo e Não-Objetivos
- **Dentro do escopo (IN):**
  - Cadastrar livro (`POST /api/books`).
  - Listar todos os livros ordenados do mais recente para o mais antigo (`GET /api/books`).
  - Consultar um livro por ID (`GET /api/books/{id}`).
  - Atualizar título, autor, ISBN e total de exemplares (`PUT /api/books/{id}`).
  - Remover livro do catálogo (`DELETE /api/books/{id}`).
  - Carga inicial de 5 livros de exemplo ao subir a API (fora do ambiente de testes).
- **Fora do escopo (OUT / Não-Objetivos):**
  - Empréstimos e devoluções (será tratado na `RFC-002`).
  - Busca por texto, filtros e paginação.
  - Persistência em banco externo (SQLite/PostgreSQL).

---

## 3. Requisitos

### Requisitos Funcionais (`RF`)
- **RF-01:** O sistema deve permitir cadastrar um livro informando `title`, `author`, `isbn` e `totalCopies`.
- **RF-02:** O sistema deve listar todos os livros cadastrados, ordenados do mais recente (`CreatedAtUtc`) para o mais antigo.
- **RF-03:** O sistema deve retornar os detalhes de um livro específico pelo seu `Id`.
- **RF-04:** O sistema deve permitir atualizar os dados de um livro existente.
- **RF-05:** O sistema deve permitir remover um livro existente pelo seu `Id`.

### Regras de Negócio (`RN`)
- **RN-01:** O ISBN deve ser único em todo o catálogo. Tentar cadastrar ou atualizar um livro com um ISBN já pertencente a outro livro deve retornar `409 Conflict`.
- **RN-02:** O ISBN deve conter exatamente **10 ou 13 dígitos numéricos**. Hífens e espaços são aceitos na entrada e removidos na normalização (ex.: `"978-0-13-235088-4"` → `"9780132350884"`).
- **RN-03:** `title` (1 a 150 caracteres) e `author` (1 a 100 caracteres) são obrigatórios (espaços nas pontas são removidos). `totalCopies` deve ser `>= 1`. Ao criar um livro, `availableCopies` inicia igual a `totalCopies`.
- **RN-04:** Ao atualizar `totalCopies`, o novo valor não pode ser menor que a quantidade de exemplares já emprestados (`TotalCopies - AvailableCopies`). Se for menor, retorna `409 Conflict`. Caso contrário, `AvailableCopies` é recalculado preservando a quantidade emprestada.

### Requisitos Não Funcionais (`RNF`)
- **RNF-01:** Erros de validação, não encontrado, conflito e erro interno seguem estritamente o contrato `ProblemDetails` do `AGENTS.md`, sem expor detalhes internos ou stack trace.
- **RNF-02:** O repositório em memória deve ser seguro contra acessos concorrentes básicos (`lock`), garantindo que a checagem de unicidade do ISBN e a gravação aconteçam de forma atômica.

### Casos de Borda
- ISBN informado com hífens igual a outro ISBN já cadastrado sem hífens (ex.: `"978-85-333-0227-3"` vs `"9788533302273"`) → deve ser detectado como duplicado (`409`).
- Atualizar um livro mantendo o **próprio** ISBN → permitido (`200`), não pode acusar conflito consigo mesmo.
- `title` ou `author` contendo apenas espaços em branco → recusado (`400`).
- `totalCopies` igual a `0` ou negativo → recusado (`400`).
- Corpo JSON malformado na requisição → recusado (`400` com `ProblemDetails`).

---

## 4. Design Técnico

### Visão Geral e Arquivos
Seguindo as 4 camadas definidas no `AGENTS.md`:
- **Domain:** `DomainException.cs`, `Isbn.cs` (Value Object), `Book.cs` (Entidade com invariantes).
- **Application:** `IBookRepository.cs`, `BookDtos.cs`, `BookService.cs`.
- **Infrastructure:** `InMemoryBookRepository.cs`, `BookSeed.cs`.
- **Endpoints:** `BookEndpoints.cs` (`/api/books`) + configuração global em `Program.cs`.

### Modelo de Dados
```text
Book (Entidade)
- Id: Guid
- Title: string (1..150, trim)
- Author: string (1..100, trim)
- Isbn: Isbn (Value Object — 10 ou 13 dígitos normalizados, único)
- TotalCopies: int (>= 1)
- AvailableCopies: int (0..TotalCopies)
- CreatedAtUtc: DateTime (UTC)
```

### Contratos de API

- `POST /api/books`
  - Entrada: `{ "title": "Clean Code", "author": "Robert C. Martin", "isbn": "978-0-13-235088-4", "totalCopies": 3 }`
  - `201 Created` (header `Location: /api/books/{id}`):
    `{ "id": "...", "title": "Clean Code", "author": "Robert C. Martin", "isbn": "9780132350884", "totalCopies": 3, "availableCopies": 3, "createdAtUtc": "..." }`
  - Erros: `400` (dados inválidos), `409` (ISBN duplicado)

- `GET /api/books`
  - `200 OK`: lista de `BookResponse` (mais recentes primeiro)

- `GET /api/books/{id}`
  - `200 OK`: `BookResponse` · `404 Not Found`

- `PUT /api/books/{id}`
  - Entrada: `{ "title": "...", "author": "...", "isbn": "...", "totalCopies": 5 }`
  - `200 OK`: `BookResponse` · `400` · `404` · `409` (ISBN duplicado ou redução abaixo dos emprestados)

- `DELETE /api/books/{id}`
  - `204 No Content` · `404 Not Found`

### Decisões Técnicas (`D`) e Alternativas
- **D-01:** Modelar `Isbn` como **Value Object imutável** (`record`) com normalização no factory `Isbn.Create(...)`, garantindo que nenhum livro exista em estado inválido. *(Alternativa descartada: usar `string` pura e repetir regex em vários pontos.)*
- **D-02:** `Book.WithUpdatedDetails(...)` retorna uma **nova instância** em vez de mutar o objeto no local, evitando estado corrompido em memória se o repositório rejeitar a atualização por conflito de ISBN. *(Alternativa descartada: mutação in-place antes de persistir.)*
- **D-03:** Repositório em memória protegido por `lock` simples (checagem de ISBN + inserção/atualização atômicas), suficiente para o objetivo educacional e fácil de substituir por EF Core depois graças à interface `IBookRepository`.

---

## 5. Plano de Tarefas (`T`)

| ID | Tarefa | Origem | Depende de | Concluída quando |
| --- | --- | --- | --- | --- |
| T-01 | Criar projetos `LibraryApi` e `LibraryApi.Tests` + `Program.cs` com `ProblemDetails` e Swagger | `AGENTS.md`, RNF-01 | — | `dotnet build` passa sem erros |
| T-02 | Implementar `DomainException`, `Isbn` (VO) e `Book` (Entidade) | RF-01, RN-02, RN-03, RN-04, D-01, D-02 | T-01 | Testes unitários `CT-U01` a `CT-U08` passam |
| T-03 | Implementar `IBookRepository` e `InMemoryBookRepository` com `lock` + `BookSeed` | RF-01..RF-05, RN-01, RNF-02, D-03 | T-02 | Repositório garante unicidade atômica de ISBN |
| T-04 | Implementar `BookDtos` e `BookService` | RF-01..RF-05, RN-01..RN-04 | T-03 | Casos de uso orquestram domínio e repositório |
| T-05 | Implementar `BookEndpoints` (`/api/books`) e `LibraryApi.http` | RF-01..RF-05, RNF-01 | T-04 | Testes de integração `CT-I01` a `CT-I11` passam |
| T-06 | Validar tudo com `dotnet test` e atualizar status da RFC para `Implementado` | `AGENTS.md` | T-05 | Todos os testes verdes |

---

## 6. Notas de Implementação
- `Book.WithBorrowedCopy()` e `Book.WithReturnedCopy()` foram adicionados à entidade para manter o controle de invariantes de `AvailableCopies` no domínio (e permitir testar `RN-04` isoladamente em testes unitários, já preparando o terreno para a `RFC-002`).
- Os arquivos desta RFC foram registrados como arquivos de referência na seção 7 do `AGENTS.md`.
