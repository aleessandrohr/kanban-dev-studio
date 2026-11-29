using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    public enum GamePhase
    {
        Briefing,
        Playing,
        Event,
        Result,
        PhaseAccepted,
        BetweenPhases,
        DeadlineReview
    }

    public enum EndReason
    {
        None,
        AllDelivered,
        OutOfDays,
        OutOfBudget
    }

    /// <summary>O que aconteceu numa tentativa de mover um cartão.</summary>
    public class MoveOutcome
    {
        public Card Card;
        public int From;
        public int To;
        public MoveCheck Check;
        public int ScoreDelta;
        public int BudgetDelta;
        public bool Delivered;
        public bool FastCycle;
        /// <summary>Movimentos certos seguidos, contando este.</summary>
        public int Streak;
        /// <summary>Parte de <see cref="ScoreDelta"/> que veio do ritmo.</summary>
        public int StreakBonus;
        /// <summary>Bug que esta entrega colocou no Backlog.</summary>
        public Card NewBug;
    }

    public class ActiveEvent
    {
        public EventDef Def;
        public Card Target;
        public string ProjectName;

        public string Description => (Def.description ?? "").Replace("{project}", ProjectName ?? "").Replace("{card}", Target?.Title ?? "");
    }

    public class EventResolution
    {
        public ActiveEvent Event;
        public EventOptionDef Option;
        public string Explanation => Notice ?? Option.explanation;
        public string Notice;
    }

    [System.Serializable]
    public class DeveloperWellbeing
    {
        public string id;
        public int stamina;
        public int vacationStartsIn;
        public int vacationWeeksLeft;
        public bool absentLastWeek;
    }

    public class DayReport
    {
        public int Day;
        public int Cost;
        /// <summary>Campanha: juros do dia sobre a dívida do banco (ADR-0025).</summary>
        public int Interest;
        /// <summary>Cartões que terminaram o trabalho de uma coluna neste dia.</summary>
        public readonly List<Card> Finished = new List<Card>();
        public int Progressed;
        public readonly List<Card> PartialWork = new List<Card>();
        /// <summary>Cartões que já tinham terminado a etapa e podiam avançar, mas ficaram parados.</summary>
        public readonly List<Card> Waiting = new List<Card>();
        /// <summary>Cartões que deviam terminar a etapa hoje e não terminaram.</summary>
        public readonly List<Card> Delayed = new List<Card>();
        /// <summary>Modo com equipe: cartões em trabalho que ficaram sem ninguém hoje.</summary>
        public readonly List<Card> Unstaffed = new List<Card>();
        public int Errors;
        /// <summary>Contratempos sorteados ao virar o dia e prazos críticos perdidos.</summary>
        public readonly List<SetbackResult> Setbacks = new List<SetbackResult>();
        /// <summary>Campanha (ADR-0106): falas da equipe e do cliente que nasceram do quadro nesta semana.</summary>
        public readonly List<TeamVoice> Voices = new List<TeamVoice>();
        /// <summary>Sem erro, com a equipe trabalhando e sem cartão pronto esquecido.</summary>
        public bool Organized;
        public int Bonus;
        /// <summary>Modo com equipe (ADR-0062): cartões que travaram hoje por depender de outro ainda não desenvolvido.</summary>
        public readonly List<Card> Blocked = new List<Card>();
        /// <summary>Cartões travados que destravaram hoje (a dependência ficou pronta).</summary>
        public readonly List<Card> Unblocked = new List<Card>();
        /// <summary>XP ganho hoje, uma linha por pessoa e etapa concluída (ADR-0065).</summary>
        public readonly List<XpGain> Xp = new List<XpGain>();
        /// <summary>Quem ficou pronto para promover hoje (passou do XP do próximo nível, contando a carreira).</summary>
        public readonly List<Developer> ReadyToPromote = new List<Developer>();
        /// <summary>Cartões que o QA reprovou hoje (ADR-0064).</summary>
        public readonly List<Card> Rejected = new List<Card>();
        /// <summary>Cartões reprovados que voltaram para Desenvolvimento hoje.</summary>
        public readonly List<Card> Returned = new List<Card>();
        /// <summary>Quem ficou exausto hoje (passou do cansaço para a exaustão).</summary>
        public readonly List<Developer> Exhausted = new List<Developer>();
        /// <summary>Quem atrasou hoje e entra em hora extra amanhã para terminar (ADR-0063).</summary>
        public readonly List<Developer> Overtime = new List<Developer>();
        /// <summary>Quem não vem amanhã, sem aviso.</summary>
        public readonly List<Developer> Absent = new List<Developer>();
        /// <summary>Férias marcadas hoje (começam em alguns dias), começando amanhã e terminando hoje.</summary>
        public readonly List<Developer> VacationBooked = new List<Developer>();
        public readonly List<Developer> VacationStarts = new List<Developer>();
        public readonly List<Developer> VacationEnded = new List<Developer>();
        /// <summary>Quem terminou o próprio cartão e ajudou no de um colega nesta semana (beta.72).</summary>
        public readonly List<GameState.WeeklyHelp> Helps = new List<GameState.WeeklyHelp>();
    }

    /// <summary>XP de uma etapa concluída por uma pessoa (ADR-0065): o quadro anima "+XP" sobre ela.</summary>
    public class XpGain
    {
        public Developer Developer;
        public Card Card;
        public int Amount;
    }

    public class SetbackResult
    {
        public string Title;
        public string Text;
        public Card Card;
    }

    public class ConceptResult
    {
        public Concept Concept;
        public ConceptTally Tally;
        public string Verdict;
    }

    public class GameResult
    {
        public readonly List<DeveloperWellbeing> Wellbeing = new List<DeveloperWellbeing>();
        public bool Weekly;
        public string PhaseId;
        public Difficulty Difficulty;
        public int Seed;
        public int Setbacks;
        public int Delays;
        public int NewBugs;
        public EndReason Reason;
        public int Score;
        public int Stars;
        public int Delivered;
        public int TotalCards;
        public int DaysUsed;
        public int BudgetLeft;
        /// <summary>Marcos (ADR-0076): o que os marcos fechados renderam do contrato e o que já entrou no caixa durante o projeto.</summary>
        public bool HasMilestones;
        public int MilestoneEarned;
        public int MilestonePaid;
        public int ContractCards, ContractDelivered, MilestoneCards, MilestoneDelivered;
        public bool OriginalDeadlineMissed;
        public int ExtensionWeeks, DeadlineFine, AcceptedContractValue;
        /// <summary>Aditivos de escopo (beta.67): pedidos urgentes que o cliente acrescentou ao contrato e o valor que somaram.</summary>
        public int ScopeAddedValue, ScopeAddedCards;
        public int MilestonePaidWeek;
        public string MilestoneName;
        public double AverageCycleTime;
        public int HintsUsed;
        public int Errors;
        public int ValidMoves;
        public int TargetCycleTime;
        public int BestStreak;
        public int OrganizedDays;
        public int DaysPlayed;
        public int MedalBonus;
        public readonly List<ConceptResult> Concepts = new List<ConceptResult>();
        public readonly List<MedalResult> Medals = new List<MedalResult>();
        /// <summary>Etapas que cada pessoa ajudou a terminar, por id (XP da campanha, ADR-0051).</summary>
        public readonly Dictionary<string, int> StagesByDeveloper = new Dictionary<string, int>();
        /// <summary>XP que cada pessoa ganhou nas etapas, por id, já com mentoria e ferramentas (ADR-0065).</summary>
        public readonly Dictionary<string, int> XpByDeveloper = new Dictionary<string, int>();
        /// <summary>O que as ferramentas da empresa renderam (ADR-0056).</summary>
        public ToolReport Tools = new ToolReport();
        /// <summary>Cartões por coluna no fim de cada dia (diagrama de fluxo cumulativo) e o nome curto das colunas.</summary>
        public readonly List<int[]> Flow = new List<int[]>();
        public readonly List<string> FlowColumns = new List<string>();
        /// <summary>Quais colunas do fluxo são filas (beta.71): o acúmulo numa fila aponta a etapa seguinte como gargalo.</summary>
        public bool FlowReviewRecorded;
        public int WeeksWithoutBoardErrors, DependencyBlockedWeeks, BottleneckWeeks;
        public string ObservedBottleneck;
        public readonly List<bool> FlowQueues = new List<bool>();
        /// <summary>Ajustes que o cliente pediu na revisão do Pronto (beta.71).</summary>
        public int ClientReviews;
        /// <summary>Campanha (ADR-0106): eventos que envolveram o cliente, a soma da relação nas escolhas e o prazo em semanas.</summary>
        public int ClientEvents, ClientRelation, DeadlineDays;
        /// <summary>Campanha (ADR-0106): a nota do cliente na entrega; as estrelas vêm dela. Nulo fora da campanha.</summary>
        public ClientRating Rating;
        /// <summary>Decisões de evento do projeto, na ordem (beta.71): semana, o que aconteceu → a escolha, e se foi boa.</summary>
        public readonly List<ProjectEvent> Events = new List<ProjectEvent>();

        public int MedalsEarned
        {
            get
            {
                int n = 0;
                foreach (var m in Medals) if (m.Earned) n++;
                return n;
            }
        }

        public string ReasonText
        {
            get
            {
                switch (Reason)
                {
                    case EndReason.AllDelivered: return GameText.Get("resultado.game_results.todos_os_cartoes_entregues");
                    case EndReason.OutOfDays: return GameText.Get("resultado.game_results.prazo_encerrado");
                    case EndReason.OutOfBudget: return GameText.Get("resultado.game_results.orcamento_esgotado");
                    default: return "";
                }
            }
        }
    }
}
