using System;

namespace KanbanFactory.Gameplay
{
    /// <summary>Uma rodada de investimento (ADR-0058): quem investe, quanto entra no caixa e a parte da empresa que vai junto.</summary>
    public class InvestorRound
    {
        public string Id;
        public string Name;
        public string Investor;
        public string Detail;
        /// <summary>Porte da empresa que abre a rodada (ADR-0055).</summary>
        public int Tier;
        /// <summary>Dinheiro que entra, em R$ do Normal.</summary>
        public int Cash;
        /// <summary>Parte da empresa vendida, em %: vira essa fatia do lucro de cada projeto daqui em diante.</summary>
        public int Percent;
    }

    /// <summary>
    /// Investidores por porte (ADR-0058), da garagem ao IPO. Cada rodada se aceita uma vez. Investimento não é empréstimo:
    /// não tem parcela nem juros, mas quem investe fica com uma parte do lucro de todo projeto, para sempre (diluição).
    /// </summary>
    public static class Investors
    {
        public static readonly InvestorRound[] All =
        {
            new InvestorRound
            {
                Id = "anjo", Name = "Investimento-anjo", Investor = "Uma ex-CTO que acredita na equipe", Tier = Tiers.Garage, Cash = 5000, Percent = 10,
                Detail = "Dinheiro para sair da garagem. Ela pede uma parte pequena e paciência."
            },
            new InvestorRound
            {
                Id = "seed", Name = "Rodada seed", Investor = "Aceleradora de startups", Tier = Tiers.Small, Cash = 15000, Percent = 10,
                Detail = "Para contratar e assinar ferramentas antes de os contratos grandes chegarem."
            },
            new InvestorRound
            {
                Id = "seriea", Name = "Série A", Investor = "Fundo de venture capital", Tier = Tiers.Medium, Cash = 40000, Percent = 15,
                Detail = "Crescer rápido: o fundo quer escala e cobra uma fatia maior."
            },
            new InvestorRound
            {
                Id = "serieb", Name = "Série B", Investor = "Fundo internacional", Tier = Tiers.Large, Cash = 80000, Percent = 15,
                Detail = "Dinheiro para disputar o topo do ranking com as grandes."
            },
            new InvestorRound
            {
                Id = "ipo", Name = "Abertura de capital (IPO)", Investor = "Bolsa de valores", Tier = Tiers.BigTech, Cash = 200000, Percent = 20,
                Detail = "A empresa vira de capital aberto: muito caixa, e os acionistas levam parte de cada lucro."
            }
        };

        public static InvestorRound Find(string id) => Array.Find(All, r => r.Id == id);

        public static int CashOf(InvestorRound r, CampaignSettings s) => r.Cash * s.salaryPercent / 100;
    }
}
