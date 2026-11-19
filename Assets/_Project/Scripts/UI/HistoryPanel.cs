using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Histórico do menu (ADR-0041): últimas partidas, evolução por conceito e conquistas com o critério visível.
    /// Remonta o conteúdo a cada abertura, a partir do <see cref="ProgressStore"/>.
    /// </summary>
    public class HistoryPanel : MonoBehaviour
    {
        const int VisibleMatches = 10;
        const int EvolutionWindow = 10;
        const float ColumnGap = 40, Margin = 40;

        RectTransform content;
        Text summary;

        public RectTransform Rect => (RectTransform)transform;

        public static HistoryPanel Create(RectTransform root, System.Action onClose)
        {
            var rt = MenuPanels.CreateLarge(root, GameText.Get("escritorio.history_panel.historico"), onClose, out var summaryLabel);
            var panel = rt.gameObject.AddComponent<HistoryPanel>();
            panel.summary = summaryLabel;
            panel.content = Ui.Rect("Content", rt);
            panel.content.Fill();
            return panel;
        }

        /// <summary>Remonta a lista com o histórico atual.</summary>
        public void Refresh()
        {
            foreach (Transform c in content) Destroy(c.gameObject);

            var history = ProgressStore.Current;
            summary.text = history.Matches.Count + (" " + GameText.Get("escritorio.history_panel.partida_s") + " ") + history.UnlockedCount + "/" + Achievements.All.Length + (" " + GameText.Get("escritorio.history_panel.conquistas"));

            float half = (MenuPanels.LargeSize.x - 2 * Margin - ColumnGap) / 2;
            BuildMatches(history, half);
            BuildEvolution(history, half);
            BuildAchievements(history, half);
        }

        void BuildMatches(History history, float width)
        {
            var cap = Ui.Label("MatchesCaption", content, GameText.Get("escritorio.history_panel.ultimas_partidas"), Theme.MonoBold, 14, Theme.Safety);
            cap.rectTransform.Place(new Vector2(0, 1), new Vector2(Margin, -112), new Vector2(width, 20));

            if (history.Matches.Count == 0)
            {
                var empty = Ui.Label("Empty", content, GameText.Get("escritorio.history_panel.nenhuma_partida_ainda_termine_uma"), Theme.Body, 18, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
                empty.rectTransform.Place(new Vector2(0, 1), new Vector2(Margin, -142), new Vector2(width, 60));
                return;
            }

            int shown = 0;
            for (int i = history.Matches.Count - 1; i >= 0 && shown < VisibleMatches; i--, shown++)
            {
                var row = Ui.Label("Match" + shown, content, MatchLine(history.Matches[i]), Theme.Mono, 16, history.Matches[i].AllDelivered ? Theme.Text : Theme.TextMuted);
                row.rectTransform.Place(new Vector2(0, 1), new Vector2(Margin, -142 - shown * 30), new Vector2(width, 26));
            }
        }

        void BuildEvolution(History history, float width)
        {
            var cap = Ui.Label("EvolutionCaption", content, (GameText.Get("escritorio.history_panel.conceitos_nas_ultimas") + " ") + EvolutionWindow + (" " + GameText.Get("escritorio.history_panel.partidas")), Theme.MonoBold, 14, Theme.Safety);
            cap.rectTransform.Place(new Vector2(0, 1), new Vector2(Margin, -470), new Vector2(width, 20));

            var totals = history.GetConceptTotals(EvolutionWindow);
            for (int i = 0; i < totals.Count; i++)
            {
                float y = -500 - i * 46;
                var name = Ui.Label("Concept" + i, content, ConceptName(totals[i].concept), Theme.BodyBold, 18, Theme.Text);
                name.rectTransform.Place(new Vector2(0, 1), new Vector2(Margin, y), new Vector2(260, 26));
                MenuPanels.Bar(content, new Vector2(Margin + 270, y - 8), width - 360, Ratio(totals[i]));
                var pct = Ui.Label("Pct" + i, content, totals[i].Total == 0 ? "—" : Mathf.RoundToInt(Ratio(totals[i]) * 100) + "%", Theme.MonoBold, 16, Theme.Text, TextAnchor.MiddleRight);
                pct.rectTransform.Place(new Vector2(0, 1), new Vector2(Margin + width - 80, y), new Vector2(80, 26));
            }
        }

        void BuildAchievements(History history, float width)
        {
            float x = Margin + width + ColumnGap;
            var cap = Ui.Label("AchievementsCaption", content, GameText.Get("escritorio.history_panel.conquistas"), Theme.MonoBold, 14, Theme.Safety);
            cap.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -112), new Vector2(width, 20));

            for (int i = 0; i < Achievements.All.Length; i++)
            {
                var a = Achievements.All[i];
                bool on = history.IsUnlocked(a.Id);
                float y = -142 - i * 56;
                var mark = Ui.Box("Mark" + i, content, on ? Theme.Ok : Theme.Rule);
                mark.rectTransform.Place(new Vector2(0, 1), new Vector2(x, y - 4), new Vector2(8, 42));
                var name = Ui.Label("Name" + i, content, a.Name.ToUpperInvariant(), Theme.MonoBold, 16, on ? Theme.Text : Theme.TextMuted);
                name.rectTransform.Place(new Vector2(0, 1), new Vector2(x + 22, y), new Vector2(width - 22, 22));
                var crit = Ui.Label("Criterion" + i, content, a.Criterion, Theme.Body, 15, Theme.TextMuted);
                crit.rectTransform.Place(new Vector2(0, 1), new Vector2(x + 22, y - 22), new Vector2(width - 22, 22));
            }
        }

        static string MatchLine(MatchSummary m)
        {
            string date = m.date != null && m.date.Length >= 16 ? m.date.Substring(8, 2) + "/" + m.date.Substring(5, 2) + " " + m.date.Substring(11, 5) : "";
            string stars = m.stars + GameText.Get("escritorio.history_panel.n3_estrelas");
            return date + "   " + (m.difficulty ?? "").ToUpperInvariant().PadRight(9) + stars + "   " + Theme.Thousands(m.score) + (" " + GameText.Get("escritorio.history_panel.pts") + "   ") + m.delivered + "/" + m.totalCards;
        }

        static string ConceptName(string code)
        {
            foreach (var c in Concepts.All)
                if (Concepts.Code(c) == code) return Concepts.Name(c);
            return code;
        }

        static float Ratio(ConceptScore s) => s.Total == 0 ? 0 : (s.correct + 0.5f * s.partial) / s.Total;
    }
}
