# Ajustes, parte 3: testes que falham, XP visível, melhorias, porte final e atribuição de tarefas

Pedido do usuário em 17/11/2026, para executar em breve. Cada parte vira um commit com ADR, testes EditMode, golden master (regravado com `write` quando a regra muda, com a explicação no commit) e builds WebGL e Windows testados. As decisões marcadas como "padrão" são propostas e podem ser ajustadas na revisão.

Ordem sugerida: S → T → V → U → W. A parte W depende de U, porque a automação vira melhoria.

## Situação
| Parte | Assunto | Situação |
|---|---|---|
| S | Falha nos testes volta o cartão para Desenvolvimento; ainda pode surgir bug depois de entregue | Feita (beta.33, [ADR-0064](../decisions/ADR-0064-reprovacao-no-qa-e-retrabalho.md)) |
| T | XP a cada tarefa concluída por Dev ou QA, com animação | Feita (beta.34, [ADR-0065](../decisions/ADR-0065-xp-por-etapa-no-quadro.md)) |
| U | Melhorias reformuladas: começa sem nada, abas por tipo, um cartão por melhoria com níveis | Feita (beta.36, [ADR-0067](../decisions/ADR-0067-melhorias-em-linhas-com-niveis.md)) |
| V | Nome novo para o último porte no lugar de "Big Tech" | Feita (beta.35, [ADR-0066](../decisions/ADR-0066-gigante-do-software.md)) |
| W | Atribuição manual de tarefas por padrão; automação de Dev e depois de QA como melhoria; botão Manual/Automático no quadro | Feita (beta.37, [ADR-0068](../decisions/ADR-0068-escala-manual-e-automacao-por-melhoria.md)) |

## S. Falha nos testes e bug depois da entrega
Hoje o bug só aparece depois da entrega (`GameState.Risk.cs`, `RollNewBug`), como cartão novo no topo do Backlog. Falta o caminho em que o próprio QA reprova.

- [x] Sorteio de reprovação ao terminar a etapa de Testes (QA). A chance usa o `BugModifier` de quem desenvolveu, a senioridade do QA, o plano de IA sem revisão e as melhorias de qualidade.
- [x] Reprovado: o cartão volta para Desenvolvimento com uma marca visível ("Reprovado no QA") e um retrabalho menor que o original. Ficou em 30% de cada etapa, mínimo 1 dia (ADR-0064).
- [x] Depois de corrigido, passa de novo por Code Review (se a coluna existir) e Testes. Limite de 2 reprovações por cartão, para o quadro sempre fechar.
- [x] Mantém o bug depois da entrega (`RollNewBug`). Passar pelo QA reduz a chance, mas não zera. Escapa só o que o QA não achou: QA júnior deixa 50%, sênior 20% (ADR-0064).
- [x] O cartão de volta respeita o WIP da coluna de Desenvolvimento. Sem vaga, vai para o topo da fila (A Fazer): esperar em Testes travava o fluxo com 1 QA (ADR-0064).
- [x] Aviso no canto e linha no resumo do fim do dia: quem reprovou, por quê e quantos dias de retrabalho.
- [x] Conceito de Kanban: qualidade na fonte e custo do retrabalho, na tabela "Práticas do Kanban" (proposta-educativa). O relatório do fim ainda não conta as reprovações.
- [x] Testes EditMode: reprovação volta para Desenvolvimento, limite de reprovações, WIP respeitado, bug ainda possível depois da entrega, QA reduz a chance.
- [x] Golden master regravado (a regra muda o resultado), com a explicação no commit.

## T. XP por tarefa concluída, com animação
Hoje o XP da campanha é contado por etapa e só entra no fim do projeto (`TeamState`, ADR-0051).

- [x] XP entra quando a pessoa conclui a etapa (Dev ao terminar o desenvolvimento, QA ao aprovar ou reprovar um teste, revisor no Code Review), não só no fim do projeto.
- [x] Padrão: 10 XP por etapa, mais 5 se o cartão era grande ou crítico. O traço da pessoa e o Tech Lead continuam somando.
- [x] Animação no quadro: "+10 XP" subindo da cabeça da pessoa e a barra de XP no perfil do quadro. "PRONTO P/ PROMOVER" e o som de subir de nível quando chega ao nível de promoção (só na campanha).
- [x] No fim do dia, o resumo mostra o XP ganho por pessoa.
- [x] A promoção continua sendo uma decisão no RH (ADR-0051). O jogo avisa que a pessoa está pronta, mas não promove sozinho.
- [x] Testes EditMode: XP por etapa, bônus de cartão grande ou crítico, nada de XP em dobro quando duas pessoas fazem a mesma etapa.

## U. Melhorias reformuladas
Hoje há itens essenciais que já vêm com a empresa (`Tools.cs`, `Starter`, ADR-0057), e a tela lista tudo junto por porte.

- [x] A empresa começa sem nenhuma melhoria comprada ou assinada. Sai o `Starter`; o projeto que pede uma licença a assina ao ser aceito.
- [x] Tela com abas só por tipo: Equipe, Qualidade, Fluxo e métricas, Infraestrutura e IA.
- [x] Um cartão por melhoria, com ícone próprio, nome, o que faz, vantagens, desvantagens, custo (compra ou mensalidade) e o efeito em números.
- [x] Duas travas pelo porte da empresa:
  - Cada melhoria tem um porte mínimo para aparecer. As básicas (estação, quadro simples) já aparecem na garagem; outras (IA avançada, Monte Carlo, automação de QA, plataforma interna) só a partir de um porte maior. Antes disso, o cartão aparece bloqueado, com cadeado e "Libera no porte X", para a pessoa ver o que vem pela frente.
  - Cada nível da melhoria (por exemplo I, II, III) também tem porte mínimo. Comprar libera o nível I; o upgrade para o próximo nível só aparece quando o porte da empresa permite. O cartão mostra o próximo nível e o porte que o libera.
- [x] Tabela no ADR com cada linha e o porte de cada nível. O custo e o efeito de cada nível ficam no cartão da tela e em `Tools.cs` (iguais aos de antes).
- [x] Juntar em linhas de evolução os itens que hoje são parecidos mas aparecem separados por porte. Exemplo: a simulação de prazo evolui para a previsão Monte Carlo.
- [x] Saves antigos: a linha fica no nível mais alto que a empresa tinha. O quadro Kanban e os avisos do dia saem do catálogo; repositório e chat assinados continuam (ADR-0067).
- [x] Testes EditMode: começa vazio, melhoria bloqueada antes do porte em que aparece, upgrade bloqueado pelo porte, custo de cada nível, migração do save antigo.

## V. Nome do último porte
"Big Tech" não descreve bem uma empresa de software.

- [x] Nome escolhido pelo usuário em 18/11/2026: "Gigante do software" (curto: "Gigante").
- [x] Trocar em `Tiers.cs` (`Name`, `Short` e a constante `BigTech`), em `Investors.cs` (IPO), na placa de neon do `OfficeScreen`, no `TierPanel`, no `ToolsPanel`, nos comentários, nos testes (`TierTests`, `PeopleAndInvestorTests`) e no ADR-0055 (nota no status). O CHANGELOG e os ADRs antigos ficam como registro.
- [x] Teste EditMode: o nome do último porte aparece na escada e no aviso de subir de porte.

## W. Atribuição de tarefas manual, com automação como melhoria
Hoje a equipe se escala sozinha (`GameState.Team.cs`, `UpdateStaffing` e `Team.Staff`, ADR-0062).

- [x] Por padrão, a pessoa escolhe quem trabalha em cada cartão: clicar na pessoa abre o perfil com a seção "CARTÃO", que lista os cartões possíveis. Arrastar o rosto para o cartão ficou para depois (o clique duplo no cartão já puxa).
- [x] Cartão sem ninguém fica com um selo "Sem responsável" e não anda. Quem está livre aparece destacado na barra da equipe.
- [x] Regras claras: até 2 pessoas por cartão (`MaxPerCard`), Dev só em Desenvolvimento e QA só em Testes, a não ser com a melhoria de realocação.
- [x] Melhoria "Automação da escala" com níveis (parte U): nível I automatiza Dev, nível II automatiza também QA, nível III automatiza Code Review. A realocação entre colunas ficou para depois.
- [x] Botão no quadro, em cada coluna de trabalho: "MANUAL" ou "AUTO". Sem a melhoria, fica apagado e o clique diz onde está a melhoria.
- [x] No modo automático vale a escala de hoje. Trocar para manual mantém as atribuições atuais.
- [x] Tutorial: o mentor ensina a atribuir no primeiro projeto da campanha (parte 4, M, ADR-0072). As lições do menu seguem com a escala automática.
- [x] O `AutoPlayer` e o golden master atribuem como o automático. Regravar se o resultado mudar.
- [x] Testes EditMode: cartão sem responsável não anda, limite por cartão, papel errado bloqueado, troca de modo mantém as atribuições, automação só com a melhoria. Sem teste PlayMode de arrasto (o arrasto não foi feito).
- [x] Conferir a UI no Editor (quadro, perfil e Melhorias) e testar no WebGL local.
