# Kanban Dev Studio

Simulador didático de uma empresa de software em Unity e C#. A campanha usa semanas. WebGL é o alvo principal, com Windows para jogar offline. Consulte o [plano ativo](docs/plans/polimento-e-validacao.md) para o estado e a próxima tarefa.

| Tarefa | Consulte |
|---|---|
| Regras e ensino | [Requisitos](docs/product/requisitos.md), [proposta educativa](docs/product/proposta-educativa.md) |
| C#, integração e save | [Camadas e fluxo](docs/architecture/system-architecture.md), [estrutura do código](docs/standards/code-structure.md) |
| Quadro, telas, textos e personagens | [Identidade visual](docs/design/visual-identity.md), [textos](docs/design/guia-de-textos.md), [personagens](docs/design/personagens.md) |
| Testes, Editor e builds | [Comandos](docs/operations/build-and-deployment.md#comandos-de-build-e-teste), [definição de pronto](docs/development/definition-of-done.md) |
| Histórico e justificativas | [ADRs](docs/decisions/README.md), [changelog](docs/CHANGELOG.md), [índice completo](docs/README.md) |

- Mantenha as regras em `Gameplay`, C# puro. A UI usa as operações públicas. Toda nova ação persistível do quadro deve ser gravada e reproduzível pelo diário.
- No WebGL, evite threads, arquivos locais e `Application.Quit`. Use a paleta de `Theme` e registre licenças de novos assets.
- Priorize os testes pela Unity CLI no Unity Editor. Use EditMode para regras e integração com a Unity, e PlayMode para cenas, telas e fluxos. Reserve os testes no executável ou navegador para comportamentos específicos do build, como mouse, foco e persistência.
- Para ajustes apenas de aparência, confira a tela afetada na Game View. Rode testes direcionados quando a mudança afetar interação, fluxo ou regras. Reserve a suíte completa para fechamento de versão ou mudanças com impacto em várias áreas.
- Em mudanças de interface, aplique a [escala de espaçamento](docs/design/visual-identity.md#espaçamento-da-interface) e confira o estado com mais conteúdo, inclusive detalhes abertos.
- Gere e mantenha os builds em `C:\Users\topri\Documents\Unity\Kanban\Builds` (`WebGL` e `Windows`). Preserve alterações locais, saves e dados de participantes. Confira as [convenções de Git](docs/development/git-and-commit-conventions.md) para os arquivos locais que ficam fora dos commits.
- Trabalhe na `main` em grupos verificáveis. Use a identidade global do Git for Windows. Registre no plano as verificações e pendências. Atualize a regra vigente quando mudar comportamento, o changelog quando houver entrega e o ADR quando houver uma decisão durável.
