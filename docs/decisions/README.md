# Registros de decisão (ADRs)

Cada decisão estrutural vira um arquivo `ADR-NNNN-<titulo>.md` com o [template](ADR-0001-template.md). Nova decisão usa o próximo número livre.

- **ADR-0002 a ADR-0020:** decisões da Fase 1 (P2/T3), convertidas do antigo `DECISIONS.md` (KF-001 a KF-019; KF-NNN = ADR-(NNN+1)).
- **ADR-0021 em diante:** reformulação ([plano](../plans/reformulacao.md)).

## Campanha atual

| Assunto | Referência em vigor | Histórico afetado |
|---|---|---|
| Fundação e progressão | [0103](ADR-0103-progressao-pelo-porte-e-leitura-da-campanha.md) | A campanha começa na Startup. Porte e propostas determinam o desafio. Substitui em parte [0022](ADR-0022-dificuldade-define-a-campanha.md), [0045](ADR-0045-menu-e-saves-da-campanha.md) e [0101](ADR-0101-um-dev-por-tarefa-complexidade-e-projetos-por-setor.md). |
| Calendário, custos e atribuição | [0083](ADR-0083-campanha-semanal.md) | A campanha usa semanas. Modos e cenários próprios têm regras específicas. |
| Capacidade e disponibilidade | [0104](ADR-0104-capacidade-semanal-nos-perfis.md) | Escritório e Kanban usam a mesma capacidade semanal. A falta parcial é revelada na abertura da semana. |
| Propostas e prazo | [0095](ADR-0095-preco-pelo-escopo-e-aditivo.md) e [0098](ADR-0098-o-porte-exige-uma-equipe-a-altura.md) | Preço pelo escopo, prazo pelo mercado do porte e opções de menor a maior risco. |
| Dependências e fases | [0106](ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md), [0092](ADR-0092-escopo-das-fases.md) e [0093](ADR-0093-prorrogacao-de-contrato.md) | Contratos novos mostram o escopo inteiro. Contratos antigos em fases avançam no próprio quadro. As dependências aparecem nos cartões. |
| Escritório e entrada no projeto | [0061, revisão da linha 1.0](ADR-0061-porta-no-centro-e-equipe-entrando.md#revisão-da-linha-10) | Copa e Descanso ocupa o centro do escritório. Aceitar uma proposta no Mural abre o quadro. |
| Introdução e eventos | [0094](ADR-0094-mentor-e-ritmo-dos-eventos.md) | O mentor explica a primeira dependência visível. Eventos de decisão têm intervalo. |
| Histórico e caixa | [0106](ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md), [0105](ADR-0105-evolucao-de-caixa-e-reputacao.md) e [0102](ADR-0102-menos-e-mais-sem-banco-sem-moral.md) | Ranking por reputação e caixa. A Visão geral abre uma janela com caixa, custos, entregas, reputação e planejamento para todas as empresas. A janela Progresso reúne Portes e Marcos. |
| Saves, testes e builds | [0100](ADR-0100-saves-validacao-e-builds.md) | Substitui as migrações antigas de [0045](ADR-0045-menu-e-saves-da-campanha.md) e [0046](ADR-0046-nome-kanban-dev-studio.md). |
| Equipe, complexidade e projetos | [0101](ADR-0101-um-dev-por-tarefa-complexidade-e-projetos-por-setor.md) | Um cartão por pessoa (substitui o WIP por vagas da [0062](ADR-0062-equipe-se-escala-acoes-e-dependencias.md)), escada de senioridade, complexidade C1–C5, projetos por setor e builds em `Documents\Unity\Kanban\Builds`. |
| Economia, risco e melhorias | [0102](ADR-0102-menos-e-mais-sem-banco-sem-moral.md) | Sem moral nem capacidade de mercado; multa e risco pelo porte, melhorias que se substituem por nível e contratos de até 52 semanas. |

## Fase 1 (P2/T3)
| ADR | Decisão |
|---|---|
| [0002](ADR-0002-p2-e-t3-como-uma-entrega-unica.md) | P2 e T3 como uma entrega única |
| [0003](ADR-0003-requisitos-a-partir-das-respostas-q1-q8.md) | Requisitos a partir das respostas Q1–Q8 |
| [0004](ADR-0004-arquitetura-em-camadas-com-nucleo-puro.md) | Arquitetura em camadas com núcleo puro |
| [0005](ADR-0005-sem-primetween-tween-proprio.md) | Sem PrimeTween; tween próprio |
| [0006](ADR-0006-sem-object-pooling.md) | Sem object pooling |
| [0007](ADR-0007-ugui-com-text-e-fontes-dinamicas.md) | UGUI com `Text` e fontes dinâmicas |
| [0008](ADR-0008-identidade-visual-quadro-de-producao.md) | Identidade visual "quadro de produção" |
| [0009](ADR-0009-regras-e-numeros-da-fase-1.md) | Regras e números da Fase 1 |
| [0010](ADR-0010-verificacao-do-build-por-linha-de-comando.md) | Verificação do build por linha de comando |
| [0011](ADR-0011-formulario-e-paper-sem-resultados-inventados.md) | Formulário e paper sem resultados inventados |
| [0012](ADR-0012-webgl-como-alvo-principal.md) | WebGL como alvo principal |
| [0013](ADR-0013-builds-numa-copia-do-projeto-quando-o-editor-esta.md) | Builds numa cópia do projeto quando o Editor está aberto |
| [0014](ADR-0014-recompensas-por-organizacao-do-quadro.md) | Recompensas por organização do quadro |
| [0015](ADR-0015-dificuldades-facil-normal-e-dificil.md) | Dificuldades Fácil, Normal e Difícil |
| [0016](ADR-0016-modo-pesadelo.md) | Modo Pesadelo |
| [0017](ADR-0017-colunas-com-rolagem-em-vez-de-pilha-comprimida.md) | Colunas com rolagem em vez de pilha comprimida |
| [0018](ADR-0018-arquivos-do-webgl-com-nome-pelo-conteudo.md) | Arquivos do WebGL com nome pelo conteúdo |
| [0019](ADR-0019-atraso-de-etapa-e-bug-depois-da-entrega-por-dificu.md) | Atraso de etapa e bug depois da entrega por dificuldade |
| [0020](ADR-0020-equipe-em-pixel-art-ligada-ao-wip.md) | Equipe em pixel art ligada ao WIP |

## Reformulação
| ADR | Decisão |
|---|---|
| [0021](ADR-0021-campanha-de-projetos.md) | Campanha de projetos em vez de partida única |
| [0022](ADR-0022-dificuldade-define-a-campanha.md) | Dificuldade fica e define as regras da campanha |
| [0023](ADR-0023-mural-de-propostas.md) | Mural de propostas com previsão de capacidade |
| [0024](ADR-0024-contrato-com-sinal.md) | Contrato com sinal, pagamento parcial e devolução |
| [0025](ADR-0025-banco-emprestimo-e-juros.md) | Banco com limite de crédito e juros por dia |
| [0026](ADR-0026-falencia-definitiva.md) | Falência definitiva |
| [0027](ADR-0027-ranking-de-mercado.md) | Ranking de mercado |
| [0028](ADR-0028-modos-tutorial-campanha-e-avulso.md) | Modos Tutorial, Partida rápida (Clássico) e Campanha |
| [0029](ADR-0029-idioma-e-validacao.md) | Só português, textos fora do código e validação com MEEGA+ |

## Reformulação: ideias avaliadas na Fase 2 (aceitas em 12/11/2026)
| ADR | Decisão | Ideia | Fase |
|---|---|---|---|
| [0030](ADR-0030-dev-como-entidade.md) | Dev como entidade atribuída a cartões | base de 1, 2, 9–12 | 6 |
| [0031](ADR-0031-realocacao-e-especialidade.md) | Realocação entre Desenvolvimento e Testes, com especialidade | 1 | 6 |
| [0032](ADR-0032-senioridade.md) | Senioridade dos devs | 9 | 6 |
| [0033](ADR-0033-stamina-e-hora-extra.md) | Stamina, descanso e hora extra | 12 | 7 |
| [0034](ADR-0034-moral-da-equipe.md) | Moral da equipe | 10 | 7 |
| [0035](ADR-0035-salario-e-custo-do-dia.md) | Salário e custo do dia | 11 | 7 |
| [0036](ADR-0036-daily.md) | Daily no início de cada dia | 2 | 7 |
| [0037](ADR-0037-ia-no-desenvolvimento.md) | IA no desenvolvimento | 8 | 10 |
| [0038](ADR-0038-caixa-de-dialogo.md) | Caixa de diálogo estilo RPG | 4 | 9 |
| [0039](ADR-0039-escritorio.md) | Escritório em duas etapas | 6 | 8 e 11 |
| [0040](ADR-0040-storage-e-save.md) | Storage no navegador e arquivo no Windows | 5 | 5 |
| [0041](ADR-0041-historico-e-conquistas.md) | Histórico de partidas e conquistas | 3 | 5 |
| [0042](ADR-0042-creditos.md) | Tela de créditos | 14 | 5 |
| [0043](ADR-0043-escritorio-como-hub.md) | Escritório 2D como hub da campanha | 6 | 6.5 |
| [0044](ADR-0044-preparacao-para-distribuicao.md) | Versão, opções, privacidade, textos em tabela e arte do escritório | 6 | 11 |
| [0045](ADR-0045-menu-e-saves-da-campanha.md) | O jogo é a campanha: menu novo e um save por empresa | usuário | Ajustes 1 |
| [0046](ADR-0046-nome-kanban-dev-studio.md) | O jogo passa a se chamar Kanban Dev Studio | usuário | Ajustes 1 |
| [0047](ADR-0047-mural-valor-e-risco-por-proposta.md) | Valor e risco por tipo de proposta, previsão só no Fácil | usuário | Ajustes 2 |
| [0048](ADR-0048-ranking-de-reputacao-e-valor.md) | Ranking de reputação e de valor de mercado | usuário | Ajustes 2 |
| [0049](ADR-0049-fluxo-dev-qa-cliente-e-tech-lead.md) | Fluxo Dev → Code Review → QA → Pronto → Deploy, revisão do cliente e Tech Lead | usuário | Ajustes 2 |
| [0050](ADR-0050-banco-financas-e-emprestimos.md) | Banco como central financeira, com empréstimos parcelados | usuário | Ajustes 2 |
| [0051](ADR-0051-rh-xp-promocao-e-propostas-pela-equipe.md) | RH com equipe inicial de júniores, XP, promoção e propostas pela equipe | usuário | Ajustes 2 |
| [0052](ADR-0052-objetos-do-cenario-e-equipe-andando.md) | Objetos do cenário clicáveis e equipe andando pelo escritório | usuário | Ajustes 2 |
| [0053](ADR-0053-ferramentas-estacoes-licencas-e-ia.md) | Ferramentas da empresa: estações, licenças, plano de IA e melhorias do quadro | usuário | Ajustes 2 |
| [0054](ADR-0054-trilha-sonora-e-efeitos.md) | Trilha sonora original gerada no jogo e efeitos novos | usuário | Ajustes 2 |
| [0055](ADR-0055-porte-da-empresa.md) | Porte da empresa, escritório que cresce e modo desenvolvedor | usuário | Ajustes 3 |
| [0056](ADR-0056-ferramentas-que-otimizam-o-quadro.md) | Ferramentas que otimizam o quadro e fluxo enxuto sem Review e Deploy | usuário | Ajustes 3 |
| [0057](ADR-0057-stack-e-processos-por-porte.md) | Stack e processos por porte e estações que crescem sozinhas | usuário | Ajustes 3 |
| [0058](ADR-0058-menu-da-empresa-mesas-e-investidores.md) | Menu da empresa, RH nas mesas, traços com entrevista e investidores | usuário | Ajustes 3 |
| [0059](ADR-0059-coluna-central-e-fluxo-de-caixa.md) | Coluna central no escritório, Melhorias e fluxo de caixa | usuário | Ajustes 3 |
| [0060](ADR-0060-visao-geral-na-parede-e-menus-separados.md) | Visão geral na parede e menus separados | usuário | Ajustes 3 |
| [0061](ADR-0061-porta-no-centro-e-equipe-entrando.md) | Porta no centro, menus na parede e a equipe entrando e saindo | usuário | Ajustes 3 |
| [0062](ADR-0062-equipe-se-escala-acoes-e-dependencias.md) | A equipe se escala sozinha, ações por pessoa e dependências escondidas | usuário | Ajustes 3 |
| [0063](ADR-0063-avisos-no-canto-hora-extra-automatica-e-moral-por-pessoa.md) | Avisos no canto, hora extra automática e moral por pessoa | usuário | Ajustes 3 || [0064](ADR-0064-reprovacao-no-qa-e-retrabalho.md) | Reprovação no QA e retrabalho | usuário | Ajustes 3 |
| [0065](ADR-0065-xp-por-etapa-no-quadro.md) | XP por etapa no quadro, com animação | usuário | Ajustes 3 |
| [0066](ADR-0066-gigante-do-software.md) | "Gigante do software" no lugar de "Big Tech" | usuário | Ajustes 3 |
| [0067](ADR-0067-melhorias-em-linhas-com-niveis.md) | Melhorias em linhas com níveis, sem nada de graça | usuário | Ajustes 3 |
| [0068](ADR-0068-escala-manual-e-automacao-por-melhoria.md) | Escala manual por padrão, automação como melhoria | usuário | Ajustes 3 |
| [0069](ADR-0069-escala-automatica-na-hora.md) | Escala automática na hora | usuário | Ajustes 4 |
| [0070](ADR-0070-bloqueio-claro-durante-o-projeto.md) | Bloqueio claro durante o projeto | usuário | Ajustes 4 |
| [0071](ADR-0071-melhorias-so-compra-ia-num-cartao-e-seletor.md) | Melhorias só de compra, IA num cartão e seletor de níveis | usuário | Ajustes 4 |
| [0072](ADR-0072-mentor-na-campanha.md) | Mentor na campanha | usuário | Ajustes 4 |
| [0073](ADR-0073-sem-assinaturas.md) | Sem assinaturas, só compra única | usuário | Ajustes 5 |
| [0074](ADR-0074-atribuir-pelo-cartao.md) | Atribuir pelo próprio cartão | usuário | Ajustes 5 |
| [0075](ADR-0075-tour-guiado-do-mentor.md) | Tour guiado do mentor | usuário | Ajustes 5 |
| [0076](ADR-0076-marcos-e-mapa-de-dependencias.md) | Marcos de entrega e mapa de dependências | usuário | Ajustes 5 e 6 |
| [0077](ADR-0077-uma-pessoa-por-cartao-e-contratos-sem-compra.md) | Uma pessoa por cartão, atribuição pelo cartão e contratos sem compra obrigatória | usuário | Ajustes 6 |
| [0078](ADR-0078-central-de-textos.md) | Central de textos por área, pronta para tradução | usuário | Ajustes 6 |
| [0079](ADR-0079-economia-real-e-tracos.md) | Economia em reais de verdade, salário mensal e traços com custo | usuário | Ajustes 6 |
| [0080](ADR-0080-pixel-art-e-ui.md) | Pixel art mais rica (pessoas, escritório e menu) e UI sem texto vazando | usuário | Ajustes 6 |
| [0081](ADR-0081-textos-com-voz-de-jogo.md) | Textos com voz de jogo | usuário | Ajustes 6 |
| [0082](ADR-0082-projeto-continua-cafe-e-ordem-da-fila.md) | O projeto continua depois do escritório, pausa para o café e ordem da fila | usuário | Ajustes 6 |
| [0083](ADR-0083-campanha-semanal.md) | Campanha semanal, folha, custos e atribuições por senioridade | usuário | Ajustes 7 |
| [0084](ADR-0084-escopo-e-marco-no-kanban.md) | Escopo por porte, retrabalho, dependências e caixa do marco no Kanban | usuário | Ajustes 7 |
| [0085](ADR-0085-previsao-e-fases-jogaveis.md) | Previsão de semanas, dependências e duas fases com retorno ao escritório | usuário | Ajustes 7 |
| [0086](ADR-0086-escala-no-rodape-e-calibracao.md) | Atribuição pela equipe no rodapé e recalibração de propostas | usuário | Ajustes 7 |
| [0087](ADR-0087-retornos-e-reserva.md) | Retorno manual, impedimento semanal e reserva por contrato | usuário | Ajustes 7 |
| [0088](ADR-0088-aceite-acerto-e-reputacao.md) | Aceite por fase, acerto final e reputação | usuário | Ajustes 7 |
| [0089](ADR-0089-pontuacao-e-equipe-semanal.md) | Pontuação, equipe e fluxo semanal | usuário | Ajustes 7 |
| [0090](ADR-0090-mercado-prazos-e-cansaco.md) | Mercado, prazos e cansaço semanal | usuário | Ajustes 7 |
| [0091](ADR-0091-cenarios-de-campanha.md) | Cenários de campanha no modo desenvolvedor | usuário | Ajustes 7 |
| [0092](ADR-0092-escopo-das-fases.md) | Escopo das fases no Kanban | usuário | Ajustes 7 |
| [0093](ADR-0093-prorrogacao-de-contrato.md) | Entrada por fase e prorrogação de contrato | usuário | Ajustes 7 |
| [0094](ADR-0094-mentor-e-ritmo-dos-eventos.md) | Dependências no primeiro contato e ritmo dos eventos | usuário | Ajustes 7 |
| [0095](ADR-0095-preco-pelo-escopo-e-aditivo.md) | O preço paga o escopo, o pedido urgente é aditivo e rivais fictícios | usuário | Ajustes 7 |
| [0096](ADR-0096-legibilidade-e-espacamento-da-interface.md) | Texto legível e espaçamento entre as pessoas | usuário | Ajustes 7 |
| [0097](ADR-0097-equipe-por-area-e-textos-que-somem.md) | Até 4 pessoas por área, um Tech Lead por área e texto que não some | usuário | Ajustes 7 |
| [0098](ADR-0098-o-porte-exige-uma-equipe-a-altura.md) | O porte da empresa exige uma equipe à altura | usuário | Ajustes 7 |
| [0099](ADR-0099-projetos-no-lugar-de-financas-e-cartao-escondido.md) | Projetos no lugar de Finanças, e o cartão que sumia ao encerrar a semana | usuário | Ajustes 7 |
| [0101](ADR-0101-um-dev-por-tarefa-complexidade-e-projetos-por-setor.md) | Um dev por tarefa, complexidade de 1 a 5 e projetos de vários setores | usuário | Ajustes 7 |
| [0102](ADR-0102-menos-e-mais-sem-banco-sem-moral.md) | Menos é mais: sem banco, sem moral e sem capacidade de mercado; contratos que crescem com o porte | usuário | Ajustes 7 |
| [0105](ADR-0105-evolucao-de-caixa-e-reputacao.md) | Caixa real e evolução por projeto | usuário | Polimento |
| [0106](ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md) | Contratos vivos: eventos como trocas, entrega ao cliente e um jogo mais livre (beta.78 a beta.84) | usuário | Ajustes 8 |
