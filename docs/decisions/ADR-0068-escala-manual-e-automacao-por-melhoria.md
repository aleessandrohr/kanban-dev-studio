# ADR-0068: Escala manual por padrão, automação como melhoria

- **Status:** Aceito; implementado em 18/11/2026 (beta.37)
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 3](../plans/ajustes-parte-3.md), parte W). Pediu:
  - que, por padrão, a pessoa defina quem pega cada tarefa, com uma mecânica clara;
  - uma melhoria que deixa a escala automática e sobe de nível (Dev, depois QA);
  - um botão no quadro para escolher entre o processo manual e o automático, com a UI organizada.
- **Relacionado a:** ADR-0062 (a equipe se escala sozinha), ADR-0067 (melhorias em linhas com níveis)
- **Substitui em parte:** ADR-0062, na campanha e na partida rápida com equipe: a escala automática deixa de ser a regra e vira melhoria.

## Decisão
- **Três papéis na escala:** Dev (colunas de desenvolvimento), Code Review e QA. Cada papel é manual ou automático.
- **Manual por padrão** na campanha e na partida rápida com equipe. O tutorial, o jogador automático, a simulação do mural e o golden master continuam com a escala automática da beta.35.
- **Como atribuir:** clicar na pessoa abre o perfil, com a seção "CARTÃO". Ela lista os cartões em que a pessoa pode entrar, do mais perto de Pronto para a fila: colunas da área dela, com trabalho na etapa, sem trava e com até 2 pessoas. O cartão atual aparece primeiro, com "TIRAR". A segunda pessoa no cartão entra em par. Sair de um cartão começado custa a troca de contexto no dia seguinte.
- **No quadro:**
  - o cartão sem ninguém mostra "SEM RESPONSÁVEL" e não anda;
  - quem está livre aparece em amarelo, "LIVRE · ATRIBUIR";
  - o rosto de quem foi posto no cartão aparece nele na hora;
  - o aviso do fim do dia explica o cartão que ficou parado sem gente.
- **Botão por coluna**, no canto da faixa da equipe: "MANUAL" (amarelo quando dá para trocar, apagado sem a melhoria) ou "AUTO" (verde). O clique troca o modo; bloqueado, diz onde está a melhoria. O texto é curto para caber na coluna estreita. Trocar para manual mantém quem já está em cada cartão. Com a melhoria, o papel começa automático.
- **Melhoria "Automação da escala"** (Fluxo e métricas):
  - nível I, Dev: microempresa, R$ 1.500;
  - nível II, QA: pequena, R$ 2.500;
  - nível III, Code Review: média, R$ 2.000.

## Consequências
- O par escolhido pelo jogador fica no cartão de um dia para o outro; o da escala automática se refaz todo dia, como antes.
- O cartão sem ninguém na coluna manual tira o "dia organizado". Ensina que WIP sem capacidade é fila.
- Ficaram para depois:
  - arrastar o rosto para o cartão (a atribuição é pelo perfil, porque o clique duplo no cartão já puxa);
  - a realocação entre colunas no nível III;
  - a lição do mentor que ensina a atribuir: o tutorial segue com a escala automática.
- Golden master igual: as partidas gravadas usam a escala automática.
- Testes em `StaffingTests.cs`.
