using System;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Dicas da campanha sem o mentor (ADR-0106, etapa 3): o Téo aparece só nas apresentações do primeiro escritório e do
    /// primeiro quadro. Depois, cada mecânica nova (melhoria comprada, porte novo, ajuda entre colegas) é explicada uma
    /// vez, numa frase, na faixa de feedback do quadro ou na barra do escritório. A marca de "visto" é a mesma do mentor,
    /// então saves antigos não repetem o que já foi explicado.
    /// </summary>
    public class CampaignTip
    {
        public string Id;
        public MentorPlace Place;
        public string TitleKey;
        public string[] TextKeys;
        public Func<Company, bool> When;
        public Func<GameState, bool> OnBoard;

        public string Title => GameText.Get(TitleKey);

        public string Text(Company c)
        {
            var parts = new string[TextKeys.Length];
            for (int i = 0; i < TextKeys.Length; i++)
                parts[i] = TextKeys[i] == TierKey ? GameText.Format(TierKey, c.CurrentTier.Name.ToLowerInvariant()) : GameText.Get(TextKeys[i]);
            return string.Join(" ", parts);
        }

        internal const string TierKey = "mentor.guide.tier_up";
    }

    public static class CampaignTips
    {
        public static readonly CampaignTip[] All =
        {
            Board("ajuda", "quadro.tip.help", s => s.HelpsGiven > 0, "mentor.help.first"),
            Board("escala-dev", "quadro.tip.auto_dev", s => s.HasTeam, "mentor.mentor_guide.agora_a_escala_de_dev", "mentor.mentor_guide.automatico_poupa_cliques_mas_voce",
                c => c.HasUpgrade(Tools.AutoDev)),
            Board("escala-qa", "quadro.tip.auto_qa", s => s.HasTeam, "mentor.mentor_guide.a_escala_dos_testes_tambem",
                c => c.HasUpgrade(Tools.AutoQa)),
            Board("parados", "quadro.tip.stalled", s => true, "mentor.mentor_guide.com_o_alerta_de_cartao",
                c => c.HasUpgrade(Tools.StalledUpgrade)),
            Board("pr", "quadro.tip.pull_request", s => true, "mentor.mentor_guide.com_a_revisao_por_pull",
                c => c.HasUpgrade(Tools.PullRequest)),
            Board("ia", "quadro.tip.ai", s => s.HasTeam, "mentor.mentor_guide.plano_de_ia_ligado_toda", "mentor.mentor_guide.junte_a_ia_com_a",
                c => c.Data.aiPlan != AiPlan.None),
            Board("cfd", "quadro.tip.flow_diagram", s => true, "mentor.mentor_guide.no_fim_de_cada_projeto",
                c => c.HasUpgrade(Tools.FlowDiagram)),
            Office("previsao", "office.tip.forecast", c => c.HasUpgrade(Tools.ForecastUpgrade), "mentor.mentor_guide.o_mural_agora_mostra_a"),
            Office("erp", "office.tip.erp", c => c.HasUpgrade(Tools.Erp), "mentor.mentor_guide.com_a_gestao_financeira_financas"),
            Office("melhoria-nivel", "office.tip.levels", c => c.LevelsOwned > 0 && !c.HasActive, "mentor.upgrades.levels"),
            TierTip(Tiers.Micro), TierTip(Tiers.Small), TierTip(Tiers.Medium), TierTip(Tiers.Large), TierTip(Tiers.Giant)
        };

        /// <summary>A próxima dica ainda não vista neste lugar, ou null.</summary>
        public static CampaignTip Next(Company c, MentorPlace place, GameState state = null)
        {
            if (c == null) return null;
            foreach (var t in All)
            {
                if (t.Place != place || c.HasSeenMentor(t.Id) || !t.When(c)) continue;
                if (t.OnBoard == null || (state != null && t.OnBoard(state))) return t;
            }
            return null;
        }

        static CampaignTip Board(string id, string title, Func<GameState, bool> onBoard, string text, Func<Company, bool> when = null) =>
            Board(id, title, onBoard, new[] { text }, when);

        static CampaignTip Board(string id, string title, Func<GameState, bool> onBoard, string first, string second, Func<Company, bool> when) =>
            Board(id, title, onBoard, new[] { first, second }, when);

        static CampaignTip Board(string id, string title, Func<GameState, bool> onBoard, string[] texts, Func<Company, bool> when) =>
            new CampaignTip { Id = id, Place = MentorPlace.Board, TitleKey = title, TextKeys = texts, When = when ?? (c => true), OnBoard = onBoard };

        static CampaignTip Office(string id, string title, Func<Company, bool> when, params string[] texts) =>
            new CampaignTip { Id = id, Place = MentorPlace.Office, TitleKey = title, TextKeys = texts, When = when };

        static CampaignTip TierTip(int tier) =>
            Office("porte-" + tier, "office.tip.tier", c => c.Tier >= tier, CampaignTip.TierKey, "mentor.demand.levers");
    }
}
