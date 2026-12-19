# Biblioteca CPE — Guia prático de SDD (Spec-Driven Development) em C#

> Projeto educacional da **CPE Jr** feito para ensinar **Spec-Driven Development (SDD)** com IA de
> forma direta, sem distrações. Não há frontend nem banco de dados externo: o foco está no
> **fluxo de trabalho**, nos **templates de especificação** e em **como guiar a IA** com contexto limpo.

---

## 🎯 Objetivo deste repositório

Servir como **exemplo real e reutilizável** de como trabalhar com IA em engenharia de software —
saindo do *"vibe coding"* (pedir código solto no chat e torcer para funcionar) para um processo
previsível, revisável e testável:

1. **Padronizar o projeto inteiro em um só lugar (`AGENTS.md`)** para que nenhuma spec precise repetir
   regras de stack, arquitetura, validação ou estilo.
2. **Separar negócio (`PRODUCT.md`), design (`design.md`) e prova (`tests.md`)** com templates prontos
   para copiar em projetos futuros da CPE Jr.
3. **Mostrar a rastreabilidade ponta a ponta:** cada requisito (`RF`), regra de negócio (`RN`) e
   requisito não funcional (`RNF`) vira decisão (`D`), tarefa (`T`), caso de teste (`CT`) e teste
   automatizado em xUnit.

---

## 🧭 O ciclo de desenvolvimento (SDD)

```
1. PO levanta requisitos de negócio
   ↓
2. Dev Líder cria o card da tarefa (escopo IN/OUT + direcionamento técnico)
   ↓
3. Dev + IA analisam o código, tiram dúvidas e escrevem a RFC (design.md + tests.md)
   ⚠️ Nenhuma linha de código de produção ainda!
   ↓
4. Dev Líder revisa e aprova a RFC (Status: Rascunho → Em Revisão → Aprovado)
   ↓
5. Dev + IA implementam seguindo a RFC e os testes (TDD: tests.md → design.md)
   ↓
6. CI (dotnet build + dotnet test) + Code Review → Merge → Status: Implementado
```

**Por que aprovar a RFC antes de codar?**
Revisar 1 página de `design.md` + `tests.md` leva 5 minutos. Revisar 800 linhas de código gerado por
IA na direção errada leva horas — e gera retrabalho para o dev e para o Dev Líder.

---

## 📚 Ordem sugerida de leitura (para membros da CPE Jr)

Leia nesta ordem — em cerca de 15 minutos você entende toda a engenharia do repositório:

1. **Este `README.md`** — mapa geral e regras do jogo.
2. **[`AGENTS.md`](AGENTS.md)** — a **"Constituição"** do projeto (padrões gerais que a IA lê
   automaticamente em toda conversa).
3. **[`PRODUCT.md`](PRODUCT.md)** — o domínio da Biblioteca e a **Linguagem Ubíqua** (glossário).
4. **[`docs/templates/`](docs/templates)** — os modelos copiáveis (`card.md`, `design.md`, `tests.md`).
5. **[`docs/specs/RFC-001-books-crud/`](docs/specs/RFC-001-books-crud)** — exemplo de uma RFC **já
   implementada** (`design.md` + `tests.md`).
6. **O código em [`src/LibraryApi/`](src/LibraryApi)** — compare a estrutura com as 4 camadas descritas
   no `AGENTS.md` e com o plano da `RFC-001`.
7. **Os testes em [`tests/LibraryApi.Tests/`](tests/LibraryApi.Tests)** — veja como cada `[Fact]` /
   `[Theory]` corresponde a um caso `CT-xx` do arquivo `RFC-001-books-crud/tests.md`.
8. **[`docs/specs/RFC-002-book-loans/`](docs/specs/RFC-002-book-loans)** — exemplo de uma RFC **aprovada
   e pronta para implementar** (empréstimo e devolução de livros). Use-a como demonstração ou exercício!

> 💡 Rode `git log --oneline` no terminal para ver o histórico de commits simulando o ciclo real
> (setup → RFC-001 → código → testes → RFC-001 concluída → RFC-002 aprovada).

---

## 🗂️ Para que serve cada arquivo

### Documentos permanentes (vivem na raiz e raramente mudam)

| Arquivo | Público | Para que serve | Quando atualizar |
| --- | --- | --- | --- |
| `README.md` | Humanos | Explicar o projeto, o fluxo SDD, os arquivos e como rodar | Mudou o setup ou a organização |
| `AGENTS.md` | **IA + Devs** | **Constituição / padrões globais:** stack, 4 camadas, `ProblemDetails`, nomenclatura, qualidade, governança e fluxo SDD. **Nenhuma spec precisa repetir o que está aqui.** | Surgiu um novo padrão ou biblioteca |
| `PRODUCT.md` | **PO + IA + Devs** | Contexto de negócio: visão, perfis, **Linguagem Ubíqua** (glossário), regras globais e fora de escopo | Nova entidade, perfil ou mudança de escopo |

### Templates reutilizáveis (`docs/templates/`)

| Arquivo | Para que serve |
| --- | --- |
| `docs/templates/card.md` | Modelo de card escrito pelo PO + Dev Líder antes da spec |
| `docs/templates/RFC-NNN-nome-da-feature/design.md` | Modelo de RFC enxuta: contexto, `RF`, `RN`, `RNF`, escopo, contratos, decisões (`D-xx`) e tabela de tarefas (`T-xx`) |
| `docs/templates/RFC-NNN-nome-da-feature/tests.md` | Modelo de plano de testes rastreável (`CT-xx`): testes unitários, de integração e de aceitação em **Dado / Quando / Então** |

### Specs por feature (`docs/specs/`)

Cada feature tem **uma pasta numerada** (`RFC-NNN-nome-em-ingles/`) com exatamente **dois arquivos**:
- **`design.md`** → *O quê* construir e *como* (requisitos, regras, contratos, decisões, tarefas).
- **`tests.md`** → *Como provar* que funciona (cenários felizes, de erro e de borda).

Por que só 2 arquivos?
- Manter tudo em 1 arquivo só deixaria o design gigante com dezenas de casos de teste.
- Separar em 4 arquivos (`spec`, `plan`, `tasks`, `tests`) cria burocracia e risco de um arquivo
  contradizer o outro.
- **2 arquivos (`design.md` + `tests.md`)** é o ponto de equilíbrio ideal — e permite fazer **TDD com IA**
  (gerar testes a partir do `tests.md` antes do código!).

### Código em 4 camadas (`src/LibraryApi/`)

Seguindo a separação de responsabilidades (Arquitetura em Camadas + DDD básico):

```
src/LibraryApi/
├── Domain/            Regras de negócio puras (RN), Entidades (Book) e Value Objects (Isbn).
│                      Não conhece HTTP nem banco de dados.
├── Application/       Serviços de aplicação (BookService), DTOs e interfaces de repositório.
│                      Orquestra os casos de uso.
├── Infrastructure/    Detalhes técnicos (InMemoryBookRepository, BookSeed).
│                      Pode ser trocado por SQLite/PostgreSQL sem alterar o Domínio.
├── Endpoints/         Camada HTTP (Minimal API). Só recebe a requisição, chama o Service e
│                      devolve a resposta HTTP. Zero regra de negócio aqui.
├── Program.cs         Configuração da API, DI, Swagger e tratamento global de erros (ProblemDetails).
└── LibraryApi.http    Requisições prontas para testar na IDE sem precisar de frontend.
```

---

## 🔗 Rastreabilidade: como tudo se conecta

Um dos pilares de SDD é **nada existir "do nada"**. Cada tarefa e cada teste aponta para o requisito
que o justificou:

```
RF-01 (Cadastrar livro)
  + RN-01 (ISBN único) + RN-02 (ISBN 10 ou 13 dígitos)
    → D-01 (ISBN como Value Object imutável)
      → T-02 (Criar Value Object Isbn)
        → CT-01 / CT-02 em tests.md (Dado / Quando / Então)
          → [Fact] / [Theory] em IsbnTests.cs e BookEndpointsTests.cs
```

Se uma regra mudar no futuro, você encontra em segundos quais testes e arquivos ela afeta.

---

## ⚖️ Fonte da verdade e manutenção dos documentos

Uma dúvida comum: *"preciso ficar atualizando todas as specs antigas sempre que o código mudar?"*

**Não!** Trate cada pasta `RFC-NNN` como uma **ata de reunião**:

- **Código + Testes automatizados** = a **fonte da verdade** do sistema hoje.
- **RFCs concluídas (`Status: Implementado`)** = **registro histórico congelado**. Nunca edite uma RFC
  antiga quando o comportamento mudar — crie uma **nova RFC** marcando `Altera: RFC-001` no cabeçalho
  (veja o exemplo da `RFC-002` alterando a regra de exclusão de livro da `RFC-001`!).
- Só os **3 documentos permanentes** recebem atualização ocasional (e existe um checklist no PR para
  lembrar disso):
  - `AGENTS.md` → novo padrão ou biblioteca.
  - `PRODUCT.md` → nova entidade, perfil ou mudança de escopo.
  - `README.md` → mudança de setup.

> **Nota para projetos reais da CPE Jr:** neste repositório educacional mantemos as RFCs em
> `docs/specs/` para facilitar o estudo. Em projetos reais, o time pode optar por manter as RFCs no
> repositório (com a regra no `AGENTS.md` de que são histórico), removê-las antes do merge (ficam
> salvas no PR) ou arquivá-las em um Drive compartilhado da empresa. O essencial é que **a IA nunca
> trate uma RFC antiga como verdade atual**.

---

## 🤖 Como trabalhar com IA neste fluxo

Como agentes modernos (Antigravity, Cursor, Copilot, Codex) leem o `AGENTS.md` automaticamente, você
não precisa escrever prompts gigantes.

### Fase 1 — Entender, especificar e revisar consistência (sem código)

```text
Vamos planejar a feature abaixo seguindo o AGENTS.md.
Antes de escrever qualquer arquivo, leia PRODUCT.md e o código atual e me faça perguntas
numeradas sobre pontos ambíguos ou casos de borda. Não escreva código.

<cole o card da feature>
```

Depois de responder às perguntas:

```text
Crie a pasta docs/specs/RFC-NNN-nome/ com design.md e tests.md seguindo exatamente os modelos em
@docs/templates/RFC-NNN-nome-da-feature/ e as decisões que tomamos. Status: Rascunho.
```

Antes de mandar para o Dev Líder (checagem de consistência — *Analyze*):

```text
Revise @docs/specs/RFC-NNN-nome/design.md e @docs/specs/RFC-NNN-nome/tests.md contra o AGENTS.md,
o PRODUCT.md e o código atual. Aponte contradições, regras (RN) sem teste (CT-xx) ou lacunas.
Não altere código.
```

#### Checklist rápido de aprovação da RFC (para o Dev Líder)
Antes de mudar o status para `Aprovado`, confirme:
- [ ] Respeita `AGENTS.md` (camadas, `ProblemDetails`, sem dependência sem justificativa)
- [ ] Escopo **IN** e **OUT** estão claros (evita a IA inventar funcionalidade)
- [ ] Toda regra de negócio (`RN`) e requisito (`RF`) possui caso de teste (`CT-xx`) no `tests.md`
- [ ] Contratos de API deixam claros os status HTTP e os casos de erro/borda
- [ ] Tarefas (`T-xx`) estão ordenadas, pequenas e com critério objetivo de conclusão

### Fase 2 — Implementar (somente com `Status: Aprovado`)

```text
Implemente @docs/specs/RFC-002-book-loans/design.md e @docs/specs/RFC-002-book-loans/tests.md
seguindo o AGENTS.md.
Faça tarefa por tarefa (T-01 em diante), começando pelos testes unitários/integração sempre que
possível, e rode `dotnet test` ao final de cada bloco.
```

> **Por que Markdown puro em vez de ferramentas prontas (como GitHub Spec Kit ou OpenSpec)?**
> Ferramentas como o Spec Kit automatizam o mesmo fluxo (`constitution → specify → clarify → analyze → plan → tasks → implement`), mas exigem CLI própria e geram 4+ arquivos por feature. Começar com Markdown puro (`AGENTS.md` + `design.md` + `tests.md`) funciona em **qualquer IDE ou IA**, evita burocracia em times pequenos e ensina o conceito de verdade — se a CPE Jr quiser automatizar depois, a migração é direta.

---

## 🚀 Como rodar e testar

**Pré-requisito:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). Não precisa de
Docker nem de banco de dados instalado.

```bash
# 1. Rodar todos os testes automatizados (unitários + integração)
dotnet test

# 2. Subir a API localmente (carrega 5 livros de exemplo em memória)
dotnet run --project src/LibraryApi
```

Com a API rodando:
- **Swagger UI (testar pelo navegador):** abra a URL exibida no terminal + `/swagger` (ex.: `http://localhost:5000/swagger`).
- **Direto na IDE:** abra [`src/LibraryApi/LibraryApi.http`](src/LibraryApi/LibraryApi.http) e clique em *Send Request*.

---

## 🏋️ Exercício prático (usando a RFC-002)

A pasta [`docs/specs/RFC-002-book-loans/`](docs/specs/RFC-002-book-loans) contém uma RFC **completa e
aprovada** para **Empréstimo e Devolução de Livros**, mas **ainda não implementada**:

1. Leia `RFC-002-book-loans/design.md` e `RFC-002-book-loans/tests.md`.
2. Crie uma branch `Rfc002BookLoans`.
3. Use o prompt da **Fase 2** acima com sua IA favorita.
4. Observe como a IA respeita as 4 camadas do `AGENTS.md`, implementa as regras `RN-01` a `RN-05`,
   cria os testes `CT-01` a `CT-12` e valida tudo com `dotnet test`.
5. No final, revise o diff como um Dev Líder faria (checando cada `RF`, `RN`, `RNF` e o checklist do PR).

---

## 📄 Licença

MIT — veja [`LICENSE`](LICENSE).
