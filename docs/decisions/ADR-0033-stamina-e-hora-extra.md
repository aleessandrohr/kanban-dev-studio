# ADR-0033: Stamina, descanso e hora extra

- **Status:** Aceito; implementado na Fase 7 (12/11/2026) com valores balanceados
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 12: descanso afeta o desempenho das entregas)
- **Relacionado a:** [ADR-0030](ADR-0030-dev-como-entidade.md), [ADR-0034](ADR-0034-moral-da-equipe.md), Fase 7

## Decisão
- Stamina de 0 a 100 por pessoa. Começa em 100.
- **Dia trabalhado:** −10. **Dia sem cartão (descanso):** +25. **Hora extra** (opção por pessoa na daily): saída ×1,5 e −25.
- **Efeito:** abaixo de 50, saída ×0,8; abaixo de 25, saída ×0,6 e chance de bug ×1,5; pose "cansado" no boneco.
- Entre projetos, todos voltam a 100.
- **Implementação (Fase 7):** com −10 por dia a equipe inteira ficava exausta na metade de um projeto de 20 dias, mesmo jogando bem. Valores adotados (`TeamDef`): dia trabalhado −5; livre +15; descanso escolhido na daily +25; hora extra −20, saída ×1,5 e salário ×1,5. Faixas e efeitos como acima. "Cansado" aparece na barra de stamina sob o boneco e no texto do estado; a pose própria entrou na Fase 11 (`Pose.Tired`, abaixo de 25).

## Conceito de Kanban
Ritmo sustentável: forçar hoje custa amanhã. A hora extra resolve um prazo e cria bugs e lentidão depois.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Stamina por pessoa com hora extra (escolhida) | Decisão clara e visível | Mais um número por pessoa |
| Cansaço da equipe inteira | Simples | Não permite poupar uma pessoa |

## Consequências
- **Testes:** perda, recuperação, limites 0–100; faixas de efeito; hora extra; reinício entre projetos.
