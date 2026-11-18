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

    /// <summary>Tipo de melhoria: a aba onde a linha aparece (ADR-0067).</summary>
    public enum ToolTab
    {
        Team,
        Quality,
        Flow,
        Infrastructure,
        Ai
    }

    /// <summary>
    /// Um nível de uma linha de melhoria (ADR-0056, ADR-0067): licença assinada (despesa por dia de projeto, pode cancelar)
    /// ou compra única (prática, equipamento ou ambiente). O efeito vale em todo projeto depois da compra, e os níveis
    /// de uma linha somam: o nível II acrescenta ao I.
    /// </summary>
    public class ToolDef
    {
        public string Id;
        public string Name;
        /// <summary>O que muda no quadro, numa frase (a vantagem).</summary>
        public string Detail;
        /// <summary>O preço que não está no custo: limite, troca ou quando não rende (a desvantagem).</summary>
        public string Downside;
        /// <summary>Conceito de Kanban ou de Engenharia de Software que o item representa.</summary>
        public string Concept;
        public ToolTab Tab;
        /// <summary>Licença por dia de projeto; zero nas compras únicas.</summary>
        public int PerPersonPerDay;
        public int PerDay;
        /// <summary>Preço da compra única, em R$ do Normal; zero nas licenças.</summary>
        public int Price;
        /// <summary>Porte da empresa que libera este nível (ADR-0055).</summary>
        public int Tier;
        /// <summary>Linha de melhoria a que pertence e o nível dentro dela (1 = I).</summary>
        public string Line;
        public int Level;
        public ToolEffects Effects = new ToolEffects();

        public bool IsSubscription => Price == 0;
    }

    /// <summary>
    /// Linha de melhoria (ADR-0067): um cartão na tela, com níveis que se compram em ordem. A linha aparece no porte
    /// do nível I; cada nível seguinte tem o próprio porte mínimo.
    /// </summary>
    public class ToolLine
    {
        public string Id;
        public string Name;
        /// <summary>O problema que a linha resolve, numa frase.</summary>
        public string Summary;
        public ToolTab Tab;
        public ToolDef[] Levels;

        /// <summary>Porte em que a linha aparece para compra.</summary>
        public int Tier => Levels[0].Tier;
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
    /// Melhorias da empresa (ADR-0053, ADR-0056, ADR-0067): linhas por tipo (equipe, qualidade, fluxo, infraestrutura e
    /// IA), cada uma com níveis que o porte libera. A empresa começa sem nenhuma. Preços em R$ do Normal; a dificuldade
    /// escala como os salários.
    /// </summary>
    public static class Tools
    {
        // Infraestrutura
        public const string Repo = "repo", Cloud = "nuvem", Erp = "erp", Backup = "backup", Pipeline = "cicd", Platform = "plataforma";
        // Equipe
        public const string Pantry = "copa", Ergonomics = "ergo", RestRoom = "descanso", Hybrid = "hibrido";
        public const string Chat = "chat", Wiki = "wiki", DevEnv = "devenv", Retro = "retro", Mentoring = "mentoria", Pairing = "par";
        // Qualidade
        public const string PullRequest = "pr", Lint = "lint", TestKit = "testes", Staging = "homolog", Canary = "canario", Monitoring = "monitor";
        public const string DefinitionOfDone = "dod", Prototype = "prototipo", Portfolio = "portfolio";
        // Fluxo e métricas
        public const string StalledUpgrade = "parados", FlowDiagram = "cfd", ForecastUpgrade = "previsao";
        public const string AutoDev = "escaladev", AutoQa = "escalaqa", AutoReview = "escalarevisao";
        // IA (licenças; o plano de IA se escolhe à parte)
        public const string AiChat = "iachat", AiReview = "iarevisao", AiCodebase = "iabase";

        /// <summary>Testes automatizados: rendimento nas colunas de Testes, em %.</summary>
        public const int TestKitPercent = 115;
        /// <summary>Alerta de cartão parado: dias pronto sem ninguém puxar.</summary>
        public const int StalledDays = 2;

        public static readonly ToolDef[] All =
        {
            // ---- Infraestrutura ----
            License(Repo, "Repositório Git e CI", "Código versionado e build a cada commit. Todo projeto pede: aceitar o contrato assina.",
                "Licença por pessoa: a despesa cresce com a equipe.", "Controle de versão", Tiers.Garage, perPerson: 4),
            License(Cloud, "Hospedagem na nuvem", "Servidor para publicar o portal e o app. Esses projetos pedem: aceitar o contrato assina.",
                "Despesa fixa por dia de projeto, mesmo no projeto que não publica nada.", "Entrega em produção", Tiers.Garage, perDay: 35),
            License(Erp, "Gestão financeira (ERP)", "Em Finanças, a projeção do caixa nos próximos projetos e o orçamento de cada proposta.",
                "Não acelera o quadro: só mostra o caixa.", "Planejamento financeiro", Tiers.Micro, perDay: 8),
            Purchase(Backup, "Nobreak e backup", "Queda de energia não derruba o dia: 15% menos etapas travadas.",
                "Só protege contra a queda de energia; o resto do atraso continua.", "Continuidade", Tiers.Garage, 900, new ToolEffects { delayPercent = 85 }),
            Purchase(Pipeline, "Pipeline de CI/CD", "Build, testes e publicação automáticos: 40% menos etapas travadas.",
                "Caro: só se paga quando o projeto tem muitas etapas para travar.", "Entrega contínua", Tiers.Small, 3500, new ToolEffects { delayPercent = 60 }),
            License(Platform, "Plataforma interna de engenharia", "Deploy, banco e logs em autoatendimento: corta mais 40% das etapas travadas.",
                "A assinatura mais cara da infraestrutura, paga todo dia de projeto.", "Engenharia de plataforma", Tiers.Giant, perDay: 60,
                effects: new ToolEffects { delayPercent = 60 }),

            // ---- Equipe ----
            Purchase(Pantry, "Copa com café e lanche", "A equipe começa cada projeto animada: 20 de moral a mais.",
                "Vale só no começo: bug e atraso ainda derrubam a moral.", "Clima da equipe", Tiers.Micro, 1500, new ToolEffects { moraleStartBonus = 20 }),
            Purchase(Ergonomics, "Mesas ergonômicas", "Cadeira boa e monitor extra: a stamina cai 20% mais devagar.",
                "Não recupera stamina: quem está exausto ainda precisa de folga.", "Ritmo sustentável", Tiers.Small, 2000, new ToolEffects { staminaCostPercent = 80 }),
            Purchase(RestRoom, "Sala de descanso", "Quem descansa ou fica livre recupera 10 de stamina a mais por dia.",
                "Só ajuda quem está livre ou de folga, não quem trabalha.", "Ritmo sustentável", Tiers.Medium, 3000, new ToolEffects { restGainBonus = 10 }),
            Purchase(Hybrid, "Escritório híbrido", "Casa e escritório: +10 de moral no início e stamina 10% mais lenta.",
                "O nível mais caro da linha, com ganho menor que os anteriores.", "Pessoas no centro", Tiers.Giant, 9000,
                new ToolEffects { moraleStartBonus = 10, staminaCostPercent = 90 }),
            License(Chat, "Chat da equipe", "Dúvida resolvida na hora: trocar de cartão rende 10 pontos a mais.",
                "Licença por pessoa; só ajuda quando alguém troca de cartão.", "Comunicação", Tiers.Garage, perPerson: 2,
                effects: new ToolEffects { contextSwitchBonus = 10 }),
            Purchase(Wiki, "Wiki da equipe", "Contexto escrito: trocar de cartão custa menos (rendimento de 50% para 75%).",
                "Só ajuda na troca de cartão; não acelera quem continua no mesmo.", "Conhecimento compartilhado", Tiers.Garage, 800,
                new ToolEffects { contextSwitchBonus = 25 }),
            License(DevEnv, "Ambiente de dev na nuvem", "O ambiente sobe pronto: trocar de cartão rende mais 15 pontos.",
                "Licença por pessoa; o efeito é o mesmo tipo do chat e da wiki.", "Onboarding rápido", Tiers.Medium, perPerson: 3,
                effects: new ToolEffects { contextSwitchBonus = 15 }),
            Purchase(Retro, "Retrospectiva", "A equipe ajusta o processo a cada projeto: +5 de moral e 10% menos etapas travadas.",
                "Efeito pequeno: vale pelo hábito de melhorar.", "Melhoria contínua", Tiers.Small, 1500, new ToolEffects { moraleStartBonus = 5, delayPercent = 90 }),
            Purchase(Mentoring, "Programa de mentoria", "Quem é mais experiente ensina: a equipe ganha 25% a mais de XP.",
                "XP não entrega projeto: o retorno vem nas promoções.", "Crescimento da equipe", Tiers.Small, 2000, new ToolEffects { xpPercent = 125 }),
            Purchase(Pairing, "Programação em par", "Duas pessoas no cartão rendem mais juntas: a segunda rende 70% em vez de 50%.",
                "Só rende com gente sobrando para formar par.", "Swarming", Tiers.Large, 4000, new ToolEffects { pairBonus = 20 }),

            // ---- Qualidade ----
            Purchase(PullRequest, "Revisão por Pull Request", "Outra pessoa revisa cada mudança: 30% menos bugs, e a IA passa a correr o risco baixo.",
                "Não acelera: o ganho é menos bug e menos reprovação no QA.", "Code Review", Tiers.Micro, 2000,
                new ToolEffects { bugPercent = 70, codeReview = true }),
            License(Lint, "Análise estática de código", "Aponta erro comum antes do teste: corta mais 30% dos bugs.",
                "Licença por pessoa, paga mesmo nos projetos fáceis.", "Qualidade na origem", Tiers.Small, perPerson: 2,
                effects: new ToolEffects { bugPercent = 70 }),
            License(TestKit, "Testes automatizados", "QA rende 15% a mais e 15% menos bugs escapam. O app pede: aceitar o contrato assina.",
                "Despesa por dia de projeto.", "Testes de regressão", Tiers.Small, perDay: 25,
                effects: new ToolEffects { testPercent = TestKitPercent, bugPercent = 85 }),
            Purchase(Staging, "Ambiente de homologação", "O cliente testa antes: 40% menos ajustes e 15% menos bugs.",
                "Não acelera o quadro: só evita ajuste e bug.", "Validação antes da produção", Tiers.Medium, 2500,
                new ToolEffects { clientReviewPercent = 60, bugPercent = 85 }),
            Purchase(Canary, "Deploy canário e feature flags", "A mudança vai para poucos usuários antes: 15% menos bugs e 20% menos ajustes.",
                "Caro para o efeito; vale em projeto grande.", "Entrega segura", Tiers.Large, 3500,
                new ToolEffects { bugPercent = 85, clientReviewPercent = 80 }),
            License(Monitoring, "Monitoramento e alertas", "Bug em produção chega diagnosticado: o conserto pula os Testes.",
                "Não evita o bug: só deixa o conserto menor.", "Observabilidade", Tiers.Large, perDay: 40, effects: new ToolEffects { smallBugs = true }),
            Purchase(DefinitionOfDone, "Definição de Pronto", "Critério de aceite combinado: o cliente pede 40% menos ajustes.",
                "Não muda bug nem prazo, só os ajustes do cliente.", "Critério de aceite", Tiers.Micro, 1200, new ToolEffects { clientReviewPercent = 60 }),
            License(Prototype, "Protótipo de telas", "O cliente aprova o desenho antes do código: corta mais 20% dos ajustes.",
                "Despesa por dia, mesmo no projeto pequeno.", "Validar cedo", Tiers.Micro, perDay: 20, effects: new ToolEffects { clientReviewPercent = 80 }),
            Purchase(Portfolio, "Kanban de portfólio", "O cliente prioriza com você antes de começar: 30% menos ajustes e 10% menos etapas travadas.",
                "O nível mais caro da qualidade, só no topo.", "Kanban upstream", Tiers.Giant, 7000,
                new ToolEffects { clientReviewPercent = 70, delayPercent = 90 }),

            // ---- Fluxo e métricas ----
            Purchase(StalledUpgrade, "Alerta de cartão parado", "Marca no quadro o cartão pronto há 2 dias sem ninguém puxar.",
                "Só avisa: puxar o cartão continua com você.", "Fluxo e gargalo", Tiers.Micro, 1000, null),
            Purchase(FlowDiagram, "Diagrama de fluxo (CFD)", "O resultado do projeto mostra o fluxo de cada dia: onde o trabalho acumulou.",
                "Só aparece no resultado, depois do projeto.", "Métricas de fluxo", Tiers.Medium, 1500, null),
            Purchase(ForecastUpgrade, "Previsão de entrega (Monte Carlo)", "O mural mostra em quantas tentativas a equipe fecha no prazo e o lucro provável.",
                "Só informa o mural; não muda o quadro.", "Previsão probabilística", Tiers.Medium, 3000, null),
            Purchase(AutoDev, "Escala automática de Dev", "No quadro, o botão da coluna deixa a escala de Dev automática: o jogo põe cada dev no cartão certo ao encerrar o dia.",
                "Você deixa de escolher quem pega cada cartão de Dev.", "Automação do processo", Tiers.Micro, 1500, new ToolEffects { autoDev = true }),
            Purchase(AutoQa, "Escala automática de QA", "A escala dos testes também pode ficar automática.",
                "Você deixa de escolher quem testa cada cartão.", "Automação do processo", Tiers.Small, 2500, new ToolEffects { autoQa = true }),
            Purchase(AutoReview, "Escala automática de Code Review", "A escala da revisão de código também pode ficar automática.",
                "Você deixa de escolher quem revisa cada cartão.", "Automação do processo", Tiers.Medium, 2000, new ToolEffects { autoReview = true }),

            // ---- IA ----
            License(AiChat, "Chat de IA para dúvidas", "Explica código desconhecido: trocar de cartão rende 10 pontos a mais.",
                "Licença por pessoa; não acelera quem continua no mesmo cartão.", "Aprendizado contínuo", Tiers.Garage, perPerson: 3,
                effects: new ToolEffects { contextSwitchBonus = 10 }),
            License(AiReview, "Revisão de código por IA", "Uma IA revisa cada mudança: o risco extra do código feito com IA cai 30%.",
                "Sem plano de IA, não rende nada.", "Code Review", Tiers.Small, perDay: 20, effects: new ToolEffects { aiRiskPercent = 70 }),
            License(AiCodebase, "IA treinada no código da empresa", "Conhece a base inteira: risco da IA 40% menor e troca de cartão rende 10 a mais.",
                "Assinatura cara; só vale com plano de IA.", "Conhecimento do sistema", Tiers.Large, perDay: 50,
                effects: new ToolEffects { aiRiskPercent = 60, contextSwitchBonus = 10 })
        };

        /// <summary>As linhas de melhoria, na ordem da tela (ADR-0067). Os níveis somam o efeito.</summary>
        public static readonly ToolLine[] Lines =
        {
            Line("codigo", ToolTab.Infrastructure, "Código e versão", "Todo projeto pede um repositório.", Repo),
            Line("hospedagem", ToolTab.Infrastructure, "Hospedagem", "Portal e app precisam de um servidor.", Cloud),
            Line("entrega", ToolTab.Infrastructure, "Entrega contínua", "Menos etapa travada no último dia.", Backup, Pipeline, Platform),
            Line("financas", ToolTab.Infrastructure, "Gestão financeira", "Ver o caixa antes de aceitar.", Erp),
            Line("bemestar", ToolTab.Team, "Bem-estar", "Moral e stamina aguentam mais.", Pantry, Ergonomics, RestRoom, Hybrid),
            Line("comunicacao", ToolTab.Team, "Comunicação", "Trocar de cartão custa menos.", Chat, Wiki, DevEnv),
            Line("crescimento", ToolTab.Team, "Crescimento da equipe", "A equipe aprende e se ajuda.", Retro, Mentoring, Pairing),
            Line("revisao", ToolTab.Quality, "Revisão de código", "O defeito é achado antes do teste.", PullRequest, Lint),
            Line("testes", ToolTab.Quality, "Testes e produção", "Menos bug chega ao cliente.", TestKit, Staging, Canary, Monitoring),
            Line("cliente", ToolTab.Quality, "Validação com o cliente", "Menos ajuste pedido no Pronto.", DefinitionOfDone, Prototype, Portfolio),
            Line("visao", ToolTab.Flow, "Visão do fluxo", "Ver o gargalo e prever a entrega.", StalledUpgrade, FlowDiagram, ForecastUpgrade),
            Line("escala", ToolTab.Flow, "Automação da escala", "Quem pega cada cartão, sem você escolher.", AutoDev, AutoQa, AutoReview),
            Line("ia", ToolTab.Ai, "Ferramentas de IA", "Usar a IA com menos risco.", AiChat, AiReview, AiCodebase)
        };

        public static readonly ToolDef[] Licenses = Array.FindAll(All, t => t.IsSubscription);

        public static readonly ToolDef[] Upgrades = Array.FindAll(All, t => !t.IsSubscription);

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

        static ToolDef License(string id, string name, string detail, string downside, string concept, int tier, int perPerson = 0, int perDay = 0,
            ToolEffects effects = null) =>
            new ToolDef
            {
                Id = id, Name = name, Detail = detail, Downside = downside, Concept = concept, Tier = tier,
                PerPersonPerDay = perPerson, PerDay = perDay, Effects = effects ?? new ToolEffects()
            };

        static ToolDef Purchase(string id, string name, string detail, string downside, string concept, int tier, int price, ToolEffects effects) =>
            new ToolDef { Id = id, Name = name, Detail = detail, Downside = downside, Concept = concept, Tier = tier, Price = price, Effects = effects ?? new ToolEffects() };

        /// <summary>Monta a linha e marca em cada item a linha, o nível e a aba.</summary>
        static ToolLine Line(string id, ToolTab tab, string name, string summary, params string[] levels)
        {
            var defs = Array.ConvertAll(levels, Find);
            for (int i = 0; i < defs.Length; i++)
            {
                defs[i].Line = id;
                defs[i].Level = i + 1;
                defs[i].Tab = tab;
            }
            return new ToolLine { Id = id, Tab = tab, Name = name, Summary = summary, Levels = defs };
        }

        public static ToolDef Find(string id) => Array.Find(All, t => t.Id == id);

        public static ToolDef License(string id) => Array.Find(Licenses, l => l.Id == id);

        public static ToolDef Upgrade(string id) => Array.Find(Upgrades, u => u.Id == id);

        public static ToolLine LineOf(ToolDef t) => t == null ? null : Array.Find(Lines, l => l.Id == t.Line);

        public static ToolLine FindLine(string id) => Array.Find(Lines, l => l.Id == id);

        /// <summary>Nível anterior na linha (null no nível I).</summary>
        public static ToolDef Previous(ToolDef t)
        {
            var line = LineOf(t);
            return line == null || t.Level <= 1 ? null : line.Levels[t.Level - 2];
        }

        /// <summary>Níveis romanos da tela.</summary>
        public static string Roman(int level) => level == 1 ? "I" : level == 2 ? "II" : level == 3 ? "III" : level == 4 ? "IV" : level.ToString();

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

        /// <summary>Licença por dia do item, na dificuldade (por pessoa ou fixa).</summary>
        public static int LicensePrice(ToolDef l, CampaignSettings s) => Scaled(l.PerPersonPerDay > 0 ? l.PerPersonPerDay : l.PerDay, s);

        public static int AiLicense(AiPlan plan, CampaignSettings s) => Scaled(Ai(plan).LicensePerDay, s);

        static int Scaled(int value, CampaignSettings s) => value * s.salaryPercent / 100;
    }
}
