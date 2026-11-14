# Game Dev Tycoon (Greenheart Games, 2012/2013): mecânicas como referência de design

> Nota de método: a wiki oficial (gamedevtycoon.fandom.com) bloqueou o acesso automatizado (HTTP 402), e o Wayback Machine e o BreezeWiki também não abriram. Por isso, quase todos os números abaixo vêm de **guias da comunidade, posts de fórum, um espelho em Blogspot da tabela de dados da wiki e reviews**. Cada item diz de onde veio. Trate os valores como aproximados e dependentes da versão (o jogo mudou em v1.3.9, v1.4, v1.5.x). Nenhum número desta nota foi conferido dentro do jogo.

## Progressão: estágios de escritório (garagem, escritórios, escritório grande), desbloqueios, custos e tempo

### Takeaway
O jogo tem 4 estágios físicos: garagem, 1º escritório, 2º escritório (maior) e um escritório/campus com laboratórios. Cada mudança é liberada por **caixa acumulado**, **número de funcionários** e, segundo algumas fontes, data no jogo e fãs. Cada mudança multiplica o custo fixo mensal. O efeito de pacing é um degrau de risco: a mudança abre capacidade, mas a despesa sobe na hora.

### Cited Findings
- O jogo começa numa garagem, sem funcionários, com pouco dinheiro e poucas opções para o primeiro jogo. — [StrategyWiki (snippet de busca)](https://strategywiki.org/wiki/Game_Dev_Tycoon)
- O capital inicial é de 70.000, e custos mensais drenam o caixa. A primeira plataforma é PC ou uma máquina estilo Commodore 64. — [GameGrin review](https://www.gamegrin.com/reviews/game-dev-tycoon-review/)
- A campanha dura 35 anos de jogo e termina com uma pontuação final. Depois dá para continuar sem eventos roteirizados. — [GameGrin](https://www.gamegrin.com/reviews/game-dev-tycoon-review/)
- Gates de escritório segundo o Cheatbook (guia da comunidade):
  - 1º escritório: liberado na garagem com 1M de caixa.
  - Escritório seguinte: Y11 M6 W2, 2 funcionários, 5M.
  - Escritório grande ("technology park"): Y13 M9 W2, 4 funcionários, 16M.
  - Esses rótulos de data são estranhos e talvez sejam um "ano mínimo", não uma data fixa. — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm)
- Outro guia da comunidade diz que a opção de mudar aparece com cerca de 1M de capital e recomenda esperar perto de 2M. Depois da mudança, o overhead mensal fica em torno de 32.000, "4x o da garagem". — snippet de guia via [busca agregada (player.one / cubix)](https://player.one/game-dev-tycoon-success-guide-tips-tricks-ios-intermediate-employees-122169); fonte de qualidade incerta
- Jogador no fórum oficial (2013): só aparece a opção de ir para o escritório seguinte com **3 funcionários**. Ele sugere contratar um nível 1 de cerca de 20k só para cumprir o requisito. Ele também associa o momento da mudança a cerca de 250k fãs. — [Greenheart forum, Gameplay Tips](https://forum.greenheartgames.com/t/game-dev-tycoon-gameplay-tips/4761)
- No último escritório, o mesmo autor recomenda montar o time completo de 6, porque os candidatos são melhores (nível 3 vira comum). — [Greenheart forum](https://forum.greenheartgames.com/t/game-dev-tycoon-gameplay-tips/4761)
- **R&D Lab:** custa 5M para construir e exige o escritório final mais um Design Specialist. As fontes divergem sobre o caixa necessário: um guia fala em cerca de 20M no banco, um post de fórum em cerca de 10M. — [strategygame.org](https://strategygame.org/game-dev-tycoon-guide-best-combos-research-order-and-late-game-money/); [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm); [resultado de busca: Fandom R&D Lab / thread](https://gamedevtycoon.fandom.com/wiki/R%26D_Lab)
- **Hardware Lab:** mais 5M. Exige a pesquisa "Hardware" (800 RP), o R&D Lab e um Technology Specialist. — [strategygame.org](https://strategygame.org/game-dev-tycoon-guide-best-combos-research-order-and-late-game-money/); [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm)
- O R&D Lab funciona por **orçamento**: a produção depende do budget definido, e sem projeto ativo gera RP genéricos. — snippet da [Fandom R&D Lab](https://gamedevtycoon.fandom.com/wiki/R%26D_Lab) via busca
- A partir do 2º escritório a interação se divide em dois menus: clicar no fundo abre ações do estúdio, e clicar num personagem abre ações individuais como pesquisa e treino. — [Greenheart forum](https://forum.greenheartgames.com/t/how-to-survive-during-office-stage-o0/2219) (snippet)
- Regra prática de guia: mude quando o escritório estiver cheio e o caixa cobrir pelo menos 6x o novo aluguel mensal. — guia de comunidade (snippet de busca, fonte de baixa qualidade)

### Inferences
- O padrão de design é que **capacidade e custo fixo crescem em degraus discretos**, com requisitos múltiplos (dinheiro, gente, às vezes tempo). Isso cria momentos de decisão claros ("estou pronto para crescer?") e evita crescimento linear sem atrito.
- Exigir um número mínimo de funcionários força o jogador a experimentar a mecânica de time antes de escalar. O "funcionário só para bater requisito" mostra que gates rígidos podem virar burocracia sem significado.
- Para Kanban Dev Studio: o escritório pode virar o "limite de WIP físico" (colunas e mesas). Cada upgrade sobe o custo fixo e o limite de pessoas.

### Gaps
- Custo exato de cada mudança, aluguel mensal por estágio e o cap de staff por escritório (comumente citado como garagem 1, escritório 2 com até 4 contratados, escritório final com até 6) não foram confirmados por fonte acessível. A wiki estava bloqueada.
- Não consegui confirmar se fãs são requisito formal para a mudança ou só correlação.

## Pesquisa / árvore de tecnologia: research points, tópicos, engines, custom engine, gating

### Takeaway
Research Points (RP) são uma segunda moeda, separada do dinheiro. Vêm de desenvolver jogos, de relatórios pós-lançamento e de contratos. São gastos em tópicos, features de engine, treinos e projetos grandes. Quase toda pesquisa custa **RP e dinheiro**, e a engine própria é o ponto onde as features pesquisadas viram qualidade.

### Cited Findings
- Os RP vêm do desenvolvimento, dos relatórios de vendas/jogo (Game Report) e de contratos. Eles desbloqueiam novos tópicos. — [GameGrin](https://www.gamegrin.com/reviews/game-dev-tycoon-review/); [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm)
- Destructoid: os RP desbloqueiam tópicos e tecnologia e evoluem as habilidades dos funcionários. A renda inicial vem sobretudo de contratos, que também dão RP. — [Destructoid](https://www.destructoid.com/reviews/review-game-dev-tycoon/)
- Custos em RP de projetos grandes do R&D Lab (Cheatbook):
  - Internet Opportunities: 500
  - Own Convention: 500
  - Hardware: 800
  - MMO: 800
  - Codename: Grid: 800
  - AAA Games: 800
  - Destravar 3D Graphics V6: 800
  - Destravar 3D Graphics V7: 1000

  — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm); Internet = 500 e Hardware = 800 também em [strategygame.org](https://strategygame.org/game-dev-tycoon-guide-best-combos-research-order-and-late-game-money/)
- Pesquisa normal de engine no fim do jogo: 3D Graphics V6 custa 250 RP + 1,2M, e V7 custa 300 RP + 1,6M. — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm)
- Níveis de tecnologia gráfica usados no cálculo (dados da wiki, espelho v1.43/1.5): Text Based = 0; 2D V1 a V5 = 1, 2, 2, 3, 3; 3D V1 a V7 = 1 a 7. — [espelho Blogspot da wiki](https://wardicund1999.blogspot.com/2021/11/game-dev-tycoon-design-technology-ratio.html)
- Gates de conteúdo por tecnologia (Cheatbook):
  - Jogo **Large** exige 2D Graphics V4 ou 3D V3.
  - Jogo **AAA** exige 3D V5+, 3 especialistas em áreas relevantes e um jogo Large com média ≥ 9,25.
  - Jogo **Medium** precisa de cerca de 100k fãs para remover um teto de nota.

  — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm)
- Engine própria nomeada: um site de fã cita 50.000 para criar. Fonte de confiabilidade baixa, e a página parece misturar informações. — [Google Sites fan wiki](https://sites.google.com/ecsd.us/fluffs-store/wiki/game-dev-tycoon-2-0-wiki)
- Engine licensing é liberado depois de 10 engines próprias e gera renda mensal por um período. — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm)
- Dica de fórum: ligue só **uma feature nova de engine por jogo**. Features pequenas (cerca de 10k) renderam notas perto de 8, e maiores, 9+. — [Greenheart forum](https://forum.greenheartgames.com/t/game-dev-tycoon-gameplay-tips/4761)
- Guia: faça uma engine nova a cada poucos lançamentos, porque engine "velha" pesa na nota. Jogadores dizem que quando a nota "trava" ou cai, a engine provavelmente está obsoleta. — [strategygame.org](https://strategygame.org/game-dev-tycoon-guide-best-combos-research-order-and-late-game-money/); [Steam discussion (snippet)](https://steamcommunity.com/app/239820/discussions/0/530646080854935183)
- "Boost" aumenta muito a produção, mas reduz a eficiência depois. — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm)

### Inferences
- **Duas moedas** (dinheiro e RP) criam trade-offs ortogonais: contrato dá dinheiro e RP, mas não dá fãs. Jogo próprio dá fãs e potencialmente muito dinheiro, mas tem risco.
- A **engine** funciona como "plataforma interna": a pesquisa só vira valor quando o jogador investe tempo e dinheiro para empacotá-la. É um bom análogo para "dívida técnica / refatoração / framework interno" num jogo sobre software.
- O gating de tamanho de projeto por tecnologia, fãs e especialistas impede saltos prematuros.

### Gaps
- Custos exatos de tópicos individuais, features de engine iniciais e o custo de criar engine na versão atual não foram confirmados (wiki bloqueada).

## Contratos, trabalho por encomenda vs produto próprio; caixa inicial; publishers

### Takeaway
Contratos são a rede de segurança do começo: renda e RP previsíveis, sem fãs. Publishers dão adiantamento e risco menor em troca de royalties e metas de nota. O jogo próprio (self-publish) é o caminho de maior retorno, mas na prática exige uma base de fãs.

### Cited Findings
- No começo, a renda vem principalmente de contratos, que também dão RP. — [Destructoid](https://www.destructoid.com/reviews/review-game-dev-tycoon/)
- Jogador de fórum: jogo grande self-published precisa de cerca de 250k fãs. Um grande hit via publisher rende cerca de 65k a 70k fãs, e com mais 1 ou 2 jogos via publisher chega-se a 90k a 100k, ponto em que jogos médios self-published vendem bem. — [Greenheart forum](https://forum.greenheartgames.com/t/game-dev-tycoon-gameplay-tips/4761)
- Escolha deals com **royalty alto e expectativa de nota razoável**. — [Greenheart forum](https://forum.greenheartgames.com/t/game-dev-tycoon-gameplay-tips/4761)
- Publisher limita o ganho em troca de segurança. Um guia sugere que, com cerca de 20M no banco, já não é preciso usá-los. — [strategygame.org](https://strategygame.org/game-dev-tycoon-guide-best-combos-research-order-and-late-game-money/)
- Royalty baixo ainda pode valer a pena quando a combinação é forte e o ganho de fãs é alto. — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm)
- Licença de plataforma tem custo por jogo: G64 (estilo C64) cerca de 20k contra PC cerca de 5k. — [Greenheart forum](https://forum.greenheartgames.com/t/game-dev-tycoon-gameplay-tips/4761)
- Matching de tendência de mercado: +50% de vendas, e as tendências mudam a cada poucos meses (fonte fraca). — [Google Sites fan wiki](https://sites.google.com/ecsd.us/fluffs-store/wiki/game-dev-tycoon-2-0-wiki)
- Marketing: há um estande tipo E3 que gera hype, mas o jogo não mostra o quanto o hype afeta as vendas. — [Destructoid](https://www.destructoid.com/reviews/review-game-dev-tycoon/)
- DLC: cerca de 5.000 por jogo lançado, com dinheiro e fãs imediatos (fonte fraca). — [Google Sites fan wiki](https://sites.google.com/ecsd.us/fluffs-store/wiki/game-dev-tycoon-2-0-wiki)

### Inferences
- O tripé **contrato → publisher → self-publish** é uma escada de risco e retorno que acompanha a maturidade do estúdio. Para Kanban Dev Studio, ele mapeia bem para "freela/serviço → cliente grande com SLA/meta → produto próprio SaaS".
- Publishers com **meta de nota** introduzem um contrato de qualidade explícito. É um análogo direto de critérios de aceite e Definition of Done.

### Gaps
- Faixas de pagamento de contratos (small/medium/large), multas por atraso, duração e percentuais típicos de royalty: nada encontrado em fonte acessível.

## Staff: contratação, salários, atributos, treino, especialização, burnout/férias, limite por escritório

### Takeaway
Funcionários têm 4 atributos (Design, Technology, Speed, Research) e uma barra de eficiência que cai com o trabalho contínuo e se recupera com férias. Contratar começa com uma busca paga, que retorna 3 candidatos. O treino gasta dinheiro e/ou RP, e a especialização exige nível alto e é requisito para jogos AAA e para os laboratórios.

### Cited Findings
- Para liberar a contratação, o dono faz o treino "Staff Management" uma vez, por 25K. Cada contratado pode fazer um "Welcome Training" uma vez, por 10K, que aumenta a eficiência inicial. — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm)
- Busca de candidatos: cerca de 80k mostra 3 candidatos, e o tier seguinte custa cerca de 440k, o que "quebra você no começo". — [Greenheart forum](https://forum.greenheartgames.com/t/game-dev-tycoon-gameplay-tips/4761)
- Critérios de contratação (jogador):
  - Prefira nível 2; nível 1 exige treino demais.
  - Speed baixo (< 200) é ok, porque o treino de speed rende mais.
  - Research ≥ 200, porque gera "bolhas" de RP.
  - Design/Tech > 250 é aceitável e > 300 é forte.
  - Time neutro gera cerca de 1,25 bolha de design por bolha de tech.

  — [Greenheart forum](https://forum.greenheartgames.com/t/game-dev-tycoon-gameplay-tips/4761)
- Treine **uma vez entre jogos**: treinar em sequência tem retorno decrescente. Treinar Research cedo aumenta os RP de todos os jogos futuros. — [Greenheart forum](https://forum.greenheartgames.com/t/game-dev-tycoon-gameplay-tips/4761)
- Especialização: exige nível 7, 200 RP e 5M. Também exige limiares de Design/Tech por área, calculados como 900 × peso da área (ex.: Engine 180 D / 720 T; Graphics 450 / 450). — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm); fórmula "900 × peso" em [espelho da wiki](https://wardicund1999.blogspot.com/2021/11/game-dev-tycoon-design-technology-ratio.html)
- Pesos Tech/Design por área de desenvolvimento (dados da wiki):

  | Área | Tech/Design |
  |---|---|
  | Engine | 80/20 |
  | Gameplay | 20/80 |
  | Story/Quests | 20/80 |
  | Dialogues | 10/90 |
  | Level Design | 60/40 |
  | AI | 80/20 |
  | World Design | 40/60 |
  | Graphics | 50/50 |
  | Sound | 40/60 |

  — [espelho da wiki](https://wardicund1999.blogspot.com/2021/11/game-dev-tycoon-design-technology-ratio.html)
- Tamanho de time ótimo por tamanho de jogo: Small 1, Medium 3, Large 5, AAA 6 (dados da wiki). — [espelho da wiki](https://wardicund1999.blogspot.com/2021/11/game-dev-tycoon-design-technology-ratio.html)
- O Cheatbook confirma a carga equivalente a 3 / 5 / 6 pessoas e diz para manter cada funcionário em no máximo 100% de carga. — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm)
- Férias: usadas quando a barra de eficiência cai após trabalho prolongado. Não resolvem o caso do recém-contratado, que precisa do Welcome Training. — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm)
- Desenvolvedores cansados produzem menos pontos de Tech e Design. — guia da comunidade (snippet de busca)
- Cada funcionário tem afinidade de gênero, e usá-lo no gênero certo dá bônus de qualidade. — snippet de busca (fan wiki, fonte fraca)

### Inferences
- **Eficiência e férias** é um burnout simples e legível, com um trade-off de timing claro: parar agora ou entregar mais lento. Bom para ensinar ritmo sustentável, um princípio ágil.
- **Tamanho ótimo de time por tamanho de projeto**: time acima do ótimo dá rendimento decrescente. É um análogo natural da Lei de Brooks e de limites de WIP.
- A **especialização** conecta progressão individual a desbloqueios de estúdio (AAA, laboratórios). Isso faz o investimento em pessoas virar estratégia, não só manutenção.

### Gaps
- Escala de salários mensais por nível e custo exato de cada treino (Design, Tech, Speed, Research): não encontrados em fonte acessível.
- Limite formal de staff por escritório: não confirmado. Ver Gaps de Progressão.

## Ritmo econômico: caixa inicial, curva de receita/despesa, falência, anti-estagnação e anti-snowball

### Takeaway
O jogador começa com cerca de 70k e um custo fixo mensal pequeno. O caixa negativo é tolerado até um limite, e passar dele é game over. O principal freio anti-snowball é a nota relativa ao próprio recorde (Top Score), somada aos custos fixos crescentes por estágio e à obsolescência de engine e plataforma.

### Cited Findings
- O capital inicial é de 70.000, com custos mensais. — [GameGrin](https://www.gamegrin.com/reviews/game-dev-tycoon-review/)
- Guia de speedrun "GameOver%": o game over acontece ao chegar a cerca de -54k no vermelho. Guia antigo (~8 anos). — [speedrun.com GDT guide](https://www.speedrun.com/gdt/guides/f1zz6) (snippet de busca)
- Há um "banco" que pede dinheiro de volta (thread de bug), o que indica um empréstimo/cheque especial com cobrança. — [Greenheart forum "Bank asks too much money"](https://forum.greenheartgames.com/t/bug-bank-asks-to-much-money/2672) (só título/snippet)
- No modo pirata (versão crackeada distribuída pelos próprios devs), o estúdio acaba falindo por pirataria. — [PC Gamer](https://www.pcgamer.com/indie-development-sim-game-dev-tycoon-gives-pirates-a-taste-of-their-own-torrenting/); [Engadget](https://www.engadget.com/2013/04/29/game-dev-tycoon-creator-punishes-pirates-with-in-game-bankruptcy/)
- Nas mudanças de escritório, o overhead sobe para cerca de 32k/mês, 4x o da garagem (guia, fonte incerta). — snippet de guia da comunidade
- Anti-snowball pela nota: a nota de review depende da comparação com o seu próprio melhor resultado anterior. Um jogo bom pode cair de ~9 para ~7 se os dois anteriores foram muito bem avaliados. — [dshen6, "Clarity in Game Dev Tycoon"](https://dshen6.github.io/posts/clarity-in-game-dev-tycoon); [Greenheart forum "How games are scored"](https://forum.greenheartgames.com/t/how-games-are-scored/2598)
- Um desenvolvedor respondeu no fórum que a wiki antiga refletia a v1.3.9 e que na v1.4 "em grande parte" corrigiram esses problemas. Ou seja, a penalidade relativa foi suavizada em versões posteriores. — [Greenheart forum "[REQ] Game Review Algorithm"](https://forum.greenheartgames.com/t/req-game-review-algorithm/9214) (snippet)
- Mercado de plataformas muda com o tempo: uma combinação ótima numa plataforma morrendo vende pouco. — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm); [GameGrin](https://www.gamegrin.com/reviews/game-dev-tycoon-review/)
- Penalidades de repetição: repetir o par Tópico/Gênero do jogo anterior e lançar sequência menos de 40 semanas depois. — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm); [Greenheart forum](https://forum.greenheartgames.com/t/game-dev-tycoon-gameplay-tips/4761)
- O jogo completo leva cerca de 12 horas. — [strategygame.org](https://strategygame.org/game-dev-tycoon-guide-best-combos-research-order-and-late-game-money/)

### Inferences
- O motor de pacing combina três coisas: **custo fixo em degraus**, uma **barra de qualidade que sobe com o próprio sucesso** e **obsolescência externa** (engines e plataformas). Juntas, mantêm a pressão sem precisar de inimigo.
- Uma lição de design importante: a barra relativa funciona como anti-snowball, mas **escondida ela é percebida como injusta**. O próprio dev revisou esse ponto na v1.4. No Kanban Dev Studio, deixe esse mecanismo explícito, por exemplo: "o mercado agora espera mais de você".
- Uma zona de caixa negativo antes do game over dá margem de recuperação. É bom para jogo educacional, porque o erro vira aprendizado em vez de reset imediato.

### Gaps
- Curva típica de receita por ano, juros do banco e mecânica exata da falência: não confirmados.

## Feedback: notas de review, fãs, curva de vendas, relatórios; como o jogador aprende

### Takeaway
O feedback chega em camadas: bolhas de Design/Tech durante o desenvolvimento, 4 notas de review no lançamento, depois a curva de vendas semanal e, por fim, um Game Report pago em tempo que revela pistas (por exemplo, se uma área recebeu foco demais ou de menos, e se a combinação era boa). Os fatores mais decisivos (razão T/D por gênero, combos ruins, peso das áreas) são escondidos. Essa é a maior crítica de design.

### Cited Findings
- No lançamento aparecem 4 notas de review, que "giram" antes de assentar. Nota 10 exige superar bastante o seu melhor score. — [dshen6](https://dshen6.github.io/posts/clarity-in-game-dev-tycoon)
- A pontuação oculta é aproximadamente (Design + Tech) / modificador de tamanho, comparada a um Top Score ou Target Score para virar a nota exibida (descrição da comunidade). — [Greenheart forum "How games are scored"](https://forum.greenheartgames.com/t/how-games-are-scored/2598); [forum REQ Review Algorithm](https://forum.greenheartgames.com/t/req-game-review-algorithm/9214)
- Razões T/D ótimas por gênero (dados da wiki, v1.43/1.5):

  | Gênero | T/D ótimo | Faixa |
  |---|---|---|
  | Action | 1,8 | 1,44–2,4 |
  | Adventure | 0,4 | 0,15–0,65 |
  | RPG | 0,6 | 0,35–0,85 |
  | Simulation | 1,6 | 1,28–2,13 |
  | Strategy | 1,4 | 1,12–1,87 |
  | Casual | 0,5 | 0,25–0,75 |

  — [espelho da wiki](https://wardicund1999.blogspot.com/2021/11/game-dev-tycoon-design-technology-ratio.html). Um jogador estimou RPG em 2:1 design:tech, o que é coerente com 0,6. — [Steam discussion](https://steamcommunity.com/app/239820/discussions/0/540744935984964598)
- Exemplo de jogador: funcionários com 900 tech e 900 design tiveram nota menor que funcionários com 600 design e 200 tech, porque a razão importa mais que o volume. Pontos demais numa área errada (história em jogo de ação) derrubam a nota. — [Greenheart forum](https://forum.greenheartgames.com/t/how-games-are-scored/2598)
- Combo tópico × gênero: "Great Combo" = 1, "Strange Combo" = 0,6. Plataforma × gênero tem pesos (ex.: PC: Action 0,9, Adventure 1, RPG 0,9, Sim 1, Strategy 1, Casual 0,6). Plataforma × público afeta só vendas, não nota. — [espelho da wiki](https://wardicund1999.blogspot.com/2021/11/game-dev-tycoon-design-technology-ratio.html)
- Constantes por tamanho (Small/Medium/Large/AAA): multiplicadores 2/2/3/6 e 1,0/1,2/1,4/1,7. — [espelho da wiki](https://wardicund1999.blogspot.com/2021/11/game-dev-tycoon-design-technology-ratio.html)
- Guia: combo perfeito com sliders errados dá cerca de 6. Sliders certos com combo medíocre também dão cerca de 6. Combo ótimo com bugs, engine velha ou staff generalista fica em cerca de 7. — [strategygame.org](https://strategygame.org/game-dev-tycoon-guide-best-combos-research-order-and-late-game-money/)
- O desenvolvimento tem 3 fases. Em cada uma o jogador distribui o tempo entre 3 áreas com sliders, e uma barra mostra a proporção de tempo. — [GameGrin](https://www.gamegrin.com/reviews/game-dev-tycoon-review/); [Greenheart forum](https://forum.greenheartgames.com/t/how-games-are-scored/2598)
- Sequências: precisam de nível de gráfico maior que o do jogo anterior da série. Um post fala em +20% com engine nova e intervalo > 40 semanas. — [Cheatbook](https://www.cheatbook.de/files/gamedevtycoon.htm); [Greenheart forum](https://forum.greenheartgames.com/t/game-dev-tycoon-gameplay-tips/4761)
- Aprendizado: tentativa e erro, reconhecimento de padrões e wiki externa. O jogo elogia combos bons e guarda histórico, mas dá pouco retorno sobre as decisões mais importantes. — [dshen6](https://dshen6.github.io/posts/clarity-in-game-dev-tycoon)
- Um jogador diz que os sliders "se resolvem" depois de alguns Game Reports, que revelam o que funciona. — [Steam discussion](https://steamcommunity.com/app/239820/discussions/0/540744935984964598)
- Destructoid: não há focus groups nem beta testers. Os críticos fictícios dão pouca informação e tudo é só "bom ou ruim". — [Destructoid](https://www.destructoid.com/reviews/review-game-dev-tycoon/)

### Inferences
- O loop **experimentar → lançar → relatório → ajustar** é essencialmente um ciclo Build-Measure-Learn ou uma retrospectiva. No Kanban Dev Studio, ele pode virar a "Retrospectiva" pós-entrega, revelando a razão ideal de forma progressiva.
- Para evitar a crítica de opacidade, mostre **por que** a nota saiu como saiu (fatores nomeados), revele as razões aos poucos (playtest/QA como sugere dshen6) e mostre a contribuição individual de cada pessoa.

### Gaps
- Fórmula de vendas e curva semanal exata, e a fórmula de ganho de fãs: não encontradas (página "Sales Algorithm" da wiki bloqueada).

## Áudio: trilha e efeitos sonoros

### Takeaway
O áudio é mínimo: música ambiente calma estilo "elevador" em loop, bips de notificação e "bloops" quando as bolhas de pontos estouram. Vários reviews dizem que o áudio fica irritante depois de algumas horas, justamente pela repetição. Não achei descrição de música adaptativa ou por tela.

### Cited Findings
- O som tem bips de notificação, "bloops" das bolhas de desenvolvimento e música de fundo tranquila estilo elevador, e "fica um pouco irritante depois de algumas horas". — [GameGrin](https://www.gamegrin.com/reviews/game-dev-tycoon-review/)
- Os bips repetitivos quando as bolhas de atributo estouram "irritam rápido demais". — [Switch Player review](https://switchplayer.net/?p=33886) (via snippet)
- Usuário do Metacritic: a música em loop infinito irrita rápido. Ele queria faixas de chiptune de eras diferentes, acompanhando a linha do tempo do jogo. — [Metacritic user reviews](https://legacy.prod.metacritic.com/game/ios/game-dev-tycoon/user-reviews) (via snippet)
- Destructoid: som e visual "low-rent", com toques de jogo social como as bolhas estourando. A trilha não tem o charme de era SNES de Game Dev Story. — [Destructoid](https://www.destructoid.com/reviews/review-game-dev-tycoon/)
- Na demo não dava para silenciar a música, o que foi corrigido no jogo completo. — [GameSkinny](https://www.gameskinny.com/reviews/game-dev-tycoon-retread-rip-off-or-rebirth/) (via snippet)

### Inferences
- Para o Kanban Dev Studio: use várias faixas, variadas por fase ou era do estúdio. Dê volume separado para música e SFX desde o primeiro build. Use SFX de feedback frequentes (cartão movido, ponto gerado) com variação de pitch e baixo volume para não cansar.

### Gaps
- Não encontrei declarações dos desenvolvedores sobre a trilha, nem crédito de compositor ou intenção de design de áudio.

## Críticas conhecidas a evitar

### Takeaway
As críticas recorrentes são: (1) opacidade dos sistemas que decidem a nota, (2) monotonia e repetição, especialmente no meio e no fim do jogo, (3) feedback "bom ou ruim" sem explicação, (4) uma penalidade relativa ao próprio sucesso que parece injusta quando está escondida, (5) áudio repetitivo e tela estática, e (6) semelhança com Game Dev Story.

### Cited Findings
- Destructoid deu nota 5/10. O início é "seco e monótono", novidades chegam devagar e quase não há feedback, então o resultado parece sorte ou exploração de fórmula. — [Destructoid](https://www.destructoid.com/reviews/review-game-dev-tycoon/)
- dshen6: a penalidade por sucesso anterior é escondida e a mecânica de Boost se sabota (ela sobe a barra futura). O jogo oscila entre contabilidade demais e informação de menos, e "o jogo estava me jogando". — [dshen6](https://dshen6.github.io/posts/clarity-in-game-dev-tycoon)
- Jogador: "li o algoritmo de review e é uma bagunça pura". Outro relata um jogo com pontos recordes que teve nota muito baixa (média 1,5). — [Greenheart forum](https://forum.greenheartgames.com/t/how-games-are-scored/2598); [forum REQ](https://forum.greenheartgames.com/t/req-game-review-algorithm/9214)
- O jogo fica repetitivo nos estágios finais, "um problema crônico de tycoons". Resumos de críticas elogiam a profundidade, mas reclamam do grind tardio. — [Metacritic user reviews](https://legacy.prod.metacritic.com/game/pc/game-dev-tycoon/user-reviews); [Playpile](https://playpile.gg/games/game-dev-tycoon) (snippets)
- A tela é majoritariamente estática, com pouca animação. — [GameGrin](https://www.gamegrin.com/reviews/game-dev-tycoon-review/)
- Patrick Klug: "Fomos inspirados por Game Dev Story, mas joga muito diferente". — via cobertura de imprensa, [Game Informer](https://gameinformer.com/b/news/archive/2013/04/29/indie-dev-aims-to-beat-pirates-at-their-own-game.aspx) / busca agregada
- Contexto: lançado DRM-free por US$ 7,99. No experimento anti-pirataria, a versão crackeada distribuída pelos próprios devs foi de 93% a 94% dos downloads no primeiro dia (os números variam por fonte). — [PC Gamer](https://www.pcgamer.com/indie-development-sim-game-dev-tycoon-gives-pirates-a-taste-of-their-own-torrenting/); [Engadget](https://www.engadget.com/2013/04/29/game-dev-tycoon-creator-punishes-pirates-with-in-game-bankruptcy/)
- Contraponto: a comunidade descreve o jogo como "satisfatório" e "viciante". O GameGrin deu 8/10. — [Playpile](https://playpile.gg/games/game-dev-tycoon); [GameGrin](https://www.gamegrin.com/reviews/game-dev-tycoon-review/)

### Inferences
- Princípios para o Kanban Dev Studio:
  - Toda variável que decide o resultado deve ser **descobrível dentro do jogo**, sem precisar de wiki.
  - Mostre a **causa** de cada resultado.
  - Introduza mecânicas novas em ritmo regular, para evitar um começo seco.
  - Varie os eventos no fim do jogo.
  - Torne explícitas as barras que sobem com o sucesso.
- Como o jogo é educacional, a opacidade é ainda mais prejudicial: o objetivo é que o jogador **aprenda o modelo**, não que o descubra por engenharia reversa.

### Gaps
- Não acessei o texto completo de reviews da PC Gamer/Eurogamer nem um postmortem da Greenheart. As afirmações dos devs aqui vêm só de cobertura de imprensa.
