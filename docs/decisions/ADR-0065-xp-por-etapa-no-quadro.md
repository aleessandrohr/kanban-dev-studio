# ADR-0065: XP por etapa no quadro, com animação

- **Status:** Aceito; implementado em 18/11/2026 (beta.34)
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 3](../plans/ajustes-parte-3.md), parte T). Pediu que o dev ou o QA ganhe XP ao concluir uma tarefa, com animação.
- **Relacionado a:** ADR-0051 (XP, promoção e RH), ADR-0058 (traço "ensina bem")

## Contexto
Até a beta.33 o XP só aparecia no fim do projeto, somado no escritório: no quadro, ninguém via a equipe aprender.

## Decisão
- Cada etapa concluída dá XP na hora, para cada pessoa que trabalhou nela (Dev no desenvolvimento, revisor no Code Review, QA nos testes, aprovando ou reprovando): 10 XP, ou 15 se o cartão é grande (complexidade 3 ou mais) ou crítico.
- Por cima, como antes: júnior com Tech Lead na equipe ganha 50% a mais, as ferramentas de treino somam o percentual delas e quem "ensina bem" dá até 20% aos outros.
- No fim do dia, "+10 XP" sobe da cabeça de quem ganhou. O aviso "XP DO DIA" lista quanto cada um ganhou.
- Na campanha, quem passa do XP do próximo nível (carreira mais o projeto) ganha "PRONTO P/ PROMOVER", o som de subir de nível e o aviso "CARREIRA". A promoção continua sendo decisão no RH, entre projetos.
- O perfil no quadro mostra a barra de XP com a carreira e o que a pessoa já ganhou no projeto.
- No fim do projeto, o escritório soma o XP das etapas (que veio pronto do quadro) e o XP do fechamento (20 entregue, 10 não).

## Consequências
- O XP por etapa passa de 5 para 10: a carreira anda mais ou menos o dobro do ritmo, e a primeira promoção chega antes. Os limites (100, 220, 400) não mudaram; se a promoção ficar rápida demais, eles sobem numa revisão.
- Resultado antigo sem o XP por pessoa (testes e saves) cai na conta de antes, pelas etapas.
- Testes em `XpTests.cs`.
