# Requisitos — Kanban Dev Studio (Fase 1)

Origem: respostas do usuário às perguntas de validação do GameES (Medeiros et al., SBIE 2013, PDF em `Documents\Codex\faculdade\engenharia-de-software\inputs\45163-1838-37533-1-10-20260914.pdf`), registradas no plano aprovado em 27/10/2026.
Cada pergunta Q1–Q8 virou um requisito observável no jogo. A coluna "Verificação" diz como conferir.

## Requisitos derivados do questionário

| ID | Pergunta do GameES | Decisão do usuário | Requisito | Implementação | Verificação |
|---|---|---|---|---|---|
| RF-01 | Q1 — As regras estão de acordo com os objetivos do jogo? | Quadro e colunas | O jogador move cartões pelas colunas Backlog → A Fazer → Desenv. → Testes → Pronto. É erro: voltar coluna, pular etapa, estourar o WIP ou tirar da coluna um cartão sem o trabalho terminado | `RuleEngine.Validate` | `RuleEngineTests` (9 testes de movimento) |
| RF-02 | Q2 — O jogo lhe manteve motivado? | Pontuação, estrelas e recompensas por organização | +10 por movimento válido, +100 por entrega, +50 se o ciclo ficar na meta, −25 e −R$ 200 por erro; ritmo, dia organizado e medalhas (RF-15); 1 a 3 estrelas no fim (1.900 e 2.900 pontos; a 3ª só entregando tudo) | `GameState`, `RuleEngine.Stars`, `ScoringDef`, `Rewards` | `Stars_FollowThresholds`, `Delivery_RecordsCycleTime_AndBonus`, `RewardsTests` |
| RF-03 | Q3 — O funcionamento está adequado à sua maneira de aprender? | Aprender errando | Sem tutorial longo. Cada erro mostra o conceito, a regra violada e o que fazer, na barra inferior | `MoveCheck.Explanation`, `BottomBar` | `InvalidMove_KeepsCard_PenalizesAndExplains`; captura `04_erro.png` |
| RF-04 | Q4 — O jogo lhe incentivou a estudar? | Recomeçar melhor | Botão "Jogar de novo" na tela final reinicia a fase do zero | `GameState.Reset`, `ResultOverlay` | `Reset_RestoresInitialState`; jogar no build |
| RF-05 | Q5 — Você sentiu confiança que estava aprendendo? | Métricas Kanban | HUD com concluídos, WIP por coluna, tempo de ciclo médio (com meta) e vazão | `Hud` | Captura `03_quadro.png` |
| RF-06 | Q6 — Você compreende mais sobre o assunto? | Resultado por conceito | Tela final com acertos, parciais e erros em 5 conceitos (fluxo puxado, limite de WIP, definição de pronto, impedimentos, priorização) e uma orientação por conceito | `FeedbackLog.Tally`, `GameResult.Concepts` | `GoodPlayer_DeliversEverything_WithThreeStars`; captura `07_resultado.png` |
| RF-07 | Q7 — Você utilizou material de auxílio? (adaptada) | Botão de dica | Botão DICA com dica contextual; o número de usos aparece no botão, na tela final e no JSON | `HintAdvisor`, `GameState.RequestHint` | `Hint_IsCounted`; captura `06_dica.png` |
| RF-08 | Q8 — O jogo relaciona o conteúdo com coisas já vistas? | Tarefas de software | Cartões com tarefas reais: Login, Matrícula, Cadastro de cursos, Relatório de notas, Estoque da biblioteca, Recuperação de senha, Correção de nota, Histórico em PDF, Frequência e um pedido urgente | `Phase1Content` | Conteúdo do asset `Phase01_SistemaAcademico` |

## Requisitos da fase

| ID | Requisito | Implementação |
|---|---|---|
| RF-09 | Início: briefing com objetivo, regras geradas da configuração e menção à dica | `BriefingOverlay` |
| RF-10 | Meio: 20 dias, 9 cartões no Backlog + 1 urgente por evento, WIP 3 em Desenvolvimento e 2 em Testes, custo diário de R$ 500 | `Phase1Content`, `GameState.EndDay` |
| RF-11 | 3 eventos de decisão (defeito crítico nos testes, pressão para abrir tarefas, pedido urgente). Cada opção muda orçamento e pontuação, conta como acerto, parcial ou erro e traz explicação | `EventDef`, `GameState.ChooseOption` |
| RF-12 | Fim em três situações: todos os cartões entregues, prazo encerrado ou orçamento esgotado | `GameState.Finish` | 
| RF-13 | Registro de cada ação exportado em JSON, sem dados pessoais, para a análise da validação (no navegador, botão "Baixar registro") | `FeedbackLog.ToJson`, `SessionExporter`, `KanbanFactoryWeb.jslib` |
| RF-14 | Fases futuras entram como novo asset `PhaseConfig`, sem mudar código | `PhaseConfig`, `PhaseDefinition` |
| RF-15 | Recompensas para quem organiza melhor o quadro: **ritmo** (a cada 3 movimentos certos seguidos, +5 por movimento, até +10; erro zera), **dia organizado** (+20 quando o dia termina sem erro, com a equipe trabalhando e sem cartão pronto esquecido na coluna) e **6 medalhas** na tela final, só para quem entrega tudo: Fluxo limpo (+150), Ciclo na meta (+100), Decisões certas (+100), Ritmo de ouro (+75), Quadro organizado (+100), Entrega antecipada (+100). Ritmo aparece no HUD; medalhas bloqueadas ficam visíveis com o critério | `Rewards`, `GameState`, `Hud`, `ResultOverlay` | `RewardsTests` (13 testes) |
| RF-16 | Três dificuldades escolhidas no menu, que mudam prazo e orçamento: Fácil (26 dias, R$ 17.000), Normal (20 dias, R$ 13.000), Difícil (14 dias, R$ 8.500). A mesma partida vale a mesma pontuação nas três; a dificuldade aparece no briefing, na tela final e no JSON | `Difficulties`, `DifficultyDef`, `MenuScreen`, `GameSession` | `DifficultyTests` (10 testes) |
| RF-17 | Modo Pesadelo (22 dias, R$ 16.000): 12 eventos, 4 deles obrigatórios; contratempos sorteados a cada dia (bug, teste reprovado, pessoa faltando, ambiente fora do ar, gasto imprevisto, defeito novo); cartões críticos com prazo que bloqueiam a entrada de outros no trabalho. 3 estrelas exigem tudo entregue e 3.800 pontos | `NightmareContent`, `GameState`, `RuleEngine` | `NightmareTests` (14 testes) |
| RF-18 | Cartões responsivos: largura acompanha a coluna, linha DEV/TST sempre visível e com a conta certa (inclui dias extras), colunas com rolagem por roda, arrasto no vazio ou barra | `CardView`, `ColumnView`, `BoardView` | `ExtraWork_KeepsCardCountsRight`; captura em janela pequena |
| RF-19 | Risco por dificuldade: etapa pode não terminar no último dia e entrega pode gerar bug novo obrigatório no topo do Backlog; chances maiores a cada dificuldade e visíveis no menu e no briefing (KF-018) | GameState, Definitions, CardView, BottomBar | RiskTests (15 testes) |

## Requisitos da reformulação

| ID | Requisito | Implementação | Verificação |
|---|---|---|---|
| RF-20 | Histórico das partidas (data, dificuldade, estrelas, pontos, entregas) e evolução por conceito nas últimas 10 partidas, no menu ([ADR-0041](../decisions/ADR-0041-historico-e-conquistas.md)) | `History`, `MatchSummary`, `HistoryPanel`, `ProgressStore` | `HistoryTests`, `MenuSmokeTests` |
| RF-21 | 11 conquistas que duram entre partidas, com o critério visível; a tela final anuncia a conquista nova | `Achievements`, `ResultOverlay` | `HistoryTests` |
| RF-22 | Progresso salvo no localStorage do navegador e em arquivos no Windows; registros JSON no navegador guardados (20 mais recentes) além do download ([ADR-0040](../decisions/ADR-0040-storage-e-save.md)) | `IStorage`, `WebStorage`, `FileStorage`, `SessionArchive`, `KanbanFactoryWeb.jslib` | `StorageTests`; conferência no build WebGL |
| RF-24 | Modo com equipe (Partida rápida → MODO: COM EQUIPE, ou `?equipe`): 5 pessoas reais; cartão em trabalho só anda com alguém nele; puxar para o trabalho coloca uma pessoa livre da área; cartão começado sem ninguém tira o dia organizado ([ADR-0030](../decisions/ADR-0030-dev-como-entidade.md)) | `TeamState`, `GameState.Team`, `TeamContent`, `ColumnView.Team` | `TeamTests`, golden master `equipe_*` |
| RF-25 | Realocação: clicar numa pessoa e depois num cartão de Desenvolvimento ou Testes; fora da especialidade rende 60%; até 2 pessoas por cartão (a segunda rende metade); trocar no meio da etapa custa meio dia ([ADR-0031](../decisions/ADR-0031-realocacao-e-especialidade.md)) | `GameState.Assign`, `BoardView.Team`, `WorkerView` | `TeamTests` |
| RF-26 | Senioridade: júnior 7, pleno 10, sênior 13 pontos por dia (1 dia de cartão = 10 pontos); complexidade 1–3 nos cartões; acima do limite rende metade e dobra o risco de bug; júnior com sênior no mesmo cartão não piora o risco ([ADR-0032](../decisions/ADR-0032-senioridade.md)) | `TeamDef`, `SeniorityDef`, `TeamState.GetOutput/GetBugModifier` | `TeamTests` |
| RF-27 | Escritório (menu → ESCRITÓRIO, ou `?escritorio`): hub 2D com caixa da empresa, mural, último contrato, porta da sala do projeto e a equipe nas mesas; o estado salva sozinho ([ADR-0043](../decisions/ADR-0043-escritorio-como-hub.md)) | `OfficeScreen`, `Company`, `CompanyStore` | `OfficeTests`, `OfficeSmokeTests` |
| RF-28 | Mural com 3 propostas (segura, no tamanho, ambiciosa): valor, sinal, multa, prazo, risco e previsão da equipe por 5 simulações com semente fixa ([ADR-0023](../decisions/ADR-0023-mural-de-propostas.md)) | `OfficeContent`, `Forecast`, `OffersPanel` | `OfficeTests` |
| RF-29 | Contrato: sinal de 30% ao aceitar; no fim recebe pelos cartões entregues menos o sinal; se não concluir, multa de 30%; o resultado do quadro volta ao escritório ([ADR-0024](../decisions/ADR-0024-contrato-com-sinal.md)) | `Contract`, `Company.Settle`, `GameScreen` | `OfficeTests` |
| RF-30 | Stamina por pessoa (0–100): trabalhar −5, livre +15, descanso +25, hora extra −20 com saída ×1,5; abaixo de 50 rende 80%, abaixo de 25 rende 60% e erra mais; barra sob o boneco ([ADR-0033](../decisions/ADR-0033-stamina-e-hora-extra.md)) | `Developer`, `TeamState`, `GameState.Wellbeing`, `WorkerView.SetStamina` | `WellbeingTests` |
| RF-31 | Moral da equipe (começa em 60) sobe com entrega rápida, dia organizado e crítico no prazo; cai com erro, bug, prazo perdido, hora extra e cartão parado há 3 dias; muda o rendimento e, abaixo de 20, alguém pode faltar ([ADR-0034](../decisions/ADR-0034-moral-da-equipe.md)) | `MoraleDeltas`, `TeamState.Morale`, `Hud` | `WellbeingTests` |
| RF-32 | Custo do dia = salários (hora extra +50%); no escritório os salários saem do caixa e o acerto mostra receita, custo e lucro; o mural mostra custo e lucro previstos ([ADR-0035](../decisions/ADR-0035-salario-e-custo-do-dia.md)) | `TeamState.DailyCost`, `Company`, `Forecast`, `OffersPanel` | `WellbeingTests`, `OfficeTests` |
| RF-33 | Daily no começo de cada dia com equipe: o quadro da direita para a esquerda, quem está livre, cansado ou fora da área, hora extra e descanso por pessoa, botão de pular ([ADR-0036](../decisions/ADR-0036-daily.md)) | `DailyBrief`, `DailyOverlay`, `GameScreen` | `WellbeingTests`, `DailySmokeTests` |
| RF-34 | Campanha com dificuldade escolhida no início: caixa, juros, salários e previsão do mural mudam; riscos do quadro vêm da dificuldade; propostas com escopo próprio (6 cartões em 18 dias, 9 em 20, 9 em 14) e valor pela reputação ([ADR-0021](../decisions/ADR-0021-campanha-de-projetos.md), [ADR-0022](../decisions/ADR-0022-dificuldade-define-a-campanha.md)) | `CampaignRules`, `OfficeContent`, `CampaignPanel` | `CampaignTests`, `OfficeTests` |
| RF-35 | Banco: limite pela reputação, juros por dia no quadro, empréstimo de emergência quando o caixa zera, pegar e pagar no escritório, metade do lucro abate a dívida ([ADR-0025](../decisions/ADR-0025-banco-emprestimo-e-juros.md)) | `CreditLine`, `GameState.Credit`, `Company`, `BankPanel` | `CampaignTests` |
| RF-36 | Falência definitiva: caixa negativo com o crédito no limite encerra a campanha; o escritório mostra o resumo e só oferece campanha nova ([ADR-0026](../decisions/ADR-0026-falencia-definitiva.md)) | `Company.Settle`, `CampaignPanel` | `CampaignTests` |
| RF-37 | Ranking de mercado com 5 concorrentes fictícios que evoluem a cada contrato; reputação sobe com entrega (mais com estrelas) e cai sem conclusão ([ADR-0027](../decisions/ADR-0027-ranking-de-mercado.md)) | `Ranking`, `CampaignRules.ReputationAfter`, `OfficeScreen` | `CampaignTests` |
| RF-38 | RH no escritório: contratar candidatos da rodada (uma semana de salário), demitir (multa igual) e promover com experiência (júnior 2 projetos, pleno 3); a equipe passa de um projeto para o outro, até 8 pessoas ([ADR-0035](../decisions/ADR-0035-salario-e-custo-do-dia.md)) | `Hiring`, `Company`, `TeamPanel` | `CampaignTests`, `OfficeSmokeTests` |
| RF-39 | Menu com três modos (Tutorial, Partida rápida, Campanha); no primeiro acesso o Tutorial fica em destaque ([ADR-0028](../decisions/ADR-0028-modos-tutorial-campanha-e-avulso.md)) | `MenuScreen`, `TutorialStore` | `MenuSmokeTests` |
| RF-40 | Tutorial com o mentor: 3 lições curtas (fluxo, limite de WIP, equipe e gargalo), sem risco nem evento; cada passo só avança depois da ação pedida, e o erro de WIP faz parte da lição | `TutorialContent`, `TutorialRun`, `GameScreen` | `TutorialTests`, `TutorialSmokeTests` |
| RF-41 | Caixa de diálogo estilo RPG: retrato, nome, texto letra a letra, clique completa; eventos mostram quem traz o problema ([ADR-0038](../decisions/ADR-0038-caixa-de-dialogo.md)) | `DialogueBox`, `EventDef.Speaker`, `BottomBar` | `TutorialSmokeTests` |
| RF-42 | Partida rápida com semente fixa para a validação em sala (`SEMENTE 2026` no menu, `?semente=N`), gravada no JSON ([ADR-0029](../decisions/ADR-0029-idioma-e-validacao.md)) | `GameSession.FixedSeed`, `GameScreen` | golden master |
| RF-43 | IA por pessoa na daily: rende ×1,4 em Desenvolvimento e ×1,2 em Testes, paga licença por dia; o risco de bug depende do Code Review e da senioridade; a tela final mostra os bugs vindos de IA ([ADR-0037](../decisions/ADR-0037-ia-no-desenvolvimento.md)) | `GameState.Ai`, `TeamState.AiBugModifier`, `DailyOverlay`, `ResultOverlay` | `AiTests` |
| RF-44 | Colunas novas: Code Review (de quem desenvolve) e Deploy (de quem testa); a área de cada coluna define quem rende 100%; o cartão mostra uma célula por etapa | `ColumnDef.area/review/stageTag`, `TeamState.IsHome`, `CardView` | `AiTests` |
| RF-45 | Projetos da curva na campanha: Portal do aluno (P5, Code Review) depois de 2 contratos e App de matrícula (P6, Code Review e Deploy) depois de 4; a proposta segura continua no Sistema Acadêmico | `ProjectTemplates`, `OfficeContent` | `AiTests` |
| RF-46 | Número de versão no menu, nas opções e nos créditos, copiado para o build e gravado no JSON da partida (`game_version`) ([ADR-0044](../decisions/ADR-0044-preparacao-para-distribuicao.md)) | `GameVersion`, `MenuScreen`, `FeedbackLog.ToJson` | golden master (campo omitido) |
| RF-47 | Opções salvas no aparelho: volume, velocidade do texto do diálogo, reduzir movimento, pular a daily e tela cheia no Windows | `OptionsStore`, `OptionsPanel`, `Tween`, `DialogueBox` | `OptionsTests`, `MenuSmokeTests` |
| RF-48 | Política de privacidade no jogo e em [politica-de-privacidade.md](politica-de-privacidade.md); "Apagar meus dados" com confirmação apaga só as chaves do jogo | `SavedData`, `OptionsPanel` | `OptionsTests`, `MenuSmokeTests` |
| RF-49 | Textos das telas em tabela (`Resources/Text/pt-BR.txt`): menu, opções, privacidade, créditos e escritório nesta fase; toda chave usada existe e nenhuma sobra | `TextTable`, `Texts` | `TextTableTests` |
| RF-50 | Arte do escritório: poses cansado (stamina abaixo de 25), usando IA e andando; canto do café com pessoas indo e voltando entre projetos; equipe de pé na daily | `Crew`, `OfficeProps`, `OfficeScreen`, `DailyOverlay`, `ColumnView.Team` | conferido no navegador |
| RF-51 | O JSON da partida grava o modo jogado (`mode`: classico, equipe, escritorio) junto com a versão, para separar as partidas na análise da validação ([protocolo](validacao/protocolo.md)) | `FeedbackLog.ToJson`, `SessionExporter`, `GameScreen` | `FeedbackLogTests`, golden master (campo omitido) |
| RF-52 | Menu da campanha: JOGAR continua o último save (ou funda a empresa), NOVA CAMPANHA, CARREGAR, CRÉDITOS, OPÇÕES; cartão do último save com a equipe ([ADR-0045](../decisions/ADR-0045-menu-e-saves-da-campanha.md)) | `MenuScreen`, `SaveCard` | `MenuSmokeTests` |
| RF-53 | Fundar empresa com nome e dificuldade; um save por empresa, listar, abrir e apagar; o save antigo migra sozinho | `CompanyStore`, `Company.CleanName`, `NewCampaignPanel`, `LoadPanel` | `SavesTests`, `MenuSmokeTests`, `OfficeSmokeTests` |
| RF-54 | Créditos com o dev (boneco próprio e link do site) | `CreditsPanel`, `CreditsContent`, `Crew.DevMember` | `MenuSmokeTests` |
| RF-55 | Som no Windows e no navegador: o serviço de áudio garante um `AudioListener` | `SynthAudioService` | conferir ouvindo |
| RF-56 | Nome Kanban Dev Studio em todas as telas e no build; saves do Windows trazidos da pasta antiga ([ADR-0046](../decisions/ADR-0046-nome-kanban-dev-studio.md)) | `ProjectSetup`, `Storage.LegacyRoot`, `FileStorage.MigrateFrom` | `SavesTests` |
| RF-57 | Tela inicial em 2D: parede e chão, crachá da empresa com números, quadro e equipe no chão, visitante andando | `MenuScreen`, `OfficeProps.Board` | conferido no navegador |
| RF-23 | Tela de créditos com equipe, ferramentas, fontes, referências e uso de IA ([ADR-0042](../decisions/ADR-0042-creditos.md)) | `CreditsContent`, `CreditsPanel` | `CreditsTests` (todo asset de LICENSES.md aparece) |

## Requisitos não funcionais

| ID | Requisito |
|---|---|
| RNF-01 | Jogável no navegador (build WebGL, referência 1920x1080, paisagem), em hospedagem estática; build Windows 64 bits como alternativa offline (KF-011) |
| RNF-02 | Regras em C# puro (assembly sem referência à Unity), testadas em EditMode |
| RNF-03 | UI em UGUI ligada ao modelo apenas por eventos C# |
| RNF-04 | Arte e som próprios (gerados em código) ou com licença registrada em [LICENSES.md](../LICENSES.md) |
| RNF-05 | Identidade visual própria de "quadro de produção": paleta contida, cantos retos, sombra dura, tipografia com hierarquia (3 famílias OFL) |
| RNF-06 | Microinterações com propósito: arrastar com encaixe e destaque verde/vermelho da coluna, tremida e explicação no erro, pop na entrega |

## Fora do escopo (Fase 1)
Novas fases, áudio elaborado, menus de opções, salvamento de progresso entre sessões, versão mobile. *(Fases 5 a 11 da reformulação trouxeram fases novas, save e opções; áudio elaborado e mobile continuam fora.)*
