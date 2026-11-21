# ADR-0084 — Escopo por porte e marco no Kanban

- **Status** — Adotado para a beta.55 a pedido do desenvolvedor.
- **Relacionado** — ADR-0076, ADR-0082 e ADR-0083.

## Escopo e prazos

Cada rodada tem Segura, No tamanho e Ambiciosa. O porte define o número inicial de cartões e a equipe real define a estimativa de prazo. Da Garagem à Gigante, os escopos são 3/4/5, 4/5/6, 4/6/7, 5/6/8, 5/7/9 e 6/8/10. Projetos de maior porte alternam portal e app. Nas ofertas intermediárias e ambiciosas a partir da Média, funcionalidades são abertas em etapas específicas de entrega, com os pré-requisitos no próprio quadro. A estimação considera a alocação da equipe, o gargalo de testes, o retrabalho e os imprevistos. O prazo máximo é de 24 semanas e o limite de trabalho ativo, contando filas e tarefas novas, é de 12 cartões.

## Trabalho e retrabalho

Cada quadrado do cartão semanal representa uma semana de esforço de referência. A previsão no detalhe usa a pessoa atribuída e a capacidade reservada para a próxima semana. Um pré-requisito pendente impede iniciar Desenvolvimento e é registrado como erro de impedimento. Um crítico impedido libera a prioridade para os cartões que podem andar. Reprovar no QA devolve automaticamente o cartão para o topo de A Fazer e reinicia Desenvolvimento e Testes. Bugs depois da entrega entram como correções separadas. A hora extra agendada usa a mecânica existente e, se a pessoa estiver apta e escalada, acrescenta 25% do seu salário semanal ao custo.

## Marco e caixa

A partir da Microempresa, os contratos de 10 semanas ou mais podem ter um marco intermediário. O recebimento é de cerca de 35% do valor. O sinal é de 30% no aceite e o saldo fica para o acerto final. Todos os cartões marcados precisam ter passado pelo aceite, incluindo ajustes registrados durante a revisão. Entregar após a meta apenas adia o recebimento. Na conclusão, o acerto desconta o que já entrou. A multa de 20%, 30% ou 40% incide sobre o valor que ficou sem aceite. A faixa de marco destaca os cartões, e Finanças mostra o valor e a semana de entrada.

## Continuidade

As novas propostas carregam as regras da beta.55. Contratos beta.54 já aceitos continuam com o próprio escopo, mapa e acerto enquanto estiverem ativos. Os modos diários mantêm as regras anteriores. O tour fica para a revisão da integração.
