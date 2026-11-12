# ADR-0010: Verificação do build por linha de comando

- **Status:** Aceito
- **Data:** 2026-10-28
- **Origem:** IA.
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-009

## Contexto
Motivo: comprovar que o build roda do início ao fim sem depender de alguém jogando.

## Decisão
`-autoplay` e `-autoshot <pasta>` no executável jogam a fase inteira e salvam capturas (menu, briefing, quadro, erro, evento, dica, resultado).

## Consequências
**Limite:** não substitui o teste com pessoas reais.
