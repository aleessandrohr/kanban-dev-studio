using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Melhorias (ADR-0053, ADR-0056, ADR-0067), aberto pelo bloco da parede. Uma aba por tipo (equipe, qualidade, fluxo,
    /// infraestrutura e IA); em cada uma, um cartão por linha de melhoria, com ícone, o nível atual, o que o próximo nível
    /// traz de vantagem e de desvantagem, o custo e o porte que libera. A empresa começa sem nenhuma. Tudo se decide entre projetos.
    /// </summary>
    public class ToolsPanel : OfficeModal
    {
        protected override string LockedDuringProject => "as melhorias e o plano de IA ficam como estão até o fim do contrato. Volte aqui entre projetos.";

        const float TabHeight = 48, CardHeight = 262, Gap = 12, NoteHeight = 36, IconBox = 76, TextX = 108;

        static readonly ToolTab[] Tabs = { ToolTab.Team, ToolTab.Quality, ToolTab.Flow, ToolTab.Infrastructure, ToolTab.Ai };

        RectTransform content;
        ScrollRect scroll;
        Ui.UiButton[] tabButtons;
        Text note;
        ToolTab tab = ToolTab.Team;

        ToolsPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static ToolsPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new ToolsPanel(c, onChanged);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildHubFrame(root, "ToolsPanel", HubStack);
            tabButtons = new Ui.UiButton[Tabs.Length];
            for (int i = 0; i < Tabs.Length; i++)
            {
                var t = Tabs[i];
                var b = Ui.Button("Tab" + t, Body, "", Ui.ButtonStyle.Ghost, () => ShowTab(t), 15);
                b.Rect.Place(new Vector2(0, 1), new Vector2(i * 240, 0), new Vector2(230, TabHeight));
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
            var entries = EntriesFor(tab);
            for (int i = 0; i < entries.Count; i++) entries[i](new Vector2(i % 2, i / 2 * (CardHeight + Gap)));
            content.sizeDelta = new Vector2(0, (entries.Count + 1) / 2 * (CardHeight + Gap));

            note.text = Company.HasActive
                ? Texts.Get("tools.note.active")
                : Texts.Format("tools.note", Theme.Money(Company.LicenseCostPerDay), Theme.Money(Company.Payroll));
        }

        /// <summary>O que a aba mostra: as linhas do tipo, do porte menor para o maior; estações e planos de IA nas abas deles.</summary>
        List<Action<Vector2>> EntriesFor(ToolTab t)
        {
            var list = new List<Action<Vector2>>();
            if (t == ToolTab.Infrastructure) list.Add(SeatCard);
            var lines = new List<ToolLine>(Array.FindAll(Tools.Lines, l => l.Tab == t));
            // Ordem estável: pelo porte do nível I, e na ordem do catálogo dentro do mesmo porte.
            lines.Sort((a, b) => a.Tier != b.Tier ? a.Tier.CompareTo(b.Tier) : Array.IndexOf(Tools.Lines, a).CompareTo(Array.IndexOf(Tools.Lines, b)));
            foreach (var line in lines) list.Add(at => LineCard(line, at));
            if (t == ToolTab.Ai)
                foreach (var p in Tools.AiPlans)
                    list.Add(at => AiCard(p, at));
            return list;
        }

        void RefreshTabs()
        {
            for (int i = 0; i < Tabs.Length; i++)
            {
                var b = tabButtons[i];
                int ready = ReadyIn(Tabs[i]);
                b.Label.text = TabName(Tabs[i]) + (ready > 0 ? " · " + ready + " NOVO" + (ready > 1 ? "S" : "") : "");
                b.Label.color = Tabs[i] == tab ? Theme.Safety : ready > 0 ? Theme.Text : Theme.TextMuted;
                b.Background.color = Tabs[i] == tab ? Theme.PanelRaised : Theme.Panel;
            }
        }

        static string TabName(ToolTab t) => Texts.Get(
            t == ToolTab.Team ? "tools.tab.team" : t == ToolTab.Quality ? "tools.tab.quality" : t == ToolTab.Flow ? "tools.tab.flow" :
            t == ToolTab.Infrastructure ? "tools.tab.infrastructure" : "tools.tab.ai");

        /// <summary>Linhas da aba com o próximo nível liberado para comprar agora.</summary>
        int ReadyIn(ToolTab t)
        {
            int n = 0;
            foreach (var line in Tools.Lines)
                if (line.Tab == t && Company.CanTakeLevel(Company.NextLevel(line))) n++;
            return n;
        }

        // ---- Cartões ----------------------------------------------------------------------

        /// <summary>Cartão vazio em <paramref name="at"/> (coluna, topo) da grade de 2 colunas.</summary>
        RectTransform Card(Vector2 at, string name, bool active, Color accent)
        {
            bool left = at.x == 0;
            var card = Ui.Box("Card " + name, content, active ? Theme.PanelRaised : Theme.Floor).rectTransform;
            card.anchorMin = new Vector2(left ? 0 : 0.5f, 1);
            card.anchorMax = new Vector2(left ? 0.5f : 1, 1);
            card.pivot = new Vector2(0.5f, 1);
            card.offsetMin = new Vector2(left ? 0 : Gap / 2, -at.y - CardHeight);
            card.offsetMax = new Vector2(left ? -Gap / 2 : 0, -at.y);
            Ui.Box("Accent", card, accent).rectTransform.VBand(true, 0, 6);
            return card;
        }

        /// <summary>Ícone em pixel art sobre a caixa da cor da linha; apagado enquanto a linha está bloqueada.</summary>
        static void Icon(RectTransform card, string id, Color background, bool locked)
        {
            var box = Ui.Box("IconBox", card, background).rectTransform;
            box.Place(new Vector2(0, 1), new Vector2(20, -18), new Vector2(IconBox, IconBox));
            var img = Ui.Box("Icon", box, Color.white).GetComponent<Image>();
            img.sprite = ToolIcons.Get(id);
            img.color = locked ? new Color(1, 1, 1, 0.35f) : Color.white;
            img.rectTransform.Anchor(0, 0, 1, 1, 8, 8, 8, 8);
        }

        static Text Write(RectTransform card, string name, string text, Font font, int size, Color color, float y, float h, float x = TextX, float right = 20)
        {
            var t = Ui.Label(name, card, text, font, size, color, TextAnchor.UpperLeft, wrap: true);
            t.rectTransform.anchorMin = new Vector2(0, 1);
            t.rectTransform.anchorMax = new Vector2(1, 1);
            t.rectTransform.pivot = new Vector2(0, 1);
            t.rectTransform.offsetMin = new Vector2(x, -y - h);
            t.rectTransform.offsetMax = new Vector2(-right, -y);
            return t;
        }

        /// <summary>Um bloco por nível (I, II, III...): cheio quando a empresa tem, apagado quando falta.</summary>
        static void LevelPips(RectTransform card, ToolLine line, int level)
        {
            for (int i = 0; i < line.Levels.Length; i++)
            {
                int n = line.Levels.Length - i;
                bool owned = n <= level;
                var pip = Ui.Box("Pip" + n, card, owned ? Theme.Ok : Theme.Panel).rectTransform;
                pip.Place(new Vector2(1, 1), new Vector2(-20 - i * 42, -18), new Vector2(36, 24));
                Ui.Label("Roman", pip, Tools.Roman(n), Theme.MonoBold, 12, owned ? Theme.Ink : Theme.TextMuted, TextAnchor.MiddleCenter).rectTransform.Fill();
            }
        }

        /// <summary>
        /// Linha de melhoria: ícone, nome, níveis, o que a empresa já tem e o próximo nível com vantagem, desvantagem,
        /// custo e o botão de comprar, assinar ou fazer o upgrade. Bloqueada, diz o porte que libera.
        /// </summary>
        void LineCard(ToolLine line, Vector2 at)
        {
            var s = Company.Settings;
            int level = Company.LevelOf(line);
            var next = Company.NextLevel(line);
            bool unlocked = Company.IsLineUnlocked(line) || level > 0;
            var card = Card(at, line.Id, level > 0, level == line.Levels.Length ? Theme.Ok : level > 0 ? Theme.Safety : unlocked ? Theme.Steel : Theme.Rule);
            Icon(card, line.Id, unlocked ? Theme.PanelRaised : Theme.Panel, !unlocked);
            LevelPips(card, line, level);

            Write(card, "Title", line.Name, Theme.Display, 22, unlocked ? Theme.Text : Theme.TextMuted, 14, 28, TextX, 20 + line.Levels.Length * 42);
            Write(card, "Summary", line.Summary.ToUpperInvariant(), Theme.MonoBold, 12, Theme.Safety, 44, 16);
            var current = level > 0 ? line.Levels[level - 1] : null;
            Write(card, "Now", current == null ? "Nenhum nível ainda." : "AGORA · NÍVEL " + Tools.Roman(level) + " · " + current.Name.ToUpperInvariant(),
                Theme.MonoBold, 12, current == null ? Theme.TextMuted : Theme.Ok, 64, 18);

            if (next == null)
            {
                Write(card, "Done", "Linha completa: todos os níveis já valem em todo projeto.", Theme.Body, 15, Theme.TextMuted, 104, 40);
                CancelButton(card, current);
                return;
            }

            Write(card, "Next", "PRÓXIMO · NÍVEL " + Tools.Roman(next.Level) + " · " + next.Name.ToUpperInvariant() + "  (" + next.Concept + ")",
                Theme.MonoBold, 13, Theme.Text, 98, 18, 20);
            Write(card, "Pro", "+ " + next.Detail, Theme.Body, 15, Theme.Ok, 120, 40, 20);
            Write(card, "Con", "− " + next.Downside, Theme.Body, 15, Theme.Partial, 162, 38, 20);

            string cost = next.IsSubscription
                ? (next.PerPersonPerDay > 0 ? Texts.Format("tools.price.person", Theme.Money(Tools.LicensePrice(next, s))) : Texts.Format("tools.price.day", Theme.Money(Tools.LicensePrice(next, s)))) + " · assinatura"
                : Theme.Money(Tools.UpgradePrice(next, s)) + " · compra única";
            string asked = AskedBy(next.Id);
            Write(card, "Cost", cost + (asked != null ? " · " + asked : ""), Theme.MonoBold, 13, Theme.Text, 214, 34, 20, 270);

            bool open = Company.CanTakeLevel(next), free = Company.CanChangeTeam;
            bool afford = next.IsSubscription || Company.Cash >= Tools.UpgradePrice(next, s);
            string label = next.Tier > Company.Tier ? Locked(next.Tier)
                : level == 0 ? Texts.Get(next.IsSubscription ? "tools.subscribe" : "tools.buy") + " NÍVEL I"
                : Texts.Format("tools.upgrade", Tools.Roman(next.Level));
            var b = SmallButton("Take" + line.Id, card, label, open && free && afford, () => Act(() => Company.TakeNextLevel(line.Id)), Ui.ButtonStyle.Primary);
            b.Rect.Place(new Vector2(1, 0), new Vector2(-16, 12), new Vector2(240, 44));
            if (current != null && current.IsSubscription) CancelButton(card, current, 264);
        }

        /// <summary>Cancelar a assinatura do nível mais alto da linha (os de baixo continuam).</summary>
        void CancelButton(RectTransform card, ToolDef current, float right = 16)
        {
            if (current == null || !current.IsSubscription) return;

            var b = SmallButton("Cancel" + current.Id, card, Texts.Get("tools.cancel") + " " + Tools.Roman(current.Level), Company.CanChangeTeam,
                () => Act(() => Company.SetLicense(current.Id, false)), Ui.ButtonStyle.Ghost);
            b.Rect.Place(new Vector2(1, 0), new Vector2(-right, 12), new Vector2(150, 44));
        }

        /// <summary>Estações: crescem sozinhas com o porte (ADR-0057), então o cartão só informa.</summary>
        void SeatCard(Vector2 at)
        {
            var card = Card(at, "Seats", true, Theme.Ok);
            Icon(card, "estacoes", Theme.PanelRaised, false);
            Write(card, "Title", Texts.Get("tools.seats"), Theme.Display, 22, Theme.Text, 14, 28);
            Write(card, "Summary", "CAPACIDADE DA EQUIPE", Theme.MonoBold, 12, Theme.Safety, 44, 16);
            Write(card, "Now", Texts.Format("tools.seats.title", Company.Data.team.Count, Company.Seats).ToUpperInvariant(), Theme.MonoBold, 12, Theme.Ok, 64, 18);
            Write(card, "Detail", Texts.Get("tools.seats.detail"), Theme.Body, 15, Theme.TextMuted, 104, 60, 20);
            var next = Company.NextTier;
            Write(card, "Next", next != null && Tiers.SeatsFor(next.Level) > Company.Seats
                ? Texts.Format("tools.seats.next", next.Short, Tiers.SeatsFor(next.Level))
                : Texts.Get("tools.seats.full"), Theme.MonoBold, 13, Theme.Ok, 214, 34, 20);
        }

        void AiCard(AiPlanDef p, Vector2 at)
        {
            var s = Company.Settings;
            bool current = Company.Data.aiPlan == p.Plan, open = Company.IsAiUnlocked(p.Plan);
            var card = Card(at, "Ai" + (int)p.Plan, current, current ? Theme.Ok : open ? Theme.Partial : Theme.Rule);
            Icon(card, "ia", open ? Theme.PanelRaised : Theme.Panel, !open);
            Write(card, "Title", p.Name, Theme.Display, 22, open ? Theme.Text : Theme.TextMuted, 14, 28);
            Write(card, "Summary", p.Plan == AiPlan.None ? "SEM ACELERAÇÃO" : "PLANO DE IA · VELOCIDADE × QUALIDADE", Theme.MonoBold, 12, Theme.Safety, 44, 16);
            Write(card, "Now", current ? "EM USO NA EMPRESA" : "", Theme.MonoBold, 12, Theme.Ok, 64, 18);
            Write(card, "Pro", "+ " + p.Detail, Theme.Body, 15, Theme.Ok, 104, 40, 20);
            if (p.Plan != AiPlan.None)
                Write(card, "Con", "− " + Texts.Format("tools.ai.effect", p.DevPercent - 100, Number(p.UnreviewedBug), Number(p.ReviewedBug)), Theme.Body, 15, Theme.Partial, 150, 38, 20);
            Write(card, "Cost", p.LicensePerDay > 0 ? Texts.Format("tools.price.user", Theme.Money(Tools.AiLicense(p.Plan, s))) : "Sem custo", Theme.MonoBold, 13, Theme.Text, 214, 34, 20, 270);
            string label = !open ? Locked(p.Tier) : Texts.Get(current ? "tools.ai.current" : "tools.ai.choose");
            var b = SmallButton("Ai" + (int)p.Plan, card, label, Company.CanChangeTeam && !current && open, () => Act(() => Company.SetAiPlan(p.Plan)), Ui.ButtonStyle.Secondary);
            b.Rect.Place(new Vector2(1, 0), new Vector2(-16, 12), new Vector2(240, 44));
        }

        static string Number(double v) => v.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

        /// <summary>Que projetos pedem a licença (aceitar o contrato assina).</summary>
        static string AskedBy(string id) =>
            id == Tools.Repo ? Texts.Get("tools.asked.all") : id == Tools.Cloud ? Texts.Get("tools.asked.web") : id == Tools.TestKit ? Texts.Get("tools.asked.app") : null;

        /// <summary>Botão de nível bloqueado: o porte que libera (ADR-0055).</summary>
        static string Locked(int tier) => Texts.Format("tier.locked", Tiers.Get(tier).Short.ToUpperInvariant());
    }
}
