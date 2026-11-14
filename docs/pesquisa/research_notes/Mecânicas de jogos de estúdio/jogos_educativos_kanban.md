# Jogos educativos e simulações de Kanban, Lean e Agile (referência para o Kanban Dev Studio)

Nota de método: cerca de 20 chamadas de busca e fetch. Vários documentos primários não puderam ser lidos: o artigo da ACM (Heikkilä et al.), o Aaltodoc e o ResearchGate devolveram 403; o PDF do Pizza Game veio binário e não havia Python para extrair o texto. As regras oficiais do getKanban não estão na web aberta. Onde o detalhe não pôde ser confirmado, ele está marcado em "Gaps". Convenção: **[EVIDÊNCIA]** = estudo empírico; **[PRÁTICA]** = relato ou opinião de praticante ou de quem criou o jogo.

## 1. getKanban (Russell Healy): mecânicas e conceitos ensinados

### Takeaway
O getKanban é o jogo de referência da área: é o padrão para novos Accredited Kanban Trainers na turma Kanban System Design (KSD) da Kanban University. O núcleo é um ciclo diário: estratégia → dados por papel → mover cartões → atualizar os gráficos → carta de evento. Ele usa cartões com classes de serviço e ciclos de faturamento de 3 dias. É o modelo mais próximo do Kanban Dev Studio. Mesmo assim, o único estudo acadêmico com ele mostrou motivação alta e ganho de conhecimento fraco.

### Cited Findings
- O getKanban ensina, segundo o índice de jogos Kanban de Klimov: push vs pull, desenho do quadro, limites de WIP, previsão probabilística, lead time, throughput, bloqueios, políticas, classes de serviço (CoS), SLA, gráficos de controle e Cumulative Flow Diagram. A v2 antiga é gratuita. Uma partida dura de 2,5 h a mais de meio dia — [Klimov, Kanban games](https://kirillklimov.com/kanban-games/) [PRÁTICA]
- O mesmo índice diz que o getKanban é a escolha padrão dos novos Accredited Kanban Trainers da Kanban University na turma KSD, porque traz instruções de facilitação bem descritas — [Klimov](https://kirillklimov.com/kanban-games/) [PRÁTICA]
- **Ciclo diário:** definir a estratégia, jogar os dados, mover o quadro, atualizar os gráficos de visibilidade e resolver um evento. O jogo tem "3 day billing cycles", ou seja, faturamento a cada 3 dias — [Yeret / AgileSparks](https://yeret-agility-site.pages.dev/how-i-would-simulate-time-boxed-agile-in-the-getkanban-kanban-board-game) [PRÁTICA]
- **Papéis/capacidade:** dados coloridos representam Analistas, Desenvolvedores e Testadores. Um dado usado na própria especialidade ganha multiplicador; usado fora dela, não ganha — [Yeret](https://yeret-agility-site.pages.dev/how-i-would-simulate-time-boxed-agile-in-the-getkanban-kanban-board-game) [PRÁTICA]
- **Colunas:** Backlog → Ready → Analysis → Development → Test → Deployed — [Yeret](https://yeret-agility-site.pages.dev/how-i-would-simulate-time-boxed-agile-in-the-getkanban-kanban-board-game) [PRÁTICA]
- **Tipos de cartão / classes de serviço:** valor de negócio normal, data fixa, qualidade e expedite. Cada cartão traz o esforço por estação, o que gera a variabilidade típica do trabalho do conhecimento — [Yeret](https://yeret-agility-site.pages.dev/how-i-would-simulate-time-boxed-agile-in-the-getkanban-kanban-board-game) [PRÁTICA]. Observação: a fonte fala em "quality card", não em "intangible". A nomenclatura exata da edição atual não foi confirmada.
- **Assinantes (subscribers):** os slides de Cheryl Hammond sobre a v2 trazem o título "your dice don't earn subscribers" e falam em "low-subscribers stories". Isso indica que cada história tem um valor em assinantes que só é realizado quando ela é entregue — [Hammond, Hacking getKanban v2.0](https://www.slideshare.net/slideshow/hacking-getkanban-v20-advanced-game-mechanics-to-illuminate-lean-by-cheryl-hammond/72721980) [PRÁTICA]
- **Regras e restrições da v2:** a ordem do backlog é fixa; existe o papel de Product Owner; uma história jogada no quadro permanece nele; as decisões só acontecem no standup diário. Hammond adiciona variantes ("Evil Carlos": proibido realocar dados para resolver o gargalo de Test; "Evil subscribers rule"). Segundo ela, quando a realocação é proibida, os jogadores ficam ainda mais convencidos de que realocar resolveria o problema de Test — [Hammond](https://www.slideshare.net/slideshow/hacking-getkanban-v20-advanced-game-mechanics-to-illuminate-lean-by-cheryl-hammond/72721980) [PRÁTICA]
- **Princípios Lean cobertos, segundo Hammond:** variabilidade, falha, economia, tamanho de lote, WIP e filas (Teoria das Restrições). Perguntas de debrief propostas: onde se formam as filas e quanto custa removê-las? Por que nem toda história é tão rápida quanto a mais rápida (comparar o cycle time médio com o melhor)? — [Hammond](https://www.slideshare.net/slideshow/hacking-getkanban-v20-advanced-game-mechanics-to-illuminate-lean-by-cheryl-hammond/72721980) [PRÁTICA]
- O README do kit v2 lista o que o jogo ensina: mecânica do Kanban, times multifuncionais, limitar WIP para criar um sistema "pull", atacar filas e promover o fluxo de valor. Componentes: tabuleiro, cartas de evento e de história, adesivos de bloqueio e um cabeçalho para a coluna Ready — [GitHub bsktcase/getKanbanVersion2](https://github.com/bsktcase/getKanbanVersion2) [PRÁTICA]
- **Relato de jogo (time Microsoft):** priorizar o expedite sobre um item de alto valor foi em parte questão de sorte, já que "a throw of two dice" pode decidir. O time viu gargalos e desperdício de recursos em Analysis. Ao rejogar permitindo dados fora da especialidade, os gargalos diminuíram — [Willy-Peter Schaub, MS blog](https://learn.microsoft.com/zh-tw/archive/blogs/willy-peter_schaub/whats-up-with-us-playing-kanban-games-in-the-garage) [PRÁTICA]
- Uma palestra no InfoQ analisa a estratégia ótima do getKanban, o efeito de diferentes políticas na simulação e o papel da sorte no uso didático. Só o resumo está acessível — [InfoQ](https://www.infoq.com/presentations/getkanban-board-game) [PRÁTICA]
- **Facilitação:** perguntar "o que aconteceria sem limites de WIP?" costuma levar o time a perceber que começar trabalho demais reduz throughput e receita. Backlog Ready em excesso e Ready vazio são ambos desperdícios a discutir — [Yeret](https://yeret-agility-site.pages.dev/how-i-would-simulate-time-boxed-agile-in-the-getkanban-kanban-board-game) [PRÁTICA]

### Inferences
- Mapeamento para o Kanban Dev Studio: dados por especialidade correspondem a capacidade por papel; o multiplicador de especialidade dá um custo real ao trabalho fora da especialidade (swarming); cartões com esforço por estação geram variabilidade; o faturamento em ciclos fixos liga fluxo a resultado financeiro; cartas de evento produzem choques como expedite, bloqueio e defeito.
- A ressalva sobre sorte no InfoQ e no relato da Microsoft indica que o feedback deve separar decisão de sorte. Por exemplo, mostrar o que se esperava daquela política ao lado do que de fato aconteceu.

### Gaps
- Não confirmei a fórmula de receita por assinante nem o nome atual das classes de serviço (a fonte diz "quality"; o enunciado da tarefa diz "intangible"). Também não confirmei o número de dados por papel, as WIP padrão nem o momento em que o CFD e o gráfico de cycle time são introduzidos. Para isso seria preciso o rulebook oficial (getkanban.com) ou o guia de facilitação em PDF do repositório bsktcase, que não foi aberto.

## 2. Outros jogos: Featureban, Kanban Pizza, TWiG, Penny/Ball Point e outros

### Takeaway
Os jogos curtos (60 a 120 min) seguem quase todos a mesma pedagogia em camadas: a rodada 1 só visualiza o trabalho, a rodada 2 acrescenta limite de WIP sem resetar o quadro, a rodada 3 acrescenta métricas, e depois vem o debrief. A variabilidade vem de moeda, cartas ou dados. O Pizza Game acrescenta pontuação econômica com penalidade por desperdício e auto-organização do espaço de trabalho.

### Cited Findings
- **Featureban (Mike Burrows)**
  - Mecânica: a variação vem de um baralho; a versão 3.0, de 2019, é a recomendada e usa só cartas, com regras para "red/black". As versões 2.2 e 2.3 usam moeda.
  - Rodadas: 1) só gestão visual; 2) WIP adicionado (o facilitador sugere 3 por coluna) sem resetar o quadro; 3) métricas, com folhas de captura e planilha Excel que gera os gráficos; 4) rodada opcional.
  - Jogo: no standup os jogadores dizem qual cor tiraram e discutem os movimentos, sem turnos. O backlog é reposto antes de acabar.
  - Debrief: deixar a pessoa descobrir jogando e consolidar no debrief, sem ensinar antes. Não falar em "colaboração" até que os participantes notem que ela melhorou. Discutir por que foi o facilitador, e não o time, quem impôs o WIP.
  - Licença: CC BY-SA 4.0.
  - Fonte: [Agendashift – Featureban](https://www.agendashift.com/featureban) [PRÁTICA]
- **Featureban online:** times de 3 a 5 jogadores, um movimento por jogador por "dia". A rodada 1 é pausada quando há cerca de 2 cartões por jogador em progresso. A rodada 2 começa a coletar estatísticas e termina quando o time consegue trabalhar dentro do WIP por 3 a 5 dias. Na rodada 3 o quadro é limpo e mantém-se o WIP; no fim o jogo mostra gráficos das 3 rodadas e gera um relatório em PDF. Há um modo "strict", que bloqueia movimentos ilegais. A página afirma que Featureban, Flowlab e getKanban são os jogos mais usados em aula — [Habr](https://habr.com/en/articles/499050) [PRÁTICA]
- **Variação moeda/WIP:** um time tem 10 dias para entregar 20 itens; a rodada 1 só visualiza, a 2 acrescenta WIP e a 3 acrescenta métricas — [Bakardzhiev, Kanban Policy Game (derivado do Featureban)](https://dokk.org/library/kanban_policy_game_2018_Bakardzhiev) [PRÁTICA]
- **Kanban Pizza Game (agile42)**
  - Premissa: o time gere uma pizzaria e precisa conquistar clientes com qualidade e ganhar dinheiro.
  - Rodadas: a rodada 2 introduz pedidos (e o impacto deles na pontuação), estações e limites de WIP; a rodada 3 introduz uma receita mais difícil ("Pizza Speciale"); na rodada 4 o time se auto-organiza.
  - WIP: os limites fazem o time produzir o que é pedido e evitar a perda de pontos por material não usado.
  - Encerramento: "desenhe seu fluxo incluindo os limites de WIP" e melhore de forma colaborativa e experimental.
  - Facilitação: o agile42 alerta para não deixar o jogo virar "mindless entertainment, a cut-throat competition or total chaos".
  - Fontes: [DOKK – Kanban Pizza Game (agile42)](https://dokk.org/library/kanban_pizza_game_2013_agile42); [Agile Alliance PDF](https://www.agilealliance.org/wp-content/uploads/2016/01/Kanban-Pizza-Game-AllIncluded.pdf) [PRÁTICA]. Os valores exatos de pontuação não foram extraídos.
- **TWiG (The WiP Game, Klaus Leopold / Leanability):** simulação leve de um sistema pull com limite de WIP. Dura cerca de 90 min com explicação e debrief. Inspira-se na simplicidade do Featureban e nas dinâmicas orientadas a eventos do getKanban. Os participantes vivem na prática que "local optimization is not enough" e que os lead times mudam conforme o trabalho se acumula. A Leanability diz que o TWiG não é uma simulação de aprendizagem e que exige conhecimento prévio de WIP. A ActionableAgile o oferece online e gratuito para turmas, ou seja, as duas fontes enquadram o jogo de formas diferentes — [Leanability TWiG](https://leanability.netlify.app/en/twig); [ActionableAgile – Play TWiG](https://actionableagile.com/play-twig/) [PRÁTICA]
- **Catálogo de outros jogos com o conceito-alvo:** fonte de todos os itens: [Klimov](https://kirillklimov.com/kanban-games/) [PRÁTICA]
  - Penny/Coin Game: tamanho de lote, restrições.
  - Ball Point Game: trabalho em equipe, kaizen, fluxo, previsão.
  - Ball Flow Game: lead time, throughput e CFD.
  - Lego Flow Game: compara lote/estágio, timebox e fluxo.
  - Sudokuban: WIP, pull, lead time, expedites.
  - Multitasking Name Game: custo do multitasking; usado na turma Team Kanban Practitioner.
  - Kanban Policy Game: políticas explícitas.
  - GWAN: custo do atraso, troca de contexto.
  - Okaloa Flowlab: muitos AKTs o usam em KSD e KSI.
  - Beer Game: efeitos sistêmicos.
- O índice de Klimov não lista "Lean Coffee". Lean Coffee é um formato de reunião, não uma simulação de fluxo — [Klimov](https://kirillklimov.com/kanban-games/) [PRÁTICA]

### Inferences
- A sequência que reaparece em vários jogos (visualizar → limitar WIP → medir) é uma boa estrutura de fases para o Kanban Dev Studio. Uma boa opção é desbloquear WIP e métricas progressivamente, sem resetar o quadro, para que o aluno compare o antes e o depois no mesmo contexto.
- O Pizza Game mostra uma forma simples de deixar o custo do WIP visível: pontuar só o que foi entregue e penalizar o estoque parado.

### Gaps
- As regras de cada naipe do Featureban (significado de red/black, bloqueio, ajuda) não estavam nas páginas lidas.
- Não obtive a tabela de pontuação do Pizza Game.
- Não encontrei a mecânica do TWiG (cartas ou dados, eventos).
- Não encontrei fonte primária da Kanban University para o TWiG.

## 3. Quais mecânicas ensinam melhor cada conceito

### Takeaway
As fontes de praticantes convergem: o WIP se aprende contrastando rodadas com e sem limite; o pull, com uma regra que só deixa puxar havendo capacidade a jusante; as métricas, com gráficos atualizados a cada dia e discutidos no debrief; o swarming, com capacidade especializada e penalidade quando ela é usada fora da especialidade. Tratei a dívida técnica pelo TechDebt Game. Não encontrei comparação empírica entre mecânicas.

### Cited Findings
- **WIP / push vs pull:** a rodada 2 do Featureban adiciona WIP ao mesmo quadro, e o debrief explora o porquê — [Agendashift](https://www.agendashift.com/featureban). No getKanban, perguntar "e sem WIP?" mostra que começar demais derruba throughput e receita — [Yeret](https://yeret-agility-site.pages.dev/how-i-would-simulate-time-boxed-agile-in-the-getkanban-kanban-board-game) [PRÁTICA]
- **Gargalo e swarming:** no getKanban, o dado fora da especialidade perde o multiplicador — [Yeret](https://yeret-agility-site.pages.dev/how-i-would-simulate-time-boxed-agile-in-the-getkanban-kanban-board-game). Ao permitir dados fora da especialidade, o time da Microsoft reduziu os gargalos — [Schaub](https://learn.microsoft.com/zh-tw/archive/blogs/willy-peter_schaub/whats-up-with-us-playing-kanban-games-in-the-garage) [PRÁTICA]
- **Filas e cycle time:** o debrief compara o cycle time médio com o melhor e identifica as filas sem valor — [Hammond](https://www.slideshare.net/slideshow/hacking-getkanban-v20-advanced-game-mechanics-to-illuminate-lean-by-cheryl-hammond/72721980) [PRÁTICA]
- **Métricas (lead time, throughput, CFD):** o getKanban atualiza os gráficos todo dia — [Yeret](https://yeret-agility-site.pages.dev/how-i-would-simulate-time-boxed-agile-in-the-getkanban-kanban-board-game). O Featureban online gera gráficos comparando as rodadas — [Habr](https://habr.com/en/articles/499050). O Ball Flow Game é dedicado a lead time, throughput e CFD — [Klimov](https://kirillklimov.com/kanban-games/) [PRÁTICA]
- **Classes de serviço:** cartões de data fixa e de expedite misturados aos normais forçam decisões de prioridade — [Yeret](https://yeret-agility-site.pages.dev/how-i-would-simulate-time-boxed-agile-in-the-getkanban-kanban-board-game); [Schaub](https://learn.microsoft.com/zh-tw/archive/blogs/willy-peter_schaub/whats-up-with-us-playing-kanban-games-in-the-garage) [PRÁTICA]
- **Políticas explícitas:** o Kanban Policy Game é dedicado a elas — [Bakardzhiev](https://dokk.org/library/kanban_policy_game_2018_Bakardzhiev). O Pizza Game termina com o time desenhando o próprio fluxo com WIP — [DOKK agile42](https://dokk.org/library/kanban_pizza_game_2013_agile42) [PRÁTICA]
- **Reposição (replenishment):** o Featureban repõe o backlog antes que acabe — [Agendashift](https://www.agendashift.com/featureban). No getKanban, Ready em excesso e Ready vazio são desperdícios — [Yeret](https://yeret-agility-site.pages.dev/how-i-would-simulate-time-boxed-agile-in-the-getkanban-kanban-board-game) [PRÁTICA]
- **Dívida técnica e retrabalho (TechDebt Game)**
  - Mecânica: dois dados. Tomar dívida técnica conscientemente completa uma tarefa na hora. A dívida de um ticket bloqueia dígitos nos tickets dependentes. Pagar a dívida custa um turno inteiro e só dá certo com 4–6 (dívida de feature) ou 5–6 (dívida de arquitetura). Há cartas de evento negativas e cartas de ação positivas. A dívida acelera no curto prazo e reduz a pontuação final.
  - Resultados: 46 praticantes em 13 sessões. 26 de 44 relataram mudança de atitude e 27 de 34 planejavam mudar comportamento. Os dados são autorrelatados e de curto prazo.
  - Fonte: [Berenguer et al., TechDebt Game (arXiv 2502.02174)](https://arxiv.org/html/2502.02174) [EVIDÊNCIA, autorrelato]
- **Recompensa atrasada e sorte:** no getKanban, os dados não geram assinantes; só a entrega gera — [Hammond](https://www.slideshare.net/slideshow/hacking-getkanban-v20-advanced-game-mechanics-to-illuminate-lean-by-cheryl-hammond/72721980). A sorte afeta o aprendizado — [InfoQ](https://www.infoq.com/presentations/getkanban-board-game) [PRÁTICA]

### Inferences
- No Kanban Dev Studio, a dívida técnica pode seguir o modelo do TechDebt Game: um atalho que acelera agora e, depois, bloqueia ou aumenta o esforço dos cartões dependentes, com o pagamento consumindo capacidade.
- A revisão e o aceite do cliente podem ser um estágio que devolve o cartão (retrabalho) com uma probabilidade que cresce com a dívida.

### Gaps
- Não encontrei estudo que compare a eficácia de mecânicas específicas, por exemplo WIP com contraste de rodadas vs sem.
- Não encontrei fonte específica sobre mecânicas de aceite do cliente em jogos Kanban.

## 4. Evidência de aprendizagem, MEEGA+ e armadilhas comuns

### Takeaway
A evidência empírica sobre jogos de Kanban é escassa e mista. O estudo principal, com o getKanban na Aalto (ICSE-SEET 2016), relata motivação alta, mas sem efeito significativo na transferência de conhecimento. Os alunos aprenderam a estrutura do quadro, mas não que o objetivo é a gestão do fluxo por pull. O MEEGA+ é o modelo dominante para avaliar esse tipo de jogo, mas mede percepção, não ganho medido. Não encontrei jogo de Kanban avaliado com MEEGA+.

### Cited Findings
- Heikkilä, Paasivaara & Lassenius, "Teaching university students Kanban with a collaborative board game", ICSE 2016 Companion (SEET), pp. 471–480. Jogo colaborativo de Kanban numa disciplina de gestão de projetos de software da Aalto — [researchr](https://researchr.org/publication/HeikkilaPL16); [ACM DL](https://dl.acm.org/doi/10.1145/2889160.2889201) [EVIDÊNCIA]
- Segundo um trabalho posterior que o cita, o jogo (GetKanban v4.0) foi avaliado contra objetivos de aprendizagem definidos antes. Os jogadores o acharam motivador, mas ele não teve efeito significativo na transferência de conhecimento de Kanban — [TechDebt Game, related work](https://arxiv.org/html/2502.02174) [EVIDÊNCIA, secundária]
- Um resumo de busca, sem confirmação no texto completo, diz que os diários de aprendizagem mostraram que os alunos entenderam a estrutura básica do quadro, mas que o jogo não ensinou que o objetivo do Kanban é a gestão do fluxo por pull — [ResearchGate (403, não verificado)](https://www.researchgate.net/publication/303296640_Teaching_university_students_Kanban_with_a_collaborative_board_game) [EVIDÊNCIA, não verificada]
- Contraexemplo na dívida técnica: o jogo Hard Choices, com 41 estudantes de TI, mostrou melhora significativa entre pré e pós-teste — [TechDebt Game, related work](https://arxiv.org/html/2502.02174) [EVIDÊNCIA, secundária]
- O PlayScrum foi avaliado como divertido e eficaz por 13 alunos de mestrado (amostra pequena e percepção) — [TechDebt Game](https://arxiv.org/html/2502.02174) [EVIDÊNCIA fraca]
- **MEEGA+:** um mapeamento retrospectivo de 2025 encontrou 166 artigos, com 170 estudos avaliando 178 jogos, e conclui que o modelo é amplamente aceito. O MEEGA original foi criado para jogos de ensino de Engenharia de Software — [RBIE, MEEGA/MEEGA+ Retrospective](https://journals-sol.sbc.org.br/index.php/rbie/article/view/5148) [EVIDÊNCIA]
- O MEEGA+ mede a qualidade percebida (experiência do jogador e aprendizagem percebida). Foi validado com 26 estudos de caso e 509 alunos — [GQS/UFSC MEEGA](https://gqs.ufsc.br/meega/) [EVIDÊNCIA]
- Exemplo de resultado com MEEGA+ em ES: o MPS Manager (qualidade de processo) foi avaliado em 4 turmas de 3 universidades, com 83 alunos e cerca de 55% de concordância geral nas dimensões — [MPS Manager](https://www.ceeol.com/search/article-detail?id=1372823) [EVIDÊNCIA]
- O SCRUM-Scape (RPG de Scrum, SBIE 2016) foi desenvolvido com o processo ENgAGED e avaliado com MEEGA; a maioria dos participantes achou o jogo divertido — [SBIE](https://sol.sbc.org.br/index.php/sbie/article/view/41690) [EVIDÊNCIA, percepção]
- Um estudo de jogo digital de Kanban baseado em investigação ("Inquiry Based Learning with Kanban Game") teria tido 74 alunos, melhora no conhecimento de ágil e o desafio percebido como preditor forte da aprendizagem. Não consegui verificar: o ResearchGate devolveu 403 e uma busca pelo título não confirmou os números — [ResearchGate](https://www.researchgate.net/publication/339262941_Inquiry_Based_Learning_with_Kanban_Game) [NÃO VERIFICADO]
- **Armadilhas segundo praticantes:**
  - o jogo virar entretenimento sem reflexão, competição feroz ou caos — [agile42 via DOKK](https://dokk.org/library/kanban_pizza_game_2013_agile42);
  - ensinar antes de deixar a pessoa descobrir, em vez de consolidar no debrief — [Agendashift](https://www.agendashift.com/featureban);
  - a sorte nos dados confundir a lição — [InfoQ](https://www.infoq.com/presentations/getkanban-board-game); [Schaub](https://learn.microsoft.com/zh-tw/archive/blogs/willy-peter_schaub/whats-up-with-us-playing-kanban-games-in-the-garage);
  - eventos injustos quando o time não pode planejar em torno deles — [Yeret](https://yeret-agility-site.pages.dev/how-i-would-simulate-time-boxed-agile-in-the-getkanban-kanban-board-game);
  - restrições artificiais que reforçam a crença errada, como o "Evil Carlos" — [Hammond](https://www.slideshare.net/slideshow/hacking-getkanban-v20-advanced-game-mechanics-to-illuminate-lean-by-cheryl-hammond/72721980) [PRÁTICA].

### Inferences
- O resultado da Aalto, com motivação alta e transferência fraca, é o principal alerta para o Kanban Dev Studio. Avaliar só com MEEGA+, que é percepção, pode mostrar um resultado positivo sem aprendizagem real. Convém somar um pré e pós-teste de conceitos (pull, WIP, Little's Law, leitura de CFD), como fez o Hard Choices.
- Para não repetir o "aprendeu o quadro, não o pull", o jogo deve tornar explícito no feedback e no debrief o efeito causal do WIP sobre lead time e receita. Por exemplo: rodadas em contraste e gráficos comparativos, como no Featureban online, ou perguntas guiadas, como as de Hammond.
- O desafio percebido como preditor (não verificado) e a crítica a "muita gestão" sugerem calibrar a dificuldade e manter o foco nas decisões de fluxo, não na microgestão.

### Gaps
- Não consegui ler o texto completo de Heikkilä et al. 2016: amostra, instrumentos e números exatos.
- Não encontrei um jogo especificamente de Kanban avaliado com MEEGA+ no SBIE, SBES ou RBIE; as buscas trouxeram jogos de Scrum, gestão de projetos e qualidade de processo.
- Não encontrei metanálise do efeito de jogos de Kanban ou Ágil sobre a aprendizagem medida.
- Não busquei especificamente na revista Simulation & Gaming.
- O "Kanban in software engineering education: An outline of the literature" (ResearchGate 331972351) não abriu (403).
