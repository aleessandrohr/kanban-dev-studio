# Ambiente de desenvolvimento

## Ferramentas
| Ferramenta | Versão / local |
|---|---|
| Unity | **6000.6.9f1** (`C:\Program Files\Unity\Hub\Editor\6000.6.9f1`), URP 2D. Unity CLI (`unity`, em `%LOCALAPPDATA%\Unity\bin`) com o pacote `com.unity.pipeline` para controlar o Editor aberto |
| Pacotes | Input System 1.20 (modo "Input System only"), UGUI 2.6, Test Framework 1.8 (ver `Packages/manifest.json`) |
| .NET SDK | 10 (`dotnet`), usado para formatação e simulações fora da Unity |
| Git | Git for Windows (`C:\Program Files\Git\cmd\git.exe`), com o Git Credential Manager (mesmo login do GitHub do Unity Hub). Identidade global do autor em `%USERPROFILE%\.gitconfig`; o repositório não define nome nem e-mail próprios |
| IDE | Visual Studio 2026 (`Kanban.slnx`) |

## Primeira abertura
1. Unity Hub → Add → esta pasta. A Unity recria `Library/` (demora na primeira vez).
2. Menu **Kanban Dev Studio → Configurar projeto** recria o asset da fase, as cenas `01_Menu`/`02_Game`, Build Settings e Player Settings (`Scripts/Editor/ProjectSetup.cs`).
3. Rodar os testes EditMode (Test Runner ou comando em [build-and-deployment](build-and-deployment.md)).

## O que é versionado
Só `Assets/`, `Packages/`, `ProjectSettings/` e os `.md` (ver `.gitignore`). `Library/`, `Temp/`, `Logs/` e `Builds/` ficam fora.

## Checkpoint
Versão da P2/T3 congelada em `C:\Users\topri\Documents\Unity\Kanban-checkpoint-2026-11-12` e na tag `checkpoint-v1-2026-11-12`.
