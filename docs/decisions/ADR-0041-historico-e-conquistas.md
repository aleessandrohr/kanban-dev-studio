# ADR-0041: Histórico de partidas e conquistas

- **Status:** Aceito
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 3: histórico de jogos jogados, conquistas, o que foi realizado)
- **Relacionado a:** [ADR-0040](ADR-0040-storage-e-save.md), [ADR-0014](ADR-0014-recompensas-por-organizacao-do-quadro.md), Fase 5

## Decisão
- **Histórico:** cada partida terminada vira um `MatchSummary` (data, modo, projeto, dificuldade, estrelas, pontos, entregas, ciclo médio, erros e acertos por conceito). Tela no menu com a lista e a **evolução por conceito** entre partidas.
- **Conquistas:** objetivos que duram entre partidas, diferentes das medalhas (que valem só na partida). Exemplos: primeira entrega sem erro; todas as medalhas numa partida; 3 estrelas no Difícil; projeto sem hora extra; campanha sem empréstimo; dominar os 5 conceitos.
- Conquista bloqueada aparece com o critério visível (como as medalhas hoje).

## Conceito de Kanban
Melhoria contínua: ver a evolução por conceito ao longo do tempo (GameES Q4 e Q6).

## Consequências
- **Testes:** resumo gerado no fim da partida; histórico acumula e respeita o limite; cada conquista desbloqueia uma vez e só quando o critério é cumprido.
