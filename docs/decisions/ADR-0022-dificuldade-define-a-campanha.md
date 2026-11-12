# ADR-0022: Dificuldade fica e define as regras da campanha

- **Status:** Aceito
- **Data:** 2026-11-12
- **Origem:** usuário
- **Relacionado a:** [ADR-0021](ADR-0021-campanha-de-projetos.md), [ADR-0015](ADR-0015-dificuldades-facil-normal-e-dificil.md), [ADR-0016](ADR-0016-modo-pesadelo.md)

## Contexto
Com a campanha, a dificuldade poderia sumir (níveis já escalam). O usuário decidiu mantê-la.

## Decisão
A dificuldade é escolhida ao criar a campanha e muda só números; o conteúdo dos projetos (cartões, colunas, conceito) é o mesmo em todas.

| | Fácil | Normal | Difícil | Pesadelo |
|---|---|---|---|---|
| Caixa inicial | Alto | Médio | Baixo | Mínimo |
| Atrasos e bugs | Raros | Às vezes | Frequentes | Frequentes, mais contratempos |
| Eventos por projeto | Poucos | Normal | Mais | Mais e mais duros |
| Juros do banco | Baixos | Médios | Altos | Altos, limite menor |
| Salários e contratação | Baratos | Normal | Caros | Caros |
| Meta de estrelas | Mais baixa | Atual | Mais alta | Mais alta |
| Previsão no mural | Visível | Visível | Oculta | Oculta |

## Conceito de Kanban
Nenhum novo; preserva a mesma curva didática em todas as dificuldades.

## Consequências
- **Positivas:** a curva de conceitos não muda; Pesadelo segue como desafio.
- **Negativas e custos:** quatro conjuntos de números para balancear com o `AutoPlayer`.
- **Testes:** cada dificuldade aplica seus números (estende `DifficultyTests`).
