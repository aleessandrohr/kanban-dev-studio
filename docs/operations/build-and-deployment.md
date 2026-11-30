# Como publicar e testar o Kanban Dev Studio no navegador

O alvo principal é **WebGL**: quem for testar (colegas, professor) só abre um link, sem instalar nada.
O build fica em `C:\Users\topri\Documents\Unity\Kanban\Builds\WebGL\`. Ao preparar um ZIP para distribuição, salve-o também em `C:\Users\topri\Documents\Unity\Kanban\Builds\`.
Ele usa Gzip com descompressão no navegador, então funciona em qualquer hospedagem estática, sem configurar o servidor.

O [site público do Kanban Dev Studio](https://aleessandrohr.github.io/kanban-dev-studio/) usa o GitHub Pages da `main`, com os arquivos do WebGL na raiz do repositório.

## Opção 1 — itch.io (mais simples para compartilhar)
1. Crie um projeto em itch.io → *Upload new project*.
2. *Kind of project*: **HTML**. Compacte o conteúdo de `Builds/WebGL/`, com o `index.html` na raiz do ZIP, e envie o arquivo.
3. Marque *This file will be played in the browser*.
4. *Embed options*: tamanho **1600 × 900**, marque *Mobile friendly* (paisagem) e *Fullscreen button*.
5. Visibilidade: **Restricted** ou **Unlisted** para só quem tiver o link (colegas e professor).
6. Copie o link e coloque no formulário de validação.

## Opção 2 — GitHub Pages
1. Gere o WebGL. `ProjectSetup.BuildWebGL()` copia `index.html`, `Build/` e `TemplateData/` para a raiz.
2. Confira os arquivos referenciados pelo `index.html` e inclua a cópia da raiz no commit de publicação. Envie o commit com `git push origin main`.
3. Depois do deploy, confira se o `index.html` público serve a versão e os nomes de arquivos esperados.

## Opção 3 — Teste local (sem internet)
O navegador não roda WebGL abrindo o `index.html` direto do disco; é preciso um servidor local.
Sem instalar nada (PowerShell do Windows):
```bash
powershell -ExecutionPolicy Bypass -File "C:\Users\topri\Documents\Unity\Kanban\Tools\serve-webgl.ps1"
```
Depois abra `http://localhost:8137`. Com Python instalado, `python -m http.server 8137 --directory Builds\WebGL` faz o mesmo.

## Ao publicar uma versão nova
- Atualize `Assets/_Project/Scripts/Core/GameVersion.cs`, alinhe a versão em Player Settings e registre no `CHANGELOG.md`. O menu exibe a versão e os registros de partida gravam `game_version`.
- Troque o **conteúdo inteiro** do site pelo novo `Documents\Unity\Kanban\Builds\WebGL\`, sem manter arquivos soltos de versões anteriores.
- Os arquivos em `Build/` têm nome pelo conteúdo, então um navegador não junta arquivos de versões diferentes.
- O GitHub Pages guarda o `index.html` por até 10 minutos. Quem abrir nesse intervalo pode ver "Não foi possível iniciar o jogo"; o botão **LIMPAR CACHE E RECARREGAR** resolve depois que o site atualizar.

## Modos úteis pela URL
- `?autoplay` — o jogador automático joga a fase inteira (demonstração para a banca ou teste rápido).
- Exemplo: `http://localhost:8137/?autoplay`.

## Registro das partidas (dados para o paper)
A versão pública retirou o botão de exportação JSON da tela final no WebGL. Para uma coleta que exija JSON, use o build Windows e os registros locais em `sessions/`.

## Requisitos de quem joga
- Computador com navegador atual (Chrome, Edge ou Firefox), mouse e janela larga (paisagem). F11 deixa em tela cheia.
- No celular o jogo abre, mas a interface foi pensada para tela grande; a página avisa isso.

## Comandos de build e teste
Os builds saem sempre em `C:\Users\topri\Documents\Unity\Kanban\Builds`: `WebGL` e `Windows\KanbanDevStudio.exe`. Não há mais cópia do projeto (a `KanbanBuild` do [ADR-0013](../decisions/ADR-0013-builds-numa-copia-do-projeto-quando-o-editor-esta.md) saiu).

**Fluxo principal de testes.** Use a Unity CLI para rodar EditMode e PlayMode no Unity Editor. Execute os comandos da raiz em PowerShell, com o Editor aberto e fora do modo Play. Use a Game View para inspeções visuais e reproduções pontuais.

```powershell
./Tools/Agent/validate.ps1 -Mode Golden
./Tools/Agent/validate.ps1 -Mode EditMode -Filter CampaignFlowTests
./Tools/Agent/validate.ps1 -Mode PlayMode -Filter BoardFlowTests
```

O filtro é opcional. O comando mostra a versão, a revisão, o total e os primeiros erros, com saída completa em `Logs/`. O Golden complementa a validação com cenários de referência das regras. Use o executável e o navegador para conferir o que depende do build, como entrada do mouse, foco, persistência e diferenças de renderização.

**Build com o Editor aberto.** Use as cenas atuais com `ProjectSetup.BuildWebGL()` e `ProjectSetup.Build()`. Reserve `SetupAndBuild*` para configurar ou regenerar cenas intencionalmente. Confira a versão em Player Settings e o resultado do build da execução no console.

```
unity recompile                                              # carrega as mudanças locais, inclusive GameVersion
unity status --until-ready                                   # Editor conectado e pronto
unity command script eval --timeout 1200 -- --code "KanbanFactory.EditorTools.ProjectSetup.BuildWebGL(); return 0;"
unity command script eval --timeout 1200 -- --code "KanbanFactory.EditorTools.ProjectSetup.Build(); return 0;"
unity command editor.playmode start                          # jogar no Editor; "editor set_auto_tick" antes, "editor.playmode stop" depois
unity command capture game_view -- --source screen --save_path Shots~/tela.png   # cai em Assets/Shots~, que a Unity não importa e o git ignora
unity command console get -- --tail 50 --level error
```

O `SetupAndBuild*` só fecha a Unity em batchmode; no Editor aberto ele termina e o Editor continua. A falha aparece no console (`[KanbanFactory] Build ... Failed`).

**Com o Editor fechado:** batchmode direto no projeto.

```powershell
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.6.9f1\Editor\Unity.exe'
Start-Process $editor -ArgumentList '-batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults-EditMode.xml' -Wait -WindowStyle Hidden
Start-Process $editor -ArgumentList '-batchmode -quit -projectPath . -buildTarget WebGL -executeMethod KanbanFactory.EditorTools.ProjectSetup.BuildWebGL' -Wait -WindowStyle Hidden
Start-Process $editor -ArgumentList '-batchmode -quit -projectPath . -buildTarget Win64 -executeMethod KanbanFactory.EditorTools.ProjectSetup.Build' -Wait -WindowStyle Hidden
powershell -ExecutionPolicy Bypass -File Tools\serve-webgl.ps1
.\Builds\Windows\KanbanDevStudio.exe -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 -autoplay -autoshot 'C:\caminho\das\capturas'
```

- Unity CLI (`unity`, em `%LOCALAPPDATA%\Unity\bin`), com o pacote `com.unity.pipeline` que já vem no projeto: controla um Editor aberto. `unity open . --args "-batchmode -nographics"` abre um Editor sem janela; `unity status --until-ready --project-path .` espera ele ficar pronto; `unity command script eval --code "<C#>" --project-path .` roda C# no Editor; `unity close .` fecha. No PowerShell 5.1, passe o código por variável e sem aspas internas: o PowerShell quebra os argumentos.
- Golden master e simulações sem a Unity: `dotnet run --project Tools/Simulator -- check` (compara) ou `-- write` (regrava os arquivos de `Assets/_Project/Tests/EditMode/Golden`, só para mudança de regra intencional).
- O servidor local abre em http://localhost:8137/ (`?autoplay` para a demonstração). Confira no navegador antes de desligar o servidor.
- Parâmetros: `-facil`/`-dificil`/`-pesadelo` (ou `?facil`/`?dificil`/`?pesadelo`) abrem nessa dificuldade; `-equipe` (ou `?equipe`) abre no modo com equipe; `-escritorio` (ou `?escritorio`) abre direto o escritório; `-autoplay` faz o jogador automático jogar; `-autoshot <pasta>` salva capturas e fecha; `-dragtest` exercita o arrasto.
- Registros das partidas (JSON) no Windows: `%USERPROFILE%\AppData\LocalLow\aleessandrohr\Kanban Dev Studio\sessions\`.
