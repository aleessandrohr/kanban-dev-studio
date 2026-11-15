using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Stack e processos (ADR-0053, ADR-0056, ADR-0057), aberto pelo servidor do escritório. Quatro abas
    /// (infraestrutura, licenças, IA e práticas do quadro); em cada uma, os itens agrupados pelo porte que libera,
    /// da garagem à Big Tech, com rolagem. Item essencial já vem com a empresa. Tudo se decide entre projetos.
    /// </summary>
    public class ToolsPanel : OfficeModal
    {
        const float TabHeight = 48, CardHeight = 180, Gap = 12, HeaderHeight = 34, NoteHeight = 36;

        static readonly ToolTab[] Tabs = { ToolTab.Infrastructure, ToolTab.Licenses, ToolTab.Ai, ToolTab.Practices };

        RectTransform content;
        ScrollRect scroll;
        Ui.UiButton[] tabButtons;
        Text note;
        ToolTab tab = ToolTab.Infrastructure;
        float cursor;

        ToolsPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static ToolsPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new ToolsPanel(c, onChanged);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildFrame(root, "ToolsPanel", Texts.Get("tools.title"), new Vector2(1500, 840), true);
            tabButtons = new Ui.UiButton[Tabs.Length];
            for (int i = 0; i < Tabs.Length; i++)
            {
                var t = Tabs[i];
                var b = Ui.Button("Tab" + t, Body, "", Ui.ButtonStyle.Ghost, () => ShowTab(t), 16);
                b.Rect.Place(new Vector2(0, 1), new Vector2(i * 300, 0), new Vector2(288, TabHeight));
                tabButtons[i] = b;
            }
            BuildScroll();
            note = Ui.Label("Note", Body, "", Theme.Body, 16, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true);
            note.rectTransform.HBand(false, 0, NoteHeight);
        }

        /// <summary>Lista com rolagem: roda do mouse, arrasto ou barra à direita.</summary>
        void BuildScroll()
        {
            var viewport = Ui.Box("Viewport", Body, new Color(0, 0, 0, 0), raycast: true).rectTransform;
            viewport.Anchor(0, 0, 1, 1, 0, NoteHeight + 8, 16, TabHeight + 12);
            viewport.gameObject.AddComponent<RectMask2D>();
            content = Ui.Rect("Grid", viewport);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = content.offsetMax = Vector2.zero;

            scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.inertia = false;
            scroll.scrollSensitivity = 90f;

            var track = Ui.Box("ScrollTrack", Body, Theme.Floor, raycast: true);
            track.rectTransform.VBand(false, 0, 8, NoteHeight + 8, TabHeight + 12);
            var handle = Ui.Box("ScrollHandle", track.transform, Theme.TextMuted, raycast: true);
            handle.rectTransform.Fill();
            var bar = track.gameObject.AddComponent<Scrollbar>();
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.handleRect = handle.rectTransform;
            bar.targetGraphic = handle;
            var nav = bar.navigation;
            nav.mode = Navigation.Mode.None;
            bar.navigation = nav;
            scroll.verticalScrollbar = bar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        }

        void ShowTab(ToolTab t)
        {
            tab = t;
            Refresh();
            scroll.verticalNormalizedPosition = 1;
        }

        protected override void Refresh()
        {
            Clear(content);
            RefreshTabs();
            cursor = 0;
            for (int tier = 0; tier <= Tiers.Max; tier++)
            {
                var entries = EntriesFor(tab, tier);
                if (entries.Count == 0) continue;

                Header(tier);
                for (int i = 0; i < entries.Count; i++) entries[i](Slot(i));
                cursor += (entries.Count + 1) / 2 * (CardHeight + Gap) + 6;
            }
            content.sizeDelta = new Vector2(0, cursor);

            note.text = Company.HasActive
                ? Texts.Get("tools.note.active")
                : Texts.Format("tools.note", Theme.Money(Company.LicenseCostPerDay), Theme.Money(Company.Payroll));
        }

        /// <summary>O que a aba mostra no porte: cada entrada desenha um cartão na posição dada.</summary>
        List<Action<Vector2>> EntriesFor(ToolTab t, int tier)
        {
            var list = new List<Action<Vector2>>();
            if (t == ToolTab.Infrastructure && tier == Tiers.Garage) list.Add(SeatCard);
            if (t == ToolTab.Ai)
                foreach (var p in Tools.AiPlans)
                    if (p.Tier == tier) list.Add(at => AiCard(p, at));
            foreach (var tool in Tools.All)
                if (tool.Tab == t && tool.Tier == tier) list.Add(at => ToolCard(tool, at));
            return list;
        }

        /// <summary>Faixa com o nome do porte; porte ainda não alcançado aparece apagado.</summary>
        void Header(int tier)
        {
            bool open = tier <= Company.Tier;
            var def = Tiers.Get(tier);
            string text = def.Name.ToUpperInvariant() + (open ? "" : " · " + Texts.Format("tier.locked", def.Short.ToUpperInvariant()));
            var label = Ui.Label("Tier" + tier, content, text, Theme.MonoBold, 14, open ? Theme.Safety : Theme.TextMuted);
            label.rectTransform.HBand(true, cursor + 4, HeaderHeight - 8);
            cursor += HeaderHeight;
        }

        /// <summary>Posição do cartão <paramref name="i"/> do grupo: coluna (0 ou 1) e topo.</summary>
        Vector2 Slot(int i) => new Vector2(i % 2, cursor + i / 2 * (CardHeight + Gap));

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

        /// <summary>Itens que a empresa escolheu na aba (sem contar os essenciais).</summary>
        int OwnedIn(ToolTab t)
        {
            int n = t == ToolTab.Ai && Company.Data.aiPlan != AiPlan.None ? 1 : 0;
            foreach (var tool in Tools.All)
                if (tool.Tab == t && !tool.Starter && Owns(tool)) n++;
            return n;
        }

        bool Owns(ToolDef t) => t.IsSubscription ? Company.HasLicense(t.Id) : Company.HasUpgrade(t.Id);

        // ---- Cartões ----------------------------------------------------------------------

        /// <summary>Cartão vazio em <paramref name="at"/> (coluna, topo) da grade de 2 colunas.</summary>
        RectTransform Card(Vector2 at, string icon, Color accent, string title, string concept, string detail, bool owned)
        {
            bool left = at.x == 0;
            var card = Ui.Box("Card " + title, content, owned ? Theme.PanelRaised : Theme.Floor).rectTransform;
            card.anchorMin = new Vector2(left ? 0 : 0.5f, 1);
            card.anchorMax = new Vector2(left ? 0.5f : 1, 1);
            card.pivot = new Vector2(0.5f, 1);
            card.offsetMin = new Vector2(left ? 0 : Gap / 2, -at.y - CardHeight);
            card.offsetMax = new Vector2(left ? -Gap / 2 : 0, -at.y);
            Ui.Box("Accent", card, owned ? Theme.Ok : accent).rectTransform.VBand(true, 0, 6);

            var badge = Ui.Box("Icon", card, accent).rectTransform;
            badge.Place(new Vector2(0, 1), new Vector2(22, -18), new Vector2(64, 64));
            Ui.Label("Glyph", badge, icon, Theme.Display, icon.Length > 2 ? 20 : 26, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.Fill();

            Ui.Label("Title", card, title, Theme.Display, 22, Theme.Text).rectTransform.Place(new Vector2(0, 1), new Vector2(102, -12), new Vector2(560, 28));
            Ui.Label("Concept", card, concept.ToUpperInvariant(), Theme.MonoBold, 12, Theme.Safety)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(102, -42), new Vector2(560, 16));
            Ui.Label("Detail", card, detail, Theme.Body, 15, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(102, -62), new Vector2(560, 58));
            return card;
        }

        static Text Price(RectTransform card, string text, Color color)
        {
            var t = Ui.Label("Price", card, text, Theme.MonoBold, 14, color);
            t.rectTransform.Place(new Vector2(0, 0), new Vector2(102, 12), new Vector2(330, 44));
            return t;
        }

        static Ui.UiButton ActionButton(RectTransform card, string name, string label, bool enabled, Action onClick, Ui.ButtonStyle style)
        {
            var b = SmallButton(name, card, label, enabled, onClick, style);
            b.Rect.Place(new Vector2(1, 0), new Vector2(-16, 12), new Vector2(230, 46));
            return b;
        }

        /// <summary>Estações: crescem sozinhas com o porte (ADR-0057), então o cartão só informa.</summary>
        void SeatCard(Vector2 at)
        {
            var card = Card(at, "PC", Theme.Steel, Texts.Get("tools.seats"), "Capacidade da equipe",
                Texts.Format("tools.seats.title", Company.Data.team.Count, Company.Seats) + ". " + Texts.Get("tools.seats.detail"), true);
            var next = Company.NextTier;
            Price(card, next != null && Tiers.SeatsFor(next.Level) > Company.Seats
                ? Texts.Format("tools.seats.next", next.Short, Tiers.SeatsFor(next.Level))
                : Texts.Get("tools.seats.full"), Theme.Ok);
        }

        void ToolCard(ToolDef t, Vector2 at)
        {
            var s = Company.Settings;
            bool owned = Owns(t), open = t.Tier <= Company.Tier || owned, free = Company.CanChangeTeam;
            var card = Card(at, IconOf(t.Id), t.IsSubscription ? Theme.Steel : Theme.Safety, t.Name, t.Concept, t.Detail, owned);

            if (t.IsSubscription)
            {
                string price = t.PerPersonPerDay > 0
                    ? Texts.Format("tools.price.person", Theme.Money(t.PerPersonPerDay * s.salaryPercent / 100))
                    : Texts.Format("tools.price.day", Theme.Money(t.PerDay * s.salaryPercent / 100));
                string asked = AskedBy(t.Id) ?? (t.Starter ? Texts.Get("tools.starter.sub") : null);
                Price(card, price + (asked != null ? "\n" + asked : ""), owned ? Theme.Ok : Theme.Text);
                string label = !open ? Locked(t.Tier) : Texts.Get(owned ? "tools.cancel" : "tools.subscribe");
                ActionButton(card, "License" + t.Id, label, free && open, () => Act(() => Company.SetLicense(t.Id, !owned)), owned ? Ui.ButtonStyle.Ghost : Ui.ButtonStyle.Primary);
                return;
            }

            if (t.Starter)
            {
                Price(card, Texts.Get("tools.starter"), Theme.Ok);
                return;
            }

            int cost = Tools.UpgradePrice(t, s);
            Price(card, owned ? Texts.Get("tools.owned") : Theme.Money(cost) + " · compra única", owned ? Theme.Ok : Theme.Text);
            if (owned) return;

            string buy = !open ? Locked(t.Tier) : Texts.Get("tools.buy");
            ActionButton(card, "Upgrade" + t.Id, buy, open && free && Company.Cash >= cost, () => Act(() => Company.BuyUpgrade(t.Id)), Ui.ButtonStyle.Primary);
        }

        void AiCard(AiPlanDef p, Vector2 at)
        {
            var s = Company.Settings;
            bool current = Company.Data.aiPlan == p.Plan, open = Company.IsAiUnlocked(p.Plan);
            string detail = p.Plan == AiPlan.None
                ? p.Detail
                : p.Detail + " " + Texts.Format("tools.ai.effect", p.DevPercent - 100, Number(p.UnreviewedBug), Number(p.ReviewedBug));
            var card = Card(at, "IA", Theme.Partial, p.Name, p.Plan == AiPlan.None ? "Sem aceleração" : "Plano de IA · velocidade × qualidade", detail, current);
            Price(card, p.LicensePerDay > 0 ? Texts.Format("tools.price.user", Theme.Money(Tools.AiLicense(p.Plan, s))) : "", current ? Theme.Ok : Theme.Text);
            string label = !open ? Locked(p.Tier) : Texts.Get(current ? "tools.ai.current" : "tools.ai.choose");
            ActionButton(card, "Ai" + (int)p.Plan, label, Company.CanChangeTeam && !current && open, () => Act(() => Company.SetAiPlan(p.Plan)), Ui.ButtonStyle.Secondary);
        }

        static string Number(double v) => v.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

        /// <summary>Que projetos pedem a licença (o mural recusa a proposta sem ela).</summary>
        static string AskedBy(string id) =>
            id == Tools.Repo ? Texts.Get("tools.asked.all") : id == Tools.Cloud ? Texts.Get("tools.asked.web") : id == Tools.TestKit ? Texts.Get("tools.asked.app") : null;

        static readonly Dictionary<string, string> Icons = new Dictionary<string, string>
        {
            { Tools.Repo, "GIT" }, { Tools.Chat, "CHT" }, { Tools.Cloud, "NUV" }, { Tools.Prototype, "UX" }, { Tools.TestKit, "QA" },
            { Tools.Lint, "LNT" }, { Tools.DevEnv, "ENV" }, { Tools.Monitoring, "MON" }, { Tools.Platform, "IDP" },
            { Tools.AiChat, "IA?" }, { Tools.AiReview, "IAR" }, { Tools.AiCodebase, "IAB" },
            { Tools.Backup, "UPS" }, { Tools.Pantry, "CAF" }, { Tools.Ergonomics, "ERG" }, { Tools.Pipeline, "CI" }, { Tools.Staging, "HML" },
            { Tools.RestRoom, "ZZZ" }, { Tools.Canary, "CAN" }, { Tools.Hybrid, "HIB" },
            { Tools.KanbanBoard, "KB" }, { Tools.Daily, "DLY" }, { Tools.Wiki, "WIK" }, { Tools.PullRequest, "PR" },
            { Tools.DefinitionOfDone, "DOD" }, { Tools.StalledUpgrade, "!" }, { Tools.Retro, "RET" }, { Tools.Mentoring, "MEN" },
            { Tools.ForecastUpgrade, "MC" }, { Tools.FlowDiagram, "CFD" }, { Tools.Pairing, "PAR" }, { Tools.Portfolio, "PTF" }
        };

        static string IconOf(string id) => Icons.TryGetValue(id, out var icon) ? icon : "?";

        /// <summary>Botão de item bloqueado: o porte que libera (ADR-0055).</summary>
        static string Locked(int tier) => Texts.Format("tier.locked", Tiers.Get(tier).Short.ToUpperInvariant());
    }
}
