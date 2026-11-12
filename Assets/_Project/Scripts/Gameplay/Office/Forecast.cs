namespace KanbanFactory.Gameplay
{
    /// <summary>Previsão de uma proposta: como a própria equipe se sairia, jogando bem.</summary>
    public class OfferForecast
    {
        public int Runs;
        public int OnTime;
        public double AverageDays;
        public int TotalDays;
        /// <summary>Fração média dos cartões entregues (0 a 1).</summary>
        public double DeliveredRate;

        public double SuccessRate => Runs == 0 ? 0 : (double)OnTime / Runs;
    }

    /// <summary>
    /// Simula o projeto com o jogador automático e sementes fixas (ADR-0023): mesma proposta, mesma previsão.
    /// É uma estimativa da capacidade do fluxo, não uma promessa.
    /// </summary>
    public static class Forecast
    {
        public const int DefaultRuns = 5;
        const int SeedBase = 7100;

        public static OfferForecast Of(ProjectOffer offer, int runs = DefaultRuns)
        {
            var f = new OfferForecast { Runs = runs };
            int days = 0;
            double delivered = 0;
            for (int i = 0; i < runs; i++)
            {
                var def = OfficeContent.ProjectFor(offer);
                def.seed = SeedBase + i;
                f.TotalDays = def.totalDays;
                var r = AutoPlayer.PlayToEnd(new GameState(def));
                days += r.DaysUsed;
                delivered += r.TotalCards == 0 ? 0 : (double)r.Delivered / r.TotalCards;
                if (r.Reason == EndReason.AllDelivered) f.OnTime++;
            }
            f.AverageDays = runs == 0 ? 0 : (double)days / runs;
            f.DeliveredRate = runs == 0 ? 0 : delivered / runs;
            return f;
        }
    }
}
