# Solução de problemas

| Sintoma | Causa | O que fazer |
|---|---|---|
| Batchmode falha com "another Unity instance is running" | O Editor está aberto com este projeto | Fechar o Editor, ou gerar o build numa cópia do projeto ([ADR-0013](../decisions/ADR-0013-builds-numa-copia-do-projeto-quando-o-editor-esta.md)) |
| Configurações de build sumiram depois de fechar o Editor | O Editor sobrescreveu `ProjectSettings` | Menu **Kanban Dev Studio → Configurar projeto** recria tudo (`ProjectSetup.cs`) |
| Jogo publicado não carrega logo após uma publicação | `index.html` em cache aponta para arquivos já removidos | Esperar até 10 minutos; o template recupera o cache ao iniciar ([ADR-0018](../decisions/ADR-0018-arquivos-do-webgl-com-nome-pelo-conteudo.md)) |
| Build WebGL abre em branco localmente | Aberto direto do disco (`file://`) | Usar `Tools\serve-webgl.ps1` e abrir http://localhost:8137/ |
| Botão "Baixar registro" não aparece no Windows | No desktop o JSON é gravado em pasta, não baixado | Ver `%USERPROFILE%\AppData\LocalLow\aleessandrohr\Kanban Dev Studio\sessions\` |
| `dotnet format` diz "Formatted 0 of 0 files" | Caminho passado com `--include` em vez de pasta | Usar `dotnet format whitespace Assets/_Project --folder` ([lint-and-format](../standards/lint-and-format.md)) |
| `git` não é reconhecido | O git está fora do PATH | Usar o caminho completo de [development-setup](development-setup.md) |
| Primeira abertura demora muito | A Unity está recriando `Library/` | Normal na cópia de checkpoint ou num clone novo |
| Build WebGL falha com "Fatal error in Unity CIL Linker" / "unable to open output file" em `Library/Bee` | O **Acesso Controlado a Pastas** do Windows Defender impede `UnityLinker.exe` e `clang.exe` de gravar dentro de `Documentos` (eventos 1123 no log do Defender) | Ou a pessoa dona da máquina libera esses executáveis em Segurança do Windows → Proteção contra ransomware → Permitir um aplicativo; ou gerar o build numa cópia fora de `Documentos` (`C:\Users\<usuário>\AppData\Local\KanbanBuild`) e copiar `Builds\WebGL` de volta ([ADR-0013](../decisions/ADR-0013-builds-numa-copia-do-projeto-quando-o-editor-esta.md)) |
| Batchmode na cópia `AppData\Local\KanbanBuild` falha com `CS2011: Error opening response file` em `Library/Bee` | Rodando a partir do app do Claude (pacote MSIX), o `AppData\Local` é virtualizado: o que o agente copia vai para `AppData\Local\Packages\Claude_…\LocalCache`, e a Unity lê a pasta real | Gerar a cópia em `C:\Users\<usuário>\KanbanBuild`, fora de `AppData` e de `Documentos` |
| `dotnet run --project Tools/Simulator -- write` falha ao gravar em `Assets/` | Mesmo bloqueio, para o `dotnet.exe` | Gravar numa pasta fora de `Documentos` (`-- write <pasta>`) e copiar os JSON para `Tests/EditMode/Golden` |
