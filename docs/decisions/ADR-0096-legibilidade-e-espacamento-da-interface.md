# ADR-0096: Texto legível e espaçamento entre as pessoas

- **Status:** Aceito; implementado em 23/11/2026 (beta.68)
- **Data:** 2026-11-23
- **Origem:** usuário, depois do teste da beta.67. Em todas as telas, alguns textos ficavam pequenos e borrados. Havia informação colada em outra, informação desnecessária, falta de padding e de centralização. Os devs no escritório e no quadro ficavam grudados quando eram quatro.
- **Relacionado a:** ADR-0080 (teste de layout), ADR-0058 (mesas do escritório), ADR-0063 (equipe no quadro)

## Contexto
A tela de referência é 1920×1080, e o `CanvasScaler` encolhe tudo em janelas menores. Em 1280×720 a escala é 0,67. Um texto de 12 pontos vira 8 pixels, e a fonte dinâmica fica borrada. Havia cerca de 130 textos com corpo entre 9 e 15.

Nas mesas, a distância entre as pessoas era fixa (no máximo 240 px). Com quatro pessoas ela caía para 128 px, sobrando 32 px entre um boneco de 96 px e o outro, e os nomes se tocavam. No quadro, o nome e a barra de energia dividiam o mesmo espaço.

## Decisão
- **Piso de texto.** `Ui.MinFont` é 18 na resolução de referência. `Ui.Label` nunca cria texto menor. Texto corrido encolhe até caber na caixa, mas nunca abaixo de 16, e texto de uma linha pode encolher até 15 (`Ui.Shrink`). Os cantos apertados passam a encolher em vez de vazar.
- **Informação que não ajuda sai.**
  - O estado da mesa livre diz só LIVRE; a área já está no título da zona.
  - "ATRIBUIR" no quadro substitui "LIVRE · ATRIBUIR".
  - "SINAL" substitui "SINAL AO ACEITAR".
  - A escada de portes mostra os dois primeiros ganhos e quantos mais há; a lista inteira fica no bloco do próximo porte.
- **Mesas do escritório.** As áreas ocupam o que sobra dos dois lados da porta (440 a 700 px), e se ajustam à largura da tela. As mesas dividem a área em fatias iguais, cada uma centrada na sua. Quando há muita gente, o boneco encolhe de 6 para até 3, para sempre sobrar um vão de 44 px.
- **Quadro.** Nome e estado têm uma banda de 26 px cada, as barras de energia e moral ficam acima delas, e a faixa da equipe passou de 124 para 136 px. Em coluna estreita, os rótulos usam a fonte de texto, que é mais estreita que a mono.
- **Outros ajustes.** Ranking em duas colunas (nome e pontos); topo do escritório com a legenda e o selo do porte lado a lado; blocos do menu com mais altura; briefing com linhas mais altas.
- **O teste garante.** `LayoutTests` passou a medir também os textos que encolhem, no menor tamanho permitido, e falha se algum texto for menor que o piso (15).

## Conceitos ensinados
Nenhum conceito novo. A mudança é de apresentação.

## Consequências
- Uma tela com texto pequeno ou colado agora falha no teste em vez de depender de olhar tela por tela.
- Novos textos nascem com 18 ou mais. Quem precisar de menos precisa justificar no teste.
- A lista completa dos ganhos de cada porte continua no bloco do próximo porte.
