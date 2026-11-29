using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Créditos do menu: cartão compacto do desenvolvedor com boneco próprio e link do site.
    /// </summary>
    public static class CreditsPanel
    {
        const float Margin = 40, DevHeight = 150;
        static readonly Vector2 PanelSize = new Vector2(1240, 296);

        public static RectTransform Create(RectTransform root, System.Action onClose)
        {
            var p = MenuPanels.Create(root, GameText.Get("menu.credits"), PanelSize, onClose, out var summary);
            summary.text = GameText.Format("credits.summary", GameVersion.Label);
            BuildDev(p);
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
    }
}
