# ADR-0025: Banco com limite de crédito e juros por dia

- **Status:** Aceito
- **Data:** 2026-11-12
- **Origem:** usuário (empréstimo quando o orçamento acaba)
- **Relacionado a:** [ADR-0024](ADR-0024-contrato-com-sinal.md), [ADR-0026](ADR-0026-falencia-definitiva.md)

## Decisão
Um produto só. Quando o caixa zera no meio de um projeto, o jogo pausa e oferece empréstimo; também dá para pedir no escritório. O **limite** depende da reputação. **Juros por dia** sobre a dívida, cobrados com o custo do dia. Parte do lucro de cada projeto **abate a dívida automaticamente**. A tela final mostra "juros pagos".

## Conceito de Kanban
Custo do atraso: trabalho parado e WIP estourado geram juros todos os dias.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Juros por dia, abate automático (escolhida) | Liga o custo ao tempo parado | Mais um número no HUD |
| Juros por projeto | Mais simples | Não mostra o custo diário do atraso |

## Consequências
- **Positivas:** o "orçamento esgotado" atual deixa de ser fim imediato na campanha.
- **Testes:** limite pela reputação; juros diários; abatimento no fim do projeto.
