# ADR-0073: Sem assinaturas, só compra única

- **Status:** Aceito; implementado em 18/11/2026 (beta.42) Repositório e nuvem saíram na beta.46 ([ADR-0077](ADR-0077-uma-pessoa-por-cartao-e-contratos-sem-compra.md)).
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 5](../plans/ajustes-parte-5.md), parte A): "Eu não quero que exista mais assinaturas, acredito que atrapalha, apenas compra única e melhorias".
- **Substitui em parte:** ADR-0071 (assinatura das licenças dos projetos e do plano de IA)

## Contexto
A beta.40 deixou a assinatura por dia só para o repositório, a nuvem e o plano de IA. Ainda eram dois jeitos de pagar na mesma tela. A despesa do dia misturava folha e licenças, e o plano de IA cobrava por pessoa. Isso atrapalhava a leitura do caixa.

## Decisão
- **Tudo é compra única.** Paga uma vez e vale em todo projeto. A despesa do dia é só a folha.
- **Repositório e nuvem** viram a linha "Código e hospedagem", na aba Infraestrutura:
  - nível I: Repositório Git e CI, R$ 600;
  - nível II: Hospedagem na nuvem, R$ 1.500.
  Aceitar um contrato que pede algo que falta compra o que falta. O sinal do contrato entra antes e ajuda a pagar, então a empresa sem caixa nunca trava no primeiro contrato. O botão diz o quê e quanto custa ("ACEITAR E COMPRAR GIT · R$ 600"). Se faltar porte, ele diz "PRECISA: …". Se nem com o sinal der, diz "FALTA CAIXA".
- **Plano de IA** é comprado por estágio, na ordem:
  - Assistente: R$ 1.500;
  - Agente: R$ 3.500;
  - Squad: R$ 7.000.
  Comprar já passa a usar. Entre os estágios comprados, a troca é livre e não custa, inclusive para Sem IA. Tudo isso só entre projetos.
- **Saves antigos:** a licença assinada vira compra feita, sem cobrar. O plano de IA em uso e os de baixo contam como comprados.
- **Fora da campanha:** a partida avulsa (fases do tutorial e golden master) mantém o custo de IA por dia da fase, que faz parte do orçamento da fase.

## Consequências
- Some o cartão "Licenças dos projetos". O texto de Finanças e o da tela de melhorias dizem que tudo é compra única.
- O simulador de ferramentas (`Tools/Simulator`) trata tudo como compra.
- Testes em `ToolsTests`, `OfficeTests`, `TierTests`, `AiTests` e `PeopleAndInvestorTests`. O golden master não muda, porque ele joga a partida avulsa.
