# ADR-0013: Builds numa cópia do projeto quando o Editor está aberto

- **Status:** Substituído em 2026-11-15: com o Editor aberto, testes e builds rodam nele mesmo pela Unity CLI (`com.unity.pipeline`), e os builds saem em `Builds\` do projeto, sem cópia ([build-and-deployment](../operations/build-and-deployment.md))
- **Data:** 2026-10-28
- **Origem:** IA.
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-012

## Contexto
o batchmode não abre um projeto que já está aberto no Editor, e o Editor do usuário ficou aberto durante a implementação.

## Decisão
testes e builds rodaram numa cópia em caminho curto (`%TEMP%\kfw`), com os mesmos `.meta` (GUIDs conferidos); cenas, asset da fase e `ProjectSettings` gerados foram copiados de volta ao projeto.

## Consequências
se o Editor sobrescrever `ProjectSettings` ao fechar, rodar o menu **Kanban Factory → Configurar projeto** recria tudo.
