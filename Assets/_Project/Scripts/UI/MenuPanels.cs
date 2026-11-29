using KanbanFactory.Gameplay;
using System;
using KanbanFactory.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Peças comuns dos painéis grandes do menu (histórico e créditos).</summary>
    public static class MenuPanels
    {
        public static readonly Vector2 LargeSize = new Vector2(1240, 800);

        /// <summary>Painel centralizado com faixa amarela, título, linha de resumo e botão de fechar. Começa oculto.</summary>
        public static RectTransform CreateLarge(RectTransform root, string heading, Action onClose, out Text summary) =>
            Create(root, heading, LargeSize, onClose, out summary);

        public static RectTransform Create(RectTransform root, string heading, Vector2 size, Action onClose, out Text summary)
        {
            var p = Ui.Box(heading, root, Theme.Panel, raycast: true).rectTransform;
            p.Place(new Vector2(0.5f, 0.5f), Vector2.zero, size);

            var rule = Ui.Box("Rule", p, Theme.Safety);
            rule.rectTransform.HBand(true, 0, 4);
            var h = Ui.Label("Heading", p, heading, Theme.Display, 44, Theme.Text);
            h.rectTransform.HBand(true, 24, 52, 40, 260);
            summary = Ui.Label("Summary", p, "", Theme.MonoBold, 14, Theme.TextMuted);
            summary.rectTransform.HBand(true, 76, 20, 40, 260);

            var close = Ui.Button("Close", p, GameText.Get("common.close"), Ui.ButtonStyle.Secondary, onClose, 22);
            close.Rect.Place(new Vector2(1, 1), new Vector2(-40, -28), new Vector2(160, 52));

            DialogEscape.Bind(p, onClose);
            p.gameObject.SetActive(false);
            return p;
        }

        /// <summary>Barra horizontal de proporção (0 a 1) com trilho, como no resultado por conceito.</summary>
        public static void Bar(RectTransform parent, Vector2 topLeft, float width, float ratio)
        {
            var track = Ui.Box("Track", parent, Theme.Rule);
            track.rectTransform.Place(new Vector2(0, 1), topLeft, new Vector2(width, 12));
            var fill = Ui.Box("Fill", track.transform, ratio >= 0.7f ? Theme.Ok : ratio >= 0.4f ? Theme.Partial : Theme.Error);
            fill.rectTransform.anchorMin = new Vector2(0, 0);
            fill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1);
            fill.rectTransform.offsetMin = Vector2.zero;
            fill.rectTransform.offsetMax = Vector2.zero;
        }
    }
}
