using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    public enum GamePhase
    {
        Briefing,
        Playing,
        Event,
        Result
    }

    public enum EndReason
    {
        None,
        AllDelivered,
        OutOfDays,
        OutOfBudget
    }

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

        public string Description => Target != null ? Def.description.Replace("{card}", Target.Title) : Def.description;
    }

    public class EventResolution
    {
        public ActiveEvent Event;
        public EventOptionDef Option;
        public string Explanation => Option.explanation;
    }

    public class DayReport
    {
        public int Day;
        public int Cost;
        /// <summary>Cartões que terminaram o trabalho de uma coluna neste dia.</summary>
        public readonly List<Card> Finished = new List<Card>();
        public int Progressed;
        /// <summary>Cartões que já tinham terminado a etapa e podiam avançar, mas ficaram parados.</summary>
        public readonly List<Card> Waiting = new List<Card>();
        /// <summary>Cartões que deviam terminar a etapa hoje e não terminaram.</summary>
        public readonly List<Card> Delayed = new List<Card>();
        public int Errors;
        /// <summary>Contratempos sorteados ao virar o dia e prazos críticos perdidos.</summary>
        public readonly List<SetbackResult> Setbacks = new List<SetbackResult>();
        /// <summary>Sem erro, com a equipe trabalhando e sem cartão pronto esquecido.</summary>
        public bool Organized;
        public int Bonus;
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
                    case EndReason.AllDelivered: return "Todos os cartões entregues";
                    case EndReason.OutOfDays: return "Prazo encerrado";
                    case EndReason.OutOfBudget: return "Orçamento esgotado";
                    default: return "";
                }
            }
        }
    }

    /// <summary>
    /// Máquina de estados da fase: Briefing → Jogando (⇄ Evento) → Resultado.
    /// Controla dia, orçamento e pontuação. A UI escuta os eventos C# e chama os métodos públicos.
    /// </summary>
    public class GameState
    {
        public readonly PhaseDefinition Def;
        public readonly RuleEngine Rules = new RuleEngine();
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
        int errorsToday;

        /// <summary>Semente dos sorteios desta partida (registrada no JSON).</summary>
        public int Seed { get; private set; }
        Random rng;
        int nextBug;
        int newBugs;

        readonly HashSet<string> firedEvents = new HashSet<string>();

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
            Board = new Board(Def.columns);
            foreach (var c in Def.cards) Board.Add(c, 0);
            Log = new FeedbackLog();
            Phase = GamePhase.Briefing;
            Day = 1;
            Budget = Def.startBudget;
            Score = 0;
            PendingEvent = null;
            EndReason = EndReason.None;
            Result = null;
            Streak = BestStreak = OrganizedDays = DaysPlayed = errorsToday = 0;
            Medals = new List<MedalResult>();
            Seed = Def.seed != 0 ? Def.seed : Math.Max(1, Environment.TickCount & int.MaxValue);
            rng = new Random(Seed);
            nextBug = newBugs = 0;
            firedEvents.Clear();
            Changed?.Invoke();
        }

        public void Begin()
        {
            if (Phase != GamePhase.Briefing) return;
            Phase = GamePhase.Playing;
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Start, Message = Def.id });
            CheckEvents();
            Changed?.Invoke();
        }

        public bool CanAct => Phase == GamePhase.Playing;
        public int TotalCards => Board.CardCount;
        public int HintsUsed => Log.HintsUsed;

        /// <summary>Valida sem aplicar: usada para destacar a coluna durante o arrasto.</summary>
        public MoveCheck Preview(string cardId, int to) => Rules.Validate(Board, Board.Find(cardId), to);

        public MoveOutcome TryMove(string cardId, int to)
        {
            if (!CanAct) return null;
            var card = Board.Find(cardId);
            var check = Rules.Validate(Board, card, to);
            var outcome = new MoveOutcome { Card = card, From = card?.ColumnIndex ?? -1, To = to, Check = check };
            if (check.IsNeutral) return outcome;

            var s = Def.scoring;
            if (!check.Ok)
            {
                outcome.ScoreDelta = s.moveError;
                outcome.BudgetDelta = s.moveErrorBudget;
                Score += s.moveError;
                Budget += s.moveErrorBudget;
                Streak = 0;
                errorsToday++;
                Log.Add(new LogEntry
                {
                    Day = Day, Kind = LogKind.Error, HasConcept = true, Concept = check.Concept, Outcome = OutcomeKind.Wrong,
                    CardId = card.Id, Title = check.Title, Message = check.Explanation,
                    ScoreDelta = s.moveError, BudgetDelta = s.moveErrorBudget
                });
                MoveResolved?.Invoke(outcome);
                if (Budget <= 0) Finish(EndReason.OutOfBudget);
                Changed?.Invoke();
                return outcome;
            }

            Board.Move(card, to);
            var dst = Board.Columns[to];
            if (dst.Kind == ColumnKind.Work && card.StartDay < 0) card.StartDay = Day;
            int delta = s.validMove;
            if (dst.Kind == ColumnKind.Done)
            {
                card.DoneDay = Day;
                if (card.StartDay < 0) card.StartDay = Day;
                outcome.Delivered = true;
                if (!card.Def.rework)
                {
                    delta += s.cardDelivered;
                    if (card.IsCritical && !card.MissedDue) delta += s.criticalOnTime;
                    if (card.CycleTime <= Def.targetCycleTime)
                    {
                        outcome.FastCycle = true;
                        delta += s.fastCycleBonus;
                    }
                }
            }
            Streak++;
            if (Streak > BestStreak) BestStreak = Streak;
            outcome.Streak = Streak;
            outcome.StreakBonus = Rewards.StreakBonus(s, Streak);
            delta += outcome.StreakBonus;
            outcome.ScoreDelta = delta;
            Score += delta;
            Log.Add(new LogEntry
            {
                Day = Day, Kind = outcome.Delivered ? LogKind.Delivery : LogKind.Move, HasConcept = true,
                Concept = check.Concept, Outcome = OutcomeKind.Correct,
                CardId = card.Id, Title = check.Title, Message = check.Explanation, ScoreDelta = delta
            });
            if (outcome.Delivered) outcome.NewBug = RollNewBug(card);
            MoveResolved?.Invoke(outcome);
            if (Board.AllDelivered) Finish(EndReason.AllDelivered);
            Changed?.Invoke();
            return outcome;
        }

        /// <summary>Encerra o dia: a equipe trabalha nos cartões das colunas de trabalho, o custo diário é pago.</summary>
        public DayReport EndDay()
        {
            if (!CanAct) return null;
            var report = new DayReport { Day = Day, Cost = Def.dailyCost, Errors = errorsToday };
            // Antes de trabalhar: algum cartão pronto podia ter sido puxado e ficou esquecido?
            foreach (var col in Board.Columns)
            {
                if (col.Kind != ColumnKind.Work || col.Index + 1 >= Board.Columns.Count) continue;
                foreach (var card in col.Cards)
                    if (card.Remaining[col.WorkStage] == 0 && Rules.Validate(Board, card, col.Index + 1).Ok)
                        report.Waiting.Add(card);
            }
            foreach (var col in Board.Columns)
            {
                if (col.Kind != ColumnKind.Work) continue;
                if (col.Stopped) { col.Stopped = false; continue; }
                foreach (var card in col.Cards)
                {
                    if (card.Remaining[col.WorkStage] <= 0) continue;
                    if (RollDelay(card, col))
                    {
                        report.Delayed.Add(card);
                        continue;
                    }
                    card.Delayed = false;
                    card.Remaining[col.WorkStage]--;
                    report.Progressed++;
                    if (card.Remaining[col.WorkStage] == 0) report.Finished.Add(card);
                }
            }
            Budget -= Def.dailyCost;
            Log.Add(new LogEntry
            {
                Day = Day, Kind = LogKind.Day, BudgetDelta = -Def.dailyCost,
                Message = $"Dia {Day} encerrado: {report.Progressed} dia(s) de trabalho, {report.Finished.Count} etapa(s) concluída(s)."
            });
            DaysPlayed++;
            // A etapa atrasada também foi dia de trabalho: azar não tira o dia organizado.
            report.Organized = errorsToday == 0 && report.Progressed + report.Delayed.Count > 0 && report.Waiting.Count == 0;
            if (report.Organized)
            {
                OrganizedDays++;
                report.Bonus = Def.scoring.organizedDay;
                Score += report.Bonus;
                Log.Add(new LogEntry { Day = Day, Kind = LogKind.Reward, Title = "dia_organizado", Message = "Dia organizado.", ScoreDelta = report.Bonus });
            }
            errorsToday = 0;
            Day++;
            if (report.Delayed.Count > 0)
                report.Setbacks.Add(new SetbackResult { Title = "ATRASO", Text = DelayText(report.Delayed) });
            CheckCriticalDeadlines(report);
            RollSetbacks(report);
            DayEnded?.Invoke(report);

            if (Budget <= 0) Finish(EndReason.OutOfBudget);
            else if (Day > Def.totalDays) Finish(EndReason.OutOfDays);
            else CheckEvents();
            Changed?.Invoke();
            return report;
        }

        /// <summary>Sorteia se o cartão, no último dia da etapa, deixa de terminar hoje.</summary>
        bool RollDelay(Card card, Column col)
        {
            if (card.Remaining[col.WorkStage] != 1 || Def.risk == null || rng.NextDouble() >= Def.risk.delayChance) return false;
            card.Delayed = true;
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Delay, CardId = card.Id, Title = "Atraso", Message = $"\"{card.Title}\" não terminou {col.Title} no dia previsto." });
            return true;
        }

        static string DelayText(List<Card> cards)
        {
            var ids = new List<string>();
            foreach (var c in cards) ids.Add(c.Id);
            return string.Join(", ", ids) + (cards.Count == 1 ? " não terminou hoje: falta 1 dia na etapa." : " não terminaram hoje: falta 1 dia na etapa.");
        }

        /// <summary>
        /// Sorteia se a entrega trouxe um bug novo, que vai para o topo do Backlog.
        /// Conserto de defeito não gera outro bug, senão o quadro poderia nunca fechar.
        /// </summary>
        Card RollNewBug(Card origin)
        {
            var risk = Def.risk;
            if (risk == null || origin.Def.kind == CardKind.Defeito || newBugs >= risk.maxBugs || rng.NextDouble() >= risk.bugChance) return null;
            newBugs++;
            var def = new CardDef("BG-" + newBugs.ToString("00"), "Bug em " + origin.Title, "Apareceu depois da entrega de " + origin.Id, CardKind.Defeito, 1, 1) { rework = true };
            var bug = Board.Add(def, 0, atTop: true);
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.NewBug, CardId = bug.Id, Title = "Bug novo", Message = $"A entrega de {origin.Id} gerou {bug.Id}." });
            return bug;
        }

        /// <summary>Cartão crítico que passou do prazo: multa uma vez e continua obrigatório.</summary>
        void CheckCriticalDeadlines(DayReport report)
        {
            var s = Def.scoring;
            foreach (var card in Board.AllCards)
            {
                if (!card.IsCritical || card.IsDelivered || card.MissedDue || card.DueDay < 0 || Day <= card.DueDay) continue;
                card.MissedDue = true;
                Score += s.criticalMissed;
                Budget += s.criticalMissedBudget;
                var text = $"\"{card.Title}\" passou do prazo em produção: {Math.Abs(s.criticalMissed)} pontos e multa de R$ {Math.Abs(s.criticalMissedBudget)}. Ele continua obrigatório.";
                Log.Add(new LogEntry
                {
                    Day = Day, Kind = LogKind.Setback, HasConcept = true, Concept = Concept.Priorizacao, Outcome = OutcomeKind.Wrong,
                    CardId = card.Id, Title = "Prazo crítico perdido", Message = text,
                    ScoreDelta = s.criticalMissed, BudgetDelta = s.criticalMissedBudget
                });
                report.Setbacks.Add(new SetbackResult { Title = "PRAZO CRÍTICO PERDIDO", Text = text, Card = card });
            }
        }

        /// <summary>Modo Pesadelo: sorteia os contratempos do dia. Nas outras dificuldades não há o que sortear.</summary>
        void RollSetbacks(DayReport report)
        {
            var defs = Def.setbacks;
            if (defs == null || defs.Length == 0) return;
            int total = 0;
            foreach (var d in defs) total += Math.Max(0, d.weight);
            for (int i = 0; i < Def.setbackRolls; i++)
            {
                if (rng.NextDouble() >= Def.setbackChance) continue;
                int pick = rng.Next(total);
                foreach (var d in defs)
                {
                    pick -= Math.Max(0, d.weight);
                    if (pick >= 0) continue;
                    var result = ApplySetback(d);
                    if (result != null) report.Setbacks.Add(result);
                    break;
                }
            }
        }

        /// <summary>Aplica um contratempo. Devolve null quando não há o que atingir (ex.: Testes vazio).</summary>
        SetbackResult ApplySetback(SetbackDef d)
        {
            Card card = null;
            int budget = 0;
            switch (d.kind)
            {
                case SetbackKind.BugInCard:
                case SetbackKind.TestRegression:
                {
                    var pool = new List<Card>();
                    foreach (var col in Board.Columns)
                    {
                        if (col.Kind != ColumnKind.Work) continue;
                        if (d.kind == SetbackKind.TestRegression && col != Board.LastWorkColumn) continue;
                        pool.AddRange(col.Cards);
                    }
                    if (pool.Count == 0) return null;
                    card = pool[rng.Next(pool.Count)];
                    card.AddWork(Board.Columns[card.ColumnIndex].WorkStage, d.amount);
                    break;
                }
                case SetbackKind.ColumnStop:
                {
                    int idx = Board.IndexOf(d.columnId);
                    if (idx < 0 || Board.Columns[idx].Count == 0) return null;
                    Board.Columns[idx].Stopped = true;
                    break;
                }
                case SetbackKind.BudgetHit:
                    budget = -d.amount;
                    Budget += budget;
                    break;
                case SetbackKind.NewBug:
                    if (Def.bugCards == null || nextBug >= Def.bugCards.Length) return null;
                    card = Board.Add(Def.bugCards[nextBug++], 0);
                    break;
            }
            var text = card != null ? d.text.Replace("{card}", card.Title) : d.text;
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Setback, CardId = card?.Id, Title = d.title, Message = text, BudgetDelta = budget });
            return new SetbackResult { Title = d.title, Text = text, Card = card };
        }

        void CheckEvents()
        {
            if (Def.events == null || Phase != GamePhase.Playing) return;
            foreach (var ev in Def.events)
            {
                if (ev == null || string.IsNullOrEmpty(ev.id) || firedEvents.Contains(ev.id) || ev.day > Day) continue;
                var target = Rules.PickTarget(Board, ev.target);
                if (ev.target != EventTarget.None && target == null) continue; // espera haver um cartão afetado
                firedEvents.Add(ev.id);
                PendingEvent = new ActiveEvent { Def = ev, Target = target };
                Phase = GamePhase.Event;
                EventRaised?.Invoke(PendingEvent);
                return;
            }
        }

        public EventResolution ChooseOption(int index)
        {
            if (Phase != GamePhase.Event || PendingEvent == null) return null;
            var ev = PendingEvent;
            if (index < 0 || index >= ev.Def.options.Length) return null;
            var opt = ev.Def.options[index];

            Rules.ApplyEffect(Board, ev.Def, opt, ev.Target);
            if (opt.effect == EventEffect.InjectCard && ev.Def.injectCard != null && ev.Def.injectCard.dueDays > 0)
            {
                var injected = Board.Find(ev.Def.injectCard.id);
                if (injected != null) injected.DueDay = Day + ev.Def.injectCard.dueDays;
            }
            Score += opt.scoreDelta;
            Budget += opt.budgetDelta;
            if (opt.outcome == OutcomeKind.Wrong) errorsToday++;
            Log.Add(new LogEntry
            {
                Day = Day, Kind = LogKind.Event, HasConcept = true, Concept = ev.Def.concept, Outcome = opt.outcome,
                CardId = ev.Target?.Id, Title = ev.Def.title + " → " + opt.label, Message = opt.explanation,
                ScoreDelta = opt.scoreDelta, BudgetDelta = opt.budgetDelta
            });
            PendingEvent = null;
            Phase = GamePhase.Playing;
            var res = new EventResolution { Event = ev, Option = opt };
            EventResolved?.Invoke(res);
            if (Budget <= 0) Finish(EndReason.OutOfBudget);
            else CheckEvents();
            Changed?.Invoke();
            return res;
        }

        /// <summary>Dica contextual (Q7). Cada uso é contado e aparece na tela final.</summary>
        public string RequestHint()
        {
            if (Phase != GamePhase.Playing && Phase != GamePhase.Event) return null;
            var hint = HintAdvisor.Next(this);
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Hint, Message = hint });
            HintShown?.Invoke(hint);
            Changed?.Invoke();
            return hint;
        }

        void Finish(EndReason reason)
        {
            if (Phase == GamePhase.Result) return;
            EndReason = reason;
            int bonus = 0;
            if (reason == EndReason.AllDelivered)
            {
                bonus = Math.Max(0, Def.scoring.bonusDeadlineDay - Day) * Def.scoring.dayLeftBonus;
                Score += bonus;
            }
            Phase = GamePhase.Result;
            PendingEvent = null;
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.End, Message = reason.ToString(), ScoreDelta = bonus });
            Medals = Rewards.Evaluate(this);
            foreach (var m in Medals)
            {
                if (!m.Earned) continue;
                Score += m.Bonus;
                Log.Add(new LogEntry { Day = Day, Kind = LogKind.Reward, Title = Rewards.Code(m.Medal), Message = "Medalha: " + m.Name + ".", ScoreDelta = m.Bonus });
            }
            Result = BuildResult();
            Ended?.Invoke(Result);
        }

        public GameResult BuildResult()
        {
            var r = new GameResult
            {
                PhaseId = Def.id,
                Difficulty = Def.difficulty,
                Seed = Seed,
                Setbacks = Log.Setbacks,
                Delays = Log.Delays,
                NewBugs = Log.NewBugs,
                Reason = EndReason,
                Score = Score,
                Stars = RuleEngine.Stars(Def, Score, EndReason),
                Delivered = Board.DeliveredCount,
                TotalCards = Board.CardCount,
                DaysUsed = Math.Min(Day, Def.totalDays),
                BudgetLeft = Budget,
                AverageCycleTime = Board.AverageCycleTime,
                HintsUsed = Log.HintsUsed,
                Errors = Log.Errors,
                ValidMoves = Log.ValidMoves,
                TargetCycleTime = Def.targetCycleTime,
                BestStreak = BestStreak,
                OrganizedDays = OrganizedDays,
                DaysPlayed = DaysPlayed
            };
            foreach (var m in Medals)
            {
                r.Medals.Add(m);
                if (m.Earned) r.MedalBonus += m.Bonus;
            }
            foreach (var c in Concepts.All)
            {
                var t = Log.Tally(c);
                r.Concepts.Add(new ConceptResult { Concept = c, Tally = t, Verdict = Verdict(c, t) });
            }
            return r;
        }

        static string Verdict(Concept c, ConceptTally t)
        {
            if (t.Total == 0) return "Não apareceu nesta partida.";
            if (t.Wrong == 0 && t.Partial == 0) return "Dominado.";
            if (t.Ratio >= 0.7) return "Bom, com deslizes. " + Concepts.Lesson(c);
            return "Revise: " + Concepts.Lesson(c);
        }

        // Métricas para o HUD (Q5).
        public double AverageCycleTime => Board.AverageCycleTime;
        public int Delivered => Board.DeliveredCount;
        public double Throughput => Day <= 1 ? Board.DeliveredCount : (double)Board.DeliveredCount / (Day - 1);
    }
}
