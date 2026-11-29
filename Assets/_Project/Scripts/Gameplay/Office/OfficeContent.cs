using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Propostas do mural (ADR-0023): o mesmo sistema acadêmico em três escopos (cartões e prazo).
    /// A dificuldade da campanha muda os riscos, não o escopo (ADR-0022). Clientes fictícios (ADR-0027).
    /// </summary>
    public static class OfficeContent
    {
        public const string PhaseId = "escritorio";

        static readonly string[] SafeClients = { GameText.Get("escritorio.office_content.colegio_aurora"), GameText.Get("escritorio.office_content.escola_rio_claro"), GameText.Get("escritorio.office_content.curso_ponto_alto") };
        static readonly string[] FitClients = { GameText.Get("escritorio.office_content.faculdade_horizonte"), GameText.Get("escritorio.office_content.instituto_vale_novo"), GameText.Get("escritorio.office_content.centro_universitario_serra") };
        static readonly string[] BoldClients = { GameText.Get("escritorio.office_content.universidade_atlas"), GameText.Get("escritorio.office_content.rede_educar_brasil"), GameText.Get("escritorio.office_content.grupo_saber_integrado") };

        /// <summary>Cartões da segura e da no tamanho pelo tamanho da equipe: 3 pessoas fazem 4 e 6; 5 fazem 6 e 9.</summary>
        public static int SafeCards(int people) => Math.Max(3, people + 1);

        public static int FitCards(int people) => Math.Max(5, (people * 3 + 3) / 2);

        /// <summary>Partidas simuladas para estimar quantos dias a equipe leva num escopo.</summary>
        public const int EstimateRuns = 5;
        const int EstimateSeed = 9100;
        const int OpenDeadline = 150;
        /// <summary>Beta.76: projetos da Multinacional podem durar um ano de jogo.</summary>
        const int MaxProjectWeeks = 52;
        public const int MaxActiveWeeklyCards = 12;
        static readonly int[,] weeklyScope =
        {
            // Beta.76: cartões por porte (Segura, No tamanho, Ambiciosa). O contrato cresce com a empresa.
            { 3, 4, 5 }, { 5, 6, 8 }, { 7, 9, 11 }, { 10, 13, 16 }, { 14, 18, 24 }, { 20, 28, 36 }
        };

        static readonly Dictionary<string, int> estimates = new Dictionary<string, int>();

        /// <summary>As 3 propostas abertas depois de <paramref name="contracts"/> contratos (ADR-0047, ADR-0051).</summary>
        /// <remarks>
        /// A segura é sempre o sistema acadêmico pequeno. As outras duas usam o projeto mais avançado liberado
        /// (curva P1–P6). O escopo cresce com a equipe. O prazo sai da estimativa da própria equipe (ver
        /// <see cref="EstimateDays"/>) com a folga do tipo de proposta. O valor é a folha do dia × o prazo (ou a estimativa, se maior) ×
        /// a margem do tipo, e a reputação aumenta até 50%. A ambiciosa tem o escopo da no tamanho, mais risco e
        /// prazo abaixo da estimativa.
        /// </remarks>
        /// <param name="team">Equipe da empresa, com os salários da campanha; null usa a equipe de 5 da Partida rápida.</param>
        public const int RevisedProductionRules = 1;
        public const int SingleDeliveryRules = 2;
        public const int CurrentContractRules = SingleDeliveryRules;

        public static List<ProjectOffer> OffersFor(int contracts, int reputation = CampaignRules.StartReputation,
            Difficulty difficulty = Difficulty.Normal, TeamDef team = null, int maxTemplate = -1, int tier = -1, int ownPayroll = 0, int rulesVersion = 0, int operatingCost = 0)
        {
            // Prazo e valor saem da equipe "de mercado", sem as ferramentas e licenças da empresa (ADR-0056):
            // assim o que a ferramenta economiza vira lucro de quem comprou, e não um prazo mais curto.
            // Beta.76: na campanha, a equipe de mercado mantém a IA do porte (ver Company.MarketTeamDef).
            bool marketAi = tier >= 0 && team != null && team.aiAvailable;
            team = (team ?? TeamContent.CreateTeam()).WithoutTools();
            team.aiAvailable = marketAi;
            int payroll = new TeamState(team).DailyCost();
            // Beta.70: o prazo é o da equipe de mercado, mas o cliente nunca paga menos que a folha da empresa. Assim crescer
            // além do mercado não dá prejuízo; o ganho vem de entregar antes do prazo.
            payroll = Math.Max(payroll, ownPayroll);
            // Sem teto, vale a curva antiga por contratos; a empresa passa o teto do seu porte (ADR-0055).
            int t = maxTemplate < 0 ? ProjectTemplates.UnlockedFor(contracts) : maxTemplate;
            if (team.weekly && tier >= 0)
            {
                var offers = new List<ProjectOffer>(3);
                int previous = 0, previousProfit = 0;
                int costForEstimate = operatingCost > 0 ? operatingCost : payroll;
                int profitSpread = Math.Max(100, (int)Math.Ceiling(costForEstimate / 1000.0) * 50);
                for (int i = 0; i < 3; i++)
                {
                    var fitKind = (OfferFit)i;
                    // Beta.72: cada porte tem seus projetos, do mais simples ao mais trabalhoso. A Segura fica com o primeiro, a
                    // Ambiciosa com o último, e a No tamanho alterna entre eles a cada rodada.
                    var projects = ProjectCatalog.ForTier(tier);
                    int template = i == 0 ? projects[0] : i == 2 ? projects[projects.Length - 1] : projects[contracts % projects.Length];
                    var clients = ProjectCatalog.Has(template) ? ProjectCatalog.ClientsOf(template) : i == 0 ? SafeClients : i == 1 ? FitClients : BoldClients;
                    var offer = Offer(contracts, fitKind, clients, template, weeklyScope[tier, i],
                        difficulty, team, payroll, reputation, 0, tier, previous, rulesVersion);
                    if (rulesVersion >= RevisedProductionRules)
                    {
                        int plannedCost = costForEstimate * offer.plannedWeeks;
                        int profit = offer.value - plannedCost;
                        if (i > 0 && profit < previousProfit + profitSpread)
                            offer.value = (plannedCost + previousProfit + profitSpread + 49) / 50 * 50;
                        previousProfit = offer.value - plannedCost;
                    }
                    previous = offer.days;
                    offers.Add(offer);
                }
                return offers;
            }
            int people = team.members.Length;
            int safeScope = team.weekly ? Math.Max(3, people - 1) : SafeCards(people);
            int fitScope = team.weekly ? people + 1 : FitCards(people);
            var safe = Offer(contracts, OfferFit.Segura, SafeClients, ProjectTemplates.Academic, safeScope, difficulty, team, payroll, reputation, 0);
            var fit = Offer(contracts, OfferFit.NoTamanho, FitClients, t, fitScope, difficulty, team, payroll, reputation, 0);
            // A ambiciosa nunca dá mais prazo que a no tamanho, mesmo quando o risco maior alonga a estimativa.
            int boldCap = team.weekly ? 0 : fit.days * BoldCapPercent / 100;
            var bold = Offer(contracts, OfferFit.Ambiciosa, BoldClients, t, team.weekly ? fitScope + 1 : fitScope, difficulty, team, payroll, reputation, boldCap);
            return new List<ProjectOffer> { safe, fit, bold };
        }

        /// <summary>Teto do prazo da ambiciosa, em % do prazo da no tamanho.</summary>
        public const int BoldCapPercent = 92;

        /// <summary>Prazo em % da estimativa: a segura tem folga; a ambiciosa pede jogar melhor que a estimativa.</summary>
        public static int SlackPercent(OfferFit fit) => fit == OfferFit.Segura ? 125 : fit == OfferFit.NoTamanho ? 110 : 95;

        /// <summary>
        /// Folga fixa em dias, além da porcentagem (parte 6): com uma pessoa por cartão a equipe é mais rápida e o prazo
        /// encurtou, então um dia de atraso ou de retrabalho pesava demais no projeto pequeno.
        /// </summary>
        public static int SlackDays(OfferFit fit) => fit == OfferFit.Segura ? 3 : fit == OfferFit.NoTamanho ? 2 : 1;

        /// <summary>Margem sobre o custo dos salários, em %: a segura quase só paga a folha.</summary>
        public static int MarginPercent(OfferFit fit) => fit == OfferFit.Segura ? 115 : fit == OfferFit.NoTamanho ? 160 : 220;

        /// <summary>Multiplicador de atraso, bug e contratempo da proposta, em % dos riscos da dificuldade.</summary>
        public static int RiskPercent(OfferFit fit) => fit == OfferFit.Segura ? 50 : fit == OfferFit.NoTamanho ? 100 : 160;

        /// <summary>Custo dos salários se o projeto usar o prazo inteiro.</summary>
        public static int PayrollCost(ProjectOffer offer, int payroll) => payroll * offer.days;

        /// <summary>Margem sobre a folha das semanas planejadas (beta.76: 100, 110 e 120; antes 150, 170 e 190).</summary>
        public static int WeeklyMarginPercent(OfferFit fit) => fit == OfferFit.Segura ? 100 : fit == OfferFit.NoTamanho ? 110 : 120;

        /// <summary>Quanto da folha cada semana de reserva cobra do cliente (beta.67).</summary>
        public const int ReservePayPercent = 0;

        /// <summary>Piso do contrato (beta.76): a folha das semanas planejadas e metade da reserva. Usar a reserva toda custa lucro.</summary>
        public const int DeadlineFloorPercent = 100;

        /// <summary>Quanto da reserva entra no piso (beta.76): inteira na Startup e na Micro, metade na Pequena, nada depois.</summary>
        public static int ReserveFloorPercentFor(int tier) => tier <= Tiers.Micro ? 100 : tier == Tiers.Small ? 50 : 0;

        /// <summary>
        /// Dias que a equipe leva no escopo (ADR-0051): a mediana de algumas partidas do jogador automático
        /// cuidadoso, com sementes fixas, sem prazo e sem falta de caixa. Assim a estimativa vê o que a conta
        /// simples não vê: filas, gargalo de QA, cartões acima do nível de quem faz e cansaço. Fica guardada por
        /// equipe e escopo, porque o mural é lido muitas vezes.
        /// </summary>
        public static int EstimateDays(ProjectOffer draft, Difficulty difficulty, TeamDef team) => EstimateDays(draft, difficulty, team, false);

        static int EstimateDays(ProjectOffer draft, Difficulty difficulty, TeamDef team, bool withoutDisruptions)
        {
            string key = KeyOf(draft, difficulty, team) + (withoutDisruptions ? "|base" : "|risk");
            if (estimates.TryGetValue(key, out int cached)) return cached;

            var days = new List<int>();
            // Escopos grandes (beta.76) pedem menos simulações: o mural precisa abrir rápido no navegador.
            int runs = withoutDisruptions ? 1 : team.weekly ? (draft.cards > 16 ? 16 : draft.cards > 10 ? 24 : 48) : EstimateRuns;
            if (withoutDisruptions)
            {
                team = team.WithoutTools();
                team.absenceChance = team.vacationChance = 0;
            }
            for (int i = 0; i < runs; i++)
            {
                var def = ProjectFor(draft, 0, difficulty, team);
                if (withoutDisruptions)
                {
                    def.events = Array.Empty<EventDef>();
                    def.campaignEvents = null;
                    def.risk = null;
                    def.setbackChance = def.clientReviewChance = 0;
                }
                def.totalDays = OpenDeadline;
                def.startBudget = 1000000;
                def.seed = EstimateSeed + i;
                var r = AutoPlayer.PlayToEnd(new GameState(def), true);
                days.Add(r != null && (!team.weekly || r.Reason == EndReason.AllDelivered) ? r.DaysUsed : team.weekly ? OpenDeadline + 1 : OpenDeadline);
            }
            days.Sort();
            int median = draft.weeklyFlow && !withoutDisruptions
                ? days[(int)Math.Ceiling(days.Count * (draft.fit == OfferFit.Segura ? 0.94 : draft.fit == OfferFit.NoTamanho ? 0.78 : 0.59)) - 1]
                : team.weekly && !withoutDisruptions ? WeeklyDeadline(days, draft.fit) : days[days.Count / 2];
            if (estimates.Count > 200) estimates.Clear();
            estimates[key] = median;
            return median;
        }

        static int WeeklyDeadline(List<int> durations, OfferFit fit)
        {
            double target = fit == OfferFit.Segura ? 0.92 : fit == OfferFit.NoTamanho ? 0.74 : 0.50;
            int best = Math.Max(3, Math.Min(MaxProjectWeeks, durations[0]));
            double gap = double.MaxValue;
            for (int weeks = best; weeks <= MaxProjectWeeks; weeks++)
            {
                int onTime = durations.FindAll(duration => duration <= weeks).Count;
                double distance = Math.Abs((double)onTime / durations.Count - target);
                if (distance >= gap) continue;
                best = weeks;
                gap = distance;
            }
            return best;
        }

        /// <summary>
        /// O quadro do projeto aceito: fase com equipe, riscos da dificuldade da campanha e o escopo da proposta.
        /// Com <paramref name="budget"/>, a verba do quadro é o caixa da empresa (ADR-0035).
        /// </summary>
        public static PhaseDefinition ProjectFor(ProjectOffer offer, int budget = 0, Difficulty difficulty = Difficulty.Normal, TeamDef team = null)
        {
            var def = Difficulties.Apply(ProjectTemplates.Create(offer.template, offer.stage), difficulty);
            // Beta.75: os projetos do catálogo não falam de reitoria nem de alunos nos eventos.
            if (ProjectCatalog.Has(offer.template)) ProjectCatalog.Neutralize(def);
            def.id = PhaseId;
            def.weekly = team != null && team.weekly;
            def.progressiveContracts = def.weekly && offer.Progressive;
            def.weeklyPlanning = def.progressiveContracts && offer.weeklyPlanning;
            def.weeklyFlow = def.weeklyPlanning && offer.weeklyFlow;
            def.projectResults = def.progressiveContracts && offer.projectResults;
            def.contextualCampaignEvents = def.projectResults && offer.contextualCampaignEvents;
            def.contractValue = offer.value;
            def.contractRulesVersion = offer.rulesVersion;
            def.revisedContractRules = offer.rulesVersion >= RevisedProductionRules && def.projectResults;
            def.contractFinePercent = offer.finePercent;
            if (def.progressiveContracts) def.dependencyMap = false;
            if (def.weekly)
            {
                def.totalDays = 8;
                def.targetCycleTime = System.Math.Max(2, (def.targetCycleTime + 4) / 5);
                def.scoring.bonusDeadlineDay = def.totalDays;
                foreach (var card in def.cards)
                    if (card.dueDays > 0) card.dueDays = System.Math.Max(2, (card.dueDays + 4) / 5);
                var scheduled = new List<EventDef>();
                foreach (var ev in def.events ?? Array.Empty<EventDef>())
                {
                    if (offer.stage == 0)
                    {
                        if (offer.fit == OfferFit.Segura) continue;
                        if (offer.fit == OfferFit.NoTamanho && ev.id != "ev-defeito-critico") continue;
                        if (offer.fit == OfferFit.Ambiciosa && ev.id != "ev-pedido-urgente") continue;
                    }
                    if (ev.injectCard != null && offer.fit == OfferFit.Segura) continue;
                    // Beta.76: o risco faz sentido com o porte; auditoria e falha de segurança são problema de empresa média para cima.
                    if (offer.Progressive && offer.tier >= 0 && offer.tier < EventTier(ev.id)) continue;
                    if (ev.injectCard != null && scheduled.Exists(e => e.injectCard != null)) continue;
                    ev.day = Math.Max(2, (ev.day + 3) / 4);
                    if (ev.injectCard != null && ev.injectCard.dueDays > 0)
                        ev.injectCard.dueDays = 3;
                    scheduled.Add(ev);
                }
                // Alterna a prioridade de eventos elegíveis ao mesmo tempo entre contratos.
                int first = scheduled.Count == 0 ? 0 : offer.stage % scheduled.Count;
                var ordered = scheduled.GetRange(first, scheduled.Count - first);
                ordered.AddRange(scheduled.GetRange(0, first));
                def.events = ordered.ToArray();
                def.setbackRolls = 1;
            }
            // ADR-0106: na campanha os eventos são trocas, sem resposta certa e sem dano obrigatório.
            if (def.projectResults) EventTradeOffs.Apply(def);
            def.setbackChance = def.setbackChance * CampaignRules.For(difficulty).setbackPercent / 100;
            ApplyOfferRisk(def, offer.fit, offer.Progressive ? offer.tier : -1);
            if (def.weekly && !def.progressiveContracts && offer.stage >= 8 && offer.template == ProjectTemplates.App && offer.fit != OfferFit.Segura)
            {
                foreach (var card in def.cards)
                {
                    card.work[0] += 2;
                    if (!string.IsNullOrEmpty(card.dependsOn)) card.work[1]++;
                }
            }
            if (team != null) def.team = team;
            if (def.progressiveContracts && offer.tier > 0)
                def.cards = ProjectTemplates.WeeklyScope(offer, def.cards);
            else if (offer.cards > 0 && offer.cards < def.cards.Length)
                def.cards = Pick(def.cards, offer.cards, offer.fit == OfferFit.Segura);
            if (def.revisedContractRules) ProjectTemplates.BalanceWeeklyWork(def.cards, offer.tier);
            if (offer.days > 0) def.totalDays = offer.days;
            if (def.weekly) def.scoring.bonusDeadlineDay = def.totalDays;
            if (def.weekly)
            {
                def.setbackChance *= offer.stage == 0 && offer.fit == OfferFit.Segura ? 0.15 : 0.50;
                def.clientReviewChance *= 0.65;
                if (def.risk != null)
                {
                    def.risk.delayChance *= 0.55;
                    def.risk.bugChance *= 0.65;
                    if (def.progressiveContracts && offer.tier > Tiers.Garage && offer.tier <= Tiers.Small)
                    {
                        def.risk.bugChance *= 0.70;
                        def.clientReviewChance *= 0.75;
                    }
                    if (offer.stage == 0 && offer.fit == OfferFit.Segura)
                    {
                        def.risk.maxBugs = 1;
                        def.risk.delayChance = Math.Min(0.015, def.risk.delayChance);
                        def.risk.bugChance = Math.Min(0.015, def.risk.bugChance);
                    }
                }
            }
            bool hasSplit = Array.Exists(def.cards, c => c.milestone == 1)
                && Array.Exists(def.cards, c => c.milestone == 0)
                && !Array.Exists(def.cards, c => c.milestone == 1 && !string.IsNullOrEmpty(c.dependsOn)
                    && Array.Exists(def.cards, other => other.id == c.dependsOn && other.milestone != 1));
            def.sequentialDelivery = def.weeklyPlanning && offer.rulesVersion < SingleDeliveryRules && offer.sequentialDelivery && hasSplit;
            if (def.sequentialDelivery)
            {
                def.finalDeliveryName = ProjectCatalog.Has(offer.template) ? ProjectCatalog.FinalOf(offer.template)
                    : GameText.Get(offer.template == ProjectTemplates.App ? "quadro.phase.app_final" : "quadro.phase.portal_final");
            }
            bool legacyMilestone = def.progressiveContracts && !def.weeklyPlanning && offer.days >= 10 && offer.tier >= Tiers.Micro;
            if (def.sequentialDelivery && difficulty == Difficulty.Pesadelo && offer.tier >= Tiers.Large)
            {
                // Contratos grandes em dois quadros preservam margem para retrabalho sequencial.
                def.setbackChance *= 0.70;
                def.clientReviewChance *= 0.75;
                if (def.risk != null) def.risk.bugChance *= 0.80;
            }
            MilestoneRules.Build(def, offer.value, def.sequentialDelivery || legacyMilestone);
            if (def.projectResults && !(offer.stage == 0 && offer.fit == OfferFit.Segura))
            {
                // ADR-0106, etapa 2 (o primeiro contrato seguro fica sem sorteio, para aprender o quadro): eventos da campanha sorteados nas semanas, pelo porte e na escala do contrato.
                def.campaignTier = Math.Max(0, offer.tier);
                def.campaignEvents = CampaignEvents.For(def, def.campaignTier, def.contextualCampaignEvents);
            }
            if (budget > 0) def.startBudget = budget;
            // O nome do cliente vai no briefing: no topo do quadro só cabe o nome curto do projeto.
            string client = GameText.Get("escritorio.office_content.contrato_com") + " " + Titled(offer.client) + ".";
            def.briefing = def.projectResults ? client : client + " " + def.briefing;
            return def;
        }

        public static string FitName(OfferFit fit)
        {
            switch (fit)
            {
                case OfferFit.Segura: return GameText.Get("escritorio.office_content.segura");
                case OfferFit.NoTamanho: return GameText.Get("escritorio.office_content.no_tamanho");
                default: return GameText.Get("escritorio.office_content.ambiciosa");
            }
        }

        static ProjectOffer Offer(int contracts, OfferFit fit, string[] clients, int template, int cards,
            Difficulty difficulty, TeamDef team, int payroll, int reputation, int maxDays, int tier = -1, int previous = 0, int rulesVersion = 0)
        {
            var offer = new ProjectOffer
            {
                id = PhaseId + "-" + contracts + "-" + (int)fit,
                client = clients[(contracts + (ProjectCatalog.Has(template) ? (int)fit : 0)) % clients.Length],
                projectName = ProjectTemplates.NameOf(template),
                template = template,
                fit = fit,
                cards = cards,
                stage = contracts,
                rulesVersion = rulesVersion,
                tier = Math.Max(0, tier),
                finePercent = tier < 0 ? 0 : FinePercent(tier, fit),
                weeklyPlanning = team.weekly && tier >= 0,
                weeklyFlow = team.weekly && tier >= 0,
                projectResults = team.weekly && tier >= 0
            };
            int pricingWeeks;
            if (offer.weeklyFlow)
            {
                offer.plannedWeeks = EstimateDays(offer, difficulty, team, true);
                if (rulesVersion < SingleDeliveryRules && tier >= Tiers.Micro && offer.plannedWeeks >= 10)
                {
                    offer.sequentialDelivery = true;
                    offer.plannedWeeks = EstimateDays(offer, difficulty, team, true);
                }
                int riskWeeks = EstimateDays(offer, difficulty, team);
                int minimumReserve = fit == OfferFit.Segura ? 3 + offer.plannedWeeks / 6
                    : fit == OfferFit.NoTamanho ? 2 + offer.plannedWeeks / 8 : 1 + offer.plannedWeeks / 12;
                if (contracts == 0 && tier == Tiers.Garage && fit == OfferFit.Segura) riskWeeks += 2;
                // Beta.76: o prazo nunca passa de um ano de jogo, mesmo quando a estimativa com riscos não fecha.
                offer.plannedWeeks = Math.Min(offer.plannedWeeks, MaxProjectWeeks);
                offer.days = Math.Min(MaxProjectWeeks + minimumReserve, Math.Max(Math.Max(previous + 1, offer.plannedWeeks + minimumReserve), Math.Min(riskWeeks, MaxProjectWeeks)));
                pricingWeeks = offer.days;
            }
            else
            {
                int estimate = team.weekly && contracts == 0 && fit == OfferFit.Segura
                    ? difficulty == Difficulty.Pesadelo ? 5 : 4
                    : EstimateDays(offer, difficulty, team);
                offer.days = team.weekly
                    ? Math.Max(3, estimate)
                    : Math.Max(5, (estimate * SlackPercent(fit) + 99) / 100 + SlackDays(fit));
                if (maxDays > 0 && offer.days > maxDays)
                {
                    offer.days = maxDays;
                    estimate = maxDays * 100 / SlackPercent(fit);
                }
                pricingWeeks = Math.Max(estimate, offer.days);
            }
            int baseValue;
            if (offer.weeklyFlow)
            {
                // O cliente paga o escopo, não o prazo (beta.67): o plano sai com a margem do risco, e a reserva cobre metade
                // da folha. Assim a proposta mais arriscada não ganha mais só por ter mais folga. O piso garante que entregar
                // dentro do prazo, mesmo usando a reserva toda, nunca dá prejuízo.
                int reserveWeeks = Math.Max(0, offer.days - offer.plannedWeeks);
                long scope = (long)payroll * offer.plannedWeeks * WeeklyMarginPercent(fit) / 100;
                long reserve = (long)payroll * reserveWeeks * ReservePayPercent / 100;
                // A reserva entra no piso inteira nos portes pequenos e some da Média em diante (ReserveFloorPercentFor).
                long floor = (long)payroll * (offer.plannedWeeks * DeadlineFloorPercent + reserveWeeks * ReserveFloorPercentFor(tier)) / 100;
                baseValue = (int)Math.Max(scope + reserve, floor);
            }
            else
            {
                // O valor do contrato cobre a folha do prazo, incluindo as semanas reservadas.
                int margin = team.weekly ? (fit == OfferFit.Segura ? 115 : fit == OfferFit.NoTamanho ? 140 : 175) : MarginPercent(fit);
                baseValue = payroll * pricingWeeks * margin / 100;
            }
            int value = team.weekly ? baseValue * (100 + Math.Max(0, reputation - 10) / 9) / 100 : CampaignRules.ValueWithReputation(baseValue, reputation);
            offer.value = (value + 25) / 50 * 50;
            return offer;
        }

        static string KeyOf(ProjectOffer o, Difficulty difficulty, TeamDef team)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(o.rulesVersion).Append('|').Append(team.weekly).Append('|').Append(o.weeklyPlanning).Append('|').Append(o.weeklyFlow).Append('|').Append(o.sequentialDelivery).Append('|').Append(o.finePercent).Append('|').Append(o.tier).Append('|').Append(o.template).Append('|').Append(o.stage).Append('|').Append(o.cards).Append('|').Append((int)o.fit).Append('|').Append((int)difficulty);
            foreach (var m in team.members)
                sb.Append('|').Append((int)m.seniority).Append(':').Append((int)m.skill).Append(':').Append((int)m.trait);
            foreach (var member in team.initialWellbeing)
                sb.Append('|').Append(member.id).Append(':').Append(member.stamina)
                    .Append(':').Append(member.vacationStartsIn).Append(':').Append(member.vacationWeeksLeft);
            sb.Append('|').Append(Math.Min(2, team.campaignWeeksPlayed)).Append('|').Append(team.absenceChance);
            sb.Append('|').Append(team.aiAvailable).Append('|').Append(team.testToolPercent);
            if (team.aiAvailable)
                sb.Append('|').Append(team.aiDevPercent).Append('|').Append(team.aiTestPercent)
                    .Append('|').Append(team.aiUnreviewedBugModifier).Append('|').Append(team.aiReviewedBugModifier);
            var tools = team.tools;
            if (tools != null)
                sb.Append('|').Append(tools.devPercent).Append('|').Append(tools.testPercent)
                    .Append('|').Append(tools.bugPercent).Append('|').Append(tools.clientReviewPercent).Append('|').Append(tools.delayPercent)
                    .Append('|').Append(tools.staminaCostPercent).Append('|').Append(tools.restGainBonus)
                    .Append('|').Append(tools.codeReview).Append('|').Append(tools.smallBugs).Append('|').Append(tools.aiRiskPercent);
            return sb.ToString();
        }

        /// <summary>
        /// Os cartões do escopo. A segura leva os mais simples (menor complexidade), para uma equipe de júniores
        /// conseguir entregar; as outras levam os primeiros do projeto. A ordem do backlog se mantém.
        /// </summary>
        static CardDef[] Pick(CardDef[] all, int count, bool simplest)
        {
            var chosen = new List<int>();
            for (int i = 0; i < all.Length; i++) chosen.Add(i);
            if (simplest) chosen.Sort((a, b) => all[a].Complexity != all[b].Complexity ? all[a].Complexity.CompareTo(all[b].Complexity) : a.CompareTo(b));
            chosen.RemoveRange(count, chosen.Count - count);
            chosen.Sort();
            var cards = new CardDef[count];
            for (int i = 0; i < count; i++) cards[i] = all[chosen[i]];
            return cards;
        }

        /// <summary>
        /// Multa do contrato em % do valor (beta.76): cresce com o porte e com o risco da proposta. A Startup erra barato;
        /// a Multinacional responde por contratos que valem milhões.
        /// </summary>
        public static int FinePercent(int tier, OfferFit fit)
        {
            int t = Math.Max(Tiers.Garage, Math.Min(Tiers.Max, tier));
            return FineBase[t] + (int)fit * FineStep[t];
        }

        static readonly int[] FineBase = { 10, 15, 15, 20, 25, 26 };
        static readonly int[] FineStep = { 5, 5, 7, 8, 7, 7 };

        /// <summary>Chance de atraso e de bug pelo porte, em % (beta.76): contrato grande tem mais partes para dar errado.</summary>
        public static int TierRiskPercent(int tier) => tier < 0 ? 100 : 80 + 10 * Math.Max(Tiers.Garage, Math.Min(Tiers.Max, tier));

        /// <summary>
        /// Porte a partir do qual o evento aparece no contrato (beta.76): pedido do cliente, escopo, defeito e férias valem
        /// sempre; demonstração e requisito a partir da Micro; fornecedor, homologação e dados errados a partir da Pequena;
        /// auditoria e falha de segurança a partir da Média.
        /// </summary>
        public static int EventTier(string id)
        {
            switch (id)
            {
                case "pes-demo":
                case "pes-requisito": return Tiers.Micro;
                case "pes-fornecedor":
                case "pes-homologacao":
                case "pes-hotfix-notas": return Tiers.Small;
                case "pes-auditoria":
                case "pes-hotfix-seguranca": return Tiers.Medium;
                default: return Tiers.Garage;
            }
        }

        /// <summary>A segura corre metade dos riscos da dificuldade; a ambiciosa, 60% a mais; o porte soma de 0,8× a 1,3× (teto de 95%).</summary>
        static void ApplyOfferRisk(PhaseDefinition def, OfferFit fit, int tier = -1)
        {
            double k = RiskPercent(fit) / 100.0 * TierRiskPercent(tier) / 100.0;
            def.setbackChance = Math.Min(0.95, def.setbackChance * k);
            if (def.risk == null) return;
            // Cópia: o RiskDef pode ser o mesmo objeto da definição da dificuldade.
            def.risk = new RiskDef
            {
                delayChance = Math.Min(0.95, def.risk.delayChance * k),
                bugChance = Math.Min(0.95, def.risk.bugChance * k),
                maxBugs = def.risk.maxBugs
            };
        }

        /// <summary>"FACULDADE HORIZONTE" → "Faculdade Horizonte", para o briefing.</summary>
        static string Titled(string upper)
        {
            var words = upper.ToLowerInvariant().Split(' ');
            for (int i = 0; i < words.Length; i++)
                if (words[i].Length > 0) words[i] = char.ToUpperInvariant(words[i][0]) + words[i].Substring(1);
            return string.Join(" ", words);
        }
    }
}
