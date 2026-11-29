# Ajustes, parte 7 — revisão do jogo antes da validação

A revisão começou pela beta.53 (`e71b36b`, branch `main`) em 20/11/2026. O fluxo, os achados e o inventário a seguir registram essa primeira passagem. A implementação e a validação da beta.54 estão em [Ordem da revisão por mecânica e tela](#ordem-da-revisão-por-mecânica-e-tela).

## Fluxo da campanha

**Jogar** funda a primeira empresa. **Continuar** abre a última empresa e passa pelo escritório, mesmo com contrato ativo. No escritório, o jogador compara as propostas, aceita uma, recebe o sinal e entra no quadro. Durante o projeto, mover e atribuir cartões prepara o trabalho. Encerrar o dia executa o trabalho e cobra salários. Retornar ao escritório permite consultar a empresa e programar pausas. A entrega fecha o contrato e afeta caixa, reputação e progressão.

As colunas, a equipe, o prazo e os marcos mudam com o contrato e o porte. O primeiro contrato seguro que foi jogado tinha Backlog, A Fazer, Desenvolvimento, Testes e Pronto. O Portal do Aluno tinha mapa e parcelas por marco. A campanha é a entrada normal. O tutorial de lições e a partida de validação são acessíveis por `?tutorial` e `?validacao` no build atual. Há também o tour contextual do Téo dentro da campanha. [ADR-0045](../decisions/ADR-0045-menu-e-saves-da-campanha.md) · [ADR-0076](../decisions/ADR-0076-marcos-e-mapa-de-dependencias.md)

As regras ficam em Gameplay e a interface é montada com uGUI em código. `Company` guarda o estúdio e o contrato. `GameState` executa o quadro e registra as ações no diário. Ao sair para o escritório, o diário é salvo. A volta ao contrato reconstitui o quadro pela semente e pelo diário. Na WebGL, `WebStorage` usa `localStorage` pela ponte do jogo. [ADR-0082](../decisions/ADR-0082-projeto-continua-cafe-e-ordem-da-fila.md) · [Storage](../../Assets/_Project/Scripts/Core/Storage/Storage.cs) · [GameScreen](../../Assets/_Project/Scripts/UI/GameScreen.cs)

## Evidência da primeira passagem

| Ambiente | Resultado |
|---|---|
| Unity 6000.6.9f1 + CLI 1.0.0 | Editor local conectado. EditMode **399/399**, PlayMode **14/14**. A CLI foi usada para iniciar e encerrar apenas a sessão de teste em Play. |
| Simulador .NET | Golden master **33/33**. Em `tiers`, 16 campanhas automáticas cruzaram o maior porte em 20 ou 21 contratos e terminaram em 1º no ranking, sem dívida. O robô escolhe a proposta intermediária e gere contratações, compras e crédito. Isso dá um ponto de partida para medir a progressão de pessoas iniciantes. |
| WebGL beta.53, navegador interno, 1280×720 | Empresa de teste no Fácil até o dia 5 do contrato seguro. Ações com ponteiro no canvas, incluindo reordenação nas duas filas, bloqueio de WIP, atribuição, evento, café, retomada e recarregamento do navegador. |
| Editor, Play Mode | Empresa em memória no Normal. Fundação, mural, contrato seguro, início, dica, encerramento do dia e tela de resultado. O simulador conduziu o restante do contrato até **4/4** entregues. O botão do resultado voltou ao escritório e Finanças mostrou o contrato. Um contrato adicional simulado abriu a Microempresa. No Portal do Aluno, o mapa abriu pelo briefing e pelo quadro, com o primeiro marco atualizado para **R$ 11.586 (atrasado, 80%)**. Mapa inspecionado em captura de 1280×720. |

Os testes de layout usam resoluções simuladas e invocam botões pelo código. A passagem WebGL exercitou o caminho do ponteiro, enquanto a do Editor usou os controles da cena via CLI e o simulador para alcançar estados posteriores. Na beta.53, a passagem no navegador parou antes do resultado. A verificação semanal da beta.54 está registrada mais abaixo. A experiência sem instrução prévia e a avaliação com participantes seguem pendentes.

## Registro de achados

| ID | Tipo e evidência | Caso para resolver ou decidir |
|---|---|---|
| REV-01 | **Perda de progresso reproduzida na WebGL.** Salvei pela visita ao escritório, retornei ao dia 1, cancelei o café da Duda e movi KF-03 para A Fazer. Ao recarregar e abrir a campanha, a folga voltou e o cartão estava no Backlog. As atribuições anteriores, já salvas, foram mantidas. | Persistir as ações que alteram a partida. Depois de mover, reordenar, atribuir, cancelar pausa ou responder a um evento, recarregar e comparar o estado. Medir latência e volume de escrita no navegador, tratar falha de armazenamento. Na beta.54, o desenvolvedor dispensou a migração de saves anteriores. |
| REV-02 | **Dois valores rotulados como caixa/orçamento na ida ao escritório.** Após uma penalidade de R$ 200 no dia 1, o quadro mostrou R$ 36.265 e o escritório R$ 36.465. O quadro retomou corretamente os R$ 36.265. | Decidir se a consulta deve mostrar o caixa atualizado do projeto, o caixa de abertura do contrato com esse rótulo, ou ambos. Verificar também folha, marcos, juros e acerto, sem lançar valor duas vezes. |
| REV-03 | **Dias diferentes no mesmo contrato.** Resultado mostrou “DIAS USADOS 8”. Finanças mostrou 7/13d. A tela final usa o dia corrente; o histórico de Finanças usa dias efetivamente encerrados. | Definir os rótulos ou padronizar a medida. Verificar entrega antes de encerrar o último dia, prazo esgotado e registro JSON. |
| REV-04 | **Abas do resultado ausentes em campanha.** No Editor, o contrato terminou e a tela tinha Voltar ao escritório e Menu, sem “Resultado por conceito” e “Ferramentas e fluxo” como abas. `SettleContract` limpa o contrato ativo antes de `ShowResultSoon` consultar `IsOfficeRun`, que exige contrato ativo; com isso, a chamada que exibe as abas fica sem efeito. | Reproduzir no build e testar resultado com e sem ferramentas e CFD, abas, ações de saída e ausência de crédito duplicado. [GameScreen](../../Assets/_Project/Scripts/UI/GameScreen.cs) · [ResultOverlay](../../Assets/_Project/Scripts/UI/ResultOverlay.cs) |
| REV-05 | **Texto do evento descolado do quadro.** No dia 4, “Defeito crítico nos testes” afirmou que os testes de Login acharam um defeito enquanto KF-01 seguia em Desenvolvimento e Testes estava vazio. Pedir dica e escolher Investigar funcionaram. | Decidir se o evento acompanha a entrada em Testes ou se a fala deve se adequar ao estado real do cartão. Exercitar um jogador rápido e um lento antes de mudar o gatilho. |
| REV-06 | **Acesso a saves antigos limitado no código.** Carregar mostra até sete empresas e um aviso de quantas ficaram de fora, sem controle para alcançá-las pela lista. Validado com uma empresa na WebGL. O caso com oito ainda precisa ser reproduzido. | Criar oito saves descartáveis. Conferir abertura, exclusão e retorno à lista de qualquer empresa por rolagem ou paginação. [CampaignMenuPanels](../../Assets/_Project/Scripts/UI/CampaignMenuPanels.cs) |
| REV-07 | **Sobreposição na atribuição.** Em 1280×720, “80% DO DIA” encostou nos rótulos Energia/Moral na linha da Ana ao escolher pessoa para KF-06. O menu abria e a atribuição funcionou. | Conferir com nomes, números e traços longos, inclusive perto da última coluna. Medir as áreas de leitura e toque no estado normal e com WIP cheio. |
| REV-08 | **Reordenação passou no navegador.** KF-06 subiu ao topo do Backlog. Em A Fazer, KF-01 passou à frente de KF-06, sem avançar o dia nem alterar a pontuação. | Repetir arrasto no Game View com mouse e testar alvos entre cartões, soltura fora da coluna e fila rolada. O teste do Editor via regra confirmou a reordenação, sem exercitar o gesto. |

## Roteiro por tela e controle

`Web` indica interação observada no build. `Editor` indica controle acionado via CLI em Play. As ações restantes ficam na última coluna para a rodada de cada grupo. Para cada controle, anotar o objetivo da ação, o que o jogador vê depois do clique e como volta ou desfaz quando couber.

| Tela | Controles e estados | Cobertura e casos a completar |
|---|---|---|
| Carregamento WebGL | Progresso, ajuda de tela cheia, aviso em tela estreita, falha e Limpar cache e recarregar | Web abriu pelo endereço local e recarregou. Falha controlada, recuperação e tela estreita a testar. Ver se a orientação sobre formulário pertence ao percurso comum ou ao link da validação. |
| Menu | Jogar/Continuar, Novo jogo, Carregar, Créditos, Opções, Sair no Windows | Web abriu Jogar sem save e Novo jogo. Carregar abriu a empresa de teste. Continuar com duas empresas, save faltando e saída no Windows a testar. Jogar e Novo jogo levam à mesma escolha no primeiro acesso. |
| Fundação | Nome, Fácil, Normal, Difícil, Pesadelo, Fundar empresa e Fechar | Web percorreu as dificuldades e fundou no Fácil. Editor fundou no Normal. Nome em branco ou limite, e voltar sem criar, a testar. |
| Carregar | Abrir, Apagar, segundo clique, Fechar | Web abriu o save e viu a confirmação de exclusão. Exclusão em save descartável, cancelar a confirmação, oito saves e empresa falida a testar. |
| Opções e privacidade | Volume ±, Trilha ±, Lento/Normal/Instantâneo, Reduzir movimento, Português, Tela cheia no Windows, política, Apagar meus dados, Fechar | Web mudou volume, trilha, velocidade e redução; conferiu o estado e abriu a política. Idioma tinha só Português. Persistência de cada opção ao reabrir, efeito audível, tela cheia e apagar dados em ambiente isolado a testar. |
| Créditos | Site do desenvolvedor e Fechar | Web abriu e fechou, com leitura da tela. Abertura externa pelo botão a verificar. |
| Escritório e tour | Continuar, Pular tour, objetos destacados, menu, mural, porta bloqueada/ativa, ranking Reputação/Valor, Visão geral, Finanças, Melhorias, Porte, mesas e café | Web viu tour e pulou, conferiu troca de ranking, abriu painéis e atravessou a porta. Percorrer todas as etapas do tour, conferir acesso aos painéis com contrato ativo, agência do jogador após a aceitação e decoração por porte. |
| Mural | Comparar Segura/No tamanho/Ambiciosa, Aceitar contrato e Fechar | Web aceitou a Segura e viu sinal e ida automática ao quadro. Editor aceitou Segura e intermediária em contextos diferentes. Alternativas, cliques repetidos, indisponibilidade durante contrato e previsão por dificuldade a revisar. |
| Finanças | Fluxo de caixa, Projetos, Banco e investidores, Aceitar investimento, Contratar empréstimo, abater, quitar e Fechar | Web conferiu três abas no estado inicial. Editor viu Projetos após entrega. Tomar e quitar com caixa suficiente/insuficiente, dívida emergencial, travas de contrato e consistência dos valores a testar. |
| Melhorias | Abas Equipe, Qualidade, Fluxo e métricas, Infraestrutura e IA. Seletores de estágio, compra, ativação de IA e Fechar | Web abriu as categorias e selecionou estágio de IA; viu opções bloqueadas e desbloqueadas. Compra, pré-requisito, caixa insuficiente, troca de plano e consequência no resultado a testar. |
| Pessoas | Mesa livre, Abrir vaga, Entrevistar, Ver perfil, Contratar, Promover, Demitir e Fechar | Web abriu vaga, entrevistou, viu traço e abriu os dois tipos de perfil. Contratação, lotação, promoção nos níveis disponíveis, demissão e confirmação a testar. A carreira e o nível Tech Lead já aparecem no perfil. [Company](../../Assets/_Project/Scripts/Gameplay/Office/Company.cs) |
| Café | Acionar máquina, Mandar para o café, estado marcado, Fechar; no quadro, perfil, Cancelar o café e Voltar ao quadro | Web marcou Duda, viu a folga ao retornar e cancelou pelo perfil no quadro. Aplicação no dia de trabalho, descanso de pessoa já escalada e cancelamento no próprio painel como decisão. |
| Porte e falência | Abrir porte, metas e desbloqueios, Fechar, reconhecer novo porte, fundar outra empresa e Menu após falência | Web abriu o porte. Editor reconheceu a promoção a Microempresa. Testar as demais transições, falência e reabertura da empresa falida. |
| Briefing e mapa | Começar dia 1, Ver mapa, Fechar, acesso no HUD, Escape | Web abriu o briefing e iniciou. Editor abriu o mapa pelos dois caminhos, fechou e viu o primeiro marco pago. Testar teclado, maior contrato, textos longos e ausência de mapa em contrato sem marcos. |
| Quadro | Arrastar, reordenar fila, selecionar/remover/trocar responsável, alternar escala quando liberada, perfis, Dica, avisos anterior/próximo, Encerrar dia e Voltar ao escritório | Web confirmou fila, WIP, salto inválido, atribuição e retorno. Editor acionou Dica e Encerrar dia. Conferir escala automática liberada, remoção e troca, edição perto das bordas, clique em Dica com tour, dependências, revisão, deploy e estados com mais colunas. |
| Eventos | Pedir dica, escolher uma das opções, ver consequência e retomar | Web testou dica e Investigar. Escolhas alternativas, evento simultâneo a um salvamento, resultado após retorno e layout em outras resoluções a testar. |
| Resultado | Conceitos, Ferramentas e fluxo, Voltar ao escritório/Jogar de novo, Menu, Baixar registro JSON na WebGL | Editor mostrou resultado de entrega e voltou ao escritório. REV-04 para as abas. Testar prazo, orçamento, download, Menu, jogar novamente e reconhecimento de entrega no contrato seguinte. |
| Tutorial e validação | Continuar, pular, concluir lição/partida, baixar registro; entradas especiais | Código e testes existentes consultados. A rodada com pessoas está aberta conforme o [protocolo](../product/validacao/protocolo.md). |

## Ordem da revisão por mecânica e tela

**Atualização de 20/11/2026.** O desenvolvedor escolheu começar por perfil, execução e economia semanal. O trabalho da beta.54 está em [ADR-0083](../decisions/ADR-0083-campanha-semanal.md). A revisão de fila e movimento vem antes da revisão do tour.

A calibração final executou 4.608 contratos com `dotnet run --project Tools/Simulator -- weekly`, 64 sementes para cada oferta, porte e dificuldade. Na Garagem, no Normal, a Segura entregou no prazo em 56/64 execuções com quatro semanas, a No tamanho em 49/64 com oito e a Ambiciosa em 41/64 com dez. A segunda rodada ampliou a amostra usada na estimativa e elevou o teto para 24 semanas. A Ambiciosa de Média Empresa no Normal passou de 10/64 para 33/64. A de Pequena Empresa no Pesadelo passou de 5/64 para 35/64. Alguns recortes ainda excedem a faixa planejada, como a Ambiciosa de Grande Empresa no Normal (44/64). As simulações usam escala automática e uma equipe de referência para cada porte.

Nas trajetórias que sempre escolhem No tamanho (`tiers`), 13 de 16 chegaram a Gigante em até 30 contratos, com uma falência no Pesadelo. Com Segura até sair da Garagem (`tiers segura-no-inicio`), chegaram 14 de 16, com uma falência no Difícil. As quatro trajetórias do Normal chegaram a Gigante nas duas estratégias. Na beta.53, 16 de 16 chegavam em 20 ou 21 contratos. As simulações medem a capacidade do jogador automático. Faltam partidas com pessoas para avaliar dificuldade, repetição e compreensão das contas.

Na WebGL em 1280×720, foi possível iniciar no Normal, conferir R$ 1.275 por semana no perfil de Beto, mover um cartão e recarregar, recuperar a posição do cartão, atribuir pessoas e entregar manualmente os três cartões em quatro semanas. O caixa caiu R$ 3.750 no primeiro encerramento e o acerto mostrou R$ 17.250 de receita, R$ 15.000 de folha e R$ 2.250 de lucro. A última entrega ocorreu depois de encerrar a quarta semana, sem pagar uma quinta. A rodada revelou referências a dias no briefing, na escala e no resultado. Esses textos e o critério da medalha de entrega antecipada foram corrigidos.

O Unity Editor confirmou 404/404 EditMode e 14/14 PlayMode na versão final. O golden master diário deu 33/33. Os builds Windows e WebGL foram gerados no Editor. Na WebGL final, a empresa de teste retomou com R$ 27.250 e uma entrega, abriu a segunda proposta e mostrou o mural e o briefing atualizados. O executável Windows foi gerado e seus arquivos de jogo conferidos. A partida manual foi feita na WebGL.

Em 20/11/2026, o desenvolvedor definiu que cada mecânica será revisada junto dos controles e telas que a apresentam. Depois vêm as transições que ligam essas partes e o tour. A sequência abaixo é uma proposta para aplicar essa decisão. Os achados numerados continuam sendo usados como referência.

1. **Fila, movimento e WIP.** Cartão, colunas e avisos de movimento.
2. **Atribuição, trabalho e turno.** Menu do responsável, escala manual e automática, perfil, pausa e Encerrar semana.
3. **Dependências, marcos e eventos.** Cartão bloqueado, mapa, aviso e escolhas de evento.
4. **Entrada e retomada.** Jogar, Continuar, fundação, lista de saves e opções. A perda de ações é um defeito transversal já reproduzido. Usar as ações aprovadas nas rodadas anteriores como casos de regressão do diário.
5. **Contratos, resultado e contas.** Mural, briefing, resultado, caixa e histórico em Finanças.
6. **Gestão e progressão.** Perfis, contratação, promoção, melhorias, crédito, ranking e porte.
7. **Integração e tour.** Jogar da fundação ao segundo contrato, conferir as transições e só então revisar as etapas, falas, destaques e pulos do tour do Téo. Mapear também quais explicações pertencem ao momento em que uma função é desbloqueada.

### Primeira rodada — fila, movimento e WIP

**Já observado:** na WebGL, foi possível reordenar Backlog e A Fazer sem passar o dia nem mexer na pontuação. Pular uma coluna ou tentar ocupar uma coluna cheia bloqueou o movimento, mostrou a explicação depois da soltura e custou pontos e caixa.

**Confirmado no código:** o jogador pode puxar um cartão comum do meio de A Fazer se o próximo estágio aceitar. A ordem organiza o trabalho, enquanto a regra de prioridade é obrigatória para o cartão crítico. O duplo clique tenta a próxima coluna e passa pelas mesmas regras do arrasto. Durante o arrasto, a interface sinaliza se o destino aceita o cartão. Na reordenação dentro da própria fila, a posição de inserção só é calculada ao soltar. [Regra de movimento](../../Assets/_Project/Scripts/Gameplay/RuleEngine.cs) · [Interação do quadro](../../Assets/_Project/Scripts/UI/BoardView.cs)

**Proposta para decidir:** manter a ordem da fila flexível, com prioridade obrigatória para os críticos. Mostrar a posição de inserção antes de soltar e explicar no próprio quadro o motivo de um destino inválido, como “Desenvolvimento cheio · 2/2”. Conferir se arrastar e dar duplo clique deixam claro quando a ação é uma tentativa que pode gerar penalidade. A regra e o custo das tentativas inválidas seguem em revisão.

**Próxima verificação:** exercitar separadamente tentativa de puxar um cartão do meio, presença de um crítico, etapa incompleta, WIP cheio, soltura fora do quadro e duplo clique. Registrar o que permanece no cartão e o que aparece só no aviso. A rodada fecha quando a ordem, a vaga e o motivo da recusa são previsíveis pelos controles, em contratos curtos e com fila longa.

## Situação dos achados por grupo

| Grupo | Ordem proposta e situação | Critério para fechar |
|---|---|---|
| 1. Retomada e saves | A recarga no meio da semana foi verificada na WebGL. Falta revisar os avisos de falha e a lista de empresas. REV-01 e REV-06. | Salvar e reabrir a campanha no mesmo estado após recarregar, com aviso útil quando o save falhar. Qualquer empresa criada pode ser encontrada e aberta. |
| 2. Resultado e finanças | Revisão inicial feita. Requer decidir o que os dois valores de caixa e dias significam. REV-02 a REV-04. | A mesma entrega se explica no quadro, no resultado e no escritório. As abas do resultado aparecem no estado da campanha adequado. |
| 3. Primeiro contrato e leitura | Revisão inicial feita. REV-05, REV-07 e REV-08. | Da criação ao primeiro cartão entregue, o jogador consegue prever a próxima ação, identificar impedimentos e encontrar o retorno. Repetir em 1024×768, 1280×720 e 1920×1080, incluindo mapa, evento e resultado. |
| 4. Gestão do estúdio | Inventário feito. Rodada de testes de gestão pendente. | Abrir, confirmar, cancelar e conferir o efeito de cada ação de equipe, crédito, melhorias, ranking e porte. Mensagens de indisponibilidade explicam o motivo. |
| 5. Progressão e validação com pessoas | Simulação de referência feita. Sessões com pessoas pendentes. | Comparar decisões, contratos e caixa no começo e no fim em cada dificuldade. Aplicar o protocolo com dados reais para avaliar autonomia e aprendizado. |

**Decisões de design para discutir.** A primeira é se Aceitar contrato deve levar imediatamente ao briefing, como hoje, ou deixar a Sala do Projeto como passo explícito após o aceite. A segunda é até onde o tour deve orientar o primeiro trabalho e se as lições em separado voltam a ter entrada. A terceira é como mostrar os números de um projeto em andamento, conforme REV-02 e REV-03. A quarta é o que distingue as quatro dificuldades para quem joga e em que momento uma campanha merece ser considerada concluída.

**Escopo de expansão para avaliar depois da revisão.** Esta versão já tem promoção até Tech Lead sob condições, número de estações por porte, relatório de ferramentas, CFD quando liberado e trilhas por contexto de jogo. Acompanhar se essas bases precisam ficar mais visíveis ou se o jogo ganha com estações compráveis, licenças recorrentes, novas opções de WIP, revisão explícita do cliente, trilha mais adaptativa, inglês e build Linux. São propostas condicionadas às respostas do playtest.

## Contratos por porte e marco — beta.55

A proposta define o número de cartões pelo porte, até 10 iniciais. A previsão usa a equipe real e incorpora QA, capacidade, eventos e retrabalho. A fila admite até 12 cartões ativos. A regra de dependência e o marco ficam no quadro, com log e demonstrativo da parcela. A decisão está no [ADR-0084](../decisions/ADR-0084-escopo-e-marco-no-kanban.md).

O simulador executou 4.608 contratos em 72 combinações de porte, dificuldade e tipo de proposta. Em 63 combinações, a taxa ficou na faixa definida para a proposta. No Normal, a Garagem ficou em 56/64, 50/64 e 40/64 entregas no prazo, com 4, 8 e 10 semanas. Na Gigante, os resultados foram 59/64, 52/64 e 29/64, com 9, 14 e 18 semanas. Há exceções, como a Ambiciosa da Gigante no Pesadelo, com 20/64 em 24 semanas. O aumento de equipe pode reduzir o prazo estimado entre dois portes, embora cresça o escopo. As 32 campanhas automáticas de referência chegaram à Gigante em até 30 contratos, sem falências, metade sempre na No tamanho e metade começando na Segura. Falta medir autonomia e percepção de risco com pessoas.

Na WebGL, a primeira Segura do Normal entregou os três cartões em quatro semanas por R$ 2.250 de lucro. No contrato de referência de porte Gigante, a marcação destacou três cartões. Uma tentativa fora da ordem deixou o cartão na fila e registrou a penalidade de R$ 200. Fechar o último cartão do marco na semana 7 fez o caixa passar de R$ 1.051.940 para R$ 1.266.070. Finanças mostrou a parcela de R$ 214.130 na semana 7. Após recarregar a WebGL final em 1280×720, o menu, o escritório, o quadro e Finanças mostraram o mesmo saldo de R$ 1.266.070. O fôlego foi recalculado para 57 semanas e a faixa da equipe comportou oito pessoas. [Captura da validação](beta55-marco-financas.jpg). Os builds de Windows e WebGL foram gerados pelo Unity Editor via CLI. O Editor confirmou 409/409 EditMode e 15/15 PlayMode. O golden master deu 33/33.

## Previsão semanal e entregas em duas fases — beta.56

Os quadrados passaram a estimar as semanas restantes na etapa, com a escala atual. Os pontos mostram o esforço e o progresso. A pontuação pedagógica de impedimento vale −25 e indica a tarefa que falta no log. Propostas curtas usam um único quadro. Em propostas elegíveis, a primeira entrega recebe 35% e volta ao escritório. O jogador abre o quadro da próxima fase pela porta, com o mesmo caixa e calendário. A decisão está no [ADR-0085](../decisions/ADR-0085-previsao-e-fases-jogaveis.md).

O Unity Editor aprovou 413 testes EditMode e 15 PlayMode. O teste de campanha grande cobre aceite da primeira fase, retorno ao escritório, abertura da segunda e continuidade da semana e do saldo. O golden master manteve 33/33. A calibração fez 4.608 simulações em 72 combinações. A Garagem no Normal manteve 4, 8 e 10 semanas, com 56/64, 50/64 e 40/64 no prazo. A Ambiciosa da Gigante no Pesadelo ficou em 14/64 com 24 semanas. Em 15 de 16 campanhas simuladas por estratégia, a empresa chegou à Gigante em até 30 contratos. A legibilidade da previsão e o risco nas propostas finais ainda precisam de avaliação com jogadores.

Na WebGL, em 1280 × 720, a primeira fase do cenário Universidade Atlas mostrou a parcela de R$ 254.275, também registrada em Finanças. A fase 2 abriu na semana 9 de 19, com o mesmo saldo de R$ 1.296.171 e sete cartões próprios. A semana, o saldo e o escopo conferiram após recarregar a página. Em 1920 × 1080, puxar AP-11 antes de AP-10 registrou −25 pontos, R$ 0 e a tarefa exigida. AP-10 mostrou dois quadrados para 140 pontos de desenvolvimento e passou a um quadrado com 50 pontos restantes após o fechamento. [Captura do aceite](beta56-fase-webgl.jpg).

Na Garagem, a proposta Segura abriu um quadro com três cartões e quatro semanas. A primeira semana custou R$ 3.750 e terminou com duas etapas concluídas, ambas antes previstas em um quadrado. Um atraso em QA exigiu R$ 300 de hora extra. A janela Entrega final permitiu mover o cartão pronto depois da quarta cobrança. O acerto parcial pagou por dois dos três cartões e aplicou multa de R$ 1.150.

Os builds finais de Windows e WebGL foram gerados no Editor aberto via Unity CLI. Na WebGL final, o rótulo Entrega final ficou separado do orçamento em 1280 × 720 e o briefing de Matrícula online mostrou o texto completo em 1920 × 1080.

## Escala no rodapé e calibração — beta.57

Atribuição pelo + e por arrasto iluminam as pessoas elegíveis na faixa de Desenvolvimento ou Testes. Troca e remoção preservam pontos e usam o diário. Corrigida a identificação do avatar no segundo cartão de uma pessoa com múltiplas atribuições e o reaproveitamento da estimativa entre equipes com traços diferentes. [ADR-0086](../decisions/ADR-0086-escala-no-rodape-e-calibracao.md).

Foram 9.216 simulações, 72 combinações com duas amostras de 64. A Ambiciosa da Gigante no Pesadelo passou de 14 para 27 entregas em 64 ao usar 26 semanas. Na segunda amostra, foram 44 de 64. Entre as duas amostras, 70 das 72 combinações ficaram nas faixas de entrega planejadas. As Ambiciosas de Micro e Pequena no Fácil ficaram em 65,6% e 73,4%. Manteve-se a ordem de prazos das propostas. As duas estratégias automáticas levaram 15 de 16 empresas a Gigante em até 30 contratos, sem falências.

O Unity Editor aprovou 414 testes EditMode, 16 PlayMode e o simulador manteve 33/33 resultados de referência. A revisão com a pessoa que relatou a dificuldade com o menu segue pendente.

Na WebGL, o + destacou Ana e Beto para Desenvolvimento em 1280 × 720. O clique atribuiu Ana e o arrasto trocou para Beto, com o cartão na mesma coluna. Em 1920 × 1080, o cartão em Testes destacou Duda e foi atribuído a ela por arrasto. Soltar sobre uma pessoa de Desenvolvimento preservou Duda, o saldo e a semana. Remover o responsável de outro cartão funcionou e o clique normal abriu o perfil. A recarga preservou a atribuição e a remoção. [Captura do destaque](beta57-escala-webgl.jpg). Os builds finais de Windows e WebGL foram gerados no Editor via Unity CLI.

Na revisão do perfil no quadro, o texto de rendimento base ainda menciona pontos por dia na campanha semanal. Pendência para revisão de textos do perfil.

## Arrasto, dependências e reserva — beta.58

O quadro novo marca a posição de inserção durante o arrasto e rola a coluna nas bordas. O retorno manual conserva o progresso e o QA reprovado continua devolvendo a A Fazer. O fechamento semanal impede cobrar ou trabalhar se houver dependência pendente em etapa de trabalho. A regra usa o aceite em Pronto. [ADR-0087](../decisions/ADR-0087-retornos-e-reserva.md).

Em 9.216 simulações, a reserva variou de duas a doze semanas. As taxas agregadas de entrega foram 94,9% na Segura, 77,9% na No tamanho e 64,3% na Ambiciosa. A primeira Segura no Normal teve plano de quatro semanas, reserva de duas e 64/64 e 61/64 entregas no prazo. A Ambiciosa de Gigante no Pesadelo ficou em 17 + 11 semanas, com 34/64 entregas em cada amostra. Na estratégia No tamanho, 16/16 empresas chegaram à Gigante. Na estratégia que começa pela Segura, 15/16 chegaram e uma faliu no Difícil. As taxas vêm do simulador com equipe de referência.

A validação automatizada passou em 417 EditMode, 16 PlayMode e 33 resultados de referência. Em dois cenários no Editor, a primeira Segura terminou em cinco das seis semanas. A semente 7127 teve um atraso em QA e a 7102, uma reprovação.

Na WebGL, a ordem vertical mudou, a linha de inserção apareceu na troca de coluna e o retorno manual ficou salvo após recarga. Recuperação de senha ficou em A Fazer enquanto Login estava em Testes, com aviso de −25 pontos e R$ 0 ao tentar puxar. Quando Login chegou a Pronto, o cartão entrou em Desenvolvimento. Conferi o destaque em 1280 × 720 e 1920 × 1080, com atribuição por arrasto em Desenvolvimento e Testes. O Unity gerou as versões Windows e WebGL. [Captura do quadro](beta58-quadro-webgl.jpg).

## Propostas, resultado e reputação — beta.59

O mural apresenta um prazo contratual em semanas. O briefing explica o aceite com o número de cartões da fase, o fluxo pelo quadro e os ajustes requisitados pelo cliente. O aceite parcial e o acerto final agora usam o mesmo painel de resumo e detalhes. O saldo final vem do caixa da empresa depois do acerto. Multa, parcela já recebida e bônus aparecem quando se aplicam. [ADR-0088](../decisions/ADR-0088-aceite-acerto-e-reputacao.md).

A pontuação de execução por cartão original resulta em ganho de 2 a 12 pontos na escala de reputação. Um contrato incompleto custa 8. A qualidade do fluxo determina estrelas. Duas estrelas acrescentam 2% ao pagamento final e três acrescentam 5%.

O Unity passou em 421 testes EditMode e 16 PlayMode, incluindo a volta ao escritório após o primeiro aceite e o fechamento da fase final. O simulador preservou 33/33 resultados de referência. A estratégia automática No tamanho levou 16/16 empresas à Gigante entre 21 e 29 contratos.

Os builds beta.59 de Windows e WebGL foram gerados pela CLI no Editor aberto. Na WebGL em 1280 × 720, o contrato de R$ 25.900 terminou com três estrelas, R$ 1.295 de bônus, R$ 37.195 no caixa e 12 pontos ganhos. O escritório e Finanças refletiram o acerto. No teste sem entregas, a tela destacou multa de R$ 5.180, débito de R$ 12.950 e perda de 8 pontos. [Captura do resultado](beta59-resultado-webgl.jpg).

Em 1920 × 1080, a fase Consulta de turmas mostrou R$ 281.050 de parcela e a reputação ficou em 10. Matrícula online abriu pelo escritório na semana 8, com o mesmo saldo e briefing de sete cartões. [Captura do aceite](beta59-aceite-webgl.jpg). A avaliação da clareza com jogadores segue pendente.

## Resultado, reputação e equipe semanal — beta.60

A pontuação do contrato agora altera a reputação em seu valor exato. O resultado reúne acerto, estrelas, medalhas e devolutiva por conceito. O Kanban ganhou férias agendadas, falta parcial, animações de trabalho e espera, café visual e um painel de métricas de fluxo. A equipe preserva energia, moral e férias entre contratos. Trabalhar abaixo de 50 de energia custa 4 de moral. Abaixo de 25, a pessoa sai da escala até se recuperar. [ADR-0089](../decisions/ADR-0089-pontuacao-e-equipe-semanal.md).

Em duas amostras de 64 partidas por combinação de porte, risco e dificuldade, foram 9.216 simulações. As taxas de entrega no prazo foram 94,5% na Segura, 78,8% na No tamanho e 65,1% na Ambiciosa. Com a estratégia No tamanho, as 16 empresas simuladas chegaram à Gigante entre o 21º e o 25º contrato, sem falência.

Passaram 424 testes EditMode, 16 PlayMode e 33 cenários de referência. Em EditMode, uma pessoa começou a semana com 26 de energia, perdeu moral após trabalhar, ficou indisponível para a semana seguinte e retomou a disponibilidade depois de se recuperar. O cartão não perdeu progresso.

A revisão educativa mantém o erro explicado no quadro (Q1 e Q3), as medidas de fluxo disponíveis para a próxima decisão (Q5) e uma orientação por conceito observado no resultado (Q6). Tutorial, partidas avulsas, dicas, tarefas de software e incentivo a jogar novamente continuam disponíveis. A aprendizagem com jogadores será medida pelo pré e pós-teste do protocolo.

Na WebGL, em 1280 × 720, a entrega curta terminou com 1.210 pontos, quatro medalhas, três estrelas e R$ 1.295 de bônus. A reputação foi de 1.000 para 2.210. Em 1920 × 1080, a primeira fase pagou R$ 281.050 e a segunda abriu no escritório com o mesmo caixa, sem atualizar a reputação. O quadro mostrou a pessoa em férias na semana agendada e confirmou o retorno na semana seguinte. Uma partida de teste também mostrou Ana fora da escala com 21 de energia e o cartão com o aviso de responsável indisponível. [Resultado do projeto](beta60-resultado-webgl.jpg) · [Férias](beta60-ferias-webgl.jpg) · [Exaustão](beta60-exaustao-webgl.jpg).

Os builds de Windows e WebGL foram gerados no Unity Editor aberto pela CLI.

## Mercado, prazos e cansaço — beta.61

A reputação começa em zero e os seis concorrentes crescem após as entregas. A campanha ganhou folga proporcional ao tipo de proposta. Atrasos retomam no fechamento da semana em ritmo normal. O tour explica as dependências pelo cartão. Cansaço, recomendação de férias e falta recente ficam visíveis na equipe. O WIP conserva a contagem por coluna. [ADR-0090](../decisions/ADR-0090-mercado-prazos-e-cansaco.md).

Passaram 426 testes EditMode, 16 PlayMode e 33 cenários de referência. Em 9.216 simulações de referência, foram entregues no prazo 3.008/3.072 propostas Seguras (97,9%), 2.439/3.072 No tamanho (79,4%) e 2.051/3.072 Ambiciosas (66,8%). Em 48 campanhas com perfis iniciante, regular e consistente, as quatro iniciantes no Normal concluíram o primeiro contrato em seis semanas após duas semanas improdutivas. As 16 consistentes atingiram o primeiro lugar entre os contratos 11 e 13, sempre antes de Gigante. Os resultados descrevem as políticas do simulador. A dificuldade observada por jogadores continua pendente de avaliação.

Os builds Windows e WebGL foram gerados no Unity Editor pela CLI. No navegador, 1280 × 720 confirmou a reputação inicial em zero e a leitura dos avisos compactos no escritório. Em 1920 × 1080, a dica de dependência apontou para o cartão. O clique atribuiu Ana, e o arrasto reassociou o cartão a Beto, preservando os 40 pontos de esforço e o WIP de Desenvolvimento em 1/2. A previsão passou de três para duas semanas. Os estados foram preparados em uma empresa de teste. [Escritório](beta61-escritorio-webgl.jpg) · [Atribuição no Kanban](beta61-atribuicao-webgl.jpg).

## Cenários de campanha — beta.62

Os botões de porte no modo desenvolvedor passam a simular uma empresa da Garagem até as metas do porte escolhido. O estado abre entre contratos. A empresa pode explorar o escritório, o mural, as ferramentas e o Kanban com histórico, equipe e finanças produzidos pela simulação. O cenário fica em memória e o botão **Voltar à campanha** restaura a empresa original. [ADR-0091](../decisions/ADR-0091-cenarios-de-campanha.md).

O comando `dotnet run --project Tools/Simulator -- scenario` alcançou os 24 pares de porte e dificuldade. No Normal, Pequena levou 5 contratos e ficou com 5 pessoas, 4 promoções e 5 melhorias. Gigante levou 22 contratos, com 20 entregas, 8 pessoas, 15 promoções e 11 melhorias. Passaram 426 testes EditMode, 17 PlayMode e os 33 cenários de referência. O teste do escritório abriu Pequena e voltou ao contrato da empresa original com o mesmo save.

No WebGL, o seletor abriu por F2 em 1280 × 720 e mostrou o progresso entre contratos. Em 1920 × 1080, o cenário Gigante abriu com 20 entregas, duas falhas e 51.850 de reputação. O mural ofereceu 6, 8 e 10 entregas. Foi possível aceitar a proposta No tamanho, iniciar o Kanban em duas fases, voltar ao escritório e recuperar a empresa original na Garagem, com três pessoas e R$ 25.000. A passagem também expôs dois problemas na campanha em porte alto: o RH pode contratar pessoas com o mesmo nome, e o valor e o sinal da oferta Ambiciosa encostaram quando o contrato passou de R$ 1 milhão. [Painel do cenário](beta62-cenario-webgl.jpg).

## Distribuição do escopo entre fases — beta.63

No cenário Gigante, a fase Consulta de turmas exibia três cartões enquanto o cabeçalho mostrava o prazo completo. A atualização reparte as propostas em duas fases com oito ou mais cartões. Dez cartões ficam em dois grupos de cinco. O cabeçalho distingue as entregas aceitas da fase e do projeto. [ADR-0092](../decisions/ADR-0092-escopo-das-fases.md).

Passaram 428 testes EditMode, 17 PlayMode e os 33 cenários de referência. Os testes verificam os pré-requisitos na primeira fase, o aceite parcial, a retomada do escritório e o progresso acumulado. O simulador recalculou as propostas com a nova distribuição, e os 24 cenários de porte e dificuldade continuaram alcançáveis. Na reprodução do cenário Gigante no Normal, a Ambiciosa de App de matrícula ficou com 10 cartões em 20 semanas, divididos em duas fases de cinco. Builds Windows e WebGL gerados pelo Unity. A conferência desta versão foi feita pelo Editor e pelo simulador.

## Entrada por fase e prorrogação — beta.64

O escritório distingue o acesso às fases I e II. Ao encerrar o prazo original com pendências, o cliente oferece uma extensão única e mostra a multa, o custo operacional estimado e a data final. A multa é calculada sobre o saldo pendente no vencimento e cobrada uma vez no acerto. [ADR-0093](../decisions/ADR-0093-prorrogacao-de-contrato.md).

Passaram 432 testes EditMode, 18 PlayMode e 33 cenários de referência. Os testes cobrem aceite pontual, atraso com entrega integral, encerramento parcial, limite da extensão, retorno à negociação pelo diário e transição de fase durante a prorrogação.

Builds Windows e WebGL gerados. No Edge, a WebGL exibiu `ENTRAR NA FASE I` no escritório, abriu a negociação ao retomar o cenário de teste no vencimento e mostrou `PRORROGAÇÃO 2 de 2` após aceitar. A passagem para a fase II durante a extensão foi verificada na suíte automatizada.

## Mentor e ritmo dos eventos — beta.65

A explicação de dependência acompanha o primeiro cartão com **PRECISA DE** e a campanha deixa uma semana inteira entre eventos de decisão, incluindo revisão do cliente. [ADR-0094](../decisions/ADR-0094-mentor-e-ritmo-dos-eventos.md).

Passaram 435 testes EditMode, incluindo os 33 cenários de referência, e 18 PlayMode. Os testes novos cobrem a primeira dependência acadêmica, a retomada pelo diário e o intervalo compartilhado com a revisão do cliente. Builds Windows e WebGL gerados. No Edge, em 1874 × 922, Téo explicou **PRECISA DE** na semana 1 do primeiro Sistema Acadêmico, com a dependência KF-02 → KF-03 visível. A introdução anterior ainda diz «Encerrar dia» ao apontar para «Encerrar semana»; incluir essa fala na revisão de textos do tour. O intervalo entre eventos foi conferido nos testes automatizados.

## Revisão integrada — beta.66

Revisão das betas 54 a 65 (changelog, ADRs 0083 a 0094 e código), com uma campanha nova jogada no Editor: fundação no Normal, primeiro contrato Seguro (3/3 em 5 de 7 semanas), segundo No tamanho (4/4 em 12 de 13 semanas), eventos nas semanas 2, 4 e 6, e saída do Play no meio da semana com retomada.

**Situação dos achados**

| ID | Situação na beta.66 |
|---|---|
| REV-01 | Resolvido. A campanha salva o diário a cada mudança do quadro (`RefreshChrome`). Saí do Play no meio da semana 1, voltei e o quadro, a atribuição, a pontuação e o caixa estavam iguais. |
| REV-02 | Resolvido pelo `Company.OperatingCash`: o escritório e o menu mostram o caixa do projeto em andamento. |
| REV-03 | Resolvido na campanha: resultado e finanças usam semanas ("SEMANAS USADAS 5/7"). |
| REV-04 | Resolvido: o resultado da campanha reúne acerto, medalhas e conceitos numa tela (ADR-0089). |
| REV-05 | Resolvido na campanha: o evento de Testes espera um cartão em Testes (`CheckEvents`). Nas partidas avulsas diárias segue a regra antiga. |
| REV-06 | **Corrigido nesta versão.** A lista pagina de sete em sete; teste `Load_WithNineSaves_PagesToTheOldest`. |
| REV-07 | Superado: a atribuição semanal é pelo rodapé (ADR-0086). |
| REV-08 | Parcial. No Editor, pelo sistema de eventos da UI, funcionaram o arrasto de A Fazer para Desenvolvimento, a reordenação em A Fazer (entrou no diário como `order`) e a soltura sobre a Ana no rodapé (`weekly-assignee`). Na WebGL, o arrasto do navegador interno moveu cartões do Backlog para A Fazer, mas não caiu de forma confiável no cartão mostrado na captura: um arrasto a partir do KF-02 moveu o KF-03. Os cliques em botões funcionaram. Falta confirmar à mão, com mouse de verdade. |

**Corrigido nesta versão:** paginação dos saves, progresso da meta única no selo e no bloco do porte, cabeçalho de evento com SEMANA, juros por semana no empréstimo de emergência, descrições de melhorias em semanas e três textos de evento neutros quanto ao tempo (golden regravado só por texto, 31 campos `message`).

**Verificação.** EditMode 435/435, PlayMode 19/19 (com `Load_WithNineSaves_PagesToTheOldest`; o `LayoutTests` pegou a primeira versão do selo, larga demais, e ela foi encurtada), golden 33/33 depois da regravação só de texto. Builds WebGL e Windows gerados no Editor; a DLL do Windows tem a beta.66. Na WebGL: fundação, selo “META 0/2 PARA MICRO”, mural, aceite, duas semanas encerradas (R$ 39.175 para R$ 31.675), o escritório mostrando o mesmo caixa do quadro (REV-02) e, depois de recarregar a página, o quadro de volta na semana 3, com os mesmos cartões e pontos. Console sem erros.

**Para decidir (não alterado; os três primeiros foram resolvidos na beta.67):**
- **Proporção das propostas na Garagem.** No Normal, a Segura rende R$ 3.950 de lucro previsto em 7 semanas, a No tamanho R$ 13.500 em 9 e a Ambiciosa R$ 28.150 em 10. O lucro previsto usa a folha até o prazo inteiro, e a Segura entrega antes (5 semanas na partida), mas a diferença ainda empurra para a Ambiciosa.
- **Cartão urgente fora da contagem.** O pedido da reitoria entra no quadro, conta em "CONCLUÍDOS 5/5", mas não nas entregas contratadas (4/4) nem no valor. Decidir se ele paga algo ou se o rótulo do quadro deve separar contrato e extras.
- **Nomes dos rivais do ranking.** GOOGLY, MACROSOFT, AMAZOM, ORACLO, SOMY e TOTVZ imitam marcas reais. Para distribuição, trocar por nomes fictícios.
- **Textos de eventos e perfis do modo diário.** Outros textos ainda falam em dia (eventos do Pesadelo, menu do perfil no quadro diário). Eles aparecem nos modos avulsos, onde o turno é o dia; conferir se algum chega à campanha.

## Preço pelo escopo, aditivo e rivais — beta.67

Resolve três itens de "Para decidir" da beta.66, a pedido do usuário. A decisão está no [ADR-0095](../decisions/ADR-0095-preco-pelo-escopo-e-aditivo.md).

- **Propostas.** Na campanha semanal, o plano é pago com a margem do risco (150%, 170% e 190%). Cada semana de reserva paga 50% da folha, e o piso é 105% da folha do prazo inteiro. Na Garagem, no Normal, o lucro do plano ficou em R$ 13.150, R$ 21.400 e R$ 27.750. Usando a reserva toda, o lucro fica em R$ 1.900, R$ 10.150 e R$ 12.750. Antes, a Ambiciosa valia sete Seguras; agora vale cerca de duas. O mural destaca o lucro do plano e mostra o lucro com a reserva toda logo abaixo.
- **Pedido urgente.** O cartão Urgente que entra por evento, fora do aceite, vira aditivo de escopo. O valor do contrato sobe no preço médio de um cartão, e ele passa a contar como entrega contratada. O acerto mostra "Inclui o aditivo de escopo". Bug, correção crítica e ajuste de aceite continuam imprevistos, sem pagamento.
- **Rivais.** FORJA DIGITAL, NUVEM ALTA, BAOBÁ TECH, CÓDIGO NORTE, SINAPSE LABS e QUARTZO SOFTWARE. Os saves antigos são renomeados ao carregar, sem mexer nos pontos.
- **Clique durante a caminhada.** ENTRAR NO PROJETO funciona enquanto a equipe volta. Ao entrar, um clique em qualquer lugar pula a animação.

**Verificação até aqui.**
- Golden master: 33/33 sem mudança, porque as regras novas só valem na campanha semanal.
- Testes puros fora da Unity (Gameplay e os EditMode sem Unity, com os 7 de `ScopeAndOffersTests`): 272/272.
- Simulador `tiers`: 15 de 16 campanhas chegam à Gigante entre os contratos 21 e 26, sem falência. Uma semente do Pesadelo não chega em 30 contratos; na beta.66 eram 16 de 16, entre os contratos 21 e 25.
- No Editor: EditMode 443/443 e PlayMode 19/19.
  - O `LayoutTests` pegou a linha da reserva do mural, 6 px mais larga que o espaço. Ela foi encurtada para "Folha R$ 22.500 · reserva toda: lucro R$ 10.150".
  - O teste de contrato grande em duas fases mostrou que o aditivo pedido na fase I era contado como cartão da fase II. Agora o aditivo pertence à fase em que foi pedido. Entregue, ele continua em Pronto para valer no acerto. O HUD e o aviso de prazo contam os cartões do contrato com o aditivo. Teste novo: `ScopeAddition_BelongsToThePhaseItWasRequestedIn`.
- O test runner tinha travado depois de uma falha interna ("cannot be used during play mode"). Ele voltou depois que o Editor recarregou.
- Builds WebGL e Windows gerados no Editor; a DLL do Windows tem a beta.67.
- Na WebGL, empresa nova no Normal:
  - o ranking mostra os seis rivais novos;
  - o mural mostra lucro de R$ 13.150, R$ 21.400 e R$ 27.750 no plano;
  - a linha da reserva cabe;
  - depois de aceitar a Ambiciosa, ENTRAR NO PROJETO no meio da caminhada abriu o quadro na hora.
  - Console sem erros.
- O aditivo dentro de uma partida no navegador não foi jogado até o evento; ele está coberto pelos testes EditMode e PlayMode.
- Pendente (REV-08): o arrasto foi conferido no Editor por eventos sintéticos. Ainda falta o arrasto com o mouse de verdade.

**Ainda para decidir:**
- Textos de eventos e perfis do modo diário (item da beta.66).
## Texto legível e pessoas com espaço — beta.68

Pedido do usuário depois da beta.67: textos pequenos e borrados em todas as telas, informações coladas ou desnecessárias, falta de padding e de centralização, e devs grudados no escritório e no quadro quando são quatro. A decisão está no [ADR-0096](../decisions/ADR-0096-legibilidade-e-espacamento-da-interface.md).

- **Causa.** Referência de 1920×1080 e cerca de 130 textos entre 9 e 15 pontos. Em 1280×720 eles viram 6 a 10 pixels. As mesas usavam distância fixa, e quatro pessoas ficavam a 32 px uma da outra.
- **Correção.** Piso de 18 em `Ui.Label`, texto corrido que encolhe até 16, áreas e mesas que seguem a largura da tela, rótulos do quadro em banda própria com as barras acima, e menos texto repetido.
- **Teste.** `LayoutTests` agora mede o texto que encolhe no menor tamanho e falha abaixo do piso. Com o piso de 18 ele achou 14 pontos, todos corrigidos.
- **Verificação.** EditMode 443/443, PlayMode 19/19, golden 33/33. Na WebGL em 1280×720: escritório, mural, briefing e quadro com seis pessoas (quatro devs e dois QAs), sem sobreposição de nomes.
- **Ainda para conferir pelo usuário, tela por tela:** o tamanho dos bonecos do quadro com quatro ou mais pessoas por coluna (escala 3) e os painéis que não estão no `LayoutTests` (RH, perfil e resultado com textos longos).
## Equipe por área e textos de volta — beta.69

Pedido do usuário depois de jogar a beta.68: no máximo 4 devs e 4 QA, um Tech Lead por área, e conserto dos textos que sumiram, ficaram grandes ou vazavam. A decisão está no [ADR-0097](../decisions/ADR-0097-equipe-por-area-e-textos-que-somem.md).

- **Equipe.** 4 por área no RH, nas mesas e no cenário do modo desenvolvedor, que contratava dois devs para cada QA. Um Tech Lead em cada área. Candidato com nome repetido ganha um nome de reserva.
- **Textos que sumiam.** Caixas mais baixas que uma linha escondiam o tipo do cartão, o PRECISA DE e o estado da semana. Elas ganharam altura. `LayoutTests` mede o texto que corta sem folga e joga algumas semanas do quadro.
- **Hierarquia.** A legenda em mono tem piso de 16 e o texto de 18. O botão MANUAL ganhou banda própria, porque cobria a quinta pessoa da coluna.
- **Verificação.** EditMode 445/445, PlayMode 19/19, golden 33/33. O simulador `tiers` levou 16 de 16 campanhas à Gigante entre os contratos 21 e 26. Na WebGL em 1280×720, no cenário Gigante, apareceram 4 devs e 4 QA nas mesas e na faixa do quadro, com PRECISA DE e o tipo de cada cartão visíveis.
- **Conferência pelo computer use:** pedida pelo usuário, mas o acesso à Unity foi negado na caixa de permissão. A conferência visual foi feita pela WebGL.
## O porte exige uma equipe à altura — beta.70

Pedido do usuário: o jogo deve forçar a equipe a crescer com a empresa, contratando, promovendo e comprando melhorias. Também confirmou que saber se a própria equipe dá conta do contrato depende da melhoria Previsão de entrega. A decisão está no [ADR-0098](../decisions/ADR-0098-o-porte-exige-uma-equipe-a-altura.md).

- **Mural.**
  - O prazo e o plano saem da equipe de mercado do porte (`Tiers.MarketTeam`).
  - O valor usa a maior folha entre a do mercado e a da empresa.
  - O selo de capacidade mostra o gargalo.
  - A previsão "com a sua equipe" fica com a melhoria.
- **Alavancas visíveis.** O perfil mostra o rendimento e o ganho da promoção. O candidato mostra a capacidade antes e depois. A melhoria mostra "+X% CAPACIDADE".
- **Metas.** A Grande pede 6 pessoas, e a Gigante pede um Tech Lead em cada área. O Téo explica quando a capacidade fica abaixo de 90%.
- **Simulador `tiers`.**
  - Ganhou três estratégias: `cresce`, `parada` e `so-contrata`.
  - "Cresce" chegou à Gigante em 16 de 16 campanhas, entre os contratos 20 e 24.
  - "Parada" ficou presa na Pequena, com 3 a 6 entregas no prazo em 30 contratos. Na beta.69 eram 21 a 27.
- **Verificação.** EditMode 449/449 (com `MarketTeamTests`), PlayMode 19/19 e golden 33/33. `LayoutTests` passou a abrir o perfil de um membro da equipe.
- **Revisão das outras telas.** O usuário pediu para usar o computer use, mas o acesso à Unity foi negado de novo, então a revisão foi feita na WebGL em 1280×720. Telas revistas: escritório, mural, visão geral, finanças nas três abas, melhorias, porte, perfil do dev e mesa livre.
  - Na empresa salva e no cenário Média do modo desenvolvedor.
  - Corrigido:
    - quebras no meio do valor na visão geral;
    - "deve R$ 0";
    - a linha da Gigante cortada no porte;
    - o ATUAL encostado no nível das melhorias;
    - o selo de capacidade com pouco contraste.
  - Os candidatos não foram abertos na WebGL, porque abrir a vaga gastaria caixa da empresa salva. Eles ficam cobertos pelo `LayoutTests`.
## Projetos e o cartão que sumia — beta.71

O usuário fez dois pedidos:
- trocar Finanças por um histórico de projetos, sem retrocompatibilidade;
- caçar bugs, como encerrar a semana sem efeito e o cartão que some e reaparece quando um evento cria outro.

A decisão está no [ADR-0099](../decisions/ADR-0099-projetos-no-lugar-de-financas-e-cartao-escondido.md).

- **Bug do cartão.**
  - A tremida de atraso devolvia o cartão à vaga antiga depois do `Move`.
  - `BoardFlowTests` reproduziu o bug sem a correção (PA-03 fora da vaga na semana 7) e passa com ela, em quatro portes e dificuldades.
  - O comando `probe` do simulador jogou 432 contratos sem achar semana bloqueada nem Encerrar semana sem efeito nas regras.
- **Projetos.** O `ContractSettlement` guarda a história do projeto, preenchida por `ProjectStory`, com testes EditMode. O painel novo é `ProjectsPanel`.
- **Caixa e banco.** O `FinancePanel` ficou com duas abas e abre pela visão geral.
- **Banco.** A descrição dos investidores estava cortada; o `LayoutTests` passou a abrir essa aba.
## Retomada

Continuar a calibração da curva e revisar fila, movimento e WIP com o turno semanal. Em cada rodada, atualizar os achados correspondentes com resultado, plataforma, resolução e cenário. Fechar a decisão da mecânica e dos controles antes de planejar a integração. Alterações no jogo seguem ADR, versão, changelog, testes, builds e validação pelo navegador conforme a [definição de pronto](../development/definition-of-done.md).

A CLI oficial é o caminho confirmado para este Editor. A área Unity do Codex fornece as referências de design 2D e organização da documentação. As skills do Claude foram consultadas pela pasta da área, incluindo `prototype-fast` para futuras decisões que precisem de uma experiência isolada. O catálogo histórico lista `game-ui-ux` e uGUI, mas a instalação desses plugins no Claude atual não foi confirmada. Nenhum plugin foi instalado para a revisão.
