# Kanban Factory — instruções para o agente

Jogo didático sobre Kanban (trabalho P2/T3 de Engenharia de Software, entrega 30/10/2026).
Documentação da atividade (requisitos, decisões, Scrum, paper): `C:\Users\topri\Documents\Codex\faculdade\engenharia-de-software\t2-p2-kanban-game\`.

## Plataforma
- Unity **6000.6.5f1**, URP 2D, Input System 1.20 (modo "Input System only"), UGUI 2.6, Test Framework 1.8.
- Alvo principal: **WebGL** (navegador, paisagem), referência 1920x1080 (CanvasScaler, match 0,5); Windows 64 bits como alternativa. Sem Android, anúncios, IAP ou analytics.
- WebGL: template `Assets/WebGLTemplates/KanbanFactory`, Gzip com descompressão no navegador, JSON baixado por `Assets/_Project/Plugins/WebGL/KanbanFactoryWeb.jslib`. Nada de `System.Threading`, arquivos locais ou `Application.Quit` no caminho do navegador.
- Git local: versionar só `Assets/`, `Packages/`, `ProjectSettings/` e os `.md` (ver `.gitignore`). O git está em
  `C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\CommonExtensions\Microsoft\TeamFoundation\Team Explorer\Git\cmd\git.exe` (fora do PATH).

## Arquitetura (adaptada de `Documents\Codex\unity\GAME_STANDARD.md` §4)
- `Assets/_Project/Scripts/Gameplay` (asmdef `KanbanFactory.Gameplay`, **sem referência à Unity**): `Board`, `Column`, `Card`,
  `RuleEngine`, `GameState`, `FeedbackLog`, `Rewards` (ritmo, dia organizado, medalhas), `HintAdvisor`, `AutoPlayer`, `Phase1Content`, `NightmareContent` (modo Pesadelo). Toda regra nova nasce com teste.
- `Scripts/Core`: `PhaseConfig` (ScriptableObject), `GameSession`, `SynthAudioService` (atrás de `IAudioService`), `SessionExporter`.
- `Scripts/UI`: UGUI montada em código (`GameScreen`, `MenuScreen`, `BoardView`, `CardView`, `Hud`, `BottomBar`, `Overlays`, `Theme`, `Crew`, `WorkerView`).
  A UI **só** chama métodos públicos do `GameState` e reage aos eventos C# dele; nunca altera o modelo direto.
- `Scripts/Editor/ProjectSetup.cs`: recria o asset da fase, as cenas `01_Menu`/`02_Game`, Build Settings e Player Settings.
- Fase nova = novo `PhaseConfig` em `Assets/_Project/Data/` (colunas, WIP, cartões, eventos, dias, orçamento, metas de estrela).
- Zero `Find`/`GetComponent` em `Update`. Tweens em `UI/Tween.cs` (PrimeTween não foi instalado, ver DECISIONS KF-004).

## Identidade visual
- Paleta em `Theme.cs` (grafite, papel manilha, amarelo de segurança, verde/vermelho de sinal). Nada de cor solta no código.
- Fontes OFL em `Assets/_Project/Resources/Fonts` (Big Shoulders, Work Sans, IBM Plex Mono); licenças em `docs/licenses/`.
- Cantos retos, sombra dura deslocada, faixa zebrada só para limite de WIP. Sem emoji, sem gradiente, sem ícones decorativos.
- Equipe em pixel art 16x20 desenhada em `UI/Crew.cs` (escala inteira, filtro Point, contorno grafite): uma pessoa por vaga de WIP. O boneco sempre mostra um estado do jogo (trabalhando, livre, pronto, travado, ausente); nada de personagem só enfeite.
- Todo asset novo entra em `docs/LICENSES.md`.

## Comandos
```
"C:\Program Files\Unity\Hub\Editor\6000.6.5f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults-EditMode.xml
"C:\Program Files\Unity\Hub\Editor\6000.6.5f1\Editor\Unity.exe" -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod KanbanFactory.EditorTools.ProjectSetup.SetupAndBuildWebGL
powershell -ExecutionPolicy Bypass -File Tools\serve-webgl.ps1   (servidor local; abrir http://localhost:8137/?autoplay para a demonstração)
"C:\Program Files\Unity\Hub\Editor\6000.6.5f1\Editor\Unity.exe" -batchmode -quit -projectPath . -buildTarget Win64 -executeMethod KanbanFactory.EditorTools.ProjectSetup.SetupAndBuild
Builds\Windows\KanbanFactory.exe -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 -autoplay -autoshot <pasta>
```
- O batchmode só roda com o Editor fechado para este projeto.
- `-facil`/`-dificil`/`-pesadelo` (ou `?facil`/`?dificil`/`?pesadelo` na URL) abrem o jogo nessa dificuldade.
- `-autoplay` (ou `?autoplay` na URL) faz o jogador automático jogar a fase; `-autoshot <pasta>` salva capturas e fecha; `-dragtest` exercita o arrasto (verificação do build).
- Registros das partidas (JSON): `%USERPROFILE%\AppData\LocalLow\Equipe Kanban Factory\Kanban Factory\sessions\`.
