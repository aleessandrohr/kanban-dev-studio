using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Máquina de estados da fase: Briefing → Jogando (⇄ Evento) → Resultado.
    /// Controla dia, orçamento e pontuação. A UI escuta os eventos C# e chama os métodos públicos.
    /// Dividida por assunto: movimentos (este arquivo), fim do dia (<c>GameState.Day</c>),
    /// riscos (<c>GameState.Risk</c>), eventos (<c>GameState.Events</c>) e resultado (<c>GameState.Result</c>).
    /// </summary>
    public partial class GameState
    {
        public readonly PhaseDefinition Def;
        public readonly RuleEngine Rules = new RuleEngine();

        readonly HashSet<string> firedEvents = new HashSet<string>();
        Random rng;
        int nextBug;
        int newBugs;
        int errorsToday;

        public Board Board { get; private set; }
        public FeedbackLog Log { get; private set; }
        public GamePhase Phase { get; private set; }
        public int Day { get; private set; }
        public int Budget { get; private set; }
        public int Score { get; private set; }
        public ActiveEvent PendingEvent { get; private set; }
        public EndReason EndReason { get; private set; }
        public GameResult Result { get; private set; }

        // Recompensas por organização (Rewards).
        public int Streak { get; private set; }
        public int BestStreak { get; private set; }
        public int OrganizedDays { get; private set; }
        public int DaysPlayed { get; private set; }
        public List<MedalResult> Medals { get; private set; } = new List<MedalResult>();
        public int StreakTier => Rewards.StreakTier(Def.scoring, Streak);

        /// <summary>Semente dos sorteios desta partida (registrada no JSON).</summary>
        public int Seed { get; private set; }

        public bool CanAct => Phase == GamePhase.Playing;
        public bool IsWeekly => Def.weekly;
        bool CanAddContractCard => !Def.progressiveContracts || Board.CardCount - Board.DeliveredCount < OfficeContent.MaxActiveWeeklyCards;

        public bool IsFinalWeekDelivery => IsWeekly && DaysPlayed >= FinalDeadline;
        public int TotalCards => Board.CardCount + (Def.sequentialDelivery && ContractPhaseIndex == 1
            ? Array.FindAll(Def.cards, card => card.milestone == 0).Length : 0);
        public bool CanPlanRest => CanAct || Phase == GamePhase.BetweenPhases;
        public int HintsUsed => Log.HintsUsed;

        // Métricas para o HUD (Q5).
        public double AverageCycleTime => Board.AverageCycleTime;
        public int Delivered => Board.DeliveredCount;
        public double Throughput => Day <= 1 ? Board.DeliveredCount : (double)Board.DeliveredCount / (Day - 1);

        public event Action Changed;
        public event Action<MoveOutcome> MoveResolved;
        public event Action<ActiveEvent> EventRaised;
        public event Action<EventResolution> EventResolved;
        public event Action<DayReport> DayEnded;
        public event Action<GameResult> Ended;
        public event Action<string> HintShown;

        public GameState(PhaseDefinition def)
        {
            Def = def ?? throw new ArgumentNullException(nameof(def));
            Reset();
        }

        /// <summary>Recomeça a fase do zero ("Jogar de novo").</summary>
        public void Reset()
        {
            weekDependencyWarnings.Clear();
            queueWeeksByColumn.Clear();
            weeksWithoutBoardErrors = dependencyBlockedWeeks = lastDependencyBlockedWeek = 0;
            journal.Clear();
            Board = new Board(Def.columns);
            ContractPhaseIndex = 1;
            foreach (var c in Def.cards)
                if (!Def.sequentialDelivery || c.milestone == 1) Board.Add(c, 0);

            Log = new FeedbackLog();
            Phase = GamePhase.Briefing;
            Day = 1;
            Budget = Def.startBudget;
            Score = 0;
            PendingEvent = null;
            ExtensionWeeks = DeadlineFine = 0;
            OriginalDeadlineMissed = false;
            EndReason = EndReason.None;
            Result = null;
            Streak = BestStreak = OrganizedDays = DaysPlayed = errorsToday = 0;
            Medals = new List<MedalResult>();
            Seed = Def.seed != 0 ? Def.seed : Math.Max(1, Environment.TickCount & int.MaxValue);
            rng = new Random(Seed);
            ResetLeave();
            nextBug = newBugs = clientReviews = 0;
            ClientEvents = ClientRelation = 0;
            AiBugs = 0;
            firedEvents.Clear();
            nextDecisionEventWeek = 1;
            ClearScopeAdditions();
            ResetCampaignEvents();
            CreateTeam();
            ResetMilestones();

            Changed?.Invoke();
        }

        public void Begin()
        {
            Record("begin");
            if (Phase != GamePhase.Briefing) return;

            Phase = GamePhase.Playing;
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Start, Message = Def.id });
            RevealWeeklyAbsence();
            StaffNow();
            CheckEvents();

            Changed?.Invoke();
        }

        /// <summary>Valida sem aplicar: usada para destacar a coluna durante o arrasto.</summary>
        public MoveCheck Preview(string cardId, int to) => Rules.Validate(Board, Board.Find(cardId), to, Def.progressiveContracts, Def.weeklyFlow ? IsDependencyMet : (Func<Card, bool>)null);

        public MoveOutcome TryMove(string cardId, int to, int index = -1)
        {
            if (index < 0) Record("move", cardId, to);
            else Record("move", cardId, to, index);
            if (!CanAct) return null;

            var card = Board.Find(cardId);
            var check = Preview(cardId, to);
            var outcome = new MoveOutcome { Card = card, From = card?.ColumnIndex ?? -1, To = to, Check = check };
            if (check.IsNeutral) return outcome;

            if (check.Ok) ApplyValidMove(outcome, index);
            else ApplyMoveError(outcome);

            Changed?.Invoke();
            return outcome;
        }

        /// <summary>Dica contextual (Q7). Cada uso é contado e aparece na tela final.</summary>
        public string RequestHint() => RequestHint(false);

        string RequestHint(bool replay)
        {
            if (Phase != GamePhase.Playing && !(replay && Phase == GamePhase.Event)) return null;
            Record("hint");

            var hint = HintAdvisor.Next(this);
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Hint, Message = hint });

            HintShown?.Invoke(hint);
            Changed?.Invoke();
            return hint;
        }

        void ApplyMoveError(MoveOutcome outcome)
        {
            var s = Def.scoring;
            outcome.ScoreDelta = s.moveError;
            bool dependency = Def.weeklyPlanning && outcome.Check.Error == MoveError.DependencyPending;
            outcome.BudgetDelta = dependency ? 0 : s.moveErrorBudget;
            Score += outcome.ScoreDelta;
            Budget += outcome.BudgetDelta;
            Streak = 0;
            errorsToday++;
            Log.Add(new LogEntry
            {
                Day = Day, Kind = LogKind.Error, HasConcept = true, Concept = outcome.Check.Concept, Outcome = OutcomeKind.Wrong,
                CardId = outcome.Card.Id, Title = outcome.Check.Title, Message = outcome.Check.Explanation,
                ScoreDelta = outcome.ScoreDelta, BudgetDelta = outcome.BudgetDelta
            });

            MoveResolved?.Invoke(outcome);
            if (IsBroke()) Finish(EndReason.OutOfBudget);
        }

        void ApplyValidMove(MoveOutcome outcome, int index)
        {
            // Movimento
            var card = outcome.Card;
            bool reorganizing = Def.weeklyFlow && (outcome.To < outcome.From || outcome.To <= card.FurthestColumn);
            Board.Move(card, outcome.To, index);
            card.FurthestColumn = System.Math.Max(card.FurthestColumn, outcome.To);
            var dst = Board.Columns[outcome.To];
            if (dst.Kind == ColumnKind.Work && card.StartDay < 0) card.StartDay = Day;
            UpdateStaffing(card, Board.Columns[outcome.From]);
            StaffNow();

            if (reorganizing)
            {
                outcome.Streak = Streak;
                Log.Add(new LogEntry { Day = Day, Kind = LogKind.Info, CardId = card.Id, Title = outcome.Check.Title, Message = outcome.Check.Explanation });
                MoveResolved?.Invoke(outcome);
                return;
            }

            // Pontos
            int delta = Def.scoring.validMove;
            if (dst.Kind == ColumnKind.Done) delta += Deliver(card, outcome);
            Streak++;
            if (Streak > BestStreak) BestStreak = Streak;
            outcome.Streak = Streak;
            outcome.StreakBonus = Rewards.StreakBonus(Def.scoring, Streak);
            delta += outcome.StreakBonus;
            outcome.ScoreDelta = delta;
            Score += delta;
            Log.Add(new LogEntry
            {
                Day = Day, Kind = outcome.Delivered ? LogKind.Delivery : LogKind.Move, HasConcept = true,
                Concept = outcome.Check.Concept, Outcome = OutcomeKind.Correct,
                CardId = card.Id, Title = outcome.Check.Title, Message = outcome.Check.Explanation, ScoreDelta = delta
            });
            if (outcome.Delivered)
            {
                outcome.NewBug = RollNewBug(card);
                CountAiBug(card, outcome.NewBug);
            }

            // Avisos
            MoveResolved?.Invoke(outcome);
            // Com a revisão aberta, a partida só pode fechar depois da decisão (ChooseOption).
            if (TryClientReview(card, dst)) return;
            CheckMilestones();
            CheckContractCompletion();
        }

        /// <summary>Marca a entrega e devolve os pontos dela (conserto de bug não vale entrega).</summary>
        int Deliver(Card card, MoveOutcome outcome)
        {
            card.DoneDay = Day;
            if (card.StartDay < 0) card.StartDay = Day;
            outcome.Delivered = true;
            if (card.Def.rework) return 0;

            var s = Def.scoring;
            int bonus = s.cardDelivered;
            if (card.IsCritical && !card.MissedDue) bonus += s.criticalOnTime;
            if (card.CycleTime <= Def.targetCycleTime)
            {
                outcome.FastCycle = true;
                bonus += s.fastCycleBonus;
            }
            return bonus;
        }
    }
}
