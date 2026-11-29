# ADR-0062: A equipe se escala sozinha, ações por pessoa e dependências escondidas

- **Status:** Aceito; implementado em 15/11/2026 (beta.31). Em parte substituído pelo [ADR-0063](ADR-0063-avisos-no-canto-hora-extra-automatica-e-moral-por-pessoa.md): resumo em janela, hora extra pedida, IA por pessoa e ajuda de outra área saem; escala, WIP e dependências continuam. Na campanha e na partida rápida, a escala automática virou melhoria em [ADR-0068](ADR-0068-escala-manual-e-automacao-por-melhoria.md). Na beta.75 o WIP voltou a ser o número de pessoas da área, um cartão por pessoa: ver [ADR-0101](ADR-0101-um-dev-por-tarefa-complexidade-e-projetos-por-setor.md)
- **Data:** 2026-11-15
- **Origem:** usuário: "remover o daily, mas ao encerrar cada dia uma visão geral do que aconteceu; não ser mais possível atribuir um cartão para um dev e deixar o jogo decidir de forma dinâmica, mas atribuir ações a cada dev (folga, hora extra); WIP de acordo com a quantidade de devs; senioridade muda eficiência e bug; algumas tasks dependem de outra sem deixar explícito"
- **Muda:** [ADR-0031](ADR-0031-realocacao-e-especialidade.md) (realocação manual) e [ADR-0036](ADR-0036-daily.md) (daily), que deixam de valer

## Decisão
- **Sem daily.** O dia começa direto no quadro.
- **Resumo do fim do dia**, só quando algo importante acontece: bug, imprevisto, atraso, dependência travada ou destravada, alguém exausto ou falta. Mostra o que aconteceu, o que andou, o custo, a moral antes e depois e a stamina de cada pessoa. A opção "Pular o resumo do dia" desliga.
- **A equipe se escala sozinha.** O jogador não põe mais pessoa em cartão. O arranjo é refeito a cada movimento, folga ou virada de dia:
  1. Saem do cartão quem folga ou faltou, quem só ajudava em par e quem está em cartão travado ou com a etapa terminada.
  2. Cada cartão sem ninguém, do mais perto de Pronto para a fila, recebe a pessoa livre da área que dá conta da complexidade, com a menor senioridade. Assim o sênior fica para o difícil.
  3. Cartão ainda sem ninguém recebe alguém livre de outra área, que rende 60%.
  4. Quem sobrou ajuda em par um cartão da área, primeiro o de quem está acima da própria complexidade.
  - Quem responde por um cartão não é tirado dele no meio da etapa, por isso não há troca de contexto.
- **WIP = pessoas da área.** O limite de cada coluna de trabalho é o número de pessoas daquela área: Desenvolvimento e Code Review contam quem desenvolve; Testes e Deploy, quem testa. Folga e falta não mudam o limite.
  - A hora extra **não** aumenta o WIP. Usar hora extra para abrir mais trabalho em paralelo é o vício que o Kanban combate; aqui ela só acelera quem já está no cartão.
- **Menu da pessoa.** Clicar numa pessoa no quadro mostra:
  - a stamina, a moral da equipe e onde a pessoa está;
  - quanto rende hoje, a complexidade máxima, o risco de bug, o salário e o traço.
- **Ações no menu:**
  - trabalho normal;
  - hora extra: rende 150%, cansa e custa mais e baixa a moral; vale até desligar;
  - folga hoje: a pessoa não trabalha, recupera stamina e o cartão passa para outra; vale um dia;
  - IA, quando a empresa tem plano.
- **Senioridade** segue como antes (ADR-0032): júnior rende 7 pontos, vai até complexidade 2 e tem risco de bug ×1,5; pleno, 10 pontos, até 3, ×1,0; sênior, 13 pontos, até 3, ×0,6. Agora ela também decide quem pega cada cartão.
- **Dependências escondidas.** Alguns cartões dependem de outro, e isso não aparece no cartão.
  - No último ponto do desenvolvimento, se a dependência ainda não terminou o desenvolvimento dela, o cartão não conclui: fica a um ponto do fim e é marcado como travado.
  - O resumo do dia avisa: "X não conseguiu concluir Y: precisa que Z esteja desenvolvido antes".
  - O cartão travado continua ocupando a vaga de WIP e ninguém trabalha nele.
  - Ele pode voltar uma coluna, para a fila, sem perder o que foi feito e sem contar como erro (conceito Impedimentos). É a única volta permitida no quadro, e evita que o quadro fique preso.
  - Destrava sozinho quando a dependência termina o desenvolvimento.
  - Depois de descoberta, a dependência aparece no detalhe do cartão.
  - Cartões com dependência:
    - Sistema acadêmico: KF-02 depende de KF-03; KF-06 depende de KF-01.
    - Portal: PA-02 e PA-04 dependem de PA-01.
    - App: AP-03 depende de AP-02; AP-08 depende de AP-01; AP-06 depende de AP-05.
  - O modo clássico não tem dependências.
- **Tutorial, lição 3:** passa a ensinar o WIP pela equipe e a hora extra no gargalo, no lugar da realocação manual.

## Consequências
- O jogador gerencia o fluxo (o que puxar e quando) e o ritmo da equipe, não a escala. Combina com o Kanban: o trabalho é puxado e a equipe se auto-organiza.
- O gargalo aparece pelo tamanho da equipe. Uma só pessoa de QA deixa Testes com WIP 1, e a saída é contratar, não empurrar.
- Golden master: os 25 cenários do modo clássico continuam iguais. Os 8 cenários com equipe foram regravados, com resultados próximos aos de antes. O jogador automático só devolve à fila o cartão travado que segura uma coluna cheia.
- A daily some do jogo. A prática "Daily" da empresa vira "Resumo do dia", com o mesmo identificador, e os saves continuam valendo.
