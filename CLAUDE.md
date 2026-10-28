# Kanban Factory — instruções para o agente

Jogo didático sobre Kanban (trabalho P2/T3 de Engenharia de Software, entrega 30/10/2026).
Documentação da atividade (requisitos, decisões, Scrum, paper): `C:\Users\topri\Documents\Codex\faculdade\engenharia-de-software\t2-p2-kanban-game\`.

## Plataforma
- Unity **6000.6.5f1**, URP 2D, Input System 1.20 (modo "Input System only"), UGUI 2.6, Test Framework 1.8.
- Alvo: **Windows 64 bits, paisagem**, referência 1920x1080 (CanvasScaler, match 0,5). Sem Android, anúncios, IAP ou analytics.
- Git local: versionar só `Assets/`, `Packages/`, `ProjectSettings/` e os `.md` (ver `.gitignore`). O git está em
  `C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\CommonExtensions\Microsoft\TeamFoundation\Team Explorer\Git\cmd\git.exe` (fora do PATH).

## Arquitetura (adaptada de `Documents\Codex\unity\GAME_STANDARD.md` §4)
- `Assets/_Project/Scripts/Gameplay` (asmdef `KanbanFactory.Gameplay`, **sem referência à Unity**): `Board`, `Column`, `Card`,
  `RuleEngine`, `GameState`, `FeedbackLog`, `HintAdvisor`, `AutoPlayer`, `Phase1Content`. Toda regra nova nasce com teste.
- `Scripts/Core`: `PhaseConfig` (ScriptableObject), `GameSession`, `SynthAudioService` (atrás de `IAudioService`), `SessionExporter`.
- `Scripts/UI`: UGUI montada em código (`GameScreen`, `MenuScreen`, `BoardView`, `CardView`, `Hud`, `BottomBar`, `Overlays`, `Theme`).
  A UI **só** chama métodos públicos do `GameState` e reage aos eventos C# dele; nunca altera o modelo direto.
- `Scripts/Editor/ProjectSetup.cs`: recria o asset da fase, as cenas `01_Menu`/`02_Game`, Build Settings e Player Settings.
- Fase nova = novo `PhaseConfig` em `Assets/_Project/Data/` (colunas, WIP, cartões, eventos, dias, orçamento, metas de estrela).
- Zero `Find`/`GetComponent` em `Update`. Tweens em `UI/Tween.cs` (PrimeTween não foi instalado, ver DECISIONS KF-004).

## Identidade visual
- Paleta em `Theme.cs` (grafite, papel manilha, amarelo de segurança, verde/vermelho de sinal). Nada de cor solta no código.
- Fontes OFL em `Assets/_Project/Resources/Fonts` (Big Shoulders, Work Sans, IBM Plex Mono); licenças em `docs/licenses/`.
- Cantos retos, sombra dura deslocada, faixa zebrada só para limite de WIP. Sem emoji, sem gradiente, sem ícones decorativos.
- Todo asset novo entra em `docs/LICENSES.md`.

## Comandos
```
"C:\Program Files\Unity\Hub\Editor\6000.6.5f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults-EditMode.xml
"C:\Program Files\Unity\Hub\Editor\6000.6.5f1\Editor\Unity.exe" -batchmode -quit -projectPath . -buildTarget Win64 -executeMethod KanbanFactory.EditorTools.ProjectSetup.SetupAndBuild
Builds\Windows\KanbanFactory.exe -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 -autoplay -autoshot <pasta>
```
- O batchmode só roda com o Editor fechado para este projeto.
- `-autoplay` faz o jogador automático jogar a fase; `-autoshot` salva capturas e fecha o jogo (verificação do build).
- Registros das partidas (JSON): `%USERPROFILE%\AppData\LocalLow\Equipe Kanban Factory\Kanban Factory\sessions\`.
