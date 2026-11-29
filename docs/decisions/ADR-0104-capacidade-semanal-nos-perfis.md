# ADR-0104 — Capacidade semanal nos perfis

## Contexto

O escritório mostrava a capacidade por senioridade e o Kanban aplicava traço, foco e arredondamentos diários. Uma pessoa com energia cheia podia aparecer com números diferentes e sem explicação.

## Decisão

- Na campanha, a produção semanal parte do nível e aplica o traço, as melhorias ativas, a energia e a hora extra. Os pontos são calculados em escala semanal. Energia cheia preserva a capacidade com melhorias. A perda por cansaço é metade da energia perdida em termos percentuais. Abaixo de 25 de energia a pessoa fica fora da escala.
- A falta parcial reduz em 20% o tempo disponível naquela semana. Ela é revelada ao abrir a semana, aparece na escala e no perfil, e entra na previsão antes de encerrar. O aviso da semana anterior vira histórico. Férias zeram a capacidade enquanto duram.
- A previsão do cartão e o avanço usam a mesma capacidade semanal. Condições específicas do cartão, como revisão, ajuda a outra pessoa e troca de contexto, entram na sua previsão.
- Os perfis compartilham retrato, traço e cálculo. O escritório mostra a capacidade com a energia atual, o salário e a promoção. O Kanban mostra disponibilidade, energia, cartão e ação de férias. Os modos diários usam suas regras anteriores.

## Validação

O plano de polimento registra as execuções e a conferência no Editor. A partida de referência para o balanceamento deve considerar as propostas por porte e a nova produção efetiva.

## Revisão visual

O escritório passou a exibir a capacidade nominal de uma semana normal, com o traço e as melhorias que alteram a produção. O Kanban continua com a capacidade da semana e mostra cansaço, falta e hora extra quando se aplicam. Férias e esgotamento aparecem no estado da pessoa.

Os efeitos aparecem em quadrados compactos com ícone, nome e variação em pontos. Os detalhes abrem ao passar o mouse ou focar com o teclado. Um traço que altera qualidade, energia, XP ou salário continua consultável mesmo quando não altera os pontos. [Referência aprovada](../design/perfil-escritorio-kanban-efeitos-compactos.png).

No perfil, o detalhe de Melhorias lista as fontes ativas que alteram a produção na área da pessoa. Efeitos em defeitos, atrasos e aprovação do cliente aparecem nos cartões do catálogo. Ao selecionar um nível acima do atual, o cartão mostra o que muda e omite os benefícios que continuam iguais.

## Melhorias individuais e feedback do quadro

Cada melhoria relevante tem um bloco. O escritório mostra as que alteram a capacidade normal da pessoa. O Kanban também mostra as que se aplicam ao trabalho naquele projeto, como energia, escala e proteção contra riscos. Um efeito sem ganho em pontos mantém o ícone e o detalhe. Se a fileira lotar, base e traço ficam fixos e os outros blocos ganham páginas.

### Revisão dos perfis

Os perfis voltaram a agrupar as melhorias em um único bloco, na mesma fileira da base e do traço. O valor mostra o ganho total de pontos, e o detalhe identifica as fontes de produção. Os efeitos individuais continuam no catálogo. A atribuição dos resultados no quadro segue as regras abaixo.

| Efeito | Feedback |
|---|---|
| Produção, energia, troca de contexto, XP e escala | O detalhe do bloco ou do catálogo indica a área e a condição. O total do perfil usa os pontos efetivos. |
| Atraso de etapa | O quadro informa quando a senioridade mudou o resultado do sorteio. Nos demais atrasos, indica o risco do contrato. |
| Defeito depois da entrega | O quadro explica se o defeito passou por Testes e lista os fatores de risco registrados durante o desenvolvimento. |
| Atraso, bug ou ajuste evitado | O jogo reaproveita o sorteio com cada melhoria retirada em separado. Cita as melhorias individualmente decisivas. Quando nenhuma delas muda sozinha o resultado, credita o conjunto. |
| Bug diagnosticado | O quadro avisa que o conserto pula Testes quando o efeito de monitoramento foi aplicado. |
