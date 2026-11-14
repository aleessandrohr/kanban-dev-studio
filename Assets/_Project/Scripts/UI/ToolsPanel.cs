using System;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Ferramentas da empresa (ADR-0053, ADR-0056), aberto pelo servidor do escritório. Quatro abas
    /// (infraestrutura, licenças, IA e práticas do quadro) com um cartão por item: o que faz no quadro, o conceito
    /// que representa, o preço e o porte que libera. Tudo se decide entre projetos.
    /// </summary>
    public class ToolsPanel : OfficeModal
    {
        const float TabHeight = 48, CardHeight = 176, Gap = 12, NoteHeight = 36;

        static readonly ToolTab[] Tabs = { ToolTab.Infrastructure, ToolTab.Licenses, ToolTab.Ai, ToolTab.Practices };

        RectTransform grid;
        Ui.UiButton[] tabButtons;
        Text note;
        ToolTab tab = ToolTab.Infrastructure;

        ToolsPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static ToolsPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new ToolsPanel(c, onChanged);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildFrame(root, "ToolsPanel", Texts.Get("tools.title"), new Vector2(1500, 820), true);
            tabButtons = new Ui.UiButton[Tabs.Length];
            for (int i = 0; i < Tabs.Length; i++)
            {
                var t = Tabs[i];
                var b = Ui.Button("Tab" + t, Body, "", Ui.ButtonStyle.Ghost, () => ShowTab(t), 16);
                b.Rect.Place(new Vector2(0, 1), new Vector2(i * 300, 0), new Vector2(288, TabHeight));
                tabButtons[i] = b;
            }
            grid = Ui.Rect("Grid", Body);
            grid.Anchor(0, 0, 1, 1, 0, NoteHeight + 8, 0, TabHeight + 16);
            note = Ui.Label("Note", Body, "", Theme.Body, 16, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true);
            note.rectTransform.HBand(false, 0, NoteHeight);
        }

        void ShowTab(ToolTab t)
        {
            tab = t;
            Refresh();
        }

        protected override void Refresh()
        {
            Clear(grid);
            RefreshTabs();
            int i = 0;
            switch (tab)
            {
                case ToolTab.Infrastructure:
                    SeatCard(i++);
                    foreach (var t in Tools.Upgrades) if (t.Tab == ToolTab.Infrastructure) ToolCard(t, i++);
                    break;
                case ToolTab.Ai:
                    foreach (var p in Tools.AiPlans) AiCard(p, i++);
                    break;
                default:
                    foreach (var t in Tools.All) if (t.Tab == tab) ToolCard(t, i++);
                    break;
            }

            note.text = Company.HasActive
                ? Texts.Get("tools.note.active")
                : Texts.Format("tools.note", Theme.Money(Company.LicenseCostPerDay), Theme.Money(Company.Payroll));
        }

        void RefreshTabs()
        {
            for (int i = 0; i < Tabs.Length; i++)
            {
                var b = tabButtons[i];
                int owned = OwnedIn(Tabs[i]);
                b.Label.text = TabName(Tabs[i]) + (owned > 0 ? " · " + owned : "");
                b.Label.color = Tabs[i] == tab ? Theme.Safety : Theme.TextMuted;
                b.Background.color = Tabs[i] == tab ? Theme.PanelRaised : Theme.Panel;
            }
        }

        static string TabName(ToolTab t) =>
            Texts.Get(t == ToolTab.Infrastructure ? "tools.tab.infra" : t == ToolTab.Licenses ? "tools.tab.licenses" : t == ToolTab.Ai ? "tools.tab.ai" : "tools.tab.practices");

        int OwnedIn(ToolTab t)
        {
            if (t == ToolTab.Ai) return Company.Data.aiPlan == AiPlan.None ? 0 : 1;

            int n = 0;
            foreach (var tool in Tools.All)
                if (tool.Tab == t && Owns(tool)) n++;
            return n;
        }

        bool Owns(ToolDef t) => t.IsSubscription ? Company.HasLicense(t.Id) : Company.HasUpgrade(t.Id);

        // ---- Cartões ----------------------------------------------------------------------

        /// <summary>Cartão vazio na posição <paramref name="index"/> da grade de 2 colunas.</summary>
        RectTransform Card(int index, string icon, Color accent, string title, string concept, string detail, bool owned)
        {
            var card = Ui.Box("Card" + index, grid, owned ? Theme.PanelRaised : Theme.Floor).rectTransform;
            card.anchorMin = new Vector2(index % 2 == 0 ? 0 : 0.5f, 1);
            card.anchorMax = new Vector2(index % 2 == 0 ? 0.5f : 1, 1);
            card.pivot = new Vector2(0.5f, 1);
            card.offsetMin = new Vector2(index % 2 == 0 ? 0 : Gap / 2, -(index / 2) * (CardHeight + Gap) - CardHeight);
            card.offsetMax = new Vector2(index % 2 == 0 ? -Gap / 2 : 0, -(index / 2) * (CardHeight + Gap));
            Ui.Box("Accent", card, owned ? Theme.Ok : accent).rectTransform.VBand(true, 0, 6);

            var badge = Ui.Box("Icon", card, accent).rectTransform;
            badge.Place(new Vector2(0, 1), new Vector2(22, -18), new Vector2(64, 64));
            Ui.Label("Glyph", badge, icon, Theme.Display, icon.Length > 2 ? 20 : 26, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.Fill();

            Ui.Label("Title", card, title, Theme.Display, 22, Theme.Text).rectTransform.Place(new Vector2(0, 1), new Vector2(102, -14), new Vector2(560, 28));
            Ui.Label("Concept", card, concept.ToUpperInvariant(), Theme.MonoBold, 12, Theme.Safety)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(102, -44), new Vector2(560, 16));
            Ui.Label("Detail", card, detail, Theme.Body, 15, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(102, -66), new Vector2(560, 56));
            return card;
        }

        static Text Price(RectTransform card, string text, Color color)
        {
            var t = Ui.Label("Price", card, text, Theme.MonoBold, 14, color);
            t.rectTransform.Place(new Vector2(0, 0), new Vector2(102, 14), new Vector2(330, 44));
            return t;
        }

        static Ui.UiButton ActionButton(RectTransform card, string name, string label, bool enabled, Action onClick, Ui.ButtonStyle style)
        {
            var b = SmallButton(name, card, label, enabled, onClick, style);
            b.Rect.Place(new Vector2(1, 0), new Vector2(-16, 14), new Vector2(230, 46));
            return b;
        }

        void SeatCard(int index)
        {
            var d = Company.Data;
            var card = Card(index, "PC", Theme.Steel, Texts.Get("tools.seats"), "Capacidade da equipe",
                Texts.Format("tools.seats.title", d.team.Count, d.seats, Company.SeatCap) + ". " + Texts.Get("tools.seats.detail"), false);
            Price(card, Company.CanBuySeat ? Theme.Money(Company.SeatPrice) + " · cada nova custa 15% a mais" : "", Theme.Text);
            string label = Company.CanBuySeat ? Texts.Get("tools.buy")
                : d.seats < CampaignRules.MaxTeam ? Locked(SeatTier()) : Texts.Get("tools.seats.full");
            ActionButton(card, "BuySeat", label, Company.CanBuySeat && Company.Cash >= Company.SeatPrice, () => Act(Company.BuySeat), Ui.ButtonStyle.Primary);
        }

        void ToolCard(ToolDef t, int index)
        {
            var s = Company.Settings;
            bool owned = Owns(t), open = Tiers.LicenseLevel(t.Id) <= Company.Tier || owned, free = Company.CanChangeTeam;
            var card = Card(index, IconOf(t.Id), t.IsSubscription ? Theme.Steel : Theme.Safety, t.Name, t.Concept, t.Detail, owned);

            if (t.IsSubscription)
            {
                string price = t.PerPersonPerDay > 0
                    ? Texts.Format("tools.price.person", Theme.Money(t.PerPersonPerDay * s.salaryPercent / 100))
                    : Texts.Format("tools.price.day", Theme.Money(t.PerDay * s.salaryPercent / 100));
                string asked = AskedBy(t.Id);
                Price(card, price + (asked != null ? "\n" + asked : ""), owned ? Theme.Ok : Theme.Text);
                string label = !open ? Locked(t.Tier) : Texts.Get(owned ? "tools.cancel" : "tools.subscribe");
                ActionButton(card, "License" + t.Id, label, free && open, () => Act(() => Company.SetLicense(t.Id, !owned)), owned ? Ui.ButtonStyle.Ghost : Ui.ButtonStyle.Primary);
                return;
            }

            int cost = Tools.UpgradePrice(t, s);
            Price(card, owned ? Texts.Get("tools.owned") : Theme.Money(cost) + " · compra única", owned ? Theme.Ok : Theme.Text);
            if (owned) return;

            string buy = !open ? Locked(t.Tier) : Texts.Get("tools.buy");
            ActionButton(card, "Upgrade" + t.Id, buy, open && free && Company.Cash >= cost, () => Act(() => Company.BuyUpgrade(t.Id)), Ui.ButtonStyle.Primary);
        }

        void AiCard(AiPlanDef p, int index)
        {
            var s = Company.Settings;
            bool current = Company.Data.aiPlan == p.Plan, open = Company.IsAiUnlocked(p.Plan);
            string detail = p.Plan == AiPlan.None
                ? p.Detail
                : p.Detail + " " + Texts.Format("tools.ai.effect", p.DevPercent - 100, Number(p.UnreviewedBug), Number(p.ReviewedBug));
            var card = Card(index, "IA", Theme.Partial, p.Name, p.Plan == AiPlan.None ? "Sem aceleração" : "Velocidade × qualidade", detail, current);
            Price(card, p.LicensePerDay > 0 ? Texts.Format("tools.price.user", Theme.Money(Tools.AiLicense(p.Plan, s))) : "", current ? Theme.Ok : Theme.Text);
            string label = !open ? Locked(Tiers.LevelOf(p.Plan)) : Texts.Get(current ? "tools.ai.current" : "tools.ai.choose");
            ActionButton(card, "Ai" + (int)p.Plan, label, Company.CanChangeTeam && !current && open, () => Act(() => Company.SetAiPlan(p.Plan)), Ui.ButtonStyle.Secondary);
        }

        static string Number(double v) => v.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

        /// <summary>Que projetos pedem a licença (o mural recusa a proposta sem ela).</summary>
        static string AskedBy(string id) =>
            id == Tools.Repo ? Texts.Get("tools.asked.all") : id == Tools.Cloud ? Texts.Get("tools.asked.web") : id == Tools.TestKit ? Texts.Get("tools.asked.app") : null;

        static string IconOf(string id)
        {
            switch (id)
            {
                case Tools.Repo: return "GIT";
                case Tools.Cloud: return "NUV";
                case Tools.TestKit: return "QA";
                case Tools.Lint: return "LNT";
                case Tools.Monitoring: return "MON";
                case Tools.Ergonomics: return "ERG";
                case Tools.Pipeline: return "CI";
                case Tools.Staging: return "HML";
                case Tools.Wiki: return "WIK";
                case Tools.PullRequest: return "PR";
                case Tools.DefinitionOfDone: return "DOD";
                case Tools.StalledUpgrade: return "!";
                case Tools.ForecastUpgrade: return "MC";
                default: return "CFD";
            }
        }

        /// <summary>Botão de item bloqueado: o porte que libera (ADR-0055).</summary>
        static string Locked(int tier) => Texts.Format("tier.locked", Tiers.Get(tier).Short.ToUpperInvariant());

        /// <summary>Próximo porte que aumenta o teto de estações.</summary>
        int SeatTier()
        {
            int t = Company.Tier;
            while (t < Tiers.Max && Tiers.SeatCapFor(t) <= Company.Data.seats) t++;
            return t;
        }
    }
}
