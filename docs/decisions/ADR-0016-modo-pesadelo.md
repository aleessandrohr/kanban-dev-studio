# ADR-0016: Modo Pesadelo

- **Status:** Aceito (sujeita a ajuste quando pessoas jogarem)
- **Data:** 2026-10-30
- **Origem:** usuário (simular a vida real, com atrasos, muitos bugs e decisões forçadas; 3 estrelas quase impossíveis, mas possíveis) + IA (mecânicas e valores).
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-015

## Decisão
18 dias e R$ 12.500. Além dos 3 eventos da fase, entram 9 novos (4 obrigatórios). Decisão obrigatória não tem saída boa: ou é uma ordem de um botão só, ou se escolhe o menor dano. Hotfixes HF-01 e HF-02 são cartões críticos: têm prazo próprio (multa de 200 pontos e R$ 1.500 se perder) e nada entra em Desenvolvimento enquanto estiverem na fila. A cada dia há 2 sorteios de contratempo com 50% de chance, sem decisão: bug, teste reprovado, coluna parada por um dia, gasto de R$ 300 ou defeito novo no Backlog.

## Consequências
**Limite:** esses números vêm do jogador automático. Nenhuma pessoa jogou o Pesadelo até o fim, e algumas sementes podem não ter caminho para 3 estrelas: a sorte conta, como no projeto real. O teste `ThreeStars_ArePossible_ButRare` garante 3 estrelas em pelo menos uma de 400 sementes e em menos de 20%.
o JSON passou a `kanban-factory/session-v4` (`seed`, `setbacks`, entradas `Setback`). Os modos Fácil, Normal e Difícil não têm sorteios nem eventos novos.

## Detalhes
- **Estrelas:** 2 estrelas com 2.600 pontos; 3 estrelas com 4.300 pontos e tudo entregue. Orçamento esgotado continua limitando a 1 estrela.
- **Sorteio:** cada partida tem uma semente nova, registrada no JSON (`seed`). A mesma semente reproduz a mesma partida.
- Evidência (simulação .NET em 30/10, 4.000 sementes, jogador automático que nunca erra por descuido): sem erros, 3 estrelas em 7,0%, 2 estrelas em 22,9%, 1 estrela em 70,1%; 2 erros, 3 estrelas em 2,7%; 5 erros, 1,5%; escolhendo a opção parcial nos eventos, 0,3%. Tudo entregue em 13,8% das partidas sem erro.
