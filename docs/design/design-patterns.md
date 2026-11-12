# Padrões de projeto do jogo

Padrões de mercado adotados, com onde cada um está (ou vai estar) no código. Referências: *Game Programming Patterns* (Robert Nystrom) para os padrões de jogo; guia de arquitetura de projetos da Unity para ScriptableObject e assemblies.

| Padrão | Para quê | Onde está | Situação |
|---|---|---|---|
| **Núcleo puro + camadas** | Testar regras sem a Unity; trocar a UI sem tocar nas regras | `KanbanFactory.Gameplay` sem referência à Unity ([ADR-0004](../decisions/ADR-0004-arquitetura-em-camadas-com-nucleo-puro.md)) | Atual |
| **Máquina de estados** | Saber em que momento da partida estamos e o que é permitido | `GamePhase` em `GameState` (Briefing → Playing ⇄ Event → Result) | Atual; a campanha ganha a sua (Escritório → Projeto → Resultado → Falência) na Fase 8 |
| **Observer (eventos C#)** | A UI reage ao modelo sem o modelo conhecer a UI | `Changed`, `MoveResolved`, `DayEnded`, `Ended`… | Atual |
| **MVP na UI** | Separar desenho (View) de decisão (modelo) | Views montadas em código (`BoardView`, `CardView`, `Hud`) que só chamam métodos públicos do `GameState` | Atual |
| **Dados em ScriptableObject** | Fase nova sem código novo; balanceamento fora do código | `PhaseConfig` → `PhaseDefinition` | Atual; clientes, projetos e devs entram como dados nas Fases 6 e 8 |
| **Service (atrás de interface)** | Trocar implementação por plataforma ou em teste | `IAudioService` → `SynthAudioService` | Atual; `IStorage` (localStorage × arquivo) na Fase 5 |
| **Command** | Cada jogada vira um objeto: registro, replay, desfazer | Hoje a jogada vira `LogEntry` no `FeedbackLog` | Fase 3 avalia formalizar (`MoveCommand`, `AssignCommand`) para replay do golden master |
| **RNG com semente** | Partidas reproduzíveis para teste e validação | `Random rng` criado com `Seed` registrado no JSON | Atual; base do modo Avulso ([ADR-0028](../decisions/ADR-0028-modos-tutorial-campanha-e-avulso.md)) |
| **Strategy** | Comportamentos trocáveis do mesmo tipo | `AutoPlayer`, `HintAdvisor`; senioridade e uso de IA na Fase 6/10 | Parcial |
| **Facade** | Ponto único de entrada para a UI | `GameState` continua a fachada depois de dividido em partes na Fase 3 | Planejado |

## Padrões avaliados e não usados
| Padrão | Motivo |
|---|---|
| Object pooling | Poucos objetos criados uma vez por partida ([ADR-0006](../decisions/ADR-0006-sem-object-pooling.md)) |
| ECS / DOTS | Jogo de turnos com dezenas de objetos; complexidade sem ganho |
| Singleton como regra geral | Exceções conhecidas: `GameSession` (classe estática com a escolha de fase e dificuldade entre cenas) e a instância única do serviço de áudio. O resto recebe dependências |
| Tween de terceiros | Tween próprio em `UI/Tween.cs` ([ADR-0005](../decisions/ADR-0005-sem-primetween-tween-proprio.md)) |

## Regras de uso
- Padrão novo entra com ADR quando muda a estrutura ([decisions](../decisions/README.md)).
- Nada de padrão "por precaução": só quando resolve um problema real do jogo ou dos testes.
