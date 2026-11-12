using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Propostas do mural na Fase 6.5 (ADR-0043): o projeto da fase 1 com equipe, em três tamanhos de risco.
    /// Clientes fictícios, sem marca real (ADR-0027). A Fase 8 troca por projetos de escopo diferente.
    /// </summary>
    public static class OfficeContent
    {
        public const string PhaseId = "escritorio";

        static readonly string[] SafeClients = { "COLÉGIO AURORA", "ESCOLA RIO CLARO", "CURSO PONTO ALTO" };
        static readonly string[] FitClients = { "FACULDADE HORIZONTE", "INSTITUTO VALE NOVO", "CENTRO UNIVERSITÁRIO SERRA" };
        static readonly string[] BoldClients = { "UNIVERSIDADE ATLAS", "REDE EDUCAR BRASIL", "GRUPO SABER INTEGRADO" };

        /// <summary>As 3 propostas abertas depois de <paramref name="contracts"/> contratos fechados.</summary>
        public static List<ProjectOffer> OffersFor(int contracts) => new List<ProjectOffer>
        {
            Offer(contracts, OfferFit.Segura, SafeClients, Difficulty.Facil, 10000),
            Offer(contracts, OfferFit.NoTamanho, FitClients, Difficulty.Normal, 15000),
            Offer(contracts, OfferFit.Ambiciosa, BoldClients, Difficulty.Dificil, 22000)
        };

        /// <summary>
        /// O quadro do projeto aceito: fase com equipe na dificuldade da proposta. Com <paramref name="budget"/>,
        /// a verba do quadro é o caixa da empresa: salários e multas saem dele (ADR-0035).
        /// </summary>
        public static PhaseDefinition ProjectFor(ProjectOffer offer, int budget = 0)
        {
            var def = Difficulties.Apply(TeamContent.Create(), offer.difficulty);
            def.id = PhaseId;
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

        static ProjectOffer Offer(int contracts, OfferFit fit, string[] clients, Difficulty d, int value) => new ProjectOffer
        {
            id = PhaseId + "-" + contracts + "-" + (int)fit,
            client = clients[contracts % clients.Length],
            projectName = "Sistema acadêmico",
            fit = fit,
            difficulty = d,
            value = value
        };

        /// <summary>"FACULDADE HORIZONTE" → "Faculdade Horizonte", para o título do quadro.</summary>
        static string Titled(string upper)
        {
            var words = upper.ToLowerInvariant().Split(' ');
            for (int i = 0; i < words.Length; i++)
                if (words[i].Length > 0) words[i] = char.ToUpperInvariant(words[i][0]) + words[i].Substring(1);
            return string.Join(" ", words);
        }
    }
}
