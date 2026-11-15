# Ajustes, parte 2: escritório, economia e equipe

Pedido do usuário em 14/11/2026, a partir da tela do escritório. Cada parte é um commit com ADR, testes EditMode, golden master igual e build. As decisões marcadas como "padrão" são propostas e podem ser ajustadas na revisão.

Decisões do usuário: previsão do mural só no Fácil; colunas novas liberadas aos poucos (curva de conceitos).

## Situação
| Parte | Assunto | Situação |
|---|---|---|
| A | Mural: previsão só no Fácil, balanceamento por tipo de proposta, risco por proposta, cartão mais claro | Feita (beta.16, [ADR-0047](../decisions/ADR-0047-mural-valor-e-risco-por-proposta.md)) |
| B | Ranking duplo (reputação e valor de mercado) e concorrentes com nomes parecidos com gigantes de tecnologia | Feita (beta.17, [ADR-0048](../decisions/ADR-0048-ranking-de-reputacao-e-valor.md)) |
| C | Papéis Dev, QA e Tech Lead; fluxo Desenvolvimento → Code Review → Testes (QA) → Pronto (cliente revisa) → Deploy | Feita (beta.18, [ADR-0049](../decisions/ADR-0049-fluxo-dev-qa-cliente-e-tech-lead.md)) |
| D | Banco como central financeira, com empréstimos em opções e parcelas | Feita (beta.19, [ADR-0050](../decisions/ADR-0050-banco-financas-e-emprestimos.md)) |
| E | RH: equipe inicial de 3 júniores, XP por etapa, promoção com bônus, rescisão pela senioridade, candidatos com salário pedido, propostas pela equipe | Feita (beta.20, [ADR-0051](../decisions/ADR-0051-rh-xp-promocao-e-propostas-pela-equipe.md)) |
| F | Objetos do cenário clicáveis (banco, RH, mural, porta, servidor, estante, café), equipe andando com balões, servidor e recepção no menu | Feita (beta.21, [ADR-0052](../decisions/ADR-0052-objetos-do-cenario-e-equipe-andando.md)) |
| H | Trilha sonora original gerada no jogo (menu, escritório, quadro e tensão no fim do prazo), volume da trilha nas opções e 9 efeitos novos | Feita (beta.23, [ADR-0054](../decisions/ADR-0054-trilha-sonora-e-efeitos.md)) |
| I | Pesquisa de mecânicas de jogos de gestão de estúdio (Game Dev Tycoon e outros) para aprofundar o jogo | Feita ([relatório](../pesquisa/reports/Mecânicas%20de%20jogos%20de%20estúdio.md)) |
| G | Ferramentas: estações de trabalho, licenças por projeto, plano de IA, melhorias do quadro (simulação de prazo, alerta de cartão parado) | Feita (beta.22, [ADR-0053](../decisions/ADR-0053-ferramentas-estacoes-licencas-e-ia.md)) |
| J | Porte da empresa (garagem → Big Tech) com metas que liberam conteúdo, escritório que muda com o porte, banco e RH à esquerda e o resto à direita, modo desenvolvedor | Feita (beta.24, [ADR-0055](../decisions/ADR-0055-porte-da-empresa.md)) |
| K | Ferramentas que otimizam o quadro (15 itens em abas, efeito e retorno visível, CFD), fluxo sem Review e Deploy, "Previsão de entrega (Monte Carlo)" | Feita (beta.25, [ADR-0056](../decisions/ADR-0056-ferramentas-que-otimizam-o-quadro.md)) |
| L | Stack e processos: estações automáticas por porte, itens novos em todas as abas em todo porte, essenciais já inclusos, placa clicável | Feita (beta.26, [ADR-0057](../decisions/ADR-0057-stack-e-processos-por-porte.md)) |
| M | Menu da empresa (visão geral, finanças, stack, porte) no topo, cenário só decorativo que cresce com o porte, RH nas mesas com perfil, vaga paga, traços e entrevista, investidores por porte | Feita (beta.27, [ADR-0058](../decisions/ADR-0058-menu-da-empresa-mesas-e-investidores.md)) |
| N | Coluna central (porta e blocos do menu) entre Dev e QA, Melhorias no lugar de Stack e processos, Finanças com fluxo de caixa e demonstrativo, ERP com projeção e orçamento | Feita (beta.28, [ADR-0059](../decisions/ADR-0059-coluna-central-e-fluxo-de-caixa.md)) |
| O | Visão geral como quadro na parede, topo limpo, menus separados para Finanças, Melhorias e Porte | Feita (beta.29, [ADR-0060](../decisions/ADR-0060-visao-geral-na-parede-e-menus-separados.md)) |
| P | Blocos de Finanças, Melhorias e Porte na parede, porta no centro, equipe entrando e saindo pela porta | Feita (beta.30, [ADR-0061](../decisions/ADR-0061-porta-no-centro-e-equipe-entrando.md)) |
| Q | Quadro sem daily: resumo do fim do dia, equipe que se escala sozinha, WIP pelo tamanho da equipe, menu de ações da pessoa (hora extra, folga, IA), dependências escondidas | Feita (beta.31, [ADR-0062](../decisions/ADR-0062-equipe-se-escala-acoes-e-dependencias.md)) |
| R | Avisos no canto com páginas, evento em janela no estilo do mural, nome da empresa e ritmo na barra, escala ao encerrar o dia, moral por pessoa, rendimento como média de stamina e moral, opções do evento explicadas e sem custo, quem fez o quê no fim do dia, hora extra automática, faltas e férias, IA da empresa, perfil igual ao do escritório | Feita (beta.32, [ADR-0063](../decisions/ADR-0063-avisos-no-canto-hora-extra-automatica-e-moral-por-pessoa.md)) |

## A. Mural
- `forecastVisible` só no Fácil.
- Valor da proposta calculado pelo custo da equipe: folha do dia × prazo × margem. Padrão: segura 1,15; no tamanho 1,6; ambiciosa 2,2. A reputação continua aumentando o valor até 50%.
- Risco por proposta, não só pela dificuldade: a chance de contratempo e de bug é multiplicada por 0,5 (segura), 1,0 (no tamanho) e 1,6 (ambiciosa). O cartão mostra RISCO BAIXO, MÉDIO ou ALTO.
- Cartão em blocos: cliente e projeto; escopo (cartões, prazo, colunas); pagamento (valor, sinal, multa); custo de salários no prazo e lucro se entregar (conta simples, aparece em toda dificuldade); previsão por simulação só no Fácil.

## B. Ranking
- Duas abas: REPUTAÇÃO e VALOR DE MERCADO. Valor = caixa − dívida + 500 × reputação.
- Concorrentes com nomes que lembram gigantes de tecnologia, com letras trocadas (estilo "Somy"). Nada de logo ou marca real; nomes registrados no ADR. Antes de publicar, revisar se algum nome fica perto demais da marca original.

## C. Papéis e colunas
- Especialidades: Dev e QA (os "testes" viram QA). Tech Lead é um cargo para sênior: revisa mais rápido, dá XP extra a juniores no mesmo projeto e custa mais.
- Desenvolvimento e Code Review são trabalho de Dev; Testes é trabalho de QA.
- Curva: 1º projeto Desenvolvimento → Code Review → Testes → Pronto; a partir do 2º, o cliente revisa no Pronto (evento: aceitar, pedir ajuste que volta como retrabalho, ou pedir mudança que vira cartão novo pago à parte); a partir do 3º, Deploy depois do Pronto.
- A Partida rápida, o tutorial e o golden master continuam com o quadro atual.

## D. Banco
- Painel com caixa, dívida, juros, folha por dia e o histórico por projeto (receita, custo, lucro).
- Empréstimo em três opções (valor, juros, número de parcelas); a parcela sai no fim de cada projeto. O crédito de emergência continua.

## E. RH
- Equipe inicial: 3 juniores (2 Dev e 1 QA). Folha menor; as propostas se ajustam porque o valor sai da folha.
- XP por cartão entregue e por projeto; níveis de XP para virar pleno, sênior e Tech Lead.
- Promover custa um bônus único e aumenta o salário. Demitir custa dias de salário por senioridade (padrão: júnior 5, pleno 10, sênior 15, Tech Lead 20).
- Candidatos por rodada com senioridade, especialidade e salário pedido.

## G. Ferramentas e upgrades
- Menu de ferramentas da empresa, aberto por um objeto do escritório.
- Assentos: cada vaga de pessoa exige uma estação comprada (mesa e notebook). Contratar além das estações não é possível; isso dá sentido ao caixa entre projetos.
- Licenças: alguns projetos pedem uma ferramenta (por exemplo, repositório com CI, ferramenta de testes, nuvem para Deploy). A licença é despesa mensal da empresa, cobrada por dia de projeto como a folha.
- IA: a empresa escolhe o plano de IA (nenhum, assistente de código, agente). Cada um tem custo por pessoa, ganho de ritmo e risco de bug sem revisão; o efeito existente (ADR-0037) passa a depender dessa escolha.
- Upgrades do quadro: por exemplo métricas de fluxo (CFD, tempo de ciclo), automação de mover cartão, alertas de WIP. Cada um liga uma informação ou ajuda no quadro.
- Antes de implementar: pesquisar ferramentas e preços de referência do mercado para manter os números verossímeis, e registrar num ADR.
- Primeira pesquisa (14/11/2026, fontes secundárias, conferir antes do ADR):
  - Assistente de IA por pessoa: GitHub Copilot Business cerca de US$ 19/mês; Cursor Teams cerca de US$ 32 a 40/mês, com créditos de uso por cima.
  - Gestão e repositório: Jira Standard cerca de US$ 9,70 por pessoa/mês (preço de outubro de 2026); GitHub Team cerca de US$ 4 por pessoa/mês, com Issues, Actions (CI) e Code Review.
  - Efeito da IA (relatório DORA 2025, cerca de 5.000 profissionais): mais vazão, mas pior estabilidade da entrega; o ganho depende de feedback rápido e boas práticas. Isso sustenta a regra do jogo: IA acelera, e sem revisão e testes vira retrabalho.
  - Fontes: <https://dupple.com/learn/github-copilot-vs-cursor>, <https://www.resolution.de/post/jira-pricing-plans/>, <https://costbench.com/compare/jira-vs-github/>, <https://cloud.google.com/blog/products/ai-machine-learning/announcing-the-2025-dora-report>, <https://www.infoq.com/news/2025/09/dora-state-of-ai-in-dev-2025>

## F. Cenário
- Banco, RH, mural, sala do projeto e café viram objetos do escritório para clicar, com destaque ao passar o mouse.
- Devs andam entre mesas, café e quadro, com balões curtos. A tela inicial ganha mais objetos de empresa (recepção, servidor, quadro de metas).
