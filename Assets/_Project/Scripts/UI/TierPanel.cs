using System;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Porte da empresa (ADR-0055), aberto pela placa na parede: à esquerda, a escada da garagem ao Gigante do software; à
    /// direita, as metas do próximo porte com o que falta e o que ele libera.
    /// </summary>
    public class TierPanel : OfficeModal
    {
        const float Half = 640, StepHeight = 76, StepGap = 8, GoalHeight = 44;

        RectTransform ladder, goals;
        Text nextTitle, unlocksCaption, unlocks;

        TierPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static TierPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new TierPanel(c, onChanged);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildHubFrame(root, "TierPanel", HubTier);
            Caption("LadderCaption", GameText.Get("tier.ladder"), 0);
            ladder = Ui.Rect("Ladder", Body);
            ladder.Place(new Vector2(0, 1), new Vector2(0, -28), new Vector2(Half, Tiers.All.Length * (StepHeight + StepGap)));

            float x = Half + 60;
            nextTitle = Caption("NextCaption", "", x);
            goals = Ui.Rect("Goals", Body);
            goals.Place(new Vector2(0, 1), new Vector2(x, -28), new Vector2(Half, 5 * (GoalHeight + 6)));
            unlocksCaption = Ui.Label("UnlocksCaption", Body, GameText.Get("tier.unlocks"), Theme.MonoBold, 13, Theme.Safety);
            unlocksCaption.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -320), new Vector2(Half, 18));
            unlocks = Ui.Label("Unlocks", Body, "", Theme.Body, 18, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            unlocks.lineSpacing = 1.3f;
            unlocks.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -346), new Vector2(Half, 260));
        }

        Text Caption(string name, string text, float x)
        {
            var t = Ui.Label(name, Body, text, Theme.MonoBold, 13, Theme.Safety);
            t.rectTransform.Place(new Vector2(0, 1), new Vector2(x, 0), new Vector2(Half, 18));
            return t;
        }

        protected override void Refresh()
        {
            Clear(ladder);
            Clear(goals);
            for (int i = 0; i < Tiers.All.Length; i++) Step(Tiers.All[i], i);

            var next = Company.NextTier;
            if (next == null)
            {
                nextTitle.text = Company.CurrentTier.Name.ToUpperInvariant();
                unlocksCaption.text = "";
                unlocks.text = GameText.Get("tier.max");
                return;
            }

            nextTitle.text = GameText.Format("tier.next", next.Name.ToUpperInvariant());
            unlocksCaption.text = GameText.Get("tier.unlocks");
            var progress = Company.NextTierProgress;
            for (int i = 0; i < progress.Count; i++) Goal(progress[i], i);
            unlocks.text = "· " + string.Join("\n· ", next.Unlocks) + (GameText.Get("escritorio.tier_panel.n_bonus_de") + " ") + Theme.Money(Tiers.BonusOf(next, Company.Settings)) + (" " + GameText.Get("escritorio.tier_panel.no_caixa"));
        }

        void Step(TierDef t, int i)
        {
            bool reached = t.Level <= Company.Tier, current = t.Level == Company.Tier;
            var row = Ui.Box("Tier" + i, ladder, current ? Theme.PanelRaised : Theme.Floor).rectTransform;
            row.HBand(true, i * (StepHeight + StepGap), StepHeight);
            Ui.Box("Mark", row, reached ? Theme.Safety : Theme.Rule).rectTransform.VBand(true, 0, 8);
            Ui.Label("Number", row, (t.Level + 1).ToString(), Theme.Display, 34, reached ? Theme.Safety : Theme.TextMuted, TextAnchor.MiddleCenter)
                .rectTransform.Place(new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(48, 60));
            Ui.Label("Name", row, t.Name.ToUpperInvariant(), Theme.Display, 24, reached ? Theme.Text : Theme.TextMuted)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(76, -8), new Vector2(Half - 220, 32));
            Ui.Label("Unlocks", row, string.Join(" · ", t.Unlocks), Theme.Body, 13, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(76, -40), new Vector2(Half - 100, 34));
            string state = current ? GameText.Get("escritorio.tier_panel.voces_estao_aqui") : reached ? GameText.Get("escritorio.tier_panel.conquistado") : "";
            Ui.Label("State", row, state, Theme.MonoBold, 12, current ? Theme.Safety : Theme.Ok, TextAnchor.MiddleRight)
                .rectTransform.Place(new Vector2(1, 1), new Vector2(-14, -12), new Vector2(200, 18));
        }

        void Goal(GoalProgress p, int i)
        {
            var row = Ui.Box("Goal" + i, goals, Theme.PanelRaised).rectTransform;
            row.HBand(true, i * (GoalHeight + 6), GoalHeight);
            Ui.Box("Check", row, p.Done ? Theme.Ok : Theme.Rule).rectTransform.Place(new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(22, 22));
            Ui.Label("Text", row, Tiers.Describe(p), Theme.Body, 18, p.Done ? Theme.Ok : Theme.Text)
                .rectTransform.Place(new Vector2(0, 0.5f), new Vector2(48, 0), new Vector2(Half - 60, 30));
        }
    }

    /// <summary>Aviso de porte novo, mostrado uma vez ao voltar ao escritório.</summary>
    public class TierUpPanel : OfficeModal
    {
        Text title, body, unlocks;

        TierUpPanel(Company c) : base(c, null) { }

        public static TierUpPanel Create(RectTransform root, Company c)
        {
            var p = new TierUpPanel(c);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildFrame(root, "TierUp", GameText.Get("tier.up.title"), new Vector2(900, 560), false);
            title = Ui.Label("Tier", Body, "", Theme.Display, 56, Theme.Safety, TextAnchor.MiddleCenter);
            title.rectTransform.HBand(true, 0, 70);
            body = Ui.Label("Body", Body, "", Theme.Body, 20, Theme.Text, TextAnchor.MiddleCenter, wrap: true);
            body.rectTransform.HBand(true, 80, 30);
            unlocks = Ui.Label("Unlocks", Body, "", Theme.Body, 18, Theme.TextMuted, TextAnchor.UpperCenter, wrap: true);
            unlocks.lineSpacing = 1.3f;
            unlocks.rectTransform.HBand(true, 130, 180);
            var ok = Ui.Button("Ok", Body, GameText.Get("tier.up.ok"), Ui.ButtonStyle.Primary, () =>
            {
                Company.MarkTierSeen();
                CompanyStore.Save();
                Hide();
            }, 24);
            ok.Rect.Place(new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(420, 60));
        }

        protected override void Refresh()
        {
            var t = Company.CurrentTier;
            title.text = t.Name.ToUpperInvariant();
            body.text = GameText.Format("tier.up.body", t.Name.ToLowerInvariant(), Theme.Money(Tiers.BonusOf(t, Company.Settings)));
            unlocks.text = GameText.Get("tier.unlocks") + ": " + string.Join(" · ", t.Unlocks);
            SynthAudioService.Instance.Play(Sfx.LevelUp);
        }
    }
}
