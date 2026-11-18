# ADR-0066: "Gigante do software" no lugar de "Big Tech"

- **Status:** Aceito; implementado em 18/11/2026 (beta.35)
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 3](../plans/ajustes-parte-3.md), parte V). Achou que "Big Tech" não combina com uma empresa de software e escolheu "Gigante do software" entre quatro opções.
- **Relacionado a:** ADR-0055 (porte da empresa)

## Decisão
- O último porte passa a se chamar "Gigante do software" (curto: "Gigante"). A escada fica "DA GARAGEM AO GIGANTE DO SOFTWARE", e a placa de neon do escritório, "<empresa> · GIGANTE DO SOFTWARE".
- No código, a constante `Tiers.BigTech` vira `Tiers.Giant`. O número do porte (5) não muda, então os saves continuam valendo.
- Os ADRs antigos e o CHANGELOG mantêm "Big Tech" como registro do que era na época.

## Consequências
- O aviso de subir de porte usa o nome em minúsculas, como nos outros portes ("Agora vocês são uma gigante do software").
- Teste em `TierTests.LastTier_IsTheSoftwareGiant`.
