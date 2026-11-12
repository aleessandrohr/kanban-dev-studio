# ADR-0005: Sem PrimeTween; tween próprio

- **Status:** Aceito
- **Data:** 2026-10-28
- **Origem:** IA (o usuário pediu PrimeTween "só se a instalação for rápida").
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-004

## Contexto
PrimeTween é instalado por registro npm com escopo, o que exige rede e resolução do Package Manager em batchmode, com o Editor aberto pelo usuário.

## Decisão
`UI/Tween.cs` (~150 linhas) com OutBack, OutQuad, OutCubic, pop, tremida, contador e fade.

## Consequências
sem dependência externa; se a equipe quiser PrimeTween depois, a troca fica restrita a `Tween.cs`.
