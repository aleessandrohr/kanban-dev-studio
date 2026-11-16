# Git e commits

O git é o Git for Windows, e os commits saem com a identidade global do autor ([development-setup](../operations/development-setup.md)). Versionar só `Assets/`, `Packages/`, `ProjectSettings/`, `docs/` e os `.md`/configurações da raiz.

## Branches
- **`main`:** sempre jogável, com os testes verdes.
- **Trabalho:** `<tipo>/<descricao-curta>` em kebab-case, uma branch por fase ou por cartão grande. Ex.: `refactor/split-game-state`, `feat/developer-entity`.
- **Marcos:** tag ao concluir uma fase ou publicar (`checkpoint-v1-2026-11-12` é o marco da versão da P2/T3).

## Commits
Padrão [Conventional Commits](https://www.conventionalcommits.org/). O histórico anterior a 12/11/2026 não segue o padrão.

```
<tipo>(<escopo opcional>): <resumo no imperativo, minúsculo>
```

| Tipo | Quando |
|---|---|
| `feat` | funcionalidade ou regra nova |
| `fix` | correção de bug |
| `test` | só testes |
| `refactor` | reestruturação sem mudar comportamento (golden master igual) |
| `style` | formatação, sem mudar comportamento |
| `content` | dados de fase, textos, balanceamento |
| `docs` | só documentação |
| `chore` | configuração, pacotes, ferramentas |

Escopos comuns: `gameplay`, `ui`, `core`, `editor`, `webgl`, `campaign`, `team`.

Exemplos:
- `refactor(gameplay): extract day resolution from game state`
- `feat(team): assign developers to cards`
- `content: rebalance easy difficulty budget`
- `docs: add game design document`

## Regras
- **Um assunto por commit.** Formatação geral vai num `style` separado.
- **Mensagem em inglês ou português,** mas a mesma língua dentro de uma fase.
- **Nunca commitar** builds, `Library/`, dados de jogadores ou registros JSON de validação.
