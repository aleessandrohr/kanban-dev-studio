# ADR-0056: Ferramentas que otimizam o quadro e fluxo enxuto sem Review e Deploy

- **Status:** Aceito; implementado em 14/11/2026 (beta.25)
- **Data:** 2026-11-14
- **Origem:** usuário ("ampliar a lista de ferramentas, mais dinâmico, com soluções mais reais que otimizam o trabalho no Kanban"; "remova as colunas review e deploy, ficam redundantes"; "simulação de prazo, mude o nome")
- **Substitui em parte:** [ADR-0049](ADR-0049-fluxo-dev-qa-cliente-e-tech-lead.md) (colunas Code Review e Deploy) e [ADR-0053](ADR-0053-ferramentas-estacoes-licencas-e-ia.md) (lista de ferramentas)
- **Relacionado a:** [ADR-0055](ADR-0055-porte-da-empresa.md)

## Contexto
O quadro da campanha tinha 7 colunas: Backlog, A Fazer, Desenvolvimento, Code Review, Testes, Pronto e Deploy. As etapas de revisão e de publicação duplicavam o trabalho de desenvolvimento sem decisão nova e deixavam o quadro mais difícil de ler.

As Ferramentas eram uma lista curta: 3 licenças e 2 melhorias. As licenças só serviam para liberar propostas, e nada mostrava o que cada compra mudava no trabalho.

## Decisão

### Fluxo enxuto
- A campanha usa 5 colunas: Backlog → A Fazer → Desenvolvimento → Testes → Pronto. O cliente revisa no Pronto a partir do 2º contrato, como antes.
- Os cartões do portal e do app passam a ter 2 etapas, Desenvolvimento e Testes.
- O que as colunas ensinavam vira ferramenta:
  - revisar código passa a ser a prática **Revisão por Pull Request**;
  - publicar sem susto passa a ser o **Pipeline de CI/CD**.
- A IA passa a correr o risco baixo quando a empresa tem a revisão por PR, em vez de depender da coluna de Code Review.
- A nuvem passa a ser pedida no portal e no app, que são publicados. O sistema acadêmico pede só o repositório.

### Catálogo
Os preços são do Normal e escalam com a dificuldade. O efeito vale em todo projeto depois de assinar ou comprar.

| Aba | Ferramenta | Tipo | Efeito no quadro | Conceito | Porte |
|---|---|---|---|---|---|
| Infra | Estações de trabalho | Compra | Teto da equipe | Capacidade | Teto 4, 6 e 8 pelo porte |
| Infra | Mesas ergonômicas | R$ 2.000 | Stamina cai 20% mais devagar | Ritmo sustentável | Pequena |
| Infra | Pipeline de CI/CD | R$ 3.500 | 40% menos etapas travadas (atraso) | Entrega contínua | Pequena |
| Infra | Ambiente de homologação | R$ 2.500 | 40% menos ajustes do cliente, 15% menos bugs | Validação antes da produção | Média |
| Licença | Repositório Git e CI | R$ 4 por pessoa/dia | Todo projeto pede | Controle de versão | Garagem |
| Licença | Hospedagem na nuvem | R$ 35/dia | Portal e app pedem | Entrega em produção | Garagem |
| Licença | Testes automatizados | R$ 25/dia | QA rende 15% a mais, 15% menos bugs; o app pede | Testes de regressão | Pequena |
| Licença | Análise estática de código | R$ 2 por pessoa/dia | 30% menos bugs | Qualidade na origem | Pequena |
| Licença | Monitoramento e alertas | R$ 40/dia | Bug que escapa chega diagnosticado: o conserto pula os Testes | Observabilidade | Grande |
| Prática | Wiki da equipe | R$ 800 | Trocar de cartão rende 75% em vez de 50% | Conhecimento compartilhado | Garagem |
| Prática | Revisão por Pull Request | R$ 2.000 | 30% menos bugs; IA com risco baixo | Code Review | Micro |
| Prática | Definição de Pronto | R$ 1.200 | 40% menos ajustes do cliente | Critério de aceite | Micro |
| Prática | Alerta de cartão parado | R$ 1.000 | Marca cartão pronto há 2 dias | Fluxo e gargalo | Micro |
| Prática | Previsão de entrega (Monte Carlo) | R$ 3.000 | Previsão no mural; antes se chamava "Simulação de prazo" | Previsão probabilística | Média |
| Prática | Diagrama de fluxo (CFD) | R$ 1.500 | CFD no resultado do projeto | Métricas de fluxo | Média |

Os efeitos de bug se multiplicam entre si. Com análise estática, PR e testes automatizados, a chance de bug fica em 0,70 × 0,70 × 0,85 ≈ 42% da original.

### Retorno durante e depois do projeto
- O jogo usa o mesmo sorteio para decidir o resultado com e sem a ferramenta. Assim ele sabe quando ela evitou um bug, um ajuste do cliente ou uma etapa travada.
- **Durante o jogo:** a frase aparece em verde no retorno da jogada ou do dia, por exemplo "O pipeline de CI/CD evitou que … travasse na integração".
- **No resultado da campanha:** a aba **Ferramentas e fluxo** mostra os bugs evitados, os ajustes evitados, as etapas que não travaram, os bugs já diagnosticados e os pontos de trabalho a mais. Com a ferramenta comprada, mostra também o CFD do projeto.

### Mural sem as ferramentas
O prazo e o valor das propostas saem da equipe "de mercado": as mesmas pessoas, sem ferramentas e sem licenças. Antes, a ferramenta encurtava o prazo da própria proposta e o ganho sumia. Agora o que ela economiza vira lucro de quem comprou.

### Tela
As Ferramentas ficam em 4 abas, Infraestrutura, Licenças, IA e Práticas do quadro, com um cartão por item. Cada cartão mostra ícone, nome, conceito, efeito, preço, quem pede e o porte que libera. A aba mostra quantos itens de cada grupo a empresa tem.

## Balanceamento conferido
O comando `dotnet run --project Tools/Simulator -- tools 40` simula 40 vezes a proposta no tamanho em cinco cenários:
- três júniores na microempresa;
- cinco pessoas na microempresa;
- cinco pessoas na grande empresa;
- cinco pessoas na grande empresa com o agente de IA;
- o Difícil com o assistente de IA.

Ele roda cada cenário só com as licenças obrigatórias, com cada ferramenta sozinha e com todas.

| Ferramenta | Resultado |
|---|---|
| CI/CD, mesas ergonômicas e Definição de Pronto | Se pagam em 2 a 4 projetos |
| Homologação | Se paga em 4 a 8 projetos |
| Revisão por PR | Se paga em 4 a 8 projetos sem IA |
| Todas juntas | Lucro maior em todos os cenários, de +R$ 520 a +R$ 3.560 por projeto |

- A primeira versão tirava 3% do rendimento do Dev com a revisão por PR. Como os pontos são inteiros, isso virava −14% para os júniores (7 × 0,97 = 6) e a ferramenta nunca se pagava. O custo dela ficou só no preço.
- O robô do simulador não liga a IA na daily nem troca de cartão. Por isso o ganho do PR junto com a IA e o ganho da wiki só aparecem com o jogador.
- Alerta, previsão e CFD só mostram informação e não mudam o lucro do robô.

O golden master do modo clássico continua 33/33. Sem ferramenta, o sorteio usa a chance original exata.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Ferramentas com efeito e retorno visível, quadro enxuto (escolhida) | Escolha real, conceito ligado a uma prática, quadro mais simples | Mais números para balancear |
| Manter Review e Deploy como colunas | Mostra todas as etapas do mundo real | Etapas sem decisão nova; quadro poluído |
| Ferramentas só como pré-requisito de proposta | Simples | Compra sem efeito, o jogador não sente a ferramenta |

## Consequências
- **Positivas:**
  - Cada compra muda o quadro de um jeito que se vê.
  - O retorno liga causa e efeito: a ferramenta evitou o bug.
  - O quadro da campanha ficou mais curto.
- **Negativas e custos:**
  - A coluna de Code Review e o bônus do Tech Lead nela saem da campanha. O Tech Lead continua acelerando o XP dos júniores (ADR-0051).
  - Projetos do portal e do app ficaram mais curtos, e o mural recalcula prazo e valor.
  - O caixa segue crescendo sem freio em campanhas longas, um problema anotado no ADR-0055.
