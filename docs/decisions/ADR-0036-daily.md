# ADR-0036: Daily no início de cada dia

- **Status:** Substituído pelo [ADR-0062](ADR-0062-equipe-se-escala-acoes-e-dependencias.md) em 15/11/2026 (a daily saiu; ficou o resumo do fim do dia)
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 2: desenvolver melhor a daily para discutir as tarefas)
- **Relacionado a:** [ADR-0030](ADR-0030-dev-como-entidade.md), [ADR-0038](ADR-0038-caixa-de-dialogo.md), Fase 7

## Decisão
- Novo estado `Daily` antes de cada dia de trabalho (só com equipe).
- A daily **percorre o quadro da direita para a esquerda** (o que está perto de Pronto primeiro), no formato Kanban: o que está pronto para puxar, o que está travado, quem está livre. Não é o formato "o que fiz ontem" do Scrum.
- Cada pessoa aparece com cartão, stamina e um alerta quando cabe ("cansado", "parado há 2 dias", "fora da especialidade").
- Na daily o jogador **atribui, realoca, dá descanso ou hora extra**. Depois vai para o quadro.
- Botão "pular daily" para quem já sabe o que fazer (as atribuições do dia anterior continuam).
- **Implementação (Fase 7):** em vez de um estado novo na máquina da partida, a daily é uma consulta pura (`GameState.BuildDaily` → `DailyBrief`) mais as escolhas do dia (`SetOvertime`, `SetRest`), mostrada pela UI (`DailyOverlay`) no começo de cada dia. Assim eventos, jogador automático e golden master não mudam de fluxo. Atribuir e realocar continuam no quadro. Se um evento abre no começo do dia, a daily aparece depois da decisão.

## Conceito de Kanban
Ciclo de feedback diário focado no fluxo, não nas pessoas: começar pelo trabalho mais perto de ser entregue.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Daily Kanban direita → esquerda (escolhida) | Ensina a cadência certa do Kanban | Uma tela a mais por dia |
| Atribuir direto no quadro, sem daily | Rápido | Perde a cerimônia que a ideia pediu |

## Consequências
- **Testes:** ordem dos itens (direita → esquerda); alertas corretos; pular mantém atribuições.
