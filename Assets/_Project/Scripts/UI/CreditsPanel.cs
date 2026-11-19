using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Créditos do menu (ADR-0042): no topo, o cartão do dev (boneco próprio e link do site); abaixo, as seções de
    /// <see cref="CreditsContent"/> em duas colunas.
    /// </summary>
    public static class CreditsPanel
    {
        const float Margin = 40, ColumnGap = 40, LineHeight = 26, SectionGap = 22, DevHeight = 150;

        public static RectTransform Create(RectTransform root, System.Action onClose)
        {
            var p = MenuPanels.CreateLarge(root, GameText.Get("menu.credits"), onClose, out var summary);
            summary.text = GameText.Format("credits.summary", GameVersion.Label);
            BuildDev(p);

            float width = (MenuPanels.LargeSize.x - 2 * Margin - ColumnGap) / 2;
            var sections = CreditsContent.Sections;
            int half = (sections.Length + 1) / 2;
            float top = -130 - DevHeight;
            float y = top;
            for (int i = 0; i < sections.Length; i++)
            {
                if (i == half) y = top;
                float x = i < half ? Margin : Margin + width + ColumnGap;
                y = BuildSection(p, sections[i], i, new Vector2(x, y), width);
            }
            return p;
        }

        /// <summary>O dev do jogo, sentado na mesa como a equipe, com o site ao lado.</summary>
        static void BuildDev(RectTransform p)
        {
            var card = Ui.Box("Dev", p, Theme.PanelRaised).rectTransform;
            card.HBand(true, 116, DevHeight - 10, Margin, Margin);
            Ui.Box("Mark", card, Theme.Safety).rectTransform.VBand(true, 0, 6);

            var w = WorkerView.Create(card, Crew.DevMember, 6, false);
            w.Rect.Place(new Vector2(0, 0.5f), new Vector2(20, -6), w.Rect.sizeDelta);
            w.Set(Pose.Work, "", Theme.Text);

            Ui.Label("DevCaption", card, GameText.Get("credits.dev.caption"), Theme.MonoBold, 13, Theme.Safety).rectTransform.Place(new Vector2(0, 1), new Vector2(140, -18), new Vector2(600, 18));
            Ui.Label("DevName", card, CreditsContent.DevName, Theme.Display, 40, Theme.Text).rectTransform.Place(new Vector2(0, 1), new Vector2(140, -38), new Vector2(600, 48));
            Ui.Label("DevRole", card, GameText.Get("credits.dev.role"), Theme.Body, 17, Theme.TextMuted).rectTransform.Place(new Vector2(0, 1), new Vector2(140, -90), new Vector2(640, 24));

            var site = Ui.Button("DevSite", card, CreditsContent.DevSiteLabel.ToUpperInvariant(), Ui.ButtonStyle.Primary, () => Application.OpenURL(CreditsContent.DevSite), 22);
            site.Rect.Place(new Vector2(1, 0.5f), new Vector2(-20, 0), new Vector2(340, 60));
        }

        /// <summary>Monta uma seção e devolve a altura onde a próxima começa.</summary>
        static float BuildSection(RectTransform p, CreditsSection s, int index, Vector2 topLeft, float width)
        {
            var title = Ui.Label("Section" + index, p, s.Title, Theme.MonoBold, 14, Theme.Safety);
            title.rectTransform.Place(new Vector2(0, 1), topLeft, new Vector2(width, 20));

            float y = topLeft.y - 28;
            for (int l = 0; l < s.Lines.Length; l++)
            {
                var line = Ui.Label("Line" + index + "_" + l, p, s.Lines[l], Theme.Body, 18, Theme.Text, TextAnchor.UpperLeft, wrap: true);
                line.rectTransform.Place(new Vector2(0, 1), new Vector2(topLeft.x, y), new Vector2(width, LineHeight * 2));
                y -= LineHeight * (s.Lines[l].Length > 58 ? 2 : 1);
            }
            return y - SectionGap;
        }
    }
}
