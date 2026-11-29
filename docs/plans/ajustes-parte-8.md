# Ajustes, parte 8 — contratos vivos

Plano da [ADR-0106](../decisions/ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md), combinado com o usuário em 28/11/2026. O objetivo é um jogo menos punitivo e mais livre que continue ensinando Kanban pelas consequências e pelos sinais do quadro, sem dar nota às decisões.

Combinações com o usuário: a faixa de feedback continua paginada, com uma mensagem após cada ação; o Téo aparece só no começo; o fim do contrato não tem Téo; não existe estilo de empresa, e a liberdade é a estratégia do jogador em cada contrato.

Decisões da revisão do plano (28/11/2026):
- **Erros no quadro** (movimento inválido, cartão puxado antes da dependência) não pesam na nota do cliente. Custam o que já custam no quadro e aparecem explicados na retrospectiva.
- **Medalhas** saem do contrato e viram marcos da empresa no escritório, conquistados ao longo da campanha (por exemplo, "primeiro projeto sem bug", "10 entregas no prazo").
- **Eventos com escolha** crescem com o porte: de 1 a 2 por contrato na Startup até 1 a cada 3 semanas na Multinacional. Avisos do quadro sem escolha não contam nesse limite.
- **Uma beta por etapa**, cada uma com builds e conferência no WebGL antes da próxima.

## Regras que valem em todas as etapas
- Gameplay sem dependência da Unity; cada regra nova nasce com teste EditMode.
- A UI só chama `GameState`/`Company`; cores só do `Theme`; textos só em `Resources/Text/pt-BR`.
- **O modo Avulso e o tutorial não mudam.** O golden master clássico tem que passar sem regravar; só os arquivos da campanha podem ser regravados, com o diff conferido e registrado.
- Outra sessão edita a mesma pasta: conferir a versão e os arquivos antes de cada etapa.
- Cada etapa termina compilando, com as suítes da área verdes, e com os documentos atualizados. Nada é commitado sem pedido.

## Etapas

| Etapa | O que entra | Por que nesta ordem | Fecha com |
|---|---|---|---|
| **1. Regras de decisão e reputação** | Eventos da campanha sem `Wrong`; escolha de evento fora do erro evitável; custo de cada opção visível; nota do cliente (1 a 5) a partir de prazo, bugs entregues, comunicação e valor, gerando a reputação; sem eventos `forced` na campanha. | Tudo o que vem depois (eventos novos, tela de entrega, efeitos) lê esses dados. | EditMode, golden master clássico intacto, simulador `tiers` e `probe` recalibrados. |
| **2. Eventos novos** | Efeitos novos em `EventEffect`; eventos que nascem do quadro (dependência parada, cartão envelhecido, gargalo, WIP alto, pessoa sem cartão) com intervalo mínimo; casos reais (aprovação atrasada, API que muda, prioridade, garantia, requisito legal, corte de escopo, feriado, dívida técnica); eventos bons (aditivo pago, indicação, pagamento adiantado, ideia do dev); melhorias reduzindo a chance dos eventos ligados a elas. | Depende das regras da etapa 1. | EditMode por evento e por efeito; simulador sem semana travada. |
| **3. Faixa de feedback e saída do Téo do meio** | Mensagens com o que aconteceu, por quê e o conceito em uma linha; como resolver quando dá errado; reclamações da etapa 2 na voz de quem reclama; tópicos do mentor no meio da campanha passam para a faixa e para os eventos; o Téo fica só na introdução. | Os textos dependem dos eventos prontos. | `TextTableTests`, `BoardFlowTests`, PlayMode da faixa. |
| **4. Fim do contrato como entrega** | Tela da campanha com Entrega (comentários e estrelas do cliente), Acerto e Retrospectiva; pontuação só por dentro; sem medalhas nem "Jogar de novo" na campanha; ficha do histórico de projetos ajustada; Avulso igual. | Usa a nota do cliente (etapa 1) e o que aconteceu nos eventos (etapa 2). | `LayoutTests`, `OfficeSmokeTests`, PlayMode da tela de entrega. |
| **5. Escritório: ranking, visão geral, marcos e projetos** | Ranking em Reputação e Valor (valor = caixa de hoje), com rivais e visual novo; visão geral só com números e diálogo de detalhe ao clicar; marcos em quadradinhos na visão geral; sem o diálogo Evolução (planejamento do ERP vai para o detalhe do caixa); Projetos reorganizado para entrega, acerto e retrospectiva. | Usa a nota do cliente e os marcos (etapas 1 e 4); vem antes dos efeitos para animar telas já prontas. | `LayoutTests`, `OfficeSmokeTests` (ranking, detalhe dos cards, marcos), simulador com o valor novo. |
| **6. Efeitos visuais e recompensa** | Cartão concluído com destaque, pontos e moeda; confete e estrelas uma a uma na entrega; brilho na promoção; bug e bloqueio pulsando; coluna lotada aquecendo; caixa e reputação contando até o novo valor. | Entra sobre as telas já prontas, sem refazer animação. | `LayoutTests`; percurso no WebGL com console sem erros e sem queda de quadros perceptível. |
| **7. Áudio e validação final** | Música por contexto (escritório, quadro com intensidade pelo prazo e WIP, entrega); sons de cartão solto, concluído, moeda, bug, estrela, nível, marco e evento; validação completa. | Os sons acompanham os efeitos da etapa 6. | Ver "Verificação final". |

## Detalhe por etapa

### 1. Regras de decisão e reputação
- `EventOptionDef` ganha os custos por eixo (prazo, dinheiro, cliente, energia, risco) que o detalhe mostra antes da escolha.
- A campanha deixa de usar `OutcomeKind` para estrelas e erro evitável ([ADR-0088](../decisions/ADR-0088-aceite-acerto-e-reputacao.md)); o Avulso e o tutorial continuam usando.
- A satisfação do cliente soma: prazo (no prazo, atraso, prorrogação), qualidade (bugs entregues e ajustes do cliente), comunicação (escolhas nos eventos que envolvem o cliente) e valor (escopo entregue frente ao pedido). Faixas iniciais calibradas pelo simulador.
- Erros evitáveis no quadro ficam fora da nota do cliente e entram na retrospectiva.
- Testes: evento de campanha não gera erro evitável; erro no quadro não muda a nota do cliente; cada eixo mexe na nota; Avulso igual.

### 2. Eventos novos
- Cada evento ocupa uma linha da tabela de práticas da [proposta educativa](../product/proposta-educativa.md).
- Os eventos do quadro observam `GameState` no fim da semana (dependência parada há N dias, idade acima do tempo de ciclo esperado, coluna cheia com a seguinte vazia, cartões começados acima da equipe, pessoa sem cartão).
- Primeira tabela de casos reais, por porte, em `OfficeContent` (a Startup recebe os mais simples).
- Limite de eventos com escolha pelo porte: 1 a 2 por contrato na Startup, subindo até 1 a cada 3 semanas na Multinacional; avisos sem escolha ficam fora do limite.
- Testes: condição de disparo, intervalo mínimo, limite por porte, efeito de cada opção, chance reduzida pela melhoria.

### 3. Faixa de feedback
- Revisar todas as mensagens de `GameScreen.Feedback` e `DayNotices` pelo [guia de textos](../design/guia-de-textos.md).
- `MentorGuide`: manter só a introdução; os demais tópicos viram mensagem na faixa ou evento.

### 4. Fim do contrato
- `ResultOverlay` (campanha) dividido em Entrega, Acerto e Retrospectiva; `ProjectsPanel` mostra a nota e os comentários do cliente no lugar das medalhas.
- `ContractSettlement` guarda a nota do cliente por eixo e os comentários.
- Marcos da empresa no escritório no lugar das medalhas por contrato: lista de marcos com regra em Gameplay, salvos na empresa, com aviso e efeito visual quando um é conquistado.
- O save muda de versão se os campos mudarem.

### 5. Escritório
- `Ranking.MarketValue` passa a ser o caixa; os rivais (`Data.competitors`) ganham valor por porte que evolui a cada contrato. As abas do ranking (`OfficeScreen.BuildRanking`) viram Reputação e Valor, com a mesma lista; sai `cashSummary` e o botão `RankingHistory`.
- `FinancePanel` (Evolução) sai; o planejamento do ERP vai para o diálogo de detalhe do card de caixa. O tópico do Téo que aponta para `RankingHistory` sai junto (etapa 3).
- Visão geral (`OfficeScreen.Panels`): cards só com o número; cada card abre um diálogo de detalhe; faixa de marcos reaproveitando o componente dos modificadores compactos do perfil.
- `ProjectsPanel`: ficha com nota e comentários do cliente, acerto, retrospectiva e a reputação antes e depois; espaçamento pela escala da identidade visual.
- Save muda de versão se o valor dos rivais exigir campo novo.

### 6 e 7. Efeitos e áudio
- Tween próprio do projeto ([ADR-0005](../decisions/ADR-0005-sem-primetween-tween-proprio.md)); celebrar só o que termina.
- `Music.cs` ganha faixas por contexto e intensidade; `AudioService` ganha os sons novos; volume respeita o menu de opções.

## Verificação final
1. EditMode e PlayMode completos no Editor aberto, pela Unity CLI.
2. Golden master: clássicos sem regravar; campanha regravada com o diff conferido.
3. Simulador `tiers` (três estratégias) e `probe`: progressão parecida com a beta.77, sem falência precoce na estratégia "parada" e sem semana travada.
4. Builds em `Kanban\Builds` (WebGL e Windows), versão conferida na DLL.
5. Percurso no WebGL: um contrato com evento de troca, evento do quadro, faixa de feedback, entrega, acerto e retrospectiva; efeitos e sons; console sem erros. Depois parar o servidor e fechar a aba.
6. Atualizar a proposta educativa (Q2 e Q6), o README das ADRs, o CHANGELOG e o plano de polimento.

## Andamento

### Etapa 1 — beta.78 (28/11/2026)
- Eventos da campanha como trocas (`EventTradeOffs`): sem eventos `forced`, relação com o cliente por opção (`EventOptionDef.clientDelta`), explicação sem nota (`eventos.trocas.*`). A carta mostra antes da escolha o custo em dinheiro, trabalho e cliente (`EventDetails.Costs`); a faixa mostra "DECISÃO" com o custo e a explicação. Os eixos de prazo, energia e risco ficam para os eventos novos da etapa 2, que mexem neles.
- Escolha de evento na campanha não gera erro evitável nem entra na nota por conceito. Modo Avulso e tutorial iguais.
- Nota do cliente (`ClientRating`): prazo, qualidade, comunicação (só com evento que envolve o cliente) e valor, de 1 a 5; as estrelas são a média. Contrato não concluído: no máximo 2 estrelas. Reputação por cartão de 90 a 300 pontos pela nota; não concluído ganha metade pelo entregue e perde 45 por cartão que ficou para trás. Bônus de desempenho: 5% com 5 estrelas, 2% com 4. Histórico e conquistas convertem para a escala de 3 estrelas (`MatchSummary.ThreeStarScale`).
- Calibragem pelo simulador (`rating cresce`, 4 campanhas de 25 contratos): reputação média por contrato 4.226 pontos (antes 4.092 pela pontuação); estrelas 1..5 = 0, 7, 0, 2, 91 com o robô, que escolhe sempre a opção que agrada o cliente. `tiers cresce` chega à Multinacional entre o 20º e o 24º contrato (antes 20º a 21º), sem falência; `so-contrata` e `parada` param na Pequena, como antes. `probe`: 432 contratos, nenhuma semana travada.
- Unity CLI no Editor: EditMode 459/459 (com `TradeOffEventTests`), PlayMode 28/28. Golden master 33/33 sem regravar.
- WebGL a 1280 × 720: empresa nova, contrato de risco médio, evento "Defeito crítico nos testes" com o custo em cada carta (na primeira passagem a linha de custo cortava "Cliente: melhora"; a carta passou a reservar duas linhas, conferido depois de reconstruir) e, depois de "Investigar", a faixa "DECISÃO · Impedimentos · Investigar · Custa R$ 300 · +1 bloco no cartão · Cliente: melhora". A tela de entrega com 5 estrelas não foi vista no navegador (o arraste simulado no quadro falhou várias vezes); ela é exercitada pelo `OfficeSmokeTests`.

### Etapa 2 — beta.79 (28/11/2026)
- Catálogo da campanha (`CampaignEvents`), sorteado com 40% de chance numa semana em que cabe uma decisão (`GameState.CheckCampaignEvents`, com gerador próprio pela semente). Startup: aprovação atrasada, mudança de prioridade, funcionalidade a mais paga como aditivo. Micro: dívida técnica, API que mudou, bug na garantia, ideia da equipe. Pequena: exigência legal com data fixa. O primeiro contrato seguro fica sem sorteio. Custos em dinheiro na escala do valor médio de um cartão.
- Efeitos novos: `ExtendDeadline` (guardado no estado, `ContractDeadline`, sem mudar a definição), `ChangeContractValue`, `BugRisk` (`BugRiskPercent` multiplica a chance de bug na entrega) e `PrioritizeTarget`, com o alvo `CardInBacklog`.
- `DecisionLimit`: 2 na Startup; nos outros portes, prazo ÷ 5 (Micro, Pequena), ÷ 4 (Média) ou ÷ 3 (Grande, Multinacional), no mínimo 2. Eventos marcados e revisão do cliente contam.
- Melhorias reduzem o peso do evento ligado a elas (`reducedBy`: bug, review, delay); sobra mais semana sem evento.
- Falas do quadro (`ListenToTheTeam`, `DayReport.Voices`), no máximo uma por semana mais o elogio: dependência parada no topo da fila há 2 semanas, cartão com mais que o dobro do tempo de ciclo, Testes cheio com cartão pronto esperando, pessoa sem cartão há 2 semanas, elogio quando metade do contrato é aceita antes da metade do prazo (conta na comunicação).
- Ficou de fora desta etapa: corte de escopo proposto pelo cliente e feriado (exigem efeitos novos de escopo e de capacidade), fala sobre trabalho demais começado (a regra de um cartão por pessoa já limita) e escolhas nas falas do quadro (todas são avisos).
- Simulador: `rating cresce` com 2 a 9 decisões por contrato (no limite do porte) e falas de 1 a 12 por contrato depois do limite semanal; estrelas 1..5 = 0, 2, 0, 0, 98 com o robô. `tiers cresce` chega à Multinacional entre o 20º e o 21º contrato, sem falência no Normal; `so-contrata` e `parada` param na Pequena (a `parada` chega lá mais cedo, porque os prazos das propostas passaram a contar os eventos). No Pesadelo, 2 de 4 campanhas `cresce` faliram na Grande Empresa contra 1 de 4 sem o catálogo (`tiers sem-catalogo cresce`). `probe`: 432 contratos, nenhuma semana travada.
- Unity CLI no Editor: EditMode 469/469 (com `CampaignEventTests`), PlayMode 28/28. Golden master 33/33 sem regravar.
- WebGL a 1280 × 720: empresa nova, contrato de risco médio (prazo de 9 semanas, antes 8). Na semana 3, a faixa trouxe "BETO · Sem cartão: Estou sem cartão há 2 semanas e tem trabalho esperando na fila. O que eu puxo?". Na semana 5 saiu "Mudança de prioridade" com o custo em cada opção; "Reordenar o Backlog" levou o KF-04 ao topo e a faixa mostrou "DECISÃO". Console sem erros.

### Etapa 3 — beta.80 (28/11/2026)
- Téo só nas apresentações: o primeiro escritório e o primeiro quadro (puxar, atribuir, um cartão por pessoa, encerrar a semana, Testes e Pronto, dependência), seis passos no quadro. Os tópicos por porte e por mecânica saíram do `MentorGuide`.
- Dicas sem personagem (`CampaignTips`): no quadro, a dica entra na faixa com o selo "DICA" (ajuda entre colegas, escala de Dev e de QA, alerta de parado, pull request, IA, diagrama de fluxo); no escritório, na barra de mensagem, só quando não há multa nem contrato perdido para mostrar (previsão, ERP, histórico, melhoria por nível, porte novo). A marca de "visto" é a mesma do mentor; save antigo marca como vistas as dicas que já valiam.
- Faixa de feedback: na campanha, sem pontos nem dinheiro no cabeçalho dos movimentos e dos erros; selo "ENTREGUE" na entrega; a primeira vez que um conceito aparece, a mensagem ganha "No Kanban: …" com a lição do conceito.
- Unity CLI no Editor: EditMode 470/470 em duas passadas (testes com contagem exata passaram a desligar o catálogo, que deixava o resultado depender da semente sorteada), PlayMode 28/28 (a dica do escritório escondia a multa e o selo comprido não cabia; corrigidos). Golden master 33/33 sem regravar.
- Builds WebGL e Windows em `Kanban\Builds`, beta.80 na DLL.
- WebGL a 1280 × 720: empresa nova, tour do escritório, contrato seguro; o tour do quadro teve os seis passos e terminou na dependência. Ao puxar um cartão para A Fazer, a faixa mostrou "QUADRO · FLUXO PUXADO · FILA ABASTECIDA" sem pontos e a mensagem com "No Kanban: O trabalho anda da esquerda para a direita, uma etapa por vez." Console sem erros. Não foram vistas no navegador as dicas (pedem melhoria comprada ou contrato seguinte) nem o selo ENTREGUE (o arraste para Desenvolvimento falhou várias vezes no navegador); ficam cobertos pelos testes EditMode e PlayMode.

### Etapa 4 — beta.81 (28/11/2026)
- Entrega ao cliente (`ContractDelivery`): a frase geral do cliente pelas estrelas, um comentário por critério da nota (a comunicação só quando houve evento com ele) e a retrospectiva (o que funcionou, o que melhorar, os erros de jogada no quadro com a lição do conceito em que mais se errou). Tudo sai do acerto guardado, sem campo novo para a nota.
- `ResultOverlay` da campanha em três colunas (o que o cliente disse, acerto, retrospectiva), sem medalhas e sem pontuação; a pontuação também saiu do topo do quadro na campanha (`Hud`). O aceite da fase I e o modo Avulso continuam como eram.
- Marcos da empresa (`CompanyMilestones`, 12 marcos) no lugar das medalhas por contrato, contados por totais da empresa (`CompanyData.onTimeDeliveries` e afins), porque o histórico guarda só os últimos 20 projetos. O acerto guarda os marcos conquistados (`ContractSettlement.milestones`) e a entrega mostra a faixa "MARCO DA EMPRESA". Sem dinheiro nem reputação. Save antigo conta o histórico e marca sem aviso (`milestonesReady`); a versão do save não mudou, porque os campos novos têm valor padrão.
- `ProjectsPanel`: a caixa de baixo mostra a frase do cliente e o critério mais fraco; a reorganização da ficha fica para a etapa 5.
- Unity CLI no Editor: EditMode 478/478 (com `ContractDeliveryTests`), PlayMode 28/28 (`OfficeSmokeTests` passou a conferir as três colunas, a falta das medalhas e o primeiro marco). Golden master 33/33 sem regravar.
- Builds WebGL e Windows em `Kanban\Builds`, beta.81 na DLL.
- WebGL a 1280 × 720: o contrato seguro do Colégio Aurora jogado até o fim (o arraste do navegador falha no canvas; funcionou um arraste lento por eventos de ponteiro). Topo do quadro sem PONTUAÇÃO. A entrega mostrou "ENTREGA AO CLIENTE · COLÉGIO AURORA", 5 estrelas, os comentários de prazo, qualidade e valor (sem comunicação, porque não houve evento), o acerto com lucro de R$ 8.812, a retrospectiva sem erro de jogada e a faixa "MARCO DA EMPRESA: PRIMEIRA ENTREGA · ENTREGA LIMPA · CLIENTE ENCANTADO · FLUXO SEM FILAS". A ficha em Projetos trouxe a frase do cliente. Console sem erros. Não foi vista uma entrega com nota baixa nem com erro de jogada; ficam cobertas pelos testes EditMode.

### Etapa 5 — beta.82 (29/11/2026)
- Valor da empresa = caixa de hoje (`Company.MarketValue`); saiu `Ranking.MarketValue` e o peso da reputação no valor. Os rivais continuam com o valor que cresce a cada contrato. Simulador `tiers cresce`: Multinacional entre o 20º e o 21º contrato no Normal, sem falência (igual à etapa 2); no Pesadelo, 2 de 4 campanhas faliram, como antes. A meta de porte "1º em valor" segue a nova regra.
- Ranking (`OfficeScreen.BuildRanking`): abas Reputação e Valor sobre a mesma lista, linhas mais altas com a posição à esquerda, os três primeiros em destaque e a empresa marcada; saíram o resumo de caixa e o botão Evolução.
- Visão geral: cards só com o número, cada um abre o `OverviewDetailPanel` (Caixa com o histórico e, com o ERP, o planejamento que ficava na Evolução; Custo semanal com salários e serviços; Entregas com a reputação após cada projeto). O fôlego abre o detalhe do caixa. Marcos da empresa em quadradinhos com estrela embaixo; o mouse mostra o nome e o clique abre a lista dos 12.
- `FinancePanel` (Evolução) removido, com a dica do escritório que apontava para ele e 29 textos sem uso. A dica do ERP agora aponta para o card Caixa.
- `ProjectsPanel`: ficha em três colunas (o que o cliente disse por critério, acerto, retrospectiva), entregas semana a semana e as decisões embaixo; a reputação mostra antes e depois. Projetos antigos sem nota do cliente mostram o que aconteceu no quadro na primeira coluna.
- Unity CLI no Editor: EditMode 478/478, PlayMode 28/28 (`LayoutTests` e `OfficeSmokeTests` passaram a abrir os detalhes, a aba Valor e os marcos; a primeira passada achou textos abaixo da fonte mínima e o total cortado, corrigidos). Golden master 33/33 sem regravar.
- Builds WebGL e Windows em `Kanban\Builds`, beta.82 na DLL.
- WebGL a 1280 × 720: empresa nova com 5 contratos jogados pelo robô do modo desenvolvedor. Ranking em Reputação (5º) e Valor (7º, R$ 114 mil contra R$ 1,2 mi do primeiro); visão geral com caixa, custo semanal, fôlego (30 sem.) e entregas, e "MARCOS DA EMPRESA · 5/12" com o nome ao passar o mouse. Detalhes abertos: Caixa (saldo após cada projeto, sem ERP), Custo semanal (salário de cada pessoa), Entregas (reputação após cada projeto) e Marcos (5 de 12). Projetos em três colunas; na primeira passada, "Resultado do projeto" cortava no acerto e passou a ocupar a linha toda, conferido depois de reconstruir. Console sem erros. O planejamento do ERP no detalhe do caixa não foi visto no navegador; fica coberto pelo `LayoutTests`.

### Etapa 6 — beta.83 (29/11/2026)
- `UI/Fx.cs`: confete, faísca, texto que sobe, moedas até o caixa e brilho, com o tween próprio (ADR-0005), na camada mais alta do canvas e sem raycast; `Pulse` muda só o alfa e liga sozinho por condição.
- Quadro: entrega com pulo, confete e "ENTREGUE!" (Avulso: "+N pts"); etapa concluída com faísca; parcela de marco com moedas até o orçamento; status vermelho e faixa de bug pulsando; coluna no limite de WIP com o cabeçalho aquecendo (laranja discreto).
- Entrega: confete em cada estrela cheia e no contrato concluído, resultado financeiro contando, brilho na faixa de marco. Promoção com confete, brilho e "PROMOÇÃO!". Volta ao escritório: o caixa conta do valor antes do acerto até o atual, com moedas, e os marcos novos acendem com "MARCO NOVO".
- Sem mudança de regra: EditMode 478/478, PlayMode 28/28, golden master 33/33 sem regravar.
- Builds WebGL e Windows em `Kanban\Builds`, beta.83 na DLL.
- WebGL a 1280 × 720, contrato seguro do Colégio Aurora: cabeçalho de Desenvolvimento aquecido com WIP 2/2; "PRECISA DE KF-01" pulsando (três capturas seguidas com alfa diferente); "ENTREGUE!" subindo do cartão em Pronto; confete saindo das estrelas da entrega e o resultado chegando a R$ 12.562; no escritório, o caixa contando de R$ 23.448 a R$ 37.562 e "MARCO NOVO" com brilho nos três marcos conquistados. Console sem erros. O confete do cartão entregue, a chuva grande da entrega, as moedas do marco pago e a promoção não foram pegos nas capturas (efeitos de menos de um segundo); a promoção não foi feita no navegador.

### Etapa 7 — beta.84 (29/11/2026)
- Trilhas novas em `MusicComposer`: `Busy` (quadro com o WIP no limite: 116 bpm, baixo em colcheias, chimbal em semicolcheias) e `Delivery` (tom maior com arpejo, depois do jingle da entrega concluída). `MusicComposer.BoardTrack` escolhe: prazo apertado manda, depois `GameState.WipPressure` (metade ou mais das colunas com limite cheias). A troca entre foco e pulso espera 8 s.
- Sons novos sintetizados: estrela (um por estrela cheia, no ritmo da animação), marco (na faixa da entrega e no escritório) e etapa concluída; as moedas tocam ao chegar no caixa. Volume: música pelo controle de música; efeitos pelo volume geral.
- Validação final no Editor pela Unity CLI: EditMode 481/481 (com `ContextMusicTests` e `MusicTests` cobrindo as trilhas novas), PlayMode 28/28. Golden master 33/33 sem regravar.
- Simulador, 4 sementes por dificuldade: `cresce` no Normal chega à Multinacional entre o 20º e o 21º contrato, sem falência; no Pesadelo, 2 de 4 faliram na Grande Empresa (igual desde a etapa 2). `so-contrata` e `parada` param na Pequena. `probe`: 432 contratos, nenhuma semana travada.
- Builds WebGL e Windows em `Kanban\Builds`, beta.84 na DLL.
- Percurso final no WebGL a 1280 × 720, contrato de risco médio do Ateliê Cores do Sul: evento "Começa logo mais duas!" com o custo em cada opção e a faixa DECISÃO; evento "Pedido urgente do cliente" com o cartão aditivo no topo do A Fazer; cabeçalhos aquecidos com WIP cheio; entrega em 6 de 8 semanas com 5 estrelas, comunicação 5/5, acerto com o aditivo de R$ 7.500, retrospectiva sem erro de jogada e o marco "Confiança do cliente". Console sem erros. O som não foi ouvido: o motor de áudio do player não fica exposto à página, então trilhas e sons novos ficam verificados só pelos testes do compositor.
