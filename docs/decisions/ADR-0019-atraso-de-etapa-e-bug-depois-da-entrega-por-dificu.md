# ADR-0019: Atraso de etapa e bug depois da entrega por dificuldade

- **Status:** Aceito
- **Data:** 
- **Origem:** 
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-018

## Decisão
no último dia de uma etapa (Desenvolvimento ou Testes), o cartão tem uma chance de não terminar e precisar de mais um dia. Ao chegar em Pronto, a entrega tem uma chance de gerar um bug `BG-nn` no topo do Backlog, obrigatório para concluir a fase.

## Consequências
JSON `kanban-factory/session-v5` (`delays`, `new_bugs`, entradas `Delay` e `NewBug`). As regras valem em toda dificuldade aplicada; a fase sem dificuldade aplicada não sorteia.

## Detalhes
- **Chances (atraso / bug / máximo de bugs):** Fácil 10% / 10% / 1; Normal 20% / 20% / 2; Difícil 25% / 25% / 3; Pesadelo 35% / 40% / 4. O menu e o briefing mostram os valores.
- Atraso só no último dia, para o jogador ver "devia terminar hoje e não terminou". Conserto de defeito não gera outro bug e o limite por partida garante que o quadro fecha. Conserto de `BG-nn` não vale pontos de entrega, para o azar não aumentar a pontuação. Dia com atraso continua podendo ser organizado: azar não é desorganização.
- Pesadelo reequilibrado, porque os valores antigos somados aos riscos zeravam as 3 estrelas: 22 dias, R$ 16.000, 35% por sorteio de contratempo e 3 estrelas em 3.800 pontos. Difícil ficou em 25% porque 30% deixava só 31% de 3 estrelas para o jogador automático.
- Simulação do jogador automático, 4.000 sementes, 3 estrelas sem erros / 2 erros / 5 erros: Fácil 100% / 98,6% / 89,2%; Normal 100% / 94,4% / 75,9%; Difícil 53,2% / 50,2% / 39,8%; Pesadelo 1,5% / 1,0% / 0,6%. São dados de simulação, não de pessoas.
