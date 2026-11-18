# ADR-0069: Escala automática na hora

- **Status:** Aceito; implementado em 18/11/2026 (beta.38)
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 4](../plans/ajustes-parte-4.md), parte X). No automático, a pessoa deve entrar no cartão sem precisar encerrar o dia primeiro.
- **Relacionado a:** ADR-0062 e ADR-0068 (escala)

## Decisão
- Nos papéis em automático, a escala roda:
  - quando um cartão entra ou sai de uma coluna de trabalho;
  - quando o papel liga o automático;
  - quando alguém ganha folga;
  - no começo de cada dia (depois de encerrar o anterior).
- Quem a escala pôs aparece no cartão na hora, como na escala manual.
- No fim do dia o arranjo continua o mesmo de antes: quem ajudava sai, quem terminou a etapa sai, quem sobrou faz par.

## Consequências
- Os 3 golden masters "scripted" do modo com equipe foram regravados: o jogador roteirizado dá folga, e a escala agora reage na hora. Os "auto" e os 25 do modo clássico não mudaram.
- O simulador (`Tools/Simulator`) ainda usava `Tiers.BigTech`; foi corrigido para `Tiers.Giant` (ADR-0066).
