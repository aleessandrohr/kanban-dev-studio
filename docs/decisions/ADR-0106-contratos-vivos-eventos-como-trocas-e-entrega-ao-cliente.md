# ADR-0106: Contratos vivos — eventos como trocas, entrega ao cliente e um jogo mais livre

- **Status:** Aceito; etapa 1 na beta.78 (eventos como trocas e nota do cliente); etapa 2 na beta.79 (eventos reais, eventos bons e falas do quadro); etapa 3 na beta.80 (Téo só no começo e faixa que ensina); etapa 4 na beta.81 (fim do contrato como entrega e marcos da empresa); etapa 5 na beta.82 (escritório: ranking de valor, visão geral com detalhe, marcos e Projetos); etapa 6 na beta.83 (efeitos de recompensa); e etapa 7 na beta.84 (áudio por contexto e validação final). Concluída.
- **Data:** 2026-11-28
- **Origem:** usuário, em conversa depois da beta.76. Quer um jogo menos punitivo e mais livre, que continue ensinando Kanban:
  - os eventos são sempre punitivos, têm resposta "certa" quando no mundo real não existe uma, e há poucos casos reais que mexem no quadro ou no prazo;
  - o fim do contrato parece fim de nível, e talvez as medalhas não façam sentido;
  - faltam efeitos visuais, recompensa, sons e trilha;
  - quer eventos ligados às tarefas, como um dev reclamar que o cartão dele espera outro há muito tempo;
  - a faixa de feedback no canto inferior esquerdo continua paginada, uma mensagem após cada ação, mas com mensagens melhores e mais educativas;
  - o Téo aparece só no começo, de forma breve, explicando o jogo e as mecânicas iniciais;
  - não existe "estilo de empresa": a liberdade é a estratégia do jogador em cada contrato, diante dos eventos;
  - no escritório (pedido seguinte, no mesmo dia): ranking de mercado com visual melhor, em reputação e, no mesmo formato, em valor da empresa ligado ao caixa de hoje; marcos na visão geral; visão geral só com números e um diálogo de detalhe ao clicar, com os marcos em quadradinhos como os de buff e debuff do perfil, sem abas; sem o diálogo Evolução; Projetos com informações e espaçamento melhores, de acordo com o novo fim de contrato.
- **Substitui em parte:** [ADR-0088](ADR-0088-aceite-acerto-e-reputacao.md) (decisão de evento como erro evitável; estrelas como nota da jogada), [ADR-0094](ADR-0094-mentor-e-ritmo-dos-eventos.md) (o mentor na campanha), a ficha com medalhas da [ADR-0102](ADR-0102-menos-e-mais-sem-banco-sem-moral.md), [ADR-0105](ADR-0105-evolucao-de-caixa-e-reputacao.md) (aba Caixa do ranking e diálogo Evolução)
- **Relacionado a:** [proposta educativa](../product/proposta-educativa.md), [ADR-0028](ADR-0028-modos-tutorial-campanha-e-avulso.md) (modo Avulso), [ADR-0063](ADR-0063-avisos-no-canto-hora-extra-automatica-e-moral-por-pessoa.md), [ADR-0103](ADR-0103-progressao-pelo-porte-e-leitura-da-campanha.md), [plano](../plans/ajustes-parte-8.md)

## Contexto
Na campanha, cada opção de evento é marcada como `OutcomeKind.Correct`, `Partial` ou `Wrong`. A errada conta como erro evitável (ADR-0088) e tira estrela, e as estrelas viram reputação: o evento funciona como prova com gabarito. Auditoria, homologação fora do ar e falha de segurança são `forced` (só escolher o menor dano). Fora do modo Pesadelo, a campanha usa só três eventos (`ev-defeito-critico`, `ev-gerente-wip`, `ev-pedido-urgente`), a revisão do cliente e os contratempos sorteados. Os efeitos possíveis (`EventEffect`) se limitam a somar trabalho, injetar cartão e reduzir WIP.

A tela de resultado é um fim de fase: "Resultado da fase", pontuação, estrelas, medalhas, nota por conceito e "Jogar de novo".

A proposta educativa (Q1 a Q8 do GameES, paper SBC, MEEGA+ e pré/pós-teste) pede que o jogo ensine Kanban pelas regras e pelo erro explicado (Q1, Q3, Q6). Nada disso exige gabarito nos eventos nem cara de fase no fim do contrato. As notas de pesquisa do projeto lembram que motivação sem desafio não basta para aprender, mas que o desafio precisa ser explicado.

## Decisão

### Visão geral em 2026-11-29

O fluxo da beta.82, com cliques independentes por indicador, deu lugar a uma única janela de Visão geral. A primeira composição incluía uma faixa de indicadores e uma lista rolável de detalhes.

Na revisão atual, a parede mostra quatro números com rótulos. O diálogo distribui caixa, custos, entregas com reputação e planejamento em uma grade fixa. Os marcos ficam na janela **Progresso da empresa**, ao lado de Portes, e a comemoração usa esse atalho.

### Revisão de 2026-11-29

A pedido do usuário, o painel Fluxo, o resumo de pessoas ao passar o mouse e as dicas foram retirados do Kanban. Nas decisões, a janela apresenta a situação e as ações disponíveis. A consequência fica na faixa do canto inferior esquerdo após a escolha, em texto corrido. Esta revisão substitui a antecipação dos custos na seção 1 e as dicas no quadro da seção 5.

Contratos novos oferecem três alternativas por evento. Casos como fila cheia em Testes, demonstração antecipada e dependência de fornecedor usam o estado do quadro ou do contrato para aparecer. A versão do catálogo fica registrada no contrato aceito, para que os diários anteriores ainda reconstruam os mesmos eventos e índices de opção.

### 1. Eventos como trocas
- Na campanha, nenhuma opção é "a errada". Cada uma custa algo diferente: prazo, dinheiro, satisfação do cliente, energia da equipe ou risco de bug. O detalhe da opção (ADR-0063) mostra o custo antes da escolha.
- A escolha de evento deixa de contar como erro evitável e deixa de tirar estrela. O erro evitável fica só para jogadas no quadro (movimento inválido, cartão puxado antes da dependência).
- Uma escolha contrária ao Kanban, como trabalhar fora do quadro, cobra pela consequência no jogo (retrabalho que aparece depois, cartão escondido que atrasa), não por nota.
- Eventos `forced` sem saída boa saem da campanha. Todo evento oferece pelo menos uma opção que o jogador pode preparar antes (uma melhoria, folga no prazo, WIP baixo). As melhorias reduzem a chance dos eventos ligados a elas (por exemplo, CI/CD reduz a homologação fora do ar).
- Também há eventos bons ou neutros: aditivo pago de escopo, indicação de cliente, pagamento adiantado, um dev que propõe uma melhoria.
- O modo Avulso e o tutorial mantêm a classificação certo, parcial e errado, que a validação do paper usa.

### 2. Eventos que nascem do quadro
O quadro gera eventos a partir do próprio fluxo, na voz de quem é afetado:
- um cartão espera uma dependência há dias e o dev responsável reclama;
- um cartão envelhece além do tempo de ciclo esperado e o cliente pergunta por ele;
- Testes acumula enquanto Dev fica livre (ou o contrário) e alguém da área sobrecarregada desabafa;
- muito trabalho em andamento ao mesmo tempo e a equipe reclama da troca de contexto;
- uma pessoa fica sem cartão e pede trabalho.

Alguns são só avisos na faixa de feedback; outros oferecem escolha (priorizar a dependência, colocar a pessoa em par, deixar como está). Cada um tem um intervalo mínimo para não virar ruído. Os eventos com escolha crescem com o porte: de 1 a 2 por contrato na Startup até 1 a cada 3 semanas na Multinacional; avisos sem escolha ficam fora desse limite.

### 3. Casos reais que mexem no quadro e no prazo
Entram eventos externos comuns em projetos de software: o cliente atrasa uma aprovação ou um insumo (bloqueio externo), uma API de terceiro muda (retrabalho), o cliente muda a prioridade, um bug do projeto anterior chega pela garantia, um requisito legal novo traz um cartão com data fixa, o cliente propõe cortar escopo para manter o prazo, um feriado encurta a semana, a revisão encontra dívida técnica. `EventEffect` ganha os efeitos necessários (bloquear um cartão por alguns dias, mudar o prazo, mudar o valor, tirar cartões do escopo, reduzir a capacidade da semana).

### 4. A faixa de feedback
A faixa do canto inferior esquerdo continua paginada, com uma mensagem após cada ação. Cada mensagem diz o que aconteceu, por quê e, em uma linha, o que isso significa no Kanban. Quando algo dá errado, diz como resolver. As reclamações da seção 2 aparecem nela, na voz de quem reclama.

### 5. O Téo só no começo
O Téo apresenta o jogo e as mecânicas iniciais no começo da campanha, de forma breve. Os tópicos que hoje ele traz no meio da campanha (primeira dependência, proposta acima da equipe, financeiro, melhoria por nível) passam para a faixa de feedback e para os eventos. Ele não aparece no fim do contrato.

### 6. O fim do contrato é uma entrega
A tela de resultado da campanha tem três partes:
1. **Entrega:** o cliente comenta prazo, qualidade (bugs entregues), comunicação (como a empresa lidou com os eventos) e valor entregue, e dá de 1 a 5 estrelas. A nota do cliente gera a reputação.
2. **Acerto:** valor, multa, lucro e caixa antes e depois.
3. **Retrospectiva:** um resumo objetivo do fluxo — onde travou, tempo de ciclo, WIP, o que aconteceu nos eventos e quem da equipe cresceu ou cansou. Sem mentor e sem nota de certo ou errado.

A pontuação em pontos fica só por dentro. As medalhas por contrato saem da campanha e viram marcos da empresa no escritório, conquistados ao longo da campanha (por exemplo, "primeiro projeto sem bug", "10 entregas no prazo"). Erros no quadro não pesam na nota do cliente: custam o que já custam no quadro e aparecem explicados na retrospectiva. "Jogar de novo" sai da campanha. O modo Avulso continua igual.

### 7. Liberdade é estratégia no contrato
Não existe estilo de empresa. O jogador decide como conduzir cada contrato: como reage aos eventos, o que prioriza, se negocia prazo ou escopo, como distribui a equipe. O cliente avalia o resultado, e jogar bem o Kanban faz qualquer estratégia render mais.

### 8. Efeitos visuais e recompensa
Celebrar o que termina, não o que começa. Cartão em Pronto ou Deploy ganha um destaque, os pontos sobem e uma moeda vai para o caixa. Projeto entregue ganha confete e as estrelas do cliente aparecem uma a uma. Promoção e subida de nível têm brilho. Bug e bloqueio pulsam no cartão, sem castigar. A coluna lotada "esquenta". Caixa e reputação contam até o novo valor. Tudo com o tween próprio do projeto (ADR-0005) e cores do `Theme`.

### 9. Áudio por contexto
A música sintetizada (`Music.cs`) ganha uma faixa por contexto: escritório calmo, quadro com intensidade que sobe com o prazo apertado e o WIP alto e alivia quando o fluxo anda, entrega com comemoração. Os sons (`AudioService`) ganham cartão solto, cartão concluído, moeda, bug, estrela, subida de nível e aviso de evento. Continua sem arquivos de áudio de terceiros.

### 10. Escritório: ranking, visão geral e projetos
- **Ranking de mercado** com duas abas no mesmo formato de lista com os rivais: **Reputação** e **Valor**. O valor da empresa passa a ser o caixa de hoje (sai a parcela de R$ 1.250 por ponto de reputação); os rivais ganham um valor fictício coerente com o porte, que evolui a cada contrato. A aba Caixa só com o saldo próprio sai. Visual revisto: destaque da própria empresa, posição, variação desde o último contrato e espaçamento pela escala da [identidade visual](../design/visual-identity.md#espaçamento-da-interface).
- **Visão geral** só com números nos cards. Clicar num card abre um diálogo com os detalhes daquele número (por exemplo, caixa: folha, último acerto e, com o ERP, o planejamento que hoje fica na Evolução).
- **Marcos da empresa** na visão geral, em quadradinhos no formato dos modificadores do perfil (ícone, conquistado ou bloqueado, detalhe ao passar o mouse ou focar), sem abas.
- **O diálogo Evolução sai.** O histórico de caixa e reputação por projeto continua disponível na ficha de cada projeto em Projetos.
- **Projetos** reorganizado para o novo fim de contrato: nota e comentários do cliente, acerto e retrospectiva, com espaçamento pela mesma escala.

## Conceito de Kanban
- **Gerenciar o fluxo e limitar o WIP:** os eventos do quadro mostram gargalo, troca de contexto e excesso de trabalho começado; a coluna lotada aquece; a trilha reage ao WIP.
- **Gerenciar impedimentos:** a reclamação do dev bloqueado e os bloqueios externos.
- **Métricas (idade do item, tempo de ciclo):** o cliente pergunta pelo cartão envelhecido; a retrospectiva mostra o tempo de ciclo.
- **Classes de serviço:** garantia e requisito legal com data fixa.
- **Ciclos de feedback:** a entrega é a revisão com o cliente e a retrospectiva fecha o ciclo do contrato.
- **Qualidade embutida:** dívida técnica e API que muda cobram retrabalho.
- **"Pare de começar, comece a terminar":** a recompensa visual só vem quando o cartão termina.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Eventos como trocas, entrega ao cliente e feedback paginado melhor (escolhida) | Menos punitivo, mais livre, continua ensinando pela consequência; mantém o Avulso comparável para o paper | Muita mudança de conteúdo e de tela; precisa recalibrar a reputação |
| Manter o gabarito e só reduzir as penalidades | Pouca mudança | O evento continua sendo prova; o jogador procura a resposta em vez de decidir |
| Feed rolante de acontecimentos no lugar da faixa paginada | Mais vida na tela | O usuário prefere a faixa paginada ligada a cada ação |
| Retrospectiva com o Téo | Voz conhecida | O usuário quer o Téo só no começo |
| Estilo de empresa (rápida, cuidadosa, parceira) | Identidade | Não é o que o usuário pediu; a liberdade é a estratégia no contrato |

## Consequências
- **Positivas:** o jogador decide em vez de adivinhar; o quadro gera as situações de ensino; o fim do contrato conversa com o mundo real; o jogo fica mais vivo.
- **Negativas e custos:**
  - mudam o cálculo das estrelas e da reputação (simulador e golden master da campanha precisam ser conferidos; o modo Avulso não muda);
  - muitos textos novos (eventos, falas de reclamação, comentários do cliente, retrospectiva);
  - a proposta educativa precisa registrar a mudança do Q2 (motivação passa a vir do cliente, da reputação e do crescimento) e do Q6 (retrospectiva);
  - o JSON de evidências do Avulso não pode mudar.
- **Testes:** EditMode para cada evento novo e cada efeito novo; evento de campanha não gera erro evitável; nota do cliente a partir de prazo, bugs, comunicação e valor; eventos do quadro com intervalo mínimo; Avulso igual (golden master clássico intacto). PlayMode para a tela de entrega e para a faixa de feedback.
- **Ações:** [plano em etapas](../plans/ajustes-parte-8.md), com uma beta por etapa; atualizar a proposta educativa, o README das ADRs, o CHANGELOG e o plano de polimento ao implementar.

## Complemento de 29/11/2026 — retrospectiva e regras da proposta

A retrospectiva dos novos acertos registra semanas sem erro, semanas em que uma dependência impediu o fechamento e transições represadas pelo limite de WIP ao encerrar a semana. Uma mesma coluna precisa ter represamento em pelo menos duas semanas para ser apontada como gargalo. O histórico também guarda a fala do cliente e o texto da consequência de cada decisão.

A proposta congela a versão do balanceamento e da escala. A automação em novos contratos tem dois níveis permanentes. O nível I preenche apenas cartões livres, aptos e sem escolha manual na etapa. Retirar ou mover manualmente um responsável protege o cartão de origem até a próxima mudança de etapa. O nível II acrescenta férias de uma pessoa sem cartão e com energia abaixo de 40 se houver cobertura da mesma área. A decisão pode ser cancelada enquanto estiver agendada. Compras antigas de escala dão acesso ao nível I ao voltar ao escritório. Contratos ativos antigos continuam reproduzíveis pelo diário de ações.

## Revisão de 29/11/2026 — entrega única, retomada e métricas

Pedido explícito do jogador. A versão 2 das regras gera contratos de escopo aberto em um único quadro, sem entregas intermediárias. Contratos aceitos sob as versões anteriores são retomados com a mesma organização e continuam no próprio quadro ao aceitar uma etapa antiga. Sair leva ao menu principal. Jogar e Carregar escolhem a cena pelo contrato ativo da empresa. Sem contrato ativo, o escritório volta a ficar disponível.

As métricas de vazão, ciclo, WIP e dependências substituem a retrospectiva na entrega e no histórico. A nota do cliente continua separada. Dados ausentes nos saves antigos aparecem como indisponíveis. As compras de informação foram aposentadas. Compras antigas mantêm os benefícios vinculados ao save. A recuperação semanal da Sala de Descanso passa a ser aplicada na versão 2 para preservar a reprodução de ações dos contratos em andamento.

## Ajuste do acerto final em 29/11/2026

Durante o contrato, sair ainda leva ao menu. Após o acerto, o resultado oferece retorno direto ao escritório. O histórico da campanha registra partidas sem conceder conquistas do modo avulso. O planejamento financeiro fica disponível para todas as empresas, e cada nível de melhoria apresenta seu efeito total.
