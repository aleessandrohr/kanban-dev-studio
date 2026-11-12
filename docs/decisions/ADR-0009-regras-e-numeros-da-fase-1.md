# ADR-0009: Regras e números da Fase 1

- **Status:** Aceito (sujeita a ajuste após a validação)
- **Data:** 2026-10-28
- **Origem:** IA.
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-008

## Decisão
20 dias, R$ 13.000, custo diário R$ 500, erro −25 pts e −R$ 200, WIP 3/2, meta de ciclo 5 dias, estrelas em 1.300 e 1.900 pontos; eventos nos dias 4, 7 e 9.

## Consequências
os três finais são alcançáveis; ajustar os limiares se a validação mostrar fase fácil ou difícil demais.

## Detalhes
- **Evidência:** o jogador automático com boas práticas (`AutoPlayer`) entrega 10/10 no dia 11 com cerca de 2.265 pontos (simulação .NET em 28/10); quem só encerra dias termina por prazo; erros repetidos esgotam o orçamento.
- **Revisão em 2026-10-29:** limiares de estrela passaram para 1.900 e 2.900 com as recompensas do [ADR-0014](ADR-0014-recompensas-por-organizacao-do-quadro.md).
