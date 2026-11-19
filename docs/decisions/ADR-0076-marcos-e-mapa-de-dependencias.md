# ADR-0076: Marcos de entrega e mapa de dependências do projeto

- **Status:** Aceito pelo usuário em 18/11/2026; implementado na beta.46. Marco atrasado paga 80%; o botão do mapa fica na faixa de métricas e no briefing.
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 5](../plans/ajustes-parte-5.md), parte D). Perguntou sobre "tasks que devem ser feitas por fases", explicando: "como se eu fosse implementar classes, por exemplo, então teria as implementações como se fosse um diagrama".
- **Relacionado a:** ADR-0062 (dependências escondidas), ADR-0064 (reprovação no QA), D4/D5 (pagamento parcial)

## Contexto
O projeto hoje é uma lista de cartões sem ordem obrigatória. As dependências do ADR-0062 existem, mas ficam escondidas até o fim do desenvolvimento, quando o cartão trava. Em software real, a ordem vem da arquitetura: a classe `Curso` precisa existir antes do cadastro de cursos, e o login vem antes da área do aluno.

O risco é virar cascata (todo o modelo, depois todo o código, depois todo o teste), o que vai contra o fluxo e o WIP que o jogo ensina. O outro risco é um diagrama cheio de setas que ninguém lê.

## Decisão proposta
- **Mapa do projeto em camadas**, como um diagrama de classes simplificado, no briefing e num botão MAPA no quadro:
  - **Base:** modelos e infraestrutura (por exemplo `Usuario`, `Curso`, banco de dados);
  - **Funcionalidades:** o que usa a base (login, cadastro de cursos, matrícula);
  - **Integrações e acabamento:** o que junta as funcionalidades (relatórios, notificações).

  Cada cartão é uma caixa. Uma seta liga o cartão à sua dependência: no máximo uma por cartão e no máximo três camadas, para o mapa caber numa tela e ser lido de relance.
- **Dependência visível.** O cartão com dependência mostra "PRECISA DE KF-01". Ele pode ser puxado, mas só conclui o desenvolvimento quando a dependência tiver concluído o dela. É a regra do ADR-0062, só que avisada antes, e não descoberta no fim. Puxar fora de ordem continua permitido e custa: o cartão fica travado ocupando WIP. É assim que o jogador aprende a ordenar o backlog.
- **Marcos de entrega.** Cada camada é um marco, com prazo próprio, mostrado na régua de dias do quadro.
  - O cliente paga a parcela do marco quando todos os cartões dele chegam em Pronto. Isso substitui o pagamento proporcional por cartão.
  - Marco atrasado reduz a parcela. A multa do contrato continua no prazo final.
- **Nem todo projeto.** O sistema acadêmico (primeiro contrato) continua sem mapa. O mapa entra a partir do portal, um conceito de cada vez, e os projetos grandes têm as três camadas.
- **Cascata como contraexemplo, não como regra.** As camadas dizem o que depende do quê, não que a camada inteira precisa terminar antes da próxima começar. Cartões de camadas diferentes andam juntos no quadro.

## Conceitos ensinados
- **Kanban:** gerir dependências e bloqueios, ordenar o backlog (reabastecimento), entregar em cadência (marcos), e o lead time por entrega.
- **Engenharia de Software:** dependência entre módulos e classes, arquitetura em camadas, acoplamento (cartão com muitas dependentes vira gargalo) e entrega incremental.

## Alternativas consideradas
- **Fases em cascata obrigatórias.** Rejeitada: ensina o contrário do Kanban.
- **Grafo livre com várias dependências por cartão.** Rejeitada por agora: o mapa fica ilegível e o jogo vira quebra-cabeça.
- **Só marcos, sem mapa.** Mais simples, mas perde a parte de "implementar classes" que o usuário pediu.

## Consequências esperadas
- **Dados:** os modelos de projeto (`ProjectTemplates`) ganham camada e dependência por cartão. `CardDef` ganha `layer` e `dependsOn`. A oferta guarda os marcos e o pagamento por marco (save com migração).
- **Regras:** `GameState` passa a ter a regra "conclui só depois da dependência" visível desde o começo e o fechamento de marco. `Contract.Settle` passa a pagar por marco.
- **UI:** o mapa (painel com caixas e setas), o selo "PRECISA DE" no cartão e os marcos na régua de dias.
- **Mentor:** uma fala nova quando o primeiro projeto com mapa aparece (ADR-0075).
- **Golden master:** muda quando os projetos ganharem dependências fixas. Será regravado com a explicação no commit.
