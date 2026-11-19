# ADR-0080: Pixel art mais rica (pessoas, escritório e menu) e UI sem texto vazando

- **Status:** Aceito; implementado em três partes:
  - 5a (pessoas): beta.49;
  - 5b (escritório e menu): beta.50;
  - 5c (UI/UX e teste de layout): beta.51.
- **Data:** 2026-11-19
- **Origem:** usuário ([ajustes, parte 6](../plans/ajustes-parte-6.md), grupo 5). Pediu:
  - "mais tipos de rosto" e "deixar o jogo mais 2D, com mais pixels, e aumentar a variedade das coisas, dos sprites";
  - "evoluir como é hoje as telas iniciais, o escritório e também melhorar interface e UI/UX";
  - "tem lugares vazando textos, e é bom revalidar isso também para garantir que está tudo ok em todos os cantos".
- **Relacionado a:** ADR-0058 (traços e perfis), ADR-0079 (manias); [personagens.md](../design/personagens.md)

## Contexto
- **Bonecos repetidos.** Os bonecos são desenhados por código, em 16x20 px, a partir de cinco desenhos fixos. Quem era contratado reaproveitava um dos cinco e só trocava a cor da camisa: a equipe ia virando um grupo de clones.
- **Pouca diferença entre as pessoas.** Havia 3 tons de pele, 4 cortes de cabelo, um só tipo de óculos e nenhum outro detalhe.

## Decisão (5a, pessoas)
- **Visual como dado.** `Gameplay/Team/Looks.cs` descreve o visual: pele, cor e corte de cabelo, barba, óculos, acessório, estampa e objeto de mesa. Ele sai do índice de aparência por hash, sem sorteio, e pode ser testado sem a Unity. A equipe inicial, o Téo e quem fez o jogo têm visual fixo.
- **Variedade:**
  - 6 tons de pele e 8 cores de cabelo, com grisalho, platinado e azul;
  - 10 cortes: curto, longo, cacheado, coque, raspado, rabo de cavalo, espetado, black power, chanel e careca;
  - barba por fazer, bigode ou barba cheia, e óculos em cerca de 30% das pessoas;
  - um acessório: fone, gorro, boné ou brinco;
  - 8 cores de camisa, com listra ou bolso.

  Gorro e boné só aparecem com cabelo curto ou comprido, para caber no desenho.
- **Roupa da área:** moletom com cordão para quem desenvolve, gola e crachá amarelo para quem testa. Vale no escritório, no quadro, no menu e nos retratos.
- **Pose com personalidade.** Livre, cada pessoa tem o próprio objeto na mesa: café, chá, celular, pato de borracha ou livro. A cada 3,2 s ela mexe nele: dá um gole, olha o celular ou vira a página.
- **Téo:** cachos claros, óculos e barba por fazer, para se distinguir da equipe na caixa de diálogo.
- **Cores só da paleta.** As novas ficam em `Theme.cs`: tons de pele, cabelos e camisas, mais `CrewGear`, `CrewBook` e `CrewTea`.

## Consequências (5a)
- O tamanho do boneco (16x20) e as poses não mudaram, então nenhuma tela precisou de ajuste de layout.
- `LooksTests` confere que:
  - a mesma aparência dá sempre o mesmo visual;
  - 40 contratados têm ao menos 36 rostos diferentes;
  - todos os cortes, tons, barbas, acessórios e objetos aparecem, com óculos em cerca de 30%;
  - os índices ficam dentro da paleta;
  - gorro e boné só aparecem com o cabelo que cabe;
  - a equipe inicial e o Téo têm visual fixo.

## Decisão (5b, escritório e menu)
- **Seis objetos novos** em `OfficeProps`, no mesmo estilo:
  - a janela da cidade, de dia e de noite;
  - bebedouro, luminária e impressora;
  - a estante de troféus.
- **O escritório cresce com o porte.** A lista de objetos do chão ganhou degraus:
  - garagem: luminária entre as caixas;
  - pequena empresa: bebedouro;
  - média: impressora;
  - grande: troféus.

  A luminária fica em todo porte. A ordem vai do mais importante para o menos, e o que não cabe na largura da tela fica de fora, como antes.
- **Cena do menu.** A janela da cidade aparece na parede, acima do chão. Ela é diurna das 6h às 18h no relógio de quem joga e noturna no resto, com as janelinhas dos prédios acesas. No meio do chão, entre a recepção e a equipe, entram bebedouro, sofá e luminária, e quem passa anda entre eles.
- **Fonte pixel avaliada e descartada por enquanto.** O jogo tem muito texto em português, com frases longas e acentos. As fontes atuais leem melhor nos tamanhos pequenos das legendas, e baixar uma fonte de terceiros pediria uma licença nova. O ar de pixel art fica nos desenhos, e o texto fica legível.

## Consequências (5b)
- Nenhuma regra mudou, então os testes EditMode e o golden master seguem iguais.
- Conferido no Play mode do Editor: o menu com a janela e o chão novo, a garagem com a luminária e a grande empresa com bebedouro, RH, sofá, impressora e fliperama.

## Decisão (5c, UI/UX e texto vazando)
- **Teste automático de texto vazando** (`Tests/PlayMode/LayoutTests`). Ele abre:
  - o menu: novo jogo, opções, créditos, carregar e empresa falida;
  - o escritório: mural, visão geral, finanças, melhorias com as cinco abas, porte, mesa livre, candidatos e perfil;
  - o quadro: briefing, quadro e menu do cartão.

  Cada tela é vista em 1024x768, 1280x720 e 1920x1080. A resolução é simulada com o mesmo cálculo do `CanvasScaler`, e as telas se reorganizam como no jogo. O teste falha quando um texto visível não cabe no próprio retângulo, seja vazando na largura ou na altura, seja cortado. A mensagem diz a tela, a resolução, o objeto e o trecho do texto.
- **Correções do que o teste achou:**
  - o cartão da empresa falida no menu ("Esta empresa faliu..."), que o usuário apontou: quebra linha em duas;
  - a mensagem de baixo do escritório: ganhou altura para duas linhas;
  - os blocos de Finanças, Melhorias e Porte: letra menor na parede e, em 4:3, ficam mais altos embaixo da porta;
  - a previsão nos cartões do mural;
  - o detalhe dos blocos da visão geral;
  - o nome e o estado sob cada boneco ("LIVRE · ATRIBUIR", "DESENV. · LIVRE"), agora mais largos que o boneco.
- **PULAR TOUR pula a fila toda.** Antes, pular encerrava só a apresentação aberta, e a seguinte começava na hora: no quadro, a do mapa logo depois da do Kanban. Agora as falas que estavam na fila daquele lugar ficam marcadas como vistas (`MentorGuide.SkipAll`). As que um porte ou uma compra liberarem depois continuam aparecendo.

## Consequências (5c)
- Quem mudar uma tela e deixar um texto sem caber vê o teste falhar, com o lugar exato.
- O teste não olha textos com ajuste automático de tamanho (best fit), porque eles encolhem para caber.
- As telas fora do roteiro continuam sem essa cobertura: resultado do projeto, eventos e mapa do projeto. Entram quando o roteiro for estendido.
- `MentorTests` ganhou o caso do pular: a fila do escritório se esvazia, e a do quadro continua.
