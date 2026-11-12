# ADR-0015: Dificuldades Fácil, Normal e Difícil

- **Status:** Aceito (sujeita a ajuste após a validação)
- **Data:** 2026-10-30
- **Origem:** usuário (dificuldade que muda dias e orçamento) + IA (valores e regra de pontuação).
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-014

## Decisão
seletor no menu. Fácil 26 dias e R$ 17.000; Normal 20 dias e R$ 13.000 (valores anteriores, sem mudança); Difícil 14 dias e R$ 8.500. Cartões, WIP, eventos, custo diário e penalidades são iguais nas três. Os valores ficam em `PhaseDefinition.easy/hard`.

## Consequências
o JSON passou a `kanban-factory/session-v3`, com o campo `difficulty`. Registros `session-v2` foram jogados nos valores do Normal. Na análise da validação, separe as partidas por dificuldade.

## Detalhes
- **Regra de pontuação:** o bônus por dia sobrando passa a contar até o dia 20 e a medalha Entrega antecipada vale até o dia 12, nas três dificuldades. Assim a mesma partida vale a mesma pontuação e o prazo maior do Fácil não dá pontos de graça. Estrelas e medalhas são iguais nas três.
- **Evidência (simulação .NET em 30/10):** jogo perfeito 3.445 pts, 6 medalhas e 3 estrelas nas três. Com 2 movimentos por dia: Fácil entrega 10/10, Normal 9/10 e Difícil 7/10. Com 12 erros, ou escolhendo sempre a pior opção nos eventos: Fácil e Normal entregam tudo, Difícil esgota o orçamento com 8/10.
