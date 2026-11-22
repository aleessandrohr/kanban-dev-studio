# Proposta educativa

Base de todas as decisões da reformulação: o jogo continua sendo sobre Kanban. Modos de jogo: [ADR-0028](../decisions/ADR-0028-modos-tutorial-campanha-e-avulso.md). Idioma e validação: [ADR-0029](../decisions/ADR-0029-idioma-e-validacao.md).

Referências que o projeto segue:
- **Paper no template SBC** (`github.com/cezarlamann/sbc-latex-template`, já em `t2-p2-kanban-game/paper/main.tex`). Vale para o artigo, não para o software, mas toda mecânica nova precisa caber nas seções do paper (O jogo, Arquitetura e processo, Validação) e ser avaliável.
- **GameES** (Medeiros et al., SBIE 2013): as perguntas Q1–Q8 viraram os requisitos RF-01 a RF-08. A reformulação não pode quebrar nenhum deles; a tabela abaixo diz onde cada um passa a morar.

| Q | Requisito atual | Como fica na reformulação |
|---|---|---|
| Q1 Regras × objetivos | Regras do Kanban são as regras do jogo | Mantém; cada projeto acrescenta políticas explícitas (DoD por coluna, classes de serviço) |
| Q2 Motivação | Pontos, estrelas, medalhas | Soma campanha, ranking, contratações, mural |
| Q3 Maneira de aprender | Aprender errando, sem tutorial longo | Tutorial curto e contextual na primeira vez de cada conceito; o resto continua sendo errar com explicação |
| Q4 Incentivo a estudar | Jogar de novo | Refazer projeto, falência e recomeço, desafio em dificuldade maior |
| Q5 Confiança | HUD com métricas | Métricas crescem por projeto: ciclo, vazão, depois envelhecimento e fluxo cumulativo; previsão no mural |
| Q6 Compreensão | Resultado por conceito | Mantém por projeto; histórico mostra evolução por conceito entre projetos |
| Q7 Apoio | Botão de dica | Mantém; dica também no mural, na janela do evento e nos avisos do fim do dia |
| Q8 Relação com o já visto | Tarefas de software reais | Clientes e projetos reais de software (app, sistema, site) |

## Práticas do Kanban e onde cada ideia ensina

| Prática do Kanban | No jogo hoje | O que a reformulação acrescenta |
|---|---|---|
| Visualizar o fluxo | Quadro e colunas | Escritório (ideia 6) mostrando quem trabalha no quê; bloqueios visíveis |
| Limitar o WIP | Limite por coluna | Capacidade por dev e senioridade (ideia 9) |
| Gerenciar o fluxo | Puxar cartão pronto | WIP pelo tamanho da equipe: o gargalo aparece na área com menos gente; a equipe se escala sozinha e quem sobra ajuda em par (ADR-0062) |
| Gerenciar impedimentos | Ler a dependência no cartão e esperar o pré-requisito chegar a Pronto | A tentativa bloqueada retira 25 pontos e o log indica a tarefa necessária. A semana e o caixa seguem iguais (ADR-0085 e ADR-0090). |
| Políticas explícitas | Regras no briefing | Definição de pronto por coluna, colunas novas (Code Review, Deploy) |
| Ciclos de feedback (cadências) | Fim do dia, tela final | Resumo do fim do dia nos dias com problema (ADR-0062); reunião de reabastecimento = mural; revisão de entrega = fim de projeto; retrospectiva = resultado por conceito |
| Melhorar em colaboração | Jogar de novo | Entre projetos: mudar políticas, contratar, treinar |
| Classes de serviço | Urgente, crítico e data fixa | O prazo original fixa a multa pelas entregas pendentes. A prorrogação tem um limite final e custo de operação. [ADR-0093](../decisions/ADR-0093-prorrogacao-de-contrato.md) |
| Métricas e previsão | Ciclo, vazão | Previsão pelo throughput no mural ([ADR-0023](../decisions/ADR-0023-mural-de-propostas.md)), lei de Little, custo do atraso em reais (salários, juros) |
| Ritmo sustentável | Energia e moral atravessam contratos | O aviso de férias e a exaustão ajudam a planejar capacidade semanal sem depender de hora extra na campanha (ADR-0090). |
| Qualidade embutida | Bugs por risco | IA (ideia 8): acelera, mas sem revisão e teste gera retrabalho; o QA reprova o cartão com defeito e ele volta com retrabalho, mais barato que o bug em produção (ADR-0064) |

Regra para aceitar uma mecânica nova: ela precisa aparecer numa linha desta tabela. Se não ensina nada de fluxo, fica para depois ou sai.

Na campanha semanal, o botão **Fluxo** reúne as quatro métricas no quadro. WIP e vazão ajudam a decidir se cabe puxar trabalho. Idade do item e tempo de ciclo ajudam a investigar espera e gargalos. A falta parcial e as férias mudam a capacidade disponível e dão contexto a essa decisão. O resultado mantém uma devolutiva por conceito observado. O café integra a animação do escritório e do quadro. [ADR-0089](../decisions/ADR-0089-pontuacao-e-equipe-semanal.md).

## Tutoriais e regras

- Cada conceito entra uma vez, no projeto que o apresenta: 1 tela curta de explicação, 1 ação guiada, depois jogo livre com erro explicado. Nada de tutorial longo no começo (preserva Q3).
- Na campanha, Téo explica **PRECISA DE** quando o quadro mostra a primeira dependência pendente. A fala orienta a puxar outro cartão enquanto o pré-requisito não chega a Pronto. Eventos com escolha deixam uma semana livre para aplicar o feedback no quadro. [ADR-0094](../decisions/ADR-0094-mentor-e-ritmo-dos-eventos.md).
- Quem explica é um personagem fixo, em caixa de diálogo estilo RPG (ideia 4). É a peculiaridade do jogo e o mesmo formato serve para eventos.
- As políticas ficam sempre visíveis no quadro (cabeçalho da coluna), não só no briefing.
- Tutorial pode ser pulado e reaberto pelo menu.

## Preparar para distribuição sem perder o lado educativo

- Modos: Tutorial com mentor, Campanha e Avulso (ADR-0028); o Avulso garante partidas comparáveis para a validação.
- Itens que uma loja exige e o jogo ainda não tem: save (ideia 5), menu de opções (áudio, tela), créditos e licenças (ideia 14), número de versão, textos fora do código (só pt-BR por enquanto, ADR-0029), política de privacidade (o jogo não coleta dados).
- Conteúdo em dados (`PhaseConfig` e afins) para novos projetos entrarem sem mudar código.

## Validação da nova versão
- Q1–Q8 do GameES (comparável com a versão anterior) + MEEGA+ + pré/pós-teste curto de Kanban, no modo Avulso ([ADR-0029](../decisions/ADR-0029-idioma-e-validacao.md)).
