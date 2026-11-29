using System;

namespace KanbanFactory.Gameplay
{
    /// <summary>Números da campanha numa dificuldade (ADR-0022): só números, o conteúdo dos projetos é o mesmo.</summary>
    public class CampaignSettings
    {
        public Difficulty difficulty;
        public int startCash;
        /// <summary>Salários e custo de contratação, em % do valor base.</summary>
        public int salaryPercent;
        /// <summary>Previsão por simulação no mural: só no Fácil (ADR-0047); nas outras o jogador estima.</summary>
        public bool forecastVisible;
        /// <summary>Chance dos contratempos do Pesadelo na campanha, em % da Partida rápida (a empresa vive vários projetos).</summary>
        public int setbackPercent = 100;
    }

    public static class CampaignRules
    {
        public const int StartReputation = 10;
        public const int PointsPerReputation = 100;
        public const int MaxTeam = 8;
        /// <summary>No máximo 4 pessoas por área (Desenvolvimento e Testes), com um Tech Lead em cada uma.</summary>
        public const int MaxPerArea = 4;
        /// <summary>Contratar custa uma semana do salário pedido (ADR-0035); demitir varia pela senioridade (ADR-0051).</summary>
        public const int HireCostDays = 5;

        public static CampaignSettings For(Difficulty d)
        {
            switch (d)
            {
                case Difficulty.Facil: return Settings(d, 35000, 80, true);
                case Difficulty.Dificil: return Settings(d, 20000, 120, false);
                case Difficulty.Pesadelo:
                    // Mais caixa que o Normal: os 16 eventos do modo pesam em qualquer escopo.
                    var s = Settings(d, 40000, 120, false);
                    s.setbackPercent = 50;
                    return s;
                default: return Settings(Difficulty.Normal, 25000, 100, false);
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

        static CampaignSettings Settings(Difficulty d, int cash, int salary, bool forecast) => new CampaignSettings
        {
            difficulty = d,
            startCash = cash,
            salaryPercent = salary,
            forecastVisible = forecast
        };
    }
}
