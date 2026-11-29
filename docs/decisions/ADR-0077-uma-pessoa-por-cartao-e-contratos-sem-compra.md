# ADR-0077: Uma pessoa por cartão, atribuição só pelo cartão e contratos sem compra obrigatória

- **Status:** Aceito; implementado em 18/11/2026 (beta.46). Na campanha, a escada de rendimento foi revista na beta.75 (Tech Lead 24 pontos, complexidade até C5): ver [ADR-0101](ADR-0101-um-dev-por-tarefa-complexidade-e-projetos-por-setor.md)
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 6](../plans/ajustes-parte-6.md), grupos 1 e 2). Pediu:
  - "remova task em par pois não faz sentido, apenas uma pessoa por vez";
  - "remova a possibilidade de atribuir tasks por aqui na pessoa específica";
  - no menu do cartão, "um breve resumo das estatísticas do dev";
  - "quando eu atribuo a task e encerro o dia não está contando dia de trabalho";
  - "comprar git também não faz sentido, e tire isso de ter melhorias obrigatórias para determinado contrato".
- **Substitui em parte:** ADR-0062 e ADR-0068 (par na escala), ADR-0073 (repositório e nuvem como compra pedida pelo contrato)

## Contexto
- O par confundia: duas pessoas no mesmo cartão, a segunda rendendo 50%, e a escala automática formando par com quem sobrava.
- A atribuição existia em dois lugares: no cartão e no perfil.
- O "dia que não conta" tinha uma causa concreta. O júnior rendia 7 × 90% = 6 pontos, e um dia de cartão pede 10. Sozinho, ele levava dois dias de calendário para um bloco, e o primeiro ENCERRAR DIA parecia não fazer nada.

## Decisão
- **Uma pessoa por cartão** (`TeamState.MaxPerCard = 1`).
  - A escala automática não forma mais par: quem sobra fica livre.
  - No menu do cartão, clicar em outra pessoa coloca ela no lugar, e a anterior fica livre.
  - A melhoria "Programação em par" saiu. No lugar dela entra o "Dojo de código" (10% menos bug, 10% a mais de XP), e saves antigos trocam uma pela outra.
- **Rendimento em escala nova:** júnior 12, pleno 16, sênior 20, tech lead 20 pontos por dia. Um dia de cartão (10 pontos) passa a ser o dia de um júnior em ritmo normal (12 × 90%). Os prazos das propostas saem da simulação da equipe (`EstimateDays`) e acompanham a mudança. Uma folga fixa entra além da porcentagem (segura +3 dias, no tamanho +2, ambiciosa +1), porque o prazo encurtou e um dia de atraso pesava demais no projeto pequeno.
- **Progresso parcial à vista:** o bloco do dia se enche aos poucos, e o status diz "FALTA 1D · 70%".
- **Atribuição só pelo cartão.** O perfil diz onde a pessoa está e manda usar o avatar do cartão. O menu do cartão mostra, para cada pessoa:
  - o rendimento previsto naquele cartão, em pontos e em % do dia;
  - energia e moral, em barras;
  - o traço e o XP.
- **Contratos sem compra obrigatória:**
  - saem o repositório, a nuvem e a regra "aceitar compra o que falta";
  - o mural volta a "ACEITAR CONTRATO";
  - quem comprou na beta.42 a .45 recebe o valor de volta.

## Consequências
- Golden master regravado: as partidas com equipe mudaram, sem par e com o rendimento novo. No Normal, a equipe automática agora entrega tudo em 19 dias (antes, 9 cartões em 20).
- Conferido em 20 sementes no Normal:
  - segura: 17 de 20 no prazo;
  - no tamanho: 19 de 20;
  - ambiciosa: 5 de 20, com lucro médio positivo.
- Testes em `CardAssignTests`, `StaffingTests`, `TeamTests` e `ToolsTests`, ajustados à regra nova.
