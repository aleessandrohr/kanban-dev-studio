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
                int missing = Array.FindAll(Def.cards, card => !IsAcceptedForContract(Board.Find(card.id))).Length;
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

        static int ProjectStars(GameResult result)
        {
            int scope = Math.Max(result.ContractCards, 1);
            if (result.Reason != EndReason.AllDelivered || result.Score < 70 * scope) return 0;
            if (result.Score < 120 * scope) return 1;
            return result.Score >= 180 * scope && result.Medals.Count > 0 && result.MedalsEarned == result.Medals.Count ? 3 : 2;
        }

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
                DaysUsed = IsWeekly ? DaysPlayed : Math.Min(Day, Def.totalDays),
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
                MilestonePaid = MilestonePaid()
            };

            if (Def.progressiveContracts)
            {
                if (Milestones.Count > 0 && Milestones[0].Closed)
                {
                    r.MilestonePaidWeek = Milestones[0].ClosedDay;
                    r.MilestoneName = Milestones[0].Def.name;
                }
                foreach (var card in Def.cards)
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

            if (Def.projectResults || partial) r.Stars = partial ? 0 : ProjectStars(r);

            if (HasTeam)
                foreach (var d in Team.Members)
                {
                    r.StagesByDeveloper[d.Id] = d.StagesDone;
                    r.XpByDeveloper[d.Id] = d.XpEarned;
                    if (UsesWeeklyAvailability) r.Wellbeing.Add(new DeveloperWellbeing
                    {
                        id = d.Id, stamina = d.Stamina, morale = d.Morale,
                        vacationStartsIn = d.VacationStartsIn, vacationWeeksLeft = d.VacationDaysLeft, bugs = d.BugCount,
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
            foreach (var col in Board.Columns) r.FlowColumns.Add(col.Def.shortTitle);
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
