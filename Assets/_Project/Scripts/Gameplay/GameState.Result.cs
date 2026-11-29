using System;

namespace KanbanFactory.Gameplay
{
    // Fim da partida: bônus de prazo, medalhas e o resultado por conceito.
    public partial class GameState
    {
        void Finish(EndReason reason)
        {
            if (Phase == GamePhase.Result) return;

            // Bônus de prazo
            EndReason = reason;
            int bonus = 0;
            if (reason == EndReason.AllDelivered && !OriginalDeadlineMissed)
            {
                bonus = Math.Max(0, Def.scoring.bonusDeadlineDay - (IsWeekly ? DaysPlayed : Day)) * Def.scoring.dayLeftBonus;
                Score += bonus;
            }

            if (Def.projectResults && reason != EndReason.AllDelivered)
            {
                int missing = 0;
                foreach (var card in ContractCardDefs) if (!IsAcceptedForContract(Board.Find(card.id))) missing++;
                bonus = -200 * missing;
                Score += bonus;
            }

            Phase = GamePhase.Result;
            PendingEvent = null;
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.End, Message = reason.ToString(), ScoreDelta = bonus });

            // Medalhas
            Medals = Rewards.Evaluate(this);
            foreach (var m in Medals)
            {
                if (!m.Earned) continue;

                Score += m.Bonus;
                Log.Add(new LogEntry { Day = Day, Kind = LogKind.Reward, Title = Rewards.Code(m.Medal), Message = (GameText.Get("quadro.game_state_result.medalha") + " ") + m.Name + ".", ScoreDelta = m.Bonus });
            }

            // Avisos
            Result = BuildResult();
            Ended?.Invoke(Result);
        }

        public GameResult BuildResult() => BuildResult(false);

        public GameResult BuildPhaseResult() => Phase == GamePhase.PhaseAccepted ? BuildResult(true) : null;

        GameResult BuildResult(bool partial)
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
                TotalCards = TotalCards,
                Weekly = IsWeekly,
                OriginalDeadlineMissed = OriginalDeadlineMissed,
                ExtensionWeeks = ExtensionWeeks,
                DeadlineFine = DeadlineFine,
                AcceptedContractValue = OriginalDeadlineMissed ? AcceptedContractValue() : 0,
                DaysUsed = IsWeekly ? DaysPlayed : Math.Min(Day, ContractDeadline),
                BudgetLeft = Budget,
                AverageCycleTime = Board.AverageCycleTime,
                HintsUsed = Log.HintsUsed,
                Errors = Log.Errors,
                ValidMoves = Log.ValidMoves,
                TargetCycleTime = Def.targetCycleTime,
                BestStreak = BestStreak,
                OrganizedDays = OrganizedDays,
                DaysPlayed = DaysPlayed,
                HasMilestones = HasMilestones,
                MilestoneEarned = MilestoneEarned(),
                MilestonePaid = MilestonePaid(),
                ScopeAddedValue = ScopeAddedValue,
                ScopeAddedCards = scopeAdditions.Count
            };

            if (partial)
            {
                var progress = ContractProgress();
                r.Delivered = progress.PhaseAccepted;
                r.TotalCards = progress.PhaseTotal;
            }

            if (Def.progressiveContracts)
            {
                if (Milestones.Count > 0 && Milestones[0].Closed)
                {
                    r.MilestonePaidWeek = Milestones[0].ClosedDay;
                    r.MilestoneName = Milestones[0].Def.name;
                }
                foreach (var card in ContractCardDefs)
                {
                    bool delivered = IsAcceptedForContract(Board.Find(card.id));
                    r.ContractCards++;
                    if (delivered) r.ContractDelivered++;
                    if (card.milestone == 0) continue;
                    r.MilestoneCards++;
                    if (delivered) r.MilestoneDelivered++;
                }
            }

            if (Def.projectResults || partial)
            {
                int avoidableErrors = Log.Errors;
                foreach (var entry in Log.Entries)
                    if (entry.Kind == LogKind.Event && entry.HasConcept && entry.Outcome == OutcomeKind.Wrong)
                        avoidableErrors++;
                r.Errors = avoidableErrors;

            }

            foreach (var m in Medals)
            {
                r.Medals.Add(m);
                if (m.Earned) r.MedalBonus += m.Bonus;
            }

            r.ScopeAddedValue += contractValueDelta;
            r.ClientReviews = clientReviews;
            r.ClientEvents = ClientEvents;
            r.ClientRelation = ClientRelation;
            r.DeadlineDays = ContractDeadline;
            // ADR-0106: na campanha as estrelas são a nota do cliente (prazo, qualidade, comunicação e valor).
            if (Def.projectResults && !partial)
            {
                r.Rating = ClientRating.Of(r);
                r.Stars = r.Rating.stars;
            }
            else if (partial) r.Stars = 0;

            if (HasTeam)
                foreach (var d in Team.Members)
                {
                    r.StagesByDeveloper[d.Id] = d.StagesDone;
                    r.XpByDeveloper[d.Id] = d.XpEarned;
                    if (UsesWeeklyAvailability) r.Wellbeing.Add(new DeveloperWellbeing
                    {
                        id = d.Id, stamina = d.Stamina,
                        vacationStartsIn = d.VacationStartsIn, vacationWeeksLeft = d.VacationDaysLeft,
                        absentLastWeek = d.AbsentLastWeek
                    });
                }

            foreach (var c in Concepts.All)
            {
                var t = Log.Tally(c);
                r.Concepts.Add(new ConceptResult { Concept = c, Tally = t, Verdict = Verdict(c, t) });
            }

            r.Tools = ToolStats;
            r.Flow.AddRange(Flow);
            r.FlowReviewRecorded = Def.projectResults && DaysPlayed > 0;
            r.WeeksWithoutBoardErrors = weeksWithoutBoardErrors;
            r.DependencyBlockedWeeks = dependencyBlockedWeeks;
            foreach (var column in Board.Columns)
            {
                if (queueWeeksByColumn.TryGetValue(column.Index, out int weeks) && weeks >= 2 && weeks > r.BottleneckWeeks)
                {
                    r.BottleneckWeeks = weeks;
                    r.ObservedBottleneck = column.Title;
                }
            }
            r.ClientReviews = clientReviews;
            foreach (var entry in Log.Entries)
                if (entry.Kind == LogKind.Event)
                    r.Events.Add(new ProjectEvent { week = entry.Day, text = entry.Title, consequence = entry.Message, outcome = entry.HasConcept ? (int)entry.Outcome : -1 });
            foreach (var col in Board.Columns)
            {
                r.FlowColumns.Add(col.Def.shortTitle);
                r.FlowQueues.Add(col.Kind == ColumnKind.Queue);
            }
            return r;
        }

        static string Verdict(Concept c, ConceptTally t)
        {
            if (t.Total == 0) return GameText.Get("quadro.game_state_result.nao_apareceu_nesta_partida");
            if (t.Wrong == 0 && t.Partial == 0) return "Dominado.";
            if (t.Ratio >= 0.7) return (GameText.Get("quadro.game_state_result.bom_com_deslizes") + " ") + Concepts.Lesson(c);
            return (GameText.Get("quadro.game_state_result.revise") + " ") + Concepts.Lesson(c);
        }
    }
}
