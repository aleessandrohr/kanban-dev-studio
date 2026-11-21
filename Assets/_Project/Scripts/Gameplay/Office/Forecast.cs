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
        /// <summary>Gasto médio do projeto (salários e imprevistos).</summary>
        public int AverageCost;
        /// <summary>Lucro médio: receita do contrato menos o gasto.</summary>
        public int AverageProfit;

        public double SuccessRate => Runs == 0 ? 0 : (double)OnTime / Runs;
    }

    /// <summary>
    /// Simula o projeto com o jogador automático e sementes fixas (ADR-0023): mesma proposta, mesma previsão.
    /// É uma estimativa da capacidade do fluxo, não uma promessa.
    /// </summary>
    public static class Forecast
    {
        public const int DefaultRuns = 5;
        public const int SeedBase = 7100;

        /// <param name="budget">Verba do quadro (caixa da empresa com o sinal); 0 usa a da dificuldade.</param>
        /// <param name="team">Equipe atual da empresa; null usa a equipe inicial.</param>
        /// <param name="credit">Cria o crédito do banco para cada simulação (campanha); null joga sem banco.</param>
        public static OfferForecast Of(ProjectOffer offer, int budget = 0, int runs = DefaultRuns,
            Difficulty difficulty = Difficulty.Normal, TeamDef team = null, System.Func<CreditLine> credit = null, int seedBase = SeedBase)
        {
            var f = new OfferForecast { Runs = runs };
            if (runs <= 0) return f;

            long days = 0, cost = 0, profit = 0;
            double delivered = 0;
            for (int i = 0; i < runs; i++)
            {
                var def = OfficeContent.ProjectFor(offer, budget, difficulty, team);
                def.seed = seedBase + i;
                f.TotalDays = def.totalDays;
                var state = new GameState(def);
                var line = credit?.Invoke();
                state.UseCredit(line);
                var r = AutoPlayer.PlayToEnd(state, true);
                var s = Contract.Settle(offer, r, def.startBudget);
                if (line != null) s.cost += line.Borrowed;
                days += r.DaysUsed;
                cost += s.cost;
                profit += s.Profit;
                delivered += r.TotalCards == 0 ? 0 : (double)r.Delivered / r.TotalCards;
                if (r.Reason == EndReason.AllDelivered) f.OnTime++;
            }
            f.AverageDays = (double)days / runs;
            f.DeliveredRate = delivered / runs;
            f.AverageCost = (int)(cost / runs);
            f.AverageProfit = (int)(profit / runs);
            return f;
        }
    }
}
