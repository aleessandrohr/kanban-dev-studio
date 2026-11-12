# Estrutura e ordem do código

Padrão de escrita para todo C# do projeto. A formatação (espaços, chaves, quebras) é do `.editorconfig` e está em [lint-and-format](lint-and-format.md). Este documento trata do que o formatador não resolve: **em que ordem as coisas aparecem e como separá-las em blocos**. Qualquer arquivo deve ser lido de cima para baixo, na mesma sequência.

Adaptado do padrão do portfólio para C# e Unity, com base no guia de estilo C# da Unity e nas convenções da Microsoft para C#.

## 1. Ordem dentro de um arquivo
1. **`using`**: `System.*` primeiro, depois Unity, depois `KanbanFactory.*`. Sem `using` sem uso.
2. **`namespace`** do assembly (`KanbanFactory.Gameplay`, `.Core`, `.UI`, `.EditorTools`).
3. **Tipos auxiliares pequenos** usados só por este arquivo (enum, classe de resultado). Se crescerem ou forem usados fora, vão para arquivo próprio.
4. **O tipo principal**, que dá nome ao arquivo.

## 2. Ordem dentro de uma classe
| # | Membro | Exemplo |
|---|---|---|
| 1 | Constantes e `static readonly` | `const int MaxBugs = 3;` |
| 2 | Campos serializados (Unity) e campos públicos de dados | `public string id;` em `CardDef` |
| 3 | Campos privados | `Random rng;` |
| 4 | Propriedades | `public int Day { get; private set; }` |
| 5 | Eventos | `public event Action Changed;` |
| 6 | Construtores | `public GameState(PhaseDefinition def)` |
| 7 | Métodos de ciclo da Unity, na ordem em que rodam | `Awake`, `OnEnable`, `Start`, `Update`, `OnDisable`, `OnDestroy` |
| 8 | Métodos públicos | `TryMove`, `EndDay` |
| 9 | Métodos privados, perto do público que os usa | `RollDelay` logo depois de `EndDay` |

Dentro de cada grupo, declare antes o que é usado depois. Uma linha em branco separa os grupos.

## 3. Ordem dentro de um método
Em métodos com mais de uma etapa, separe **blocos por contexto**, com uma linha em branco entre eles:

| Bloco | O que entra |
|---|---|
| **Guardas** | `if` com retorno antecipado para estado inválido |
| **Variáveis** | valores derivados do estado atual |
| **Laços** | percorrer cartões, colunas, devs |
| **Efeitos** | mudar o estado, registrar no log |
| **Avisos** | disparar eventos C# (`Changed?.Invoke()`) **por último**, com o estado já consistente |

Em métodos longos, um comentário curto abre cada bloco (`// Guardas`, `// Trabalho do dia`, `// Avisos`). Método de até ~10 linhas não precisa.

```csharp
public DayReport EndDay()
{
    if (!CanAct) return null;

    var report = new DayReport { Day = Day, Cost = Def.dailyCost, Errors = errorsToday };

    // Trabalho do dia
    foreach (var col in Board.Columns)
        WorkColumn(col, report);

    // Custo e recompensa
    Budget -= Def.dailyCost;
    ApplyOrganizedDay(report);

    // Avisos
    DayEnded?.Invoke(report);
    Changed?.Invoke();
    return report;
}
```

## 4. Tamanho e responsabilidade
- **Um método faz uma coisa**, e o nome diz qual. Passou de ~40 linhas ou de dois níveis de aninhamento, extraia.
- **Uma classe, uma responsabilidade.** Classe de regra passou de ~300 linhas, divida por assunto (dia, risco, eventos, pontuação). `GameState` foi dividido assim na Fase 3: `partial class` com um arquivo por assunto (`GameState.Day`, `.Risk`, `.Events`, `.Result`).
- **Um arquivo, um tipo principal.** Tipos pequenos de resultado (`MoveOutcome`, `DayReport`) podem ficar junto do tipo que os produz.
- **Núcleo sem Unity.** Regra de jogo vive em `Scripts/Gameplay` (C# puro). A UI não decide regra; só mostra e chama métodos públicos ([system-architecture](../architecture/system-architecture.md)).

## 5. Prefixos de nome por papel
| Prefixo | Significa | Exemplo |
|---|---|---|
| `Get` | calcula e devolve, sem efeito | `GetThroughput` |
| `Build` | monta um valor composto | `BuildResult` |
| `Create` | cria um objeto com estado próprio ou um `GameObject` | `CreateCardView` |
| `Is`, `Has`, `Can`, `Should` | devolve `bool` | `IsDelivered`, `CanAct` |
| `Try` | tenta e informa se conseguiu | `TryMove` |
| `Roll` | sorteio com a semente da partida | `RollDelay`, `RollNewBug` |
| `Apply` | aplica um efeito já decidido | `ApplySetback` |
| `On` | trata um evento recebido | `OnMoveResolved` |
| verbo do domínio | executa uma ação do jogo | `Begin`, `EndDay`, `Reset` |

## 6. Condicionais
- **Guardas no topo:** trate o caso inválido primeiro e retorne.
- **`if` de uma linha, sem chaves**, só para `return`, `continue` ou `break`. Com mais de uma instrução, use chaves.
- **Sem `else` depois de `return`.**
- **Condição composta ganha nome:** `bool organized = errorsToday == 0 && worked && report.Waiting.Count == 0;`.
- **`switch`** para enums do domínio, sempre com `default`.

## 7. Laços e coleções
- **`foreach`** para efeitos; LINQ só fora de código por quadro (`Update`) e em código que não roda no caminho quente da UI.
- **Nada de efeito dentro de expressão LINQ** (`Select` que altera estado).
- **Não altere uma coleção enquanto a percorre**: junte em uma lista e aplique depois.

## 8. Unity
- **Zero `Find`/`GetComponent` em `Update`**; guarde a referência ao criar.
- **UI montada em código** (padrão atual): o método `Build...`/`Create...` cria e guarda as referências; o resto só atualiza.
- **Eventos C# assinados em `OnEnable`/ao criar e cancelados em `OnDisable`/`OnDestroy`.**
- **Sorteio só com o `Random` da partida** (semente registrada no JSON); nunca `UnityEngine.Random` no núcleo.
- **No WebGL:** nada de `System.Threading`, arquivo local ou `Application.Quit`.

## 9. Comentários
- **Em português**, e só quando explicam o **porquê**.
- **`/// <summary>`** de uma linha em tipos e membros públicos cujo propósito não é óbvio pelo nome (padrão atual do `GameState`).
- **Comentário de bloco** (`// Guardas`) segue a seção 3.
- **Nada de código comentado.** O git guarda o histórico.

## 10. Checklist de revisão
- [ ] Ordem do arquivo e da classe segue as seções 1 e 2.
- [ ] Métodos longos têm blocos na ordem da seção 3; eventos disparados por último.
- [ ] Nenhum método passa de ~40 linhas nem de dois níveis de aninhamento.
- [ ] Guardas no topo; nenhum `else` depois de `return`.
- [ ] Nomes seguem [naming-conventions](naming-conventions.md) e os prefixos da seção 5.
- [ ] Sem número mágico (ver [coding-standards](coding-standards.md)).
- [ ] `dotnet format` sem mudanças e testes EditMode verdes ([definition-of-done](../development/definition-of-done.md)).
