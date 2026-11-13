# Teste de conhecimento de Kanban (pré e pós) — versão 1

Teste curto para medir **aprendizagem** e não só percepção ([ADR-0029](../../decisions/ADR-0029-idioma-e-validacao.md)). O mesmo teste é aplicado **antes** do jogo (pré) e **depois** (pós), com as alternativas na mesma ordem. Leva cerca de 5 minutos. Escrito pela equipe para este trabalho; cada questão corresponde a um conceito que o jogo ensina.

Ao mudar uma questão ou o gabarito, suba a versão (`v2`) e atualize `Gabarito` em [Tools/Validation/Program.cs](../../../Tools/Validation/Program.cs). Respostas de versões diferentes não se comparam.

## Instrução para quem responde
"Marque uma alternativa por questão. Se não souber, marque **Não sei**: errar não conta contra você, e o 'não sei' ajuda a medir o que o jogo ensinou."

Toda questão tem a alternativa **E) Não sei**, contada como erro na nota.

## Questões

**1. Num quadro Kanban, quando uma pessoa termina sua etapa, o que ela deve fazer?** *(fluxo puxado)*
- A) Empurrar o cartão para a próxima coluna, mesmo que a próxima etapa esteja cheia
- B) Puxar um cartão que esteja pronto na coluna anterior, se houver espaço na sua
- C) Começar várias tarefas novas para não ficar parada
- D) Esperar o gerente distribuir a próxima tarefa

**2. Para que serve o limite de WIP de uma coluna?** *(limite de WIP)*
- A) Medir quantas horas a equipe trabalhou
- B) Garantir que cada pessoa tenha sempre o máximo de tarefas
- C) Limitar quantos cartões podem estar ao mesmo tempo naquela etapa, para terminar antes de começar
- D) Definir a ordem de prioridade dos cartões

**3. A coluna Testes está no limite de WIP e há cartões prontos parados em Desenvolvimento. Qual é a melhor ação?** *(gargalo e gestão do fluxo)*
- A) Ajudar a destravar os Testes antes de puxar mais trabalho para Desenvolvimento
- B) Aumentar o limite de WIP dos Testes para caber tudo
- C) Puxar mais cartões para Desenvolvimento para ninguém ficar parado
- D) Mover os cartões direto para Pronto

**4. O que é a definição de pronto (DoD)?** *(definição de pronto)*
- A) A data limite de entrega do projeto
- B) A lista de cartões do backlog
- C) O momento em que o cliente aprova o orçamento
- D) Os critérios combinados que um item precisa cumprir para sair de uma etapa ou ser considerado entregue

**5. Um cartão está bloqueado esperando uma resposta externa. O que o Kanban recomenda?** *(impedimentos)*
- A) Tirar o cartão do quadro para não atrapalhar as métricas
- B) Deixar o bloqueio visível no quadro e agir na causa
- C) Ignorar e começar outro cartão sem avisar
- D) Mover o cartão para Pronto e resolver depois

**6. Chega um pedido urgente do cliente e a coluna A Fazer já tem vários cartões. Como ele entra no fluxo?** *(priorização)*
- A) No topo da fila, respeitando os limites de WIP das colunas
- B) Direto em Desenvolvimento, mesmo com a coluna cheia
- C) No fim da fila, como qualquer outro
- D) Só no próximo projeto

**7. O que mede o tempo de ciclo (cycle time)?** *(métricas)*
- A) Quantos cartões existem no backlog
- B) Quantas pessoas trabalham em cada coluna
- C) O tempo que um item leva desde que o trabalho nele começa até ser entregue
- D) O tempo total do projeto, do primeiro ao último dia

**8. A equipe entrega em média 2 cartões por dia e um contrato pede 30 cartões em 10 dias. O que isso indica?** *(vazão e previsão)*
- A) O contrato cabe com folga
- B) O contrato está acima do que o fluxo entrega no prazo; aceitar exige mudar escopo, prazo ou capacidade
- C) Basta pedir hora extra todos os dias
- D) Vazão não ajuda a prever entregas

**9. A equipe faz hora extra vários dias seguidos para cumprir um prazo. O que tende a acontecer depois?** *(ritmo sustentável)*
- A) A equipe fica cada vez mais rápida
- B) Nada muda na qualidade
- C) O WIP diminui sozinho
- D) Cansaço, mais erros e queda de ritmo nos dias seguintes

**10. Uma ferramenta de IA faz o código sair mais rápido. Qual cuidado mantém a qualidade?** *(qualidade embutida)*
- A) Manter revisão de código e testes no fluxo, porque código sem revisão tende a voltar como bug
- B) Tirar a coluna de Testes, já que a IA não erra
- C) Usar IA só no último dia do projeto
- D) Aumentar o limite de WIP de Desenvolvimento para aproveitar a velocidade

## Gabarito (não mostrar a quem responde)
| Questão | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---|---|---|---|---|---|---|---|---|---|
| Resposta | B | C | A | D | B | A | C | B | D | A |

Nota: acertos de 0 a 10. Ganho de cada pessoa: `pós − pré` e ganho normalizado `(pós − pré) / (10 − pré)` (Hake, 1998), sem definição quando o pré é 10.

## Onde cada questão aparece no jogo
| Questão | Conceito | Onde o jogo ensina |
|---|---|---|
| 1 | Fluxo puxado | Erro ao pular etapa ou voltar coluna; Tutorial lição 1 |
| 2 | Limite de WIP | Erro de WIP cheio; Tutorial lição 2 |
| 3 | Gargalo | Realocação de quem desenvolve para Testes; daily; Tutorial lição 3 |
| 4 | Definição de pronto | Erro ao tirar cartão com trabalho pendente; Code Review e Deploy |
| 5 | Impedimentos | Eventos de bloqueio e ambiente fora do ar |
| 6 | Priorização | Pedidos urgentes nos eventos |
| 7 | Tempo de ciclo | HUD e tela final |
| 8 | Vazão e previsão | Previsão no mural de propostas da campanha |
| 9 | Ritmo sustentável | Stamina, hora extra e moral na daily |
| 10 | Qualidade e IA | IA na daily e Code Review nos projetos finais |

As questões 8 a 10 dependem da campanha e da equipe. Se a rodada só usar o Tutorial e a Partida rápida no modo clássico, analise 1 a 7 à parte e declare isso no paper.
