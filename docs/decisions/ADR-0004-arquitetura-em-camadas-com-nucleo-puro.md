# ADR-0004: Arquitetura em camadas com núcleo puro

- **Status:** Aceito
- **Data:** 2026-10-28
- **Origem:** usuário (componentes pedidos) + IA (divisão em assemblies).
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-003

## Contexto
Motivo: testar as regras em EditMode e trocar a UI sem tocar nas regras (padrão do `MANUAL_CRIACAO_JOGOS.md` e do `GAME_STANDARD.md` §4).

## Decisão
`KanbanFactory.Gameplay` sem referência à Unity (Board, Column, Card, RuleEngine, GameState, FeedbackLog, HintAdvisor); `Core` com `PhaseConfig` (ScriptableObject), áudio e exportação; `UI` em UGUI montada em código e ligada só por eventos C#.

## Consequências
as cenas têm só uma câmera e um objeto raiz; `ProjectSetup` recria cenas e asset.
