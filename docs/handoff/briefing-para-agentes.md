# Briefing de handoff: Kanban Dev Studio

Para um agente (ou pessoa) que vai entrar no projeto, revisar, priorizar e escalar o jogo. Estado em **19/11/2026, versão 2.0.0-beta.53, commit `e71b36b`**.

Registro histórico da beta.53. As instruções vigentes estão no [AGENTS.md](../../AGENTS.md) e o estado da execução está no [plano de polimento](../plans/polimento-e-validacao.md).

---

## 1. O que é o jogo
Jogo didático sobre **Kanban e Engenharia de Software**, em pt-BR, feito em Unity 6000.6.9f1 (C#, uGUI, 2D), com WebGL como alvo principal e Windows como alvo secundário. Linux (Mono) fica para o lançamento.

**Loop principal (campanha):**
1. O jogador funda um estúdio.
2. No escritório, aceita contratos no mural (segura, no tamanho, ambiciosa).
3. Joga cada projeto num **quadro Kanban** (Backlog, A Fazer, Desenvolvimento, Code Review, Testes, Pronto, Deploy) com uma equipe. Cada pessoa tem senioridade, energia, moral, traço, XP e salário mensal.
4. O projeto paga por **marcos** (parcela ao fechar cada camada; com atraso, 80%).
5. Entre os projetos, o jogador cuida do escritório: contrata, demite, treina, compra melhorias, pega empréstimo, manda gente para o café e acompanha o ranking de mercado.

**Outros modos:** tutorial com o mentor Téo, partida avulsa (fase 1 e Pesadelo) e quatro dificuldades.

**O que o jogo ensina:**
- limite de WIP e fluxo puxado;
- revisão e teste;
- custo de bug;
- ritmo sustentável;
- daily;
- IA que acelera mas gera bug sem revisão;
- dívida e juros;
- dependências entre entregas;
- priorização da fila;
- event sourcing (o diário de jogadas).

**Público:** estudantes. Há um protocolo de validação com pessoas pronto (fase 12), mas **as rodadas com pessoas ainda não foram feitas**. Não invente resultado de validação.

## 2. Onde está cada coisa
| Área | Caminho |
|---|---|
| Regras (sem Unity, 100% testável) | `Assets/_Project/Scripts/Gameplay/`, com `GameState.*.cs` em partials, `Board`, `RuleEngine`, `Office/` (Company, Contract, Tools, Bank), `Team/` (Hiring, TeamState, traços), `Text/` (GameText), `Tutorial/`, `Progress/` |
| Serviços Unity (save, áudio, textos, sessão) | `Assets/_Project/Scripts/Core/` (`CompanyStore`, `Storage/` com PlayerPrefs no navegador e arquivo no Windows, `Texts`, `Music`, `AudioService`, `GameVersion`) |
| Telas (uGUI montada por código, sem prefabs de UI) | `Assets/_Project/Scripts/UI/`: `GameScreen` (quadro), `OfficeScreen`, `MenuScreen`, painéis, `Theme.cs` (paleta), `Crew.cs` e `OfficeProps.cs` (pixel art gerada por código) |
| Textos de tela | `Assets/_Project/Resources/Text/pt-BR/*.txt`, um arquivo por área (comum, menu, escritorio, pessoas, mentor, quadro, eventos, cartoes, resultado), no formato `area.item<TAB>texto` |
| Setup e build do Editor | `Assets/_Project/Scripts/Editor/ProjectSetup.cs` (`SetupAndBuildWebGL()`, `SetupAndBuild()`) |
| Testes | `Assets/_Project/Tests/EditMode/` (cerca de 40 arquivos, 399 testes) e `PlayMode/` (14: smoke e `LayoutTests`) |
| Golden master | `Assets/_Project/Tests/EditMode/Golden/` (33 partidas gravadas) e `Tools/Simulator` (dotnet, roda as regras sem Unity) |
| Validação com pessoas | `Tools/Validation`, `docs/product/validacao/` |
| Scripts de apoio do agente | `Tools/Agent/` (seção 5) |
| Builds | `C:\Users\topri\Documents\Unity\Kanban\Builds\WebGL` e `...\Builds\Windows` |

O código tem cerca de 20 mil linhas em `Scripts/`.

## 3. Documentação (o modelo a seguir)
- **ADR por decisão:** `docs/decisions/ADR-NNNN-*.md`, do 0001 ao 0082, com índice em `docs/decisions/README.md`. Todo ADR tem: Status, Data, Origem (o pedido do usuário citado), Contexto, Decisão, Conceitos ensinados e Consequências.
- **CHANGELOG:** `docs/CHANGELOG.md`, uma seção por beta.
- **Planos:** `docs/plans/`. O plano-mestre é `reformulacao.md` (fases 0 a 13); os pedidos em lote estão em `ajustes-parte-2` a `ajustes-parte-6.md`, cada um com a tabela "Situação".
- **Requisitos:** `docs/product/requisitos.md` (RF-01 a RF-58).
- **Design:** `game-design.md`, `visual-identity.md`, `personagens.md`, `guia-de-textos.md` (a voz do jogo: frases curtas, humor leve, sem gênero presumido).
- **Pesquisa:** `docs/pesquisa/reports/Mecânicas de jogos de estúdio.md`. Cobre Game Dev Tycoon, Software Inc., Mad Games Tycoon, jogos de Kanban como getKanban e Featureban, balanceamento de tycoon e trilha sonora. **É a melhor fonte de ideias para escalar o jogo.** O Game Dev Tycoon é só referência: não copiar nome, arte, textos nem a estrutura.

## 4. Regras que não podem ser quebradas
Do CLAUDE.md e do que o usuário pediu ao longo do projeto:
1. **Gameplay sem Unity.** Toda regra nova nasce com teste EditMode.
2. **Limites da UI.** A UI só chama métodos públicos do `GameState`, ou da `Company` no escritório, e reage aos eventos.
3. **Caminho do navegador.** Nada de `System.Threading`, arquivos locais nem `Application.Quit`.
4. **Paleta e assets.** Cor só de `Theme.cs`. Asset novo entra em `docs/LICENSES.md`.
5. **Textos.** Todo texto de tela entra na central de textos. Um teste de lint falha com literal de tela no código, e `TextTableTests` confere as chaves usadas e as que sobram.
6. **Golden master.**
   - Tem de passar.
   - Se a regra mudar de propósito, regrave com `dotnet run --project Tools/Simulator -- write` e explique no commit o que mudou e por quê.
   - Mudança só de texto: confira com `Tools/Agent/goldendiff.pl`.
7. **Editor aberto.**
   - Testes, Play mode e builds rodam pela Unity CLI, no próprio Editor.
   - Batchmode só com o Editor fechado.
   - Builds só em `C:\Users\topri\Documents\Unity\Kanban\Builds`.
   - Não feche nem mate processos do usuário.
8. **Teste no navegador.**
   - Antes de dar como pronto, teste a WebGL no navegador interno: `preview_start kanban-webgl`.
   - Depois, pare o servidor e feche a aba.
   - Nunca use computer-use na tela do usuário.
9. **Git.**
   - Commits com a identidade global do usuário (Git for Windows), sem definir user.name ou user.email no repositório.
   - A mensagem termina com o trailer `Co-Authored-By`.
   - O commit é feito por grupo de trabalho, depois de testes, builds e teste no navegador.
10. **Nunca commitar:**
    - `ProjectSettings/Packages/com.unity.learn.iet-framework/Settings.json`;
    - as mudanças que o Editor faz sozinho em `Packages/manifest.json`, `packages-lock.json`, `EditorBuildSettings.asset` e `ProjectSettings.asset`;
    - `ProjectSettings/Packages/com.unity.ai.assistant/`;
    - cenas regravadas pelo Editor (`Scenes/*.unity`) e `Phase01_SistemaAcademico.asset`, a menos que a mudança seja intencional;
    - `Assets/_Recovery`.
11. **Privacidade.** Não enviar o e-mail do usuário a serviços externos.
12. **Idioma.** As mensagens ao usuário são em português.

Cada tarefa fecha com: ADR (novo ou revisão), CHANGELOG, `GameVersion` +1 beta, tabela de situação do plano, testes EditMode e PlayMode, golden master, builds WebGL e Windows, teste no navegador e commit.

## 5. Ferramentas de trabalho (`Tools/Agent/`)
Copiadas da sessão anterior, todas com o caminho do projeto fixo dentro delas.

| Script | Para quê |
|---|---|
| `t.sh [filtro]` | Recompila no Editor aberto e roda os EditMode; mostra o resumo e as falhas |
| `pt.sh [filtro]` | Roda os PlayMode de forma assíncrona. O grep de status não é confiável: leia o resumo com `unity command test status --result-only` |
| `play.ps1 -shot X [-noStart]` | Entra no Play e salva uma captura em `Assets/Shots~/X.png`, listando os erros do console |
| `click.ps1 -name Botao` | Clica num botão visível pelo nome e lista os botões da cena |
| `game.ps1 "corpo C#"` | Roda C# com `s` = o `GameState` da tela de jogo |
| `eval.ps1 "C#"` | Roda C# no Editor |
| `keys.ps1` | Acha textos mostrando "[chave.faltando]" na cena |
| `gallery.ps1` | Galeria de sprites gerados |
| `sim.sh "Facil,Normal" 20` | Simula N sementes por dificuldade (entregas, dia médio, reprovações, bugs) |
| `goldendiff.pl velho novo` | Confere se só campos de texto mudaram no golden |
| `apply-texts.pl area.txt edicoes.txt [chaves a remover]` | Troca e acrescenta textos num arquivo de área |

**Builds:** por `unity command script eval --timeout 1200`, chamando `KanbanFactory.EditorTools.ProjectSetup.SetupAndBuildWebGL()` e depois `SetupAndBuild()`. Para conferir a versão no Windows: `grep -caP "b\x00e\x00t\x00a\x00\.\x00N\x00N" Builds/Windows/*_Data/Managed/KanbanFactory.Core.dll`.

**Armadilhas conhecidas:**
- **Testes e Play.** Os testes travam se o Editor estiver em Play: pare o Play antes.
- **MemoryStorage.** Os PlayMode trocam o storage por `MemoryStorage`, e ele continua valendo no Play seguinte do Editor. Um save feito ali some ao recompilar. Isso não é bug do jogo.
- **Delegates no Play.** Entre no Play só com o Editor já compilado, ou os delegates se perdem.
- **Perl e acentos.** Perl com `-CSD` e texto acentuado literal gera mojibake. Edite os bytes sem utf8, ou use a ferramenta de edição.
- **Arrasto sintético.** Arrastos sintéticos não chegam ao canvas Unity no navegador. O arrasto de cartão só é testável pela regra ou à mão.
- **Comandos parados.** Não deixe `cat` ou outro comando esperando stdin.

## 6. Arquitetura em uma página
- **`GameState`** (partials por assunto) é a fonte da verdade do quadro.
  - Cada ação pública começa com `Record(...)` no **diário** (`GameState.Journal.cs`).
  - Com a semente fixa do contrato (`CompanyData.boardSeed`), `Company.ResumeProject()` refaz o quadro repetindo o diário.
  - **Toda ação nova do jogador no quadro precisa entrar no diário e no `Replay`**, senão ela some ao voltar do escritório. Ver ADR-0082 e `JournalTests`.
- **`Company`** é a fonte da verdade da campanha: caixa, equipe, contrato aberto, banco, melhorias e ranking. Ela é salva em JSON pelo `CompanyStore`, e cada mudança de formato precisa de migração (`economyReady` e outras).
- **Economia** (ADR-0079):
  - salários mensais: júnior 4.200, pleno 7.980, sênior 13.650, tech lead 17.850;
  - mês de 21 dias úteis;
  - escala 2,5 vezes nos valores fixos da campanha.
- **Textos** (ADR-0078):
  - `GameText.Get`, `Format`, `Plural` e `Has`;
  - o `Core` instala a tabela antes da primeira cena;
  - os testes leem os arquivos do disco.
- **Visual** (ADR-0080):
  - `Looks` dá a cada pessoa uma aparência determinística pela semente;
  - `Crew` e `OfficeProps` desenham os pixels;
  - `LayoutTests` confere texto vazando em 1024×768, 1280×720 e 1920×1080.
- **Mentor:** `MentorGuide` (falas por gatilho) e `MentorTour` (tour com destaque; PULAR TOUR pula a fila toda).

## 7. Histórico recente (esta sessão)
| Versão | Commit | O que entrou |
|---|---|---|
| beta.46 | 4725d2f | Uma pessoa por cartão, marcos de entrega e mapa do projeto, contratos sem compra obrigatória |
| beta.47 | 683998c | Central de textos por área (1.552 textos migrados) |
| beta.48 | d402f1e | Economia em reais de verdade, salário mensal, dez traços com custo |
| beta.49 | 17a21fa | Rostos, cabelos e roupas em pixel art |
| beta.50 | d968f28 | Escritório e menu com mais objetos |
| beta.51 | b96c790 | Teste de texto vazando em três resoluções; PULAR TOUR de verdade |
| beta.52 | b44882a | Textos com voz de jogo (golden regravado só por texto) |
| beta.53 | e71b36b | O projeto continua depois do escritório (diário de jogadas), pausa para o café no escritório no lugar da folga manual, reordenar Backlog e A Fazer |

Situação na beta.53:
- EditMode 399/399, PlayMode 14/14, golden 33/33.
- Builds WebGL e Windows feitas.
- Fluxo do café e da volta ao quadro conferido na WebGL.

## 8. Pendências conhecidas (para priorizar)
### Dívida e riscos (revisar primeiro)
1. **Arrasto para reordenar sem teste com mouse real.** Só a regra e o caminho do código foram testados. Confirmar à mão no Editor e na WebGL.
2. **Jogadas perdidas no meio do dia.** O diário é salvo no fim do dia e ao ir ao escritório. Fechar o navegador no meio do dia perde as jogadas desde o último fim de dia. Avaliar salvar a cada ação, com custo baixo no PlayerPrefs.
3. **Saves antigos.** Um contrato aberto antes da beta.53 recomeça do dia 1 uma vez.
4. **Curva do fim da campanha.** Depois da economia nova, o caixa final cresceu mais que o do começo (plano parte 6, grupo 4). Rodar `Tools/Simulator` e `sim.sh` e rever.
5. **Teste de layout incompleto.** `LayoutTests` não cobre o resultado do projeto, os eventos nem o mapa.
6. **Frases em pedaços.** Ainda sobram frases montadas em pedaços (resultado, finanças, quadro), que atrapalham a tradução.
7. **Escritório nos portes maiores.** Os objetos de decoração dos portes maiores ficam cortados em algumas resoluções.
8. **Arquivos locais fora do controle de versão.**
   - Há modificações locais que nunca entram em commit (lista da seção 4, item 10) e `Assets/_Recovery/`.
   - Não apague nada disso sem perguntar ao usuário.
   - O git status "sujo" é esperado.
9. **Empresas de teste no storage do Editor.** Ficaram empresas criadas nos testes de Play do Editor. Inofensivas.

### Planejado e não feito (para escalar)
Do plano `reformulacao.md`, dos ADRs e da pesquisa:
- XP e promoção mais visíveis, com plano de carreira até Tech Lead.
- Assentos e estações compradas: a capacidade do escritório limita a equipe.
- Licenças de software como despesa recorrente.
- Upgrades do próprio quadro, como limite de WIP configurável, métricas e diagrama de fluxo cumulativo.
- Revisão do cliente no Pronto (existe uma base em `GameState.ClientReview.cs`).
- Trilha sonora adaptativa por contexto e efeitos de feedback (há `Music.cs` e `AudioService`; a pesquisa tem as recomendações).
- Tutorial depois de fundar a empresa, e histórico por empresa (em espera no plano).
- Primeira tradução, por exemplo para o inglês: a central de textos e o seletor de idioma já estão prontos.
- **Fase 12, validação com pessoas:** os instrumentos estão prontos e as rodadas não foram feitas. É o maior gargalo para saber se o jogo ensina.
- Build Linux (Mono) no lançamento; o usuário testa no notebook Linux.

## 9. Como começar (sugestão para o próximo agente)
1. Leia este arquivo, o `CLAUDE.md`, o `docs/plans/ajustes-parte-6.md` e os ADRs 0076 a 0082.
2. Rode `Tools/Agent/t.sh`, `pt.sh` e o golden (`dotnet run --project Tools/Simulator -- check`) para confirmar a base verde.
3. Jogue uma campanha curta no Editor (`play.ps1` e `click.ps1`) e na WebGL, e anote o que incomoda.
4. Faça a revisão: código (`/code-review`), balanceamento (`sim.sh` nas 4 dificuldades) e UX (telas fora do `LayoutTests`).
5. Proponha ao usuário um plano novo, `docs/plans/ajustes-parte-7.md`, em grupos que mexem nos mesmos arquivos. Cada grupo fecha com o ciclo completo da seção 4, e o usuário aprova o plano antes de começar.
6. Para escalar, priorize o que reforça o ensino de Kanban, e ligue cada mecânica nova a um conceito na seção "Conceitos ensinados" do ADR.

## 10. Como trabalhar com o usuário
- O usuário manda pedidos em lote, em português informal. Agrupe-os num plano e peça aprovação ("Yes, go ahead") antes de executar grupos grandes.
- Ele prefere commits por grupo, com versão beta nova, e quer ver o resultado conferido de verdade: captura, WebGL e números.
- Diga com clareza o que **não** foi verificado.
- Mecânicas com custo ou penalidade: avalie o impacto didático e explique a decisão. Exemplo: o café não cobra nada, porque cobrar puniria cuidar da equipe.
