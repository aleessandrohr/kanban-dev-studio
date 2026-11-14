# ADR-0049: Fluxo Dev → Code Review → QA → Pronto → Deploy, revisão do cliente e Tech Lead

- **Status:** Aceito; implementado em 14/11/2026 (ajustes, parte 2C)
- **Data:** 2026-11-14
- **Origem:** usuário ("os de testes serão substituídos por QA"; "desenvolvendo e review é tarefa dos devs, mas os testes do QA"; "o pronto o cliente tem que revisar e decidir ajustes"; "opção de ter um tech lead"). Escolha do usuário: liberar as colunas aos poucos.
- **Relacionado a:** [ADR-0031](ADR-0031-realocacao-e-especialidade.md), [ADR-0037](ADR-0037-ia-no-desenvolvimento.md), [plano da parte 2](../plans/ajustes-parte-2.md)

## Contexto
Na campanha, o Code Review só aparecia do 3º contrato em diante e o Deploy vinha antes do Pronto. Quem testava aparecia como "Testes", e não havia papel acima de sênior. O cliente nunca participava do fluxo.

## Decisão
- **Papéis:** Dev (desenvolve, revisa e faz o Deploy) e QA (testa). Na tela, "Testes" vira QA para as pessoas; a coluna continua se chamando Testes, porque é a atividade.
- **Fluxo da campanha, liberado aos poucos pelo número de contratos feitos:**
  - 1º contrato: Backlog → A Fazer → Desenvolvimento → Code Review → Testes → Pronto.
  - 2º contrato em diante: o cliente revisa cada cartão que chega ao Pronto.
  - 3º contrato em diante: Pronto vira fila e o cartão aceito passa por Deploy até Em produção.
  - A Partida rápida, o tutorial e o golden master continuam com o quadro de antes.
- **Revisão do cliente:** ao chegar na coluna de aceite, há 25% de chance (vezes o risco de bug de quem desenvolveu) de o cliente pedir um ajuste, no máximo 2 por projeto. Retrabalho e defeito não passam de novo. O jogador escolhe:
  - ajuste no topo do Backlog, como cartão de retrabalho (correto: trabalho visível, sem furar o WIP);
  - corrigir por fora, sem cartão (errado: −R$ 300 de hora extra escondida);
  - recusar o ajuste (errado: −R$ 600 de desconto do cliente).
  Se o pedido vier no último cartão, a partida só fecha depois da decisão.
- **Tech Lead:** cargo acima de sênior, um por empresa. Sênior com 4 projetos pode ser promovido. Rende 150% no Code Review e custa R$ 180/dia (base do Normal). XP, custos de promoção e o efeito nos juniores ficam para a parte E.
- **Proposta guarda a etapa** (`stage` = contratos feitos quando apareceu), para o quadro aceito seguir a curva mesmo depois de salvo.

## Conceito de Kanban
Critério de aceite e Definição de Pronto (o cliente revisa antes de ir para produção); políticas explícitas (todo código passa por revisão); trabalho visível (ajuste vira cartão, não hora extra escondida).

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Liberar aos poucos (escolhida) | Um conceito novo por projeto | Os primeiros projetos ficam mais simples que a meta final |
| Fluxo completo já no 1º | Mais realista | O primeiro projeto fica pesado demais |
| Revisão do cliente sempre aceita | Simples | Não ensina critério de aceite |

## Consequências
- **Positivas:** o fluxo da campanha fica igual ao de um time de software real; o cliente vira fonte de retrabalho com causa nomeada.
- **Negativas e custos:** o 1º projeto tem uma etapa a mais (Code Review) e pode precisar de prazo maior; rebalancear na parte E com a equipe inicial nova.
