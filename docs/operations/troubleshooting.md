# Solução de problemas

| Sintoma | Causa | O que fazer |
|---|---|---|
| Batchmode falha com "another Unity instance is running" | O Editor está aberto com este projeto | Fechar o Editor, ou gerar o build numa cópia do projeto ([ADR-0013](../decisions/ADR-0013-builds-numa-copia-do-projeto-quando-o-editor-esta.md)) |
| Configurações de build sumiram depois de fechar o Editor | O Editor sobrescreveu `ProjectSettings` | Menu **Kanban Factory → Configurar projeto** recria tudo (`ProjectSetup.cs`) |
| Jogo publicado não carrega logo após uma publicação | `index.html` em cache aponta para arquivos já removidos | Esperar até 10 minutos; o template recupera o cache ao iniciar ([ADR-0018](../decisions/ADR-0018-arquivos-do-webgl-com-nome-pelo-conteudo.md)) |
| Build WebGL abre em branco localmente | Aberto direto do disco (`file://`) | Usar `Tools\serve-webgl.ps1` e abrir http://localhost:8137/ |
| Botão "Baixar registro" não aparece no Windows | No desktop o JSON é gravado em pasta, não baixado | Ver `%USERPROFILE%\AppData\LocalLow\Equipe Kanban Factory\Kanban Factory\sessions\` |
| `dotnet format` diz "Formatted 0 of 0 files" | Caminho passado com `--include` em vez de pasta | Usar `dotnet format whitespace Assets/_Project --folder` ([lint-and-format](../standards/lint-and-format.md)) |
| `git` não é reconhecido | O git está fora do PATH | Usar o caminho completo de [development-setup](development-setup.md) |
| Primeira abertura demora muito | A Unity está recriando `Library/` | Normal na cópia de checkpoint ou num clone novo |
