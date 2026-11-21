# ADR-0083 — Campanha semanal

- **Status** — Adotado pelo desenvolvedor em 20/11/2026 para a campanha da beta.54.
- **Origem** — Pedido de usar semanas na execução e nas finanças, aproximar os contratos e salários do mercado e aumentar a capacidade de atribuição conforme a senioridade.
- **Relacionado** — ADR-0073, ADR-0077, ADR-0079 e ADR-0082. Os modos diários continuam com suas regras.

## Contexto e decisão

A campanha usa uma unidade de tempo. O escritório permite gerir equipe e ferramentas entre turnos. Encerrar semana resolve o trabalho atribuído, a folha, os serviços ativos, as parcelas e os juros de emergência. O jogador move os cartões manualmente. A última semana do prazo abre uma janela para entregar cartões prontos. Fechar o contrato nessa janela encerra a partida sem nova cobrança. O sinal continua em 30%. Se o projeto ficar incompleto, a multa é de 30% sobre a parcela do valor que ficou sem entrega.

Cada cartão tem um responsável. Júnior tem um espaço de atribuição, pleno e sênior têm dois, Tech Lead tem três. Uma pessoa divide sua capacidade semanal entre as tarefas. Cada cartão adicional consome 10% de capacidade pela troca de contexto. O quadro calcula WIP por área a partir das vagas de atribuição. O café reduz em 20% a capacidade da semana e recupera energia e moral. O diário grava as ações da campanha no novo formato de save e continua sendo usado para reconstruir o projeto.

## Calibração

- **Salários** — A base de desenvolvimento e o recorte de QA da pesquisa voluntária de 2026 foram convertidos pela convenção de quatro semanas, com arredondamento para R$ 25. Júnior no Normal custa R$ 1.275 em Desenvolvimento e R$ 1.200 em QA. A folha inicial de referência é de R$ 3.750. [Pesquisa Código Fonte TV](https://pesquisa.codigofonte.com.br/2026) · [Recorte QA](https://pesquisa.codigofonte.com.br/2026/area/qa)
- **Melhorias** — A compra de implantação usa frações da folha de um profissional pleno. Serviços têm valores semanais fixos baseados nos planos publicados. O câmbio de R$ 5,50 por dólar é uma escolha de balanceamento. O nobreak inicial custa R$ 500. [GitHub](https://github.com/pricing) · [GitHub Copilot](https://docs.github.com/en/billing/concepts/product-billing/github-copilot-licenses) · [Atlassian](https://www.atlassian.com/en/software/jira/pricing) · [Vercel](https://vercel.com/pricing) · [Figma](https://www.figma.com/pricing/) · [Intelbras](https://loja.intelbras.com.br/nobreak-xnb-neo-600v-bivolt-intelbras/p)
- **Prazo** — O tamanho funcional, as dependências e a capacidade variam por equipe. As referências de mercado ajudam a definir a ordem de grandeza. Os cenários iniciais do plano foram de 3–6 semanas para sistema acadêmico pequeno, 6–12 para portal, 8–16 para app e 12–24 para implantação com integrações. Essas faixas são hipóteses de escopo. No jogo, as ofertas estimam turnos com a equipe real e sementes fixas, variando escopo, folga e margem por proposta. A estimativa usa 48 simulações por combinação e tem teto de 24 semanas. A primeira Segura tem quatro semanas, reservando uma para desenvolver e três passagens pelo QA. No Pesadelo ela tem uma semana a mais. [ISBSG](https://www.isbsg.org/wp-content/uploads/2025/04/Short-Paper-2025-04-Analysis-of-Velocity-Speed-of-Delivery-through-Time.pdf) · [GOV.UK — descoberta](https://www.gov.uk/service-manual/agile-delivery/how-the-discovery-phase-works) · [GAO](https://www.gao.gov/assets/d24105506.pdf)

## Conceitos ensinados

Vazão depende da capacidade e dos gargalos. Atribuir mais de um cartão pode usar sobras da semana, mas acrescenta custo de troca. Encerrar a semana torna visíveis o avanço, o custo e os impedimentos. Um contrato mais complexo precisa remunerar o risco e o tempo de equipe que ocupa.

## Consequências

A beta semanal inicia uma nova empresa. Os arquivos de campanhas anteriores ficam preservados. O protocolo acadêmico usa os modos diários existentes. A revisão completa do tour depende da validação do fluxo semanal. A situação das verificações fica no [plano de revisão](../plans/ajustes-parte-7.md).
