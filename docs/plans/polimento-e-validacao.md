# Plano de estabilização e polimento do Kanban Dev Studio

## Revisão da linha pública 1.0.1 (30/11/2026)

- A revisão partiu da `main` local e remota em `a471854`. A tag `v1.0.0` aponta para `6872863`. Depois dela entraram Copa e Descanso, entrada direta pelo Mural, ajuste de rolagem em Melhorias, remoção da exportação JSON no WebGL e o README do projeto.
- A campanha foi revisada do Mural ao quadro, incluindo briefing, cartões, eventos e histórico. O ajuste cobre seis setores do catálogo, reaproveita as regras e os identificadores dos contratos e corrige o texto dos efeitos de urgência. O ranking mede os nomes pela largura da coluna. O [changelog](../CHANGELOG.md) descreve as mudanças.
- Unity `6000.6.9f1`: **492/492 EditMode**, **28/28 PlayMode** e **33/33 Golden** idênticos. Os testes exercitaram o layout em 1024 × 768, 1280 × 720 e 1920 × 1080. A regressão de textos cobre o briefing, os eventos e os defeitos dos seis projetos do catálogo nas quatro dificuldades, incluindo o Pesadelo.
- O build Windows `1.0.1` foi gerado e iniciou na RTX 5050. O log registrou um diagnóstico da interface de depuração Direct3D 12, seguido pela criação do dispositivo e carregamento inicial. A checagem do executável cobriu a inicialização.
- O WebGL `1.0.1` carregou no Chrome local. Os quatro arquivos do manifesto foram servidos e a inicialização terminou sem erros de console. A cópia de publicação na raiz coincide com `Builds/WebGL`. Os textos corrigidos também foram conferidos nos recursos empacotados nas duas plataformas.

## Planejamento financeiro realista e builds (29/11/2026)

- `CashPlanning.BudgetOf` passou a calcular tanto a margem no plano (`plannedWeeks`, alinhada ao Mural de Propostas) quanto a margem no prazo limite (`offer.days`, incluindo toda a reserva), ambas considerando salários e serviços semanais ativos.
- `OverviewDetailPanel` exibe `PROPOSTA` (com `plano/prazo sem.`), `NO PLANO` e `NO PRAZO` lado a lado, sem rolagem.
- Validação na Unity `6000.6.9f1`: **33/33** cenários Golden, **4/4** `CashPlanningTests`, **10/10** `TextTableTests` e **6/6** `LayoutTests` em `1024 × 768`, `1280 × 720` e `1920 × 1080` (incluindo Gigante com valores de 7 dígitos), com zero erros no console.
- Builds **Windows** (`Builds/Windows/KanbanDevStudio.exe`) e **WebGL** (`Builds/WebGL`) gerados na versão `2.0.0-beta.84`.

## Contrato em uma entrega, métricas do Kanban e catálogo de melhorias

- Contratos novos abrem o escopo inteiro. Menu principal retoma o quadro se a empresa tiver contrato ativo e abre o escritório após o acerto. Contratos antigos com fases preservam o progresso e avançam no próprio quadro.
- Entrega e Projetos mostram as mesmas quatro métricas. Tempo de ciclo ausente em saves antigos aparece como indisponível.
- ERP, alerta, diagrama e previsão saíram do catálogo. Os registros de compra antigos preservam seus benefícios. Cada melhoria disponível muda o trabalho, o risco, a energia, a automação ou o crescimento da equipe. Os níveis mostram valores finais dos efeitos que mudaram.

No Unity 6000.6.9f1 passaram 491 testes de EditMode e 28 de PlayMode, incluindo a retomada pelo menu, o redirecionamento do escritório e o layout em 1024 × 768, 1280 × 720 e 1920 × 1080. Passaram também os 33 cenários de referência. As 16 campanhas simuladas com entrega única chegaram ao último porte e concluíram entre 26 e 30 contratos.

## Gestão do quadro, melhorias e equilíbrio da campanha

1. Quadro e contratos. Dicas no quadro, histórico da falta no perfil, revisão de prazo com acerto e prorrogação, retrospectiva baseada no fluxo observado e acesso às decisões completas em Projetos.
2. Melhorias. Compras avulsas para ERP, alerta de cartão parado, diagrama e previsão. Níveis acumulam apenas os efeitos indicados pela linha. A automação preserva escolhas manuais até a mudança de etapa. Férias automáticas exigem cobertura na área.
3. Equilíbrio. Capacidade semanal base de 35 / 55 / 75 / 95 por senioridade, esforço de Dev e QA por porte e complexidade, propostas com lucro estimado crescente no plano. A versão das regras é guardada na proposta quando aceita.

A simulação de progressão completou quatro sementes nas quatro dificuldades. Nas 16 campanhas simuladas, a empresa chegou ao último porte e entregou entre 28 e 30 dos 30 contratos. O simulador usa um jogador automático e mede progressão, sem substituir uma campanha jogada por uma pessoa.

**Situação em 23/11/2026:** implementação na `main` local, sobre o commit `89e7c18` com as mudanças existentes das betas.66 a .71. As betas.72 e .73 cobrem a estabilização do primeiro percurso, a retomada, a negociação de prazo e a clareza de propostas e resultados. O [changelog](../CHANGELOG.md) registra as entregas.

No Unity 6000.6.9f1 passaram 490/490 testes de EditMode e 28/28 de PlayMode. A cobertura inclui o primeiro contrato, a retomada, a transição entre fases, a negociação de prazo e o layout em 1024 × 768, 1280 × 720 e 1920 × 1080. O simulador também preservou os 33 cenários de referência.

## Visão geral em uma janela

- O cartão na parede ganhou uma área principal para o caixa e pictogramas para os quatro indicadores. O cartão Progresso mostra a contagem de marcos abaixo das metas. Passaram 6/6 testes de layout nas três resoluções e a composição foi conferida na Game View a 1280 × 720.
- A revisão seguinte rotulou caixa, custo semanal, fôlego e entregas na parede e distribuiu os detalhes em quatro blocos sem rolagem. A janela Progresso da empresa reuniu Portes e Marcos. Passaram 6/6 testes de layout em 1024 × 768, 1280 × 720 e 1920 × 1080. A Game View em 1280 × 720 confirmou a parede, a Visão geral e a aba Marcos.
- Correção de inicialização em 29/11. O log confirmou uma exceção em `BuildOverviewBoard`: o botão tentava vincular o método de um diálogo que ainda seria criado em `BuildPanels`. O acesso passou para o clique. Passaram 7/7 testes de escritório em PlayMode. No Editor, Jogar abriu a empresa salva e a cena `03_Office` criou a equipe e a Visão geral.

- Em 29/11, o painel da parede ficou com cinco indicadores numéricos e uma única ação. A janela mantém os indicadores no topo e reúne os detalhes em seções roláveis, incluindo a projeção e as margens quando o ERP está disponível. A UI e os testes de navegação e layout compilaram. O Editor encerrou ao iniciar em batchmode, antes do teste de interface. A conferência da rolagem na Game View ficou pendente.

## Contratação pela mesa livre

- A entrevista passou a custar cerca de 25% da folha semanal. No Normal, o custo medido foi de R$ 950 na equipe inicial a R$ 6.900 na equipe de referência da Multinacional. Compilaram a UI, Gameplay e os testes do Unity. Fora do Editor, passaram 13 testes de recrutamento e 33 cenários de referência.
- A lista agora acompanha a área física da mesa. As duas áreas têm três fichas, com reposição independente, e o catálogo de 23 personagens preserva as entrevistas salvas. Compilaram as quatro montagens. Passaram 13 verificações em .NET, incluindo reposição, restauração e compatibilidade, e 33 cenários de referência. O Unity encerrou antes do teste visual.
- Em 29/11, a mesa passou a abrir as fichas sem taxa de abertura. A entrevista paga revela os dados individuais, e contratar às cegas custa uma semana do salário. Capacidade é base do nível mais o ajuste do traço. O lote salvo preserva candidatos e entrevistas ao voltar à tela ou carregar a empresa.
- Compilaram Gameplay, UI e as montagens de testes. Fora do Editor, passaram 11 verificações de recrutamento, incluindo serialização dos dados em .NET e contratação às cegas, e os 33 cenários de referência. O Unity encerrou durante a inicialização, antes do teste de PlayMode. Falta conferir a tela e o carregamento via JsonUtility no Editor.

## Fases nas propostas do mural

- Em 29/11, o cartão de duas fases passou a identificar as duas entregas e a distinguir parcela no aceite e saldo no acerto. Compilaram a UI e o teste de layout atualizado. O cenário da Gigante retornou os dois nomes e a parcela esperada num contrato de sete dígitos. O Editor encerrou antes do PlayMode, então falta conferir na Game View o cartão com fases e previsão.

## Quadro e eventos de decisão

- Em 29/11, saíram o painel Fluxo, o resumo de pessoas por hover e as dicas do Kanban. A janela de evento mostra as ações disponíveis. Depois da decisão, a faixa inferior esquerda mostra a consequência em texto corrido.
- O catálogo para contratos novos oferece A, B e C, com variações ligadas ao cartão, à ocupação de Testes e ao progresso da entrega. Os contratos que já estavam aceitos continuam no catálogo salvo.
- O Roslyn do Unity compilou Gameplay, UI e as duas montagens de teste. Fora do Editor, passaram 12 testes de eventos e 33 cenários de referência. A verificação de propostas em seis portes, cinco estágios de campanha e todas as dificuldades confirmou três opções nos eventos programados de contratos novos. O Editor encerrou ao iniciar em batchmode. A conferência do PlayMode e da Game View ficou pendente.

## Hover, perfil e fechamento por Esc

- Em 29/11, o perfil da equipe no escritório passou de 1500 para 1200 unidades de largura. A UI e o teste com dimensões e confirmação de demissão compilaram. O Editor encerrou ao iniciar em batchmode, antes do teste de layout. A conferência na Game View ficou pendente.

- Em 29/11, o perfil semanal do quadro passou a medir 1024 × 648 unidades, com a energia abaixo da disponibilidade. Os seis blocos de produção cabem na largura calculada. A montagem de UI compilou com o Roslyn do Unity. O Editor encerrou ao iniciar em batchmode, antes de executar o teste direcionado, e a conferência na Game View segue pendente.

- O hover no quadro usa a mesma situação e produção do perfil. Mostra a energia e o cartão quando houver, sem interferir na escala dos responsáveis ou no arrasto.
- O perfil semanal foi reduzido para 1120 × 648 unidades de referência. Esc fecha a janela dispensável da frente, preserva etapas obrigatórias e cancela uma confirmação de demissão antes de fechar o perfil.
- Unity CLI no Editor: 10/10 em TextTableTests e 6/6 em LayoutTests. O hover e o perfil foram verificados em 1024 × 768, 1280 × 720 e 1920 × 1080. Na Game View, Esc preservou o briefing, fechou o perfil e a Evolução e fechou Política de Privacidade antes de Opções. Os builds de 28/11 antecedem este ajuste.
- As duas capturas de conferência foram removidas (251841 bytes lógicos).

- Revisão do hover: o resumo ocupa a área de avisos do rodapé e restaura a mensagem ao tirar o mouse. LayoutTests passou 6/6. A Game View em 1280 × 720 confirmou o posicionamento abaixo do quadro e o botão Encerrar semana habilitado. Captura temporária removida (103561 bytes lógicos).

## Caixa e evolução por projeto

- A aba Caixa mostra o saldo disponível da própria empresa. Reputação mantém a classificação de mercado. Evolução abre na aba selecionada no escritório.
- As barras usam os resultados encerrados. Selecionar um projeto mostra seu resultado financeiro, caixa de fechamento e variação entre fechamentos, ou a diferença de reputação. A projeção e o orçamento do ERP ficam em Planejamento. A decisão está no [ADR-0105](../decisions/ADR-0105-evolucao-de-caixa-e-reputacao.md).
- Unity CLI no Editor: 10/10 em TextTableTests e 6/6 em LayoutTests. Os layouts foram verificados em 1024 × 768, 1280 × 720 e 1920 × 1080.
- A Game View em 1280 × 720 foi conferida com nove projetos em memória, saldo negativo, troca de métrica e navegação entre duas páginas. O Editor voltou ao modo de edição. As cinco capturas temporárias foram descartadas, com 590.167 bytes lógicos removidos.

- Build de 28/11/2026, versão 2.0.0-beta.77, gerado pelo Unity Editor em Builds/WebGL e Builds/Windows. O WebGL carregou no Chrome com os quatro arquivos do manifesto e sem erros no console. O executável Windows iniciou o motor e o dispositivo gráfico. A validação dos builds foi de inicialização.

| Frente | Situação |
|---|---|
| Linha de base | Beta.71 com 33/33 cenários Golden e 452/452 EditMode. A execução PlayMode inicial foi interrompida durante a recompilação. |
| Validação e documentação | Comando único e entrada de agentes ativos. Os testes de integração cobrem primeiro contrato, volta entre fases, posição dos cartões, dependência bloqueando corretamente, retomada de atribuição e prorrogação com multa registrada uma vez. |
| Gravação e builds | Slot semanal incompatível fica fora da seleção. Removidas duas migrações exclusivas de betas antigas. A gravação semanal foi consolidada após as regras de fechamento. O build normal usa as cenas existentes e confirma o resultado da compilação. |
| Interface e desempenho | Primeiro contrato jogado com mouse no WebGL em 1280 × 720, incluindo arrasto na coluna e entre colunas, atribuição, recarga na semana 4 e resultado com 3/3 entregas em 5/7 semanas e três estrelas. A passagem da Fase I para a Fase II foi jogada na Gigante em 1920 × 1080, com oito pessoas, aditivo e parcela. O perfil de frames, a revisão ampla das telas de gestão e sprites e a rodada com jogadores seguem como frentes de polimento. |

Na Garagem, o caixa da semana 4 antes e depois de recarregar foi R$ 22.195. O contrato terminou com R$ 35.808 de caixa, R$ 10.808 de lucro e 1.135 pontos de reputação. Na Gigante, o contrato ambicioso começou com 10 entregas em 25 semanas. Um aditivo elevou o total a 11. A fase parcial recebeu R$ 465.920 e preservou semana e caixa ao abrir a fase II. Esse percurso revelou a divergência de contagem do aditivo, corrigida na beta.73.

### Evidências da beta.73

- 33/33 no Golden, 452/452 no EditMode e 27/27 no PlayMode. Entre as referências Golden, 22 receberam apenas a nova fala sobre WIP. O comparador confirmou todos os cenários depois da edição.
- A prorrogação passou por botão, reabertura do contrato, valor da multa no resultado e um único acerto no histórico. O teste de aditivo verifica a contagem do aceite da fase sem alterar a base de pagamento da parcela.
- O percurso manual completo e a passagem de fase foram feitos na beta.72. Na beta.73, a reabertura da empresa, a ficha de Projetos em 1280 × 720 e o mural da Gigante em 1920 × 1080 foram conferidos antes da última correção de contagem. A nova captura foi bloqueada pelo limite de uso da ferramenta. O teste de layout da Gigante cobre as duas resoluções.
- Os builds finais da beta.73 passaram no Unity Editor com zero erros. O Windows ficou em `Builds/Windows` e os quatro arquivos referenciados pelo manifesto WebGL foram conferidos em `Builds/WebGL`. O servidor local foi encerrado. O percurso manual completo no Windows e o perfil de frames seguem pendentes.
- A cena temporária do Test Runner e seu arquivo de metadados foram removidos, totalizando 7.909 bytes lógicos.

### Organização do código do quadro

Primeiro recorte da próxima fase. Arrasto e detalhes dos cartões saíram do arquivo principal de `BoardView`. Feedback e demonstração saíram do arquivo principal de `GameScreen`. Foram reaproveitados os componentes que as cenas já usam. O texto de dependência é montado em um só lugar, o tooltip consulta a equipe uma vez e a tela conecta os botões simples diretamente ao estado.

A cópia local da `main` passou com 33/33 Golden, 452/452 EditMode e 27/27 PlayMode após a reorganização. Os builds existentes da beta.73 foram feitos antes deste recorte.

A [arquitetura](../architecture/system-architecture.md#manutenção-da-tela-do-quadro) indica em qual arquivo começar cada investigação no quadro.

### Navegação do escritório

`OfficeScreen.Panels.cs` concentra a montagem dos painéis e dos atalhos da parede. `OfficeScreen.Project.cs` concentra mural, aceite, porta, animação de passagem e retorno ao menu. Os atalhos da visão geral chamam diretamente seus destinos. Os títulos de Melhorias e Porte usam as mesmas chaves dos atalhos da parede.

Na `main` local, passaram 33/33 Golden, 452/452 EditMode e 27/27 PlayMode. O teste do escritório conferiu os quatro atalhos da visão geral. Mural, aceite e continuidade para a Fase II também passaram. A validação deste recorte foi feita no Editor, sem gerar novos builds.

### Equipe no escritório

`OfficeScreen.Crew.cs` reúne a distribuição das mesas, a disponibilidade e as animações pelo escritório. Uma atualização de caixa ou de vaga mantém as mesas existentes. A contratação e a mudança de largura refazem a distribuição. As mudanças de layout aguardam a volta da equipe pela porta. A pausa visual pode seguir durante uma atualização de caixa e é interrompida se a pessoa ficar indisponível ou entrar no projeto.

O PlayMode verifica as indicações de férias, esgotamento e falta recente, o reaproveitamento das mesas e a atualização da vaga até a contratação. O teste da Gigante cobre as oito pessoas e o espaço entre os nomes, a troca para o ranking por valor, o mural com propostas acima de R$ 1 milhão e a abertura de Caixa, Projetos, Melhorias, Porte e Perfil em 1024 × 768, 1280 × 720 e 1920 × 1080.

### Telas de gestão

A Game View em 1280 × 720 mostrou a Garagem e a Gigante com cenários em memória. Na Gigante, foi possível ler falta recente, esgotamento e férias no rodapé das mesas. Na Garagem, foram abertos Perfil, RH, Caixa, Projetos, Melhorias e Porte. A revisão motivou três ajustes de apresentação: uma mensagem única para o histórico vazio, um resumo de desbloqueios sem contador solto e a descrição do fôlego de caixa de acordo com o custo semanal de operação.

Na Gigante com histórico, ERP, serviços semanais e contrato ativo, a Game View mostrou as restrições de RH, Melhorias e Caixa. As faixas de algumas janelas cortavam o aviso e foram ajustadas. O orçamento do ERP agora usa salários e serviços até o prazo do contrato. O texto da ficha e do atalho de Projetos também foi corrigido para representar prejuízo como resultado financeiro.

Ao fechar o lote na `main` local, passaram 33/33 cenários Golden, 452/452 EditMode e 27/27 PlayMode. A última conferência na Game View a 1280 × 720 mostrou os avisos completos, as compras bloqueadas, o custo semanal com serviços no ERP e a ficha com multa e prejuízo. As 17 capturas temporárias foram descartadas após inspeção, liberando 2.783.964 bytes lógicos.

### Tour do Téo

O escritório passou de quinze falas para duas. O jogador abre o mural, lê como comparar as propostas e pode escolher o contrato ali mesmo. O quadro tem quatro falas sobre fluxo e WIP, atribuição, avanço da semana e testes. A primeira dependência visível recebe uma dica que explica por que a tarefa anterior precisa chegar a Pronto e quando há perda de pontos. As falas de gestão que estão na fila aguardam outra ação ou visita.

O teste integrado atravessa a introdução, confere a passagem do clique para o mural, protege o aceite durante a fala, confirma a dica de dependência no primeiro projeto e encerra o contrato com um único acerto. A Game View em 1280 × 720 confirmou texto e destaques no mural e no quadro. Essa conferência revelou a fala em branco no modo de texto instantâneo, corrigida e coberta pelo mesmo teste.

Na `main` local, passaram 33/33 Golden, 452/452 EditMode e 27/27 PlayMode. As cinco capturas temporárias foram descartadas após a inspeção, totalizando 617.212 bytes lógicos.

Próxima etapa: gerar os builds Windows e WebGL, conferir os controles com mouse e as retomadas nos dois alvos, medir frames com a equipe cheia e observar a compreensão do fluxo em uma rodada com participantes.

### Rodada final da beta.75

- O Unity gerou Windows e WebGL em `Documents\Unity\Kanban\Builds`. O Windows contém a versão 2.0.0-beta.75 nos dados do player. A página WebGL declara a mesma versão e os quatro arquivos do manifesto responderam com HTTP 200 a partir da pasta corrigida.
- Passaram 455/455 testes de EditMode, 27/27 de PlayMode e 33/33 cenários Golden. O Windows em `-autoplay -dragtest` terminou com `AllDelivered` e 2.950 pontos. O log registra a recusa de pular uma coluna e o movimento válido para A Fazer.
- O WebGL abriu no Edge. O perfil acessível não continha a partida da sessão anterior. Uma nova campanha retomou após recarregar, aceitou o Site institucional e chegou à semana 8. Foram vistos a reordenação, a atribuição por arrasto, o aditivo e o retrabalho. A pedido do usuário, a conclusão do contrato e os cenários foram transferidos para o Editor. O console mostrou o aviso de shader FSR da Unity e a aba e o servidor foram fechados.
- No Editor, uma partida em memória do Site institucional terminou com todas as entregas e um único acerto no histórico. O escritório abriu Projetos e Caixa e banco. Pelo painel de desenvolvimento, Média carregou com seis pessoas e nove contratos entregues, e Gigante com oito pessoas e vinte. A validação acionou os botões reais do painel. A abertura do painel foi feita pela rotina da tela, pois a entrada simulada do F2 não o abriu.
- A pasta antiga `Documents\Unity\Builds` tinha somente os dois builds gerados. Foram removidos 221 arquivos, totalizando 136.202.051 bytes lógicos. O destino vigente consta nas instruções, no manual e na revisão do ADR-0101.

## Objetivo

Encurtar o ciclo entre encontrar um problema, corrigi-lo e conferir o resultado. Manter a campanha semanal como produto principal. Priorizar clareza e resposta de interface, legibilidade dos personagens e confiança no percurso do primeiro contrato. Revalidar regras quando um cenário contradisser o combinado, quando a interface induzir o erro ou quando houver regressão demonstrável.

## Onde já dá para reduzir trabalho

| Evidência no projeto | Ação proposta |
|---|---|
| A arquitetura ainda se declara “Fase 1”. Os requisitos repetem RF-SEM-22 e RF-SEM-23. O índice manda começar pela reformulação antiga, enquanto o trabalho recente está no plano da parte 7. | Atualizar a porta de entrada, reconciliar IDs e descrever só fluxo e camadas atuais. Manter os links para as fases históricas. |
| O histórico mudou de marcos e mapa para fases, dependências no cartão e prorrogação. As decisões ainda aparecem em sequência cronológica no índice. | Exibir primeiro a decisão vigente por assunto. Anotar substituição total ou parcial com o link da sucessora. O fluxo da campanha passa a ter uma referência curta em requisitos, com links para os motivos. |
| A cópia da beta.71 já tem BoardFlowTests. O teste usa botões e AutoPlayer, espera até 0,5 s a cada jogada e verifica os slots. A execução pode sair do laço sem exigir GamePhase.Result. | Dar um critério explícito de conclusão, falha ou bloqueio com contexto. Manter a checagem de slots. Dividir a verificação rápida do quadro inteiro e as combinações de animação que realmente precisam de frames. |
| Scripts auxiliares usam caminhos do computador, saídas temporárias fixas e parsing de texto. Há um simulador .NET e testes rápidos de regras já registrados no projeto. | Reaproveitar os dois caminhos. Dar ao agente um comando por tipo de validação, com filtro e resumo confiável. Preservar a saída bruta para diagnóstico. |
| Company tem várias rotinas Upgrade* e Storage migra do nome e pasta antigos. Há parâmetros de campanha semanal, opções de cenário e modos antigos no mesmo núcleo. | Catalogar chamadores. Retirar migrações e chaves exclusivas das betas incompatíveis após a linha de base. Tratar modos avulsos, tutorial e cenário de desenvolvimento como funcionalidades até conferir seus pontos de entrada. |
| RefreshChrome chama SaveBoard nas mudanças da campanha. O fim da semana também chama save. BoardView.SyncCards recalcula previsão, revisa colunas e equipe e percorre cartões. | Medir frequência e tempo dos caminhos antes de mexer. Testar se salvar uma vez por ação persistível e atualizar só projeções afetadas reduz trabalho e mantém a retomada. |
| Há métodos Build e BuildWebGL separados de SetupAndBuild*. A documentação operacional destaca a variante que recria cenas. | Fazer do build sobre cenas existentes o comando normal quando a configuração já estiver pronta, com entradas e versão explícitas. Usar Setup em tarefa de configuração. |

Fontes internas: [arquitetura](../architecture/system-architecture.md), [requisitos](../product/requisitos.md), [progresso até beta.70](ajustes-parte-7.md), [builds](../operations/build-and-deployment.md) e [definição de pronto](../development/definition-of-done.md).

## Sequência de execução

| Etapa | Entrega | Aceitação |
|---|---|---|
| **1. Linha de base reproduzível** | Inventariar diff da beta.71 sem misturar alterações em curso. Medir validação .NET, EditMode, PlayMode, builds e uma partida curta. Identificar quais modos o menu realmente expõe. | A revisão do código, o estado local, as suítes executadas, os tempos e os resultados ficam identificados. Um cenário de primeiro contrato e um de equipe grande podem ser reabertos a partir de dados de teste isolados. |
| **2. Rota curta para IA e testes** | Revisar o documento de entrada, a definição de pronto e o índice de decisões. Consolidar os comandos reaproveitando o simulador e a CLI. Corrigir BoardFlowTests para exigir o resultado esperado e melhorar o isolamento de Storage e GameSession. | Outro agente localiza a regra e roda a suíte certa sem ler o histórico inteiro. O comando reporta falha, timeout ou zero testes. O teste de contrato exige estado terminal e expectativa do cenário. |
| **3. Faxina de compatibilidade e integração** | Adotar um esquema de save de desenvolvimento atual, separar as campanhas de teste, retirar migrações antigas de comprovado uso exclusivo e consolidar duplicações exercitadas por teste. Revalidar caixa, aceite e diário nos caminhos atuais. | Save novo reabre no meio de uma semana, confirma a fase certa e acerta uma vez. Saves de outros esquemas recebem uma indicação clara de incompatibilidade, sem remoção automática. Os modos ainda acessíveis passam em suas verificações próprias. |
| **4. Primeiro trecho polido** | Trabalhar menu → escritório → mural → briefing → quadro → resultado → escritório. Começar pelo Quadro, no percurso de puxar, atribuir, acompanhar e entregar. Corrigir primeiro os bugs vistos por quem joga. | Com mouse, dá para arrastar horizontalmente, reordenar verticalmente, atribuir pelo botão + e pela soltura na pessoa certa. Uma dependência e a volta de QA recebem feedback claro. Pronto, resultado e retorno ao escritório são alcançáveis. |
| **5. Telas restantes e acabamento** | RH, perfil, melhorias, finanças, porte, projetos e ranking. Ajustar UI, sprites e animações em lotes pequenos. Conferir depois as transições e a versão compacta do tour. | Cada tela tem ação principal, volta, estados ocupado, vazio e indisponível, e texto legível nos cenários relevantes. O tour usa o vocabulário e os controles finais. |
| **6. Candidato à entrega** | Suítes completas, simulações de progressão, builds Windows e WebGL e duas partidas de ponta a ponta. Rodada breve com jogadores para observar os ensinamentos. | As versões testadas são identificáveis e os bloqueios da jornada principal estão resolvidos ou explicitamente registrados. Documentação vigente e changelog correspondem ao build. |

A primeira unidade da etapa 2 já cobre a conclusão do primeiro contrato. A etapa 3 começou pela retomada dos fluxos já exercitados e pelas migrações comprovadamente antigas. Antes de retirar rotinas adicionais em `Company`, confira se elas também normalizam dados usados pelo cenário de desenvolvimento. O próximo recorte de interface parte do quadro e dos percursos no build.

## Verificar no nível que pode encontrar o defeito

| Nível | O que cobre | Quando usar |
|---|---|---|
| **.NET / simulador** | Regras puras, replay, variação de seeds, fluxo econômico e invariantes. Reusar as mesmas definições e testes puros onde já forem compatíveis. | Primeira rodada de alteração na regra. Usar a simulação ampla ao mexer na curva, risco, porte ou economia. |
| **EditMode na Unity** | Fronteiras de importação, serialização e testes de domínio ou integração que dependem do Editor. | Rodar por filtro no desenvolvimento. Completo ao fechar um lote que mudou código. |
| **PlayMode pela CLI** | Carregar cenas, montar UI, chamar botões e executar integrações de save e retorno. Um percurso completo e casos segmentados com dados prontos. | Mudanças de cena, UI, menus e fluxo. Usar uma suíte rápida e execuções abrangentes separadas. |
| **Build e mouse no PC** | Em Windows, execução fora do Editor. Em WebGL, canvas, foco, origem de save, recarga e comportamento no navegador. Mouse real confirma hitboxes, arrasto, ordem e áreas de soltura. | Chamar Computer Use quando há mudança de interação ou evidência visual pendente. Gerar build do alvo afetado ao fechar o grupo. Windows e WebGL na volta completa. |
| **Pessoas jogando** | Entendem o erro e sabem o que fazer? Percebem o gargalo? O ritmo fica cansativo? | Depois que as interações básicas estiverem estáveis. Observar sem antecipar as respostas. |

A proposta é substituir a rotina universal de recompilar, gerar dois builds e jogar a cada microajuste por um critério de pronto baseado no impacto. Medir o antes e depois, sem prometer uma economia percentual. A documentação visual e os controles reais continuam exigindo evidência do alvo correspondente. [Unity Test Framework](https://unity.com/how-to/automated-tests-unity-test-framework) · [Perfil no alvo](https://docs.unity.com/en-us/engine/6000.6/manual/analysis/profiler/profiling-applications/profiling-target-device).

**Cobertura ampla com poucos percursos caros.** Na camada rápida, montar uma matriz de porte, tipo de proposta, dificuldade, fase, composição da equipe, WIP, risco e estado de save. Combinar os fatores em pares onde fizer sentido, usar sementes fixas para bugs e forçar fronteiras de maior risco. Exemplos: sem vaga de QA, pessoa esgotada, cartão pronto ocupando WIP como combinado, pré-requisito ainda não aceito, evento com aditivo, multa durante prorrogação e caixa apertado. Verificar invariantes, como cartão em uma coluna por vez, semana bloqueada sem cobrança, multa cobrada uma vez, fase e caixa iguais após reabrir e reputação creditada uma vez no acerto. Reusar AutoPlayer para variações. O teste de integração verifica UI e núcleo juntos. No PC, os dois percursos propostos são uma empresa nova que entrega o primeiro contrato e retorna ao escritório, e um contrato grande com duas fases que atravessa uma retomada e um acerto com atraso. Casos de atraso e ajustes do cliente também ficam disponíveis como cenários isolados para evitar simular uma campanha inteira até reproduzir um erro.

**Diagnóstico de bug.** Registrar versão ou diff, cenário, seed disponível, tela, última ação, esperado e observado. Guardar o diário e logs quando forem relevantes para reproduzir. Capturar tela somente quando ela explicar a falha. Depois de corrigir, escolher o teste no nível que permite reproduzir novamente. Para PlayMode, esperar a condição observada com limite explícito nos casos em que basta chegar ao estado. Usar duração real nos poucos testes que precisam verificar animação, cliques durante transição ou sobreposição. Isolar Storage, CompanyStore e GameSession por cenário e restaurar o estado após os testes. O programa de validação exibe modo, duração, revisão testada, total, falhas e caminho da saída completa. Comparar a cobertura dos testes diretos e golden masters históricos. Preservar as referências que protegem modos acessíveis e evitar regravar todas para esconder uma regressão. Em cada remoção, vincular o comportamento ao teste que o cobre ou demonstrar que o fluxo saiu do produto.

## Cenas, frames e feedback

- **Cenas.** Manter as cenas de Menu, Escritório e Quadro como pontos de composição. Começar pela divisão clara de responsabilidades em BoardView e GameScreen, entre input, projeção e persistência. Extrair partes de OfficeScreen ou Company quando a tarefa já tocar um fluxo que pode ser protegido por teste. Reaproveitar Theme, Ui e Tween. Só extrair prefab ou componente quando houver conteúdo configurável recorrente e proveito para edição.
- **Frames.** Medir uma Garagem e um Gigante. Capturar início do quadro, arrasto, clique na equipe, fechamento da semana, painel do escritório e troca de cena. Usar tempo por frame e picos, alocações, rebuild de Canvas e custo de previsão e save. Preferir mudanças localizadas depois da medição. Testar estado parado e transição. Se o gargalo for preço de oferta ou simulação, corrigir a frequência e o caminho afetado antes de otimizar sprites. [Profiler e ferramentas](https://docs.unity.com/en-us/engine/6000.6/manual/analysis/performance-profiling-tools).
- **Interface.** Validar em 1280 × 720 e 1920 × 1080, usando estados reais. Corrigir texto cortado, contraste, padding, hitboxes, foco, empilhamento de modais e ação principal. Preservar identidade, hierarquia e linguagem semanal. Padronizar estados recorrentes de botão, aviso e bloqueio. Usar “Encerrar semana” na fala que aponta para esse botão na campanha.
- **Sprites e animação.** Usar os personagens e a paleta atuais como referência. Conferir escala, pivô, nitidez, alinhamento das mesas e leitura da silhueta com equipe cheia. Priorizar quatro sinais que mudam a decisão do jogador: disponível, trabalhando, impedido e indisponível. Café e ações ambientais podem animar sem atrapalhar input e legibilidade. Componentes de feedback usam propriedades distintas ou cancelamento coordenado para deslize e tremor. Um caso integrado já registrou colisão entre esses efeitos.

## Documentação enxuta e fluxo por tarefa

- **Entrada única de agentes.** Manter um AGENTS.md curto como proposta de entrada canônica, com restrições permanentes e links por tipo de trabalho. CLAUDE.md aponta para a mesma fonte e retém só o que o cliente precisar de forma particular. O índice de docs aponta para requisitos vigentes, operação, decisões e plano ativo. O briefing antigo sai da leitura obrigatória após reconciliar os rescates úteis.
- **Regras.** Usar o produto como lugar único para regras que o jogador pode verificar. Fazer a ponte com teste ou cenário. Dar novos identificadores aos requisitos duplicados e atualizar referências relacionadas. A arquitetura descreve responsabilidades e dependências. Detalhes de decisão, casos raros e justificativas longas ficam nas fontes que lhes cabem.
- **ADRs.** Manter IDs. Mostrar vigente, parcialmente substituído ou substituído, com link e escopo. Por exemplo, o objetivo de pagamento parcial pode seguir válido enquanto o mapa e “marcos” saem da interface. Preservar em histórico o que documenta a evolução e a atividade acadêmica. Texto obsoleto sai das páginas ativas depois que a regra atual estiver registrada.
- **Changelog.** “Em desenvolvimento” agrega pequenos ajustes reais. Cada entrega de rodada tem uma lista curta do que mudou para quem joga e, quando necessário, referência ao ADR. Resultados de testes e detalhes de reprodução ficam no plano ou artefato da verificação. A versão é associada ao conjunto validado. Ajuste de texto não exige ADR próprio.
- **Uso do Farol Dev.** Abrir e fechar grupos, definir dependências e retomar por etapa. Para um bug com reprodução clara, bastam objetivo, escopo e prova. Começar com esforço médio na maior parte das tarefas e reduzir quando o trabalho for mecânico e bem delimitado. Usar esforço alto quando houver hipóteses difíceis de separar, como interações entre save, animação e cena. Consultar uma especialidade por necessidade. Evitar repetir contexto para agentes diferentes e carregar logs completos sem um erro a investigar.

### Critério para finalizar uma rodada

Uma regra mudou e o caso válido e inválido foi verificado. Uma interação mudou e foi conferida no nível que a representa. Os bugs do percurso principal estão reportados com evidência. ADRs e changelog refletem as mudanças relevantes. A rodada termina com a versão ou revisão, o que foi medido, o que foi jogado no PC e o primeiro item ainda aberto. No primeiro trecho, o resultado esperado é um contrato iniciável, jogável e concluível com confiança, com a validação rápida reaproveitável nas próximas telas.

## Menos é mais — beta.76

Pedido do usuário depois da beta.75: tirar banco, moral e a capacidade de mercado; melhorias objetivas; portes Startup a Multinacional, consultáveis; escritório com card de Projetos, Financeiro pelo ranking e visão geral só informativa; pontos por pessoa no quadro; histórico com medalhas e progressão; e calibrar o dinheiro, que deixava a empresa milionária fácil. Decisões na [ADR-0102](../decisions/ADR-0102-menos-e-mais-sem-banco-sem-moral.md).

Etapas, na ordem que evita retrabalho:
1. Remoções no gameplay (banco, moral, capacidade). EditMode 435/435 e golden 33/33, com os 8 cenários de equipe regravados.
2. Regras novas: risco e multa por porte, eventos por porte, melhorias por nível, férias automáticas, pontos por pessoa e o histórico do projeto. EditMode 442/442.
3. Calibragem: contratos de 3 a 36 cartões e até 52 semanas; margem de 100% a 120%; mercado com a IA do porte. Simulador: a estratégia que cresce chega à Multinacional nos contratos 20 ou 21, com 1,2 a 3,9 milhões de caixa (antes, 8 a 12) e lucro médio de 22% do valor na Normal (antes, 53%); 16 de 16 campanhas sem falência. `probe`: 432 contratos sem semana travada. EditMode 446/446.
4. Escritório: PlayMode do escritório 9/9 depois de ajustar a ficha do projeto.
5. Quadro: pontos por semana em cada pessoa, pose de comemoração ao terminar a etapa. PlayMode 27/27.
6. Textos, Téo (Financeiro no ranking, melhorias por nível, "o contrato pede mais") e documentação.
7. Validação final:
   - **Suítes:** EditMode 446/446, PlayMode 27/27 e golden 33/33.
   - **Builds:** Windows e WebGL em `Documents\Unity\Kanban\Builds`, com a versão 2.0.0-beta.76 na DLL.
   - **WebGL, no navegador embutido, a 1280 × 720:**
     - empresa nova, com o mural mostrando o lucro no plano e no prazo inteiro;
     - contrato da Segura entregue em 4 de 7 semanas, com 3 estrelas, 4 de 4 medalhas e lucro de R$ 12.562;
     - card de Projetos, ficha, Financeiro pelo ranking, Porte bloqueado consultado e Melhorias com o número do nível;
     - cenários da Média e da Multinacional, com contratos de 10 a 36 cartões e multas de 20% a 40%;
     - console sem erros.
   - **Correções feitas durante o percurso:**
     - o ranking escondia a sétima linha;
     - o card de Projetos estava ilegível;
     - a ficha tinha sobreposições;
     - o mural mostrava prejuízo em tudo;
     - a fase I dos projetos do catálogo se chamava "Consulta do aluno".
   - **Windows:** `-autoplay` terminou com `AllDelivered` e 3.195 pontos, sem erro no log.

## Revisão de interface após a beta.76

Em 26/11/2026, a versão carregada no Unity Editor era a beta.76. A revisão cruzou o código local e o ADR-0102 com o escritório, o mural e a evolução da empresa na Game View a 1280 × 720.

- **Correção aplicada.** Balões do escritório agora respeitam as bordas durante a animação e quebram falas longas em linhas. No Editor, o texto longo coube nas duas extremidades mesmo no pico do efeito. A CLI executou `LayoutTests` com 5/5 aprovados. Os builds existentes antecedem essa correção.
- **Primeiro recorte a revisar. Escritório.** Dar nomes distintos ao histórico de projetos e à evolução da empresa. O botão “Ver histórico” do ranking abre o financeiro, mas o card ao lado usa “Ver histórico de projetos”. Conferir se o jogador identifica a próxima ação com empresa nova, contrato ativo (com e sem fases) e após o resultado.
- **Depois, mural.** Ao comparar propostas, priorizar entregas, prazo, sinal e multa. Revisar a simulação de lucro, que na Startup mostrava as três ofertas empatadas em zero quando usam o prazo inteiro. Retomar o mural com Startup e Multinacional.
- **Quadro e resultado.** Conferir a leitura de responsável, pontos por semana, energia, dependência e próximo movimento. Checar a consistência do retorno de caixa, multa, medalhas e reputação. No cenário de inspeção com projeto incompleto, o rodapé disse “perdeu reputação” e o card mostrou 0 → 665. Reproduzir no fluxo normal para separar pontuação líquida de penalidade.
- **Mentor e tour.** Atualizar depois de validar os atalhos e a sequência de telas. Validar clareza com uma pessoa iniciando a campanha.

## Beta.77 — Progressão pelo porte e primeira passada de interface

- [ADR-0103](../decisions/ADR-0103-progressao-pelo-porte-e-leitura-da-campanha.md) registra fundação só com nome, remoção da penalidade por faixa de complexidade e os ajustes nas telas. O Téo apresenta os atalhos e os critérios de escolha vigentes.
- O simulador de campanha, com o perfil da Startup e a estratégia de crescimento, chegou à Multinacional no 23º contrato. O escopo passou de 4 para 29 cartões nesse percurso. A simulação terminou o 30º contrato com cerca de R$ 2,54 milhões em caixa. É uma amostra de balanceamento. A experiência de uma pessoa iniciante ainda precisa ser observada.
- Na Game View a 1280 × 720, a Startup apresentou 3 a 5 entregas, 7 a 10 semanas e multas de 10% a 20%. As três propostas empataram quando a projeção usou o prazo inteiro. A Multinacional simulada apresentou 20 a 36 entregas, 24 a 52 semanas e multas de 26% a 40%. Usar todo o prazo deu resultado negativo em duas propostas e positivo na terceira, justificando manter a projeção secundária visível.
- Pela Unity CLI, passaram 446/446 de EditMode e 27/27 de PlayMode. A comparação Golden preservou 33/33 cenários. O PlayMode fechou o fluxo de prorrogação, confirmou a multa no acerto e conferiu o valor no escritório após o retorno. O build Windows confirmou a versão beta.77 no JSON de sessão e terminou o autoplay com todas as entregas e 2.995 pontos.
- Windows e WebGL foram gerados em `Documents\Unity\Kanban\Builds`. Em Chromium local, o WebGL beta.77 terminou o cenário de validação em autoplay com todas as entregas, 3.085 pontos e zero exceções de runtime observadas. O teste de duas fases da campanha foi feito no Editor. Os três PNGs temporários da Game View foram descartados após revisão (462.513 bytes lógicos).

## Polimento local do mural

- Risco como única classificação das propostas, entregas e prazo separados dos valores. Foram retirados o quadro da equipe, a dica de compra da previsão e o saldo para o prazo inteiro. A previsão, quando disponível, e o pagamento da fase seguem no cartão.
- Pela integração da Unity CLI com o Editor, passaram 10/10 em `TextTableTests` e 5/5 em `LayoutTests` (1024 × 768, 1280 × 720 e 1920 × 1080). Golden preservou 33/33. A Game View a 1280 × 720 mostrou a Startup e a Multinacional, esta com fases e previsão desbloqueada. Três capturas temporárias foram descartadas (489.714 bytes lógicos). Os builds antecedem este ajuste.

## Polimento local do escritório

- Porte concentra identificação e progresso. A visão geral mostra caixa, custo semanal, fôlego e entregas. Projetos mantém a consulta dos contratos e acertos sem a seção de medalhas. Servidor, estante e planta recebem visitas e respondem ao clique.
- Unity CLI no Editor: 10/10 textos e 5/5 layouts. Conferidos a Game View a 1280 × 720, os dois destinos de Evolução (Reputação e Valor da empresa) e as falas dos três itens ao clicar. A captura temporária foi descartada (124.129 bytes lógicos). Os builds antecedem este ajuste.
- Ajuste de hover posterior: Evolução exibe só o rótulo do botão. Mesas e móveis interativos exibem etiqueta sem moldura. Um objeto temporário no Unity Editor confirmou a ausência da moldura e a exibição da etiqueta na entrada e saída do ponteiro. O Test Runner atingiu o limite de tempo com a sessão em Play.
- Após esclarecimento, as etiquetas de hover de mesas, servidor, estante e planta foram retiradas. Os cliques continuam disponíveis.

## Retrato piloto da Duda

- O perfil foi aberto pela mesa da Duda em um cenário temporário no Unity Editor. Confirmados o retrato 32 × 40 com filtro Point, o sprite de jogo 16 × 20 e o encaixe a 1280 × 720. Os cinco testes de layout passaram pela Unity CLI. A [captura](../design/perfil-duda-32x40.png) foi preservada para comparar o piloto com o desenho anterior.
- Revisão do piloto: menos sombras e texturas, com rostos mais simples também na mesa. A Unity CLI confirmou as poses livre, trabalhando e cansada com sprites de 32 × 40 e a mesma área de 96 × 120 no cenário de teste. O Kanban continua com 16 × 20. [Comparação visual](../design/duda-mesa-piloto.png). Os testes de layout da rodada anterior foram feitos antes desta revisão, e os builds continuam anteriores ao piloto.

## Retorno à pixel art original

- O usuário optou pelos sprites de 16 × 20 na equipe, inclusive nos perfis. Os móveis e as cores de escritório e quadro voltaram ao visual anterior à rodada de ampliação. A versão local voltou à beta.77 e as mudanças anteriores nos fluxos foram preservadas.
- As quatro capturas temporárias da rodada revertida foram descartadas (578.224 bytes lógicos). As referências históricas da Duda continuam na documentação.
- Após o retorno, passaram 27/27 no PlayMode e 33/33 no Golden. O Editor confirmou a beta.77, sprite de 16 × 20 na equipe e 12 × 18 na cafeteira. O menu ficou aberto para o próximo Play.

## Perfil da equipe

- O perfil usa a composição aprovada com a identificação à esquerda e disponibilidade, produção base, salário, traço e próxima promoção à direita. O retrato é um busto neutro de 16 × 20. A demissão exige confirmação com o custo apresentado.
- No Unity Editor, o perfil do Beto mostrou a promoção bloqueada com 0 XP. Ao atingir 100 XP em uma campanha descartável, a promoção para Pleno descontou R$ 2.125. Cancelar a demissão manteve a equipe e confirmar removeu o Beto. O perfil da Duda manteve a demissão bloqueada enquanto era a única QA.
- Pela Unity CLI integrada ao Editor, passaram 10/10 em `TextTableTests` e 27/27 no PlayMode, incluindo a cobertura de layout em 1024 × 768, 1280 × 720 e 1920 × 1080.
- A [captura em 1280 × 720](../design/perfil-equipe-validacao.png) fica na documentação. Foram descartados 4.414 bytes lógicos em metadados gerados para a captura temporária em Assets. Os builds antecedem este ajuste.

## Produção semanal nos dois perfis

- A conta passou a partir do nível e mostrar traço, melhorias e cansaço separadamente. A falta parcial aparece na abertura da semana, reduz o tempo disponível em 20% e fica no histórico da semana seguinte. [ADR-0104](../decisions/ADR-0104-capacidade-semanal-nos-perfis.md).
- Game View em 1280 × 720 com uma campanha descartável. A Ana mostrou 43 pts/semana com 60 de energia no [escritório](../design/perfil-escritorio-producao-editor.png). Com falta parcial e cartão atribuído, mostrou 34 pts/semana no [Kanban](../design/perfil-kanban-producao-editor.png) e também ao reabrir seu perfil no escritório na mesma semana. A Duda em férias mostrou zero pontos. As duas capturas finais foram movidas para a documentação sem recompressão.
- Unity CLI no Editor: 447/447 em EditMode e 5/5 em `LayoutTests`. Golden master: 33/33 cenários preservados. O Editor voltou à cena do menu. Os builds ainda são anteriores a este ajuste.
- A campanha automática com a primeira semente e contratos de risco médio abriu o 23º contrato como Multinacional. Essa amostra é uma verificação de progressão com a nova capacidade. A curva de risco e a repetição entre os portes ainda pedem comparação em mais campanhas.

### Modificadores compactos

- A capacidade do escritório usa os pontos nominais com traço e melhorias. O Kanban aplica também os efeitos da semana. Os ícones são desenhados na paleta de `ToolIcons`.
- Unity CLI no Editor: 10/10 na tabela de textos. Na Game View a 1280 × 720, a Ana com melhorias mostrou 70 pts no [escritório](../design/perfil-escritorio-modificadores-editor.png) e 44 pts no [Kanban](../design/perfil-kanban-modificadores-editor.png) com cansaço e falta parcial. Conferidos a área de ponteiro dos efeitos, a abertura e o fechamento dos detalhes por hover e pelo foco do EventSystem. As duas capturas finais foram movidas para a documentação. O Editor ficou no menu.

### Bloco de base e espaçamento

- Base do nível abre a fileira com valor neutro e detalhe por senioridade. Traço e efeitos mantêm o sinal da variação. Aplicada e documentada a [escala de espaçamento](../design/visual-identity.md#espaçamento-da-interface), com faixa própria abaixo da fileira para o detalhe.
- Conferência na Game View a 1280 × 720. O Beto apareceu com 60 de base e +12 de Veloz no [escritório](../design/perfil-base-escritorio-editor.png). No [Kanban](../design/perfil-base-kanban-editor.png), o cenário controlado reuniu os seis blocos com intervalos de 16 unidades, ocupando 752 das 768 unidades do painel. O detalhe da última posição permaneceu dentro da largura e da faixa reservada. Duas capturas finais movidas para a documentação.
- Unity CLI no Editor: 5/5 em `LayoutTests` e 10/10 em `TextTableTests`.

### Efeitos das melhorias

- A tela de melhorias compara com o nível ativo e apresenta o ganho incremental. O perfil lista as fontes de produção da pessoa. O feedback do quadro cita a melhoria quando ela é a única fonte de um problema evitado.
- Game View a 1280 × 720. [Homologação](../design/melhorias-efeitos-editor.png) mostrou apenas 15% menos chance de ajuste do cliente quando Testes automatizados já estava comprado. O [perfil da Duda](../design/perfil-melhorias-origem-editor.png) mostrou 69 pts/semana com o bônus dos Testes automatizados, sem misturar IA de Dev ou Nobreak. As capturas finais foram movidas para a documentação. O golden master preservou 33/33 cenários.
- Unity CLI no Editor: 10/10 em `TextTableTests`, 33/33 em `ToolsTests` (incluindo atribuição de atraso evitado com uma ou várias fontes) e 5/5 em `LayoutTests`.

### Blocos individuais e contexto dos riscos

- Perfis mostram um bloco por melhoria relevante, com base e traço fixos ao paginar. O quadro explica os fatores registrados em bugs e atrasos e atribui problemas evitados às melhorias que mudaram o sorteio. [ADR-0104](../decisions/ADR-0104-capacidade-semanal-nos-perfis.md).
- Com a partida aberta no quadro, o perfil foi instanciado fora da câmera da partida e conferido a 1280 × 720. A página 2 manteve base e traço visíveis e mostrou os dois efeitos dos Testes automatizados. Cinco verificações pontuais passaram no Editor, por chamada direta, incluindo textos e atribuição de atraso evitado. Também foi simulado um bug com senioridade, Veloz e uso de IA registrados. Golden 33/33.
- O Test Runner do Editor em Play atingiu o tempo limite. A tentativa com uma instância isolada foi encerrada sem gerar relatório, e sua cópia de 1.684.460.556 bytes lógicos foi descartada. A suíte de layout, incluindo o novo teste de paginação, segue pendente. A partida aberta foi preservada.

### Bloco único de Melhorias

- A pedido do usuário, voltamos a uma fileira sem paginação. O bloco Melhorias mostra a variação total de pontos e identifica as fontes de produção no detalhe. Efeitos individuais continuam no catálogo e no feedback de risco do quadro. O teste de regressão passou a cobrir o agrupamento com várias compras ativas.
- Unity CLI no Editor: 10/10 em `TextTableTests` e 6/6 em `LayoutTests`, incluindo o perfil com várias melhorias ativas em três resoluções.

### Retratos e expressões

- Recompilação pela Unity CLI e conferência na Game View a 1280 × 720 em uma empresa descartável. Conferidos [o perfil do Max](../design/perfil-max-expressoes-editor.png) e [18 sprites de Max, Duda e Beto](../design/expressoes-equipe-editor.png) renderizados no Editor. A grade de 16 × 20 e o filtro Point foram verificados nos sprites da comparação. O Editor saiu de Play ao fim da conferência.
- Os retratos receberam variantes no escritório e no Kanban. Com uma partida aberta, a Unity CLI compilou o renderizador em memória e exibiu [15 variantes de Max, Duda e Beto](../design/variacoes-de-retrato-editor.png), todas em 16 × 20 com filtro Point. A seleção das variantes dentro dos perfis fica para a próxima entrada em Play. O script de conferência ocupava 26.906 bytes lógicos e foi descartado.
- O elenco com nome recebeu [24 modelos fixos](../design/elenco-pixel-art-editor.png), conferidos na grade 16 × 20 com filtro Point. A Game View confirmou a variante sorrindo no perfil da Duda. Unity CLI no Editor: 6/6 testes de aparência e 1/1 de nomes únicos. O Editor voltou ao menu.

## Contratos vivos — beta.78 a beta.84
Sete etapas da [ADR-0106](../decisions/ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md), uma beta por etapa, com o andamento e os números de cada uma no [plano](ajustes-parte-8.md): eventos como trocas e nota do cliente (beta.78), eventos reais e falas do quadro (beta.79), Téo só no começo e faixa que ensina (beta.80), fim do contrato como entrega e marcos da empresa (beta.81), escritório com ranking de valor, visão geral com detalhe e Projetos em três colunas (beta.82), efeitos de recompensa (beta.83) e áudio por contexto (beta.84). Na validação final: EditMode 481/481, PlayMode 28/28, golden master 33/33 sem regravar, simulador com a progressão da beta.79 e nenhuma semana travada.
