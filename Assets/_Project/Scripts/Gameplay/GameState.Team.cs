using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    // Modo com equipe (ADR-0030, ADR-0062, ADR-0063): o jogo escala quem trabalha em cada cartão ao começar o dia de
    // trabalho; o limite de WIP das colunas de trabalho é o tamanho da equipe da área; cartões podem depender de outros
    // sem avisar; o atraso põe quem estava no cartão em hora extra no dia seguinte.
    public partial class GameState
    {
        /// <summary>Equipe da partida; null no modo clássico.</summary>
        public TeamState Team { get; private set; }

        public bool HasTeam => Team != null;

        void CreateTeam()
        {
            Team = Def.HasTeam ? new TeamState(Def.team, UsesWeeklyAvailability) : null;
            workedToday.Clear();
            if (!HasTeam) return;

            if (UsesWeeklyAvailability)
                foreach (var saved in Team.Def.initialWellbeing)
                {
                    var d = Team.Find(saved.id);
                    if (d == null) continue;
                    d.Stamina = saved.stamina;
                    d.VacationStartsIn = saved.vacationStartsIn;
                    d.VacationDaysLeft = saved.vacationWeeksLeft;
                    d.AbsentLastWeek = saved.absentLastWeek;
                }

            // WIP = pessoas da área, um cartão cada (ADR-0062, beta.72).
            foreach (var col in Board.Columns)
                if (col.Kind == ColumnKind.Work) col.WipLimit = System.Math.Max(1, Team.AreaCount(col.Area));
        }

        // ---- Escala manual (ADR-0068) ----------------------------------------------------------

        /// <summary>Põe a pessoa no cartão (coluna manual da área dela). Trabalha nele ao encerrar o dia.</summary>
        public bool Assign(string developerId, string cardId)
        {
            Record("assign", developerId, cardId);
            return AssignCore(developerId, cardId);
        }

        bool AssignCore(string developerId, string cardId)
        {
            if (!CanAct || !HasTeam) return false;

            bool ok = Team.Assign(Team.Find(developerId), Board.Find(cardId), Board);
            if (ok) Changed?.Invoke();
            return ok;
        }

        /// <summary>Tira a pessoa do cartão (fica livre).</summary>
        public bool Unassign(string developerId)
        {
            Record("unassign", developerId);
            return UnassignCore(developerId);
        }

        bool UnassignCore(string developerId)
        {
            var d = HasTeam ? Team.Find(developerId) : null;
            if (!CanAct || d == null || d.IsFree || Team.IsAuto(Board.Columns[Board.Find(d.CardId).ColumnIndex])) return false;

            Team.Release(d);
            Changed?.Invoke();
            return true;
        }

        /// <summary>
        /// O cartão aceita responsável pelo menu dele (ADR-0074): coluna de trabalho em escala manual, com etapa por fazer,
        /// sem trava. O menu lista a área da coluna; clicar põe, troca ou tira a pessoa.
        /// </summary>
        public bool CanStaffCard(Card card)
        {
            if (!CanAct || !HasTeam || card == null || card.IsDelivered || card.IsBlocked) return false;

            var col = Board.Columns[card.ColumnIndex];
            return col.Kind == ColumnKind.Work && (!Team.IsAuto(col) || Def.revisedContractRules)
                && card.Remaining[col.WorkStage] > 0;
        }

        /// <summary>Clique na pessoa no menu do cartão: tira quem está, põe quem não está.</summary>
        public bool ToggleAssignee(string developerId, string cardId)
        {
            Record("toggle", developerId, cardId);
            var d = HasTeam ? Team.Find(developerId) : null;
            var card = Board.Find(cardId);
            if (d == null || !CanStaffCard(card)) return false;

            if (d.HasCard(card.Id))
            {
                Team.Release(d, card);
                Changed?.Invoke();
                return true;
            }
            if (IsWeekly && d.AssignedCount >= Team.AssignmentLimit(d))
            {
                // Beta.72: na campanha, um cartão por pessoa; pedir outro cartão traz a pessoa para ele (TRAZER).
                if (!Def.progressiveContracts || !Team.CanWorkOn(d, card, Board)) return false;
                Team.MoveAssignee(d, card, Board);
                Changed?.Invoke();
                return true;
            }
            // Uma pessoa por cartão: quem estava sai e fica livre.
            if (Team.CanWorkOn(d, card, Board))
                foreach (var other in Team.On(card)) Team.Release(other, card);
            return AssignCore(developerId, cardId);
        }

        /// <summary>Escolha de uma pessoa para a etapa semanal, usada pelo clique e pelo arrasto.</summary>
        public bool CanSelectWeeklyAssignee(Card card) => IsWeekly && CanStaffCard(card)
            && !IsFinalWeekDelivery && !Board.Columns[card.ColumnIndex].Stopped;

        public AssignOption WeeklyStaffOption(Card card, Developer dev)
        {
            if (card == null || dev == null) return AssignOption.Unavailable;
            var col = Board.Columns[card.ColumnIndex];
            if (!Team.IsHome(dev, col)) return AssignOption.WrongArea;
            if (Team.IsAuto(col) && !Def.revisedContractRules) return AssignOption.Automatic;
            if (!CanSelectWeeklyAssignee(card) || (Def.revisedContractRules && !IsDependencyMet(card))) return AssignOption.Unavailable;
            return Team.OptionFor(dev, card, Board);
        }

        public bool SetWeeklyAssignee(string cardId, string developerId)
        {
            if (!IsWeekly || !HasTeam) return false;
            var card = Board.Find(cardId);
            var dev = Team.Find(developerId);
            var option = WeeklyStaffOption(card, dev);
            if (option == AssignOption.OnCard) return true;
            if (option != AssignOption.Free && option != AssignOption.Replace && option != AssignOption.Switch) return false;

            if (Def.revisedContractRules)
            {
                card.ManualStaffing = true;
                var previous = Board.Find(dev.CardId);
                if (option == AssignOption.Switch && previous != null) previous.ManualStaffing = true;
            }
            if (option == AssignOption.Switch) Team.MoveAssignee(dev, card, Board);
            else Team.ReplaceAssignee(card, dev);
            Record("weekly-assignee", cardId, developerId);
            Changed?.Invoke();
            return true;
        }

        public bool ClearWeeklyAssignee(string cardId)
        {
            var card = Board.Find(cardId);
            if (!IsWeekly || !CanStaffCard(card) || IsFinalWeekDelivery || Team.On(card).Count == 0) return false;

            Team.ReleaseAll(card);
            if (Def.revisedContractRules) card.ManualStaffing = true;
            Record("weekly-assignee-clear", cardId);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Liga ou desliga a escala automática do papel da coluna; ligar pede a melhoria "Automação da escala".</summary>
        public bool SetAutoStaffing(int columnIndex, bool on)
        {
            if (Def.revisedContractRules) return false;
            Record("auto", columnIndex, on ? 1 : 0);
            if (!CanAct || !HasTeam || columnIndex < 0 || columnIndex >= Board.Columns.Count || Board.Columns[columnIndex].Kind != ColumnKind.Work) return false;

            bool ok = Team.SetAuto(TeamState.RoleOf(Board.Columns[columnIndex]), on);
            if (ok && on) StaffNow();
            if (ok) Changed?.Invoke();
            return ok;
        }

        /// <summary>
        /// Escala automática na hora (ADR-0069): nos papéis em automático, quem está livre entra no cartão assim que ele
        /// chega à coluna, no começo do dia e quando o automático liga. O arranjo do fim do dia continua o mesmo.
        /// </summary>
        void StaffNow()
        {
            if (HasTeam) Team.Staff(Board, Def.revisedContractRules ? CanAutoAssign : (System.Func<Card, bool>)null);
        }

        bool CanAutoAssign(Card card) => !card.ManualStaffing && IsDependencyMet(card);

        /// <summary>Jogador automático, simulação e golden master: a escala inteira automática, como até a beta.35.</summary>
        public void UseAutomaticStaffing()
        {
            if (HasTeam && Team.UseAutomaticForAll()) Record("auto-all");
        }

        /// <summary>Quando o cartão sai de uma coluna de trabalho, quem estava nele fica livre. A escala nova sai no fim do dia.</summary>
        void UpdateStaffing(Card card, Column from)
        {
            if (HasTeam && from.Kind == ColumnKind.Work) Team.ReleaseAll(card);
        }

        /// <summary>Trabalho do dia com equipe: a equipe se escala e cada cartão anda conforme quem está nele.</summary>
        void WorkColumnsWithTeam(DayReport report)
        {
            StaffNow();
            foreach (var d in Team.Members)
            {
                d.LastCardId = null;
                d.LastPoints = 0;
            }

            var weeklyWork = IsWeekly ? AllocateWeeklyWork(null, report.Helps) : null;
            HelpsGiven += report.Helps.Count;
            foreach (var col in Board.Columns)
            {
                if (col.Kind != ColumnKind.Work) continue;

                if (col.Stopped)
                {
                    col.Stopped = false;
                    continue;
                }

                foreach (var card in col.Cards)
                    WorkCardWithTeam(card, col, report, weeklyWork);
            }

            foreach (var d in Team.Members)
                if (!d.IsFree && Team.CanWorkThisTurn(d)) d.SwitchedContext = false;
            // Reprovados no QA hoje (ADR-0064) voltam depois do trabalho: mexer no quadro durante a volta nas colunas não pode.
            ReturnRejected(report);
        }

        void WorkCardWithTeam(Card card, Column col, DayReport report, IReadOnlyDictionary<string, int> weeklyWork)
        {
            int stage = col.WorkStage;
            if (card.Remaining[stage] <= 0 || card.IsBlocked) return;

            var devs = Team.WorkingOn(card);
            if (devs.Count == 0)
            {
                report.Unstaffed.Add(card);
                return;
            }
            int points = weeklyWork == null ? GetTeamOutput(devs, card) : weeklyWork.TryGetValue(card.Id, out int planned) ? planned : 0;
            if (points <= 0 && IsWeekly) return;
            if (IsWeekly) CountToolPoints(points, col);
            if (IsWeekly)
            {
                foreach (var dev in devs)
                    if (!workedToday.Contains(dev)) workedToday.Add(dev);
            }
            else workedToday.AddRange(devs);
            MarkAiWork(card, devs, col);

            RecordWork(card, devs, points);
            int perDay = Team.Def.pointsPerDay;
            bool finishesToday = IsWeekly
                ? card.Points[stage] + points >= card.Remaining[stage] * perDay
                : card.Remaining[stage] == 1 && card.Points[stage] + points >= perDay;
            if (finishesToday && TryBlock(card, col, devs, report)) return;
            // Quem está em hora extra veio justamente terminar o cartão: não atrasa de novo.
            bool canDelay = UsesWeeklyAvailability ? !card.Delayed : !devs.Exists(d => d.Overtime);
            if (finishesToday && canDelay && RollDelay(card, col))
            {
                report.Delayed.Add(card);
                if (UsesWeeklyAvailability)
                {
                    card.Remaining[stage] = 1;
                    card.Points[stage] = perDay - 1;
                }
                else PutInOvertime(devs, report);
                return;
            }

            if (!UsesWeeklyAvailability || finishesToday) card.Delayed = false;
            card.Points[stage] += points;
            while (card.Points[stage] >= perDay && card.Remaining[stage] > 0)
            {
                card.Points[stage] -= perDay;
                card.Remaining[stage]--;
            }
            report.Progressed++;
            if (Def.weeklyPlanning && card.Remaining[stage] > 0) report.PartialWork.Add(card);
            // Quem desenvolve define o risco de bug; teste não acrescenta.
            if (col.Area == Skill.Development)
            {
                double modifier = Team.GetBugModifier(devs, Board, out var source);
                if (modifier > card.BugModifier)
                {
                    card.BugModifier = modifier;
                    if (UsesWeeklyAvailability && source != null)
                        card.BugRiskFactors = Team.BugRiskFactors(source, devs, Board);
                }
            }
            if (card.Remaining[stage] > 0) return;

            card.Points[stage] = 0;
            foreach (var d in devs)
            {
                d.StagesDone++;
                GrantStageXp(d, card, report);
            }
            if (TryRejectInQa(card, col, devs, report)) return;
            report.Finished.Add(card);
        }

        /// <summary>
        /// XP na hora em que a etapa termina (ADR-0065), para Dev, QA e revisor. Quem passa do XP do próximo nível,
        /// contando a carreira, entra no aviso "pronto para promover"; a promoção continua sendo decisão no RH.
        /// </summary>
        void GrantStageXp(Developer d, Card card, DayReport report)
        {
            int xp = Team.XpForStage(d, card);
            bool wasReady = IsReadyToPromote(d);
            d.XpEarned += xp;
            report.Xp.Add(new XpGain { Developer = d, Card = card, Amount = xp });
            if (!wasReady && IsReadyToPromote(d)) report.ReadyToPromote.Add(d);
        }

        /// <summary>A carreira (XP de projetos anteriores) mais o XP desta partida já alcança o próximo nível.</summary>
        public static bool IsReadyToPromote(Developer d) =>
            d.Def.seniority != Seniority.TechLead && d.Def.xp + d.XpEarned >= Hiring.XpToPromote(d.Def.seniority);

        /// <summary>Guarda quem trabalhou e quanto rendeu: aparece no perfil da pessoa e nos avisos do dia.</summary>
        void RecordWork(Card card, List<Developer> devs, int points)
        {
            for (int i = 0; i < devs.Count; i++)
            {
                var d = devs[i];
                d.LastCardId = card.Id;
                d.LastPoints = IsWeekly ? d.LastPoints + points : Team.GetOutput(d, card, Board, i > 0);
                if (!card.WorkedBy.Contains(d.Id)) card.WorkedBy.Add(d.Id);
            }
        }

        /// <summary>O atraso cobra de quem estava no cartão (ADR-0063): hora extra amanhã para terminar.</summary>
        void PutInOvertime(List<Developer> devs, DayReport report)
        {
            foreach (var d in devs)
            {
                d.OvertimeNext = true;
                report.Overtime.Add(d);
            }
        }

        // ---- Dependências escondidas (ADR-0062) ----------------------------------------------

        /// <summary>
        /// No último ponto do desenvolvimento, o cartão que depende de outro ainda não desenvolvido trava:
        /// o trabalho do dia fica a um ponto do fim, a equipe sai dele e ele ocupa a vaga até destravar.
        /// </summary>
        bool TryBlock(Card card, Column col, List<Developer> devs, DayReport report)
        {
            if (col.WorkStage != 0 || IsDependencyMet(card)) return false;

            var dep = Board.Find(card.Def.dependsOn);
            if (IsWeekly) card.Remaining[0] = 1;
            card.Points[0] = Team.Def.pointsPerDay - 1;
            card.BlockedBy = dep.Id;
            card.DependencyKnown = true;
            report.Blocked.Add(card);
            report.Progressed++;
            string text = Names(devs) + (devs.Count > 1 ? (" " + GameText.Get("quadro.game_state_team.nao_conseguiram")) : (" " + GameText.Get("quadro.game_state_team.nao_conseguiu"))) + (" " + GameText.Get("quadro.game_state_team.concluir")) + card.Title + GameText.Get("quadro.game_state_team.precisa_que") + dep.Title + "\" (" + dep.Id +
                          (GameText.Get("quadro.game_state_team.esteja_desenvolvido_antes_o_cartao") + " ") + col.Title + (" " + GameText.Get("quadro.game_state_team.ate_la"));
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Delay, CardId = card.Id, Title = GameText.Get("quadro.game_state_team.dependencia"), Message = text });
            report.Setbacks.Add(new SetbackResult { Title = GameText.Get("quadro.game_state_team.dependencia_2"), Text = text, Card = card });
            foreach (var d in devs) Team.Release(d, card);
            return true;
        }

        /// <summary>A dependência terminou o desenvolvimento (ou não existe neste quadro).</summary>
        bool IsDependencyMet(Card card)
        {
            var dep = Board.Find(card.Def.dependsOn);
            return dep == null || (Def.weeklyFlow ? IsAcceptedForContract(dep) : dep.Remaining[0] == 0);
        }

        /// <summary>Depois do dia de trabalho, destrava quem já pode terminar.</summary>
        void Unblock(DayReport report)
        {
            if (!HasTeam) return;

            foreach (var card in Board.AllCards)
            {
                if (!card.IsBlocked || !IsDependencyMet(card)) continue;

                card.BlockedBy = null;
                report?.Unblocked.Add(card);
            }
        }

        internal static string Names(List<Developer> devs)
        {
            var names = new List<string>();
            foreach (var d in devs) names.Add(d.Name);
            return string.Join(" e ", names);
        }

        /// <summary>Distribui o tempo da equipe na ordem das colunas e dos cartões, sem alterar o quadro.</summary>
        public const int WorkUnitsPerWeek = 5;

        public int EstimatedWeeksRemaining(Card card, int stage)
        {
            int need = card.Remaining[stage] * Team.Def.pointsPerDay - card.Points[stage];
            if (need <= 0) return 0;
            int capacity = Team.Def.pointsPerDay * WorkUnitsPerWeek;
            if (Board.Columns[card.ColumnIndex].WorkStage == stage)
            {
                var owners = Team.On(card);
                if (owners.Count > 0)
                {
                    var owner = owners[0];
                    if (UsesWeeklyAvailability && owner.IsExhausted && !owner.OnVacation) return -1;
                    int rate = Team.WeeklyCardRate(owner, card, Board, false, UsesWeeklyAvailability && owner.OnVacation);
                    if (rate <= 0) return -1;
                    capacity = System.Math.Max(1, rate * TeamState.WeekTimePercent(owner) / 100);
                    var work = PreviewWeeklyWork();
                    int forecast = work.TryGetValue(card.Id, out int points) ? points : 0;
                    int upcomingLeave = UsesWeeklyAvailability && need > forecast && owner.VacationStartsIn > 0 ? 1 : 0;
                    return 1 + upcomingLeave + (System.Math.Max(0, need - forecast) + capacity - 1) / capacity;
                }
            }
            return (need + capacity - 1) / capacity;
        }

        public int WorkPointsRemaining(Card card, int stage) =>
            System.Math.Max(0, card.Remaining[stage] * Team.Def.pointsPerDay - card.Points[stage]);

        public int WorkPointsTotal(Card card, int stage) => card.TotalWork(stage) * Team.Def.pointsPerDay;

        public const int ForecastLimit = 24;

        /// <summary>Reaplica a distribuição semanal sobre o esforço restante, com equipe e rendimento atuais.</summary>
        public IReadOnlyDictionary<string, int> ForecastWeeks()
        {
            var weeks = new Dictionary<string, int>();
            if (!IsWeekly || !HasTeam || IsFinalWeekDelivery) return weeks;

            var remaining = new Dictionary<string, int>();
            foreach (var column in Board.Columns)
            {
                if (column.Kind != ColumnKind.Work || column.Stopped) continue;
                foreach (var card in column.Cards)
                {
                    int points = WorkPointsRemaining(card, column.WorkStage);
                    if (points <= 0 || card.IsBlocked || Team.WorkingOn(card).Count == 0) continue;
                    remaining.Add(card.Id, points);
                }
            }

            for (int week = 1; week <= ForecastLimit && remaining.Count > 0; week++)
            {
                var work = AllocateWeeklyWork(remaining);
                if (work.Count == 0) break;
                foreach (var item in work)
                {
                    int left = remaining[item.Key] - item.Value;
                    if (left > 0) remaining[item.Key] = left;
                    else
                    {
                        remaining.Remove(item.Key);
                        weeks.Add(item.Key, week);
                    }
                }
                if (week == ForecastLimit)
                    foreach (var item in remaining)
                        if (work.ContainsKey(item.Key)) weeks.Add(item.Key, ForecastLimit + 1);
            }
            return weeks;
        }

        public IReadOnlyDictionary<string, int> PreviewWeeklyWork() => AllocateWeeklyWork(null);

        /// <summary>Ajuda da semana (beta.72): quem terminou o próprio cartão e emprestou o resto do tempo a um colega.</summary>
        public sealed class WeeklyHelp
        {
            public Developer Helper;
            public Card Card;
            public int Points;
        }

        /// <summary>Vezes que alguém ajudou no cartão de um colega neste projeto (beta.72; o Téo explica a primeira).</summary>
        public int HelpsGiven { get; private set; }

        /// <summary>Menos que isso de semana livre (em %) não dá para ajudar ninguém.</summary>
        public const int MinHelpPercent = 20;

        Dictionary<string, int> AllocateWeeklyWork(IReadOnlyDictionary<string, int> projected, List<WeeklyHelp> helps = null)
        {
            var work = new Dictionary<string, int>();
            if (!IsWeekly || !HasTeam || IsFinalWeekDelivery) return work;

            var leftover = new Dictionary<Developer, int>();
            foreach (var dev in Team.Members)
            {
                if (!Team.CanWorkThisTurn(dev)) continue;
                int capacity = TeamState.WeekTimePercent(dev);
                bool worked = false;
                foreach (var col in Board.Columns)
                {
                    if (col.Kind != ColumnKind.Work || col.Stopped) continue;
                    int stage = col.WorkStage;
                    foreach (var card in col.Cards)
                    {
                        if (!dev.HasCard(card.Id) || card.IsBlocked || card.Remaining[stage] <= 0) continue;
                        int rate = Team.WeeklyCardRate(dev, card, Board, false);
                        int available = capacity - (worked ? 10 : 0);
                        if (rate <= 0 || available <= 0) continue;

                        int need = projected == null ? WorkPointsRemaining(card, stage)
                            : projected.TryGetValue(card.Id, out int left) ? left : 0;
                        int points = System.Math.Min(need, rate * available / 100);
                        if (points <= 0) continue;
                        work.Add(card.Id, points);
                        capacity = available - (points * 100 + rate - 1) / rate;
                        worked = true;
                    }
                }
                if (worked && capacity > MinHelpPercent) leftover[dev] = capacity;
            }
            if (Def.progressiveContracts) AllocateHelp(work, projected, leftover, helps);
            return work;
        }

        /// <summary>
        /// Swarming (beta.72): cada pessoa fica com um cartão só. Quem termina o seu na semana usa o tempo que sobra no
        /// cartão de um colega da mesma coluna, rendendo como a segunda pessoa no cartão. Pessoa livre não ajuda sozinha:
        /// escalar continua sendo escolha do jogador.
        /// </summary>
        void AllocateHelp(Dictionary<string, int> work, IReadOnlyDictionary<string, int> projected,
            Dictionary<Developer, int> leftover, List<WeeklyHelp> helps)
        {
            foreach (var pair in leftover)
            {
                var dev = pair.Key;
                int available = pair.Value - 10;
                foreach (var col in Board.Columns)
                {
                    if (available <= 0) break;
                    if (col.Kind != ColumnKind.Work || col.Stopped || !Team.IsHome(dev, col)) continue;
                    int stage = col.WorkStage;
                    foreach (var card in col.Cards)
                    {
                        if (available <= 0) break;
                        if (dev.HasCard(card.Id) || card.IsBlocked || card.Remaining[stage] <= 0 || Team.WorkingOn(card).Count == 0) continue;
                        int need = projected == null ? WorkPointsRemaining(card, stage)
                            : projected.TryGetValue(card.Id, out int left) ? left : 0;
                        work.TryGetValue(card.Id, out int planned);
                        int rest = need - planned;
                        int rate = Team.WeeklyCardRate(dev, card, Board, true);
                        if (rest <= 0 || rate <= 0) continue;
                        int points = System.Math.Min(rest, rate * available / 100);
                        if (points <= 0) continue;
                        work[card.Id] = planned + points;
                        available -= (points * 100 + rate - 1) / rate;
                        helps?.Add(new WeeklyHelp { Helper = dev, Card = card, Points = points });
                    }
                }
            }
        }

        int GetTeamOutput(List<Developer> devs, Card card)
        {
            int points = 0;
            for (int i = 0; i < devs.Count; i++)
                points += Team.GetOutput(devs[i], card, Board, i > 0);
            CountToolPoints(points, Board.Columns[card.ColumnIndex]);
            return points;
        }
    }
}
