using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Marcos de entrega e mapa do projeto (ADR-0076). Com o mapa, toda dependência aparece desde o começo (a regra do
    /// ADR-0062 continua: o cartão só conclui o desenvolvimento depois da dependência). Cada marco paga a parcela dele no
    /// dia em que o último cartão da camada chega em Pronto; depois do prazo, paga 80%.
    /// </summary>
    public partial class GameState
    {
        readonly List<MilestoneState> milestones = new List<MilestoneState>();

        /// <summary>Marcos do contrato, na ordem das camadas (vazio sem mapa).</summary>
        public IReadOnlyList<MilestoneState> Milestones => milestones;

        public bool HasMilestones => milestones.Count > 0;

        /// <summary>Um marco fechou e pagou a parcela.</summary>
        public event Action<MilestoneState> MilestoneClosed;

        /// <summary>O próximo marco aberto, ou null se todos fecharam.</summary>
        public MilestoneState NextMilestone => milestones.Find(m => !m.Closed);

        /// <summary>Cartões do marco (os bugs gerados pelas entregas não entram).</summary>
        public List<Card> CardsOf(MilestoneState m)
        {
            var list = new List<Card>();
            foreach (var c in Board.AllCards)
                if (c.Def.milestone == m.Def.index && !c.Def.rework) list.Add(c);
            return list;
        }

        /// <summary>A dependência do cartão ainda não terminou o desenvolvimento (no quadro com mapa, isso aparece no cartão).</summary>
        public bool WaitsForDependency(Card card) => card != null && !card.IsDelivered && !IsDependencyMet(card);

        public bool IsAcceptedForContract(Card card)
        {
            if (card?.IsDelivered != true) return false;
            if (Def.progressiveContracts)
                foreach (var adjustment in Board.AllCards)
                    if (adjustment.Def.acceptanceFor == card.Id && !adjustment.IsDelivered)
                        return false;
            return true;
        }

        public int ContractPhaseIndex { get; private set; }
        public string ContractPhaseName => !Def.sequentialDelivery ? Def.projectName
            : ContractPhaseIndex == 1 ? milestones[0].Def.name : Def.finalDeliveryName;
        public int PhaseCards => Board.CardCount - (Def.sequentialDelivery && ContractPhaseIndex == 2
            ? Board.DeliveredCount - Board.DoneColumn.Count + CarriedAdditions : 0);

        public (int PhaseAccepted, int PhaseTotal, int ProjectAccepted) ContractProgress()
        {
            int phaseAccepted = 0, phaseTotal = 0, projectAccepted = 0;
            foreach (var definition in ContractCardDefs)
            {
                bool accepted = IsAcceptedForContract(Board.Find(definition.id));
                if (accepted) projectAccepted++;
                if ((ContractPhaseOf(definition) == 1) != (ContractPhaseIndex == 1)) continue;
                phaseTotal++;
                if (accepted) phaseAccepted++;
            }
            return (phaseAccepted, phaseTotal, projectAccepted);
        }

        public int FinalDeadline => ContractDeadline + ExtensionWeeks;
        public int ExtensionWeeks { get; private set; }
        public int DeadlineFine { get; private set; }
        public bool OriginalDeadlineMissed { get; private set; }
        public int AvailableExtensionWeeks => Math.Max(1, Math.Min(4, (Def.totalDays + 4) / 5));
        bool CanNegotiateDeadline => IsWeekly && Def.projectResults && Def.contractValue > 0 && !OriginalDeadlineMissed;

        public int RecognizedContractValue => AcceptedContractValue();
        public int ContractMilestonesPaid => MilestonePaid();

        int AcceptedContractValue() => AcceptedOriginalValue() + AcceptedAdditions() * ScopeCardValue;

        int AcceptedAdditions() => scopeAdditions.FindAll(c => IsAcceptedForContract(Board.Find(c.id))).Count;

        int AcceptedOriginalValue()
        {
            var progress = ContractProgress();
            progress.ProjectAccepted -= AcceptedAdditions();
            if (!Def.sequentialDelivery)
                return (int)Math.Round((double)Def.contractValue * progress.ProjectAccepted / Math.Max(1, Def.cards.Length));

            int firstTotal = 0, firstAccepted = 0;
            foreach (var item in Def.cards)
                if (item.milestone == 1)
                {
                    firstTotal++;
                    if (IsAcceptedForContract(Board.Find(item.id))) firstAccepted++;
                }

            int firstValue = MilestoneRules.WeeklyEntitlement(Def.contractValue);
            int secondTotal = Def.cards.Length - firstTotal;
            return (int)Math.Round((double)firstValue * firstAccepted / Math.Max(1, firstTotal))
                + (int)Math.Round((double)(Def.contractValue - firstValue) * (progress.ProjectAccepted - firstAccepted) / Math.Max(1, secondTotal));
        }

        void CloseDeadline()
        {
            if (!CanNegotiateDeadline)
            {
                Finish(EndReason.OutOfDays);
                return;
            }

            OriginalDeadlineMissed = true;
            int pending = ContractValueWithScope - AcceptedContractValue();
            DeadlineFine = (int)Math.Round((double)pending * Def.contractFinePercent / 100);
            Phase = GamePhase.DeadlineReview;
            Changed?.Invoke();
        }

        public bool ResolveDeadline(bool acceptExtension)
        {
            if (Phase != GamePhase.DeadlineReview) return false;
            ExtensionWeeks = acceptExtension ? AvailableExtensionWeeks : 0;
            Record("deadline", acceptExtension ? 1 : 0, ExtensionWeeks, DeadlineFine);
            Log.Add(new LogEntry
            {
                Day = Day, Kind = LogKind.Info,
                Message = GameText.Get(acceptExtension ? "quadro.deadline.accept" : "quadro.deadline.finish")
            });
            if (!acceptExtension) Finish(EndReason.OutOfDays);
            else
            {
                Day = DaysPlayed + 1;
                Phase = GamePhase.Playing;
                RevealWeeklyAbsence();
                StaffNow();
            }
            Changed?.Invoke();
            return true;
        }

        public bool ConfirmPhaseDelivery()
        {
            if (Phase != GamePhase.PhaseAccepted) return false;
            Record("phase-close");
            Phase = GamePhase.BetweenPhases;
            Changed?.Invoke();
            return true;
        }

        public bool OpenNextPhase()
        {
            if (Phase != GamePhase.BetweenPhases || (IsFinalWeekDelivery && !CanNegotiateDeadline)) return false;
            Record("phase-open");
            ContractPhaseIndex = 2;
            // Os aditivos entregues na fase I continuam no quadro: eles são do contrato e ainda contam no acerto.
            Board.DoneColumn.Cards.RemoveAll(c => !scopeAdditions.Exists(a => a.id == c.Id));
            foreach (var column in Board.Columns) column.Stopped = false;
            foreach (var definition in Def.cards)
                if (definition.milestone == 0)
                {
                    var card = Board.Add(definition, 0);
                    card.DependencyKnown = Board.Find(definition.dependsOn) != null;
                    if (definition.dueDays > 0) card.DueDay = Day + definition.dueDays - 1;
                }
            Phase = GamePhase.Briefing;
            if (IsFinalWeekDelivery) CloseDeadline();
            else Changed?.Invoke();
            return true;
        }

        void CheckContractCompletion()
        {
            if (!Board.AllDelivered) return;
            if (!Def.sequentialDelivery || ContractPhaseIndex == 2)
                Finish(EndReason.AllDelivered);
            else if (IsFinalWeekDelivery && !CanNegotiateDeadline)
                Finish(EndReason.OutOfDays);
            else if (milestones[0].Closed)
                Phase = GamePhase.PhaseAccepted;
        }

        void ResetMilestones()
        {
            milestones.Clear();
            if (Def.dependencyMap || Def.progressiveContracts)
                foreach (var card in Board.AllCards)
                    if (Board.Find(card.Def.dependsOn) != null) card.DependencyKnown = true;
            if (Def.milestones == null) return;

            foreach (var m in Def.milestones) milestones.Add(new MilestoneState { Def = m });
        }

        /// <summary>Fecha os marcos com todos os cartões em Pronto e põe a parcela no caixa do projeto.</summary>
        void CheckMilestones()
        {
            foreach (var m in milestones)
            {
                if (m.Closed || (Def.sequentialDelivery && !Board.AllDelivered)) continue;

                var cards = CardsOf(m);
                if (cards.Count == 0 || !cards.TrueForAll(IsAcceptedForContract)) continue;

                m.Closed = true;
                m.ClosedDay = Day;
                m.Late = Day > m.Def.dueDay;
                bool discount = m.Late && !Def.progressiveContracts;
                m.Earned = MilestoneRules.EarnedOf(m.Def, discount);
                m.Paid = MilestoneRules.PaidOf(m.Def, discount);
                Budget += m.Paid;
                string text = (GameText.Get("quadro.game_state_milestones.marco") + " ") + m.Def.index + " (" + m.Def.name + GameText.Get("quadro.game_state_milestones.entregue") + (m.Late ? (" " + GameText.Get("quadro.game_state_milestones.depois_do_prazo_do_dia") + " ") + m.Def.dueDay + (GameText.Get("quadro.game_state_milestones.o_cliente_pagou") + " ") + MilestoneRules.LatePercent + GameText.Get("quadro.game_state_milestones.da_parcela") : (" " + GameText.Get("quadro.game_state_milestones.no_prazo_o_cliente_pagou")));
                if (Def.progressiveContracts)
                    text = GameText.Format(Def.sequentialDelivery ? "quadro.phase.paid" : "quadro.week.milestone_paid_log",
                        m.Def.name, m.Paid.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("pt-BR")));
                Log.Add(new LogEntry { Day = Day, Kind = LogKind.Reward, Title = "Marco", Message = text, BudgetDelta = m.Paid });
                MilestoneClosed?.Invoke(m);
            }
        }

        int MilestoneEarned()
        {
            int sum = 0;
            foreach (var m in milestones) sum += m.Earned;
            return sum;
        }

        int MilestonePaid()
        {
            int sum = 0;
            foreach (var m in milestones) sum += m.Paid;
            return sum;
        }
    }
}
