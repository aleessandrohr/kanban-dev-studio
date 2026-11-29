# ADR-0105 — Caixa real e evolução por projeto

**Decisão adotada em 28/11/2026.** Atualiza a apresentação descrita nos ADRs [0048](ADR-0048-ranking-de-reputacao-e-valor.md) e [0059](ADR-0059-coluna-central-e-fluxo-de-caixa.md). **Substituída em parte pela [ADR-0106](ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md), etapa 5 (beta.82):** o ranking ganhou a aba Valor (o caixa de hoje, contra o valor dos rivais) e a Evolução saiu; o histórico de caixa e o planejamento do ERP ficam no detalhe do card Caixa, e o de reputação no detalhe de Entregas.

- O card de mercado mantém a classificação por reputação. Em Caixa, mostra o saldo disponível da própria empresa, inclusive durante um contrato. Os rivais não têm caixa simulado e a estimativa de valor de mercado deixa de aparecer nas telas da campanha.
- Evolução abre na métrica selecionada no escritório. Mostra o valor atual e os saldos ou pontos no encerramento de cada projeto do histórico. Cada barra abre os detalhes do projeto. O gráfico mantém a escala ao paginar o histórico.
- No caixa, o resultado financeiro do contrato aparece separado da variação entre dois saldos de fechamento, que pode incluir compras e contratações. Em reputação, os detalhes mostram os pontos antes, depois e a diferença.
- O ERP mantém a projeção e o orçamento das propostas no botão Planejamento, dentro de Caixa. O gráfico de evolução usa somente projetos encerrados.
