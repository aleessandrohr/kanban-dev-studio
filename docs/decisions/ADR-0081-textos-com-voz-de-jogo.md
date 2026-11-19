# ADR-0081: Textos com voz de jogo

- **Status:** Aceito; implementado em 19/11/2026 (beta.52)
- **Data:** 2026-11-19
- **Origem:** usuário ([ajustes, parte 6](../plans/ajustes-parte-6.md), grupo 6). Pediu, junto com a central de textos, "depois melhorar os textos e deixar mais humano e com cara de jogo, e não IA em si".
- **Relacionado a:** ADR-0078 (central de textos), [guia de textos](../design/guia-de-textos.md)

## Contexto
Com a central de textos (ADR-0078), cada área virou um arquivo, e dava para reescrever sem abrir o código. Mesmo assim, boa parte das falas soava como manual:
- frases neutras e longas;
- frases de efeito no fim, como "Gargalo à vista é gargalo que se resolve." e "Velocidade sem qualidade vira retrabalho.";
- marcas de gênero presumido, como "Bem-vindo", "Desenvolvedor doente" e "Você está pronto";
- "(s)" e "(es)" no lugar do plural;
- frases montadas em pedaços no código, que não se traduzem.

## Decisão
- **Téo com voz própria.** As 35 falas do escritório e do quadro foram reescritas em primeira pessoa, curtas, com humor leve, e explicando um conceito por vez. Exemplos:
  - "Vou te apresentar a casa, que hoje é uma garagem e amanhã quem sabe";
  - "Comprou, é seu";
  - "Eu confio mais nesse número do que no meu palpite".
- **Eventos com cara de cena.** Os 73 textos do Pesadelo e os 16 dos eventos da fase 1 viraram falas e situações: "Lembra a regra de {card}? Então, mudou.", "A reitoria pediu 'só mais uma tela'", "Gripe na equipe". As escolhas ficaram mais diretas: "Esperar quieto" e "Montar uma tela de mentira". A estrutura "Acerto. / Parcial. / Erro." continua, porque ensina.
- **Sem gênero presumido:**
  - "Bem-vindo" virou "Chegamos ao quadro" e "Este é o escritório";
  - "Desenvolvedor doente" virou "Gripe na equipe";
  - "Desenvolvedor saiu de férias" virou "Férias no meio do projeto";
  - "Você está pronto" virou "Agora dá para encarar".
- **Plural de verdade.** "investidor(es)", "projeto(s)", "pessoa(s)" e "dia(s)/etapa(s)" passaram a usar `GameText.Plural` com a chave `.one` ou o formato de rótulo e número.
- **Frases inteiras nas telas mais vistas.** Viraram uma chave só, com `{0}`:
  - o cabeçalho dos marcos no mapa;
  - a faixa do marco no quadro;
  - as três previsões do mural;
  - o fim dos empréstimos em Finanças;
  - a fala do porte novo do Téo.

## Consequências
- **Golden master regravado só por texto.** As mensagens e os títulos do registro da partida mudaram nos 33 cenários. Um script comparou o antigo com o novo campo a campo: só `message` (738) e `title` (116) mudaram. Números, booleanos e a ordem dos eventos ficaram iguais, então nenhuma regra mudou.
- **Testes:** os testes da central (chaves usadas, sobrando e texto no código) e o de layout (`LayoutTests`) passam com os textos novos.
- **Ainda em pedaços.** Muitas frases de painel continuam montadas por concatenação no código: resultado, finanças e partes do quadro. Elas se traduzem pedaço a pedaço, mas não mudam a ordem das palavras. Ficam para quando a primeira tradução for feita, tela por tela.
