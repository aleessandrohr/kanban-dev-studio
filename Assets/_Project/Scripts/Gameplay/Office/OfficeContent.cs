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

        static readonly string[] SafeClients = { "COLÉGIO AURORA", "ESCOLA RIO CLARO", "CURSO PONTO ALTO" };
        static readonly string[] FitClients = { "FACULDADE HORIZONTE", "INSTITUTO VALE NOVO", "CENTRO UNIVERSITÁRIO SERRA" };
        static readonly string[] BoldClients = { "UNIVERSIDADE ATLAS", "REDE EDUCAR BRASIL", "GRUPO SABER INTEGRADO" };

        /// <summary>Folha por dia da equipe inicial no Normal; base das propostas quando a folha não é informada.</summary>
        public const int ReferencePayroll = 500;

        /// <summary>As 3 propostas abertas depois de <paramref name="contracts"/> contratos (ADR-0047).</summary>
        /// <remarks>
        /// A segura é sempre o sistema acadêmico pequeno. As outras duas usam o projeto mais avançado liberado
        /// (curva P1–P6). O valor sai do custo da equipe: folha do dia × dias de trabalho do escopo × margem
        /// do tipo de proposta, e a reputação aumenta até 50%. A ambiciosa tem o mesmo escopo da no tamanho
        /// em menos dias: paga pelo trabalho, não pelo prazo.
        /// </remarks>
        public static List<ProjectOffer> OffersFor(int contracts, int reputation = CampaignRules.StartReputation, int payroll = ReferencePayroll)
        {
            int t = ProjectTemplates.UnlockedFor(contracts);
            int extraDays = t * 5;
            int fitDays = 20 + extraDays;
            return new List<ProjectOffer>
            {
                Offer(contracts, OfferFit.Segura, SafeClients, ProjectTemplates.Academic, 6, 18, 18, payroll, reputation),
                Offer(contracts, OfferFit.NoTamanho, FitClients, t, 9, fitDays, fitDays, payroll, reputation),
                Offer(contracts, OfferFit.Ambiciosa, BoldClients, t, 9, 14 + extraDays * 3 / 4, fitDays, payroll, reputation)
            };
        }

        /// <summary>Margem sobre o custo dos salários, em %: a segura quase só paga a folha.</summary>
        public static int MarginPercent(OfferFit fit) => fit == OfferFit.Segura ? 115 : fit == OfferFit.NoTamanho ? 160 : 220;

        /// <summary>Multiplicador de atraso, bug e contratempo da proposta, em % dos riscos da dificuldade.</summary>
        public static int RiskPercent(OfferFit fit) => fit == OfferFit.Segura ? 50 : fit == OfferFit.NoTamanho ? 100 : 160;

        /// <summary>Custo dos salários se o projeto usar o prazo inteiro.</summary>
        public static int PayrollCost(ProjectOffer offer, int payroll) => payroll * offer.days;

        /// <summary>
        /// O quadro do projeto aceito: fase com equipe, riscos da dificuldade da campanha e o escopo da proposta.
        /// Com <paramref name="budget"/>, a verba do quadro é o caixa da empresa (ADR-0035).
        /// </summary>
        public static PhaseDefinition ProjectFor(ProjectOffer offer, int budget = 0, Difficulty difficulty = Difficulty.Normal, TeamDef team = null)
        {
            var def = Difficulties.Apply(ProjectTemplates.Create(offer.template, offer.stage), difficulty);
            def.id = PhaseId;
            def.setbackChance = def.setbackChance * CampaignRules.For(difficulty).setbackPercent / 100;
            ApplyOfferRisk(def, offer.fit);
            if (team != null) def.team = team;
            if (offer.cards > 0 && offer.cards < def.cards.Length)
            {
                var cards = new CardDef[offer.cards];
                Array.Copy(def.cards, cards, offer.cards);
                def.cards = cards;
            }
            if (offer.days > 0) def.totalDays = offer.days;
            if (budget > 0) def.startBudget = budget;
            // O nome do cliente vai no briefing: no topo do quadro só cabe o nome curto do projeto.
            def.briefing = "Contrato com " + Titled(offer.client) + ". " + def.briefing;
            return def;
        }

        public static string FitName(OfferFit fit)
        {
            switch (fit)
            {
                case OfferFit.Segura: return "SEGURA";
                case OfferFit.NoTamanho: return "NO TAMANHO";
                default: return "AMBICIOSA";
            }
        }

        static ProjectOffer Offer(int contracts, OfferFit fit, string[] clients, int template, int cards, int days, int workDays, int payroll, int reputation)
        {
            int baseValue = payroll * workDays * MarginPercent(fit) / 100;
            int value = CampaignRules.ValueWithReputation(baseValue, reputation);
            return new ProjectOffer
            {
                id = PhaseId + "-" + contracts + "-" + (int)fit,
                client = clients[contracts % clients.Length],
                projectName = ProjectTemplates.NameOf(template),
                template = template,
                fit = fit,
                cards = cards,
                days = days,
                value = (value + 25) / 50 * 50,
                stage = contracts
            };
        }

        /// <summary>A segura corre metade dos riscos da dificuldade; a ambiciosa, 60% a mais (teto de 95%).</summary>
        static void ApplyOfferRisk(PhaseDefinition def, OfferFit fit)
        {
            double k = RiskPercent(fit) / 100.0;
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
