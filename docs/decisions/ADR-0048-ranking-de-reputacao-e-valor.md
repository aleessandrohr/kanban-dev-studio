# ADR-0048: Ranking de reputação e de valor de mercado

- **Status:** Aceito; implementado em 14/11/2026 (ajustes, parte 2B)
- **Data:** 2026-11-14
- **Origem:** usuário ("o ranking também deve considerar o saldo da empresa, como se fosse um top de valor de mercado"; nomes de gigantes com letras trocadas, como "Somy")
- **Relacionado a:** [ADR-0027](ADR-0027-ranking-de-mercado.md), [ADR-0047](ADR-0047-mural-valor-e-risco-por-proposta.md)

## Contexto
O ranking só olhava a reputação e os concorrentes tinham nomes genéricos (FÁBRICA DE BITS, PIXEL & CIA). O dinheiro da empresa não aparecia em nenhuma comparação com o mercado.

## Decisão
- **Dois rankings** no escritório, em abas: REPUTAÇÃO e VALOR. O topo do escritório e o crachá do menu mostram as duas posições.
- **Valor de mercado** = caixa − dívida + 500 × reputação. Dívida baixa o valor; reputação soma, como marca.
- **Concorrentes** com nomes que lembram gigantes de tecnologia, com letras trocadas, sem logo, cor de marca nem produto real:

| Nome no jogo | Reputação inicial | Valor inicial |
|---|---|---|
| GOOGLY | 70 | R$ 420 mil |
| MACROSOFT | 62 | R$ 360 mil |
| AMAZOM | 55 | R$ 260 mil |
| ORACLO | 46 | R$ 160 mil |
| SOMY | 36 | R$ 90 mil |
| TOTVZ | 24 | R$ 40 mil |

- **Crescimento** a cada contrato, sem sorteio: reputação +1 a +5 (metade disso a partir de 60, teto de 100), valor +2% a +5%. Assim o topo cresce mais devagar e o jogador consegue alcançá-lo.
- **Saves antigos:** se algum concorrente não tem valor (saves até a beta.16), a lista é trocada pela nova e evoluída pelos contratos já feitos.

## Conceito de Kanban
Nenhum novo. O valor de mercado liga o resultado do fluxo (entregas, multas e dívida) ao dinheiro, um assunto de Engenharia de Software (custo do atraso).

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Duas abas (escolhida) | Mostra que reputação e dinheiro são metas diferentes | Mais um controle na tela |
| Um ranking com nota combinada | Uma lista só | Esconde qual das duas coisas pesa |
| Nomes genéricos | Nenhum risco de marca | Menos graça e menos reconhecimento |

## Consequências
- **Positivas:** o caixa ganha um uso além de pagar a folha; a meta de "ser a maior" fica visível.
- **Negativas e custos:** **risco de marca registrada.** Paródias muito próximas de marcas reais podem ser questionadas numa publicação comercial. Antes de publicar, revisar a lista (por exemplo, trocar mais letras ou usar nomes só inspirados) e registrar a decisão final aqui.
