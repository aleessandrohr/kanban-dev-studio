using System;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Ferramentas da empresa (ADR-0053), aberto pelo servidor do escritório: estações de trabalho, licenças que os
    /// projetos pedem, plano de IA e melhorias do quadro. Tudo se decide entre projetos.
    /// </summary>
    public class ToolsPanel : OfficeModal
    {
        const float RowHeight = 64, RowGap = 8, CaptionHeight = 26;

        RectTransform left, right;
        UnityEngine.UI.Text note;

        ToolsPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static ToolsPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new ToolsPanel(c, onChanged);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildFrame(root, "ToolsPanel", Texts.Get("tools.title"), new Vector2(1500, 800), true);
            left = Ui.Rect("Left", Body);
            left.Anchor(0, 0, 0.5f, 1, 0, 44, 16, 0);
            right = Ui.Rect("Right", Body);
            right.Anchor(0.5f, 0, 1, 1, 16, 44, 0, 0);
            note = Ui.Label("Note", Body, "", Theme.Body, 17, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true);
            note.rectTransform.HBand(false, 0, 36);
        }

        protected override void Refresh()
        {
            Clear(left);
            Clear(right);
            var s = Company.Settings;
            bool free = Company.CanChangeTeam;

            float y = Caption(left, 0, Texts.Get("tools.seats"));
            y = SeatRow(left, y, free);
            y = Caption(left, y + 12, Texts.Get("tools.licenses"));
            foreach (var l in Tools.Licenses) y = LicenseRow(left, y, l, s, free);

            float ry = Caption(right, 0, Texts.Get("tools.ai"));
            foreach (var p in Tools.AiPlans) ry = AiRow(right, ry, p, s, free);
            ry = Caption(right, ry + 12, Texts.Get("tools.upgrades"));
            foreach (var u in Tools.Upgrades) ry = UpgradeRow(right, ry, u, s);

            note.text = Company.HasActive
                ? Texts.Get("tools.note.active")
                : Texts.Format("tools.note", Theme.Money(Company.LicenseCostPerDay), Theme.Money(Company.Payroll));
        }

        static float Caption(RectTransform list, float y, string text)
        {
            Ui.Label("Caption", list, text, Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, y, 18);
            return y + CaptionHeight;
        }

        static RectTransform Row(RectTransform list, string name, float y, string title, string detail)
        {
            var row = Ui.Box(name, list, Theme.PanelRaised).rectTransform;
            row.HBand(true, y, RowHeight);
            Ui.Label("Title", row, title, Theme.MonoBold, 16, Theme.Text).rectTransform.Place(new Vector2(0, 1), new Vector2(16, -8), new Vector2(460, 22));
            Ui.Label("Detail", row, detail, Theme.Body, 13, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(16, -30), new Vector2(470, 32));
            return row;
        }

        static void Place(Ui.UiButton b, float width = 200) => b.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(width, 46));

        /// <summary>Botão de item bloqueado: o porte que libera (ADR-0055).</summary>
        static string Locked(int tier) => Texts.Format("tier.locked", Tiers.Get(tier).Short.ToUpperInvariant());

        /// <summary>Próximo porte que aumenta o teto de estações.</summary>
        int SeatTier()
        {
            int t = Company.Tier;
            while (t < Tiers.Max && Tiers.SeatCapFor(t) <= Company.Data.seats) t++;
            return t;
        }

        float SeatRow(RectTransform list, float y, bool free)
        {
            var d = Company.Data;
            var row = Row(list, "Seats", y, Texts.Format("tools.seats.title", d.team.Count, d.seats, Company.SeatCap), Texts.Get("tools.seats.detail"));
            string label = Company.CanBuySeat ? Texts.Format("tools.buy", Theme.Money(Company.SeatPrice))
                : d.seats < CampaignRules.MaxTeam ? Locked(SeatTier()) : Texts.Get("tools.seats.full");
            Place(SmallButton("BuySeat", row, label, Company.CanBuySeat && Company.Cash >= Company.SeatPrice, () => Act(Company.BuySeat), Ui.ButtonStyle.Primary));
            return y + RowHeight + RowGap;
        }

        float LicenseRow(RectTransform list, float y, LicenseDef l, CampaignSettings s, bool free)
        {
            bool on = Company.HasLicense(l.Id);
            string price = l.PerPersonPerDay > 0
                ? Texts.Format("tools.price.person", Theme.Money(l.PerPersonPerDay * s.salaryPercent / 100))
                : Texts.Format("tools.price.day", Theme.Money(l.PerDay * s.salaryPercent / 100));
            var row = Row(list, "License " + l.Id, y, l.Name + " · " + price, l.Detail);
            bool open = Company.IsLicenseUnlocked(l.Id) || on;
            string label = !open ? Locked(Tiers.LicenseLevel(l.Id)) : Texts.Get(on ? "tools.cancel" : "tools.subscribe");
            Place(SmallButton("License" + l.Id, row, label, free && open, () => Act(() => Company.SetLicense(l.Id, !on)), on ? Ui.ButtonStyle.Ghost : Ui.ButtonStyle.Primary));
            return y + RowHeight + RowGap;
        }

        float AiRow(RectTransform list, float y, AiPlanDef p, CampaignSettings s, bool free)
        {
            bool current = Company.Data.aiPlan == p.Plan;
            string title = p.LicensePerDay > 0 ? p.Name + " · " + Texts.Format("tools.price.user", Theme.Money(Tools.AiLicense(p.Plan, s))) : p.Name;
            string detail = p.Plan == AiPlan.None ? p.Detail
                : p.Detail + " " + Texts.Format("tools.ai.effect", p.DevPercent - 100, p.UnreviewedBug.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ','));
            var row = Row(list, "Ai " + p.Plan, y, title, detail);
            bool open = Company.IsAiUnlocked(p.Plan);
            string label = !open ? Locked(Tiers.LevelOf(p.Plan)) : Texts.Get(current ? "tools.ai.current" : "tools.ai.choose");
            Place(SmallButton("Ai" + (int)p.Plan, row, label, free && !current && open, () => Act(() => Company.SetAiPlan(p.Plan))));
            return y + RowHeight + RowGap;
        }

        float UpgradeRow(RectTransform list, float y, UpgradeDef u, CampaignSettings s)
        {
            bool owned = Company.HasUpgrade(u.Id);
            int price = Tools.UpgradePrice(u, s);
            var row = Row(list, "Upgrade " + u.Id, y, u.Name, u.Detail);
            bool open = Company.IsUpgradeUnlocked(u.Id);
            string label = owned ? Texts.Get("tools.owned") : !open ? Locked(Tiers.UpgradeLevel(u.Id)) : Texts.Format("tools.buy", Theme.Money(price));
            bool can = !owned && open && Company.CanChangeTeam && Company.Cash >= price;
            Place(SmallButton("Upgrade" + u.Id, row, label, can, () => Act(() => Company.BuyUpgrade(u.Id)), Ui.ButtonStyle.Primary));
            return y + RowHeight + RowGap;
        }
    }
}
