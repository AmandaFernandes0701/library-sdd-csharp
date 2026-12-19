# AGENTS.md — Constituição e Padrões do Projeto

> Este arquivo é a **Constituição** do repositório (lido automaticamente por agentes de IA).
> Ele concentra todos os padrões globais de arquitetura, qualidade, nomenclatura e fluxo SDD para
> que **nenhuma RFC precise repetir estas regras**.

---

## 1. Stack e Ferramentas
- **.NET 8**, **C# 12** (`Nullable` habilitado, `ImplicitUsings` habilitado).
- **ASP.NET Core Minimal API** com OpenAPI / Swagger (`Swashbuckle.AspNetCore`).
- **Persistência:** repositório em memória thread-safe (via interface em `Application/`).
- **Testes:** **xUnit** + `Microsoft.AspNetCore.Mvc.Testing` (`WebApplicationFactory<Program>`).
- **Dependências:** nenhuma biblioteca externa nova entra sem justificativa escrita na seção de
  Decisões (`D-xx`) da RFC e aprovação do Dev Líder.

---

## 2. Arquitetura (4 camadas em `src/LibraryApi/`)

| Camada | Pasta | Responsabilidade | Proibido |
| --- | --- | --- | --- |
| **Domínio** | `Domain/` | Entidades, Value Objects, invariantes, regras de negócio (`RN`) e exceções de domínio | Conhecer HTTP, ASP.NET, repositórios ou JSON |
| **Aplicação** | `Application/` | Serviços de aplicação (casos de uso), DTOs (`record`) e interfaces de repositório | Retornar `IResult` ou detalhes HTTP |
| **Infraestrutura** | `Infrastructure/` | Implementações de repositório (`InMemory*`) e seed | Conter regras de negócio complexas |
| **Apresentação** | `Endpoints/` | Minimal API: recebe requisição, chama o Service e devolve resposta HTTP | Acessar repositório diretamente ou conter regras de negócio |

### Padrão de Erros e HTTP
- Toda exceção de domínio é convertida globalmente em **RFC 7807 `ProblemDetails`** (`application/problem+json`):
  - `DomainValidationException` → **400 Bad Request**
  - `DomainNotFoundException` → **404 Not Found**
  - `DomainConflictException` → **409 Conflict**
  - Erro inesperado (`Exception`) → **500 Internal Server Error** com mensagem genérica (**nunca** vazar stack trace ou detalhes internos).
- Status de sucesso: `201 Created` (com header `Location` no `POST`), `200 OK` (`GET`/`PUT`), `204 No Content` (`DELETE`).
- Datas sempre em **UTC** (`DateTime` com sufixo `Utc`, ex.: `CreatedAtUtc`).

---

## 3. Qualidade e Testes
- **Toda regra de negócio (`RN`)** deve ter teste **unitário** em `tests/LibraryApi.Tests/Unit/`.
- **Todo endpoint e cenário de `tests.md` (`CT-xx`)** deve ter teste de **integração/aceitação** em
  `tests/LibraryApi.Tests/Integration/` usando `WebApplicationFactory<Program>`.
- Testes devem ser **legíveis, específicos, confiáveis e independentes** (um teste nunca depende de
  outro; cada teste começa com estado limpo).
- Toda entrada externa deve ser validada antes de ser processada.
- Código limpo: funções curtas com responsabilidade única, nomes claros e sem abstrações desnecessárias.

---

## 4. Convenções de Idioma e Git
- **Inglês:** código (classes, métodos, propriedades, rotas `/api/...`), nomes de arquivos de código,
  branches e mensagens de commit.
- **Português:** documentação (`README.md`, `PRODUCT.md`, RFCs), mensagens de erro retornadas pela API
  e comentários explicativos.
- **Branches:** `RfcNNNFeatureName` (ex.: `Rfc002BookLoans`).
- **Commits:** `tipo(escopo): descrição` — ex.: `feat(RFC-002): add loan creation endpoint`,
  `test(RFC-002): add unit tests for loan rules`, `docs(RFC-002): mark RFC as implemented`.

---

## 5. Fonte da Verdade e Governança
- **Código atual + testes automatizados** são a fonte da verdade do sistema hoje. Sempre leia o
  código existente antes de assumir como algo funciona.
- `docs/specs/` contém **registros históricos**. Nunca edite uma RFC com `Status: Implementado`.
  Mudanças de comportamento geram uma **nova RFC** com o campo `Altera: RFC-NNN`.
- **Regra de ouro da governança:**
  - Se uma RFC contradiz este `AGENTS.md`, **quem muda é a RFC**.
  - Se este `AGENTS.md` precisar mudar, a alteração deve ser discutida e feita em commit separado.

---

## 6. Fluxo SDD para Agentes de IA

### Fase 1 — Planejar e Especificar (sem código)
1. Leia `PRODUCT.md`, o card da tarefa e o código relacionado.
2. Liste **perguntas numeradas** sobre ambiguidades, regras e casos de borda — e **pare** para aguardar respostas.
3. Quando aprovado pelo dev, crie `docs/specs/RFC-NNN-nome/` com `design.md` e `tests.md` seguindo os
   modelos em `docs/templates/RFC-NNN-nome-da-feature/`, com `Status: Rascunho`.
4. **Checagem de consistência (Analyze):** antes de pedir revisão ao Dev Líder, revise `design.md` e
   `tests.md` contra este `AGENTS.md`, o `PRODUCT.md` e o código atual — apontando contradições,
   requisitos sem teste (`CT-xx`) ou tarefas sem origem (`RF`/`RN`/`RNF`/`D`).
5. **Nunca crie ou altere código em `src/` ou `tests/` nesta fase.**

### Fase 2 — Implementar (somente com `Status: Aprovado`)
1. Verifique se a RFC está com `Status: Aprovado`. Se não estiver, **pare e avise**.
2. Execute a tabela de tarefas (`T-01`, `T-02`...) na ordem de dependência, cobrindo os cenários de `tests.md` (`CT-xx`).
3. Se descobrir uma lacuna ou contradição na RFC durante a implementação, **pare e reporte** em vez de improvisar.
4. Ao final, rode `dotnet build` e `dotnet test` e confirme que **todos** os testes passam (incluindo os das RFCs anteriores!).
5. Atualize a seção **Notas de Implementação** da RFC se houve algum desvio aprovado, e avise o dev se
   `AGENTS.md`, `PRODUCT.md` ou `README.md` precisarem de atualização.

---

## 7. Arquivos de Referência (padrão a copiar)
- Entidade: `src/LibraryApi/Domain/Book.cs`
- Value Object: `src/LibraryApi/Domain/Isbn.cs`
- Exceções de domínio: `src/LibraryApi/Domain/DomainException.cs`
- Serviço de aplicação: `src/LibraryApi/Application/BookService.cs`
- Repositório em memória: `src/LibraryApi/Infrastructure/InMemoryBookRepository.cs`
- Endpoints Minimal API: `src/LibraryApi/Endpoints/BookEndpoints.cs`
- Testes unitários: `tests/LibraryApi.Tests/Unit/BookTests.cs` e `IsbnTests.cs`
- Testes de integração: `tests/LibraryApi.Tests/Integration/BookEndpointsTests.cs`
