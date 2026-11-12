# ADR-0025: Banco com limite de crédito e juros por dia

- **Status:** Aceito; implementado na Fase 8 (12/11/2026)
- **Data:** 2026-11-12
- **Origem:** usuário (empréstimo quando o orçamento acaba)
- **Relacionado a:** [ADR-0024](ADR-0024-contrato-com-sinal.md), [ADR-0026](ADR-0026-falencia-definitiva.md)

## Decisão
Um produto só. Quando o caixa zera no meio de um projeto, o jogo pausa e oferece empréstimo; também dá para pedir no escritório. O **limite** depende da reputação. **Juros por dia** sobre a dívida, cobrados com o custo do dia. Parte do lucro de cada projeto **abate a dívida automaticamente**. A tela final mostra "juros pagos".
- **Implementação (Fase 8):** em vez de pausar, o banco cobre o caixa sozinho quando ele zera (empréstimo de emergência: o que falta mais três dias de custo, até o limite) e o jogo avisa. Limite = base da dificuldade + reputação × valor por ponto. No escritório dá para pegar e pagar na mesa do banco. Metade do lucro do projeto abate a dívida.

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
