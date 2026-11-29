using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    // Fim do dia: a equipe trabalha, o custo é pago e os imprevistos do dia seguinte são sorteados.
    public partial class GameState
    {
        readonly Dictionary<int, int> queueWeeksByColumn = new Dictionary<int, int>();
        int weeksWithoutBoardErrors, dependencyBlockedWeeks, lastDependencyBlockedWeek;

        void ObserveBoardWeek(DayReport report)
        {
            if (!Def.projectResults) return;
            if (report.Errors == 0) weeksWithoutBoardErrors++;
            foreach (var column in Board.Columns)
            {
                if (column.Kind != ColumnKind.Work || column.Index == 0 || !column.IsFull) continue;
                var previous = Board.Columns[column.Index - 1];
                if (previous.Kind != ColumnKind.Work && previous.Kind != ColumnKind.Queue) continue;
                if (!previous.Cards.Exists(c => (previous.Kind == ColumnKind.Queue || c.Remaining[previous.WorkStage] == 0)
                    && IsDependencyMet(c) && Preview(c.Id, column.Index).Error == MoveError.WipExceeded)) continue;
                queueWeeksByColumn.TryGetValue(column.Index, out int count);
                queueWeeksByColumn[column.Index] = count + 1;
            }
        }

        readonly HashSet<string> weekDependencyWarnings = new HashSet<string>();
        public event System.Action<Card, Card, int> WeekDependencyBlocked;

        /// <summary>Cartão numa coluna de trabalho esperando a dependência: com ele, a semana não fecha.</summary>
        public Card WorkWaitingForDependency()
        {
            foreach (var column in Board.Columns)
                if (column.Kind == ColumnKind.Work)
                    foreach (var card in column.Cards)
                        if (!IsDependencyMet(card)) return card;
            return null;
        }

        bool BlockWeekForDependency()
        {
            var card = WorkWaitingForDependency();
            if (card == null) return false;
            var prerequisite = Board.Find(card.Def.dependsOn);
            int penalty = 0;
            if (weekDependencyWarnings.Add(card.Id))
            {
                penalty = -25;
                Score += penalty;
                errorsToday++;
                Streak = 0;
                Log.Add(new LogEntry
                {
                    Day = Day, Kind = LogKind.Error, HasConcept = true, Concept = Concept.Impedimentos,
                    Outcome = OutcomeKind.Wrong, CardId = card.Id, ScoreDelta = penalty,
                    Title = GameText.Get("quadro.flow.week_blocked"),
                    Message = GameText.Format("quadro.flow.week_dependency", card.Title, prerequisite.Title, prerequisite.Id)
                });
            }
            if (lastDependencyBlockedWeek != Day)
            {
                lastDependencyBlockedWeek = Day;
                dependencyBlockedWeeks++;
            }
            WeekDependencyBlocked?.Invoke(card, prerequisite, penalty);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Encerra o dia: a equipe trabalha nos cartões das colunas de trabalho, o custo diário é pago.</summary>
        public DayReport EndDay()
        {
            if (!CanAct) return null;
            Record("end");
            if (IsFinalWeekDelivery)
            {
                CloseDeadline();
                return null;
            }
            if (Def.weeklyFlow && BlockWeekForDependency()) return null;

            // Com equipe, o custo do dia são os salários de hoje (com a hora extra de quem atrasou ontem).
            int cost = DailyCost;
            int overtime = WeeklyOvertimeCost;
            var report = new DayReport { Day = Day, Cost = cost, Errors = errorsToday };

            // Antes de trabalhar: algum cartão pronto podia ter sido puxado e ficou esquecido?
            ObserveBoardWeek(report);
            CollectWaitingCards(report);
            TrackWaitingCards(report);

            if (UsesWeeklyAvailability && HasTeam)
                foreach (var dev in Team.Members)
                    if (dev.HasPartialAbsence) report.Absent.Add(dev);

            // Trabalho do dia
            if (HasTeam) WorkColumnsWithTeam(report);
            else WorkColumns(report);
            Unblock(report);

            // Custo e recompensa
            Budget -= cost;
            Log.Add(new LogEntry
            {
                Day = Day, Kind = LogKind.Day, BudgetDelta = -cost,
                Message = GameText.Format(IsWeekly ? "quadro.week.closed_log" : "quadro.game_state_day.dia_n_encerrado_n_dia", Day, report.Progressed, report.Finished.Count)
            });
            if (overtime > 0)
                Log.Add(new LogEntry { Day = Day, Kind = LogKind.Info, Message = GameText.Format("quadro.week.overtime_charge", overtime.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"))) });
            DaysPlayed++;
            ScoreOrganizedDay(report);
            errorsToday = 0;
            weekDependencyWarnings.Clear();
            EndDayForTeam(report);
            RecordFlow();
            if (!IsFinalWeekDelivery) Day++;

            // Imprevistos
            if (report.Delayed.Count > 0)
                report.Setbacks.Add(new SetbackResult
                {
                    Title = GameText.Get("quadro.game_state_day.atraso"),
                    Text = UsesWeeklyAvailability
                        ? GameText.Format("quadro.week.delayed_work", string.Join(", ", report.Delayed.ConvertAll(card => card.Id)))
                        : DelayText(report.Delayed)
                });
            CheckCriticalDeadlines(report);
            RollSetbacks(report);

            ListenToTheTeam(report);

            // Avisos
            DayEnded?.Invoke(report);
            if (IsBroke()) Finish(EndReason.OutOfBudget);
            else if (Day > FinalDeadline) Finish(EndReason.OutOfDays);
            else if (!IsFinalWeekDelivery)
            {
                if (Phase == GamePhase.Playing) RevealWeeklyAbsence();
                CheckEvents();
            }
            if (Phase == GamePhase.Playing) StaffNow();
            Changed?.Invoke();
            return report;
        }

        void CollectWaitingCards(DayReport report)
        {
            foreach (var col in Board.Columns)
            {
                if (col.Kind != ColumnKind.Work || col.Index + 1 >= Board.Columns.Count) continue;

                foreach (var card in col.Cards)
                    if (card.Remaining[col.WorkStage] == 0 && Rules.Validate(Board, card, col.Index + 1).Ok)
                        report.Waiting.Add(card);
            }
        }

        void WorkColumns(DayReport report)
        {
            foreach (var col in Board.Columns)
            {
                if (col.Kind != ColumnKind.Work) continue;

                if (col.Stopped)
                {
                    col.Stopped = false;
                    continue;
                }

                foreach (var card in col.Cards)
                    WorkCard(card, col, report);
            }
        }

        void WorkCard(Card card, Column col, DayReport report)
        {
            if (card.Remaining[col.WorkStage] <= 0) return;

            if (RollDelay(card, col))
            {
                report.Delayed.Add(card);
                return;
            }

            card.Delayed = false;
            card.Remaining[col.WorkStage]--;
            report.Progressed++;
            if (card.Remaining[col.WorkStage] == 0) report.Finished.Add(card);
        }

        void ScoreOrganizedDay(DayReport report)
        {
            // A etapa atrasada também foi dia de trabalho: azar não tira o dia organizado.
            bool worked = report.Progressed + report.Delayed.Count > 0;
            // Com equipe, cartão começado e sem ninguém também desorganiza: é WIP sem capacidade.
            report.Organized = errorsToday == 0 && worked && report.Waiting.Count == 0 && report.Unstaffed.Count == 0;
            if (!report.Organized) return;

            OrganizedDays++;
            report.Bonus = Def.scoring.organizedDay;
            Score += report.Bonus;
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Reward, Title = "dia_organizado", Message = GameText.Get("quadro.game_state_day.dia_organizado"), ScoreDelta = report.Bonus });
        }

        /// <summary>Sorteia se o cartão, no último dia da etapa, deixa de terminar hoje.</summary>
        /// <summary>Na campanha (beta.72), o nível de quem faz a etapa muda a chance de atrasar: júnior mais, Tech Lead menos.</summary>
        double SeniorityDelayModifier(Card card)
        {
            if (!Def.progressiveContracts || !HasTeam) return 1.0;
            var owners = Team.On(card);
            return owners.Count == 0 ? 1.0 : Team.LevelOf(owners[0]).delayModifier;
        }

        bool RollDelay(Card card, Column col)
        {
            if (card.Remaining[col.WorkStage] != 1 || Def.risk == null) return false;

            int prevented = ToolStats.DelaysPrevented;
            double roll = rng.NextDouble();
            double chance = Def.risk.delayChance * SeniorityDelayModifier(card);
            bool hit = Hit(roll, chance, ActiveTools.delayPercent, ref prevented);
            if (prevented > ToolStats.DelaysPrevented)
            {
                ToolStats.DelaysPrevented = prevented;
                ToolLog(card.Id, UsesWeeklyAvailability
                    ? GameText.Format("quadro.tool_help.delay", PreventingTools(roll, chance, e => e.delayPercent), card.Id)
                    : GameText.Format("quadro.game_state_day.o_pipeline_de_ci_cd", card.Title));
            }
            if (!hit) return false;

            card.Delayed = true;
            if (UsesWeeklyAvailability)
            {
                double withoutSeniorityPenalty = Def.risk.delayChance * ActiveTools.delayPercent / 100.0;
                card.DelayFeedback = GameText.Get(chance > Def.risk.delayChance && roll >= withoutSeniorityPenalty
                    ? "quadro.risk_factor.delay_seniority" : "quadro.risk_factor.delay_contract");
            }
            string message = GameText.Format(UsesWeeklyAvailability ? "quadro.week.delayed_card" : "quadro.game_state_day.n_nao_terminou_n_no", card.Title, col.Title);
            if (!string.IsNullOrEmpty(card.DelayFeedback)) message += " " + card.DelayFeedback;
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Delay, CardId = card.Id, Title = "Atraso", Message = message });
            return true;
        }

        static string DelayText(List<Card> cards)
        {
            var ids = new List<string>();
            foreach (var c in cards) ids.Add(c.Id);

            string verb = cards.Count == 1 ? (" " + GameText.Get("quadro.game_state_day.nao_terminou_hoje_falta_1")) : (" " + GameText.Get("quadro.game_state_day.nao_terminaram_hoje_falta_1"));
            return string.Join(", ", ids) + verb;
        }
    }
}
