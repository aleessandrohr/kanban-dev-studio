# Git e commits

Use o Git for Windows com a identidade global do autor ([development-setup](../operations/development-setup.md)). Versione fontes, assets, configuração intencional, testes, documentação e ferramentas usadas pelo projeto.

## Branches
- **`main`:** caminho de trabalho do projeto, em grupos jogáveis e verificáveis.
- **`origin/main`:** destino dos pushes e fonte do GitHub Pages. Confira a ponta do remoto antes de publicar.
- **Marcos:** tag ao concluir uma fase ou publicar. `checkpoint-v1-2026-11-12` registra a P2/T3 e `v1.0.0` marca o lançamento público.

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
- Inclua `index.html`, `Build/` e `TemplateData/` da raiz quando atualizar o WebGL publicado. Mantenha `Builds/`, `Library/`, dados de jogadores e registros JSON de validação fora do Git.
- Mantenha fora dos commits `Assets/_Recovery/`, cenas temporárias `Assets/InitTestScene*` e preferências locais dos pacotes Unity Learn e Unity AI em `ProjectSettings/Packages/`. Inclua cenas, manifestos e Player Settings quando o grupo exigir a alteração intencional.
