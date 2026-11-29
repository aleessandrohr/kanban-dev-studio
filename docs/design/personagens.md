# Personagens (character bible)

Regras para desenhar e escrever as pessoas do jogo. Base técnica: `UI/Crew.cs` e `UI/WorkerView.cs`. Identidade geral: [visual-identity](visual-identity.md).

## Princípios (práticas de mercado para personagem em jogo de gestão)
1. **Legível em tamanho pequeno.** Silhueta reconhecível a 16x20 px: cabelo e cor da camisa diferenciam as pessoas antes do rosto.
2. **Estado antes de enfeite.** A pose sempre informa um estado do jogo; o jogador lê o quadro pelos bonecos.
3. **Um atributo, um sinal.** Cada atributo novo tem um único sinal visual fixo (não dois atributos na mesma cor).
4. **Diversidade sem estereótipo.** Tons de pele, cabelos e nomes variados; papel e senioridade não dependem de aparência.
5. **Consistência.** Contorno grafite, escala inteira, filtro Point, paleta do `Theme.cs`.

## Equipe atual
O visual de cada pessoa sai de `Looks` (Gameplay) e é desenhado por `UI/Crew` ([ADR-0080](../decisions/ADR-0080-pixel-art-e-ui.md)):
- 6 tons de pele e 8 cores de cabelo;
- 10 cortes: curto, longo, cacheado, coque, raspado, rabo de cavalo, espetado, black power, chanel e careca;
- barba (por fazer, bigode ou cheia), óculos;
- um acessório: fone, gorro, boné ou brinco;
- o objeto que fica na mesa: café, chá, celular, pato de borracha ou livro.

A equipe inicial, os candidatos com nome, os nomes de reserva e o Téo têm modelos fixos. Cabelo, contorno do rosto e acessórios são escolhidos em conjunto para cada pessoa. Figuras anônimas ainda variam pelo índice. Se o recrutamento usa um nome de reserva, a ficha usa o modelo desse nome. A roupa diz a área: moletom com cordão para quem desenvolve, gola e crachá amarelo para quem testa.

[Elenco de 24 modelos renderizado no Unity Editor](elenco-pixel-art-editor.png).

| Nome | Cabelo | Detalhe | Objeto na mesa |
|---|---|---|---|
| ANA | longo | — | café |
| BETO | espetado | fone | celular |
| CAIO | cacheado | barba cheia | livro |
| DUDA | coque | óculos e brinco | pato de borracha |
| ELI | rabo de cavalo | — | chá |

Modo clássico: uma pessoa por vaga de WIP; acima de 5, "PESSOA N". Modo com equipe (Fase 6): cada pessoa é um `Developer` com senioridade e especialidade (ANA PL e CAIO SR e BETO JR em Desenvolvimento; DUDA PL e ELI JR em Testes). A faixa da coluna mostra sempre as pessoas da área, com duas barras curtas (stamina verde, moral azul) e o estado: rendimento, cansado, desanimado, hora extra, folga, faltou, férias ou férias marcadas. Ninguém trabalha fora da área, e o cartão não mostra quem está nele ([ADR-0063](../decisions/ADR-0063-avisos-no-canto-hora-extra-automatica-e-moral-por-pessoa.md)).

## Poses (estado → pose)
| Estado do jogo | Pose | Animação |
|---|---|---|
| Cartão em andamento | Digitando no notebook | 2 quadros, 0,28 s |
| Vaga livre | Notebook fechado e o objeto da mesa | a cada 3,2 s pisca e mexe no objeto (gole, olhada no celular, página virada) |
| Etapa terminou, pode puxar | Braços para cima | 2 quadros, 0,42 s |
| Atrasou ou ambiente caiu | Mãos na cabeça | 2 quadros, 0,5 s |
| Falta ou férias | Cadeira vazia | parado |

O cartão mostra o rosto de quem está com ele.

## Atributos novos (Fases 6 e 7): sinais planejados
| Atributo | Sinal | Onde |
|---|---|---|
| Senioridade (júnior, pleno, sênior) | Sigla JR, PL ou SR ao lado do nome (Fase 6). Marcas no crachá: não entraram na Fase 11 (a sigla já é legível); ficam como melhoria | Boneco e ficha |
| Stamina | Barra curta sob o boneco, verde/laranja/vermelha (Fase 7); pose **cansado** (Fase 11): cabeça um pixel mais baixa, ombros caídos, olhos meio fechados e "z", abaixo de 25 | Quadro e daily |
| Moral | Número colorido no topo do quadro e na daily (Fase 7). Ícone de rosto: não entrou na Fase 11; fica como melhoria | Quadro e daily |
| Usando IA | Pose **usando IA** (Fase 11): tela cor de aço piscando e brilho ao lado do notebook | Boneco |
| Andando | Pose **andando** (Fase 11): de pé, sem mesa, pernas e braços alternando; parada no quadro 1. Usada no café do escritório e na sala da daily | Escritório e daily |

Pose nova só entra se representar um estado que muda decisão do jogador.

## Mentor (Tutorial)
- **Papel:** coach de agilidade da empresa. Explica o conceito, pede uma ação, comenta o resultado. Some na Campanha.
- **Visual:** retrato maior (32x32 px) na caixa de diálogo, mesma técnica do `Crew.cs`; prancheta com um mini quadro Kanban como marca.
- **Voz:** frases curtas, segunda pessoa, tom de colega experiente; explica o porquê com um exemplo de software real. Nunca dá a resposta antes de o jogador tentar.
- **Exemplo:** "Testes está cheio. Se você puxar mais um para Desenvolvimento, ele só vai ficar esperando. Que tal ajudar quem está testando?"
- **Nome:** Téo (Fase 9). Rosto em `Crew.MentorHead` (cabelo cacheado claro, óculos, barba por fazer, camisa aço) com a prancheta de mini quadro desenhada na caixa de diálogo.

## Quem fala nos eventos
Papéis fixos, com rosto gerado em `Crew.SpeakerHead`: CLIENTE (priorização), EQUIPE (impedimentos), QUALIDADE (definição de pronto) e GESTÃO DO PROJETO (o resto). Um evento pode trocar com o campo `speaker`.

## Clientes e concorrentes
Empresas fictícias com nome e logotipo simples em pixel art; nada de marca real ([ADR-0027](../decisions/ADR-0027-ranking-de-mercado.md)). Cada cliente tem um tipo de projeto (app, sistema interno, site) para ligar o conteúdo ao que o aluno conhece (GameES Q8).
## Retrato piloto da Duda

O piloto comparou o retrato e a mesa da Duda em 32 × 40. A direção vigente voltou aos sprites de 16 × 20, inclusive no perfil. [Comparativo do piloto no Unity Editor](duda-mesa-piloto.png) · [Primeiro piloto](perfil-duda-32x40.png).

## Retrato de perfil

O retrato usa um busto estático de 16 × 20 com filtro Point. Cabelo, tom de pele, roupa e acessórios vêm dos mesmos dados do personagem que aparece no escritório e no quadro. A área da foto mostra somente a pessoa. [Perfil do Beto no Unity Editor](perfil-equipe-validacao.png).

A armação dos óculos continua visível ao piscar e na pose cansada. No escritório, o retrato da equipe usa uma expressão discreta que acompanha o traço. Candidatos ficam com a expressão neutra. No Kanban, a expressão acompanha o trabalho, a etapa pronta, o atraso ou bloqueio e o cansaço. O mesmo rosto é usado nas poses de jogo. [Variações de retrato renderizadas no Unity](variacoes-de-retrato-editor.png) · [Poses nas mesas](expressoes-equipe-editor.png).
