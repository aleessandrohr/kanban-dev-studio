# Kanban Dev Studio — instruções para o agente

Jogo didático sobre Kanban (Unity 6000.6.9f1, C#, alvo WebGL). Em reformulação: siga a fase atual do [plano](docs/plans/reformulacao.md).
Leia **só** o documento da tarefa; o índice completo está em [docs/README.md](docs/README.md).

## Para cada tarefa, leia
| Tarefa | Documento |
|---|---|
| Entender camadas e dependências | [architecture/system-architecture.md](docs/architecture/system-architecture.md) |
| Regra nova ou mudança de regra | [product/requisitos.md](docs/product/requisitos.md) e [product/proposta-educativa.md](docs/product/proposta-educativa.md) |
| Escrever ou revisar C# | [standards/code-structure.md](docs/standards/code-structure.md) e [standards/naming-conventions.md](docs/standards/naming-conventions.md) |
| Padrão de projeto (estado, eventos, serviço) | [design/design-patterns.md](docs/design/design-patterns.md) |
| Mecânica nova, curva de conceitos | [design/game-design.md](docs/design/game-design.md) |
| Tela, cor, fonte | [design/visual-identity.md](docs/design/visual-identity.md) |
| Personagem, pose, mentor | [design/personagens.md](docs/design/personagens.md) |
| Texto de tela, botão, fala | [design/guia-de-textos.md](docs/design/guia-de-textos.md) |
| Fechar uma tarefa ou fase | [development/definition-of-done.md](docs/development/definition-of-done.md) e [development/git-and-commit-conventions.md](docs/development/git-and-commit-conventions.md) |
| Algo deu errado no build ou no Editor | [operations/troubleshooting.md](docs/operations/troubleshooting.md) |
| Build, testes, servidor local, publicação | [operations/build-and-deployment.md](docs/operations/build-and-deployment.md) |
| Ferramentas, git, primeira abertura | [operations/development-setup.md](docs/operations/development-setup.md) |
| Validação com pessoas, análise, paper | [product/validacao/protocolo.md](docs/product/validacao/protocolo.md) e `Tools/Validation` |
| Decisão estrutural | [decisions/README.md](docs/decisions/README.md) (novo ADR com o template) |

## Regras que valem sempre
- `Scripts/Gameplay` não referencia a Unity; toda regra nova nasce com teste EditMode.
- A UI só chama métodos públicos do `GameState` e reage aos eventos dele.
- No caminho do navegador: nada de `System.Threading`, arquivos locais ou `Application.Quit`.
- Cor só pela paleta de `Theme.cs`; asset novo entra em `docs/LICENSES.md`.
- Resultado de validação só com dados reais.
- Editor aberto: testes, Play mode e builds pela Unity CLI, no próprio Editor; batchmode só com ele fechado. Builds sempre em `Builds\` do projeto, sem cópia. Git: Git for Windows (`C:\Program Files\Git\cmd\git.exe`), commits com a identidade global do autor; não definir user.name/email no repositório.
- Ao terminar uma tarefa: atualizar o documento afetado e a tabela de situação do plano.
