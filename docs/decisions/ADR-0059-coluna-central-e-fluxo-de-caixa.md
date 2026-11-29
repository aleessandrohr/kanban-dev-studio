# ADR-0059: Coluna central no escritório, Melhorias e fluxo de caixa

- **Status:** Aceito; implementado em 14/11/2026 (beta.28)
- **Data:** 2026-11-14
- **Origem:** usuário. Pedidos:
  - "deixar cada item desse em bloquinhos: a sala do projeto no meio, entre Dev e QA, com colunas e bloquinhos para visão geral, finanças, melhorias";
  - "melhorias, substituto de stack e processos";
  - "em finanças, entender mais o fluxo de caixa, com gráficos e orçamento";
  - "a estimativa de caixa deveria ser uma melhoria, mas balanceando para não ter curva de aprendizado alta nem coisas chatas".
- **Muda:** [ADR-0058](ADR-0058-menu-da-empresa-mesas-e-investidores.md) (onde se abre o menu) e [ADR-0057](ADR-0057-stack-e-processos-por-porte.md) (o nome)

## Decisão

### Coluna central
- A porta da sala do projeto sai da parede e vai para o meio do chão, entre Dev e QA.
- Embaixo da porta ficam quatro blocos: Visão geral, Finanças, Melhorias e Porte. Cada bloco mostra um resumo de duas linhas e fica amarelo quando algo pede atenção:
  - fôlego abaixo de 25 dias, dívida ou investidor à espera;
  - item liberado para comprar;
  - falta uma meta para o próximo porte.
- A placa do porte sai da parede, porque o bloco Porte a substitui. No lugar dela entra uma janela, que muda de cor com o porte.
- As áreas de Dev e QA estreitam: Dev de 760 para 560 e QA de 520 para 500. Assim a coluna cabe de 4:3 a 16:9.
- A decoração do chão se distribui nas faixas dos dois lados da coluna, em ordem de importância. Em tela estreita, o fim da lista fica de fora.
- O bloco do caixa no topo continua abrindo a Visão geral.

### Melhorias
"Stack e processos" passa a se chamar **Melhorias**: na aba, no bloco e nos textos.

### Finanças em três partes
- **Fluxo de caixa:**
  - caixa no fim de cada projeto em barras, começando pelo caixa inicial e guardando até 12 pontos;
  - demonstrativo do último projeto: valor do contrato, multa, custo, lucro, parte dos investidores, parcelas, abatimento de dívida e a variação real do caixa;
  - fôlego e despesa por dia.
- **Projetos:** o gráfico de receita, custo e prazo e o histórico em tabela.
- **Banco e investidores:** rodadas de investimento, empréstimos e o que está em aberto.

### Planejamento como melhoria
- A licença **Gestão financeira (ERP)** libera na Micro e custa R$ 8 por dia. Ela mostra em Finanças:
  - **Projeção do caixa nos próximos 4 projetos:** barras apagadas depois das reais, usando o lucro médio dos últimos 4 projetos sem a parte dos investidores, menos as parcelas e o abatimento da dívida. Mostra também em quantos projetos os empréstimos acabam.
  - **Orçamento de cada proposta do mural:** prazo, folha no prazo e quanto sobra, mais até quantos dias o valor paga a folha.
  - **Revisão em 23/11/2026.** O orçamento mostra o prazo contratual, o custo de salários e serviços ativos até o prazo e a margem prevista. O limite de semanas que o valor pagaria foi retirado da tela, pois podia ser confundido com o prazo.
- Sem a licença, a área mostra o que ela faria e um atalho para Melhorias.
- O básico (caixa, demonstrativo, fôlego e despesa) continua de graça. Assim o jogador novo não precisa de nada a mais para entender o caixa.

## Consequências
- Tudo o que é decisão de empresa sai do chão por um único lugar, a coluna central. Os lados ficam para as mesas e o cenário.
- O planejamento financeiro vira uma escolha de investimento em informação, como a Previsão de entrega (Monte Carlo) e o CFD. É barato e opcional.
- As contas ficam em `CashPlanning`, com testes em `CashPlanningTests`.
