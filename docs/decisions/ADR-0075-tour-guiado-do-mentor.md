# ADR-0075: Tour guiado do mentor

- **Status:** Aceito; implementado em 18/11/2026 (beta.44)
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
