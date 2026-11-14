using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Plano de IA da empresa (ADR-0053): sem IA, assistente de código ou agente.</summary>
    public enum AiPlan
    {
        None,
        Assistant,
        Agent
    }

    /// <summary>Licença de software: despesa por dia de projeto, por pessoa ou fixa (ADR-0053).</summary>
    public class LicenseDef
    {
        public string Id;
        public string Name;
        public string Detail;
        public int PerPersonPerDay;
        public int PerDay;
    }

    /// <summary>Números de um plano de IA. O efeito no quadro é o de ADR-0037, com a força do plano.</summary>
    public class AiPlanDef
    {
        public AiPlan Plan;
        public string Name;
        public string Detail;
        /// <summary>Licença por dia de cada pessoa que liga a IA na daily.</summary>
        public int LicensePerDay;
        public int DevPercent;
        public int TestPercent;
        public double UnreviewedBug;
        public double ReviewedBug;
    }

    /// <summary>Melhoria do quadro, comprada uma vez: liga uma informação no projeto.</summary>
    public class UpgradeDef
    {
        public string Id;
        public string Name;
        public string Detail;
        public int Price;
    }

    /// <summary>
    /// Ferramentas da empresa (ADR-0053): estações de trabalho (assentos), licenças que os projetos pedem, o plano
    /// de IA e as melhorias do quadro. Preços em R$ do Normal; a dificuldade escala como os salários.
    /// </summary>
    public static class Tools
    {
        public const string Repo = "repo", Cloud = "nuvem", TestKit = "testes";
        public const string ForecastUpgrade = "previsao", StalledUpgrade = "parados";

        /// <summary>Estações (mesa e notebook) com que a empresa começa: uma por pessoa da equipe inicial.</summary>
        public const int StartSeats = 3;
        public const int SeatBasePrice = 1500;
        /// <summary>Cada estação nova custa 15% a mais que a anterior (espaço e infraestrutura).</summary>
        public const int SeatGrowthPercent = 115;
        /// <summary>Testes automatizados: rendimento nas colunas de Testes, em %.</summary>
        public const int TestKitPercent = 115;
        /// <summary>Alerta de cartão parado: dias pronto sem ninguém puxar.</summary>
        public const int StalledDays = 2;

        public static readonly LicenseDef[] Licenses =
        {
            new LicenseDef { Id = Repo, Name = "Repositório e CI", Detail = "Código, Code Review e integração contínua. Todo projeto pede.", PerPersonPerDay = 4 },
            new LicenseDef { Id = Cloud, Name = "Nuvem para Deploy", Detail = "Servidor de produção. Pedido quando o quadro tem Deploy.", PerDay = 35 },
            new LicenseDef { Id = TestKit, Name = "Testes automatizados", Detail = "O app pede. QA rende 15% a mais nos Testes.", PerDay = 25 }
        };

        public static readonly AiPlanDef[] AiPlans =
        {
            new AiPlanDef { Plan = AiPlan.None, Name = "Sem IA", Detail = "Ninguém usa IA. Sem custo e sem risco extra.", DevPercent = 100, TestPercent = 100, UnreviewedBug = 1, ReviewedBug = 1 },
            new AiPlanDef
            {
                Plan = AiPlan.Assistant, Name = "Assistente de código", Detail = "Sugere código enquanto a pessoa escreve.",
                LicensePerDay = 20, DevPercent = 130, TestPercent = 110, UnreviewedBug = 1.5, ReviewedBug = 1.05
            },
            new AiPlanDef
            {
                Plan = AiPlan.Agent, Name = "Agente de IA", Detail = "Faz tarefas inteiras sozinho. Sem revisão, vira retrabalho.",
                LicensePerDay = 50, DevPercent = 170, TestPercent = 130, UnreviewedBug = 2.2, ReviewedBug = 1.2
            }
        };

        public static readonly UpgradeDef[] Upgrades =
        {
            new UpgradeDef { Id = ForecastUpgrade, Name = "Simulação de prazo", Detail = "Mostra no mural a previsão por simulação (Monte Carlo) em qualquer dificuldade.", Price = 3000 },
            new UpgradeDef { Id = StalledUpgrade, Name = "Alerta de cartão parado", Detail = "Marca no quadro o cartão pronto há 2 dias sem ninguém puxar.", Price = 1000 }
        };

        public static LicenseDef License(string id) => Array.Find(Licenses, l => l.Id == id);

        public static AiPlanDef Ai(AiPlan plan) => Array.Find(AiPlans, p => p.Plan == plan) ?? AiPlans[0];

        public static UpgradeDef Upgrade(string id) => Array.Find(Upgrades, u => u.Id == id);

        /// <summary>Licenças que o projeto da proposta pede: repositório sempre, nuvem com Deploy, testes no app.</summary>
        public static List<string> RequiredFor(ProjectOffer offer)
        {
            var list = new List<string> { Repo };
            if (offer.stage >= ProjectTemplates.DeployFrom) list.Add(Cloud);
            if (offer.template == ProjectTemplates.App) list.Add(TestKit);
            return list;
        }

        /// <summary>Despesa do dia com as licenças assinadas, na dificuldade da campanha.</summary>
        public static int LicenseCost(IEnumerable<string> owned, int people, CampaignSettings s)
        {
            int total = 0;
            foreach (var id in owned)
            {
                var l = License(id);
                if (l != null) total += l.PerDay + l.PerPersonPerDay * people;
            }
            return Scaled(total, s);
        }

        /// <summary>Preço da próxima estação: base × 1,15 por estação além das iniciais, arredondado a R$ 50.</summary>
        public static int SeatPrice(int seats, CampaignSettings s)
        {
            double price = SeatBasePrice;
            for (int i = StartSeats; i < seats; i++) price = price * SeatGrowthPercent / 100;
            return (Scaled((int)Math.Round(price), s) + 25) / 50 * 50;
        }

        public static int UpgradePrice(UpgradeDef u, CampaignSettings s) => Scaled(u.Price, s);

        public static int AiLicense(AiPlan plan, CampaignSettings s) => Scaled(Ai(plan).LicensePerDay, s);

        static int Scaled(int value, CampaignSettings s) => value * s.salaryPercent / 100;
    }
}
