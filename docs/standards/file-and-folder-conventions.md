# Arquivos e pastas

## Estrutura atual
```
Assets/
├── _Project/                    tudo que é do jogo (separado de pacotes e assets de terceiros)
│   ├── Data/                    assets de dados (PhaseConfig)
│   ├── Plugins/WebGL/           .jslib (ponte com o navegador)
│   ├── Resources/Fonts/         fontes OFL carregadas em tempo de execução
│   ├── Scenes/                  01_Menu, 02_Game
│   ├── Scripts/
│   │   ├── Gameplay/            regras em C# puro (asmdef sem Unity)
│   │   ├── Core/                ponte com a Unity: sessão, áudio, exportação, PhaseConfig
│   │   ├── UI/                  telas e componentes UGUI montados em código
│   │   └── Editor/              ProjectSetup (só no Editor)
│   └── Tests/EditMode/          testes das regras
└── WebGLTemplates/KanbanFactory/ página do build WebGL
Tools/                           scripts de apoio (servidor WebGL local)
docs/                            documentação (ver docs/README.md)
```

## Regras
- **Código novo do jogo só em `Assets/_Project/`.** Pacote ou asset de terceiro fica fora e entra em [LICENSES.md](../LICENSES.md).
- **Cada pasta de `Scripts/` é um assembly** (`.asmdef`). Dependências permitidas: `Core → Gameplay`; `UI → Core, Gameplay`; `Editor → todos`; `Tests.EditMode → Gameplay`. Nenhuma seta ao contrário.
- **Assunto novo do domínio vira subpasta** dentro do assembly quando passar de ~5 arquivos (ex.: `Gameplay/Campaign/`, `Gameplay/Team/` nas Fases 6 e 8).
- **Testes espelham o assunto:** regra em `Gameplay/Team/` → `Tests/EditMode/TeamTests.cs` (ou subpasta igual).
- **PlayMode** (Fase 4) em `Tests/PlayMode/` com asmdef próprio.
- **`Resources/`** só para o que precisa ser carregado por nome em tempo de execução (fontes). O resto é referenciado.
- **Nada versionado em `Library/`, `Temp/`, `Logs/`, `Builds/`** (ver `.gitignore`).
