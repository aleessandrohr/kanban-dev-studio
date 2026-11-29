# Guia de textos do jogo

Vale para todo texto que o jogador lê: botões, legendas, avisos, painéis e falas. Os textos ficam na central de textos (ADR-0029, ADR-0078): um arquivo por área em `Assets/_Project/Resources/Text/pt-BR/`.

## Onde fica cada texto
- As áreas são `comum`, `menu`, `escritorio`, `pessoas`, `mentor`, `quadro`, `eventos`, `cartoes` e `resultado`. A chave começa pela área e pelo arquivo de código que a usa: `quadro.project_map.mapa_do_projeto`.
- No código, use `GameText.Get("chave")`, `GameText.Format("chave", valor)` ou `GameText.Plural("chave", n)`. Texto de tela escrito direto no código faz o teste `TextTableTests` falhar.
- Frase com valor no meio usa `{0}` na tabela, e não pedaços somados no código, para a tradução poder mudar a ordem das palavras.
- Outra língua é outra pasta com as mesmas chaves. O seletor fica em OPÇÕES › IDIOMA.

## Botões e menus
- Botão diz o que acontece ao clicar, com verbo ou nome curto, em 1 a 3 palavras: JOGAR, CONTINUAR, NOVO JOGO, CARREGAR, OPÇÕES, CRÉDITOS, SAIR.
- O botão principal do menu muda com o estado: JOGAR quando não há jogo salvo, CONTINUAR (com o nome da empresa embaixo) quando há.
- Ação que apaga pede o segundo clique e diz isso no próprio botão (CLIQUE DE NOVO PARA APAGAR).
- Mesmo termo para a mesma coisa em todas as telas: "jogo salvo" no menu, "empresa" para cada campanha, "contrato" para o projeto aceito.

## Legendas, avisos e painéis
- Legenda em caixa alta com `·` separando informações; frase completa em caixa normal.
- Nada de "(s)" ou "(ões)": use `GameText.Plural` com a chave `.one` para o singular, ou escreva como rótulo e número (ENTREGAS 3).
- Diga o fato e a consequência para o jogador. Exemplo: "A dívida cobra R$ 120 de juros por dia de projeto. Quando sobrar caixa, pague no banco."
- Texto de painel cabe em duas ou três frases. Se precisar de mais, o assunto vai para o mentor ou para o tutorial.

## Informação de jogo por tela

- Mostre primeiro o que a pessoa precisa decidir, fazer ou entender naquela tela. Cada dado precisa ter uma função. Evite repetir título, botão ou regra em outro bloco.
- Use termos da situação de jogo. No contrato, mostre um prazo em semanas e as condições de entrega, pagamento e multa. Reserva de planejamento, percentuais de sorteio e caminho de salvamento ficam internos.
- Mostre valores efetivamente cobrados ou recebidos com o motivo e o saldo correspondente. Projeções devem aparecer como estimativa. Exiba impactos de ferramentas e IA só quando forem relevantes e no detalhe apropriado.
- No histórico de Projetos, a variação de reputação é a pontuação aplicada ao ranking. Mostre o valor das entregas aceitas uma vez. Sinal e parcelas já recebidas explicam a composição do pagamento.
- Preserve o retorno educativo. Explique no log qual pré-requisito bloqueou a ação e como resolver. No resultado, o resumo mostra a consequência e **Detalhes** ensina pelos acertos e erros que aconteceram.
- Aplique a mesma ordem ao revisar qualquer tela. Consulte o [mapa da campanha no ADR-0088](../decisions/ADR-0088-aceite-acerto-e-reputacao.md).

## O que evitar
Lista baseada na skill humanizer (padrões de "Signs of AI writing", Wikipedia):
- Contraste armado ("não é X, é Y") quando ninguém disse X.
- Frase de efeito no fim que repete o que já foi dito ("Fluxo parado custa caro.", "Dia parado também custa.").
- Listas de três por ritmo, sem três ideias de verdade.
- Travessão como conector; use vírgula, ponto ou dois-pontos.
- Pergunta retórica para abrir ("Travou?"); comece pela informação.
- Gênero presumido pelo nome da pessoa ("ANA SELECIONADA"); prefira frases sem flexão ("ANA · ESCOLHA O CARTÃO").

Exceção: máximas do próprio Kanban, como "pare de começar, comece a terminar", ficam quando ensinam o conceito.

## Falas de personagem
- O mentor fala em primeira pessoa, com frases curtas, e explica um conceito por vez (ver `personagens.md`).
- Fala de evento apresenta o problema, e a explicação vem depois da escolha do jogador.

## Texto que entra no golden master
As mensagens das regras do quadro (`RuleEngine`), das dicas (`HintAdvisor`), dos eventos e do conteúdo das fases entram no JSON da partida e no golden master. Ao reescrevê-las:
1. regrave o golden master;
2. compare o antigo com o novo campo a campo e confira que só `message` e `title` mudaram;
3. explique no commit, como na beta.52 ([ADR-0081](../decisions/ADR-0081-textos-com-voz-de-jogo.md)).

## Pendências
Muitas frases de painel ainda são montadas em pedaços no código (resultado, finanças e partes do quadro). As mais vistas já viraram `{0}` na beta.52. As outras ficam para a primeira tradução, tela por tela.

## Referências
- Humanizer, versão 3.1.0 (licença MIT), baseada em Wikipedia: Signs of AI writing.
- Wayline, "UX writing for indie games": <https://www.wayline.io/blog/ux-writing-indie-games>
- Steamclock, sobre microtexto e tutorial em jogos: <https://steamclock.com/blog/2020/10/microcopy/>
- Uxcel, dicas de microtexto: <https://uxcel.com/blog/10-microcopy-tips-to-make-every-word-count-471>
