# ADR-0098: O porte da empresa exige uma equipe à altura

- **Status:** Aceito; implementado em 23/11/2026 (beta.70). A capacidade em % do mercado saiu na [ADR-0102](ADR-0102-menos-e-mais-sem-banco-sem-moral.md) (beta.76); a equipe de mercado continua dando o prazo
- **Data:** 2026-11-23
- **Origem:** usuário, depois da beta.69. Perguntou se promover deixa a equipe fazer mais e pediu que o jogo force a equipe a evoluir com a empresa: contratar, promover e comprar melhorias. Confirmou também que saber se a própria equipe dá conta do contrato deve depender da melhoria de previsão.
- **Relacionado a:** ADR-0051 (prazo pela estimativa), ADR-0055 (porte), ADR-0056 (ferramentas viram lucro), ADR-0095 (preço pelo escopo), ADR-0097 (4 por área)

## Contexto
O mural estimava o prazo com a própria equipe da empresa e cobrava pela própria folha. O resultado era que nada empurrava a empresa a crescer:
- uma equipe pequena recebia prazos mais longos;
- uma equipe grande recebia prazos mais curtos;
- o lucro por semana ficava parecido;
- o ganho de uma promoção sumia na proposta seguinte.

No simulador, a empresa que nunca contrata nem promove entregava 21 a 27 de 30 contratos no prazo, porque o mural se adaptava a ela.

## Decisão

### Equipe de mercado por porte
`Tiers.MarketTeam` define a equipe que o mercado espera em cada porte. Ela respeita 4 pessoas por área e um Tech Lead por área.

| Porte | Desenvolvimento | Testes |
|---|---|---|
| Garagem | a equipe inicial: 2 júniores | 1 júnior |
| Micro | 2 júniores | 2 júniores |
| Pequena | 1 pleno e 2 júniores | 2 júniores |
| Média | 1 sênior, 1 pleno e 1 júnior | 1 pleno e 2 júniores |
| Grande | 1 sênior, 1 pleno e 2 júniores | 1 sênior, 1 pleno e 1 júnior |
| Gigante | 1 Tech Lead, 1 sênior e 2 plenos | 1 Tech Lead, 1 sênior, 1 pleno e 1 júnior |

### Prazo, valor e o que muda para o jogador
- **Prazo e plano.** Saem da equipe de mercado, sem as ferramentas da empresa. Abaixo dela, a equipe gasta a reserva e paga multa. Acima dela, entrega antes e lucra mais.
- **Valor.** Usa a regra da ADR-0095 sobre a maior folha entre a do mercado e a da empresa. Na primeira versão, o valor saía só da folha de mercado. Contratar além do mercado dava prejuízo, e o simulador falia 9 de 16 campanhas na Micro.
- **Capacidade.** É a razão entre os pontos por semana da equipe e os do mercado, contando senioridade, melhorias e plano de IA. Vale a área mais fraca, porque o fluxo anda no ritmo do gargalo. O mural mostra o selo "CAPACIDADE X% DO MERCADO" e diz qual área é o gargalo.
- **Previsão da sua equipe.** Fica com a melhoria Previsão de entrega, ou no Fácil: "Com a sua equipe: ~N de M semanas, lucro perto de R$". Sem ela, o cartão sugere comprar a melhoria.
- **Cada alavanca mostra o efeito:**
  - o perfil diz quantos pontos por semana a pessoa rende e quanto a promoção acrescenta;
  - o candidato mostra a capacidade antes e depois de contratar;
  - a melhoria mostra "+X% CAPACIDADE" quando sobe o gargalo.
- **Metas de porte.** A Grande pede 6 pessoas, e a Gigante pede um Tech Lead em cada área.
- **Téo.** Explica uma vez, quando a capacidade fica abaixo de 90% entre contratos.

## Consequências
Simulador `tiers`, 16 campanhas por estratégia, 30 contratos cada:

| Estratégia | Beta.69 | Beta.70 |
|---|---|---|
| Cresce: contrata, promove e compra | Gigante entre os contratos 21 e 26 | Gigante entre os contratos 20 e 24, em 16 de 16, sem falência |
| Parada: nunca contrata nem promove | 21 a 27 entregas no prazo, caixa de 1,2 a 2 milhões, presa na Pequena | 3 a 6 entregas no prazo, caixa de 0,4 a 1 milhão, presa na Pequena |
| Só contrata: não promove | — | presa antes da Média (meta de promoção); 2 de 16 faliram no Pesadelo |

Outras consequências:
- **Caixa final do "Cresce".** Subiu de 7 a 12 milhões para 10 a 16 milhões. A economia do fim da campanha já era inflada antes desta mudança e fica como ponto de balanceamento.
- **Golden master, modos diários e Partida rápida.** Não mudam, porque a regra só vale na campanha semanal com porte.
- **Saves antigos.** O contrato ativo segue igual, e o mural novo vale a partir da próxima rodada.
