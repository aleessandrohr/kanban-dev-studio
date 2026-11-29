using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    // Riscos: bug depois da entrega, prazo crítico perdido e contratempos do modo Pesadelo.
    public partial class GameState
    {
        /// <summary>
        /// Sorteia se a entrega trouxe um bug novo, que vai para o topo do Backlog.
        /// Conserto de defeito não gera outro bug, senão o quadro poderia nunca fechar.
        /// </summary>
        Card RollNewBug(Card origin)
        {
            var risk = Def.risk;
            // No modo com equipe, quem desenvolveu muda a chance (BugModifier); no clássico ele é sempre 1.
            if (!CanAddContractCard || risk == null || origin.Def.kind == CardKind.Defeito || newBugs >= risk.maxBugs) return null;

            var tools = ActiveTools;
            int prevented = ToolStats.BugsPrevented;
            // Aprovado pelo QA (ADR-0064): escapa só o defeito que o QA não achou.
            double chance = risk.bugChance * DefectModifier(origin) * (100 - origin.QaCatchPercent) / 100.0;
            double roll = rng.NextDouble();
            bool hit = Hit(roll, chance, tools.bugPercent, ref prevented);
            if (prevented > ToolStats.BugsPrevented)
            {
                ToolStats.BugsPrevented = prevented;
                ToolLog(origin.Id, UsesWeeklyAvailability
                    ? GameText.Format("quadro.tool_help.bug", PreventingTools(roll, chance, e => e.bugPercent), origin.Id)
                    : GameText.Format("quadro.game_state_risk.as_ferramentas_de_qualidade_seguraram", origin.Id));
            }
            if (!hit) return null;

            newBugs++;
            // Com monitoramento, o bug chega diagnosticado: o conserto é só desenvolvimento (ADR-0056).
            int test = tools.smallBugs ? 0 : 1;
            if (tools.smallBugs) ToolStats.DiagnosedBugs++;
            var def = new CardDef("BG-" + newBugs.ToString("00"), (GameText.Get("quadro.game_state_risk.bug_em") + " ") + origin.Title, (GameText.Get("quadro.game_state_risk.apareceu_depois_da_entrega_de") + " ") + origin.Id, CardKind.Defeito, 1, test) { rework = true };
            var bug = Board.Add(def, 0, atTop: true);
            if (UsesWeeklyAvailability)
            {
                bug.BugFeedback = GameText.Get(origin.QaCatchPercent > 0 ? "quadro.risk_factor.escaped" : "quadro.risk_factor.delivery");
                if (!string.IsNullOrEmpty(origin.BugRiskFactors))
                    bug.BugFeedback += " " + GameText.Format("quadro.risk_factor.bug_factors", origin.BugRiskFactors);
                if (tools.smallBugs)
                    ToolLog(bug.Id, GameText.Format("quadro.tool_help.diagnosed", bug.Id));
            }
            string message = GameText.Format("quadro.game_state_risk.a_entrega_de_n_gerou", origin.Id, bug.Id);
            if (!string.IsNullOrEmpty(bug.BugFeedback)) message += " " + bug.BugFeedback;
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.NewBug, CardId = bug.Id, Title = GameText.Get("quadro.game_state_risk.bug_novo"), Message = message });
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
                var text = GameText.Format("quadro.game_state_risk.n_passou_do_prazo_em", card.Title, Math.Abs(s.criticalMissed), Math.Abs(s.criticalMissedBudget));
                Log.Add(new LogEntry
                {
                    Day = Day, Kind = LogKind.Setback, HasConcept = true, Concept = Concept.Priorizacao, Outcome = OutcomeKind.Wrong,
                    CardId = card.Id, Title = GameText.Get("quadro.game_state_risk.prazo_critico_perdido"), Message = text,
                    ScoreDelta = s.criticalMissed, BudgetDelta = s.criticalMissedBudget
                });
                report.Setbacks.Add(new SetbackResult { Title = GameText.Get("quadro.game_state_risk.prazo_critico_perdido_2"), Text = text, Card = card });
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

                var result = ApplySetback(PickSetback(defs, rng.Next(total)));
                if (result != null) report.Setbacks.Add(result);
            }
        }

        /// <summary>Escolhe o contratempo pelo peso, a partir de um número sorteado entre 0 e o peso total.</summary>
        static SetbackDef PickSetback(SetbackDef[] defs, int pick)
        {
            foreach (var d in defs)
            {
                pick -= Math.Max(0, d.weight);
                if (pick < 0) return d;
            }
            return null;
        }

        /// <summary>Aplica um contratempo. Devolve null quando não há o que atingir (ex.: Testes vazio).</summary>
        SetbackResult ApplySetback(SetbackDef d)
        {
            if (d == null) return null;

            Card card = null;
            int budget = 0;
            switch (d.kind)
            {
                case SetbackKind.BugInCard:
                case SetbackKind.TestRegression:
                    card = AddWorkToRandomCard(d);
                    if (card == null) return null;
                    break;
                case SetbackKind.ColumnStop:
                    if (!TryStopColumn(d.columnId)) return null;
                    break;
                case SetbackKind.BudgetHit:
                    budget = -d.amount;
                    Budget += budget;
                    break;
                case SetbackKind.NewBug:
                    if (!CanAddContractCard || Def.bugCards == null || nextBug >= Def.bugCards.Length) return null;
                    card = Board.Add(Def.bugCards[nextBug++], 0);
                    break;
                default:
                    break;
            }

            var text = card != null ? d.text.Replace("{card}", card.Title) : d.text;
            if (Def.progressiveContracts && d.kind == SetbackKind.TestRegression)
                text = GameText.Format("quadro.week.qa_setback", card.Title);
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Setback, CardId = card?.Id, Title = d.title, Message = text, BudgetDelta = budget });
            return new SetbackResult { Title = d.title, Text = text, Card = card };
        }

        /// <summary>Soma trabalho a um cartão sorteado em trabalho (só em Testes, para teste reprovado).</summary>
        Card AddWorkToRandomCard(SetbackDef d)
        {
            var pool = new List<Card>();
            foreach (var col in Board.Columns)
            {
                if (col.Kind != ColumnKind.Work) continue;
                if (d.kind == SetbackKind.TestRegression && col != Board.LastWorkColumn) continue;

                foreach (var candidate in col.Cards)
                    if (!Def.progressiveContracts || d.kind != SetbackKind.TestRegression || candidate.Rejections < MaxRejections)
                        pool.Add(candidate);
            }
            if (pool.Count == 0) return null;

            var card = pool[rng.Next(pool.Count)];
            if (Def.progressiveContracts && d.kind == SetbackKind.TestRegression)
            {
                card.Rejections++;
                card.ReturnPending = true;
                Team.ReleaseAll(card);
                ReturnRejected(null);
            }
            else card.AddWork(Board.Columns[card.ColumnIndex].WorkStage, d.amount);
            return card;
        }

        bool TryStopColumn(string columnId)
        {
            int idx = Board.IndexOf(columnId);
            if (idx < 0 || Board.Columns[idx].Count == 0) return false;

            Board.Columns[idx].Stopped = true;
            return true;
        }
    }
}
