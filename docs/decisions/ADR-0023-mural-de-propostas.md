# ADR-0023: Mural de propostas com previsão de capacidade

- **Status:** Aceito
- **Data:** 2026-11-12
- **Origem:** usuário (empresas que encomendam projetos; risco de projeto grande para time pequeno)
- **Relacionado a:** [ADR-0021](ADR-0021-campanha-de-projetos.md), Fase 8

## Contexto
A campanha fixa não deixa o jogador escolher. Escolher projeto pelo tamanho do time é a decisão central de quem assume compromisso de entrega.

## Decisão
Entre projetos, o mural mostra **3 propostas** de clientes fictícios: uma segura (abaixo da capacidade), uma no tamanho certo (sempre com o próximo conceito da curva) e uma ambiciosa (acima da capacidade). Cada uma mostra cliente, escopo (cartões e colunas exigidas), prazo, pagamento, sinal, multa, riscos e o conceito cobrado. Uma **previsão** compara o throughput do time com o que o projeto exige ("~1,5/dia contra 1,8/dia: arriscado"). Projetos e clientes melhores aparecem com mais reputação.

## Conceito de Kanban
Previsão pelo throughput (lei de Little) e reunião de reabastecimento: aceitar trabalho pela capacidade real.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| 3 propostas fixas (escolhida) | Garante o próximo conceito e uma escolha real | Menos variedade |
| Mural livre | Mais variedade | O jogador pode pular conceitos |

## Consequências
- **Positivas:** decisão com risco visível; ensina previsão sem fórmula na tela.
- **Negativas e custos:** gerador de propostas e cálculo de throughput histórico do time.
- **Testes:** mural sempre tem as 3 faixas; a do meio traz o próximo conceito; previsão bate com o throughput medido.
