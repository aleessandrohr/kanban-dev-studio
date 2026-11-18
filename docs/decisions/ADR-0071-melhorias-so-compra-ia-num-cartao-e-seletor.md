# ADR-0071: Melhorias só de compra, IA num cartão e seletor de níveis

- **Status:** Aceito; implementado em 18/11/2026 (beta.40). Assinaturas substituídas por compra única no [ADR-0073](ADR-0073-sem-assinaturas.md)
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 4](../plans/ajustes-parte-4.md), parte Z). Pediu para avaliar:
  - se faz sentido misturar assinatura e compra numa mesma linha de melhoria;
  - se há coisas espalhadas que caberiam num cartão só, principalmente na IA;
  - o que significa "bug maior sem revisão por PR" se não há coluna de review.

  Pediu também para escolher os estágios de cada melhoria e ver o que cada um traz, com o atual indicado.
- **Relacionado a:** ADR-0067 (linhas com níveis), ADR-0037 e ADR-0053 (IA e licenças)

## Avaliação
- **Mistura de pagamentos:** confundia. A linha Comunicação, por exemplo, tinha o nível I por dia, o II como compra e o III por dia de novo. O jogador não sabia se o upgrade era pago uma vez ou todo projeto.
- **Itens soltos:**
  - a IA tinha 4 cartões de plano mais 3 ferramentas, e o chat de IA repetia o efeito do chat da equipe;
  - o repositório e a nuvem ocupavam duas linhas de um nível só cada.
- **Risco "sem revisão por PR":** fala da melhoria Revisão por Pull Request (aba Qualidade), que liga a revisão sem precisar de coluna. O texto não dizia isso.

## Decisão
- **Toda linha de melhoria é compra única por nível.** As licenças que eram melhoria viraram compra, com preço de cerca de 100 dias da licença: chat, dev na nuvem, ERP, análise estática, testes automatizados, monitoramento, plataforma, protótipo, revisão por IA e IA treinada.
- **Assinatura por dia fica só para:**
  - as licenças que o contrato exige, no cartão "Licenças dos projetos" (repositório sempre; nuvem no portal e no app);
  - o plano de IA (por pessoa que usa).

  O app deixa de exigir os testes automatizados; eles viram o nível I de Testes e produção.
- **IA:**
  - o cartão "Plano de IA" tem os estágios Sem IA, I Assistente, II Agente e III Squad. É escolha, não sequência: dá para voltar a um plano menor;
  - a linha "Segurança da IA" tem dois níveis: I Revisão por IA e II IA treinada;
  - o chat de IA sai.
- **Texto do risco:** "Risco de bug ×N sem a melhoria Revisão por Pull Request (Qualidade), ×M com ela".
- **Seletor de estágios em todo cartão:**
  - os blocos I, II, III são clicáveis, e o escolhido ganha contorno amarelo;
  - verde marca o que a empresa tem, e "ATUAL" fica sobre o nível em uso;
  - embaixo aparecem o nome, a vantagem, a desvantagem e o custo do estágio escolhido;
  - o botão compra só o próximo nível; nos outros diz "JÁ TEM ESTE NÍVEL", "PRIMEIRO O NÍVEL I" ou o porte que libera.
- **Saves antigos:** a licença de melhoria assinada vira compra feita, sem cobrar; o chat de IA assinado sai.

## Consequências
- A folha por dia fica menor (só repositório, nuvem e IA). As melhorias pesam no caixa na hora da compra.
- Ficaram 11 linhas, mais os cartões de estações, licenças dos projetos e plano de IA.
- Golden master igual: as partidas avulsas não usam melhorias.
- Testes em `ToolsTests.cs` (compra única, licenças dos projetos, migração de save) e `CashPlanningTests.cs`.
