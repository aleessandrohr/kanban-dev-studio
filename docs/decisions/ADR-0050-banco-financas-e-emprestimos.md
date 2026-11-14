# ADR-0050: Banco como central financeira, com empréstimos parcelados

- **Status:** Aceito; implementado em 14/11/2026 (ajustes, parte 2D)
- **Data:** 2026-11-14
- **Origem:** usuário ("o banco precisa ser uma opção mais realista e lá concentrar as informações da empresa de caixa, lucro, custo e etc e opção também de empréstimo")
- **Relacionado a:** [ADR-0025](ADR-0025-banco-emprestimo-e-juros.md), [ADR-0035](ADR-0035-salario-e-custo-do-dia.md), [ADR-0048](ADR-0048-ranking-de-reputacao-e-valor.md)

## Contexto
O banco tinha só dois botões de pegar dinheiro (R$ 1.000 e R$ 5.000) na dívida de emergência, que cobra juros por dia, e dois de pagar. Lucro, custo e receita só apareciam no último contrato.

## Decisão
- **Painel de finanças:** caixa, valor de mercado, folha por dia, quanto a empresa deve (emergência e empréstimos), limite e crédito disponível, juros pagos e os últimos projetos (cliente, resultado, receita, custo, lucro), com o total.
- **Empréstimos parcelados**, só entre projetos. Juros fixos no contrato; no Normal:

| Linha | Valor | Parcelas | Juros do contrato |
|---|---|---|---|
| Capital de giro | R$ 3.000 | 3 | 6% |
| Expansão | R$ 8.000 | 5 | 12% |
| Investimento | R$ 15.000 | 8 | 20% |

  Os juros acompanham a dificuldade: metade no Fácil, 1,5× no Difícil e 2× no Pesadelo.
- **Parcela no fim de cada projeto.** Se o caixa não cobre, o banco empresta a diferença como dívida de emergência.
- **Limite único:** o limite de crédito (pela reputação) vale para a dívida de emergência mais o que falta pagar dos empréstimos. O crédito de emergência dentro do quadro também desconta os empréstimos.
- **Quitar:** o empréstimo pode ser quitado de uma vez, pagando o que falta. Sem desconto, para manter a conta simples.
- **Valor de mercado** desconta o que falta pagar dos empréstimos.
- Saem os botões de pegar dinheiro solto; ficam pagar R$ 1.000 e quitar a dívida de emergência.

## Conceito de Kanban
Custo do atraso e fluxo de caixa (Engenharia de Software): projetos longos ou com multa obrigam a escolher entre crédito caro de emergência e empréstimo planejado.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Parcelas por projeto (escolhida) | O ritmo é o dos contratos, que o jogador controla | Não é igual a um mês real |
| Parcela por dia de projeto | Mais realista | Mistura com a folha e fica difícil de ler |
| Só dívida de emergência | Simples | O dinheiro não tem decisão de planejamento |

## Consequências
- **Positivas:** o caixa ganha uma decisão de planejamento; o histórico mostra se a empresa está lucrando.
- **Negativas e custos:** empréstimos aumentam o risco de falência se o jogador aceitar projetos que não fecha; os números serão revistos com a equipe inicial menor (parte E) e as despesas de ferramentas (parte G).
