using System;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Detalhe dos cards da visão geral (ADR-0106, etapa 5): o card mostra só o número e o clique abre este diálogo.
    /// Substitui a Evolução da empresa: o histórico do caixa e o planejamento do ERP ficam no detalhe do caixa, o da
    /// reputação no detalhe das entregas, e os marcos da empresa têm a lista completa.
    /// </summary>
    public class OverviewDetailPanel : OfficeModal
    {
        public enum Kind { Cash, Cost, Deliveries, Milestones }

        const int ChartBars = 10;
        RectTransform content;
        Kind kind;

        OverviewDetailPanel(Company company, Action onChanged) : base(company, onChanged) { }

        public static OverviewDetailPanel Create(RectTransform root, Company company, Action onChanged)
        {
            var panel = new OverviewDetailPanel(company, onChanged);
            panel.BuildHubFrame(root, "OverviewDetail", GameText.Get("office.overview"));
            panel.content = Ui.Rect("Content", panel.Body);
            panel.content.Fill();
            return panel;
        }

        public void Show(Kind k)
        {
            kind = k;
            Show();
        }

        protected override void Refresh()
        {
            Clear(content);
            Panel.Find("Heading").GetComponent<UnityEngine.UI.Text>().text = GameText.Get("overview.title." + kind.ToString().ToLowerInvariant());
            switch (kind)
            {
                case Kind.Cash: BuildCash(); break;
                case Kind.Cost: BuildCost(); break;
                case Kind.Deliveries: BuildDeliveries(); break;
                default: BuildMilestones(); break;
            }
        }

        // ---- Caixa ------------------------------------------------------------------------

        void BuildCash()
        {
            int cash = Company.OperatingCash, weekly = Company.WeeklyOperatingCost;
            int runway = weekly > 0 ? Mathf.Max(0, cash) / weekly : 999;
            Summary(
                (GameText.Get("finance.current_cash"), Theme.Money(cash), cash < 0 ? Theme.Error : Theme.Text),
                (GameText.Get("office.tile.runway"), runway >= 999 ? "—" : GameText.Format("finance.weeks", runway), RunwayColor(runway)),
                (GameText.Get("overview.value_position"), GameText.Format("finance.position", Company.ValuePosition, Company.Ranking.Count), Theme.Text));

            var history = Company.Data.history;
            var values = new List<int>();
            foreach (var s in history) values.Add(s.cashAfter);
            Chart(Left(), GameText.Get("finance.caption.cash"), values, Theme.MoneyShort);

            var right = Right();
            if (Company.HasCashPlanning) Planning(right);
            else
            {
                Caption(right, GameText.Get("overview.cash.about"), 16);
                Note(right, GameText.Get("overview.cash.note"), 44, 120);
                if (Company.Last != null)
                    Note(right, GameText.Get("finance.last_profit") + ": " + Signed(Company.Last.Profit, Theme.Money), 172, 30);
                Note(right, GameText.Get("overview.cash.erp"), 214, 90);
            }
        }

        /// <summary>O planejamento do ERP que ficava na Evolução: a projeção e a margem de cada proposta do mural.</summary>
        void Planning(RectTransform box)
        {
            Caption(box, GameText.Get("escritorio.finance_panel.projecao_e_orcamento"), 16);
            var projection = CashPlanning.Projection(Company, 4);
            Note(box, GameText.Format("finance.projection", Theme.Money(CashPlanning.AverageProfit(Company.Data)), Theme.Money(projection[projection.Count - 1])), 44, 72);
            Caption(box, GameText.Get("finance.budget.client"), 124);
            Caption(box, GameText.Get("finance.budget.margin"), 124, 0.6f);
            float y = 150;
            foreach (var offer in Company.Offers)
            {
                var budget = CashPlanning.BudgetOf(Company, offer);
                var row = Ui.Box("OfferBudget", box, Theme.Panel).rectTransform.HBand(true, y, 44, 24, 24);
                Ui.Label("Client", row, offer.client + " · " + GameText.Format("finance.weeks", budget.Days), Theme.Body, 17, Theme.Text)
                    .Shrink().rectTransform.HBand(true, 2, 40, 12, 8, 0, 0.6f);
                Ui.Label("Margin", row, Signed(budget.Margin, Theme.Money), Theme.MonoBold, 18, DeltaColor(budget.Margin), TextAnchor.MiddleRight)
                    .Shrink().rectTransform.HBand(true, 2, 40, 8, 12, 0.6f, 1);
                y += 50;
            }
            Note(box, GameText.Get("escritorio.finance_panel.a_folha_conta_salarios_e"), y + 6, 60);
        }

        // ---- Custo semanal ----------------------------------------------------------------

        void BuildCost()
        {
            int payroll = Company.Payroll, weekly = Company.WeeklyOperatingCost;
            Summary(
                (GameText.Get("office.tile.weekly_cost"), Theme.Money(weekly), Theme.Text),
                (GameText.Get("overview.cost.salaries"), Theme.Money(payroll), Theme.Text),
                (GameText.Get("overview.cost.services"), Theme.Money(weekly - payroll), Theme.Text));

            var left = Left();
            Caption(left, GameText.Get("overview.cost.team"), 16);
            float y = 48;
            foreach (var person in Company.Data.team)
            {
                if (y > 470) break;
                var row = Ui.Box("Person", left, Theme.Panel).rectTransform.HBand(true, y, 34, 24, 24);
                Ui.Label("Name", row, person.name + " · " + PeopleUi.Level(person.seniority) + " · " + PeopleUi.Area(person.skill), Theme.Body, 17, Theme.Text)
                    .Shrink().rectTransform.HBand(true, 0, 34, 12, 8, 0, 0.7f);
                Ui.Label("Salary", row, Theme.Money(Economy.WeeklySalary(person, Company.Settings.salaryPercent)), Theme.MonoBold, 17, Theme.Text, TextAnchor.MiddleRight)
                    .Shrink().rectTransform.HBand(true, 0, 34, 8, 12, 0.7f, 1);
                y += 38;
            }

            var right = Right();
            Caption(right, GameText.Get("overview.cost.about"), 16);
            Note(right, GameText.Get("overview.cost.note"), 44, 200);
        }

        // ---- Entregas e reputação ---------------------------------------------------------

        void BuildDeliveries()
        {
            var d = Company.Data;
            Summary(
                (GameText.Get("overview.deliveries.completed"), d.completed.ToString(), Theme.Text),
                (GameText.Get("overview.deliveries.on_time"), d.onTimeDeliveries.ToString(), Theme.Ok),
                (GameText.Get("overview.deliveries.failed"), d.failed.ToString(), d.failed > 0 ? Theme.Partial : Theme.Text));

            var values = new List<int>();
            foreach (var s in d.history) values.Add(s.reputationAfter);
            Chart(Left(), GameText.Get("overview.deliveries.reputation_chart"), values, Theme.Thousands);

            var right = Right();
            Caption(right, GameText.Get("finance.current_reputation"), 16);
            Ui.Label("Reputation", right, Theme.Thousands(Company.ReputationPoints), Theme.Display, 40, Theme.Text)
                .Shrink(24).rectTransform.HBand(true, 42, 48, 24, 24);
            Note(right, GameText.Format("overview.deliveries.position", Company.Position, Company.Ranking.Count), 96, 30);
            Note(right, GameText.Format("overview.deliveries.stars", d.fiveStarDeliveries), 132, 30);
            Note(right, GameText.Get("overview.deliveries.note"), 176, 140);
        }

        // ---- Marcos -----------------------------------------------------------------------

        void BuildMilestones()
        {
            var earned = Company.Data.milestones ?? new List<string>();
            var all = CompanyMilestones.All;
            Ui.Label("Count", content, GameText.Format("overview.milestones.count", earned.Count, all.Length), Theme.MonoBold, 18, Theme.Safety)
                .rectTransform.HBand(true, 0, 28);
            const int columns = 3;
            const float gap = 14, height = 92;
            for (int i = 0; i < all.Length; i++)
            {
                var m = all[i];
                bool on = earned.Contains(m.Id);
                var tile = Ui.Box("Milestone" + i, content, on ? Theme.PanelRaised : Theme.Floor).rectTransform;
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
        public static void Star(RectTransform parent, bool on, float x, float y, float size)
        {
            var star = Ui.Rect("Star", parent).gameObject.AddComponent<UnityEngine.UI.Image>();
            star.sprite = on ? Sprites.Star : Sprites.StarOutline;
            star.color = on ? Theme.Safety : Theme.Rule;
            star.raycastTarget = false;
            star.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(size, size));
        }

        // ---- Peças ------------------------------------------------------------------------

        void Summary(params (string caption, string value, Color color)[] cells)
        {
            var box = Ui.Box("Summary", content, Theme.PanelRaised).rectTransform.HBand(true, 0, 96);
            for (int i = 0; i < cells.Length; i++)
            {
                float left = (float)i / cells.Length, right = (float)(i + 1) / cells.Length;
                Ui.Label("Caption" + i, box, cells[i].caption, Theme.MonoBold, 16, Theme.TextMuted)
                    .rectTransform.HBand(true, 12, 24, 24, 16, left, right);
                Ui.Label("Value" + i, box, cells[i].value, Theme.Display, 36, cells[i].color)
                    .Shrink(22).rectTransform.HBand(true, 38, 48, 24, 16, left, right);
            }
        }

        RectTransform Left() => Ui.Box("Left", content, Theme.PanelRaised).rectTransform.Anchor(0, 0, 0.6f, 1, 0, 0, 8, 112);
        RectTransform Right() => Ui.Box("Right", content, Theme.PanelRaised).rectTransform.Anchor(0.6f, 0, 1, 1, 8, 0, 0, 112);

        /// <summary>Barras de uma série por projeto (os últimos <see cref="ChartBars"/>), com o número de cada um.</summary>
        void Chart(RectTransform box, string caption, List<int> values, Func<int, string> format)
        {
            Caption(box, caption, 16);
            if (values.Count == 0)
            {
                Note(box, GameText.Get("finance.history_empty"), 56, 56);
                return;
            }
            int start = Mathf.Max(0, values.Count - ChartBars);
            int min = 0, max = 1;
            for (int i = start; i < values.Count; i++)
            {
                min = Mathf.Min(min, values[i]);
                max = Mathf.Max(max, values[i]);
            }
            const float plotHeight = 260;
            float span = (float)max - min, zero = plotHeight * max / span;
            var plot = Ui.Rect("Chart", box).HBand(true, 76, plotHeight + 56, 24, 24);
            int count = values.Count - start;
            float fraction = 1f / Mathf.Max(4, count);
            int firstNumber = Mathf.Max(0, Company.Data.Contracts - values.Count) + start + 1;
            for (int i = 0; i < count; i++)
            {
                int value = values[start + i];
                bool last = i == count - 1;
                float bar = Mathf.Max(2, Mathf.Abs((float)value) / span * plotHeight);
                float top = value >= 0 ? zero - bar : zero;
                var column = Ui.Rect("Bar" + i, plot).Anchor(i * fraction, 0, (i + 1) * fraction, 1, 4, 0, 4, 0);
                Ui.Box("Fill", column, value < 0 ? Theme.Error : last ? Theme.Safety : Theme.Steel).rectTransform.HBand(true, top + 24, bar, 10, 10);
                Ui.Label("Value", column, format(value), Theme.MonoBold, 15, Theme.Text, TextAnchor.MiddleCenter)
                    .Shrink().rectTransform.HBand(true, value >= 0 ? top : top + bar + 26, 22, 0, 0);
                Ui.Label("Number", column, "#" + (firstNumber + i), Theme.MonoBold, 15, last ? Theme.Safety : Theme.TextMuted, TextAnchor.MiddleCenter)
                    .rectTransform.HBand(false, 4, 22);
            }
            Ui.Box("Zero", plot, Theme.Rule).rectTransform.HBand(true, zero + 24, 2);
        }

        static void Caption(RectTransform parent, string text, float y, float left = 0) =>
            Ui.Label("Caption", parent, text, Theme.MonoBold, 16, Theme.TextMuted).rectTransform.HBand(true, y, 24, 24, 24, left);

        static void Note(RectTransform parent, string text, float y, float height) =>
            Ui.Label("Note", parent, text, Theme.Body, 18, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                .Shrink().rectTransform.HBand(true, y, height, 24, 24);

        internal static void StyleTab(Ui.UiButton tab, bool selected)
        {
            tab.Label.color = selected ? Theme.Safety : Theme.TextMuted;
            var colors = tab.Button.colors;
            var background = selected ? Theme.Rule : Theme.Panel;
            colors.normalColor = colors.selectedColor = background;
            colors.highlightedColor = Color.Lerp(background, Theme.Text, 0.12f);
            colors.pressedColor = Color.Lerp(background, Theme.Ink, 0.2f);
            tab.Button.colors = colors;
        }

        internal static string Signed(int value, Func<int, string> format) => value > 0 ? "+" + format(value) : format(value);
        static Color DeltaColor(int change) => change > 0 ? Theme.Ok : change < 0 ? Theme.Error : Theme.Text;
        public static Color RunwayColor(int weeks) => weeks < 2 ? Theme.Error : weeks < 5 ? Theme.Partial : Theme.Ok;
    }
}
