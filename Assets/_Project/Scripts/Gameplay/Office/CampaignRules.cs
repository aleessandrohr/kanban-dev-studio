namespace KanbanFactory.Gameplay
{
    /// <summary>Números da campanha numa dificuldade (ADR-0022): só números, o conteúdo dos projetos é o mesmo.</summary>
    public class CampaignSettings
    {
        public Difficulty difficulty;
        public int startCash;
        /// <summary>Juros por dia sobre a dívida, em milésimos (10 = 1% ao dia).</summary>
        public int dailyInterestPermille;
        public int creditBase;
        public int creditPerReputation;
        /// <summary>Salários e custo de contratação, em % do valor base.</summary>
        public int salaryPercent;
        /// <summary>Previsão por simulação no mural: só no Fácil (ADR-0047); nas outras o jogador estima.</summary>
        public bool forecastVisible;
        /// <summary>Chance dos contratempos do Pesadelo na campanha, em % da Partida rápida (a empresa vive vários projetos).</summary>
        public int setbackPercent = 100;

        public double DailyRate => dailyInterestPermille / 1000.0;
    }

    public static class CampaignRules
    {
        public const int StartReputation = 10;
        public const int MaxTeam = 8;
        /// <summary>Contratar custa uma semana de salário; demitir também (ADR-0035).</summary>
        public const int HireCostDays = 5;
        public const int FireCostDays = 5;
        /// <summary>Parte do lucro de cada projeto que abate a dívida sozinha (ADR-0025).</summary>
        public const int AutoRepayPercent = 50;

        public static CampaignSettings For(Difficulty d)
        {
            switch (d)
            {
                case Difficulty.Facil: return Settings(d, 14000, 5, 4000, 200, 80, true);
                case Difficulty.Dificil: return Settings(d, 8000, 15, 2500, 120, 120, false);
                case Difficulty.Pesadelo:
                    // Mesmo caixa do Pesadelo na Partida rápida: os 16 eventos do modo pesam em qualquer escopo.
                    var s = Settings(d, 16000, 20, 4000, 100, 120, false);
                    s.setbackPercent = 50;
                    return s;
                default: return Settings(Difficulty.Normal, 10000, 10, 3000, 150, 100, false);
            }
        }

        /// <summary>Reputação 0 a 100 depois do projeto: entregar sobe (mais com estrelas), não concluir cai.</summary>
        public static int ReputationAfter(int reputation, bool completed, int stars)
        {
            int next = completed ? reputation + 5 + 3 * stars : reputation - 8;
            return next < 0 ? 0 : next > 100 ? 100 : next;
        }

        /// <summary>Clientes melhores com mais reputação (ADR-0023): o valor sobe até 50%.</summary>
        public static int ValueWithReputation(int value, int reputation) => value * (200 + reputation) / 200;

        static CampaignSettings Settings(Difficulty d, int cash, int interest, int creditBase, int perRep, int salary, bool forecast) => new CampaignSettings
        {
            difficulty = d,
            startCash = cash,
            dailyInterestPermille = interest,
            creditBase = creditBase,
            creditPerReputation = perRep,
            salaryPercent = salary,
            forecastVisible = forecast
        };
    }
}
