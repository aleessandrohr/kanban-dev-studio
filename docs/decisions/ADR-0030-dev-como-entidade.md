# ADR-0030: Dev como entidade atribuída a cartões

- **Status:** Aceito; implementado na Fase 6 (12/11/2026)
- **Data:** 2026-11-12
- **Origem:** usuário (ideias 1, 2, 9–12 dependem disso) + IA (modelo)
- **Relacionado a:** [modelo de domínio](../architecture/domain-model.md), Fase 6

## Contexto
Hoje todo cartão numa coluna de trabalho avança 1 dia por dia, sozinho; os bonecos só desenham as vagas de WIP. Sem pessoas de verdade, realocar, senioridade, stamina, moral e salário não têm onde agir.

## Decisão
- Criar `Developer` (id, nome, senioridade, especialidade, stamina, salário, uso de IA, cartão atual) e `TeamState` (membros, moral) em `Gameplay/Team/`.
- **Cartão em coluna de trabalho só anda com dev atribuído.** Cartão sem dev fica parado e aparece como "esperando gente".
- **Um dev, um cartão.** Até 2 devs no mesmo cartão (*swarming*); o segundo rende metade.
- A vaga de WIP continua sendo da coluna; o dev é quem faz o trabalho dentro dela.
- Trabalho em pontos inteiros: 1 dia de pleno = 10 pontos (`CardDef.work` × 10).
- **Modo clássico:** fase sem `TeamDef` mantém a regra atual. Ele continua **jogável** como Partida rápida ([ADR-0028](ADR-0028-modos-tutorial-campanha-e-avulso.md)), é a base do golden master e é melhorado junto com a refatoração da Fase 3.

## Conceito de Kanban
Visualizar o fluxo (quem trabalha em quê) e limitar o WIP por pessoa: começar mais cartões do que há gente só cria fila.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Dev atribuído a cartão (escolhida) | Cada ideia nova tem onde agir; o jogador vê o gargalo de gente | Muda o `EndDay`, a UI e o `AutoPlayer` |
| Capacidade por coluna (sem pessoas) | Simples | Não permite senioridade, stamina nem realocação individual |

## Consequências
- **Positivas:** base para as Fases 6 e 7; o boneco passa a ser uma pessoa real com estado.
- **Negativas e custos:** atribuir vira mais um passo por dia (a [daily](ADR-0036-daily.md) concentra isso); o `AutoPlayer` precisa atribuir.
- **Testes:** cartão sem dev não anda; atribuição respeita 1 cartão por dev e 2 devs por cartão; swarming rende 1,5×; modo clássico igual ao golden master.
