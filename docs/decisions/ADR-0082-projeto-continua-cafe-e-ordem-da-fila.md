# ADR-0082: O projeto continua depois do escritório, pausa para o café e ordem da fila

- **Status:** Aceito; implementado em 19/11/2026 (beta.53)
- **Data:** 2026-11-19
- **Origem:** usuário. Pediu três coisas:
  - "quando eu estou no projeto no Kanban, volto para o escritório e volto para o Kanban de novo, não retorna o progresso";
  - "em vez de dar descanso manualmente, a pessoa voltar para o escritório e então usar a pausa para o café, mas ver se isso de alguma forma ia penalizar, ou no orçamento do projeto, ou no dia passando";
  - "ajustar para que a ordem das tasks do A Fazer possa ser reajustada".
- **Relacionado a:** ADR-0043 (contrato do escritório), ADR-0063 (folga), ADR-0052 (café do escritório)

## Contexto
O quadro do contrato era montado do zero toda vez que a cena abria: `GameScreen` criava um `GameState` novo a partir da definição. Voltar do escritório, ou fechar o jogo, perdia tudo o que tinha sido feito, menos o contrato aberto. Além disso, a semente do quadro era sorteada a cada abertura.

## Decisão
- **Diário de jogadas.** O `GameState` anota cada ação do jogador no quadro: começar, mover, encerrar o dia, escolher a opção, pedir dica, escalar, ligar a escala automática, dar folga e reordenar. O contrato guarda a sua semente e o diário no save da empresa (`boardSeed` e `boardJournal`). Ao abrir o quadro, `Company.ResumeProject` monta o projeto com a mesma semente, liga o crédito do banco e repete o diário. Como as regras são determinísticas, o quadro volta idêntico: dia, caixa, cartões, pessoas e evento em aberto. O briefing só aparece na primeira vez. O diário é salvo a cada fim de dia e ao voltar ao escritório; aceitar e fechar um contrato o limpa.
- **Pausa para o café no escritório**, no lugar da folga manual da campanha. Com o projeto em andamento, a máquina de café abre a PAUSA PARA O CAFÉ: a equipe, com energia, moral e onde cada pessoa está no quadro. Mandar para o café é a folga do próximo dia de projeto, e entra no diário como a folga do quadro.
- **A penalidade é a do próprio descanso, sem custo extra:**
  - a pessoa não trabalha naquele dia, e o salário dela é pago;
  - o dia não passa;
  - não sai nada a mais do orçamento.

  Cobrar pela pausa puniria quem cuida da equipe, e o jogo ensina ritmo sustentável. O custo de verdade é a capacidade: com uma pessoa a menos no dia, o cartão dela anda mais devagar.
- **No quadro da campanha**, o perfil não dá mais folga: o botão diz "CAFÉ: NO ESCRITÓRIO" e serve só para cancelar uma pausa marcada. As dicas, o aviso de exaustão e o briefing apontam para o café. No tutorial e na partida rápida, que não têm escritório, a folga continua no quadro.
- **Ordem da fila.** No Backlog e no A Fazer, soltar o cartão na própria coluna o coloca na posição em que foi solto (`GameState.Reorder`). A ordem é a prioridade: o topo é o que se puxa primeiro. Reordenar não custa nada nem passa o dia. As colunas de trabalho não mudam de ordem.

## Conceitos ensinados
- **Kanban:** reabastecimento e priorização da fila, e ritmo sustentável.
- **Engenharia de Software:** o diário de jogadas é event sourcing: o estado sai da repetição dos eventos sobre o mesmo ponto de partida.

## Consequências
- O golden master não mudou (33/33): o diário só anota, e a reordenação só acontece quando o jogador pede.
- `JournalTests` confere que:
  - o diário refaz o quadro idêntico em 3 sementes;
  - o contrato volta igual depois do escritório e depois do save em JSON;
  - fechar o contrato limpa o diário e a semente;
  - o café vale como folga, sem custo e sem passar o dia, e é recusado antes do dia 1;
  - a reordenação vale só nas filas, entra no diário e é grátis.
- Saves de antes desta versão com contrato aberto não têm diário: o quadro desse contrato recomeça do dia 1 uma vez. Daí em diante, ele continua.
- Jogadas feitas depois do último fim de dia, quando o navegador é fechado sem voltar ao escritório, podem se perder. O fim do dia e a volta ao escritório salvam.
