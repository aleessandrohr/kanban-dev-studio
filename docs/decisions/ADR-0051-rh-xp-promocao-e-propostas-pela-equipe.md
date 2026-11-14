# ADR-0051: RH com equipe inicial de júniores, XP, promoção e propostas pela equipe

- **Status:** Aceito; implementado em 14/11/2026 (ajustes, parte 2E)
- **Data:** 2026-11-14
- **Origem:** usuário ("inicialmente a equipe sempre tem que ser pequena com júniores e o gerenciamento de promoção e demissão e contratação mais bem elaborado [...] um sistema de xp pra cada dev [...] promover ele ter um custo inicial e aumento de salário [...] quanto maior a senioridade o custo da demissão")
- **Relacionado a:** [ADR-0032](ADR-0032-senioridade.md), [ADR-0035](ADR-0035-salario-e-custo-do-dia.md), [ADR-0047](ADR-0047-mural-valor-e-risco-por-proposta.md), [ADR-0049](ADR-0049-fluxo-dev-qa-cliente-e-tech-lead.md)

## Contexto
A campanha começava com a equipe de 5 da Partida rápida (2 JR, 2 PL, 1 SR), e a promoção dependia só de projetos feitos. Contratar e demitir custavam o mesmo para qualquer nível. Os prazos das propostas eram fixos (18 e 20 dias), o que não combinava com uma equipe menor. Uma simulação com o jogador automático mostrou outro problema: a ambiciosa quase nunca fechava no prazo.

## Decisão
- **Equipe inicial:** ANA e BETO (Dev) e DUDA (QA), todos júniores. A Partida rápida e o golden master continuam com a equipe de 5.
- **XP:** cada etapa de cartão terminada dá 5 de XP a quem trabalhou nela. Fechar o projeto dá 20 se for entregue e 10 se não for. Com Tech Lead na equipe, júnior ganha 50% a mais (mentoria).
- **Promoção:**
  - **XP pedido:** 100 de júnior para pleno, 220 de pleno para sênior e 400 de sênior para Tech Lead (um por empresa).
  - **Custo:** um bônus único de 5 dias do novo salário, e o salário passa a ser o padrão do novo nível.
  - **Sem caixa para o bônus,** não há promoção.
- **Demissão:** custa dias de salário pela senioridade: júnior 5, pleno 10, sênior 15 e Tech Lead 20. Também exige caixa.
- **Candidatos:** três por rodada. No começo aparecem júniores e plenos; sênior só a partir do 3º contrato. Cada um pede 90%, 100% ou 115% do salário do nível, e contratar custa uma semana do salário pedido.
- **Propostas pela equipe:**
  - **Escopo:** cresce com a equipe. Com 3 pessoas, a segura tem 4 cartões e a no tamanho tem 6; com 5 pessoas, 6 e 9. A segura leva os cartões mais simples, os que um júnior faz sem penalidade.
  - **Estimativa:** a mediana de 5 partidas do jogador automático no modo cuidadoso, com sementes fixas, sem prazo e sem falta de caixa. No modo cuidadoso, cada pessoa fica na própria área e quem está quase exausto descansa. A estimativa fica guardada por equipe e escopo.
  - **Prazo:** a estimativa com folga de 125% na segura e 110% na no tamanho. A ambiciosa fica com 95%, limitada a 92% do prazo da no tamanho.
  - **Valor:** folha do dia × prazo (ou a estimativa, se for maior) × margem (115%, 160% ou 220%), com o bônus de reputação. Assim, entregar dentro do prazo nunca dá prejuízo de salários.
- O jogador automático padrão não muda, para o golden master continuar igual.

## Conceito de Kanban
- **Gargalo:** com um QA júnior, os testes viram o gargalo. A equipe vê a fila parar antes de Testes e entende por que contratar a especialidade certa vale mais que contratar mais gente.
- **Capacidade e previsão:** o prazo vem do que a equipe realmente entrega (vazão observada), não de um número fixo. Isso reproduz a previsão por simulação usada em Kanban (Monte Carlo).
- **Ritmo sustentável:** a estimativa já inclui os dias de descanso.

## Balanceamento observado
Simulador (`dotnet run --project Tools/Simulator -- forecast`), 20 partidas por proposta, jogador automático cuidadoso. No Normal, contrato 0, com 3 júniores:

| Proposta | Escopo | Prazo | No prazo | Lucro médio |
|---|---|---|---|---|
| Segura | 4 cartões | 23 dias | 20 de 20 | R$ 2.882 |
| No tamanho | 6 cartões | 40 dias | 18 de 20 | R$ 6.558 |
| Ambiciosa | 6 cartões | 36 dias | 4 de 20 | R$ 1.883 |

A ambiciosa é uma aposta: o jogador automático não usa hora extra, e uma pessoa jogando pode fazer melhor.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Prazo por simulação da equipe (escolhida) | Vê filas, gargalo de QA, cartão acima do nível e cansaço | Custa algumas partidas simuladas por mural, guardadas em memória |
| Estimativa por conta (pontos ÷ rendimento) | Barata | Errou por até 50% nos testes: não vê filas nem cansaço |
| Valor pelo escopo, sem olhar a folha | Equipe eficiente lucra mais | Equipe de júniores perdia dinheiro mesmo entregando |
| Equipe inicial com um pleno | Projetos mais curtos | Contraria o pedido de começar só com júniores |

## Consequências
- **Positivas:**
  - Crescer a equipe passa a ser uma decisão de caixa, com contratação, promoção e rescisão.
  - O XP mostra quem trabalhou.
  - Os prazos acompanham a equipe real.
- **Negativas e custos:**
  - Com júniores, a no tamanho leva cerca de 37 dias de quadro. Contratar um pleno encurta os projetos.
  - O mural custa 15 partidas simuladas na primeira leitura de cada equipe.
  - Os números serão revistos com as despesas de ferramentas e assentos (parte G).
