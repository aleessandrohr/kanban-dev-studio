# ADR-0064: Reprovação no QA e retrabalho

- **Status:** Aceito; implementado em 18/11/2026 (beta.33)
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 3](../plans/ajustes-parte-3.md), parte S). Pediu que o erro nos testes faça o cartão voltar para o desenvolvimento e passar nos testes de novo, e que mesmo depois de concluído ainda possa surgir bug.
- **Relacionado a:** ADR-0032 (risco de bug por quem desenvolve), ADR-0049 (Dev e QA), ADR-0062 (WIP pela equipe da área)

## Contexto
Até a beta.32 o QA nunca reprovava: o defeito só aparecia depois da entrega, como cartão de bug no topo do Backlog. Faltava ensinar a qualidade na fonte: achar o defeito antes do cliente custa retrabalho, mas custa menos que o bug em produção.

## Decisão
- Ao terminar a etapa de Testes (modo com equipe), o jogo sorteia a reprovação. Chance = chance de bug da dificuldade × risco de quem desenvolveu × ferramentas de qualidade × quanto o QA acha, com teto de 90%.
- Quanto o QA acha, pela senioridade do melhor QA no cartão: júnior 50%, pleno 65%, sênior e Tech Lead 80%.
- Reprovado, o cartão volta para a primeira coluna de Desenvolvimento com retrabalho de 30% do trabalho original de cada etapa (mínimo 1 dia), e passa de novo por Code Review (se houver) e Testes. Quem testava fica livre.
- Sem vaga no WIP de Desenvolvimento, o reprovado vai para o topo da fila (A Fazer) e é puxado quando abrir vaga. A primeira ideia era esperar em Testes, mas com 1 QA isso travava o fluxo: o reprovado prendia a única vaga de Testes e nada mais andava.
- Cada reprovação corta pela metade o risco de defeito do cartão (o retrabalho mira o defeito achado). No máximo 2 reprovações por cartão, para o quadro sempre fechar. Conserto de bug e retrabalho do cliente não são reprovados.
- Aprovado, só escapa o defeito que o QA não achou: a chance de bug na entrega é multiplicada pelo que sobra (QA júnior deixa 50%, sênior deixa 20%). Nunca zera.
- O aviso "REPROVADO NO QA" aparece no canto, e o cartão mostra "REPROVADO NO QA · RETRABALHO" na fila e "RETRABALHO · FALTA nD" nas colunas. Não entra na nota dos conceitos: não é erro de quem joga.

## Consequências
- O plano propunha 50% de retrabalho. Com 50%, o jogador automático fechava o Normal da fase com equipe em 3 de 20 sementes (eram 6). Com 30%, fecha em 4 de 20; o Fácil continua 20 de 20 e o Difícil, 0 de 20, como antes. O teste do Normal passa a exigir 75% dos cartões entregues em vez de todos.
- Os 8 arquivos do golden master do modo com equipe foram regravados; os 25 do modo clássico não mudaram (lá não há QA).
- Testes em `QualityTests.cs`.
