# Plano de Testes — RFC-NNN (Título da Feature)

> Este documento define **como provar** que a `RFC-NNN` funciona.
> Ele serve como contrato para **TDD** e para a revisão do PR: cada cenário `CT-xx` abaixo deve
> corresponder a um teste automatizado em `tests/LibraryApi.Tests/`.
>
> **Boas práticas:** testes devem ser **legíveis, específicos, confiáveis e independentes**.

- **RFC:** [`design.md`](design.md)
- **Tipos cobertos:** Unitários (`Domain`) + Integração / Aceitação (`Endpoints` via `WebApplicationFactory`)

---

## 1. Testes Unitários — Regras de Domínio (`RN`)
<!-- Testam entidades, Value Objects e regras puras sem HTTP nem repositório. -->

| ID | Origem | Cenário | Entrada / Estado | Resultado esperado |
| --- | --- | --- | --- | --- |
| CT-U01 | RN-01 | ... | ... | ... |
| CT-U02 | RN-02 | ... | ... | Lança `DomainValidationException` |

---

## 2. Testes de Integração e Aceitação (HTTP)
<!-- Escritos em Dado / Quando / Então, cobrindo Caminho Feliz, Casos de Erro e Casos de Borda. -->

### Caminho Feliz
- **CT-I01** *(RF-01)*
  - **Dado** ...
  - **Quando** envio `POST /api/...` com ...
  - **Então** recebo `201 Created` com ... e header `Location`.

### Casos de Erro
- **CT-I02** *(RN-01, RNF-01)*
  - **Dado** ...
  - **Quando** envio `POST /api/...` com dado inválido ...
  - **Então** recebo `400 Bad Request` em `ProblemDetails` com mensagem clara em português.

### Casos de Borda
- **CT-I03** *(RN-02)*
  - **Dado** ...
  - **Quando** ...
  - **Então** ...

---

## 3. Verificação Manual Rápida (opcional)
- [ ] `dotnet build` e `dotnet test` passam sem warnings/erros (incluindo testes de RFCs anteriores)
- [ ] Testar o fluxo principal via Swagger (`/swagger`) ou `LibraryApi.http`
