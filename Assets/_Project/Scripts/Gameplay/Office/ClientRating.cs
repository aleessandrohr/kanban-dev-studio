using System;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// A nota do cliente na entrega (ADR-0106): prazo, qualidade, comunicação e valor, cada um de 1 a 5. As estrelas
    /// são a média arredondada. A comunicação só conta quando algum evento envolveu o cliente. Erros de jogada no
    /// quadro não entram: custam o que já custam no quadro e aparecem na retrospectiva.
    /// </summary>
    [Serializable]
    public class ClientRating
    {
        public int deadline, quality, communication = -1, value, stars;

        public bool HasCommunication => communication > 0;

        /// <summary>Reputação por cartão do contrato, pelas estrelas (índice 1 a 5).</summary>
        public static readonly int[] ReputationPerCard = { 0, 90, 150, 210, 260, 300 };

        /// <summary>
        /// Contrato não concluído: no máximo 2 estrelas. A reputação ganha metade pelo que foi entregue e perde metade da
        /// nota mínima por cartão que ficou para trás.
        /// </summary>
        public const int IncompleteMaxStars = 2;

        public static ClientRating Of(GameResult r)
        {
            bool completed = r.Reason == EndReason.AllDelivered;
            int scope = Math.Max(1, r.ContractCards > 0 ? r.ContractCards : r.TotalCards);
            int delivered = r.ContractCards > 0 ? r.ContractDelivered : r.Delivered;
            var c = new ClientRating
            {
                deadline = DeadlineScore(completed, r.OriginalDeadlineMissed, r.ExtensionWeeks),
                // Sem nada entregue não há o que avaliar: a qualidade vale o mínimo.
                quality = delivered == 0 ? 1 : QualityScore(r.NewBugs + r.ClientReviews, completed ? scope : delivered),
                communication = r.ClientEvents == 0 ? -1 : Clamp(3 + r.ClientRelation),
                value = ValueScore(completed, delivered, scope, r.ScopeAddedCards > 0 || (r.DeadlineDays > 0 && r.DaysPlayed < r.DeadlineDays))
            };
            int sum = c.deadline + c.quality + c.value, count = 3;
            if (c.HasCommunication)
            {
                sum += c.communication;
                count++;
            }
            c.stars = Clamp((2 * sum + count) / (2 * count));
            if (!completed && c.stars > IncompleteMaxStars) c.stars = IncompleteMaxStars;
            return c;
        }

        public static int DeadlineScore(bool completed, bool missed, int extensionWeeks)
        {
            if (!completed) return 1;
            if (!missed) return 5;
            return extensionWeeks <= 1 ? 3 : extensionWeeks == 2 ? 2 : 1;
        }

        /// <summary>Bugs e ajustes pedidos pelo cliente a cada 100 cartões.</summary>
        public static int QualityScore(int problems, int scope)
        {
            int per100 = problems * 100 / Math.Max(1, scope);
            return per100 <= 5 ? 5 : per100 <= 15 ? 4 : per100 <= 30 ? 3 : per100 <= 50 ? 2 : 1;
        }

        /// <summary>Tudo entregue vale 4; entregar antes do prazo ou aceitar um aditivo vale 5.</summary>
        public static int ValueScore(bool completed, int delivered, int scope, bool extra)
        {
            if (completed) return extra ? 5 : 4;
            return Clamp(delivered * 4 / Math.Max(1, scope));
        }

        /// <summary>Reputação que o contrato rende, em pontos.</summary>
        public static int ReputationPoints(GameResult r)
        {
            int scope = Math.Max(1, r.ContractCards > 0 ? r.ContractCards : r.TotalCards);
            if (r.Reason != EndReason.AllDelivered)
            {
                int delivered = Math.Min(scope, r.ContractCards > 0 ? r.ContractDelivered : r.Delivered);
                return delivered * ReputationPerCard[Math.Min(Clamp(r.Stars), IncompleteMaxStars)] / 2 - (scope - delivered) * ReputationPerCard[1] / 2;
            }
            return scope * ReputationPerCard[Clamp(r.Stars)];
        }

        static int Clamp(int v) => v < 1 ? 1 : v > 5 ? 5 : v;
    }
}
