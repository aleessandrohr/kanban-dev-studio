using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    /// <summary>Créditos do menu (ADR-0042), montados a partir de <see cref="CreditsContent"/> em duas colunas.</summary>
    public static class CreditsPanel
    {
        const float Margin = 40, ColumnGap = 40, LineHeight = 26, SectionGap = 22;

        public static RectTransform Create(RectTransform root, System.Action onClose)
        {
            var p = MenuPanels.CreateLarge(root, Texts.Get("menu.credits"), onClose, out var summary);
            summary.text = Texts.Format("credits.summary", GameVersion.Label);

            float width = (MenuPanels.LargeSize.x - 2 * Margin - ColumnGap) / 2;
            var sections = CreditsContent.Sections;
            int half = (sections.Length + 1) / 2;
            float y = -120;
            for (int i = 0; i < sections.Length; i++)
            {
                if (i == half) y = -120;
                float x = i < half ? Margin : Margin + width + ColumnGap;
                y = BuildSection(p, sections[i], i, new Vector2(x, y), width);
            }
            return p;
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
