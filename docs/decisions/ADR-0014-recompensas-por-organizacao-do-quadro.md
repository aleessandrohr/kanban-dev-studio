# ADR-0014: Recompensas por organização do quadro

- **Status:** Aceito (sujeita a ajuste após a validação)
- **Data:** 2026-10-29
- **Origem:** usuário ("mais recompensas para quem organiza o kanban melhor") + IA (critérios e valores).
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-013

## Decisão
três camadas de recompensa, todas ligadas a uma prática de Kanban, não a velocidade de clique:
  - **Ritmo**: movimentos certos seguidos; a cada 3, +5 pts por movimento (máximo +10). Erro zera. Mostrado no HUD ao lado da pontuação.
  - **Dia organizado** (+20): dia sem erro, com a equipe trabalhando e sem cartão pronto esquecido na coluna. Cartão parado porque a próxima coluna está cheia **não** conta como esquecido (esperar é respeitar o WIP). Quando o dia não conta, a barra inferior diz por quê.
  - **6 medalhas** no fim, só para quem entrega tudo: Fluxo limpo, Ciclo na meta, Decisões certas, Ritmo de ouro (12 seguidos), Quadro organizado (4 de cada 5 dias), Entrega antecipada (8 dias de folga). As não conquistadas aparecem bloqueadas com o critério, para orientar a próxima tentativa (Q4).
  - Estrelas: 1.900 e 2.900 pontos; a 3ª exige todos os cartões entregues.
- Evidência (simulação .NET em 29/10, mesmo núcleo do jogo): jogo perfeito 3.445 pts, 6 medalhas, 3 estrelas; 1 erro 3.215 (3); 3 erros 2.960 (3); 6 erros 2.835 (2); decisões erradas nos eventos 2.785 (2); 2 movimentos por dia estoura o prazo com 9/10 e 2.675 (2); 1 movimento por dia 1.505 (1); parado 160 (1).

## Consequências
o JSON passou a `kanban-factory/session-v2` (campos `best_streak`, `organized_days`, `days_played`, `medal_bonus`, `medals` e entradas `Reward` no log). Pontuações de builds anteriores não são comparáveis às novas.
