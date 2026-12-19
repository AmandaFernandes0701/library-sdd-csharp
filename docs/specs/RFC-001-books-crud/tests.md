# Plano de Testes — RFC-001 (Catálogo de Livros — CRUD)

> Contrato de verificação da `RFC-001`. Cada `CT-xx` abaixo possui um teste automatizado
> correspondente em `tests/LibraryApi.Tests/`.

- **RFC:** [`design.md`](design.md)
- **Unitários:** `tests/LibraryApi.Tests/Unit/IsbnTests.cs` e `BookTests.cs`
- **Integração / Aceitação:** `tests/LibraryApi.Tests/Integration/BookEndpointsTests.cs`

---

## 1. Testes Unitários — Regras de Domínio (`RN`)

| ID | Origem | Cenário | Entrada / Estado | Resultado esperado |
| --- | --- | --- | --- | --- |
| CT-U01 | RN-02, D-01 | ISBN de 13 dígitos com hífens é normalizado | `"978-0-13-235088-4"` | `Isbn.Value == "9780132350884"` |
| CT-U02 | RN-02, D-01 | ISBN de 10 dígitos é aceito | `"0132350882"` | `Isbn.Value == "0132350882"` |
| CT-U03 | RN-02 | ISBN vazio, com letras ou tamanho diferente de 10/13 falha | `""`, `"   "`, `"12345"`, `"978013235088X"` | Lança `DomainValidationException` |
| CT-U04 | RN-03 | Criar livro válido define `AvailableCopies == TotalCopies` e remove espaços | `"  Clean Code  "`, `"  Robert Martin  "`, `totalCopies: 3` | `Title == "Clean Code"`, `AvailableCopies == 3` |
| CT-U05 | RN-03 | Criar livro com título vazio, muito longo (>150), autor vazio ou `totalCopies < 1` falha | Casos inválidos variados | Lança `DomainValidationException` |
| CT-U06 | RN-04, D-02 | Atualizar livro aumenta `TotalCopies` e recalcula `AvailableCopies` preservando emprestados | Livro com 3 cópias (1 emprestada) → `totalCopies: 5` | `TotalCopies == 5`, `AvailableCopies == 4` |
| CT-U07 | RN-04 | Atualizar `TotalCopies` abaixo dos exemplares emprestados falha | Livro com 3 cópias (2 emprestadas) → `totalCopies: 1` | Lança `DomainConflictException` |
| CT-U08 | D-02 | Falha ao atualizar não corrompe a instância original do livro | Tentativa inválida em livro válido | Propriedades originais permanecem intactas |

---

## 2. Testes de Integração e Aceitação (HTTP)

### Caminho Feliz
- **CT-I01** *(RF-01, RN-02, RN-03)*
  - **Dado** um catálogo vazio
  - **Quando** envio `POST /api/books` com dados válidos e ISBN com hífens
  - **Então** recebo `201 Created`, header `Location` apontando para `/api/books/{id}`, ISBN normalizado e `availableCopies == totalCopies`.

- **CT-I02** *(RF-02)*
  - **Dado** dois livros cadastrados em sequência
  - **Quando** envio `GET /api/books`
  - **Então** recebo `200 OK` com ambos os livros, o mais recente primeiro.

- **CT-I03** *(RF-03)*
  - **Dado** um livro cadastrado
  - **Quando** envio `GET /api/books/{id}`
  - **Então** recebo `200 OK` com os dados completos do livro.

- **CT-I04** *(RF-04)*
  - **Dado** um livro cadastrado
  - **Quando** envio `PUT /api/books/{id}` alterando título, autor e `totalCopies` (mantendo o próprio ISBN)
  - **Então** recebo `200 OK` com os novos dados persistidos.

- **CT-I05** *(RF-05)*
  - **Dado** um livro cadastrado
  - **Quando** envio `DELETE /api/books/{id}`
  - **Então** recebo `204 No Content` e um `GET /api/books/{id}` subsequente retorna `404 Not Found`.

### Casos de Erro
- **CT-I06** *(RN-03, RNF-01)*
  - **Dado** dados inválidos (título vazio ou `totalCopies: 0`)
  - **Quando** envio `POST /api/books`
  - **Então** recebo `400 Bad Request` com `Content-Type: application/problem+json` e mensagem em português.

- **CT-I07** *(RF-03, RF-04, RF-05, RNF-01)*
  - **Dado** um `Guid` inexistente
  - **Quando** envio `GET`, `PUT` ou `DELETE` para `/api/books/{id}`
  - **Então** recebo `404 Not Found` em formato `ProblemDetails`.

### Casos de Borda
- **CT-I08** *(RN-01, RN-02)*
  - **Dado** um livro já cadastrado com ISBN `"9780132350884"`
  - **Quando** envio `POST /api/books` com o mesmo ISBN formatado com hífens `"978-0-13-235088-4"`
  - **Então** recebo `409 Conflict` em `ProblemDetails`.

- **CT-I09** *(RN-01)*
  - **Dado** dois livros cadastrados (A e B)
  - **Quando** envio `PUT /api/books/{idDeB}` tentando usar o ISBN de A
  - **Então** recebo `409 Conflict` e o livro B permanece inalterado.

- **CT-I10** *(RNF-01)*
  - **Dado** um corpo JSON malformado
  - **Quando** envio `POST /api/books`
  - **Então** recebo `400 Bad Request` em `ProblemDetails` sem stack trace.

- **CT-I11** *(RF-02)*
  - **Dado** um catálogo vazio
  - **Quando** envio `GET /api/books`
  - **Então** recebo `200 OK` com array vazio `[]`.

---

## 3. Verificação Manual Rápida
- [ ] `dotnet test` executa todos os testes unitários e de integração com sucesso
- [ ] Subir a API (`dotnet run --project src/LibraryApi`) carrega os 5 livros de exemplo e expõe `/swagger`
