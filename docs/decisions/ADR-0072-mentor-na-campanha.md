# ADR-0072: Mentor na campanha

- **Status:** Aceito; implementado em 18/11/2026 (beta.41)
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 4](../plans/ajustes-parte-4.md), parte M). Pediu:
  - um personagem no tutorial inicial que explique as mecânicas da empresa e depois as do Kanban;
  - que ele volte e explique cada vez que uma melhoria nova libera uma mecânica diferente.
- **Relacionado a:** ADR-0028 e ADR-0038 (tutorial e caixa de diálogo do mentor), ADR-0068 (escala manual). Falas viraram tour guiado no ADR-0075.

## Contexto
Téo, o coach de agilidade, só aparecia nas três lições do Tutorial. A campanha começava sem explicação, e as mecânicas novas (escala automática, previsão, IA) chegavam caladas.

## Decisão
- **Uma fala de cada vez**, na mesma caixa de diálogo estilo RPG do tutorial. Cada fala aparece uma vez por empresa, e o save guarda o que já foi visto.
- **No primeiro escritório:** a empresa.
  - o mural e o contrato (sinal e multa);
  - o caixa e a folha;
  - a equipe (stamina e moral), o RH, as melhorias e o porte;
  - a sala do projeto, e que melhorias e equipe ficam travadas durante o contrato.
- **No primeiro quadro, depois de COMEÇAR O DIA 1:** o Kanban do projeto.
  - colunas e limite de WIP;
  - a escala manual (clicar na pessoa e escolher o cartão);
  - encerrar o dia e a borda verde;
  - a reprovação no QA e o XP.

  Isso cobre a lição de atribuir cartões que faltava na parte 3.
- **De volta no escritório** quando a empresa ganha uma mecânica nova:
  - escala automática de Dev e de QA;
  - alerta de cartão parado, CFD e previsão Monte Carlo;
  - Revisão por Pull Request;
  - plano de IA (com o conselho de juntar revisão e Segurança da IA);
  - gestão financeira;
  - cada porte novo.

  Uma compra que libera duas mecânicas mostra as duas, uma depois da outra.
- **Saves antigos:** empresa que já tinha contrato pula as apresentações e as falas do que já tinha. Só o que for novo daqui em diante aparece.

## Consequências
- O Tutorial do menu continua com as três lições de conceito. A campanha tem o próprio roteiro, que ensina a empresa.
- O conteúdo fica em `Gameplay/Tutorial/MentorGuide.cs`, para ganhar falas novas junto com cada mecânica nova.
- Testes em `MentorTests.cs`. Golden master igual.
