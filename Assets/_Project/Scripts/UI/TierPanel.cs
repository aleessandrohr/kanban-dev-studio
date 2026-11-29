using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Porte da empresa (ADR-0055), aberto pela placa na parede: à esquerda, a escada da Startup à Multinacional; à
    /// direita, o porte escolhido na escada (beta.76: qualquer um, mesmo bloqueado), com as metas e o progresso de agora,
    /// os projetos do mural, o que ele libera e o bônus. Abre no próximo porte.
    /// </summary>
    public class TierPanel : OfficeModal
    {
        const float Half = 640, StepHeight = 76, StepGap = 8, GoalHeight = 44;

        RectTransform tiers, milestones, ladder, goals;
        Ui.UiButton tiersTab, milestonesTab;
        bool showMilestones;
        /// <summary>Porte mostrado à direita; -1 abre no próximo (ou no atual, no topo).</summary>
        int selected = -1;
        Text nextTitle, unlocksCaption, unlocks, marketCaption, market;

        TierPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static TierPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new TierPanel(c, onChanged);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildHubFrame(root, "TierPanel", GameText.Get("office.progress.title"));
            tiersTab = Ui.Button("ProgressTiers", Body, GameText.Get("office.progress.tiers"), Ui.ButtonStyle.Secondary,
                () => SelectTab(false), 21);
            tiersTab.Rect.Place(new Vector2(0, 1), Vector2.zero, new Vector2(168, 40));
            milestonesTab = Ui.Button("ProgressMilestones", Body, "", Ui.ButtonStyle.Secondary,
                () => SelectTab(true), 21);
            milestonesTab.Rect.Place(new Vector2(0, 1), new Vector2(176, 0), new Vector2(240, 40));
            tiers = Ui.Rect("Tiers", Body).Anchor(0, 0, 1, 1, 0, 0, 0, 56);
            milestones = Ui.Rect("Milestones", Body).Anchor(0, 0, 1, 1, 0, 0, 0, 56);

            Caption("LadderCaption", GameText.Get("tier.ladder"), 0);
            ladder = Ui.Rect("Ladder", tiers);
            ladder.Place(new Vector2(0, 1), new Vector2(0, -28), new Vector2(Half, Tiers.All.Length * (StepHeight + StepGap)));

            float x = Half + 60;
            nextTitle = Caption("NextCaption", "", x);
            goals = Ui.Rect("Goals", tiers);
            goals.Place(new Vector2(0, 1), new Vector2(x, -28), new Vector2(Half, 5 * (GoalHeight + 6)));
            marketCaption = Ui.Label("MarketCaption", tiers, "", Theme.MonoBold, 13, Theme.Safety);
            market = Ui.Label("Market", tiers, "", Theme.Body, 18, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            market.lineSpacing = 1.2f;
            unlocksCaption = Ui.Label("UnlocksCaption", tiers, GameText.Get("tier.unlocks"), Theme.MonoBold, 13, Theme.Safety);
            unlocksCaption.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -320), new Vector2(Half, 18));
            unlocks = Ui.Label("Unlocks", tiers, "", Theme.Body, 18, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            unlocks.lineSpacing = 1.3f;
            unlocks.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -346), new Vector2(Half, 260));
        }

        Text Caption(string name, string text, float x)
        {
            var t = Ui.Label(name, tiers, text, Theme.MonoBold, 13, Theme.Safety);
            t.rectTransform.Place(new Vector2(0, 1), new Vector2(x, 0), new Vector2(Half, 18));
            return t;
        }

        /// <summary>Abre já no porte pedido (ou no próximo, com -1).</summary>
        public void ShowTier(int level)
        {
            selected = level;
            showMilestones = false;
            Show();
        }

        void Select(int level)
        {
            selected = level;
            Refresh();
        }

        void SelectTab(bool milestonesVisible)
        {
            showMilestones = milestonesVisible;
            Refresh();
        }

        protected override void Refresh()
        {
            milestonesTab.Label.text = GameText.Format("office.progress.milestones",
                Company.Data.milestones?.Count ?? 0, CompanyMilestones.All.Length);
            OverviewDetailPanel.StyleTab(tiersTab, !showMilestones);
            OverviewDetailPanel.StyleTab(milestonesTab, showMilestones);
            tiers.gameObject.SetActive(!showMilestones);
            milestones.gameObject.SetActive(showMilestones);
            if (showMilestones)
            {
                BuildMilestones();
                return;
            }

            Clear(ladder);
            Clear(goals);
            int shown = selected >= 0 ? selected : Company.NextTier?.Level ?? Company.Tier;
            for (int i = 0; i < Tiers.All.Length; i++) Step(Tiers.All[i], i, i == shown);

            var tier = Tiers.Get(shown);
            unlocksCaption.text = GameText.Get("tier.unlocks");
            string bonus = tier.Bonus > 0 ? (GameText.Get("escritorio.tier_panel.n_bonus_de") + " ") + Theme.Money(Tiers.BonusOf(tier, Company.Settings)) + (" " + GameText.Get("escritorio.tier_panel.no_caixa")) : "";
            unlocks.text = "· " + string.Join("\n· ", tier.Unlocks) + bonus + (shown == Tiers.Max && Company.Tier == Tiers.Max ? "\n\n" + GameText.Get("tier.max") : "");
            if (shown <= Company.Tier)
            {
                nextTitle.text = GameText.Format(shown == Company.Tier ? "tier.here" : "tier.reached", tier.Name.ToUpperInvariant());
                LayoutBelowGoals(0, shown);
                return;
            }

            var progress = Tiers.ProgressOf(tier, Company);
            int missing = progress.FindAll(g => !g.Done).Count;
            nextTitle.text = shown == Company.Tier + 1
                ? GameText.Format("tier.next", tier.Name.ToUpperInvariant())
                : GameText.Format("tier.locked_title", tier.Name.ToUpperInvariant(), Tiers.Get(shown - 1).Short.ToUpperInvariant());
            for (int i = 0; i < progress.Count; i++) Goal(progress[i], i);
            LayoutBelowGoals(progress.Count, shown);
            if (missing > 0 && shown > Company.Tier + 1) marketCaption.text = GameText.Plural("tier.locked_missing", missing) + "  ·  " + marketCaption.text;
        }

        /// <summary>
        /// Abaixo das metas (beta.76): os projetos do mural no porte, com a complexidade que pedem; depois, o que o porte libera.
        /// </summary>
        void LayoutBelowGoals(int goalCount, int tier)
        {
            float x = Half + 60, y = 28 + goalCount * (GoalHeight + 6) + (goalCount > 0 ? 18 : 0);
            marketCaption.text = GameText.Format("tier.projects.caption", Tiers.Get(tier).Short.ToUpperInvariant());
            marketCaption.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(Half, 18));
            market.text = ProjectsText(tier);
            market.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y - 26), new Vector2(Half, 84));
            unlocksCaption.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y - 124), new Vector2(Half, 18));
            unlocks.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y - 150), new Vector2(Half, 200));
        }

        /// <summary>Os projetos do mural no porte, do mais simples ao mais trabalhoso, e até que complexidade cada um pede.</summary>
        static string ProjectsText(int tier)
        {
            var lines = new List<string>();
            foreach (int template in ProjectCatalog.ForTier(tier))
            {
                lines.Add("· " + ProjectTemplates.NameOf(template));
            }
            return string.Join("\n", lines);
        }

        void Step(TierDef t, int i, bool shown)
        {
            bool reached = t.Level <= Company.Tier, current = t.Level == Company.Tier;
            int level = t.Level;
            var button = Ui.Button("Tier" + i, ladder, "", Ui.ButtonStyle.Secondary, () => Select(level), 13);
            button.Background.color = shown ? Theme.PanelRaised : current ? Theme.Panel : Theme.Floor;
            var row = button.Rect;
            row.HBand(true, i * (StepHeight + StepGap), StepHeight);
            if (shown) Ui.Box("Shown", row, Theme.Safety).rectTransform.VBand(false, 0, 4);
            Ui.Box("Mark", row, reached ? Theme.Safety : Theme.Rule).rectTransform.VBand(true, 0, 8);
            Ui.Label("Number", row, (t.Level + 1).ToString(), Theme.Display, 34, reached ? Theme.Safety : Theme.TextMuted, TextAnchor.MiddleCenter)
                .rectTransform.Place(new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(48, 60));
            Ui.Label("Name", row, t.Name.ToUpperInvariant(), Theme.Display, 24, reached ? Theme.Text : Theme.TextMuted)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(76, -8), new Vector2(Half - 220, 32));
            var rowUnlocks = Ui.Label("Unlocks", row, UnlockSummary(t), Theme.Body, 13, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            rowUnlocks.resizeTextMinSize = Ui.MinFont - 3;
            rowUnlocks.rectTransform.Place(new Vector2(0, 1), new Vector2(76, -37), new Vector2(Half - 100, 39));
            string state = current ? GameText.Get("escritorio.tier_panel.voces_estao_aqui") : reached ? GameText.Get("escritorio.tier_panel.conquistado") : GameText.Get("tier.locked_state");
            Ui.Label("State", row, state, Theme.MonoBold, 12, current ? Theme.Safety : reached ? Theme.Ok : Theme.TextMuted, TextAnchor.MiddleRight)
                .rectTransform.Place(new Vector2(1, 1), new Vector2(-14, -12), new Vector2(200, 18));
        }

        /// <summary>Na escada, só os dois primeiros ganhos do porte e quantos mais há; a lista inteira fica no bloco do próximo porte.</summary>
        static string UnlockSummary(TierDef t)
        {
            int shown = Mathf.Min(2, t.Unlocks.Length);
            // Nome comprido (Gigante) quebraria a linha da escada: mostra só o primeiro.
            if (shown == 2 && (t.Unlocks[0] + t.Unlocks[1]).Length > 46) shown = 1;
            return string.Join(" · ", t.Unlocks, 0, shown);
        }

        void Goal(GoalProgress p, int i)
        {
            var row = Ui.Box("Goal" + i, goals, Theme.PanelRaised).rectTransform;
            row.HBand(true, i * (GoalHeight + 6), GoalHeight);
            Ui.Box("Check", row, p.Done ? Theme.Ok : Theme.Rule).rectTransform.Place(new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(22, 22));
            Ui.Label("Text", row, Tiers.Describe(p), Theme.Body, 18, p.Done ? Theme.Ok : Theme.Text)
                .rectTransform.Place(new Vector2(0, 0.5f), new Vector2(48, 0), new Vector2(Half - 60, 30));
        }
        void BuildMilestones()
        {
            Clear(milestones);
            var container = milestones;
            var earned = Company.Data.milestones ?? new List<string>();
            var all = CompanyMilestones.All;
            Ui.Label("Heading", container, GameText.Get("overview.title.milestones"), Theme.Display, 28, Theme.Safety)
                .rectTransform.HBand(true, 0, 32);
            const int columns = 3;
            const float gap = 12, height = 92;
            for (int i = 0; i < all.Length; i++)
            {
                var m = all[i];
                bool on = earned.Contains(m.Id);
                var tile = Ui.Box("Milestone" + i, container, on ? Theme.PanelRaised : Theme.Floor).rectTransform;
                float col = i % columns, rowY = 40 + (i / columns) * (height + gap);
                tile.Anchor(col / columns, 1, (col + 1) / columns, 1, col == 0 ? 0 : gap / 2, -(rowY + height), col == columns - 1 ? 0 : gap / 2, rowY);
                Ui.Box("Mark", tile, on ? Theme.Safety : Theme.Rule).rectTransform.VBand(true, 0, 6);
                Star(tile, on, 22, 18, 30);
                Ui.Label("Name", tile, m.Name.ToUpperInvariant(), Theme.Display, 22, on ? Theme.Text : Theme.TextMuted)
                    .Shrink(16).rectTransform.HBand(true, 14, 30, 64, 16);
                Ui.Label("Rule", tile, m.Text, Theme.Body, 16, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                    .Shrink().rectTransform.HBand(true, 48, 40, 64, 16);
            }
        }

        /// <summary>Quadradinho do marco: estrela cheia quando conquistado, contorno quando não.</summary>
        static void Star(RectTransform parent, bool on, float x, float y, float size)
        {
            var star = Ui.Rect("Star", parent).gameObject.AddComponent<Image>();
            star.sprite = on ? Sprites.Star : Sprites.StarOutline;
            star.color = on ? Theme.Safety : Theme.Rule;
            star.raycastTarget = false;
            star.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(size, size));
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
