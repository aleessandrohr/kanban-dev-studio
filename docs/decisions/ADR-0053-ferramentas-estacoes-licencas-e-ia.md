# ADR-0053: Ferramentas da empresa: estações, licenças, plano de IA e melhorias do quadro

- **Status:** Aceito; implementado em 14/11/2026 (ajustes, parte 2G)
- **Data:** 2026-11-14
- **Origem:** usuário ("a companhia ter upgrades e a pessoa podendo fazer isso para liberar mais assento de dev [...] pra determinados projetos necessário licensa de software x e isso tem um custo a ser mantido [...] a empresa libera o uso de IA pagando x valor [...] às vezes até upgrade no kanban também")
- **Relacionado a:** [ADR-0035](ADR-0035-salario-e-custo-do-dia.md), [ADR-0037](ADR-0037-ia-no-desenvolvimento.md), [ADR-0047](ADR-0047-mural-valor-e-risco-por-proposta.md), [ADR-0051](ADR-0051-rh-xp-promocao-e-propostas-pela-equipe.md), [ADR-0052](ADR-0052-objetos-do-cenario-e-equipe-andando.md)

## Contexto
Entre projetos, o caixa só servia para contratar e pagar dívida. A IA ficava liberada sozinha a partir do 3º contrato, com um único jeito de usar. O custo fixo do dia (`officeCostPerDay`, ADR-0035) existia, mas valia zero.

## Decisão
O servidor do escritório abre o painel **Ferramentas da empresa**. Tudo se decide entre projetos. Os preços são do Normal e acompanham os salários da dificuldade.

- **Estações de trabalho:**
  - A empresa começa com 3 estações (mesa e notebook), uma por pessoa da equipe inicial.
  - Sem estação livre, não dá para contratar.
  - A primeira estação nova custa R$ 1.500. Cada uma depois custa 15% a mais, até 8, o máximo da equipe.
- **Licenças:** despesa por dia de projeto, somada ao custo do dia, como a folha.

| Licença | Preço | Quem pede | Efeito |
|---|---|---|---|
| Repositório e CI | R$ 4 por pessoa/dia | Todo projeto (já vem assinada) | Code Review e integração contínua |
| Nuvem para Deploy | R$ 35/dia | Projetos com Deploy (3º contrato em diante) | Servidor de produção |
| Testes automatizados | R$ 25/dia | Projetos de app | QA rende 15% a mais nas colunas de Testes |

  Projeto que pede licença não assinada não pode ser aceito: o botão do mural diz qual licença falta. Licença assinada e não usada continua custando, então vale cancelar.
- **Plano de IA:** o efeito de ADR-0037 passa a depender da escolha. A IA só vale a partir do 3º contrato. A licença é cobrada por dia de cada pessoa que liga a IA na daily.

| Plano | Licença | Dev | Testes | Bug sem Code Review | Bug com Code Review |
|---|---|---|---|---|---|
| Sem IA | — | 100% | 100% | ×1 | ×1 |
| Assistente de código | R$ 20/dia | 130% | 110% | ×1,5 | ×1,05 |
| Agente de IA | R$ 50/dia | 170% | 130% | ×2,2 | ×1,2 |

- **Melhorias do quadro**, compradas uma vez:
  - **Simulação de prazo (R$ 3.000):** mostra no mural a previsão por simulação (Monte Carlo) em qualquer dificuldade. Antes, só o Fácil tinha.
  - **Alerta de cartão parado (R$ 1.000):** marca no quadro o cartão pronto há 2 dias sem ninguém puxar.
- **Saves antigos:**
  - recebem uma estação por pessoa e o repositório assinado;
  - depois do 2º contrato, recebem também o assistente de IA, que equivale à IA de antes.
- A Partida rápida, o tutorial e o golden master não mudam.

## Referências de mercado
Pesquisa de 14/11/2026, em fontes secundárias. Os preços do jogo estão na escala da economia do jogo, não convertidos.
- **Assistente de IA por pessoa:** o GitHub Copilot Business custa cerca de US$ 19/mês. O Cursor Teams fica entre US$ 32 e 40/mês, com créditos de uso por cima.
- **Gestão e repositório:**
  - Jira Standard: cerca de US$ 9,70 por pessoa/mês.
  - GitHub Team: cerca de US$ 4 por pessoa/mês, com Issues, Actions (CI) e Code Review.
- **Efeito da IA:** o relatório DORA 2025 (cerca de 5.000 profissionais) mostra mais vazão e pior estabilidade da entrega. O ganho depende de feedback rápido e de boas práticas. Por isso, no jogo, o agente rende mais e erra mais sem Code Review.
- **Fontes:**
  - <https://dupple.com/learn/github-copilot-vs-cursor>
  - <https://www.resolution.de/post/jira-pricing-plans/>
  - <https://costbench.com/compare/jira-vs-github/>
  - <https://cloud.google.com/blog/products/ai-machine-learning/announcing-the-2025-dora-report>
  - <https://www.infoq.com/news/2025/09/dora-state-of-ai-in-dev-2025>

## Conceito de Kanban
- **Custo de manter o sistema:** ferramenta é despesa recorrente e entra no custo do dia. Projeto longo paga mais licença.
- **Qualidade embutida:** a IA forte só compensa com Code Review e testes. Sem eles, vira retrabalho (bugs).
- **Previsão probabilística:** a simulação de prazo mostra a previsão Monte Carlo como uma ferramenta que se compra, não como mágica.
- **Fluxo parado:** o alerta de cartão parado torna visível o tempo de espera, que é o desperdício que o Kanban procura.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Licença como despesa por dia de projeto (escolhida) | Usa o custo do dia que já existe e aparece nas propostas | Não cobra entre projetos |
| Licença mensal entre projetos | Mais real | O jogo não tem calendário entre projetos |
| Métricas de fluxo como melhoria paga | Rende uma compra a mais | Tira do jogo base o ciclo médio e a vazão, que ensinam Kanban |
| Diagrama de fluxo cumulativo (CFD) | Ferramenta real de Kanban | Pede histórico por dia e um gráfico novo; fica para depois |

## Consequências
- **Positivas:** o caixa ganha decisões entre projetos: estação, licença, IA e melhoria.
- **Negativas e custos:**
  - A primeira contratação passa a custar a estação mais a semana de salário.
  - Esquecer de assinar a nuvem bloqueia as propostas com Deploy até assinar.
  - Os números serão revistos depois de rodadas com pessoas.
