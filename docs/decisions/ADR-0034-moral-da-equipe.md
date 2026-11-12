# ADR-0034: Moral da equipe

- **Status:** Aceito; implementado na Fase 7 (12/11/2026)
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 10: moral sobe ou cai com as entregas e afeta o desenvolvimento)
- **Relacionado a:** [ADR-0033](ADR-0033-stamina-e-hora-extra.md), Fase 7

## Decisão
- **Moral da equipe** (um valor só, 0 a 100, começa em 60), mostrada no HUD e na daily.
- **Sobe:** entrega com ciclo na meta (+3), dia organizado (+2), crítico no prazo (+5), fim de projeto com 3 estrelas (+10).
- **Cai:** erro de movimento (−2), bug novo (−3), prazo crítico perdido (−8), hora extra (−2 por pessoa), cartão parado esperando há 3 dias (−1 por dia).
- **Efeito:** acima de 75, saída ×1,1; abaixo de 40, saída ×0,9 e chance de bug ×1,2; abaixo de 20, risco de alguém faltar no dia (usa o contratempo "pessoa faltando" existente).
- **Implementação (Fase 7):** gatilhos em `MoraleDeltas`. Não havia contratempo "pessoa faltando" no código: a falta é sorteada no fim do dia (25% com moral abaixo de 20) e aparece como contratempo "FALTA NA EQUIPE". O +10 das 3 estrelas não entrou: a partida já terminou e a moral não passa de um projeto para outro.

## Conceito de Kanban
Fazer certo compensa: qualidade e fluxo saudável mantêm o time rendendo; atalhos cobram depois.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Moral da equipe (escolhida) | Fácil de ler, liga a resultado coletivo | Não diferencia pessoas |
| Moral por pessoa | Mais realista | Muita informação por boneco |

## Consequências
- **Testes:** cada gatilho altera o valor certo; limites; faixas de efeito; falta sorteada abaixo de 20.
