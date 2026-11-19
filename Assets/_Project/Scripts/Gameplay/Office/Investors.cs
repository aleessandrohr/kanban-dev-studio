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
                Id = "anjo", Name = "Investimento-anjo", Investor = GameText.Get("escritorio.investors.uma_ex_cto_que_acredita"), Tier = Tiers.Garage, Cash = 12500, Percent = 10,
                Detail = GameText.Get("escritorio.investors.dinheiro_para_sair_da_garagem")
            },
            new InvestorRound
            {
                Id = "seed", Name = GameText.Get("escritorio.investors.rodada_seed"), Investor = GameText.Get("escritorio.investors.aceleradora_de_startups"), Tier = Tiers.Small, Cash = 37500, Percent = 10,
                Detail = GameText.Get("escritorio.investors.para_contratar_e_assinar_ferramentas")
            },
            new InvestorRound
            {
                Id = "seriea", Name = GameText.Get("escritorio.investors.serie_a"), Investor = GameText.Get("escritorio.investors.fundo_de_venture_capital"), Tier = Tiers.Medium, Cash = 100000, Percent = 15,
                Detail = GameText.Get("escritorio.investors.crescer_rapido_o_fundo_quer")
            },
            new InvestorRound
            {
                Id = "serieb", Name = GameText.Get("escritorio.investors.serie_b"), Investor = GameText.Get("escritorio.investors.fundo_internacional"), Tier = Tiers.Large, Cash = 200000, Percent = 15,
                Detail = GameText.Get("escritorio.investors.dinheiro_para_disputar_o_topo")
            },
            new InvestorRound
            {
                Id = "ipo", Name = GameText.Get("escritorio.investors.abertura_de_capital_ipo"), Investor = GameText.Get("escritorio.investors.bolsa_de_valores"), Tier = Tiers.Giant, Cash = 500000, Percent = 20,
                Detail = GameText.Get("escritorio.investors.a_empresa_vira_de_capital")
            }
        };

        public static InvestorRound Find(string id) => Array.Find(All, r => r.Id == id);

        public static int CashOf(InvestorRound r, CampaignSettings s) => r.Cash * s.salaryPercent / 100;
    }
}
