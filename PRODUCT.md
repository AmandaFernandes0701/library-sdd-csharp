# PRODUCT.md — Contexto do Produto (Biblioteca CPE)

> Documento de negócio mantido pelo PO / Gerente de Projeto.
> Dá contexto de domínio para todo o time e para a IA. Atualize apenas quando surgir uma nova
> entidade, um novo perfil de usuário ou uma mudança de escopo.

---

## 1. Visão e Objetivo
A **Biblioteca CPE** é uma API interna simples para gerenciar o acervo de livros de uma pequena
biblioteca universitária (cadastro de livros, controle de exemplares disponíveis e, futuramente,
empréstimos e devoluções).

No contexto educacional, o domínio foi escolhido por ter **regras de negócio claras e reais**
(unicidade de ISBN, contagem de exemplares, limites de empréstimo) sem precisar de infraestrutura complexa.

---

## 2. Perfis de Usuário
- **Bibliotecário (operador):** cadastra, atualiza e remove livros do catálogo; registra empréstimos e devoluções.
- **Leitor (membro):** pessoa que pega livros emprestados (identificada por um e-mail na fase inicial, sem conta/senha).

*(Nesta versão educacional não há autenticação/login: assume-se que quem chama a API atua como operador.)*

---

## 3. Linguagem Ubíqua (Glossário do Domínio)
Use exatamente estes termos em reuniões, RFCs e código — evita ambiguidade entre negócio e engenharia:

| Termo de negócio (PT) | Termo no código (EN) | Significado |
| --- | --- | --- |
| Livro | `Book` | Obra cadastrada no catálogo da biblioteca |
| ISBN | `Isbn` | Código identificador único do livro (10 ou 13 dígitos) |
| Total de exemplares | `TotalCopies` | Quantidade física total que a biblioteca possui de um livro |
| Exemplares disponíveis | `AvailableCopies` | Quantidade de exemplares atualmente na estante (disponíveis para empréstimo) |
| Exemplares emprestados | `BorrowedCopies` | `TotalCopies - AvailableCopies` |
| Empréstimo | `Loan` | Registro de retirada de 1 exemplar de um livro por um leitor |
| Leitor | `BorrowerEmail` | Identificação do leitor em um empréstimo |
| Prazo de devolução | `DueAtUtc` | Data/hora limite (em UTC) para devolução sem atraso |
| Devolução | `ReturnedAtUtc` | Data/hora (em UTC) em que o exemplar foi devolvido (`null` enquanto ativo) |

---

## 4. Entidades Principais
- **`Book` (RFC-001):** representa um título do catálogo e o controle de seus exemplares.
- **`Loan` (RFC-002 — planejada):** representa o empréstimo de 1 exemplar de um `Book` para um leitor.

---

## 5. Regras de Negócio Globais (Invariantes do Domínio)
- Todo livro tem um **ISBN único** no catálogo.
- `TotalCopies` é sempre `>= 1`.
- `AvailableCopies` nunca é menor que `0` nem maior que `TotalCopies`.

---

## 6. Fora de Escopo (não construir nesta fase)
- Autenticação, login e controle de permissões (JWT / OAuth).
- Cadastro completo de leitores (tabela de usuários).
- Multas financeiras, pagamentos e notificações por e-mail.
- Interface web (frontend) e banco de dados externo.
