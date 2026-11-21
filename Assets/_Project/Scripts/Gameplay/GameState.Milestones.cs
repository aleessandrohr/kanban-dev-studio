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
                if (m.Closed) continue;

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
                    text = GameText.Format("quadro.week.milestone_paid_log", m.Def.name, m.Paid.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("pt-BR")));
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
