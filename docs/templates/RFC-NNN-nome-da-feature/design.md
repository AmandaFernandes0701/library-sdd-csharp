# RFC-NNN — Título da Feature

> **Registro histórico.** A fonte da verdade do sistema hoje é o código e os testes.
> Padrões globais (stack, camadas, `ProblemDetails`, nomenclatura, testes) vivem em [`AGENTS.md`](../../../AGENTS.md) — não repita aqui.

| Campo | Valor |
| --- | --- |
| **Status** | `Rascunho` \| `Em Revisão` \| `Aprovado` \| `Implementado` |
| **Autor(es)** | @usuario |
| **Revisor(es)** | @dev-lider |
| **Data** | DD/MM/AAAA |
| **Card** | #NNN |
| **Depende de** | — (ou `RFC-NNN`) |
| **Altera** | — (ou `RFC-NNN`: qual comportamento muda) |

---

## 1. Objetivo
<!-- Em 1–2 frases: o que esta feature entrega e qual problema resolve. Evite detalhes de implementação aqui. -->
- ...

## 2. Escopo e Não-Objetivos
- **Dentro do escopo (IN):**
  - ...
- **Fora do escopo (OUT / Não-Objetivos):**
  - ...

---

## 3. Requisitos

### Requisitos Funcionais (`RF`) — o que o sistema faz
- **RF-01:** ...
- **RF-02:** ...

### Regras de Negócio (`RN`) — restrições e invariantes do domínio
- **RN-01:** ...
- **RN-02:** ...

### Requisitos Não Funcionais (`RNF`) — qualidade, segurança, concorrência, desempenho
<!-- Liste apenas RNFs específicos desta feature (os globais já estão no AGENTS.md). -->
- **RNF-01:** ...

### Casos de Borda
- ...

---

## 4. Design Técnico

### Visão Geral e Arquivos
<!-- Quais camadas/arquivos serão criados ou alterados (seguindo as 4 camadas do AGENTS.md). -->
- **Domain:** ...
- **Application:** ...
- **Infrastructure:** ...
- **Endpoints:** ...

### Modelo de Dados
<!-- Entidades / Value Objects novos ou alterados. -->
```text
EntityName
- Id (Guid)
- ...
```

### Contratos de API
<!-- Endpoints, payloads, códigos HTTP de sucesso e erro. -->
- `POST /api/...`
  - Entrada: `{ ... }`
  - `201 Created`: `{ ... }`
  - Erros: `400` (validação), `404` (não encontrado), `409` (conflito)

### Decisões Técnicas (`D`) e Alternativas
<!-- Registre apenas decisões reais com trade-offs. -->
- **D-01:** [Escolha] porque [motivo]. *(Alternativa descartada: ...)*

---

## 5. Plano de Tarefas (`T`)
<!-- Ordem de execução. Cada tarefa aponta para sua origem (RF/RN/RNF/D) e tem critério objetivo de conclusão. -->

| ID | Tarefa | Origem | Depende de | Concluída quando |
| --- | --- | --- | --- | --- |
| T-01 | ... | RF-01, RN-01 | — | Testes unitários passam |
| T-02 | ... | RF-01, D-01 | T-01 | Teste de integração passa |

---

## 6. Notas de Implementação
<!-- Preencher antes do merge: desvios aprovados em relação ao plano e motivos. -->
- (Nenhuma até o momento.)
