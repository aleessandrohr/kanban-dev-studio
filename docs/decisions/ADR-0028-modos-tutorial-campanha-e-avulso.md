# ADR-0028: Modos Tutorial, Partida rápida (Clássico) e Campanha

- **Status:** Aceito (revisado em 2026-11-12: o Avulso virou a Partida rápida com o modo clássico); implementado na Fase 9 (12/11/2026)
- **Data:** 2026-11-12
- **Origem:** usuário (tutorial guiado com mentor; campanha "enfrentando a empresa sozinho"; manter o modo clássico jogável e melhorá-lo)
- **Relacionado a:** [proposta educativa](../product/proposta-educativa.md), [ADR-0030](ADR-0030-dev-como-entidade.md), Fases 3, 9 e 12

## Contexto
O RF-03 decidiu "aprender errando, sem tutorial longo" (GameES Q3). O pedido agora inclui tutoriais. A validação em sala precisa de partidas comparáveis com a versão da P2/T3. O jogo atual já ensina o quadro com 4 dificuldades e foi o que a equipe apresentou.

## Decisão
O menu tem três modos, numa escada **clássico → equipe → campanha**:

| Modo | O que é |
|---|---|
| **Tutorial** | Projetos curtos e guiados, um conceito por vez, com o **mentor** em caixa de diálogo estilo RPG. Começa no quadro clássico e depois apresenta a equipe. Pode ser repetido. |
| **Partida rápida (Clássico)** | O jogo da P2/T3, com as 4 dificuldades e a regra clássica (sem equipe). Com semente fixa, serve para a validação em sala e é comparável com a versão anterior. É o primeiro modo refeito no padrão novo (Fase 3). |
| **Campanha** | Empresa com equipe, projetos, banco e ranking, sem mentor. Continuam a explicação do erro (RF-03), as políticas visíveis no quadro e o botão de dica (RF-07). |

No primeiro acesso, o menu sugere o Tutorial; os outros modos ficam liberados.
- **Implementação (Fase 9):** menu com TUTORIAL, PARTIDA RÁPIDA e CAMPANHA; no primeiro acesso o Tutorial fica em destaque. Tutorial com 3 lições (fluxo, limite de WIP, equipe e gargalo) em `TutorialContent`, acompanhadas por `TutorialRun`, que só avança quando o objetivo do passo é cumprido. A Partida rápida ganhou o botão de semente (`SEMENTE 2026` para a validação em sala; `?semente=N` ou `-semente N` escolhem outra), registrada no JSON da sessão.

## Conceito de Kanban
Todos; o Tutorial apresenta cada prática no projeto que a usa, e a Partida rápida cobra o quadro sem distrações.

## Consequências
- **Positivas:** concilia Q3 com tutoriais; validação reprodutível e comparável; o jogo atual continua jogável e melhora junto com a base.
- **Negativas e custos:** dois caminhos de regra (clássico e com equipe) para manter testados.
- **Testes:** Partida rápida com a mesma semente gera o mesmo resultado (golden master); tutorial avança só após a ação guiada.
