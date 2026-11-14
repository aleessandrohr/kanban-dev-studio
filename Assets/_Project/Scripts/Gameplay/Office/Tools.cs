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

    /// <summary>Aba das Ferramentas onde o item aparece (ADR-0056).</summary>
    public enum ToolTab
    {
        Infrastructure,
        Licenses,
        Ai,
        Practices
    }

    /// <summary>
    /// Uma ferramenta da empresa (ADR-0056): licença assinada (despesa por dia de projeto, pode cancelar) ou compra
    /// única (prática, equipamento ou ambiente). O efeito vale em todo projeto depois da compra.
    /// </summary>
    public class ToolDef
    {
        public string Id;
        public string Name;
        /// <summary>O que muda no quadro, numa frase.</summary>
        public string Detail;
        /// <summary>Conceito de Kanban ou de Engenharia de Software que a ferramenta representa.</summary>
        public string Concept;
        public ToolTab Tab;
        /// <summary>Licença por dia de projeto; zero nas compras únicas.</summary>
        public int PerPersonPerDay;
        public int PerDay;
        /// <summary>Preço da compra única, em R$ do Normal; zero nas licenças.</summary>
        public int Price;
        /// <summary>Porte da empresa que libera (ADR-0055).</summary>
        public int Tier;
        public ToolEffects Effects = new ToolEffects();

        public bool IsSubscription => Price == 0;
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
        /// <summary>Risco de bug sem revisão de código (sem Pull Request).</summary>
        public double UnreviewedBug;
        /// <summary>Risco de bug com revisão por Pull Request.</summary>
        public double ReviewedBug;
    }

    /// <summary>
    /// Ferramentas da empresa (ADR-0053, ADR-0056): estações de trabalho, licenças, planos de IA e compras que
    /// otimizam o trabalho no quadro. Preços em R$ do Normal; a dificuldade escala como os salários.
    /// </summary>
    public static class Tools
    {
        // Licenças
        public const string Repo = "repo", Cloud = "nuvem", TestKit = "testes", Lint = "lint", Monitoring = "monitor";
        // Compras únicas
        public const string PullRequest = "pr", DefinitionOfDone = "dod", Wiki = "wiki", StalledUpgrade = "parados";
        public const string Pipeline = "cicd", Ergonomics = "ergo", Staging = "homolog", ForecastUpgrade = "previsao", FlowDiagram = "cfd";

        /// <summary>Estações (mesa e notebook) com que a empresa começa: uma por pessoa da equipe inicial.</summary>
        public const int StartSeats = 3;
        public const int SeatBasePrice = 1500;
        /// <summary>Cada estação nova custa 15% a mais que a anterior (espaço e infraestrutura).</summary>
        public const int SeatGrowthPercent = 115;
        /// <summary>Testes automatizados: rendimento nas colunas de Testes, em %.</summary>
        public const int TestKitPercent = 115;
        /// <summary>Alerta de cartão parado: dias pronto sem ninguém puxar.</summary>
        public const int StalledDays = 2;

        public static readonly ToolDef[] All =
        {
            // ---- Licenças (por dia de projeto) ----
            License(Repo, "Repositório Git e CI", "Código versionado e build a cada commit. Todo projeto pede.", "Controle de versão",
                0, perPerson: 4),
            License(Cloud, "Hospedagem na nuvem", "Servidor para publicar o portal e o app. Esses projetos pedem.", "Entrega em produção",
                0, perDay: 35),
            License(TestKit, "Testes automatizados", "QA rende 15% a mais e 15% menos bugs escapam. O app pede.", "Testes de regressão",
                Tiers.Small, perDay: 25, effects: new ToolEffects { testPercent = TestKitPercent, bugPercent = 85 }),
            License(Lint, "Análise estática de código", "Aponta erro comum antes do teste: 30% menos bugs.", "Qualidade na origem",
                Tiers.Small, perPerson: 2, effects: new ToolEffects { bugPercent = 70 }),
            License(Monitoring, "Monitoramento e alertas", "Bug em produção chega diagnosticado: o conserto pula os Testes.", "Observabilidade",
                Tiers.Large, perDay: 40, effects: new ToolEffects { smallBugs = true }),

            // ---- Infraestrutura (compra única) ----
            Purchase(Ergonomics, ToolTab.Infrastructure, "Mesas ergonômicas", "Cadeira boa e monitor extra: a stamina cai 20% mais devagar.", "Ritmo sustentável",
                Tiers.Small, 2000, new ToolEffects { staminaCostPercent = 80 }),
            Purchase(Pipeline, ToolTab.Infrastructure, "Pipeline de CI/CD", "Build, testes e publicação automáticos: 40% menos etapas travadas.", "Entrega contínua",
                Tiers.Small, 3500, new ToolEffects { delayPercent = 60 }),
            Purchase(Staging, ToolTab.Infrastructure, "Ambiente de homologação", "O cliente testa antes: 40% menos ajustes e 15% menos bugs.", "Validação antes da produção",
                Tiers.Medium, 2500, new ToolEffects { clientReviewPercent = 60, bugPercent = 85 }),

            // ---- Práticas do quadro (compra única: treinamento ou ferramenta de informação) ----
            Purchase(Wiki, ToolTab.Practices, "Wiki da equipe", "Contexto escrito: trocar de cartão custa menos (rendimento de 50% para 75%).", "Conhecimento compartilhado",
                Tiers.Garage, 800, new ToolEffects { contextSwitchBonus = 25 }),
            Purchase(PullRequest, ToolTab.Practices, "Revisão por Pull Request", "Outra pessoa revisa cada mudança: 30% menos bugs, e a IA passa a correr o risco baixo.", "Code Review",
                Tiers.Micro, 2000, new ToolEffects { bugPercent = 70, codeReview = true }),
            Purchase(DefinitionOfDone, ToolTab.Practices, "Definição de Pronto", "Critério de aceite combinado: o cliente pede 40% menos ajustes.", "Critério de aceite",
                Tiers.Micro, 1200, new ToolEffects { clientReviewPercent = 60 }),
            Purchase(StalledUpgrade, ToolTab.Practices, "Alerta de cartão parado", "Marca no quadro o cartão pronto há 2 dias sem ninguém puxar.", "Fluxo e gargalo",
                Tiers.Micro, 1000, null),
            Purchase(ForecastUpgrade, ToolTab.Practices, "Previsão de entrega (Monte Carlo)", "O mural mostra em quantas tentativas a equipe fecha no prazo e o lucro provável.", "Previsão probabilística",
                Tiers.Medium, 3000, null),
            Purchase(FlowDiagram, ToolTab.Practices, "Diagrama de fluxo (CFD)", "O resultado do projeto mostra o fluxo de cada dia: onde o trabalho acumulou.", "Métricas de fluxo",
                Tiers.Medium, 1500, null)
        };

        public static readonly ToolDef[] Licenses = Array.FindAll(All, t => t.IsSubscription);

        public static readonly ToolDef[] Upgrades = Array.FindAll(All, t => !t.IsSubscription);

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
                Plan = AiPlan.Agent, Name = "Agente de IA", Detail = "Faz tarefas inteiras sozinho. Sem revisão por PR, vira retrabalho.",
                LicensePerDay = 50, DevPercent = 170, TestPercent = 130, UnreviewedBug = 2.2, ReviewedBug = 1.2
            }
        };

        static ToolDef License(string id, string name, string detail, string concept, int tier, int perPerson = 0, int perDay = 0, ToolEffects effects = null) =>
            new ToolDef
            {
                Id = id, Name = name, Detail = detail, Concept = concept, Tab = ToolTab.Licenses, Tier = tier,
                PerPersonPerDay = perPerson, PerDay = perDay, Effects = effects ?? new ToolEffects()
            };

        static ToolDef Purchase(string id, ToolTab tab, string name, string detail, string concept, int tier, int price, ToolEffects effects) =>
            new ToolDef { Id = id, Name = name, Detail = detail, Concept = concept, Tab = tab, Tier = tier, Price = price, Effects = effects ?? new ToolEffects() };

        public static ToolDef Find(string id) => Array.Find(All, t => t.Id == id);

        public static ToolDef License(string id) => Array.Find(Licenses, l => l.Id == id);

        public static ToolDef Upgrade(string id) => Array.Find(Upgrades, u => u.Id == id);

        public static AiPlanDef Ai(AiPlan plan) => Array.Find(AiPlans, p => p.Plan == plan) ?? AiPlans[0];

        /// <summary>Licenças que o projeto pede: repositório sempre, nuvem no portal e no app, testes automatizados no app.</summary>
        public static List<string> RequiredFor(ProjectOffer offer)
        {
            var list = new List<string> { Repo };
            if (offer.template != ProjectTemplates.Academic) list.Add(Cloud);
            if (offer.template == ProjectTemplates.App) list.Add(TestKit);
            return list;
        }

        /// <summary>Efeito somado das licenças assinadas e das compras feitas, para o quadro.</summary>
        public static ToolEffects EffectsOf(IEnumerable<string> licenses, IEnumerable<string> upgrades)
        {
            var total = new ToolEffects();
            foreach (var id in licenses) total.Add(Find(id)?.Effects);
            foreach (var id in upgrades) total.Add(Find(id)?.Effects);
            return total;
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

        public static int UpgradePrice(ToolDef u, CampaignSettings s) => Scaled(u.Price, s);

        public static int AiLicense(AiPlan plan, CampaignSettings s) => Scaled(Ai(plan).LicensePerDay, s);

        static int Scaled(int value, CampaignSettings s) => value * s.salaryPercent / 100;
    }
}
