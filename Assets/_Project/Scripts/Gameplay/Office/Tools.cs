using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Plano de IA da empresa (ADR-0053, ADR-0057): sem IA, assistente de código, agente ou squad de agentes.</summary>
    public enum AiPlan
    {
        None,
        Assistant,
        Agent,
        Squad
    }

    /// <summary>Aba de Stack e processos onde o item aparece (ADR-0056).</summary>
    public enum ToolTab
    {
        Infrastructure,
        Licenses,
        Ai,
        Practices
    }

    /// <summary>
    /// Um item de Stack e processos (ADR-0056, ADR-0057): licença assinada (despesa por dia de projeto, pode cancelar)
    /// ou compra única (prática, equipamento ou ambiente). O efeito vale em todo projeto depois da compra.
    /// Item essencial (<see cref="Starter"/>) já vem com a empresa: a compra sempre feita, a licença já assinada.
    /// </summary>
    public class ToolDef
    {
        public string Id;
        public string Name;
        /// <summary>O que muda no quadro, numa frase.</summary>
        public string Detail;
        /// <summary>Conceito de Kanban ou de Engenharia de Software que o item representa.</summary>
        public string Concept;
        public ToolTab Tab;
        /// <summary>Licença por dia de projeto; zero nas compras únicas.</summary>
        public int PerPersonPerDay;
        public int PerDay;
        /// <summary>Preço da compra única, em R$ do Normal; zero nas licenças.</summary>
        public int Price;
        /// <summary>Porte da empresa que libera (ADR-0055).</summary>
        public int Tier;
        /// <summary>Essencial: a empresa já começa com ele.</summary>
        public bool Starter;
        public ToolEffects Effects = new ToolEffects();

        public bool IsSubscription => Price == 0 && !(Starter && PerDay == 0 && PerPersonPerDay == 0);
    }

    /// <summary>Números de um plano de IA. O efeito no quadro é o de ADR-0037, com a força do plano.</summary>
    public class AiPlanDef
    {
        public AiPlan Plan;
        public string Name;
        public string Detail;
        /// <summary>Porte que libera o plano (ADR-0055).</summary>
        public int Tier;
        /// <summary>Licença por dia de cada pessoa que liga a IA.</summary>
        public int LicensePerDay;
        public int DevPercent;
        public int TestPercent;
        /// <summary>Risco de bug sem revisão de código (sem Pull Request).</summary>
        public double UnreviewedBug;
        /// <summary>Risco de bug com revisão por Pull Request.</summary>
        public double ReviewedBug;
    }

    /// <summary>
    /// Stack e processos da empresa (ADR-0053, ADR-0056, ADR-0057): estações de trabalho, licenças, IA e práticas que
    /// otimizam o trabalho no quadro. Cada aba tem item novo em todo porte, da garagem ao Gigante do software. Preços em R$ do
    /// Normal; a dificuldade escala como os salários.
    /// </summary>
    public static class Tools
    {
        // Licenças
        public const string Repo = "repo", Chat = "chat", Cloud = "nuvem", Prototype = "prototipo", TestKit = "testes", Lint = "lint";
        public const string DevEnv = "devenv", Monitoring = "monitor", Platform = "plataforma", Erp = "erp";
        // IA (licenças da aba IA)
        public const string AiChat = "iachat", AiReview = "iarevisao", AiCodebase = "iabase";
        // Infraestrutura
        public const string Backup = "backup", Pantry = "copa", Ergonomics = "ergo", Pipeline = "cicd", Staging = "homolog";
        public const string RestRoom = "descanso", Canary = "canario", Hybrid = "hibrido";
        // Práticas do quadro
        public const string KanbanBoard = "quadro", Daily = "daily", Wiki = "wiki", PullRequest = "pr", DefinitionOfDone = "dod";
        public const string StalledUpgrade = "parados", Retro = "retro", Mentoring = "mentoria", ForecastUpgrade = "previsao";
        public const string FlowDiagram = "cfd", Pairing = "par", Portfolio = "portfolio";

        /// <summary>Testes automatizados: rendimento nas colunas de Testes, em %.</summary>
        public const int TestKitPercent = 115;
        /// <summary>Alerta de cartão parado: dias pronto sem ninguém puxar.</summary>
        public const int StalledDays = 2;

        public static readonly ToolDef[] All =
        {
            // ---- Infraestrutura (compra única; as estações crescem sozinhas com o porte) ----
            Purchase(Backup, ToolTab.Infrastructure, "Nobreak e backup", "Queda de energia não derruba o dia: 15% menos etapas travadas.", "Continuidade",
                Tiers.Garage, 900, new ToolEffects { delayPercent = 85 }),
            Purchase(Pantry, ToolTab.Infrastructure, "Copa com café e lanche", "A equipe começa cada projeto animada: 20 de moral a mais.", "Clima da equipe",
                Tiers.Micro, 1500, new ToolEffects { moraleStartBonus = 20 }),
            Purchase(Ergonomics, ToolTab.Infrastructure, "Mesas ergonômicas", "Cadeira boa e monitor extra: a stamina cai 20% mais devagar.", "Ritmo sustentável",
                Tiers.Small, 2000, new ToolEffects { staminaCostPercent = 80 }),
            Purchase(Pipeline, ToolTab.Infrastructure, "Pipeline de CI/CD", "Build, testes e publicação automáticos: 40% menos etapas travadas.", "Entrega contínua",
                Tiers.Small, 3500, new ToolEffects { delayPercent = 60 }),
            Purchase(Staging, ToolTab.Infrastructure, "Ambiente de homologação", "O cliente testa antes: 40% menos ajustes e 15% menos bugs.", "Validação antes da produção",
                Tiers.Medium, 2500, new ToolEffects { clientReviewPercent = 60, bugPercent = 85 }),
            Purchase(RestRoom, ToolTab.Infrastructure, "Sala de descanso", "Quem descansa ou fica livre recupera 10 de stamina a mais por dia.", "Ritmo sustentável",
                Tiers.Medium, 3000, new ToolEffects { restGainBonus = 10 }),
            Purchase(Canary, ToolTab.Infrastructure, "Deploy canário e feature flags", "A mudança vai para poucos usuários antes: 15% menos bugs e 20% menos ajustes.", "Entrega segura",
                Tiers.Large, 3500, new ToolEffects { bugPercent = 85, clientReviewPercent = 80 }),
            Purchase(Hybrid, ToolTab.Infrastructure, "Escritório híbrido", "Casa e escritório: +10 de moral no início e stamina 10% mais lenta.", "Pessoas no centro",
                Tiers.Giant, 9000, new ToolEffects { moraleStartBonus = 10, staminaCostPercent = 90 }),

            // ---- Licenças (por dia de projeto) ----
            License(Repo, ToolTab.Licenses, "Repositório Git e CI", "Código versionado e build a cada commit. Todo projeto pede.", "Controle de versão",
                Tiers.Garage, perPerson: 4, starter: true),
            License(Chat, ToolTab.Licenses, "Chat da equipe", "Dúvida resolvida na hora: trocar de cartão rende 10 pontos a mais.", "Comunicação",
                Tiers.Garage, perPerson: 2, starter: true, effects: new ToolEffects { contextSwitchBonus = 10 }),
            License(Cloud, ToolTab.Licenses, "Hospedagem na nuvem", "Servidor para publicar o portal e o app. Esses projetos pedem.", "Entrega em produção",
                Tiers.Garage, perDay: 35),
            License(Erp, ToolTab.Licenses, "Gestão financeira (ERP)", "Em Finanças, a projeção do caixa nos próximos projetos e o orçamento de cada proposta.", "Planejamento financeiro",
                Tiers.Micro, perDay: 8),
            License(Prototype, ToolTab.Licenses, "Protótipo de telas", "O cliente aprova o desenho antes do código: 20% menos ajustes.", "Validar cedo",
                Tiers.Micro, perDay: 20, effects: new ToolEffects { clientReviewPercent = 80 }),
            License(TestKit, ToolTab.Licenses, "Testes automatizados", "QA rende 15% a mais e 15% menos bugs escapam. O app pede.", "Testes de regressão",
                Tiers.Small, perDay: 25, effects: new ToolEffects { testPercent = TestKitPercent, bugPercent = 85 }),
            License(Lint, ToolTab.Licenses, "Análise estática de código", "Aponta erro comum antes do teste: 30% menos bugs.", "Qualidade na origem",
                Tiers.Small, perPerson: 2, effects: new ToolEffects { bugPercent = 70 }),
            License(DevEnv, ToolTab.Licenses, "Ambiente de dev na nuvem", "O ambiente sobe pronto: trocar de cartão rende 15 pontos a mais.", "Onboarding rápido",
                Tiers.Medium, perPerson: 3, effects: new ToolEffects { contextSwitchBonus = 15 }),
            License(Monitoring, ToolTab.Licenses, "Monitoramento e alertas", "Bug em produção chega diagnosticado: o conserto pula os Testes.", "Observabilidade",
                Tiers.Large, perDay: 40, effects: new ToolEffects { smallBugs = true }),
            License(Platform, ToolTab.Licenses, "Plataforma interna de engenharia", "Deploy, banco e logs em autoatendimento: 40% menos etapas travadas.", "Engenharia de plataforma",
                Tiers.Giant, perDay: 60, effects: new ToolEffects { delayPercent = 60 }),

            // ---- IA (licenças; o plano de IA se escolhe à parte) ----
            License(AiChat, ToolTab.Ai, "Chat de IA para dúvidas", "Explica código desconhecido: trocar de cartão rende 10 pontos a mais.", "Aprendizado contínuo",
                Tiers.Garage, perPerson: 3, effects: new ToolEffects { contextSwitchBonus = 10 }),
            License(AiReview, ToolTab.Ai, "Revisão de código por IA", "Uma IA revisa cada mudança: o risco extra do código feito com IA cai 30%.", "Code Review",
                Tiers.Small, perDay: 20, effects: new ToolEffects { aiRiskPercent = 70 }),
            License(AiCodebase, ToolTab.Ai, "IA treinada no código da empresa", "Conhece a base inteira: risco da IA 40% menor e troca de cartão rende 10 a mais.", "Conhecimento do sistema",
                Tiers.Large, perDay: 50, effects: new ToolEffects { aiRiskPercent = 60, contextSwitchBonus = 10 }),

            // ---- Práticas do quadro (compra única: treinamento ou ferramenta de informação) ----
            Starter(KanbanBoard, "Quadro Kanban", "Todo o trabalho à vista, coluna por coluna, com limite de WIP.", "Visualizar o fluxo"),
            Starter(Daily, "Avisos do dia", "No fim de cada dia, o canto do quadro conta o que andou, o que travou e quem está cansado.", "Cadência"),
            Purchase(Wiki, ToolTab.Practices, "Wiki da equipe", "Contexto escrito: trocar de cartão custa menos (rendimento de 50% para 75%).", "Conhecimento compartilhado",
                Tiers.Garage, 800, new ToolEffects { contextSwitchBonus = 25 }),
            Purchase(PullRequest, ToolTab.Practices, "Revisão por Pull Request", "Outra pessoa revisa cada mudança: 30% menos bugs, e a IA passa a correr o risco baixo.", "Code Review",
                Tiers.Micro, 2000, new ToolEffects { bugPercent = 70, codeReview = true }),
            Purchase(DefinitionOfDone, ToolTab.Practices, "Definição de Pronto", "Critério de aceite combinado: o cliente pede 40% menos ajustes.", "Critério de aceite",
                Tiers.Micro, 1200, new ToolEffects { clientReviewPercent = 60 }),
            Purchase(StalledUpgrade, ToolTab.Practices, "Alerta de cartão parado", "Marca no quadro o cartão pronto há 2 dias sem ninguém puxar.", "Fluxo e gargalo",
                Tiers.Micro, 1000, null),
            Purchase(Retro, ToolTab.Practices, "Retrospectiva", "A equipe ajusta o processo a cada projeto: +5 de moral e 10% menos etapas travadas.", "Melhoria contínua",
                Tiers.Small, 1500, new ToolEffects { moraleStartBonus = 5, delayPercent = 90 }),
            Purchase(Mentoring, ToolTab.Practices, "Programa de mentoria", "Quem é mais experiente ensina: a equipe ganha 25% a mais de XP.", "Crescimento da equipe",
                Tiers.Small, 2000, new ToolEffects { xpPercent = 125 }),
            Purchase(ForecastUpgrade, ToolTab.Practices, "Previsão de entrega (Monte Carlo)", "O mural mostra em quantas tentativas a equipe fecha no prazo e o lucro provável.", "Previsão probabilística",
                Tiers.Medium, 3000, null),
            Purchase(FlowDiagram, ToolTab.Practices, "Diagrama de fluxo (CFD)", "O resultado do projeto mostra o fluxo de cada dia: onde o trabalho acumulou.", "Métricas de fluxo",
                Tiers.Medium, 1500, null),
            Purchase(Pairing, ToolTab.Practices, "Programação em par", "Duas pessoas no cartão rendem mais juntas: a segunda rende 70% em vez de 50%.", "Swarming",
                Tiers.Large, 4000, new ToolEffects { pairBonus = 20 }),
            Purchase(Portfolio, ToolTab.Practices, "Kanban de portfólio", "O cliente prioriza com você antes de começar: 30% menos ajustes e 10% menos etapas travadas.", "Kanban upstream",
                Tiers.Giant, 7000, new ToolEffects { clientReviewPercent = 70, delayPercent = 90 })
        };

        public static readonly ToolDef[] Licenses = Array.FindAll(All, t => t.IsSubscription);

        public static readonly ToolDef[] Upgrades = Array.FindAll(All, t => !t.IsSubscription);

        /// <summary>Licenças que toda empresa nova já tem assinadas.</summary>
        public static readonly string[] StarterLicenses = Array.ConvertAll(Array.FindAll(Licenses, t => t.Starter), t => t.Id);

        public static readonly AiPlanDef[] AiPlans =
        {
            new AiPlanDef { Plan = AiPlan.None, Name = "Sem IA", Detail = "Ninguém usa IA. Sem custo e sem risco extra.", Tier = Tiers.Garage, DevPercent = 100, TestPercent = 100, UnreviewedBug = 1, ReviewedBug = 1 },
            new AiPlanDef
            {
                Plan = AiPlan.Assistant, Name = "Assistente de código", Detail = "Sugere código enquanto a pessoa escreve.", Tier = Tiers.Micro,
                LicensePerDay = 20, DevPercent = 130, TestPercent = 110, UnreviewedBug = 1.5, ReviewedBug = 1.05
            },
            new AiPlanDef
            {
                Plan = AiPlan.Agent, Name = "Agente de IA", Detail = "Faz tarefas inteiras sozinho. Sem revisão por PR, vira retrabalho.", Tier = Tiers.Medium,
                LicensePerDay = 50, DevPercent = 170, TestPercent = 130, UnreviewedBug = 2.2, ReviewedBug = 1.2
            },
            new AiPlanDef
            {
                Plan = AiPlan.Squad, Name = "Squad de agentes", Detail = "Vários agentes dividem a tarefa e testam entre si. Sem revisão, o estrago é grande.", Tier = Tiers.Giant,
                LicensePerDay = 90, DevPercent = 200, TestPercent = 160, UnreviewedBug = 2.6, ReviewedBug = 1.2
            }
        };

        static ToolDef License(string id, ToolTab tab, string name, string detail, string concept, int tier, int perPerson = 0, int perDay = 0,
            bool starter = false, ToolEffects effects = null) =>
            new ToolDef
            {
                Id = id, Name = name, Detail = detail, Concept = concept, Tab = tab, Tier = tier, Starter = starter,
                PerPersonPerDay = perPerson, PerDay = perDay, Effects = effects ?? new ToolEffects()
            };

        static ToolDef Purchase(string id, ToolTab tab, string name, string detail, string concept, int tier, int price, ToolEffects effects) =>
            new ToolDef { Id = id, Name = name, Detail = detail, Concept = concept, Tab = tab, Tier = tier, Price = price, Effects = effects ?? new ToolEffects() };

        /// <summary>Prática que já vem com a empresa: a base do quadro, sem preço nem efeito extra.</summary>
        static ToolDef Starter(string id, string name, string detail, string concept) =>
            new ToolDef { Id = id, Name = name, Detail = detail, Concept = concept, Tab = ToolTab.Practices, Tier = Tiers.Garage, Starter = true };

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

        public static int UpgradePrice(ToolDef u, CampaignSettings s) => Scaled(u.Price, s);

        public static int AiLicense(AiPlan plan, CampaignSettings s) => Scaled(Ai(plan).LicensePerDay, s);

        static int Scaled(int value, CampaignSettings s) => value * s.salaryPercent / 100;
    }
}
