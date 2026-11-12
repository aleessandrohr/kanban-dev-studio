# Arquitetura do sistema

Estado atual (versão da Fase 1). O modelo de domínio da reformulação entra em `domain-model.md` na Fase 2 do [plano](../plans/reformulacao.md).

## Plataforma
- Alvo principal **WebGL** (navegador, paisagem), referência 1920x1080 (CanvasScaler, match 0,5); Windows 64 bits como alternativa offline ([ADR-0012](../decisions/ADR-0012-webgl-como-alvo-principal.md)). Sem Android, anúncios, IAP ou analytics.
- WebGL: template `Assets/WebGLTemplates/KanbanFactory`, Gzip com descompressão no navegador, JSON baixado por `Assets/_Project/Plugins/WebGL/KanbanFactoryWeb.jslib`. No caminho do navegador: nada de `System.Threading`, arquivos locais ou `Application.Quit`.

## Camadas ([ADR-0004](../decisions/ADR-0004-arquitetura-em-camadas-com-nucleo-puro.md))
| Assembly / pasta | Responsabilidade | Depende de |
|---|---|---|
| `Scripts/Gameplay` (`KanbanFactory.Gameplay`) | Regras em C# puro, **sem referência à Unity**: `Board`, `Column`, `Card`, `RuleEngine`, `GameState`, `FeedbackLog`, `Rewards`, `HintAdvisor`, `AutoPlayer`, `Phase1Content`, `NightmareContent`, `Definitions` | nada |
| `Scripts/Core` (`KanbanFactory.Core`) | `PhaseConfig` (ScriptableObject), `GameSession`, `SynthAudioService` atrás de `IAudioService`, `SessionExporter` | Gameplay, Unity |
| `Scripts/UI` (`KanbanFactory.UI`) | UGUI montada em código: `GameScreen`, `MenuScreen`, `BoardView`, `ColumnView`, `CardView`, `Hud`, `BottomBar`, `Overlays`, `Theme`, `Crew`, `WorkerView`, `Tween` | Core, Gameplay |
| `Scripts/Editor` | `ProjectSetup`: recria asset da fase, cenas, Build e Player Settings | todos |
| `Tests/EditMode` | Testes das regras | Gameplay |

## Regras de dependência
- A UI **só** chama métodos públicos do `GameState` e reage aos eventos C# dele (`Changed`, `MoveResolved`, `EventRaised`, `EventResolved`, `DayEnded`, `Ended`, `HintShown`); nunca altera o modelo direto.
- Toda regra nova nasce com teste EditMode.
- Fase nova = novo `PhaseConfig` em `Assets/_Project/Data/` (colunas, WIP, cartões, eventos, dias, orçamento, metas de estrela).
- Zero `Find`/`GetComponent` em `Update`. Tweens em `UI/Tween.cs` ([ADR-0005](../decisions/ADR-0005-sem-primetween-tween-proprio.md)).

## Fluxo de uma partida
`GameState` (dividido em `GameState.cs`, `.Day`, `.Risk`, `.Events`, `.Result`) é uma máquina de estados: Briefing → Playing (⇄ Event) → Result. `TryMove` valida no `RuleEngine` e pontua; `EndDay` faz a equipe trabalhar, cobra o custo, sorteia riscos e contratempos e checa eventos; `Finish` aplica bônus e medalhas e monta o `GameResult`. O `FeedbackLog` registra tudo e vira o JSON da partida.
