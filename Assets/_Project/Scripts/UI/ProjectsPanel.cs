using System;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Consulta de projetos com acerto, entregas, reputação e decisões.</summary>
    public class ProjectsPanel : OfficeModal
    {
        const float ListW = 470, RowH = 66, RowGap = 6, DetailX = 510, DetailW = 830, ColW = 400, ColGap = 30;

        RectTransform list, listContent, detail;
        int selected = -1;

        ProjectsPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static ProjectsPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new ProjectsPanel(c, onChanged);
            p.BuildHubFrame(root, "Projects", GameText.Get("projects.title"));
            p.list = Ui.Rect("List", p.Body);
            p.list.anchorMin = Vector2.zero;
            p.list.anchorMax = new Vector2(0, 1);
            p.list.pivot = new Vector2(0, 1);
            p.list.offsetMin = Vector2.zero;
            p.list.offsetMax = new Vector2(ListW, 0);
            p.listContent = Scroll(p.list);
            p.detail = Ui.Rect("Detail", p.Body);
            p.detail.Anchor(0, 0, 1, 1, DetailX, 0, 0, 0);
            return p;
        }

        /// <summary>Lista rolável: a roda do mouse e o arrasto descem pelos projetos mais antigos.</summary>
        static RectTransform Scroll(RectTransform area)
        {
            var viewport = Ui.Box("Viewport", area, new Color(0, 0, 0, 0), raycast: true).rectTransform;
            viewport.Fill();
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = Ui.Rect("Rows", viewport);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = content.offsetMax = Vector2.zero;
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.inertia = false;
            scroll.scrollSensitivity = 40f;
            return content;
        }

        protected override void Refresh()
        {
            Clear(listContent);
            Clear(detail);
            var h = Company.Data.history;
            if (h.Count == 0)
            {
                Label(listContent, GameText.Get("projects.empty"), Theme.Body, 20, Theme.TextMuted, 0, 0, ListW, 80, wrap: true);
                return;
            }
            if (selected < 0 || selected >= h.Count) selected = h.Count - 1;
            listContent.sizeDelta = new Vector2(0, h.Count * (RowH + RowGap));
            for (int i = h.Count - 1, row = 0; i >= 0; i--, row++) Row(h[i], i, row);
            Detail(h[selected]);
        }

        // ---- Lista -------------------------------------------------------------------------

        void Row(ContractSettlement s, int index, int row)
        {
            int at = index;
            var b = Ui.Button("Project" + row, listContent, "", Ui.ButtonStyle.Secondary, () => { selected = at; Refresh(); }, 13);
            b.Rect.Place(new Vector2(0, 1), new Vector2(0, -row * (RowH + RowGap)), new Vector2(ListW - 14, RowH));
            bool on = index == selected;
            b.Background.color = on ? Theme.PanelRaised : Theme.Floor;
            Ui.Box("Mark", b.Rect, StatusColor(s)).rectTransform.VBand(true, 0, 6);
            if (on) Ui.Box("Selected", b.Rect, Theme.Safety).rectTransform.VBand(false, 0, 4);
            Label(b.Rect, s.client, Theme.BodyBold, 18, Theme.Text, 20, 8, ListW - 190, 26).Shrink();
            Label(b.Rect, StatusName(s) + " · " + OffersPanel.RiskName((OfferFit)s.fit), Theme.MonoBold, 16, StatusColor(s), 20, 36, ListW - 260, 22).Shrink();
            bool client = HasClientRating(s);
            Stars(b.Rect, s.stars, ListW - 236, client ? 40 : 38, client ? 14 : 18, client ? 5 : 3);
            Label(b.Rect, Theme.MoneyShort(s.Profit), Theme.MonoBold, 18, s.Profit >= 0 ? Theme.Ok : Theme.Error, ListW - 170, 8, 140, 26, anchor: TextAnchor.UpperRight);
            Label(b.Rect, GameText.Format("projects.row.weeks", s.days, s.deadline), Theme.Mono, 16, Theme.TextMuted, ListW - 170, 36, 140, 22, anchor: TextAnchor.UpperRight);
        }

        /// <summary>Projeto avaliado pelo cliente (ADR-0106); os antigos guardam estrelas de 0 a 3 pela pontuação.</summary>
        static bool HasClientRating(ContractSettlement s) => s.rating != null && s.rating.stars > 0;

        static Color StatusColor(ContractSettlement s) => !s.completed ? Theme.Error : s.deliveredLate ? Theme.Partial : Theme.Ok;

        static string StatusName(ContractSettlement s) =>
            GameText.Get(!s.completed ? "projects.status.fine" : s.deliveredLate ? "projects.status.late" : "projects.status.on_time");

        // ---- Ficha -------------------------------------------------------------------------

        void Detail(ContractSettlement s)
        {
            Label(detail, s.client, Theme.Display, 34, Theme.Text, 0, 0, DetailW, 40).Shrink();
            string duration = GameText.Format("projects.detail.weeks", s.days, s.deadline);
            Label(detail, (s.projectName + " · " + OffersPanel.RiskName((OfferFit)s.fit) + " · " + duration).ToUpperInvariant(), Theme.MonoBold, 16, StatusColor(s), 0, 44, DetailW, 22).Shrink();

            Tile(0, GameText.Get(s.Profit < 0 ? "projects.tile.loss" : "projects.tile.profit"), Theme.Money(Mathf.Abs(s.Profit)), s.Profit >= 0 ? Theme.Ok : Theme.Error);
            int reputation = s.reputationAfter - s.reputationBefore;
            Tile(1, GameText.Get("projects.tile.reputation") + " · " + Theme.Thousands(s.reputationBefore) + " → " + Theme.Thousands(s.reputationAfter), (reputation >= 0 ? "+" : "") + Theme.Thousands(reputation), reputation < 0 ? Theme.Error : Theme.Text);
            var stars = Tile(2, GameText.Get("projects.tile.stars"), "", Theme.Text);
            const float tileW = (DetailW - 28) / 3;
            if (HasClientRating(s))
            {
                // ADR-0106: a nota do cliente, de 1 a 5 estrelas.
                Stars(stars, s.stars, 14, 38, 22, 5);
                Label(stars, GameText.Format("projects.stars.client", s.stars), Theme.MonoBold, 16, Theme.Text, 150, 42, tileW - 158, 24).Shrink();
            }
            else
            {
                Stars(stars, s.stars, 14, 36, 30);
                Label(stars, GameText.Format("projects.stars.points", Theme.Thousands(s.score)), Theme.MonoBold, 16, Theme.Text, 124, 42, tileW - 132, 24).Shrink();
            }

            // ADR-0106, etapa 5: a ficha segue a entrega ao cliente, em três colunas, e embaixo o ritmo e as decisões.
            ClientColumn(Column(0, HasClientRating(s) ? "entrega.section.client" : "projects.caption.story"), s);
            Money(Column(1, "entrega.section.receipt"), s);
            Retro(Column(2, "entrega.section.retro"), s);
            Progress(s, BlockTop + BlockHeight + 18);
            Decisions(s, BlockTop + BlockHeight + 120);
        }

        const float BlockTop = 180, BlockHeight = 330, BlockGap = 16;
        static float BlockW => (DetailW - 2 * BlockGap) / 3;

        RectTransform Column(int i, string titleKey)
        {
            var box = Ui.Box("Block" + i, detail, Theme.PanelRaised).rectTransform;
            box.Place(new Vector2(0, 1), new Vector2(i * (BlockW + BlockGap), -BlockTop), new Vector2(BlockW, BlockHeight));
            Label(box, GameText.Get(titleKey), Theme.MonoBold, 15, Theme.Safety, 14, 10, BlockW - 28, 20);
            return box;
        }

        /// <summary>Estrelas de verdade (o mesmo desenho da tela de resultado), cheias até <paramref name="count"/>.</summary>
        static void Stars(RectTransform parent, int count, float x, float y, float size, int max = 3)
        {
            for (int i = 0; i < max; i++)
            {
                var star = Ui.Rect("Star" + i, parent).gameObject.AddComponent<Image>();
                star.sprite = i < count ? Sprites.Star : Sprites.StarOutline;
                star.color = i < count ? Theme.Safety : Theme.Rule;
                star.raycastTarget = false;
                star.rectTransform.Place(new Vector2(0, 1), new Vector2(x + i * (size + 4), -y), new Vector2(size, size));
            }
        }

        /// <summary>
        /// A progressão do contrato (beta.76): cartões prontos no fim de cada semana, com o plano e o prazo marcados.
        /// Mostra onde o projeto acelerou, parou ou passou do plano.
        /// </summary>
        void Progress(ContractSettlement s, float y)
        {
            Caption(GameText.Get("projects.caption.progress"), 0, y);
            var weeks = s.doneByWeek;
            var area = Ui.Box("Progress", detail, Theme.PanelRaised).rectTransform;
            const float h = 40;
            area.Place(new Vector2(0, 1), new Vector2(0, -(y + 26)), new Vector2(DetailW, h));
            if (weeks == null || weeks.Count == 0)
            {
                Label(area, GameText.Get("projects.progress.none"), Theme.Body, 15, Theme.TextMuted, 12, 24, DetailW - 24, 22);
                return;
            }
            int span = Mathf.Max(weeks.Count, Mathf.Max(s.deadline, s.plannedWeeks));
            float slot = (DetailW - 16) / Mathf.Max(1, span);
            int total = Mathf.Max(1, s.total);
            for (int i = 0; i < weeks.Count; i++)
            {
                float bar = Mathf.Max(2, (h - 12) * Mathf.Clamp01(weeks[i] / (float)total));
                bool late = s.plannedWeeks > 0 && i >= s.plannedWeeks;
                Ui.Box("Week" + i, area, late ? Theme.Partial : Theme.Steel).rectTransform
                    .Place(new Vector2(0, 0), new Vector2(8 + i * slot + 1, 6), new Vector2(Mathf.Max(2, slot - 2), bar));
            }
            if (s.plannedWeeks > 0) Marker(area, "Plan", 8 + s.plannedWeeks * slot, Theme.Ok);
            if (s.deadline > 0) Marker(area, "Deadline", 8 + s.deadline * slot, Theme.Error);
            Label(detail, GameText.Format("projects.progress.legend", s.plannedWeeks, s.deadline, s.days), Theme.Body, 14, Theme.TextMuted, 0, y + 26 + h + 2, DetailW, 18).Shrink();
        }

        static void Marker(RectTransform area, string name, float x, Color color) =>
            Ui.Box(name, area, color).rectTransform.Place(new Vector2(0, 0), new Vector2(x - 1, 0), new Vector2(3, 40));

        RectTransform Tile(int i, string caption, string value, Color color)
        {
            const float gap = 14;
            const float w = (DetailW - 2 * gap) / 3;
            var t = Ui.Box("Tile" + i, detail, Theme.PanelRaised).rectTransform;
            t.Place(new Vector2(0, 1), new Vector2(i * (w + gap), -78), new Vector2(w, 86));
            Label(t, caption, Theme.MonoBold, 16, Theme.TextMuted, 14, 10, w - 24, 22);
            if (value.Length > 0) Label(t, value, Theme.Display, 30, color, 14, 34, w - 24, 40).Shrink();
            return t;
        }

        /// <summary>O que o cliente disse por critério; projetos antigos, sem nota do cliente, mostram o que aconteceu no quadro.</summary>
        static void ClientColumn(RectTransform box, ContractSettlement s)
        {
            var comments = ContractDelivery.Comments(s);
            if (comments.Count == 0)
            {
                Story(box, s);
                return;
            }
            // A frase geral do cliente fica na tela de entrega; aqui cabem os quatro critérios.
            float y = 36;
            foreach (var c in comments)
            {
                var color = c.Score >= 4 ? Theme.Ok : c.Score == 3 ? Theme.Partial : Theme.Error;
                Label(box, c.Axis, Theme.BodyBold, 15, Theme.Text, 14, y, BlockW - 80, 20);
                Label(box, GameText.Format("entrega.score", c.Score), Theme.MonoBold, 15, color, BlockW - 64, y, 50, 20, anchor: TextAnchor.UpperRight);
                Label(box, c.Text, Theme.Body, 15, Theme.TextMuted, 14, y + 20, BlockW - 28, 40, wrap: true);
                y += 62;
            }
        }

        /// <summary>A retrospectiva da entrega: o que funcionou, o que melhorar e os erros de jogada no quadro.</summary>
        static void Retro(RectTransform box, ContractSettlement s)
        {
            var retro = ContractDelivery.Retro(s);
            float y = 34;
            void Line(string text, Color color, float height)
            {
                Label(box, text, Theme.Body, 15, color, 14, y, BlockW - 28, height, wrap: true);
                y += height + 4;
            }
            Label(box, GameText.Get("entrega.retro.went"), Theme.MonoBold, 15, Theme.TextMuted, 14, y, BlockW - 28, 18);
            y += 20;
            for (int i = 0; i < Mathf.Min(2, retro.Went.Count); i++) Line(retro.Went[i], Theme.Ok, 40);
            Label(box, GameText.Get("entrega.retro.improve"), Theme.MonoBold, 15, Theme.TextMuted, 14, y + 4, BlockW - 28, 18);
            y += 24;
            if (retro.Improve.Count == 0) Line(GameText.Get("entrega.retro.nothing"), Theme.Text, 40);
            else Line(retro.Improve[0], Theme.Text, 104);
            Line(retro.BoardErrors > 0 ? GameText.Plural("entrega.retro.board_errors", retro.BoardErrors) : GameText.Get("entrega.retro.no_board_errors"),
                retro.BoardErrors > 0 ? Theme.Partial : Theme.TextMuted, Mathf.Max(20, BlockHeight - y - 10));
        }

        /// <summary>O dinheiro do contrato, linha a linha, como na entrega.</summary>
        static void Money(RectTransform box, ContractSettlement s)
        {
            var rows = new List<(string, int, bool)>
            {
                (GameText.Get("resultado.project.earned"), s.earned, false),
                (GameText.Get("resultado.project.bonus"), s.performanceBonus, false),
                (GameText.Get("projects.money.fine"), -s.fine, false),
                (GameText.Get("projects.money.cost"), -s.cost, false),
                (GameText.Get("projects.money.profit"), s.Profit, true)
            };
            float row = 40;
            float amountW = 116;
            foreach (var (label, value, total) in rows)
            {
                if (value == 0 && !total) continue;
                if (total)
                {
                    Ui.Box("Rule", box, Theme.Rule).rectTransform.Place(new Vector2(0, 1), new Vector2(14, -(row + 2)), new Vector2(BlockW - 28, 1));
                    row += 8;
                }
                // O total ocupa a largura toda e o valor vai para a linha de baixo, em destaque.
                Label(box, label, total ? Theme.MonoBold : Theme.Body, 15, total ? Theme.Text : Theme.TextMuted, 14, row, total ? BlockW - 28 : BlockW - 28 - amountW, 40, wrap: true).Shrink();
                Label(box, (value > 0 ? "+" : "") + Theme.Money(value), Theme.MonoBold, total ? 22 : 16, value < 0 ? Theme.Error : total ? Theme.Ok : Theme.Text,
                    total ? 14 : BlockW - 14 - amountW, total ? row + 22 : row, total ? BlockW - 28 : amountW, total ? 30 : 22, anchor: TextAnchor.UpperRight).Shrink();
                row += total ? 56 : 40;
            }
            if (s.milestonePaid > 0)
                Label(box, GameText.Format("projects.money.phase_included", Theme.Money(s.milestonePaid)), Theme.Body, 14, Theme.TextMuted, 14, row + 4, BlockW - 28, 36, wrap: true).Shrink();
        }

        /// <summary>O que aconteceu no quadro: entregas, retrabalho, imprevistos, ritmo, ferramentas e o gargalo.</summary>
        static void Story(RectTransform box, ContractSettlement s)
        {
            var lines = new List<string>
            {
                GameText.Format("projects.story.cards", s.delivered, s.total),
                GameText.Plural("projects.story.bugs", s.bugs) + " · " + GameText.Plural("projects.story.reviews", s.clientReviews),
                GameText.Plural("projects.story.delays", s.delays) + (s.setbacks > 0 ? " · " + GameText.Plural("projects.story.setbacks", s.setbacks) : ""),
                GameText.Format("projects.story.organized", s.organizedWeeks, s.days)
            };
            int prevented = s.bugsPrevented + s.reviewsPrevented + s.delaysPrevented;
            if (prevented > 0) lines.Add(GameText.Format("projects.story.tools", s.bugsPrevented, s.reviewsPrevented, s.delaysPrevented));
            lines.Add(string.IsNullOrEmpty(s.bottleneck) ? GameText.Get("projects.story.no_bottleneck")
                : GameText.Format("projects.story.bottleneck", s.bottleneck, Tenths(s.bottleneckTenths)));
            var t = Label(box, string.Join("\n", lines), Theme.Body, 15, Theme.Text, 14, 34, BlockW - 28, BlockHeight - 44, wrap: true).Shrink();
            t.lineSpacing = 1.05f;
        }

        /// <summary>As decisões dos eventos, numa faixa larga: até duas linhas e quantas mais houve.</summary>
        void Decisions(ContractSettlement s, float y)
        {
            var box = Ui.Box("Decisions", detail, Theme.PanelRaised).rectTransform;
            box.Place(new Vector2(0, 1), new Vector2(0, -y), new Vector2(DetailW, 76));
            Ui.Box("Mark", box, Theme.Safety).rectTransform.VBand(true, 0, 6);
            Label(box, GameText.Get("projects.caption.decisions"), Theme.MonoBold, 15, Theme.Safety, 22, 6, DetailW - 40, 18);
            if (s.events == null || s.events.Count == 0)
            {
                Label(box, GameText.Get("projects.decisions.none"), Theme.Body, 15, Theme.TextMuted, 22, 28, DetailW - 44, 22);
                return;
            }
            int shown = Mathf.Min(2, s.events.Count);
            for (int i = 0; i < shown; i++)
            {
                var e = s.events[i];
                var color = e.outcome < 0 ? Theme.Text : Theme.OutcomeColor((OutcomeKind)e.outcome);
                Label(box, GameText.Format("projects.decisions.line", e.week, e.text), Theme.Body, 15, color, 22, 28 + i * 24, DetailW - 160, 22).Shrink();
            }
            if (s.events.Count > shown)
                Label(box, GameText.Format("projects.decisions.more", s.events.Count - shown), Theme.Mono, 15, Theme.TextMuted, DetailW - 130, 28, 110, 22, anchor: TextAnchor.UpperRight);
        }

        static string Tenths(int tenths) => (tenths / 10f).ToString("0.0", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));

        void Caption(string text, float x, float y) => Label(detail, text, Theme.MonoBold, 16, Theme.Safety, x, y, ColW, 22);

        static Text Label(RectTransform parent, string text, Font font, int size, Color color, float x, float y, float w, float h,
            bool wrap = false, TextAnchor anchor = TextAnchor.UpperLeft)
        {
            var t = Ui.Label("Text", parent, text, font, size, color, anchor, wrap: wrap);
            t.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(w, h));
            return t;
        }
    }
}
