# Plano de Testes — RFC-002 (Empréstimo e Devolução de Livros)

> Contrato de verificação da `RFC-002`. Use este arquivo como guia de **TDD** ao implementar a
> feature: cada `CT-xx` deve virar um teste automatizado em `tests/LibraryApi.Tests/`.

- **RFC:** [`design.md`](design.md)
- **Unitários (a criar):** `tests/LibraryApi.Tests/Unit/LoanTests.cs`
- **Integração / Aceitação (a criar):** `tests/LibraryApi.Tests/Integration/LoanEndpointsTests.cs`

---

## 1. Testes Unitários — Regras de Domínio (`RN`)

| ID | Origem | Cenário | Entrada / Estado | Resultado esperado |
| --- | --- | --- | --- | --- |
| CT-U01 | RF-01, RN-04 | Criar empréstimo normaliza e-mail e define prazo de 14 dias | `"  Maria@CPE.org  "`, `borrowedAtUtc` fixo | `BorrowerEmail == "maria@cpe.org"`, `DueAtUtc == borrowedAtUtc.AddDays(14)`, `IsActive == true` |
| CT-U02 | RN-04 | Criar empréstimo com e-mail vazio ou inválido falha | `""`, `"   "`, `"sem-arroba"`, `"@dominio.com"`, `"user@"` | Lança `DomainValidationException` |
| CT-U03 | RF-02 | `MarkAsReturned` preenche `ReturnedAtUtc` e marca como inativo | Empréstimo ativo + `returnedAtUtc` | `IsActive == false`, `ReturnedAtUtc == returnedAtUtc` |
| CT-U04 | RN-04 | `MarkAsReturned` em empréstimo já devolvido falha | Empréstimo já devolvido | Lança `DomainConflictException` |
| CT-U05 | RF-02, D-03 | `IsOverdue` retorna `false` até `DueAtUtc` e `true` após `DueAtUtc` | Devolução no 14º dia vs 15º dia | `false` no prazo, `true` após o prazo |

---

## 2. Testes de Integração e Aceitação (HTTP)

### Caminho Feliz
- **CT-I01** *(RF-01, RN-02)*
  - **Dado** um livro cadastrado com `totalCopies = 2` (`availableCopies = 2`)
  - **Quando** envio `POST /api/books/{bookId}/loans` com `{ "borrowerEmail": "maria@cpe.org" }`
  - **Então** recebo `201 Created`, header `Location: /api/loans/{id}`, `isActive == true`, `dueAtUtc == borrowedAtUtc + 14 dias`, e `GET /api/books/{bookId}` passa a mostrar `availableCopies == 1`.

- **CT-I02** *(RF-02, RN-02)*
  - **Dado** um empréstimo ativo para um livro com `availableCopies = 1` (`totalCopies = 2`)
  - **Quando** envio `POST /api/loans/{loanId}/return`
  - **Então** recebo `200 OK` com `isActive == false` e `returnedAtUtc != null`, e `GET /api/books/{bookId}` volta a mostrar `availableCopies == 2`.

- **CT-I03** *(RF-03)*
  - **Dado** empréstimos ativos e devolvidos de leitores diferentes
  - **Quando** envio `GET /api/loans?status=active&borrowerEmail=maria@cpe.org`
  - **Então** recebo `200 OK` contendo apenas os empréstimos ativos da Maria, do mais recente para o mais antigo.

### Casos de Erro
- **CT-I04** *(RN-01)*
  - **Dado** um livro com `totalCopies = 1` que já está emprestado (`availableCopies = 0`)
  - **Quando** outro leitor tenta emprestar o mesmo livro via `POST /api/books/{bookId}/loans`
  - **Então** recebo `409 Conflict` em `ProblemDetails`.

- **CT-I05** *(RN-03)*
  - **Dado** um leitor que já possui 3 empréstimos ativos de livros diferentes
  - **Quando** tenta emprestar um 4º livro
  - **Então** recebo `409 Conflict` em `ProblemDetails` e `availableCopies` do 4º livro não muda.

- **CT-I06** *(RN-03)*
  - **Dado** um leitor com 1 empréstimo ativo do livro A (`totalCopies = 3`)
  - **Quando** o mesmo leitor (mesmo usando maiúsculas, ex.: `"MARIA@CPE.ORG"`) tenta emprestar o livro A novamente
  - **Então** recebo `409 Conflict` em `ProblemDetails`.

- **CT-I07** *(RN-04)*
  - **Dado** um empréstimo já devolvido
  - **Quando** envio `POST /api/loans/{loanId}/return` novamente
  - **Então** recebo `409 Conflict` em `ProblemDetails` e `availableCopies` do livro não passa de `totalCopies`.

### Casos de Borda e Impacto na `RFC-001`
- **CT-I08** *(RF-04, RN-05 — altera RFC-001)*
  - **Dado** um livro com 1 empréstimo ativo
  - **Quando** envio `DELETE /api/books/{bookId}`
  - **Então** recebo `409 Conflict` em `ProblemDetails` e o livro continua existindo no catálogo.

- **CT-I09** *(RF-04, RN-05)*
  - **Dado** um livro cujo empréstimo já foi devolvido
  - **Quando** envio `DELETE /api/books/{bookId}`
  - **Então** recebo `204 No Content` e o livro é removido.

- **CT-I10** *(RF-01, RF-02)*
  - **Dado** um `bookId` ou `loanId` inexistente
  - **Quando** chamo `POST /api/books/{id}/loans` ou `POST /api/loans/{id}/return`
  - **Então** recebo `404 Not Found` em `ProblemDetails`.

- **CT-I11** *(RF-03, RNF-01)*
  - **Dado** um filtro inválido `GET /api/loans?status=pendente`
  - **Quando** faço a requisição
  - **Então** recebo `400 Bad Request` em `ProblemDetails`.

- **CT-I12** *(RNF-01 — concorrência)*
  - **Dado** um livro com apenas 1 exemplar disponível (`totalCopies = 1`)
  - **Quando** 5 leitores diferentes disparam `POST /api/books/{bookId}/loans` em paralelo (`Task.WhenAll`)
  - **Então** exatamente **1** requisição retorna `201 Created`, as outras **4** retornam `409 Conflict`, e `availableCopies` termina em `0` (nunca negativo).

---

## 3. Verificação Manual Rápida
- [ ] `dotnet test` passa **todos** os testes da `RFC-001` e da `RFC-002` sem regressões
- [ ] Testar empréstimo + devolução + bloqueio de exclusão pelo Swagger (`/swagger`)
