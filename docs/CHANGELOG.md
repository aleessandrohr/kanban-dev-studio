# Changelog — Kanban Dev Studio (antes Kanban Factory)

## 1.0.1 — 2026-11-30

- Corrigidos os textos herdados do sistema acadêmico no briefing, no evento de defeito crítico e nos cartões de defeito do Pesadelo em contratos de outros setores.
- Os cartões de site institucional atendem aos três clientes do catálogo. Os da agenda de clínica incluem atendimento médico e odontológico.
- O cartão de consentimento dos contratos com eventos contextuais usa a descrição de homologação do próprio evento.
- As escolhas de urgência na campanha indicam onde o cartão entra. O feedback da pressão por novas tarefas mostra a despesa total e o trabalho adicional por cartão.
- A abertura do WebGL removeu a instrução antiga de baixar um registro de partida.
- Os nomes do ranking são abreviados pela largura disponível na coluna e terminam em reticências quando precisam de corte.

## 1.0.0 — 2026-11-29

- **Menu inicial:** removido o visitante aleatório do chão (agora só os devs da última empresa povoam o estúdio) e atualizado o crachá da empresa com **Caixa** (e custo semanal), **Reputação** (e posição no ranking), **Marcos** (e tamanho da equipe) e **Entregas**.
- **Opções:** removidas a Política de Privacidade e a opção de Apagar Meus Dados.
- **Créditos:** tela simplificada focada no desenvolvedor (`aleessandrohr`), arte/áudio e fontes OFL, com novo sprite pixel art (`HairStyle.Parted` e camiseta preta) baseado na foto de perfil do criador.
- **Planejamento financeiro:** cada proposta exibe `plano/prazo sem.` e as margens **NO PLANO** (alinhada ao Mural) e **NO PRAZO** (limite com reserva).
- **Modo desenvolvedor (`F2` / `Ctrl+Shift+D`):** restrito ao Unity Editor (`#if UNITY_EDITOR`), fora dos builds Windows e WebGL.
- **Métricas do Kanban:** layout limpo alinhado à coluna do cliente, com espaçamento vertical uniforme.
- **Escritório (Copa e Descanso):** removida a antiga porta duplicada da sala do projeto; o centro agora abriga a **Copa e Descanso**, alinhada às áreas laterais, com móveis centralizados que evoluem conforme as melhorias de Energia (`Copa`, `Mesas ergonômicas`, `Sala de descanso` e `Escritório híbrido`). Aceitar um contrato no Mural leva direto ao quadro.
- **Melhorias:** corrigido o scroll do painel para abrir sempre no topo da lista e resetar ao trocar de aba.
- **Tela de resultado:** removido o botão de baixar registro JSON no WebGL.

## 2026-11-29 — Acerto, vazão e planejamento

- O acerto final volta a oferecer retorno direto ao escritório. A campanha concede marcos da empresa e guarda o histórico das partidas. Conquistas continuam no modo avulso.
- O HUD mostra a vazão média. O planejamento financeiro está disponível desde o início. Os níveis de melhoria mostram os valores totais do nível selecionado, incluindo efeitos preservados.

## 2026-11-29 — Contrato em uma entrega e métricas do Kanban

- Novas propostas têm escopo inteiro em um único Kanban. Sair do quadro leva ao menu. Jogar ou abrir um save ativo retoma o Kanban direto. O escritório fica acessível depois do acerto.
- A entrega e o histórico exibem vazão, tempo de ciclo, limite de WIP e bloqueios por dependência em linhas com valor e contexto.
- Saíram as compras de ERP, previsão, diagrama e alerta de cartão parado. Os níveis mostram as mudanças em linhas curtas. A Sala de Descanso aumenta a recuperação semanal de energia nos contratos novos.

## 2026-11-29 — Gestão do quadro, melhorias e equilíbrio da campanha

- O botão Dicas voltou ao Kanban. Eventos continuam com A, B e C, e a consequência aparece no rodapé depois da escolha. O perfil separa a falta recente da capacidade desta semana.
- Entrega e Projetos compartilham a fala do cliente e a retrospectiva. O histórico abre a lista integral de decisões e a negociação de prazo compara o acerto parcial com a extensão.
- Melhorias distinguem compras avulsas e níveis, com destaque para o que muda. A estação de trabalho acompanha o porte. A automação de cartões e férias passou a ter dois níveis permanentes.
- Novos contratos usam capacidade base de 35, 55, 75 e 95 pontos semanais por senioridade, esforço de Dev e QA ajustado e lucro estimado crescente conforme o risco. Contratos já aceitos usam as regras originais.

## 2026-11-29 — Indicadores na parede do escritório

- A Visão geral destaca o caixa e usa pictogramas para separar custo semanal, fôlego e entregas. O atalho Progresso mostra quantos marcos foram concluídos.

## 2026-11-29 — Progresso da empresa

- A Visão geral do escritório mostra quatro indicadores com rótulos. A janela agrupa os detalhes em quatro áreas, sem repetir os indicadores numa faixa separada.
- O antigo atalho Porte passou a se chamar Progresso. A janela Progresso da empresa reúne as abas Portes e Marcos.

## 2026-11-29 — Carregamento do escritório

- Corrigida uma exceção na abertura do escritório. O botão da Visão geral agora resolve o diálogo no clique, depois da criação dos painéis.

## 2026-11-29 — Custo da entrevista

- Cada entrevista custa um quarto da folha semanal, arredondado para múltiplos de R$ 50. Na Startup com equipe inicial e dificuldade Normal, o valor passou de R$ 250 para R$ 950.

## 2026-11-29 — Visão geral em uma janela

- O cartão do escritório mostra cinco indicadores numéricos. Um clique em qualquer ponto abre uma janela com caixa, custos, entregas, reputação, planejamento financeiro e marcos da empresa.

## 2026-11-29 — Candidatos separados por área

- Cada mesa livre abre três fichas da sua própria área. Quando alguém é contratado, uma pessoa da reserva ocupa seu lugar na lista da área.
- O recrutamento passou a usar 23 personagens, incluindo quatro retratos novos. As entrevistas já feitas continuam valendo ao abrir as novas listas.

## 2026-11-29 — Contratação pela mesa livre

- A mesa abre direto três fichas de candidatos. Uma entrevista paga revela nível, salário, traço e capacidade na ficha escolhida. Também é possível contratar às cegas.
- A rodada fica salva até o fim do contrato seguinte. A capacidade da ficha mostra a base do nível e o ajuste do traço.

## 2026-11-29 — Perfil da equipe no escritório

- O perfil no escritório ficou 20% mais estreito, com a ficha, a produção, a promoção e a confirmação de demissão ajustadas à nova largura.

## 2026-11-29 — Fases nas propostas

- O mural lista as duas entregas pelo nome, com a parcela no aceite da primeira e o saldo no acerto final. Propostas com marco intermediário mostram só o marco e a parcela.

## 2026-11-29 — Quadro e decisões de evento

- Saiu o painel Fluxo do Kanban, o resumo ao passar o mouse na equipe e as dicas do quadro e da janela de evento. O perfil da pessoa abre por clique.
- A janela descreve as opções. O efeito da escolha aparece depois, em texto corrido na faixa de avisos do canto inferior esquerdo.
- Contratos novos usam três alternativas para os eventos de decisão, incluindo casos de fila cheia em Testes, demonstração antecipada, dependência de fornecedor e negociação de escopo. Contratos em andamento retomam o catálogo com que foram aceitos.

## 2026-11-29 — Perfil semanal do Kanban mais compacto

- A energia passou para baixo da disponibilidade, com barra de 208 unidades. A largura do perfil caiu de 1120 para 1024 unidades e os seis blocos de produção continuam cabendo em uma fileira.

## Beta.84 — Áudio por contexto

Sétima e última etapa da [ADR-0106](decisions/ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md) ([plano](plans/ajustes-parte-8.md)).

- Trilha do quadro por contexto: a de foco; com metade ou mais das colunas com limite de WIP cheias, a mesma com mais pulso (116 bpm, baixo em colcheias, chimbal em semicolcheias); perto do fim do prazo, a de tensão, que manda sobre as outras. A troca entre foco e pulso espera 8 segundos, para não mudar a cada cartão puxado.
- Trilha da entrega: depois do jingle de vitória, um loop em tom maior com arpejo enquanto a tela de entrega fica aberta. Contrato sem entregar continua em silêncio depois do jingle de derrota.
- Sons novos, sintetizados em código como os outros: estrela (um sino por estrela cheia, no ritmo em que elas aparecem), marco da empresa (acorde que abre em três notas, na faixa da entrega e no escritório) e etapa concluída na semana (tique duplo leve). As moedas que voam até o caixa tocam a moeda ao chegar.
- O volume continua nas opções: a música pelo controle de música e os efeitos pelo volume geral.

## Beta.83 — Efeitos de recompensa

Sexta etapa da [ADR-0106](decisions/ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md) ([plano](plans/ajustes-parte-8.md)).

- Celebração só do que termina. Cartão entregue: pulo, confete e o texto "ENTREGUE!" subindo (no modo Avulso, os pontos ganhos). Etapa concluída na semana: uma faísca pequena. Parcela de marco paga: moedas voando do Pronto até o orçamento no topo.
- Alertas que pulsam até serem resolvidos: o status vermelho do cartão (travado, dependência, prazo, parado) e a faixa do cartão de bug. Coluna no limite de WIP esquenta o cabeçalho num pulso laranja discreto.
- Entrega ao cliente: cada estrela cheia solta confete ao aparecer, contrato concluído ganha uma chuva de confete, o resultado financeiro conta até o valor final e a faixa de marco novo brilha.
- Promoção: confete, brilho e "PROMOÇÃO!" no perfil.
- De volta ao escritório depois da entrega: o caixa conta do valor de antes do acerto até o de agora, com moedas, e os marcos que o contrato conquistou acendem com brilho e "MARCO NOVO".
- Tudo com o tween próprio do projeto (ADR-0005), na camada mais alta do canvas e sem bloquear cliques.

## Beta.82 — Escritório: ranking de valor, visão geral com detalhe e marcos

Quinta etapa da [ADR-0106](decisions/ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md) ([plano](plans/ajustes-parte-8.md)).

- O ranking de mercado tem duas abas sobre a mesma lista: Reputação e Valor. O valor da empresa é o caixa de hoje, contra o valor dos rivais, que cresce a cada contrato. As linhas ficaram mais altas, com a posição à esquerda, os três primeiros em destaque e a empresa marcada.
- A visão geral mostra só os números (caixa, custo semanal, fôlego, entregas); cada card abre o detalhe. Caixa: saldo, fôlego, posição no ranking de valor, saldo após cada projeto e, com a gestão financeira, a projeção e a margem de cada proposta do mural. Custo semanal: salários, serviços e o salário de cada pessoa. Entregas: concluídos, no prazo, incompletos e a reputação após cada projeto.
- Os marcos da empresa aparecem embaixo da visão geral, em quadradinhos com estrela; passar o mouse mostra o nome e o clique abre a lista com o que cada um pede.
- A Evolução da empresa saiu, junto com o botão do ranking e a dica que apontava para ela.
- A ficha de Projetos segue a entrega: o que o cliente disse por critério, o acerto e a retrospectiva, em três colunas; embaixo, as entregas semana a semana e as decisões. A reputação mostra o antes e o depois.

## Beta.81 — Fim do contrato como entrega ao cliente

Quarta etapa da [ADR-0106](decisions/ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md) ([plano](plans/ajustes-parte-8.md)).

- O fim do contrato da campanha virou a entrega ao cliente, em três colunas: o que o cliente disse (uma frase geral e um comentário por critério da nota: prazo, qualidade, comunicação quando houve evento com ele, e valor entregue), o acerto e a retrospectiva da equipe (o que funcionou, o que melhorar e os erros de jogada no quadro, que não entram na nota, com a lição de Kanban do conceito em que mais se errou).
- Sem medalhas e sem pontuação na entrega da campanha; a pontuação também saiu do topo do quadro e fica só por dentro. O aceite da fase I de contrato em fases continua como era. O modo Avulso não muda.
- Marcos da empresa no lugar das medalhas por contrato: 12 conquistas da campanha (primeira entrega, cinco no prazo, três seguidas no prazo, entrega limpa, cliente encantado, fluxo sem filas, aditivo pago, dez entregas, cinco contratos com 5 estrelas, time de 6 pessoas, Média Empresa e Multinacional). Não dão dinheiro nem reputação. A entrega avisa o marco que o contrato conquistou; a visão geral do escritório passa a mostrá-los na próxima beta. Saves antigos contam os projetos do histórico, sem aviso.
- No painel de Projetos, a caixa de baixo mostra a frase do cliente e o critério mais fraco da nota.

## Beta.80 — Téo só no começo e faixa que ensina

Terceira etapa da [ADR-0106](decisions/ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md) ([plano](plans/ajustes-parte-8.md)).

- O Téo aparece só nas apresentações: no primeiro escritório (o mural) e no primeiro quadro, que agora também explica um cartão por pessoa e o PRECISA DE. Ele não volta depois.
- As mecânicas novas viram dicas sem personagem, uma vez por empresa: no quadro, na faixa de feedback com o selo DICA (ajuda entre colegas, escala automática de Dev e de Testes, alerta de cartão parado, Pull Request, plano de IA, diagrama de fluxo); no escritório, na barra de baixo (previsão no mural, planejamento do caixa, Evolução da empresa, níveis de melhoria, porte novo). A barra do escritório continua mostrando primeiro a multa ou o contrato perdido. Saves antigos não repetem o que a empresa já tinha.
- Na campanha, a faixa diz o que aconteceu e, na primeira jogada de cada conceito no contrato, termina com o princípio em uma frase ("No Kanban: …"). Os selos passam a QUADRO e ENTREGUE, sem "acerto", e a pontuação some dos títulos da faixa. Os erros continuam dizendo como resolver. O modo Avulso não muda.
- Saíram as falas de complexidade do Téo, a fala sobre trocar alguém de cartão e o "eu confio mais nesse número"; as que viraram dica perderam a primeira pessoa.

## Beta.79 — Eventos reais, eventos bons e falas do quadro

Segunda etapa da [ADR-0106](decisions/ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md) ([plano](plans/ajustes-parte-8.md)).

- A campanha sorteia eventos de um catálogo nas semanas do contrato (40% de chance numa semana em que cabe uma decisão), liberados pelo porte. Desde a Startup: aprovação atrasada, mudança de prioridade e o cliente pedindo uma funcionalidade a mais, paga como aditivo. A partir da Micro: dívida técnica, API que mudou, bug na garantia e uma ideia da equipe. A partir da Pequena: exigência legal com data fixa. O primeiro contrato seguro fica sem sorteio.
- Efeitos novos: mais semanas no prazo original, risco de bug no resto do contrato, cartão para o topo da fila e mudança no valor do contrato. A carta mostra cada um antes da escolha.
- Limite de decisões por contrato: 2 na Startup e, nos outros portes, 1 a cada 5 semanas (Micro e Pequena), 4 (Média) ou 3 (Grande e Multinacional), no mínimo 2. Eventos marcados e a revisão do cliente contam no limite.
- As melhorias reduzem a chance dos eventos ligados a elas: Revisão e Testes (bug) para dívida técnica, API e garantia; Cliente (ajuste) para a aprovação atrasada.
- Falas que nascem do quadro, na faixa de feedback, no máximo uma por semana: o dev reclama do cartão parado no topo da fila esperando a dependência, o cliente pergunta pelo cartão que passou do dobro do tempo de ciclo, o QA desabafa quando Testes está cheio e há cartão pronto esperando, e quem está sem cartão há 2 semanas pede trabalho. O cliente elogia quando metade do contrato é aceita antes da metade do prazo; o elogio conta na comunicação da nota.

## Beta.78 — Eventos como trocas e nota do cliente

Primeira etapa da [ADR-0106](decisions/ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md) ([plano](plans/ajustes-parte-8.md)).

- Na campanha, as opções de evento não têm mais resposta certa. Cada carta mostra antes da escolha o que custa: dinheiro, trabalho no quadro e efeito na relação com o cliente. Depois da escolha, a faixa mostra "DECISÃO" com a consequência e o princípio de Kanban, sem acerto nem erro.
- A escolha de evento não conta como erro evitável nem entra na nota por conceito. Eventos de dano obrigatório (auditoria, homologação fora do ar, falha de segurança) não entram na campanha.
- As estrelas do contrato são a nota do cliente, de 1 a 5: prazo, qualidade (bugs e ajustes), comunicação (escolhas nos eventos que envolvem o cliente) e valor (tudo entregue; antes do prazo ou com aditivo vale mais). Erros de jogada no quadro não pesam na nota.
- A reputação da campanha vem da nota: de 90 a 300 pontos por cartão. Contrato não concluído tem no máximo 2 estrelas, ganha metade pelo que foi entregue e perde um pouco pelo que ficou para trás. O bônus de desempenho passa a 5% com 5 estrelas e 2% com 4.
- O modo Avulso e o tutorial continuam com acerto, parcial e erro, 3 estrelas e a pontuação de sempre. O histórico e as conquistas convertem a nota da campanha para a escala de 3 estrelas.

## Perfil da equipe no Kanban

- O hover mostra situação, produção, energia e cartão atribuído na área de avisos do rodapé. O aviso reaparece ao tirar o mouse. O perfil semanal ganhou uma moldura menor, com situação e energia lado a lado.
- Esc fecha a janela dispensável mais à frente e cancela a confirmação de demissão antes de fechar o perfil.

## Caixa e evolução da empresa

- O card de mercado mantém a classificação por reputação e passa a exibir o saldo atual na aba Caixa. O valor estimado da empresa saiu da interface da campanha.
- Em Evolução, cada projeto abre o detalhamento da métrica selecionada. Caixa mostra o resultado do contrato e o saldo após o acerto. Reputação mostra os pontos antes, depois e a variação.
- A projeção e o orçamento do ERP ficam em Planejamento, na aba Caixa.

## Retratos e expressões da equipe

- Os retratos receberam pescoço mais curto, boca neutra e óculos com armação separada dos olhos. As expressões das poses foram ajustadas para diferenciar trabalho, etapa pronta, atraso e cansaço. Os sprites seguem em 16 × 20 com filtro Point.
- Os retratos da equipe variam pelo traço no escritório e pelo estado do trabalho no Kanban.
- O elenco com nome recebeu 24 modelos fixos em 16 × 20, com variações no contorno do rosto, no cabelo e nos acessórios. Um nome alternativo no recrutamento usa seu próprio modelo.

## Melhorias agrupadas no perfil

- Os dois perfis mostram um único bloco de Melhorias com o ganho total de pontos, sem paginação. O catálogo mantém cada melhoria e seus efeitos, e o quadro mantém o crédito pelos resultados.

## Melhorias individuais e feedback de risco

- Cada melhoria relevante ganhou um quadrado próprio no perfil. Os pontos continuam somando ao total, e os detalhes mostram também efeitos de energia, escala e risco quando aplicáveis.
- O quadro explica fatores de atraso e defeito e credita melhorias que mudaram o resultado do sorteio. O monitoramento avisa quando um bug já chega diagnosticado.

## Efeitos das melhorias

- O catálogo mostra os efeitos do nível selecionado e, ao avançar, o que muda em relação ao nível ativo. O detalhe de produção do perfil identifica as melhorias que contribuem para os pontos.
- O quadro credita atrasos, defeitos e ajustes evitados à melhoria quando ela é a única fonte do efeito. Quando várias contribuem, o aviso usa “Melhorias ativas”.

## Modificadores nos perfis da equipe

- Traços e modificadores aparecem como quadrados compactos com ícones em pixel art e detalhes ao passar o mouse. O escritório mostra a capacidade nominal com traço e melhorias. Apenas o Kanban mostra os efeitos da semana na produção.
- A base do nível ganhou o primeiro quadrado da fileira, com valor neutro. Os dois perfis passaram a seguir a mesma escala de espaçamento entre total, efeitos e detalhes.

## Capacidade semanal no escritório e no Kanban

- Os dois perfis mostram o total de pontos e os efeitos do nível, traço, melhorias e cansaço. O perfil do Kanban mostra o cartão, a etapa e a disponibilidade atual.
- A campanha calcula a produção em pontos semanais. Faltas parciais são sinalizadas ao abrir a semana e reduzem o tempo disponível em 20%. Férias e esgotamento deixam a pessoa fora da escala. [ADR-0104](decisions/ADR-0104-capacidade-semanal-nos-perfis.md).

## Polimento local do perfil da equipe

- O perfil mostra disponibilidade, produção base e salário semanal, seguidos do traço da pessoa e da próxima promoção. A promoção informa o XP, o ganho de produção, o novo salário e o custo. A demissão pede confirmação e informa o custo antes de efetivar a saída.
- Os retratos usam bustos neutros em 16 × 20 com o cabelo, as cores e os acessórios de cada personagem. [Captura no Unity Editor](design/perfil-equipe-validacao.png).

## Retorno à pixel art original

- A equipe e os perfis voltaram a usar sprites de 16 × 20. Os objetos do escritório e do menu voltaram ao desenho original. A experiência de 32 × 40 ficou registrada nas capturas do piloto.

## Polimento local do escritório após a beta.77

- Porte atual e progresso ficam no card de Porte. O ranking abre a Evolução na métrica selecionada. A visão geral reúne caixa, custo semanal, fôlego e entregas.
- Projetos concentra a consulta de acertos e entregas. A equipe visita servidor, estante e planta desde a Startup, e esses itens reagem também ao clique.
- O botão Evolução usa apenas seu próprio rótulo. Mesas e móveis interativos ficam sem etiquetas e molduras de hover.

## Polimento local do mural após a beta.77

- Os cartões identificam as propostas pelo risco e agrupam entregas, prazo e valores em linhas comparáveis. Saíram o quadro de equipe, o anúncio da previsão bloqueada e a projeção para o prazo inteiro.

## Versão 2.0.0-beta.77 — Progressão pelo porte

- **Fundação.** A campanha começa em Startup após informar o nome da empresa. O porte substitui a dificuldade nas telas da campanha.
- **Equipe.** O esforço do cartão define quanto trabalho falta. A faixa de complexidade já não reduz a produção da pessoa nem aumenta seu risco de bug. O traço Versátil ajuda na troca de cartão.
- **Escritório e mural.** Projetos concluídos e Evolução da empresa têm atalhos próprios. A porta aponta para o mural ou para o projeto em andamento. As propostas destacam escopo, prazo e valores e mostram quando usar todo o prazo resulta em empate.
- **Quadro e resultado.** O detalhe do cartão mostra responsável, energia e a condição de liberação da dependência. Após o acerto, o escritório dá o valor da multa e o resultado mostra a variação líquida da reputação.
- **Téo.** As falas acompanham a fundação, a leitura de contratos, a progressão e os atalhos do escritório. [ADR-0103](decisions/ADR-0103-progressao-pelo-porte-e-leitura-da-campanha.md)

## Ajustes locais após a beta.76

- **Escritório.** Balões de fala permanecem dentro da tela durante a animação e quebram textos longos em linhas. Verificado na Game View e em 5/5 testes de layout pela Unity CLI.

## Versão 2.0.0-beta.76 — Menos é mais: sem banco, sem moral, contratos que crescem com o porte

- **Sem banco.** Saíram empréstimos, investidores, juros e o empréstimo de emergência. No quadro o caixa pode ficar negativo, com um aviso; se o contrato fechar no negativo, a empresa vai à falência. A Pequena Empresa pede 2 contratos seguidos no prazo no lugar de "sem dívidas".
- **Sem moral.** O rendimento vem da energia ("stamina" virou energia). Cada pessoa mostra os pontos por semana no quadro e no perfil; saíram a moral e o rendimento médio da equipe.
- **Sem capacidade de mercado.** O mural mostra a equipe por área e nível. A complexidade das tarefas (C1 a C5) virou regra interna: não aparece no cartão, no mural nem no perfil; o jogador sente nos pontos, nos bugs e nos atrasos.
- **Risco pelo porte.** Multa de 10% a 40%, atraso e bug de 0,8× a 1,3×, auditoria e falha de segurança só a partir da Média.
- **Melhorias objetivas.** Cada nível traz o efeito total da linha, com o número exato, e substitui o anterior. A Escala ganhou o nível IV: férias automáticas.
- **Portes:** Startup, Microempresa, Pequena Empresa, Média Empresa, Grande Empresa e Multinacional. Qualquer porte da escada pode ser consultado, mesmo bloqueado.
- **Escritório.**
  - Card de Projetos na parede: estrelas de verdade, medalhas, lucro e reputação; abre o histórico.
  - O ranking abre a Evolução da empresa: caixa, reputação e valor projeto a projeto.
  - A visão geral só informa, em seis cards (caixa, fôlego, valor, reputação, entregas e equipe) que ocupam a parede até os blocos. A coluna fica só com Melhorias e Porte.
  - Saíram os móveis do chão; as pessoas fazem gestos e falas próprias na mesa, só no escritório.
- **Histórico de projetos:** medalhas ganhas e perdidas com o critério, a conta das estrelas e as entregas semana a semana.
- **Calibragem do dinheiro e dos contratos.** Contratos de 3 a 36 cartões e até 52 semanas conforme o porte; margem de 100% a 120% sobre a folha planejada. No simulador, a estratégia que cresce chega à Multinacional nos contratos 20 ou 21, sem falência, com 1,2 a 3,9 milhões em caixa (antes, 8 a 12). O mural mostra o lucro se entregar no plano e o resultado usando o prazo inteiro. [ADR-0102](decisions/ADR-0102-menos-e-mais-sem-banco-sem-moral.md)
- **Saves:** versão 5; empresas antigas viram empresa nova.

## Versão 2.0.0-beta.75 — Um dev por tarefa, complexidade e projetos por setor

- **Um cartão por pessoa, em qualquer nível.** O WIP da coluna é o número de pessoas da área. Quem termina o próprio cartão antes do fim da semana ajuda no cartão de um colega (aviso AJUDA).
- **Tirar e trocar no quadro.** O X no rosto do responsável deixa o cartão livre. Escolher alguém que está em outro cartão o traz (TRAZER), e o cartão antigo fica livre.
- **Escada de senioridade.**

  | | Júnior | Pleno | Sênior | Tech Lead |
  |---|---|---|---|---|
  | Pontos por dia | 12 | 16 | 20 | 24 |
  | Complexidade sem penalidade | C2 | C3 | C4 | C5 |
  | Bug | ×1,5 | ×1,0 | ×0,6 | ×0,4 |
  | Atraso | ×1,3 | ×1,0 | ×0,7 | ×0,5 |

  Acima do nível, a pessoa rende metade e erra o dobro.
- **Complexidade de 1 a 5 no cartão** (C1 a C5). O perfil diz até onde a pessoa vai e o que a promoção libera.
- **Seis projetos novos, por porte:** site institucional, loja virtual, agenda de clínica, gestão para varejo, marketplace e plataforma de pagamentos. Cada um tem clientes fictícios, dependências e tarefas mais difíceis a cada porte.
- **Téo** explica o cartão por pessoa, a complexidade e a ajuda ao colega na primeira vez que aparecem.
- **Builds em `C:\Users\topri\Documents\Unity\Kanban\Builds`**. [ADR-0101](decisions/ADR-0101-um-dev-por-tarefa-complexidade-e-projetos-por-setor.md)

## Versão 2.0.0-beta.74 — Escritório e tour

- **Tour do Téo.** Duas falas no escritório, com o mural aberto para escolher o contrato no fim. O primeiro quadro tem quatro instruções, e a dependência recebe uma dica quando aparece. Avisos de gestão aguardam uma nova ação ou visita.
- **Diálogos.** A opção de texto instantâneo mostra a fala inteira assim que a caixa abre.

- O código do quadro agora tem arquivos próprios para arrasto, detalhes dos cartões, feedback e demonstração. A apresentação reutiliza a mesma explicação de dependência e consulta a equipe uma vez ao montar o detalhe.
- O escritório tem arquivos próprios para os painéis e a entrada no projeto. A visão geral abre seus destinos por ações ligadas ao próprio painel, dispensando o roteamento global por índices.
- **Equipe no escritório.** As mesas e os personagens são reaproveitados em atualizações de caixa e de vagas. A tela consulta a mesma disponibilidade para exibir férias, esgotamento e faltas recentes e para decidir quem pode circular pelo escritório.
- **Escritório da Gigante.** Os nomes das pessoas ficam dentro do espaço da própria mesa em telas estreitas. O teste de layout percorre o escritório cheio, o ranking, o mural e painéis de gestão.
- **Telas de gestão.** Projetos mostra um único aviso até haver histórico. Porte resume os desbloqueios sem contagens soltas. A visão geral e Caixa e banco apresentam o fôlego de caixa em semanas de operação, incluindo serviços ativos quando houver.
- **Contrato ativo.** As faixas de Caixa, Melhorias e RH têm avisos mais curtos. O orçamento do ERP usa o custo semanal completo e mostra um prazo por proposta. A ficha e o atalho de Projetos usam “resultado” também quando houve prejuízo.

## Versão 2.0.0-beta.73 — Prazo e acerto mais claros

- **Mural.** A proposta mostra um prazo contratual e estima custo e lucro considerando esse prazo. Valor e sinal têm espaço próprio nas propostas de milhões. A previsão baseada na equipe continua disponível onde já era oferecida.
- **Projetos.** A ficha mostra semanas usadas, reputação, estrelas, entregas aceitas e lucro exato. Parcelas já recebidas aparecem como parte do valor das entregas. A multa aparece separada.
- **Quadro.** O aviso de atraso cabe no cartão em 1280 × 720.
- **Fases.** O briefing e o aceite parcial contam os aditivos junto com o trabalho contratado. O aviso de pagamento usa o nome da fase.
- **Testes.** O PlayMode abre a prorrogação pelo botão, reabre o projeto e verifica um único acerto com a multa definida no prazo original.

## Versão 2.0.0-beta.72 — Validação e retomada da campanha

- **Retomada das simulações de campanha.** O diário agora registra quando o jogador automático liga a escala. A transição de fase reproduz a mesma equipe e o trabalho acumulado.
- **Validação da campanha.** O PlayMode exige o resultado do contrato, passa pelo escritório entre fases e verifica a atribuição após reabrir o quadro e o acerto após recarregar a empresa.
- **Dados de teste isolados.** Sessões dos testes ficam no mesmo armazenamento em memória que a campanha de teste.
- **Validação local mais curta.** Um comando para Golden, EditMode e PlayMode com filtro, contagem e log completo. As instruções de agentes apontam para as regras e os comandos vigentes.
- **Saves de desenvolvimento.** O menu escolhe o último slot semanal compatível. Saves de formatos anteriores permanecem nos locais originais. [ADR-0100](decisions/ADR-0100-saves-validacao-e-builds.md)
- **Primeiro quadro.** O mentor explica o limite de WIP, a volta para correção e o botão Encerrar semana com o vocabulário da campanha.
- **Arrasto de cartões.** Pegar um cartão que ainda desliza cancela o movimento anterior e entrega o controle ao ponteiro.

## Versão 2.0.0-beta.71 — Projetos e o cartão que sumia

- **Projetos no lugar de Finanças.** O bloco guarda os últimos 20 contratos. A ficha de cada um mostra:
  - o plano contra o real e o dinheiro;
  - pontos, estrelas e reputação;
  - o que aconteceu no quadro: bugs, ajustes do cliente, atrasos, semanas organizadas e o gargalo;
  - as decisões dos eventos e o XP de cada pessoa;
  - a lição do projeto.
- **Caixa e banco:** o fluxo de caixa e o banco e os investidores abrem pela visão geral. Cada bloco da visão geral ganhou um botão ABRIR.
- **Corrigido o cartão que sumia** atrás de outro ao encerrar a semana e só reaparecia quando um evento criava um cartão novo. A tremida de atraso brigava com o deslizar para a vaga nova. Um teste novo joga contratos inteiros pelo botão Encerrar semana.
- **Banco:** a descrição dos investidores não fica mais cortada. [ADR-0099](decisions/ADR-0099-projetos-no-lugar-de-financas-e-cartao-escondido.md)

## Versão 2.0.0-beta.70 — O porte exige uma equipe à altura

- **O mercado do porte define o prazo.** Cada porte espera uma equipe, de 2 devs e 1 QA na Garagem a 4 e 4 com Tech Leads na Gigante. O prazo e o plano das propostas saem dela, não da sua equipe. Quem fica abaixo gasta a reserva e paga multa; quem cresce entrega antes e lucra mais. O cliente nunca paga menos que a folha da sua equipe.
- **Selo de capacidade no mural:** "CAPACIDADE X% DO MERCADO", pela área que é o gargalo. Com a Previsão de entrega, cada proposta diz em quantas semanas a sua equipe entrega; sem ela, o cartão indica a melhoria.
- **Cada escolha mostra o efeito:** o perfil diz quantos pontos por semana a pessoa rende e quanto a promoção soma; o candidato mostra a capacidade antes e depois; a melhoria mostra "+X% CAPACIDADE".
- **Metas novas:** a Grande pede 6 pessoas, e a Gigante, um Tech Lead em Desenvolvimento e em Testes. O Téo avisa quando a capacidade cai abaixo de 90%. [ADR-0098](decisions/ADR-0098-o-porte-exige-uma-equipe-a-altura.md)
- **Telas do escritório revisadas** na WebGL em 1280×720:
  - **Visão geral do escritório:** uma informação por linha, sem quebrar no meio do valor, e com a capacidade no lugar da reputação repetida.
  - **Visão geral completa:** sem "deve R$ 0".
  - **Porte:** a linha da Gigante não corta mais, e o painel mostra a equipe que o mercado do próximo porte espera.
  - **Melhorias:** o ATUAL não encosta mais no nível.
  - **Mesa livre:** diz em qual área contratar.
  - **Mural:** o selo de capacidade tem contraste.

## Versão 2.0.0-beta.69 — Equipe por área e textos de volta

- **No máximo 4 devs e 4 QA.** O RH não contrata numa área cheia ("DESENV. CHEIO · 4 DE 4"), e as mesas livres vão para a área com espaço. O cenário do modo desenvolvedor monta equipes equilibradas.
- **Um Tech Lead em cada área:** Desenvolvimento e Testes podem ter o seu.
- **Textos que tinham sumido voltaram:** o tipo do cartão, o PRECISA DE e o estado da semana. O teste de layout agora pega texto que corta e joga algumas semanas do quadro.
- **Hierarquia de texto:** a legenda em mono fica em 16 e o texto em 18. O botão MANUAL tem banda própria e não cobre mais ninguém.
- **Ninguém repete nome na equipe.** [ADR-0097](decisions/ADR-0097-equipe-por-area-e-textos-que-somem.md)

## Versão 2.0.0-beta.68 — Texto legível e pessoas com espaço

- **Nada abaixo de 18 pontos** na tela de referência (era 9 a 15 em cerca de 130 textos). Texto corrido encolhe até caber, e o teste de layout agora falha se algo ficar pequeno demais ou vazar.
- **Devs no escritório:** as áreas se ajustam à largura da tela, e as mesas dividem a área em fatias iguais, centradas. Com quatro ou mais, o boneco encolhe para sempre sobrar vão. A faixa da equipe no quadro ficou mais alta, e as barras de energia e moral não cobrem mais o nome.
- **Menos informação repetida:** mesa livre diz só LIVRE, "ATRIBUIR" no quadro, "SINAL" no mural, escada de portes com os dois primeiros ganhos.
- **Espaço e alinhamento:** ranking em duas colunas, topo do escritório com legenda e selo separados, blocos do menu e linhas do briefing mais altos. [ADR-0096](decisions/ADR-0096-legibilidade-e-espacamento-da-interface.md)

## Versão 2.0.0-beta.67 — Preço pelo escopo, aditivo e rivais fictícios

- **Propostas equilibradas.** O cliente paga o plano com a margem do risco (150%, 170% e 190%), e cada semana de reserva cobre metade da folha, com piso de 105% da folha do prazo. Na Garagem, no Normal, o lucro do plano passa a R$ 13.150, R$ 21.400 e R$ 27.750, em vez de a Ambiciosa render sete vezes a Segura. O mural destaca o lucro do plano e mostra o que sobra se a equipe usar a reserva toda.
- **Pedido urgente vira aditivo.** O cartão urgente que entra por evento aumenta o contrato no valor médio de um cartão e conta como entrega contratada. Em contrato de duas fases, ele pertence à fase em que foi pedido: entregue na fase I, continua em Pronto e não entra na contagem da fase II. Bug, correção crítica e ajuste de aceite continuam como imprevistos.
- **Rivais com nomes fictícios:** FORJA DIGITAL, NUVEM ALTA, BAOBÁ TECH, CÓDIGO NORTE, SINAPSE LABS e QUARTZO SOFTWARE, também nos saves antigos.
- **A equipe andando não segura o clique:** durante a caminhada, entrar no projeto pula a animação. [ADR-0095](decisions/ADR-0095-preco-pelo-escopo-e-aditivo.md)

## Versão 2.0.0-beta.66 — Revisão integrada da campanha semanal

- **Carregar jogo** pagina de sete em sete. Empresas além da sétima voltam a ser alcançáveis (REV-06), com teste PlayMode.
- O **selo e o bloco do porte** mostram o progresso da próxima meta quando ela é única (“META 1/2 PARA MICRO” no selo, “Entregar 2 projetos (1/2)” no bloco), em vez de “METAS 0/1” logo depois da primeira entrega.
- Restos do turno diário na campanha semanal: o cabeçalho do evento diz SEMANA, o aviso do empréstimo de emergência fala em juros por semana e cinco descrições de melhorias passaram a semanas.
- Três textos de evento da fase 1, usados também na campanha, ficaram neutros quanto ao tempo (“+1 bloco de trabalho”, “já”). O golden master foi regravado só por texto: 31 campos `message` mudaram, nenhum número.

## Versão 2.0.0-beta.65 — Dependências e ritmo da campanha

- Téo explica **PRECISA DE** no primeiro quadro em que existe um cartão visivelmente esperando outro chegar a Pronto. A explicação entra uma vez por empresa.
- Eventos de decisão e pedidos de ajuste do cliente compartilham uma semana de intervalo livre. Quando há mais de um evento elegível, a ordem de prioridade varia entre contratos. [ADR-0094](decisions/ADR-0094-mentor-e-ritmo-dos-eventos.md)

## Versão 2.0.0-beta.64 — Entrada por fase e prorrogação

- A sala do projeto indica se o jogador vai abrir ou retomar a Fase I ou a Fase II.
- Ao encerrar um contrato com entregas pendentes no prazo original, o cliente oferece uma única prorrogação. A multa é calculada sobre o que atrasou e cobrada no acerto, inclusive quando todo o escopo é aceito depois. [ADR-0093](decisions/ADR-0093-prorrogacao-de-contrato.md)

## Versão 2.0.0-beta.63 — Escopo das fases no Kanban

- Projetos em duas fases com pelo menos oito cartões distribuem melhor o trabalho. Um projeto com dez cartões abre com cinco e libera os outros cinco na fase seguinte.
- O quadro mostra o progresso aceito da fase e do projeto. O briefing indica o escopo total e o prazo único do contrato. [ADR-0092](decisions/ADR-0092-escopo-das-fases.md)

## Versão 2.0.0-beta.62 — Cenários no modo desenvolvedor

- O seletor de porte joga uma campanha com as regras reais até chegar ao ponto escolhido. A empresa simulada ganha histórico, reputação, XP e caixa pelas entregas. Entre contratos, contrata, promove e investe em melhorias.
- O cenário fica em memória e pode ser jogado no escritório e no Kanban. **Voltar à campanha** restaura a empresa original. [ADR-0091](decisions/ADR-0091-cenarios-de-campanha.md)

## Versão 2.0.0-beta.61 — Mercado, prazos e equipe

- A empresa começa com zero de reputação. Rivais estabelecidos avançam em ritmos diferentes após contratos entregues, e a pontuação assinada continua entrando no ranking no acerto final.
- As propostas seguras dão mais tempo para aprender. Um atraso preserva o cartão na etapa atual com o progresso acumulado e continua no fechamento seguinte no ritmo normal. Dependências são explicadas no cartão e no tour.
- O cansaço semanal ficou mais perceptível entre contratos. Férias recomendadas e faltas recentes aparecem nos personagens. A equipe dá retorno visual ao receber um cartão e interage com mais objetos conforme o escritório cresce. [ADR-0090](decisions/ADR-0090-mercado-prazos-e-cansaco.md)

## Versão 2.0.0-beta.60 — Pontuação, equipe e fluxo semanal

- O acerto do contrato agora mostra pontuação, estrelas, quatro medalhas e feedback por conceito em uma tela. A pontuação soma diretamente à reputação do ranking.
- A falta parcial reduz a capacidade na semana. Férias agendadas suspendem o trabalho por uma semana e recuperam energia. Moral e cansaço continuam entre contratos. Trabalhar abaixo de 50 de energia custa moral. Abaixo de 25, a pessoa sai da escala até se recuperar.
- O café passou a ser só animação. O quadro distingue pessoas disponíveis, trabalhando e aguardando. O botão Fluxo ajuda a ler WIP, vazão, envelhecimento e tempo de ciclo. [ADR-0089](decisions/ADR-0089-pontuacao-e-equipe-semanal.md)

## Versão 2.0.0-beta.59 — Aceite, acerto e reputação

- O mural compara propostas com um prazo por projeto, risco, custo, sinal e multa. O briefing apresenta os critérios de aceite do quadro.
- Aceite parcial e acerto final usam a mesma tela. O final mostra caixa atualizado, multa, bônus e efeito no ranking. Medalhas e feedback Kanban ficam em Detalhes.
- A pontuação do projeto gera pontos de reputação proporcionais ao desempenho por entrega. Duas ou três estrelas rendem bônus no acerto de projetos concluídos. [ADR-0088](decisions/ADR-0088-aceite-acerto-e-reputacao.md)

## Versão 2.0.0-beta.58 — Arrasto, dependências e reserva

- O arrasto mostra a posição de destino e rola a coluna perto das bordas. O rodapé indica as pessoas elegíveis com um contorno no retrato.
- Um retorno manual preserva progresso. Dependências exigem aceite em Pronto. Encerrar a semana com trabalho dependente pendente gera aviso e pontuação de impedimento.
- Toda nova proposta mostra plano de execução, reserva para imprevistos e prazo total. [ADR-0087](decisions/ADR-0087-retornos-e-reserva.md)

## Versão 2.0.0-beta.57 — Escala no rodapé e equilíbrio de contratos

- Clicar no + ou arrastar um cartão de Desenvolvimento ou Testes destaca quem pode assumir na equipe do rodapé. Trocar ou remover mantém os pontos já feitos.
- A Ambiciosa da Gigante no Pesadelo passa a 26 semanas. Outros prazos foram recalibrados com duas amostras. A estimativa distingue traços e efeitos da equipe. [ADR-0086](decisions/ADR-0086-escala-no-rodape-e-calibracao.md)

## Versão 2.0.0-beta.56 — Previsão semanal e fases jogáveis

- Os quadrados mostram semanas previstas com a escala atual. Progresso em pontos, avisos e calendário ficam identificados no quadro.
- Tentar iniciar uma tarefa com dependência pendente tira 25 pontos e registra o impedimento. O saldo e a semana não mudam.
- Contratos longos podem ter duas fases separadas por uma volta ao escritório. A primeira entrega libera uma parcela. [ADR-0085](decisions/ADR-0085-previsao-e-fases-jogaveis.md)

## 2026-11-20 — Versão 2.0.0-beta.55 — Contratos por porte

- Contratos crescem de 3 a 10 cartões iniciais. As propostas passam a cobrar 20%, 30% ou 40% sobre o valor sem aceite.
- O cartão mostra semanas de esforço e pré-requisitos. Reprovações no QA reiniciam Desenvolvimento e Testes e retornam para A Fazer.
- Contratos longos podem ter um marco intermediário. O quadro mostra seus cartões e o pagamento entra na semana da entrega. [ADR-0084](decisions/ADR-0084-escopo-e-marco-no-kanban.md)

## 2026-11-20 — Versão 2.0.0-beta.54 — Campanha semanal

- A campanha passa a encerrar semanas. Perfil, propostas, quadro e resultado usam a nova unidade. A folha e os serviços ativos são cobrados a cada turno.
- A capacidade de atribuir vários cartões cresce com a senioridade. O tempo da pessoa é repartido entre as etapas que ela assumiu.
- Prazos, escopos e preços das três propostas usam a equipe e o perfil de risco da oferta. A multa incide sobre o valor que ficou sem entrega. O diário semanal usa um save separado. [ADR-0083](decisions/ADR-0083-campanha-semanal.md)

## 2026-11-19 — Versão 2.0.0-beta.53: o projeto continua, pausa para o café e ordem da fila

- Corrigido: voltar do escritório para o quadro (ou reabrir o jogo) recomeçava o projeto. Agora o quadro volta exatamente como estava ([ADR-0082](decisions/ADR-0082-projeto-continua-cafe-e-ordem-da-fila.md)).
- Na campanha, a folga virou pausa para o café no escritório. A pessoa folga no próximo dia de projeto, sem custo extra e sem passar o dia.
- No Backlog e no A Fazer, arraste o cartão dentro da coluna para mudar a ordem da fila.

## 2026-11-19 — Versão 2.0.0-beta.52: textos com voz de jogo

- O Téo fala como personagem: frases curtas, humor leve e um conceito por vez ([ADR-0081](decisions/ADR-0081-textos-com-voz-de-jogo.md)).
- Eventos e escolhas viraram cenas, como "Lembra a regra de {card}? Então, mudou." e "A reitoria pediu 'só mais uma tela'".
- Sem gênero presumido ("Bem-vindo", "Desenvolvedor doente") e sem "(s)" ou "(es)": o plural é de verdade.
- Mapa, faixa do marco, previsões do mural e fim dos empréstimos passaram a ser uma frase inteira cada, prontas para tradução.

## 2026-11-19 — Versão 2.0.0-beta.51: nenhum texto vazando e PULAR TOUR de verdade

- Um teste novo abre menu, escritório e quadro em 1024x768, 1280x720 e 1920x1080 e falha quando um texto não cabe ([ADR-0080](decisions/ADR-0080-pixel-art-e-ui.md)).
- Corrigidos os textos que vazavam:
  - o cartão da empresa falida no menu;
  - a mensagem de baixo do escritório;
  - os blocos de Finanças, Melhorias e Porte em tela 4:3;
  - a previsão do mural;
  - os detalhes da visão geral;
  - o estado sob cada pessoa.
- PULAR TOUR encerra todas as apresentações que estavam na fila daquela tela, e não só a aberta.

## 2026-11-19 — Versão 2.0.0-beta.50: escritório e menu com mais objetos

- Objetos novos em pixel art ([ADR-0080](decisions/ADR-0080-pixel-art-e-ui.md)): janela da cidade, bebedouro, luminária, impressora e estante de troféus.
- O escritório ganha objetos conforme cresce: luminária na garagem, bebedouro na pequena empresa, impressora na média e troféus na grande.
- O menu tem uma janela para a cidade, de dia ou de noite pelo relógio de quem joga, e bebedouro, sofá e luminária no chão.

## 2026-11-19 — Versão 2.0.0-beta.49: rostos e roupas em pixel art

- Cada pessoa tem um visual próprio ([ADR-0080](decisions/ADR-0080-pixel-art-e-ui.md)): 6 tons de pele, 8 cores e 10 cortes de cabelo, barba, óculos, fone, gorro, boné ou brinco. Quem é contratado não repete mais o rosto da equipe inicial.
- A roupa diz a área: moletom para quem desenvolve, gola e crachá para quem testa.
- Na mesa, cada um tem o seu objeto (café, chá, celular, pato de borracha ou livro) e mexe nele de vez em quando.
- O Téo ganhou óculos e barba por fazer.

## 2026-11-19 — Versão 2.0.0-beta.48: economia real, salário mensal e traços com custo

- Salários de mercado ([ADR-0079](decisions/ADR-0079-economia-real-e-tracos.md)): júnior R$ 4.200 por mês, pleno R$ 7.980, sênior R$ 13.650 e tech lead R$ 17.850. Fichas e perfis mostram "R$ 4.200/mês · R$ 200 por dia".
- Caixa, crédito, empréstimos, investidores, metas, preços e ranking ficaram 2,5 vezes maiores; as propostas acompanham a folha. Saves antigos são convertidos na mesma proporção.
- Dez traços, todos com vantagem e custo. Os novos são ambição, calma, hiperfoco e início de carreira, e os antigos ganharam o custo que faltava.
- Cada pessoa tem uma mania com fala própria no perfil e no cartão do quadro.

## 2026-11-19 — Versão 2.0.0-beta.47: central de textos

- Todo texto de tela saiu do código para a central de textos: um arquivo por área (menu, escritório, pessoas, mentor, quadro, eventos, cartões, resultado e comum), 1.639 textos, prontos para tradução e para a reescrita ([ADR-0078](decisions/ADR-0078-central-de-textos.md)).
- Opções ganharam a linha IDIOMA. Por enquanto só há português (Brasil); uma língua nova é uma pasta com as mesmas chaves.
- Um teste novo falha quando alguém escreve texto de tela direto no código.
- O mural explica que, do portal em diante, cada marco fechado paga a parcela na hora.

## 2026-11-18 — Versão 2.0.0-beta.46: uma pessoa por cartão, marcos e mapa do projeto

- Uma pessoa por cartão: o par saiu da escala, e no menu do cartão clicar em outra pessoa coloca ela no lugar ([ADR-0077](decisions/ADR-0077-uma-pessoa-por-cartao-e-contratos-sem-compra.md)).
- O menu do cartão mostra, de cada pessoa, o rendimento naquele cartão, energia, moral, traço e XP. O perfil não atribui mais cartão.
- O dia de trabalho aparece mesmo quando não fecha um bloco: o bloco se enche aos poucos e o status diz "FALTA 1D · 70%". Um dia de cartão agora é o dia de um júnior em ritmo normal.
- Nenhum contrato exige compra: saíram o repositório e a nuvem, e quem comprou recebeu o valor de volta.
- Do portal em diante, o projeto tem mapa: cartões em camadas (base, funcionalidades, integrações) com setas de dependência e o selo "PRECISA DE" ([ADR-0076](decisions/ADR-0076-marcos-e-mapa-de-dependencias.md)).
- Cada camada é um marco com prazo: fechou, o cliente paga a parcela na hora (80% se atrasou). O próximo marco aparece na faixa do quadro, e o botão MAPA DO PROJETO abre o mapa.
- A "Programação em par" virou o "Dojo de código".

## 2026-11-18 — Versão 2.0.0-beta.45: tour do mentor sem desfoque

- O tour do Téo não desfoca mais a tela: o resto escurece, o jogo continua legível e a parte citada fica acesa, com moldura pulsando ([ADR-0075](decisions/ADR-0075-tour-guiado-do-mentor.md), revisão).
- Nos passos de clique, uma etiqueta "CLIQUE AQUI" quica em cima do destaque.
- O PULAR TOUR fica dentro da caixa de diálogo e não cobre mais o MENU.

## 2026-11-18 — Versão 2.0.0-beta.44: tour guiado do mentor

- Quando o Téo fala, o fundo fica desfocado e a parte que ele cita fica nítida, com moldura pulsando ([ADR-0075](decisions/ADR-0075-tour-guiado-do-mentor.md)).
- No primeiro escritório ele pede para clicar no mural, em Finanças e em Melhorias. Quando o painel abre, ele detalha a mecânica com o painel em destaque e depois o fecha.
- No primeiro quadro, destaca as colunas, o avatar fantasma e o ENCERRAR DIA. A caixa de diálogo sobe quando o destaque está embaixo.
- PULAR encerra o tour a qualquer momento.

## 2026-11-18 — Versão 2.0.0-beta.43: atribuir pelo próprio cartão

- Na escala manual, o cartão sem ninguém mostra um avatar fantasma com "+". Clicar abre, ao lado do cartão, o menu com as pessoas da área, no estilo de Trello, Linear e Notion ([ADR-0074](decisions/ADR-0074-atribuir-pelo-cartao.md)).
- Quem está no cartão vem primeiro, marcado. Cada pessoa mostra o estado (livre, em outro cartão, cansada, de folga) e o que o clique faz: atribuir, entrar em par, trocar ou tirar.
- O cartão mostra o rosto de quem está nele e o do par. O menu fecha com clique fora ou Esc.
- O sinal do contrato ajuda a pagar o repositório: a empresa sem caixa não trava no primeiro contrato.

## 2026-11-18 — Versão 2.0.0-beta.42: sem assinaturas

- Não há mais assinatura: tudo é compra única, e a despesa do dia é só a folha ([ADR-0073](decisions/ADR-0073-sem-assinaturas.md)).
- Repositório e nuvem viraram a linha "Código e hospedagem". Aceitar o contrato compra o que falta, e o botão mostra o preço ("ACEITAR E COMPRAR GIT · R$ 600").
- O plano de IA é comprado por estágio (Assistente, Agente, Squad). Entre os comprados, a troca é livre.
- Saves antigos: o que era assinado vira compra feita, sem cobrar.

## 2026-11-18 — Versão 2.0.0-beta.41: mentor na campanha

- Téo, o coach de agilidade, apresenta a empresa no primeiro escritório: mural e contrato, caixa e folha, equipe, RH, melhorias, porte e a sala do projeto ([ADR-0072](decisions/ADR-0072-mentor-na-campanha.md)).
- No primeiro quadro, explica o Kanban do projeto: colunas e WIP, a escala manual, encerrar o dia, a reprovação no QA e o XP.
- Ele volta cada vez que a empresa ganha uma mecânica nova: escala automática, alerta de parado, CFD, previsão Monte Carlo, Revisão por PR, plano de IA, gestão financeira e cada porte novo.
- Cada fala aparece uma vez por empresa. Empresas que já tinham contrato pulam as apresentações.

## 2026-11-18 — Versão 2.0.0-beta.40: melhorias só de compra, IA num cartão e seletor de níveis

- Toda linha de melhoria é compra única por nível. Assinatura por dia fica só para as licenças que o contrato exige (repositório e nuvem, num cartão próprio) e para o plano de IA ([ADR-0071](decisions/ADR-0071-melhorias-so-compra-ia-num-cartao-e-seletor.md)).
- A IA virou o cartão "Plano de IA" (Sem IA, Assistente, Agente, Squad) e a linha "Segurança da IA". O chat de IA saiu: repetia o chat da equipe.
- O risco da IA diz de onde vem a revisão: a melhoria Revisão por Pull Request, na aba Qualidade.
- Em cada cartão, os blocos I, II, III são um seletor: clicar mostra o que o nível traz, com o atual marcado.
- O app não exige mais os testes automatizados. Saves antigos: o que era assinatura vira compra feita, sem cobrar.

## 2026-11-18 — Versão 2.0.0-beta.39: bloqueio claro durante o projeto

- Com contrato ativo, Melhorias, Perfil, Vaga e Finanças mostram a faixa "CONTRATO EM ANDAMENTO", dizendo o que fica travado até o fim do projeto e o que continua liberado ([ADR-0070](decisions/ADR-0070-bloqueio-claro-durante-o-projeto.md)).
- Botões travados dizem "SÓ ENTRE PROJETOS", e o bloco de Melhorias na parede diz "travado no projeto".

## 2026-11-18 — Versão 2.0.0-beta.38: escala automática na hora

- No automático, a pessoa entra no cartão assim que ele chega à coluna, sem esperar o fim do dia; o rosto aparece no cartão na hora ([ADR-0069](decisions/ADR-0069-escala-automatica-na-hora.md)).
- Dar folga tira a pessoa do cartão na hora, e outra pessoa livre da área assume.

## 2026-11-18 — Versão 2.0.0-beta.37: escala manual e automação por melhoria

- Na campanha e na partida rápida com equipe, quem escolhe o cartão de cada pessoa é você: clique na pessoa e escolha o cartão no perfil ([ADR-0068](decisions/ADR-0068-escala-manual-e-automacao-por-melhoria.md)).
- Cartão sem ninguém mostra "SEM RESPONSÁVEL" e não anda. Quem está livre aparece em amarelo, e o rosto de quem pegou o cartão aparece nele na hora.
- Cada coluna de trabalho tem o botão "MANUAL / AUTO" da escala. A escala automática é a nova melhoria "Automação da escala": Dev (micro), QA (pequena) e Code Review (média).
- Tutorial, jogador automático e simulação do mural continuam com a escala automática.

## 2026-11-18 — Versão 2.0.0-beta.36: melhorias em linhas com níveis

- A empresa começa sem nenhuma melhoria. O contrato que pede o repositório, a nuvem ou os testes automatizados assina a licença ao ser aceito ([ADR-0067](decisions/ADR-0067-melhorias-em-linhas-com-niveis.md)).
- Melhorias em cinco abas por tipo (Equipe, Qualidade, Fluxo e métricas, Infraestrutura e IA) e 12 linhas com níveis I a IV.
- Cada linha é um cartão com ícone em pixel art, o nível atual, o próximo com vantagem, desvantagem e custo, e o botão de comprar, assinar ou fazer o upgrade.
- A linha aparece no porte do nível I, e cada nível seguinte tem o próprio porte. Saves antigos ficam no nível mais alto que já tinham.

## 2026-11-18 — Versão 2.0.0-beta.35: Gigante do software

- O último porte da empresa passa de "Big Tech" para "Gigante do software", na escada, no aviso de subir de porte e na placa de neon do escritório ([ADR-0066](decisions/ADR-0066-gigante-do-software.md)). Os saves continuam valendo.

## 2026-11-18 — Versão 2.0.0-beta.34: XP por etapa no quadro

- Dev, revisor e QA ganham XP na hora em que concluem uma etapa: 10, ou 15 em cartão grande ou crítico ([ADR-0065](decisions/ADR-0065-xp-por-etapa-no-quadro.md)).
- No fim do dia, "+10 XP" sobe da cabeça de quem ganhou, e o aviso "XP DO DIA" lista quanto cada um ganhou.
- Na campanha, quem junta XP para o próximo nível ganha "PRONTO P/ PROMOVER", som e aviso; a promoção continua no RH.
- O perfil no quadro mostra a barra de XP, com a carreira e o que a pessoa já ganhou no projeto.

## 2026-11-18 — Versão 2.0.0-beta.33: reprovação no QA e retrabalho

- No fim dos testes, o QA pode reprovar o cartão com defeito. Ele volta para Desenvolvimento com retrabalho (30% de cada etapa) e passa de novo pelos testes; sem vaga no WIP, vai para o topo de A Fazer ([ADR-0064](decisions/ADR-0064-reprovacao-no-qa-e-retrabalho.md)).
- QA mais sênior acha mais defeitos. Cada reprovação corta o risco pela metade, e são no máximo 2 por cartão.
- Mesmo aprovado, o defeito que o QA não achou ainda pode virar bug depois da entrega.
- O cartão mostra "REPROVADO NO QA" e "RETRABALHO", e o aviso aparece no canto.
- Golden master do modo com equipe regravado: a regra muda as partidas.

## 2026-11-15 — Unity 6000.6.9f1 e builds pelo Editor aberto

- O projeto passa para a Unity 6000.6.9f1 (versão nos créditos atualizada).
- Testes, Play mode e builds rodam no Editor aberto pela Unity CLI (`com.unity.pipeline`); os builds saem em `Builds\` do projeto, sem a cópia `KanbanBuild` ([build-and-deployment](operations/build-and-deployment.md)).
- O build automático não pergunta mais se recria a Fase 1; o menu "Configurar projeto" continua perguntando.
- No Editor, a partir da segunda vez em Play mode, planta, rack e bonecos não aparecem mais brancos.
- Testes PlayMode sem as APIs de busca que a 6.9 marcou como obsoletas.

## 2026-11-15 — Versão 2.0.0-beta.32: avisos no canto, hora extra automática e moral por pessoa

- Todos os avisos ficam no canto de baixo, à esquerda, com páginas: acertos, erros, dicas, o fim do dia, atrasos, dependências, bugs, faltas, férias e quem fez o quê ([ADR-0063](decisions/ADR-0063-avisos-no-canto-hora-extra-automatica-e-moral-por-pessoa.md)).
- Imprevistos não abrem mais janela. Só o evento de decisão abre, no estilo do mural, com as opções embaralhadas e a dica dentro dela.
- A barra de cima mostra o nome da empresa, e "MENU" vira "VOLTAR AO ESCRITÓRIO".
- A faixa de métricas troca ciclo médio, meta e vazão pelo ritmo. Com equipe, a ponta mostra moral média, rendimento médio e custo do dia.
- A equipe se escala ao encerrar o dia. O cartão não mostra quem está nele, e ninguém trabalha fora da própria área.
- Cada pessoa tem moral própria, a felicidade dela. O rendimento é a média da stamina e da moral (a moral começa em 80, o que dá 90%), e as duas aparecem em barras sob o boneco e no perfil.
- A hora extra acontece sozinha: quando o cartão atrasa, quem estava nele faz hora extra no dia seguinte para terminar.
- Faltas sem aviso, mais comuns com a moral baixa, e férias de 3 dias avisadas 2 dias antes. A folga continua sendo dada pelo jogador.
- A IA é plano da empresa: com ele, toda a equipe usa.
- Clicar numa pessoa abre o perfil no mesmo desenho do escritório.
- A lição 3 do tutorial ensina a folga para quem está parado no gargalo.

## 2026-11-15 — Versão 2.0.0-beta.31: a equipe se escala sozinha, ações por pessoa e dependências

- A daily sai. Nos dias com bug, imprevisto, atraso, dependência, exaustão ou falta, abre um resumo do fim do dia ([ADR-0062](decisions/ADR-0062-equipe-se-escala-acoes-e-dependencias.md)).
- Não dá mais para pôr pessoa em cartão: a equipe se escala sozinha, o cartão difícil vai para quem tem mais experiência e quem sobra ajuda em par.
- O limite de WIP de cada coluna de trabalho é o número de pessoas da área. A hora extra não aumenta o WIP.
- Clicar numa pessoa abre o menu dela: stamina, moral, quanto rende, e as ações trabalho normal, hora extra (até desligar), folga hoje e IA.
- Alguns cartões dependem de outro sem avisar. Quem puxa fora de ordem descobre quando o desenvolvimento trava; o cartão travado pode voltar para a fila.
- A lição 3 do tutorial ensina o WIP pela equipe e a hora extra no gargalo.

## 2026-11-15 — Versão 2.0.0-beta.30: porta no centro e a equipe entrando

- Os blocos de Finanças, Melhorias e Porte ficam na parede, no lugar da janela. Em 4:3, descem para baixo da porta ([ADR-0061](decisions/ADR-0061-porta-no-centro-e-equipe-entrando.md)).
- A sala do projeto fica sozinha no centro do chão, com uma porta maior.
- Ao entrar no projeto, a equipe levanta e entra pela porta. Ao voltar, sai pela porta e volta para as mesas.

## 2026-11-14 — Versão 2.0.0-beta.29: visão geral na parede e menus separados

- Quadro de visão geral na parede, ao lado da janela: caixa, fôlego, reputação, valor, dívida, folha e entregas. Os números saem do topo ([ADR-0060](decisions/ADR-0060-visao-geral-na-parede-e-menus-separados.md)).
- Finanças, Melhorias e Porte abrem cada um o seu menu, sem abas para os outros. A coluna central fica com três blocos.

## 2026-11-14 — Versão 2.0.0-beta.28: coluna central, Melhorias e fluxo de caixa

- A sala do projeto vai para o meio do escritório, entre Dev e QA, com quatro blocos embaixo: Visão geral, Finanças, Melhorias e Porte. Cada bloco tem um resumo e fica amarelo quando algo pede atenção ([ADR-0059](decisions/ADR-0059-coluna-central-e-fluxo-de-caixa.md)).
- A placa do porte sai da parede, que ganha uma janela.
- "Stack e processos" passa a se chamar Melhorias.
- Finanças em três partes:
  - Fluxo de caixa: caixa projeto a projeto, demonstrativo do último projeto, fôlego e despesa por dia.
  - Projetos: receita, custo e prazo.
  - Banco e investidores.
- Nova licença Gestão financeira (ERP), liberada na Micro: projeção do caixa nos próximos 4 projetos e orçamento de cada proposta do mural.

## 2026-11-14 — Versão 2.0.0-beta.27: menu da empresa, RH nas mesas e investidores

- Menu da empresa no bloco central do topo, com abas Visão geral, Finanças, Stack e processos e Porte ([ADR-0058](decisions/ADR-0058-menu-da-empresa-mesas-e-investidores.md)).
- Banco, RH, servidor e estante viram só cenário. O canto esquerdo ganha objetos a cada porte: caixas, planta e quadro Kanban, recepção, mesa de RH, mesa do financeiro.
- RH nas mesas: clicar numa pessoa abre o perfil, com retrato, de onde vem, do que gosta, traço, carreira, promover e demitir. Clicar numa mesa vazia abre a vaga.
- Abrir vaga custa R$ 300 e mostra os candidatos em fichas. Cada um tem um traço (veloz, detalhista, incansável, ensina bem, versátil, boa comunicação), revelado pela entrevista técnica (R$ 100).
- Finanças: fôlego de caixa em dias, despesa por dia (salários, licenças, IA) e gráfico dos últimos projetos com receita, custo e dias usados do prazo.
- Investidores por porte: anjo, seed, Série A, Série B e IPO. O dinheiro entra sem juros, mas os investidores levam parte do lucro de cada projeto.

## 2026-11-14 — Versão 2.0.0-beta.26: Stack e processos por porte

- Ferramentas da empresa passa a se chamar Stack e processos, com uma placa clicável acima do servidor que mostra quantos itens estão em uso e quantos há para comprar ([ADR-0057](decisions/ADR-0057-stack-e-processos-por-porte.md)).
- As estações de trabalho crescem sozinhas com o porte (4, 5, 6, 7 e 8) e não se compram mais.
- Catálogo de 15 para 32 itens: todo porte traz um item novo em cada aba, da garagem à Big Tech, agrupado por porte e com rolagem.
- Itens essenciais já vêm com a empresa: quadro Kanban, daily, repositório Git e chat da equipe.
- Novos itens: nobreak, copa, sala de descanso, deploy canário, escritório híbrido, protótipo de telas, ambiente de dev na nuvem, plataforma interna, chat de IA, revisão por IA, IA treinada no código, squad de agentes, retrospectiva, mentoria, programação em par e Kanban de portfólio.

## 2026-11-14 — Versão 2.0.0-beta.25: ferramentas que otimizam o quadro e fluxo enxuto

- Quadro da campanha sem as colunas Code Review e Deploy: Backlog, A Fazer, Desenvolvimento, Testes e Pronto ([ADR-0056](decisions/ADR-0056-ferramentas-que-otimizam-o-quadro.md)).
- Ferramentas de 5 para 15 itens, em 4 abas com cartões (Infraestrutura, Licenças, IA e Práticas do quadro). Cada uma muda o quadro: análise estática, revisão por Pull Request, Definição de Pronto, CI/CD, homologação, mesas ergonômicas, wiki, monitoramento, CFD e outras.
- "Simulação de prazo" passa a se chamar "Previsão de entrega (Monte Carlo)".
- O quadro avisa em verde quando uma ferramenta evitou um bug, um ajuste do cliente ou uma etapa travada. O resultado ganha a aba Ferramentas e fluxo, com o CFD para quem comprou.
- Prazo e valor das propostas saem da equipe sem ferramentas: o que a ferramenta economiza vira lucro.
- Simulador: comando `tools` mede em quantos projetos cada ferramenta se paga.

## 2026-11-14 — Versão 2.0.0-beta.24: porte da empresa, escritório que cresce e modo desenvolvedor

- Porte da empresa, da startup de garagem à Big Tech, em 6 níveis. Cada porte pede metas (entregas, reputação, sem dívidas, promoção, caixa, ranking, contratos seguidos no prazo) e libera conteúdo ([ADR-0055](decisions/ADR-0055-porte-da-empresa.md)).
- O que estava preso ao número de contratos agora vem do porte: portal e app no mural, IA, sênior, Tech Lead, testes automatizados, melhorias do quadro e o teto de estações (4, 6 e 8). Item bloqueado aparece com "LIBERA: porte".
- Placa do porte na parede com as metas do próximo; painel com a escada completa; aviso e bônus em caixa ao subir.
- O escritório muda com o porte: a garagem tem portão de enrolar e caixas, e depois vêm piso, planta, tapete, sofá, pingue-pongue, fliperama e o letreiro de Big Tech.
- Banco e RH ficam no canto esquerdo; servidor, estante, planta e café no direito.
- Modo desenvolvedor (F2 ou Ctrl+Shift+D no escritório): ir para qualquer porte, dinheiro, reputação, XP, quitar dívidas e contratos jogados pelo robô.
- Simulador: comando `tiers` joga 30 contratos por dificuldade e mostra em que contrato cada porte chega.

## 2026-11-14 — Versão 2.0.0-beta.23: trilha sonora e efeitos (ajustes, parte 2H)

- Trilha original gerada no próprio jogo, sem arquivos de áudio: menu, escritório, quadro e tensão no fim do prazo, com troca suave entre telas ([ADR-0054](decisions/ADR-0054-trilha-sonora-e-efeitos.md)).
- Volume da trilha nas opções.
- Efeitos novos: moeda, compra, promoção, demissão, hover, fala, bug, painel e derrota; a entrega de cartão ganha som.
## 2026-11-14 — Versão 2.0.0-beta.22: ferramentas da empresa (ajustes, parte 2G)

- O servidor do escritório abre as Ferramentas da empresa ([ADR-0053](decisions/ADR-0053-ferramentas-estacoes-licencas-e-ia.md)).
- Estações de trabalho: contratar exige estação livre; cada estação nova custa mais.
- Licenças por dia de projeto (repositório e CI, nuvem para Deploy, testes automatizados); projeto sem a licença pedida não pode ser aceito.
- Plano de IA: sem IA, assistente de código ou agente, com ganho e risco diferentes.
- Melhorias do quadro: simulação de prazo no mural em qualquer dificuldade e alerta de cartão parado.
## 2026-11-14 — Versão 2.0.0-beta.21: objetos do cenário e equipe andando (ajustes, parte 2F)

- Banco, RH, mural, porta do projeto, servidor, estante e café viram objetos do cenário: destaque e etiqueta ao passar o mouse ([ADR-0052](decisions/ADR-0052-objetos-do-cenario-e-equipe-andando.md)).
- Servidor, estante e café mostram dicas curtas (Deploy, regra das colunas, ritmo sustentável).
- Entre projetos, a equipe vai ao café, ao mural, à mesa do colega e ao servidor, com falas em balão.
- O menu ganha o servidor e a recepção.
## 2026-11-14 — Versão 2.0.0-beta.20: RH com XP, promoção e propostas pela equipe (ajustes, parte 2E)

- A campanha começa com três júniores: dois devs e um QA ([ADR-0051](decisions/ADR-0051-rh-xp-promocao-e-propostas-pela-equipe.md)).
- XP por etapa de cartão terminada e por projeto, com barra no RH. Com Tech Lead, júnior aprende mais rápido.
- Promover paga um bônus e sobe o salário. Demitir custa de 5 a 20 dias de salário, pela senioridade. Candidatos pedem salários diferentes, e sênior só aparece a partir do 3º contrato.
- Propostas pela equipe: o escopo cresce com a equipe, e o prazo e o valor saem de uma estimativa simulada da própria equipe.
## 2026-11-14 — Versão 2.0.0-beta.19: banco com finanças e empréstimos (ajustes, parte 2D)

- Banco vira central financeira: caixa, valor de mercado, folha, quanto a empresa deve, limite e os últimos projetos com receita, custo e lucro ([ADR-0050](decisions/ADR-0050-banco-financas-e-emprestimos.md)).
- Empréstimos parcelados (capital de giro, expansão, investimento), com parcela no fim de cada projeto e juros pela dificuldade; podem ser quitados.
- O limite de crédito vale para a dívida de emergência e os empréstimos juntos; o valor de mercado desconta os empréstimos.

## 2026-11-14 — Versão 2.0.0-beta.18: Dev, QA, Tech Lead e revisão do cliente (ajustes, parte 2C)

- Campanha com Code Review desde o 1º projeto; do 2º em diante o cliente revisa no Pronto e pode pedir ajuste; do 3º em diante, Deploy depois do Pronto até Em produção ([ADR-0049](decisions/ADR-0049-fluxo-dev-qa-cliente-e-tech-lead.md)).
- Revisão do cliente como decisão: ajuste vira cartão de retrabalho no Backlog, ou custa caro se for escondido ou recusado.
- Papéis Dev e QA no escritório e no RH. Tech Lead: sênior com 4 projetos vira Tech Lead (um por empresa) e rende 150% no Code Review.
- A Partida rápida, o tutorial e o golden master não mudam.

## 2026-11-14 — Versão 2.0.0-beta.17: ranking de reputação e de valor (ajustes, parte 2B)

- Ranking do escritório com duas abas: REPUTAÇÃO e VALOR de mercado (caixa − dívida + 500 × reputação) ([ADR-0048](decisions/ADR-0048-ranking-de-reputacao-e-valor.md)).
- Concorrentes novos com nomes que lembram gigantes de tecnologia; o topo cresce mais devagar.
- Topo do escritório e crachá do menu mostram as duas posições. Saves antigos recebem a lista nova.

## 2026-11-14 — Versão 2.0.0-beta.16: mural com valor e risco por proposta (ajustes, parte 2A)

- A previsão por simulação aparece só no Fácil; no Normal em diante o jogador estima.
- Valor da proposta sai da folha da equipe: a segura paga pouco acima dos salários, a ambiciosa paga mais ([ADR-0047](decisions/ADR-0047-mural-valor-e-risco-por-proposta.md)).
- Risco por proposta: a segura corre metade dos riscos, a ambiciosa 60% a mais; o cartão mostra RISCO BAIXO, MÉDIO ou ALTO.
- Cartão do mural em blocos: valor, sinal e multa, salários do prazo e lucro se entregar.
- Plano das próximas partes em [plans/ajustes-parte-2.md](plans/ajustes-parte-2.md).

## 2026-11-14 — Versão 2.0.0-beta.15: textos revisados (ajustes, parte 1)

- Menu no padrão de jogos: CONTINUAR (com o nome da empresa) quando há jogo salvo, JOGAR quando não há, NOVO JOGO e CARREGAR. O botão principal ganhou espaçamento certo e o SAIR do Windows virou botão como os outros.
- Textos do menu, do novo jogo, dos jogos salvos, do escritório, do mural, do banco, do RH, da daily, do briefing, dos créditos e das opções reescritos com a skill humanizer e o novo [guia de textos](design/guia-de-textos.md).
- Plural certo no lugar de "empresa(s)" e "cartão(ões)" (`Texts.Plural`). Os créditos e a política de privacidade falam do dev solo.
- As mensagens das regras do quadro e das dicas ficaram como estavam, porque entram no golden master.

## 2026-11-14 — Versão 2.0.0-beta.14: Kanban Dev Studio e tela inicial nova (ajustes, parte 1)

- O jogo passa a se chamar Kanban Dev Studio: menu, barra do quadro, opções, créditos, página do navegador e janela do Windows; executável `KanbanDevStudio.exe`.
- Saves do Windows migram sozinhos da pasta antiga (`Equipe Kanban Factory/Kanban Factory`) para a nova (`aleessandrohr/Kanban Dev Studio`); a antiga fica como cópia.
- Tela inicial como canto do estúdio em 2D: parede e chão com rodapé, título com sombra dura e DEV STUDIO em amarelo, botões com sombra, crachá da empresa com caixa, reputação, ranking e entregas, quadro Kanban e planta no chão, equipe nas mesas e alguém passando.

## 2026-11-13 — Versão 2.0.0-beta.13: o jogo é a campanha (ajustes, parte 1)

- Menu novo: JOGAR continua o último save ou funda a empresa; NOVA CAMPANHA, CARREGAR, CRÉDITOS, OPÇÕES. À direita, o resumo do último save com a equipe.
- Fundar empresa com nome e dificuldade; um save por empresa (listar, abrir, apagar); o save único antigo migra sozinho.
- Saíram do menu: Partida rápida, modo clássico, semente, Tutorial, Como jogar e Histórico. Tutorial e Partida rápida da validação abrem com `?tutorial` e `?validacao`.
- Créditos com o dev (boneco de óculos e link para aleessandrohr.dev.br).
- Som: as cenas não tinham AudioListener; o serviço de áudio cria o seu.

## 2026-11-13 — Versão 2.0.0-beta.12: instrumentos da validação (Fase 12 da reformulação)

- Protocolo da sessão, teste de Kanban (pré/pós, 10 questões com gabarito) e termo de consentimento em `docs/product/validacao/`.
- `Tools/Validation`: resume os JSON das partidas e as respostas (GameES por rodada, pré × pós com ganho normalizado, itens do MEEGA+ para o script oficial). Exemplo com dados fictícios marcados.
- O JSON da partida grava o modo (`mode`). Formulário v2 e paper v2 na pasta da faculdade, sem resultados: só com os dados das rodadas.

## 2026-11-13 — Versão 2.0.0-beta.11: opções, privacidade e escritório com vida (Fase 11 da reformulação)

- Número de versão no menu, nas opções e nos créditos; o JSON da partida grava `game_version`.
- Menu OPÇÕES: volume, velocidade do texto do diálogo, reduzir movimento, pular a daily e tela cheia (Windows).
- Política de privacidade no jogo e em `docs/product/politica-de-privacidade.md`; botão Apagar meus dados com confirmação.
- Textos do menu, das opções, da privacidade, dos créditos e do escritório em `Resources/Text/pt-BR.txt`, com teste de cobertura das chaves.
- Poses novas: cansado, usando IA e andando. Escritório com canto do café (máquina, planta, estante) e pessoas indo tomar café entre projetos; equipe de pé na daily.
- Testes: `TextTableTests`, `OptionsTests`, fumaça das opções no menu. Golden master 33/33.

## 2026-11-12 — IA, Code Review, Deploy e projetos finais (Fase 10 da reformulação)

- IA por pessoa na daily (botão IA): rende mais e paga licença; código feito com IA sem Code Review volta como bug com mais frequência; a tela final separa os bugs vindos de IA.
- Colunas novas com área própria: Code Review (Desenvolvimento) e Deploy (Testes); cartões com uma célula por etapa (DEV, REV, TST, DPL).
- Campanha na curva: Portal do aluno com Code Review depois de 2 contratos, App de matrícula com Code Review e Deploy depois de 4; licenças de IA chegam junto.
- Pesadelo da campanha com o caixa da Partida rápida (R$ 16.000) e metade dos contratempos. `Tools/Simulator -- diag` mostra o que pesou numa partida.
- `ProjectTemplates`, `GameState.Ai`, `TeamState.IsHome/AiBugModifier`. Testes: `AiTests`. Golden master 33/33.

## 2026-11-12 — Tutorial com mentor e semente de validação (Fase 9 da reformulação)

- Menu com TUTORIAL, PARTIDA RÁPIDA e CAMPANHA; no primeiro acesso o Tutorial fica em destaque. Botão SEMENTE na Partida rápida (2026 para a validação; `?semente=N`).
- Tutorial com o mentor Téo: 3 lições (fluxo, limite de WIP, equipe e gargalo); cada passo espera a ação pedida e o progresso fica salvo.
- `DialogueBox` estilo RPG (retrato, nome, texto letra a letra); eventos mostram quem traz o problema.
- `TutorialContent`, `TutorialRun`, `TutorialStore`, `EventDef.speaker`. Testes: `TutorialTests` e `TutorialSmokeTests`. Golden master 33/33.

## 2026-11-12 — Campanha: banco, falência, ranking e RH (Fase 8 da reformulação)

- Nova campanha com dificuldade fixa (caixa, juros, salários, previsão no mural); riscos do quadro pela dificuldade; propostas com escopo próprio e valor pela reputação.
- Banco: limite pela reputação, juros por dia no quadro, empréstimo de emergência quando o caixa zera, pegar e pagar na mesa do banco, metade do lucro abate a dívida.
- Falência definitiva com resumo; ranking de mercado com 5 concorrentes fictícios; RH para contratar, demitir e promover; a equipe da empresa vai para o quadro.
- `CampaignRules`, `CreditLine`, `GameState.Credit`, `Ranking`, `Hiring`, `OfficePanels`; save da empresa na versão 3. Testes: `CampaignTests` e fumaça do escritório com banco e RH. Partida rápida e modo clássico sem mudança (golden 33/33).

## 2026-11-12 — Ritmo sustentável e daily (Fase 7 da reformulação)

- Stamina por pessoa, hora extra e descanso; moral da equipe ligada à qualidade do fluxo; salários como custo do dia (R$ 80/100/140 por nível, R$ 500 a equipe inicial).
- Daily no começo de cada dia com equipe: o quadro da direita para a esquerda, alertas por pessoa e as escolhas do dia; botão de pular.
- Topo do quadro com MORAL e CUSTO/DIA; barra de stamina sob cada boneco; estados CANSADO, EXAUSTO, DESCANSO, FALTOU e HORA EXTRA.
- Escritório: a verba do quadro é o caixa da empresa (R$ 10.000 + sinal); acerto e último contrato mostram receita, custo e lucro; mural mostra custo e lucro previstos. Save da empresa passa para a versão 2.
- `GameState.Wellbeing`, `MoraleDeltas`, `DailyBrief`, `DailyOverlay`. Testes: `WellbeingTests` e `DailySmokeTests`. Modo clássico idêntico (25/25); 6 das 8 partidas de referência com equipe mudaram com a stamina e foram regravadas de propósito.

## 2026-11-12 — Escritório como hub da campanha (Fase 6.5 da reformulação)

- Cena `03_Office` (menu → ESCRITÓRIO, ou `?escritorio`): parede com mural de propostas, quadro do último contrato, placa do que vem e porta da sala do projeto; chão com as 5 pessoas nas mesas de Desenvolvimento e Testes; caixa da empresa no topo.
- Mural com 3 propostas (segura, no tamanho, ambiciosa) com valor, sinal, multa, prazo, risco e previsão da equipe por simulação. Contrato com sinal de 30%, pagamento pelos cartões entregues e multa de 30% se não concluir; o fim do quadro volta ao escritório com o acerto. Empresa salva sozinha (`CompanyStore`).
- `Company`, `Contract`, `OfficeContent`, `Forecast` no núcleo puro; `OfficeScreen` e `OffersPanel` na UI; `Tools/Simulator -- forecast` para balancear propostas.
- Testes: `OfficeTests` (12) e `OfficeSmokeTests`. Modo clássico e modo com equipe sem mudança (golden master 33/33).

## 2026-11-12 — Equipe de verdade (Fase 6 da reformulação)

- Modo com equipe na Partida rápida (`MODO: COM EQUIPE` no menu ou `?equipe`): 5 pessoas com senioridade e especialidade; cartão em trabalho só anda com alguém nele; trabalho em pontos (pleno = 10 por dia).
- Realocação clicando na pessoa e depois no cartão; fora da especialidade rende 60%; par no mesmo cartão; troca de contexto custa meio dia; complexidade dos cartões e risco de bug por quem desenvolveu.
- `TeamState`, `GameState.Team`, `TeamContent`, `ColumnView.Team`, `BoardView.Team`; `AutoPlayer` atribui pessoas; dica de equipe no `HintAdvisor`.
- Testes: `TeamTests` (14) e 8 partidas de referência `equipe_*`; o modo clássico segue idêntico ao golden master. EditMode 147/147, PlayMode 2/2.
## 2026-11-12 — Save, histórico, conquistas e créditos (Fase 5 da reformulação)

- `IStorage` com `WebStorage` (localStorage pelo `.jslib`), `FileStorage` e `MemoryStorage`; registros JSON no navegador guardados (20 mais recentes).
- Histórico de partidas, evolução por conceito e 11 conquistas (`History`, `Achievements`), salvos pelo `ProgressStore`; a tela final anuncia a conquista nova. A demonstração automática não entra no histórico.
- Menu com HISTÓRICO e CRÉDITOS em painéis grandes; `MenuScreen` refeito em métodos curtos.
- Testes: `HistoryTests`, `StorageTests`, `CreditsTests` e o primeiro PlayMode (`MenuSmokeTests`). EditMode 125/125, PlayMode 1/1, golden master 25/25.
## 2026-11-12 — Refatoração do modo clássico (Fase 3 da reformulação)

- Golden master: 25 partidas com semente fixa precisam reproduzir o JSON gravado (`GoldenMasterTests`, `Tools/Simulator`).
- `GameState` dividido por assunto (`partial class`); `GameResults.cs`, `Concepts.cs`, `Difficulties.cs`, `Overlay.cs`, `BriefingOverlay.cs`, `ResultOverlay.cs`, `PressFeedback.cs`.
- Formatação do `.editorconfig` aplicada. Nenhuma regra mudou: golden master 25/25 e EditMode 106/106.
## 2026-11-12 — Modelo de domínio e avaliação das ideias (Fase 2 da reformulação)

- `architecture/domain-model.md`: diagrama de classes (Mermaid), máquinas de estado da partida e da campanha, ordem de resolução do dia com equipe, onde cada parte mora e testes previstos.
- ADR-0030 a ADR-0042 (status Proposto): dev como entidade, realocação, senioridade, stamina, moral, salário, daily, IA, diálogo, escritório, storage, histórico e créditos.
- Modo clássico preservado: fase sem equipe mantém a regra atual e o golden master.
## 2026-11-12 — Padrões de código, de jogo e de arte (Fase 1 da reformulação)

- `standards/`: estrutura e ordem do código C#, nomes, pastas e assemblies, regras de qualidade, formatação.
- `.editorconfig` calibrado com o código atual; `dotnet format whitespace Assets/_Project --folder` aponta 41 ajustes pequenos em 10 arquivos, que ficam para o commit `style` da Fase 3.
- `design/`: padrões de projeto adotados, GDD curto (MDA, core loop, curva de conceitos) e character bible com o mentor.
- `development/`: sprints, definição de pronto, git e Conventional Commits; `operations/troubleshooting.md`.
## 2026-11-12 — Documentação reorganizada (Fase 0 da reformulação)

- `docs/` no molde do portfólio: README, roadmap e pastas `product/`, `architecture/`, `design/`, `development/`, `operations/`, `decisions/`, `plans/`.
- Decisões KF-001 a KF-019 viraram ADR-0002 a ADR-0020; decisões da reformulação em ADR-0021 a ADR-0029.
- Requisitos, uso de IA, status e publicação migrados da pasta da faculdade; lá ficaram avisos com o novo local.
- `CLAUDE.md` reduzido a índice por tarefa; plano em `docs/plans/reformulacao.md`.

## 2026-11-07 — Equipe em pixel art

- `Crew`: 5 pessoas desenhadas em código (16x20 px, contorno grafite), 5 poses com 2 quadros de animação cada.
- `WorkerView` na base das colunas de trabalho: uma pessoa por vaga de WIP, com nome e estado (código do cartão, PRONTO, TRAVOU, LIVRE, FALTOU, SEM AMBIENTE, FÉRIAS). O cartão mostra o rosto de quem está com ele.
- Menu com a equipe abaixo da ficha da fase. Fim do dia anima a equipe.

## 2026-10-30 — Atraso de etapa e bug depois da entrega

- `RiskDef` por dificuldade: atraso no último dia da etapa e bug `BG-nn` no topo do Backlog após a entrega. Fácil 10/10/1, Normal 20/20/2, Difícil 25/25/3, Pesadelo 35/40/4.
- Conserto de `BG-nn` não vale pontos de entrega e não gera outro bug. Dia com atraso pode continuar organizado.
- Pesadelo: 22 dias, R$ 16.000, contratempo em 35% dos sorteios, 3 estrelas em 3.800 pontos.
- Cartão com status ATRASOU, aviso de bug na entrega, risco no menu, no briefing e no como jogar, ATRASOS e BUGS na tela final. JSON `session-v5`.
- `RiskTests` (14 testes).

## 2026-10-30 — Erro de cache no site publicado
Realizado:
- `nameFilesAsHashes = true`: cada build tem nomes próprios em `Build/`.
- Template: em falha de início, mensagem curta e botão LIMPAR CACHE E RECARREGAR; também cobre arquivo não encontrado.

Conferido:
- As 5 posições do erro relatado caem no `.wasm` do commit `8e83e04`, não no atual; os arquivos publicados eram idênticos ao build local.
- Erro reproduzido localmente com `.wasm` e framework antigos e `.data` novo.
- Com a mesma mistura no template novo, aparece o botão; restaurado o arquivo certo, o botão limpa o cache e o jogo abre.
- Build corrigido em servidor local: menu, briefing e `?pesadelo&autoplay` até a tela final, sem erro no console.

Limites:
- O site publicado ainda tem o build anterior; o teste no GitHub Pages depende de publicar o novo zip.
- Build Windows não refeito: esta mudança só afeta o WebGL.
## 2026-10-30 — Modo Pesadelo e quadro responsivo
Realizado:
- Cartões: largura acompanha a coluna; linha DEV/TST em células proporcionais e sempre visível; título com altura reservada; status no topo; `Card.TotalWork` conta os dias extras (a conta de blocos errava depois de eventos); acima de 5 dias o progresso vira número.
- Colunas com `ScrollRect` e barra; a pilha comprimida saiu. Janela redimensionada reajusta cartões; faixa de métricas proporcional; botões de evento encolhem em janelas estreitas.
- `NightmareContent`: Pesadelo com 18 dias, R$ 12.500, 9 eventos novos (4 obrigatórios), contratempos sorteados, cartões críticos com prazo que bloqueiam Desenvolvimento, estrelas em 2.600 e 4.300. Semente por partida.
- Aviso de contratempo acima da barra inferior; carimbo OBRIGATÓRIO; coluna PARADA; `?pesadelo`/`-pesadelo`; JSON `session-v4` (`seed`, `setbacks`, `Setback`).
- 14 testes novos (`NightmareTests`), 66 no total.

Conferido:
- Simulação com 4.000 sementes (ver KF-015 da atividade): sem erros, 7,0% com 3 estrelas; 5 erros, 1,5%.
- 66/66 no Test Runner da Unity (batchmode).
- WebGL em 800x600: roda do mouse rola o Backlog; arrasto com a coluna rolada pega o cartão certo; redimensionar para 1100x560 reajusta o quadro; `?pesadelo&autoplay` até a tela final sem erro no console.
- Windows 1920x1080 e 1280x900 com `-autoplay -autoshot`: capturas revisadas.

Limites:
- Nenhuma pessoa jogou o Pesadelo até o fim. Os percentuais vêm do jogador automático.
- O arrasto no WebGL foi testado com eventos sintéticos; rolagem por toque não foi testada.
## 2026-10-30 — Dificuldades
Realizado:
- `Difficulty`, `DifficultyDef` e `Difficulties` em `Definitions.cs`: Fácil (26 dias, R$ 17.000), Normal (valores-base) e Difícil (14 dias, R$ 8.500), em `PhaseDefinition.easy/hard`.
- `ScoringDef.bonusDeadlineDay` (20) e `earlyDeliveryDay` (12): bônus por dia sobrando e medalha Entrega antecipada não dependem mais do prazo, então a mesma partida vale o mesmo nas três dificuldades.
- Seletor no menu, com a ficha da fase atualizando dias e orçamento; `GameSession.SelectedDifficulty` sobrevive à troca de cena; `-facil`/`-dificil` e `?facil`/`?dificil`.
- Dificuldade no briefing, na tela final e no JSON (`session-v3`, campo `difficulty`).
- 10 testes novos (`DifficultyTests`), 52 no total.

Conferido:
- Simulação .NET de 8 estilos de jogo nas 3 dificuldades (ver KF-014 da atividade).
- 52/52 testes no Test Runner da Unity (batchmode).
- Windows 1920x1080 com `-autoplay -autoshot`: Difícil e Fácil terminam com tudo entregue, com a mesma pontuação.
- WebGL (janela 800x692): o usuário escolheu Difícil no menu com mouse real e o jogo abriu com 14 dias e R$ 8.500; arrastar para A Fazer funcionou.

Limites:
- Fácil no navegador e tela final do WebGL nesta versão não foram conferidos.
- Em janelas estreitas (800x692), o texto de ajuda da faixa de métricas encosta na VAZÃO.
- Valores de dificuldade vêm de simulação; ajustar depois de pessoas jogarem.
## 2026-10-29 — Recompensas por organizar bem o quadro
Realizado:
- `Gameplay/Rewards.cs`: ritmo (a cada 3 movimentos certos seguidos, +5 por movimento, até +10; erro zera), dia organizado (+20: sem erro, equipe trabalhando e nenhum cartão pronto esquecido; esperar por coluna cheia não conta como esquecido) e 6 medalhas, só para quem entrega tudo (Fluxo limpo, Ciclo na meta, Decisões certas, Ritmo de ouro, Quadro organizado, Entrega antecipada).
- Estrelas em 1.900 e 2.900 pontos; a 3ª exige todos os cartões entregues.
- HUD: "RITMO n" ao lado da pontuação (amarelo quando dá bônus). Barra inferior: bônus de ritmo no acerto; "DIA ORGANIZADO +20" ou o motivo de o dia não contar.
- Briefing com a regra "BÔNUS". Tela final com linha de bônus (organização, ritmo máximo, dias organizados) e as 6 medalhas, as não conquistadas bloqueadas com o critério.
- Painéis sobrepostos encolhem para caber em janelas baixas.
- JSON `session-v2`: `best_streak`, `organized_days`, `days_played`, `medal_bonus`, `medals` e entradas `Reward` no log.
- 13 testes novos (`RewardsTests`); `Delivery_RecordsCycleTime_AndBonus` passou a contar o bônus de ritmo.
- `Tools/serve-webgl.ps1` corrigido (o `param` estava colado no comentário e o script não iniciava).

Conferido:
- Simulação .NET do núcleo com 12 estilos de jogo (ver DECISIONS KF-013 da atividade).
- 42/42 testes (runner .NET e Test Runner da Unity em batchmode).
- WebGL no navegador interno (1024x768): ritmo no HUD e na barra, tela final com 5/6 medalhas no `?autoplay` (que erra de propósito uma vez), 3.215 pts, 3 estrelas; JSON baixado com `session-v2` e 14 entradas `Reward`.
- Windows 1920x1080 com `-autoplay -autoshot`: fim com todos entregues; o texto das medalhas foi encurtado depois de ver a captura.

Limites:
- Valores dos bônus e das estrelas são de simulação; ajustar depois da validação com pessoas.
## 2026-10-28 — WebGL como alvo principal
Realizado:
- Build WebGL (`ProjectSetup.BuildWebGL` / `SetupAndBuildWebGL`, saída em `Builds/WebGL`): Gzip com descompressão no navegador, cache de dados, exceções só explícitas, tela padrão 1600x900.
- Template próprio `Assets/WebGLTemplates/KanbanFactory`: canvas na janela inteira, carregamento com a identidade do jogo (barra zebrada amarela), aviso para celular.
- `KanbanFactoryWeb.jslib` (`KF_DownloadText`) e botão **BAIXAR REGISTRO (JSON)** na tela final; `SessionExporter` só grava arquivo fora do navegador.
- `?autoplay` na URL (`GameSession.HasArg` lê `Application.absoluteURL`); botão "Sair" oculto no navegador.
- Fontes pequenas dos cartões e da barra inferior aumentadas para janelas menores que 1920x1080.
- `Tools/serve-webgl.ps1`: servidor local em PowerShell para testar sem Python/Node.

Conferido:
- Build WebGL gerado: 13 MB (zip 13,3 MB), 0 erros.
- Test Runner (EditMode) após as mudanças: 29/29.
- No navegador interno do Claude (Chromium, janela 1024x768): menu, briefing e quadro carregam sem erro no console; clique nos botões; arrasto válido (Backlog → A Fazer) aceito e inválido (Backlog → Testes) recusado com "ERRO · FLUXO PUXADO · ETAPA PULADA" e −25 pts/−R$ 200; `?autoplay` termina com 10/10 entregues, 2.240 pontos, 3 estrelas; o botão de download gera `kanban-factory_<sessão>.json` (11 KB, schema `session-v1`).

Limites:
- O teste no navegador usou eventos de mouse sintéticos; o arrasto instantâneo da ferramenta (tudo num quadro) pega a posição errada, o arrasto quadro a quadro funciona. Falta alguém jogar com mouse de verdade.
- Em janelas 4:3 o Backlog cheio (9 cartões) fica levemente empilhado (sobreposição de ~10 px, proposital).
- Não testado em Firefox, Safari nem celular.
## 2026-10-28 — Fase 1 (MVP)
Realizado:
- Git local iniciado (commit base do template 2D URP, Unity 6000.6.5f1).
- Núcleo em C# puro (`KanbanFactory.Gameplay`): `Board`, `Column`, `Card`, `RuleEngine` (ordem das colunas, etapa pulada, definição de pronto, WIP), `GameState` (Briefing → Jogando ⇄ Evento → Resultado, dia, orçamento, pontuação, estrelas), `FeedbackLog` (tally por conceito e JSON), `HintAdvisor`, `AutoPlayer`, conteúdo da Fase 1 (9 cartões + 1 urgente, 3 eventos).
- `PhaseConfig` (ScriptableObject), áudio sintetizado atrás de `IAudioService`, exportação do JSON da partida.
- UI em UGUI montada em código: menu, briefing, quadro com arrasto e encaixe, duplo clique, destaque verde/vermelho da coluna, HUD e faixa de métricas, barra de feedback e de evento, dica contada, tela final com estrelas, resultado por conceito e "Jogar de novo".
- `ProjectSetup` (menu "Kanban Factory") recria o asset da fase, as cenas `01_Menu`/`02_Game`, Build Settings e Player Settings, e gera o build Windows.
- 29 testes EditMode (`RuleEngineTests`, `GameStateTests`, `FeedbackLogTests`).
- `CLAUDE.md`, `docs/ONE_PAGER.md`, `docs/LICENSES.md`, licenças OFL em `docs/licenses/`.

Conferido:
- Compilação de todo o código contra as DLLs da Unity 6000.6.5f1 com `dotnet build` (0 erros).
- 29/29 testes passando num runner .NET com o `nunit.framework` da Unity.
- Test Runner da Unity (batchmode, EditMode): 29/29 passando.
- Build Windows x64 (Mono) gerado: `Builds/Windows/KanbanFactory.exe`, 101 MB.
- Build jogado do menu ao resultado com `-autoplay -dragtest -autoshot`: fim "todos entregues", 3 estrelas, JSON salvo; arrasto inválido (Backlog → Desenv.) recusado com erro e arrasto válido (Backlog → A Fazer) aceito. Os outros dois finais (prazo, orçamento) são cobertos por testes.
- Ajustes visuais após revisar as capturas: tooltip de cartão some quando o quadro muda, faixa de métricas com fundo, texto de WIP do briefing, linhas de conceito da tela final com % e contagem abaixo do nome.

Limites:
- O Editor do usuário estava aberto com o projeto; testes e build rodaram numa cópia do projeto (mesmos GUIDs). As cenas, o asset da fase e `ProjectSettings` gerados foram copiados de volta. Se o Editor sobrescrever `ProjectSettings` ao fechar, rode o menu **Kanban Factory → Configurar projeto**.
- Os 3 "erros" informados no resumo do build vêm de caminhos longos demais (MAX_PATH) na pasta da cópia, em `Library/PackageCache`, e não afetaram o player.
- Nenhuma pessoa jogou o build ainda (validação pendente).
