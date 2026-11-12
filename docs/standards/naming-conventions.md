# Convenções de nomes

Base: convenções da Microsoft para C# e guia de estilo C# da Unity. Onde os dois divergem, vale o que o código já usa, para não reformatar o projeto inteiro.

## Identificadores
| Elemento | Padrão | Exemplo |
|---|---|---|
| Namespace | `KanbanFactory.<Assembly>` | `KanbanFactory.Gameplay` |
| Classe, struct, enum, record | PascalCase, substantivo | `GameState`, `DayReport`, `CardKind` |
| Interface | `I` + PascalCase | `IAudioService`, `IStorage` |
| Método | PascalCase, verbo (prefixos em [code-structure](code-structure.md#5-prefixos-de-nome-por-papel)) | `TryMove`, `BuildResult` |
| Propriedade | PascalCase | `Budget`, `AverageCycleTime` |
| Evento | PascalCase, fato no passado | `Changed`, `DayEnded`, `MoveResolved` |
| Campo privado | camelCase, **sem** `_` e sem `private` explícito (padrão atual) | `rng`, `errorsToday` |
| Campo de dados serializado (`*Def`, `ScriptableObject`) | camelCase público (exigência da serialização da Unity) | `wipLimit`, `dueDays` |
| Constante | PascalCase | `MaxSetbackRolls` |
| Parâmetro e variável local | camelCase | `cardId`, `report` |
| Valor de enum | PascalCase | `ColumnKind.Work` |
| Teste | `Cenario_Condicao_Resultado` em inglês ou português, sem acento | `InvalidMove_KeepsCard_PenalizesAndExplains` |

## Idioma
- **Identificadores em inglês** (padrão atual do código).
- **Textos visíveis ao jogador em português**, fora do código a partir da Fase 11 ([ADR-0029](../decisions/ADR-0029-idioma-e-validacao.md)).
- **Termos do domínio Kanban** seguem o inglês do mercado no código (`Wip`, `CycleTime`, `Throughput`, `Backlog`) e o português na tela ("limite de WIP", "tempo de ciclo", "vazão").
- Conteúdo de fase (títulos de cartão, eventos) é texto de jogo: português.

## Arquivos
- Um arquivo por tipo principal, com o mesmo nome do tipo: `GameState.cs`.
- Conteúdo de fase: `<Nome>Content.cs` (`Phase1Content`, `NightmareContent`).
- Testes: `<Assunto>Tests.cs` (`RuleEngineTests`, `RiskTests`).
- Assets de dados: `PhaseNN_<Nome>` (`Phase01_SistemaAcademico`).
- Cenas: `NN_<Nome>` (`01_Menu`, `02_Game`).

## Siglas
Siglas de até duas letras em maiúsculas (`UI`, `IO`); de três ou mais, só a inicial (`Json`, `Wip`, `Html`).
