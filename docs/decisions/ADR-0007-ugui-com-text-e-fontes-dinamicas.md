# ADR-0007: UGUI com `Text` e fontes dinâmicas

- **Status:** Aceito
- **Data:** 2026-10-28
- **Origem:** IA.
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-006

## Contexto
Motivo: TMP exige importar recursos essenciais e gerar atlas de fonte no Editor; com o tempo disponível, o `Text` dinâmico é mais previsível em batchmode.

## Decisão
usar `UnityEngine.UI.Text` com TTF dinâmico em `Resources/Fonts` em vez de TextMeshPro.

## Consequências
**Limite:** sem espaçamento entre letras; negrito em rich text da fonte mono é sintético.
