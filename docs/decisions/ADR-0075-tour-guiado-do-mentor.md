# ADR-0075: Tour guiado do mentor

- **Status:** Aceito. Implementado em 18/11/2026 (beta.44). Consulte as revisões para o destaque e o roteiro vigentes.
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 5](../plans/ajustes-parte-5.md), parte C). Pediu que o mentor:
  - "desfocar o fundo/app quando tiver aparecendo";
  - ao citar uma parte, por exemplo "acessar x coisa", deixe "aquela parte ficar mais nítida dos demais";
  - "apos a pessoa acessar então o teo ir dando mais detalhes".
- **Relacionado a:** ADR-0072 (mentor na campanha), ADR-0038 (caixa de diálogo)

## Contexto
Téo falava numa caixa de diálogo sobre a tela inteira, que continuava nítida. O jogador lia "o mural na parede" sem saber onde olhar, e nada pedia que ele abrisse o que estava sendo explicado.

## Decisão
- **Fundo desfocado.** Enquanto o Téo fala, a tela fica desfocada e escurecida, por cima de tudo.
  - O desfoque usa uma foto da tela tirada sem o tour, reduzida e ampliada de novo com filtro bilinear.
  - Se a plataforma não tirar a foto, o fundo fica só escurecido.
- **Destaque nítido.** A parte que a fala cita fica nítida e ao vivo, com uma moldura amarela pulsando. Para isso, o desfoque é recortado em quatro pedaços em volta dela. Com "*" no alvo, o destaque cobre todos os irmãos do mesmo nome, como a equipe inteira.
- **Passos de clique.** Num passo de clique, a caixa diz "FAÇA AGORA: CLIQUE NO MURAL" e só o destaque recebe o clique.
  - Quando o painel abre, ele vira o destaque e o Téo detalha a mecânica, uma fala por vez.
  - No fim, o Téo fecha o painel e segue.
  - Se o clique não abrir o painel (porque ele está travado naquele momento), os detalhes vêm assim mesmo.
- **Passos de fala.** O destaque só se mostra e não recebe clique. Assim, ninguém sai da tela no meio da fala.
- **Posição da caixa.** Quando o destaque está na faixa de baixo da tela (o ENCERRAR DIA, por exemplo), a caixa de diálogo sobe para o topo.
- **PULAR** encerra o tour, e o tópico conta como visto.
- **Roteiros:**
  - escritório: mural, Finanças e Melhorias (passos de clique), a equipe, a placa Porte e a sala do projeto;
  - quadro: o quadro, a coluna de Desenvolvimento (WIP e o avatar fantasma do ADR-0074), Testes e ENCERRAR DIA;
  - mecânicas novas: destacam a placa ou o lugar de que falam.

## Consequências
- O roteiro fica em `MentorGuide`, com passos (`MentorStep`: fala, alvo, tarefa, painel, botão de fechar e detalhes). A UI fica em `UI/MentorTour.cs`, um canvas próprio acima das telas.
- Os alvos são nomes de objetos da UI. Renomear um objeto citado pede atualizar o roteiro. Alvo que não existe vira uma fala sem destaque, sem erro.
- Testes em `MentorTests` (estrutura dos passos). O caminho da tela foi conferido no Play mode e na build WebGL. Golden master igual.

## Revisão (beta.45): escurecer em vez de desfocar
- **Origem:** o usuário não gostou do desfoque: "desfocando fica como se o jogo tivesse incompleto". Sugeriu ver como outros jogos 2D fazem, "talvez apenas um foco maior".
- **Como os jogos 2D costumam fazer:** nos tutoriais de jogos de gestão e de celular, o resto da tela escurece com uma camada escura semitransparente, sem desfocar, e o jogo continua legível. O alvo fica aceso, com uma moldura ou um brilho, e uma mão ou seta quicando aponta onde clicar.
- **Decisão:**
  - sai a foto desfocada, e os quatro pedaços em volta do destaque viram uma camada escura (78%);
  - o destaque continua aceso, ao vivo, com a moldura amarela pulsando;
  - nos passos de clique, uma etiqueta "CLIQUE AQUI" com ponta quica em cima do destaque (embaixo dele, se não couber em cima);
  - o PULAR TOUR fica dentro da caixa de diálogo, para não cobrir o MENU.
- **Consequência:** sem captura de tela, o tour fica mais leve e se comporta igual em todas as plataformas.

## Revisão de 23/11/2026

- O primeiro tour do escritório abre o mural e ensina a comparar propostas. Uma fala orienta a abertura e outra explica a escolha. O mural fica aberto ao concluir o tour para o jogador aceitar ou fechar.
- O quadro apresenta quatro instruções sobre fluxo e WIP, atribuição, fechamento da semana e testes. A dica de dependência aparece na primeira vez em que uma tarefa exibe um pré-requisito pendente e explica a perda de pontos.
- As falas de gestão continuam ligadas ao desbloqueio de cada mecânica. Ao terminar uma fala no escritório, outras aguardam uma nova ação de gestão ou visita.
- O mural recebe o clique do passo guiado. Enquanto Téo explica a escolha, o aceite aguarda o fim da fala. Se o botão do passo estiver indisponível, a fala oferece **Continuar**.
