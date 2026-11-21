# ADR-0087 — Retornos no quadro e reserva de cronograma

- **Status** — Adotado na beta.58.
- **Relacionado** — ADR-0085 e ADR-0086.

O arrasto mostra a posição de inserção, permite reordenar cartões pendentes na mesma coluna e rola a coluna junto às bordas. O destaque da escala usa um contorno no retrato e uma indicação na faixa da área. Soltar sobre uma pessoa continua atribuindo.

Voltar manualmente uma coluna preserva o progresso, respeita o WIP e libera a atribuição anterior. Em caso de dependência pendente durante o trabalho, é possível devolver diretamente a A Fazer. Repetir uma passagem pelo mesmo estágio após retorno manual não soma pontos. Uma reprovação em QA continua reiniciando as duas etapas e devolvendo a A Fazer.

A dependência é satisfeita por uma entrega em Pronto sem ajuste de aceite pendente. Encerrar a semana com trabalho dependente já em andamento exige corrigir o quadro. O aviso identifica os cartões e a primeira tentativa por cartão na semana tira 25 pontos. A tentativa fica no diário e não avança trabalho, calendário, sorteios ou cobrança. A espera em fila é válida.

O mural separa o plano sem imprevistos, a reserva e o prazo total. O plano usa equipe e dependências; a reserva considera a duração com riscos em simulações e cresce com o plano. Os alvos iniciais são 90%, 75% e 60% de entregas no prazo. A primeira fase, quando aplicável, é decidida pela duração sem reserva. A proposta aceita grava a revisão da regra e a duração planejada. Contratos já aceitos continuam usando o regime que originou seu diário.