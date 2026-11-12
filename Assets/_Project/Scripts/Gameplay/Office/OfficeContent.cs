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

        /// <summary>As 3 propostas abertas depois de <paramref name="contracts"/> contratos, com o valor pela reputação.</summary>
        public static List<ProjectOffer> OffersFor(int contracts, int reputation = CampaignRules.StartReputation) => new List<ProjectOffer>
        {
            Offer(contracts, OfferFit.Segura, SafeClients, 6, 18, 10000, reputation),
            Offer(contracts, OfferFit.NoTamanho, FitClients, 9, 20, 15000, reputation),
            Offer(contracts, OfferFit.Ambiciosa, BoldClients, 9, 14, 22000, reputation)
        };

        /// <summary>
        /// O quadro do projeto aceito: fase com equipe, riscos da dificuldade da campanha e o escopo da proposta.
        /// Com <paramref name="budget"/>, a verba do quadro é o caixa da empresa (ADR-0035).
        /// </summary>
        public static PhaseDefinition ProjectFor(ProjectOffer offer, int budget = 0, Difficulty difficulty = Difficulty.Normal, TeamDef team = null)
        {
            var def = Difficulties.Apply(TeamContent.Create(), difficulty);
            def.id = PhaseId;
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

        static ProjectOffer Offer(int contracts, OfferFit fit, string[] clients, int cards, int days, int value, int reputation) => new ProjectOffer
        {
            id = PhaseId + "-" + contracts + "-" + (int)fit,
            client = clients[contracts % clients.Length],
            projectName = "Sistema acadêmico",
            fit = fit,
            cards = cards,
            days = days,
            value = CampaignRules.ValueWithReputation(value, reputation)
        };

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
