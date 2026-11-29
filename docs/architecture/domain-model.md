# Modelo de domínio

Modelo-alvo da reformulação. O que existe hoje está em [system-architecture](system-architecture.md); cada parte nova aponta o ADR e a fase do [plano](../plans/reformulacao.md) em que entra. Os números citados são pontos de partida para balancear com o `AutoPlayer`.

## Princípios
- **O quadro continua no centro.** `Board`, `Column` e `Card` mudam pouco; equipe, campanha e progresso são módulos em volta.
- **Modo clássico preservado.** Fase sem `TeamDef` usa a regra atual (todo cartão em coluna de trabalho avança 1 dia por dia). Isso mantém o golden master e o `Phase01_SistemaAcademico` válidos ([ADR-0030](../decisions/ADR-0030-dev-como-entidade.md)).
- **Tudo novo nasce no núcleo puro** (`KanbanFactory.Gameplay`), com teste, e chega à UI por eventos.
- **Trabalho em pontos inteiros.** Um dia de trabalho de um pleno = 10 pontos. `CardDef.work` continua em dias; o cartão guarda `dias × 10`. Contas inteiras deixam o sorteio e o replay determinísticos.

## Diagrama de classes

```mermaid
classDiagram
    direction LR

    namespace Board_atual {
        class Board
        class Column
        class Card
    }

    namespace Team_Fase6_7 {
        class Developer {
            string Id
            string Name
            Seniority Seniority
            Skill Skill
            int Stamina
            int SalaryPerDay
            bool UsesAi
            string CardId
        }
        class TeamState {
            int Morale
            List~Developer~ Members
            Assign(devId, cardId)
            Release(devId)
            GetOutput(dev, column) int
        }
        class SeniorityDef {
            int OutputPerDay
            int MaxComplexity
            double BugModifier
            int Salary
        }
    }

    namespace Campaign_Fase8 {
        class Company {
            string Name
            int Cash
            int Reputation
        }
        class Campaign {
            Difficulty Difficulty
            int ProjectsDone
            CampaignPhase Phase
        }
        class Client
        class ProjectOffer {
            OfferTier Tier
            Concept NewConcept
            int Price
            int Deposit
            int Penalty
            Forecast Forecast
        }
        class Contract
        class Bank {
            int CreditLimit
            double DailyRate
        }
        class Loan
        class Ranking
        class Competitor
    }

    namespace Progress_Fase5 {
        class MatchSummary
        class Achievement
        class History
    }

    Board "1" *-- "many" Column
    Column "1" o-- "many" Card
    Card "0..1" -- "0..2" Developer : atribuição
    TeamState "1" *-- "many" Developer
    Developer ..> SeniorityDef
    Company "1" *-- "1" TeamState
    Company "1" *-- "0..1" Loan
    Campaign "1" *-- "1" Company
    Campaign "1" o-- "3" ProjectOffer : mural
    ProjectOffer ..> Client
    Contract ..> ProjectOffer
    Contract "1" -- "1" Board : projeto em andamento
    Bank ..> Loan
    Ranking "1" o-- "many" Competitor
    History "1" *-- "many" MatchSummary
    History "1" *-- "many" Achievement
```

## Máquinas de estado

**Partida (projeto)** — sem daily desde o ADR-0062; a equipe se escala sozinha (`TeamState.Staff`) a cada mudança:
`Briefing → Playing ⇄ Event → (fim do dia, resumo se houve algo importante) → Playing … → Result`.

**Campanha** — novo `CampaignPhase` ([ADR-0021](../decisions/ADR-0021-campanha-de-projetos.md)):
`Office → Project → Settlement → Office`, com saída para `Bankrupt` ([ADR-0026](../decisions/ADR-0026-falencia-definitiva.md)).

## Ordem de resolução do fim do dia (com equipe)
1. **Trabalho:** a equipe se escala (só na própria área) e, para cada dev com cartão, `saída = base da senioridade × traço × complexidade × ferramentas × par × rendimento ((stamina + moral) ÷ 2 da pessoa) × hora extra × IA`, em pontos inteiros; desconta do cartão. Atraso no último dia põe quem estava no cartão em hora extra no dia seguinte ([ADR-0032](../decisions/ADR-0032-senioridade.md), [ADR-0063](../decisions/ADR-0063-avisos-no-canto-hora-extra-automatica-e-moral-por-pessoa.md)).
2. **Riscos:** atraso e bug da entrega, com a chance ajustada por senioridade, energia, porte e IA ([ADR-0019](../decisions/ADR-0019-atraso-de-etapa-e-bug-depois-da-entrega-por-dificu.md), [ADR-0037](../decisions/ADR-0037-ia-no-desenvolvimento.md)).
3. **Stamina:** quem trabalhou perde, quem descansou recupera ([ADR-0033](../decisions/ADR-0033-stamina-e-hora-extra.md)).
4. **Custos:** salários + licenças de IA (sem juros desde a beta.76) ([ADR-0035](../decisions/ADR-0035-salario-e-custo-do-dia.md), [ADR-0025](../decisions/ADR-0025-banco-emprestimo-e-juros.md)).
5. **Moral:** saiu na beta.76 ([ADR-0102](../decisions/ADR-0102-menos-e-mais-sem-banco-sem-moral.md)); o rendimento é a média da energia com o foco fixo da equipe.
6. **Dia organizado, contratempos, prazos críticos, eventos** (regras atuais).

## Onde cada parte mora
| Parte | Assembly / pasta | Fase |
|---|---|---|
| `Board`, `Column`, `Card`, `RuleEngine` | `Gameplay/` (atual) | — |
| Resolução do dia, risco, eventos, pontuação (divisão do `GameState`) | `Gameplay/` | 3 |
| `Developer`, `TeamState`, `SeniorityDef`, `TeamDef` | `Gameplay/Team/` | 6–7 |
| `Company`, `Campaign`, `Client`, `ProjectOffer`, `OfferGenerator`, `Contract`, `Bank`, `Loan`, `Ranking` | `Gameplay/Campaign/` | 8 |
| `History`, `MatchSummary`, `Achievement` | `Gameplay/Progress/` | 5 |
| `IStorage`, `WebStorage` (localStorage), `FileStorage`, `SaveService` | `Core/Storage/` | 5 |
| `DialogueBox`, `DevMenu`, `DaySummaryOverlay`, `OfficeScreen`, `HistoryScreen`, `CreditsScreen` | `UI/` | 5–11 |

## Dados de configuração novos
| Dado | Contém | Onde |
|---|---|---|
| `TeamDef` (na fase) | devs iniciais, especialidade, senioridade | `PhaseDefinition.team` |
| `SeniorityDef` ×3 | saída, complexidade máxima, risco, salário | `CampaignDef` por dificuldade |
| `CampaignDef` | caixa inicial, juros, salários, metas, catálogo de projetos e clientes | novo ScriptableObject |
| `ProjectDef` | cliente, colunas, cartões, conceito, faixa de preço | um por projeto da curva |

## Testes previstos por módulo
| Módulo | Testes |
|---|---|
| Modo clássico | golden master igual antes e depois de cada fase |
| Team | atribuição respeita WIP; cartão sem dev não anda; saída por senioridade; troca de cartão custa meio dia; especialidade fora da área rende menos |
| Energia/salário (sem moral desde a beta.76) | perda e recuperação; limites 0–100; efeito na saída e no risco; custo do dia = soma dos salários |
| Campaign | mural com 3 faixas; previsão bate com o throughput; sinal, pagamento parcial, devolução e multa; juros diários; falência; ranking |
| Progress/Storage | save e load mantêm o estado; versão do save; histórico acumula; conquista desbloqueia uma vez |
