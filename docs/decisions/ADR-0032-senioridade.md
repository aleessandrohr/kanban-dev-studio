# ADR-0032: Senioridade dos devs

- **Status:** Aceito; implementado na Fase 6 (12/11/2026)
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 9: capacidade, complexidade e probabilidade de bug)
- **Relacionado a:** [ADR-0030](ADR-0030-dev-como-entidade.md), [ADR-0035](ADR-0035-salario-e-custo-do-dia.md), Fase 6

## Decisão
Três níveis, com valores iniciais a balancear:

| Nível | Saída por dia | Complexidade máxima | Chance de bug na entrega | Salário/dia |
|---|---|---|---|---|
| Júnior | 7 pontos | 2 | ×1,5 | R$ 80 |
| Pleno | 10 pontos | 3 | ×1,0 | R$ 100 |
| Sênior | 13 pontos | 3 | ×0,6 | R$ 140 |

Salários revistos na Fase 7 (eram R$ 200/300/450): ver [ADR-0035](ADR-0035-salario-e-custo-do-dia.md).

- Cartões ganham **complexidade** 1 a 3 (`CardDef.complexity`, padrão 1).
- Cartão acima da complexidade máxima da pessoa **pode** ser atribuído, mas rende metade e dobra a chance de bug; o jogo avisa antes.
- Júnior que trabalha em par com sênior no mesmo cartão (swarming) não sofre o aumento de bug.
- Promoção acontece no escritório, entre projetos (Fase 8), por experiência acumulada.
- **Implementação (Fase 6):** complexidade dos cartões da fase 1 pelo tamanho (até 3 dias = 1, 4 = 2, mais = 3, em `TeamContent.ComplexityOf`). O multiplicador de bug fica no cartão (`Card.BugModifier`) e vale só para quem trabalhou em Desenvolvimento.

## Conceito de Kanban
Capacidade real do time: o limite de WIP e o compromisso dependem de quem está no time, não só de quantas pessoas.

## Consequências
- **Positivas:** contratar vira escolha de custo × velocidade × qualidade.
- **Testes:** saída por nível; aviso e penalidade acima da complexidade; par júnior+sênior sem penalidade de bug; promoção.
