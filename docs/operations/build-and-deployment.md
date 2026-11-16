# Como publicar e testar o Kanban Dev Studio no navegador

O alvo principal é **WebGL**: quem for testar (colegas, professor) só abre um link, sem instalar nada.
O build fica em `C:\Users\topri\Documents\Unity\Kanban\Builds\WebGL\` (e compactado em `../outputs/KanbanFactory-WebGL.zip`).
Ele usa Gzip com descompressão no navegador, então funciona em qualquer hospedagem estática, sem configurar o servidor.

> Publicar deixa o jogo público. Faça isso quando a equipe decidir; nada foi publicado ainda.

## Opção 1 — itch.io (mais simples para compartilhar)
1. Crie um projeto em itch.io → *Upload new project*.
2. *Kind of project*: **HTML**. Envie o `KanbanFactory-WebGL.zip`.
3. Marque *This file will be played in the browser*.
4. *Embed options*: tamanho **1600 × 900**, marque *Mobile friendly* (paisagem) e *Fullscreen button*.
5. Visibilidade: **Restricted** ou **Unlisted** para só quem tiver o link (colegas e professor).
6. Copie o link e coloque no formulário de validação.

## Opção 2 — GitHub Pages
1. Crie um repositório (pode ser só para o build) e envie o **conteúdo** de `Builds/WebGL/` (o `index.html` na raiz).
2. *Settings → Pages → Deploy from a branch* (branch `main`, pasta `/`).
3. O jogo fica em `https://<usuario>.github.io/<repositorio>/`.

## Opção 3 — Teste local (sem internet)
O navegador não roda WebGL abrindo o `index.html` direto do disco; é preciso um servidor local.
Sem instalar nada (PowerShell do Windows):
```bash
powershell -ExecutionPolicy Bypass -File "C:\Users\topri\Documents\Unity\Kanban\Tools\serve-webgl.ps1"
```
Depois abra `http://localhost:8137`. Com Python instalado, `python -m http.server 8137 --directory Builds\WebGL` faz o mesmo.

## Ao publicar uma versão nova
- Suba o número em `Assets/_Project/Scripts/Core/GameVersion.cs` (versionamento semântico; `2.0.0-beta.N` durante a reformulação, `2.0.0` depois da Fase 12) e registre no `CHANGELOG.md`. O build copia o número para o Player Settings; o menu mostra no canto e o JSON da partida grava `game_version`.
- Troque o **conteúdo inteiro** do site pelo novo `Builds/WebGL/`, sem manter arquivos soltos de versões anteriores.
- Os arquivos em `Build/` têm nome pelo conteúdo, então um navegador não junta arquivos de versões diferentes.
- O GitHub Pages guarda o `index.html` por até 10 minutos. Quem abrir nesse intervalo pode ver "Não foi possível iniciar o jogo"; o botão **LIMPAR CACHE E RECARREGAR** resolve depois que o site atualizar.

## Modos úteis pela URL
- `?autoplay` — o jogador automático joga a fase inteira (demonstração para a banca ou teste rápido).
- Exemplo: `http://localhost:8137/?autoplay`.

## Registro das partidas (dados para o paper)
No navegador não há pasta de arquivos acessível. Na tela final, o botão **BAIXAR REGISTRO (JSON)** salva o arquivo da partida.
Peça a cada participante que envie esse arquivo junto com o formulário (por exemplo, num campo de upload do Google Forms).

## Requisitos de quem joga
- Computador com navegador atual (Chrome, Edge ou Firefox), mouse e janela larga (paisagem). F11 deixa em tela cheia.
- No celular o jogo abre, mas a interface foi pensada para tela grande; a página avisa isso.

## Comandos de build e teste
Os builds saem sempre no próprio projeto: `Builds\WebGL` e `Builds\Windows\KanbanDevStudio.exe`. Não há mais cópia do projeto (a `KanbanBuild` do [ADR-0013](../decisions/ADR-0013-builds-numa-copia-do-projeto-quando-o-editor-esta.md) saiu).

**Com o Editor aberto (o normal):** pela Unity CLI, no próprio Editor. Os comandos abaixo valem com `--caller plugin --skill unity-cli --project-path .`:

```
unity status --until-ready                                   # Editor conectado e pronto
unity command test run -- --mode editor                      # 324 testes EditMode, ~3 s
unity command test run -- --mode playmode --async_tests true # PlayMode: assíncrono; acompanhe com "unity command test status"
unity command script eval -- --code "KanbanFactory.EditorTools.ProjectSetup.SetupAndBuildWebGL(); return 0;" --timeout 2300000
unity command script eval -- --code "KanbanFactory.EditorTools.ProjectSetup.SetupAndBuild(); return 0;" --timeout 2300000
unity command editor.playmode start                          # jogar no Editor; "editor set_auto_tick" antes, "editor.playmode stop" depois
unity command capture game_view -- --source screen --save_path Shots~/tela.png   # cai em Assets/Shots~, que a Unity não importa e o git ignora
unity command console get -- --tail 50 --level error
```

O `SetupAndBuild*` só fecha a Unity em batchmode; no Editor aberto ele termina e o Editor continua. A falha aparece no console (`[KanbanFactory] Build ... Failed`).

**Com o Editor fechado:** batchmode direto no projeto.

```"C:\Program Files\Unity\Hub\Editor\6000.6.9f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults-EditMode.xml
"C:\Program Files\Unity\Hub\Editor\6000.6.9f1\Editor\Unity.exe" -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod KanbanFactory.EditorTools.ProjectSetup.SetupAndBuildWebGL
"C:\Program Files\Unity\Hub\Editor\6000.6.9f1\Editor\Unity.exe" -batchmode -quit -projectPath . -buildTarget Win64 -executeMethod KanbanFactory.EditorTools.ProjectSetup.SetupAndBuild
powershell -ExecutionPolicy Bypass -File Tools\serve-webgl.ps1
Builds\Windows\KanbanDevStudio.exe -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 -autoplay -autoshot <pasta>
```

- Unity CLI (`unity`, em `%LOCALAPPDATA%\Unity\bin`), com o pacote `com.unity.pipeline` que já vem no projeto: controla um Editor aberto. `unity open . --args "-batchmode -nographics"` abre um Editor sem janela; `unity status --until-ready --project-path .` espera ele ficar pronto; `unity command script eval --code "<C#>" --project-path .` roda C# no Editor; `unity close .` fecha. No PowerShell 5.1, passe o código por variável e sem aspas internas: o PowerShell quebra os argumentos.
- Golden master e simulações sem a Unity: `dotnet run --project Tools/Simulator -- check` (compara) ou `-- write` (regrava os arquivos de `Assets/_Project/Tests/EditMode/Golden`, só para mudança de regra intencional).
- O servidor local abre em http://localhost:8137/ (`?autoplay` para a demonstração). Confira no navegador antes de desligar o servidor.
- Parâmetros: `-facil`/`-dificil`/`-pesadelo` (ou `?facil`/`?dificil`/`?pesadelo`) abrem nessa dificuldade; `-equipe` (ou `?equipe`) abre no modo com equipe; `-escritorio` (ou `?escritorio`) abre direto o escritório; `-autoplay` faz o jogador automático jogar; `-autoshot <pasta>` salva capturas e fecha; `-dragtest` exercita o arrasto.
- Registros das partidas (JSON) no Windows: `%USERPROFILE%\AppData\LocalLow\aleessandrohr\Kanban Dev Studio\sessions\`.