using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Melhorias (ADR-0053, ADR-0067, ADR-0071), aberto pelo bloco da parede. Uma aba por tipo (equipe, qualidade, fluxo,
    /// infraestrutura e IA); em cada uma, um cartão por linha de melhoria, só de compra. Os blocos I, II, III do cartão
    /// são um seletor: clicar mostra o que aquele nível traz, com o atual marcado; o botão compra só o próximo. As
    /// licenças que o projeto exige e o plano de IA (assinaturas por dia) têm cartões próprios. Tudo se decide entre projetos.
    /// </summary>
    public class ToolsPanel : OfficeModal
    {
        protected override string LockedDuringProject => "as melhorias e o plano de IA ficam como estão até o fim do contrato. Volte aqui entre projetos.";

        const float TabHeight = 48, CardHeight = 290, Gap = 12, NoteHeight = 36, IconBox = 76, TextX = 108, PipW = 46;

        static readonly ToolTab[] Tabs = { ToolTab.Team, ToolTab.Quality, ToolTab.Flow, ToolTab.Infrastructure, ToolTab.Ai };

        RectTransform content;
        ScrollRect scroll;
        Ui.UiButton[] tabButtons;
        Text note;
        ToolTab tab = ToolTab.Team;
        /// <summary>Nível escolhido no seletor de cada linha (0 = nenhum escolhido: mostra o próximo).</summary>
        readonly Dictionary<string, int> picked = new Dictionary<string, int>();
        /// <summary>Plano de IA escolhido no seletor, para ver antes de usar.</summary>
        AiPlan? pickedPlan;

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
            float keep = scroll != null ? scroll.verticalNormalizedPosition : 1;
            Clear(content);
            RefreshTabs();
            var entries = EntriesFor(tab);
            for (int i = 0; i < entries.Count; i++) entries[i](new Vector2(i % 2, i / 2 * (CardHeight + Gap)));
            content.sizeDelta = new Vector2(0, (entries.Count + 1) / 2 * (CardHeight + Gap));
            if (scroll != null) scroll.verticalNormalizedPosition = keep;

            note.text = Company.HasActive
                ? Texts.Get("tools.note.active")
                : Texts.Format("tools.note", Theme.Money(Company.LicenseCostPerDay), Theme.Money(Company.Payroll));
        }

        /// <summary>O que a aba mostra: estações e licenças na Infraestrutura, o plano de IA na IA, e as linhas do tipo.</summary>
        List<Action<Vector2>> EntriesFor(ToolTab t)
        {
            var list = new List<Action<Vector2>>();
            if (t == ToolTab.Infrastructure)
            {
                list.Add(SeatCard);
                list.Add(LicensesCard);
            }
            if (t == ToolTab.Ai) list.Add(AiPlanCard);
            var lines = new List<ToolLine>(Array.FindAll(Tools.Lines, l => l.Tab == t));
            // Ordem estável: pelo porte do nível I, e na ordem do catálogo dentro do mesmo porte.
            lines.Sort((a, b) => a.Tier != b.Tier ? a.Tier.CompareTo(b.Tier) : Array.IndexOf(Tools.Lines, a).CompareTo(Array.IndexOf(Tools.Lines, b)));
            foreach (var line in lines) list.Add(at => LineCard(line, at));
            return list;
        }

        void RefreshTabs()
        {
            for (int i = 0; i < Tabs.Length; i++)
            {
                var b = tabButtons[i];
                int ready = Company.HasActive ? 0 : ReadyIn(Tabs[i]);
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

        // ---- Peças dos cartões -------------------------------------------------------------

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

        /// <summary>
        /// Seletor de estágios: um bloco por estágio, na faixa do cartão. Verde = a empresa tem; contorno amarelo = o que está
        /// sendo mostrado; "ATUAL" sobre o estágio em uso. Clicar mostra o estágio embaixo.
        /// </summary>
        void Stages(RectTransform card, string id, string[] names, int owned, int current, int shown, Action<int> onPick)
        {
            Write(card, "StagesCaption", "ESTÁGIOS · CLIQUE PARA VER", Theme.MonoBold, 11, Theme.TextMuted, 102, 14, TextX);
            for (int i = 0; i < names.Length; i++)
            {
                int n = i;
                bool has = i < owned, isShown = i == shown, isCurrent = i == current;
                var frame = Ui.Box("Stage" + i, card, isShown ? Theme.Safety : Theme.Rule, raycast: true).rectTransform;
                frame.Place(new Vector2(0, 1), new Vector2(TextX + i * (PipW + 6), -120), new Vector2(PipW, 30));
                var fill = Ui.Box("Fill", frame, has ? Theme.Ok : isShown ? Theme.PanelRaised : Theme.Panel).rectTransform;
                fill.Fill(isShown ? 3 : 1);
                Ui.Label("Name", fill, names[i], Theme.MonoBold, 12, has ? Theme.Ink : isShown ? Theme.Text : Theme.TextMuted, TextAnchor.MiddleCenter).rectTransform.Fill();
                var b = frame.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                b.onClick.AddListener(() =>
                {
                    SynthAudioService.Instance.Play(Sfx.Click);
                    onPick(n);
                });
                if (isCurrent)
                    Ui.Label("Current", card, "ATUAL", Theme.MonoBold, 10, Theme.Ok, TextAnchor.MiddleCenter)
                        .rectTransform.Place(new Vector2(0, 1), new Vector2(TextX + i * (PipW + 6), -152), new Vector2(PipW, 12));
            }
        }

        static Ui.UiButton MainButton(RectTransform card, string name, string label, bool enabled, Action onClick, Ui.ButtonStyle style = Ui.ButtonStyle.Primary)
        {
            var b = SmallButton(name, card, label, enabled, onClick, style);
            b.Rect.Place(new Vector2(1, 0), new Vector2(-16, 12), new Vector2(260, 44));
            return b;
        }

        // ---- Linha de melhoria -------------------------------------------------------------

        /// <summary>
        /// Linha de melhoria: ícone, nome, o seletor I, II, III e o nível escolhido nele, com vantagem, desvantagem, custo e o
        /// porte que libera. O botão compra só o próximo nível; os outros dizem por que não.
        /// </summary>
        void LineCard(ToolLine line, Vector2 at)
        {
            var s = Company.Settings;
            int level = Company.LevelOf(line);
            var next = Company.NextLevel(line);
            bool unlocked = Company.IsLineUnlocked(line) || level > 0;
            var card = Card(at, line.Id, level > 0, level == line.Levels.Length ? Theme.Ok : level > 0 ? Theme.Safety : unlocked ? Theme.Steel : Theme.Rule);
            Icon(card, line.Id, unlocked ? Theme.PanelRaised : Theme.Panel, !unlocked);

            Write(card, "Title", line.Name, Theme.Display, 22, unlocked ? Theme.Text : Theme.TextMuted, 14, 28);
            Write(card, "Summary", line.Summary.ToUpperInvariant(), Theme.MonoBold, 12, Theme.Safety, 44, 16);
            Write(card, "Now", level == 0 ? "Nenhum nível ainda." : "AGORA · NÍVEL " + Tools.Roman(level) + " DE " + Tools.Roman(line.Levels.Length),
                Theme.MonoBold, 12, level == 0 ? Theme.TextMuted : Theme.Ok, 64, 18);

            // Sem escolha no seletor, mostra o próximo nível (ou o último, com a linha completa).
            int shown = picked.TryGetValue(line.Id, out int p) ? p : (next != null ? next.Level : line.Levels.Length) - 1;
            var names = Array.ConvertAll(line.Levels, l => Tools.Roman(l.Level));
            Stages(card, line.Id, names, level, level - 1, shown, n => { picked[line.Id] = n; Refresh(); });

            var t = line.Levels[shown];
            Write(card, "Level", "NÍVEL " + Tools.Roman(t.Level) + " · " + t.Name.ToUpperInvariant() + "  (" + t.Concept + ")", Theme.MonoBold, 13, Theme.Text, 166, 18, 20);
            Write(card, "Pro", "+ " + t.Detail, Theme.Body, 15, Theme.Ok, 186, 38, 20);
            Write(card, "Con", "− " + t.Downside, Theme.Body, 15, Theme.Partial, 224, 36, 20, 290);
            Write(card, "Cost", Theme.Money(Tools.UpgradePrice(t, s)) + " · compra única", Theme.MonoBold, 13, Theme.Text, 262, 22, 20, 290);

            bool owned = t.Level <= level, isNext = next != null && t.Level == next.Level;
            string label = owned ? "JÁ TEM ESTE NÍVEL"
                : !isNext ? "PRIMEIRO O NÍVEL " + Tools.Roman(next.Level)
                : t.Tier > Company.Tier ? Texts.Format("tier.locked", Tiers.Get(t.Tier).Short.ToUpperInvariant())
                : LockedOr(level == 0 ? Texts.Get("tools.buy") + " NÍVEL I" : Texts.Format("tools.upgrade", Tools.Roman(t.Level)));
            bool can = isNext && Company.CanTakeLevel(t) && Company.CanChangeTeam && Company.Cash >= Tools.UpgradePrice(t, s);
            MainButton(card, "Take" + line.Id, label, can, () =>
            {
                picked.Remove(line.Id);
                Act(() => Company.TakeNextLevel(line.Id));
            });
        }

        // ---- Licenças dos projetos e estações ----------------------------------------------

        /// <summary>Licenças que o contrato exige (ADR-0071): assinatura por dia, com quem pede cada uma.</summary>
        void LicensesCard(Vector2 at)
        {
            var s = Company.Settings;
            var card = Card(at, "Licenses", true, Theme.Steel);
            Icon(card, "codigo", Theme.PanelRaised, false);
            Write(card, "Title", "Licenças dos projetos", Theme.Display, 22, Theme.Text, 14, 28);
            Write(card, "Summary", "ASSINATURA POR DIA DE PROJETO", Theme.MonoBold, 12, Theme.Safety, 44, 16);
            Write(card, "Detail", "O contrato que pede a licença assina ao ser aceito. Cancelar corta a despesa, mas o próximo projeto que pedir assina de novo.",
                Theme.Body, 15, Theme.TextMuted, 64, 40, TextX);
            for (int i = 0; i < Tools.ProjectLicenses.Length; i++)
            {
                var l = Tools.License(Tools.ProjectLicenses[i]);
                bool on = Company.HasLicense(l.Id);
                float y = 120 + i * 78;
                string price = l.PerPersonPerDay > 0 ? Texts.Format("tools.price.person", Theme.Money(Tools.LicensePrice(l, s))) : Texts.Format("tools.price.day", Theme.Money(Tools.LicensePrice(l, s)));
                Write(card, "Name" + i, l.Name.ToUpperInvariant() + (on ? " · ASSINADA" : ""), Theme.MonoBold, 13, on ? Theme.Ok : Theme.Text, y, 18, 20, 200);
                Write(card, "Why" + i, price + " · " + AskedBy(l.Id), Theme.Body, 14, Theme.TextMuted, y + 22, 40, 20, 200);
                var b = SmallButton("License" + l.Id, card, LockedOr(Texts.Get(on ? "tools.cancel" : "tools.subscribe")), Company.CanChangeTeam,
                    () => Act(() => Company.SetLicense(l.Id, !on)), on ? Ui.ButtonStyle.Ghost : Ui.ButtonStyle.Secondary);
                b.Rect.Place(new Vector2(1, 1), new Vector2(-16, -y), new Vector2(170, 40));
            }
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

        // ---- Plano de IA -------------------------------------------------------------------

        /// <summary>
        /// Plano de IA num cartão só (ADR-0071): os estágios Sem IA, Assistente, Agente e Squad no seletor. É escolha, não
        /// sequência: dá para voltar a um plano menor. A licença é por pessoa que usa, por dia de projeto.
        /// </summary>
        void AiPlanCard(Vector2 at)
        {
            var s = Company.Settings;
            var plans = Tools.AiPlans;
            int current = Array.FindIndex(plans, p => p.Plan == Company.Data.aiPlan);
            int shown = pickedPlan.HasValue ? Array.FindIndex(plans, p => p.Plan == pickedPlan.Value) : current;
            var card = Card(at, "AiPlan", current > 0, current > 0 ? Theme.Safety : Theme.Steel);
            Icon(card, "ia", Theme.PanelRaised, false);
            Write(card, "Title", "Plano de IA", Theme.Display, 22, Theme.Text, 14, 28);
            Write(card, "Summary", "VELOCIDADE × QUALIDADE · ASSINATURA POR PESSOA", Theme.MonoBold, 12, Theme.Safety, 44, 16);
            Write(card, "Now", "AGORA · " + plans[current].Name.ToUpperInvariant(), Theme.MonoBold, 12, current > 0 ? Theme.Ok : Theme.TextMuted, 64, 18);
            var names = new[] { "SEM", "I", "II", "III" };
            // No seletor do plano, "a empresa tem" é o plano em uso: o bloco dele fica verde.
            Stages(card, "ai", names, 0, current, shown, n => { pickedPlan = plans[n].Plan; Refresh(); });
            var stageOwned = card.Find("Stage" + current + "/Fill");
            if (stageOwned != null) stageOwned.GetComponent<Image>().color = Theme.Ok;

            var t = plans[shown];
            Write(card, "Level", t.Name.ToUpperInvariant() + (t.Plan == AiPlan.None ? "" : "  (" + Tiers.Get(t.Tier).Name + ")"), Theme.MonoBold, 13, Theme.Text, 166, 18, 20);
            Write(card, "Pro", "+ " + t.Detail + (t.Plan == AiPlan.None ? "" : " Dev rende " + (t.DevPercent - 100) + "% a mais."), Theme.Body, 15, Theme.Ok, 186, 38, 20);
            Write(card, "Con", t.Plan == AiPlan.None ? "− Sem aceleração." : "− " + Texts.Format("tools.ai.effect", t.DevPercent - 100, Number(t.UnreviewedBug), Number(t.ReviewedBug)),
                Theme.Body, 15, Theme.Partial, 224, 36, 20, 290);
            Write(card, "Cost", t.LicensePerDay > 0 ? Texts.Format("tools.price.user", Theme.Money(Tools.AiLicense(t.Plan, s))) : "Sem custo", Theme.MonoBold, 13, Theme.Text, 262, 22, 20, 290);

            bool open = Company.IsAiUnlocked(t.Plan), isCurrent = shown == current;
            string label = isCurrent ? Texts.Get("tools.ai.current") : !open ? Texts.Format("tier.locked", Tiers.Get(t.Tier).Short.ToUpperInvariant()) : LockedOr("USAR ESTE PLANO");
            MainButton(card, "Ai" + (int)t.Plan, label, Company.CanChangeTeam && !isCurrent && open, () =>
            {
                pickedPlan = null;
                Act(() => Company.SetAiPlan(t.Plan));
            }, Ui.ButtonStyle.Secondary);
        }

        static string Number(double v) => v.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

        /// <summary>Que projetos pedem a licença (aceitar o contrato assina).</summary>
        static string AskedBy(string id) =>
            id == Tools.Repo ? Texts.Get("tools.asked.all") : id == Tools.Cloud ? Texts.Get("tools.asked.web") : "";
    }
}
