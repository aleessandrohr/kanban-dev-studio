# ADR-0042: Tela de créditos

- **Status:** Aceito
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 14)
- **Relacionado a:** [LICENSES.md](../LICENSES.md), [ADR-0029](ADR-0029-idioma-e-validacao.md), Fase 5

## Decisão
- Tela de créditos acessível pelo menu, com: equipe (nomes e papéis, **a preencher pela equipe**), ferramentas (Unity, .NET), fontes e assets com licença, referências acadêmicas (GameES, MEEGA+), e uma linha sobre o uso de IA no desenvolvimento ([uso-de-ia](../development/uso-de-ia.md)).
- Os dados ficam num arquivo de conteúdo; a lista de assets segue o `LICENSES.md`.

## Conceito de Kanban
Nenhum; exigência de distribuição e de atribuição das licenças OFL.

## Consequências
- **Testes:** todo asset de `LICENSES.md` aparece nos créditos (teste que compara as duas listas).
