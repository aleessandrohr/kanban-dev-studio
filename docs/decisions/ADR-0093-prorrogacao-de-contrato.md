# ADR-0093 — Entrada por fase e prorrogação de contrato

**Status** — Adotado na beta.64. Complementa os ADRs 0085 e 0092.

A sala do projeto mostra a fase em algarismos romanos. Depois da última semana produtiva ainda é possível mover cartões prontos para aceite, sem nova folha. Se o jogador encerrar com entregas pendentes, o cliente oferece uma única extensão. São 20% do prazo em semanas, arredondados para cima, com mínimo de uma e máximo de quatro. Se o primeiro aceite acontecer no vencimento, o evento abre na entrada da fase II. O prazo adicional é compartilhado entre as fases.

A multa fica fixada no vencimento original sobre o valor ainda pendente. Em contratos por fases, o valor de cada parcela é proporcional aos cartões originais aceitos na fase. O acerto preserva o valor das entregas aprovadas e desconta a multa uma única vez. A entrega completa depois do prazo conta como projeto entregue com atraso, sem medalha ou bônus de pontualidade e sem manter a sequência de contratos no prazo.

O diário registra o encerramento que abriu a negociação e a decisão com os termos. O teste de previsão comercial encerra no prazo original para medir entregas pontuais. A interface apresenta custo do atraso e prazo final inadiável, conectados à classe de serviço de data fixa.
