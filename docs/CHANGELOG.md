# Changelog — Kanban Factory

## 2026-10-28 — Fase 1 (MVP)
Realizado:
- Git local iniciado (commit base do template 2D URP, Unity 6000.6.5f1).
- Núcleo em C# puro (`KanbanFactory.Gameplay`): `Board`, `Column`, `Card`, `RuleEngine` (ordem das colunas, etapa pulada, definição de pronto, WIP), `GameState` (Briefing → Jogando ⇄ Evento → Resultado, dia, orçamento, pontuação, estrelas), `FeedbackLog` (tally por conceito e JSON), `HintAdvisor`, `AutoPlayer`, conteúdo da Fase 1 (9 cartões + 1 urgente, 3 eventos).
- `PhaseConfig` (ScriptableObject), áudio sintetizado atrás de `IAudioService`, exportação do JSON da partida.
- UI em UGUI montada em código: menu, briefing, quadro com arrasto e encaixe, duplo clique, destaque verde/vermelho da coluna, HUD e faixa de métricas, barra de feedback e de evento, dica contada, tela final com estrelas, resultado por conceito e "Jogar de novo".
- `ProjectSetup` (menu "Kanban Factory") recria o asset da fase, as cenas `01_Menu`/`02_Game`, Build Settings e Player Settings, e gera o build Windows.
- 29 testes EditMode (`RuleEngineTests`, `GameStateTests`, `FeedbackLogTests`).
- `CLAUDE.md`, `docs/ONE_PAGER.md`, `docs/LICENSES.md`, licenças OFL em `docs/licenses/`.

Conferido:
- Compilação de todo o código contra as DLLs da Unity 6000.6.5f1 com `dotnet build` (0 erros).
- 29/29 testes passando num runner .NET com o `nunit.framework` da Unity.
- Test Runner da Unity (batchmode, EditMode): 29/29 passando.
- Build Windows x64 (Mono) gerado: `Builds/Windows/KanbanFactory.exe`, 101 MB.
- Build jogado do menu ao resultado com `-autoplay -dragtest -autoshot`: fim "todos entregues", 3 estrelas, JSON salvo; arrasto inválido (Backlog → Desenv.) recusado com erro e arrasto válido (Backlog → A Fazer) aceito. Os outros dois finais (prazo, orçamento) são cobertos por testes.
- Ajustes visuais após revisar as capturas: tooltip de cartão some quando o quadro muda, faixa de métricas com fundo, texto de WIP do briefing, linhas de conceito da tela final com % e contagem abaixo do nome.

Limites:
- O Editor do usuário estava aberto com o projeto; testes e build rodaram numa cópia do projeto (mesmos GUIDs). As cenas, o asset da fase e `ProjectSettings` gerados foram copiados de volta. Se o Editor sobrescrever `ProjectSettings` ao fechar, rode o menu **Kanban Factory → Configurar projeto**.
- Os 3 "erros" informados no resumo do build vêm de caminhos longos demais (MAX_PATH) na pasta da cópia, em `Library/PackageCache`, e não afetaram o player.
- Nenhuma pessoa jogou o build ainda (validação pendente).
