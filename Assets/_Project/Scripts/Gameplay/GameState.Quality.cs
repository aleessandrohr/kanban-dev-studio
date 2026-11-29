using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    // Qualidade na fonte (ADR-0064): o QA pode reprovar o cartão no fim dos testes. Reprovado, ele volta para
    // Desenvolvimento com retrabalho (ou para o topo da fila, se o WIP estiver cheio) e passa de novo pelas etapas
    // seguintes. Aprovado, o defeito que o QA não achou ainda pode virar bug depois da entrega.
    public partial class GameState
    {
        /// <summary>Máximo de reprovações por cartão: o quadro sempre fecha.</summary>
        public const int MaxRejections = 2;
        /// <summary>Retrabalho da reprovação, em % do trabalho original de cada etapa (mínimo 1 dia).</summary>
        public const int ReworkPercent = 30;
        /// <summary>Quanto do defeito o QA encontra, em %, pela senioridade de quem testou (o melhor do cartão vale).</summary>
        public const int QaCatchJunior = 50, QaCatchPleno = 65, QaCatchSenior = 80;
        /// <summary>Teto da chance de reprovação.</summary>
        const double MaxRejectChance = 0.9;

        /// <summary>Quanto do defeito o QA encontra, em %. O resto pode escapar como bug depois da entrega.</summary>
        public static int CatchPercent(List<Developer> qas)
        {
            int best = 0;
            foreach (var q in qas)
            {
                var s = q.Def.seniority;
                best = Math.Max(best, s == Seniority.Junior ? QaCatchJunior : s == Seniority.Pleno ? QaCatchPleno : QaCatchSenior);
            }
            return best;
        }

        /// <summary>Chance de o QA reprovar o cartão ao terminar os testes, de 0 a 1: a chance do defeito vezes o que o QA acha.</summary>
        public double RejectChance(Card card, List<Developer> qas)
        {
            var risk = Def.risk;
            if (risk == null || qas.Count == 0 || card.Def.kind == CardKind.Defeito || card.Def.rework || card.Rejections >= MaxRejections) return 0;

            double chance = risk.bugChance * DefectModifier(card) * ActiveTools.bugPercent / 100.0 * CatchPercent(qas) / 100.0;
            // ADR-0106: escolhas de evento (seguir sem aprovação, contornar a API, testar a ideia do dev) mudam o risco.
            if (BugRiskPercent != 100) chance = chance * BugRiskPercent / 100.0;
            return Math.Min(MaxRejectChance, chance);
        }

        /// <summary>Risco de defeito do cartão: o de quem desenvolveu, pela metade a cada reprovação (o retrabalho mira o defeito achado).</summary>
        static double DefectModifier(Card card) => card.BugModifier / (1 << card.Rejections);

        /// <summary>
        /// Último ponto dos testes: sorteia a reprovação. Reprovado, o cartão fica marcado para voltar (a volta acontece
        /// depois do dia de trabalho, em <see cref="ReturnRejected"/>). Aprovado, guarda quanto o QA achava: o resto do
        /// defeito ainda pode escapar na entrega.
        /// </summary>
        bool TryRejectInQa(Card card, Column col, List<Developer> qas, DayReport report)
        {
            if (col.Area != Skill.Testing) return false;

            double chance = RejectChance(card, qas);
            if (chance <= 0 || rng.NextDouble() >= chance)
            {
                card.QaCatchPercent = CatchPercent(qas);
                return false;
            }

            card.Rejections++;
            card.ReturnPending = true;
            Team.ReleaseAll(card);
            string text = Names(qas) + (qas.Count > 1 ? (" " + GameText.Get("quadro.game_state_quality.reprovaram")) : (" " + GameText.Get("quadro.game_state_quality.reprovou"))) + " \"" + card.Title + (GameText.Get("quadro.game_state_quality.nos_testes_o_defeito_foi") + " ") +
                          GameText.Get(Def.progressiveContracts ? "quadro.week.qa_return" : "quadro.game_state_quality.o_cartao_volta_para_desenvolvimento");
            // Não é erro de quem joga: não entra na nota dos conceitos.
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Setback, CardId = card.Id, Title = GameText.Get("quadro.game_state_quality.reprovado_no_qa"), Message = text });
            report.Rejected.Add(card);
            report.Setbacks.Add(new SetbackResult { Title = GameText.Get("quadro.game_state_quality.reprovado_no_qa_2"), Text = text, Card = card });
            return true;
        }

        /// <summary>
        /// Leva os reprovados de volta: para a primeira coluna de Desenvolvimento, se houver vaga no WIP; senão, para o
        /// topo da fila logo antes dela, de onde são puxados quando abrir vaga. Assim o reprovado não prende a vaga de Testes.
        /// </summary>
        void ReturnRejected(DayReport report)
        {
            var dev = Board.FirstWorkColumn;
            if (dev == null) return;

            var pending = new List<Card>();
            foreach (var card in Board.AllCards)
                if (card.ReturnPending) pending.Add(card);

            foreach (var card in pending)
            {
                int fromStage = Board.Columns[card.ColumnIndex].WorkStage;
                for (int s = dev.WorkStage; s <= fromStage; s++)
                {
                    int original = card.Def.work != null && s < card.Def.work.Length ? card.Def.work[s] : 0;
                    if (Def.progressiveContracts) card.Remaining[s] = card.TotalWork(s);
                    else if (original > 0) card.AddWork(s, Math.Max(1, (original * ReworkPercent + 99) / 100));
                    card.Points[s] = 0;
                }
                if (Def.weeklyFlow) card.FurthestColumn = dev.Index - 1;
                card.ReturnPending = false;
                card.QaCatchPercent = 0;
                // O conserto é feito de novo por quem pegar: o risco de bug é recalculado.
                card.BugModifier = 1.0;
                card.BugRiskFactors = null;
                if (!Def.progressiveContracts && !dev.IsFull) Board.Move(card, dev.Index);
                else Board.MoveToTop(card, QueueBefore(dev));
                report?.Returned.Add(card);
            }
        }

        /// <summary>A fila mais perto antes da coluna (A Fazer); sem fila, o Backlog.</summary>
        int QueueBefore(Column col)
        {
            for (int i = col.Index - 1; i >= 0; i--)
                if (Board.Columns[i].Kind == ColumnKind.Queue) return i;
            return 0;
        }
    }
}
