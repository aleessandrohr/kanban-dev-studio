using System;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    /// <summary>Visão geral com caixa, custos, entregas e planejamento em uma janela.</summary>
    public class OverviewDetailPanel : OfficeModal
    {
        const int ChartBars = 10;
        const float SectionGap = 16, FinanceHeight = 352, DeliveryHeight = 344;
        RectTransform content;

        OverviewDetailPanel(Company company, Action onChanged) : base(company, onChanged) { }

        public static OverviewDetailPanel Create(RectTransform root, Company company, Action onChanged)
        {
            var panel = new OverviewDetailPanel(company, onChanged);
            panel.BuildHubFrame(root, "OverviewDetail", GameText.Get("office.overview"));
            panel.content = Ui.Rect("Content", panel.Body).Fill();
            return panel;
        }

        protected override void Refresh()
        {
            Clear(content);
            int cash = Company.OperatingCash, weekly = Company.WeeklyOperatingCost;
            BuildCash(Section("Cash", "overview.title.cash", 0, FinanceHeight, true), cash, weekly);
            BuildCost(Section("Cost", "overview.title.cost", 0, FinanceHeight, false), weekly);
            float secondTop = FinanceHeight + SectionGap;
            BuildDeliveries(Section("Deliveries", "overview.title.deliveries", secondTop, DeliveryHeight, true));
            BuildPlanning(Section("Planning", "overview.title.planning", secondTop, DeliveryHeight, false));
        }

        RectTransform Section(string name, string heading, float top, float height, bool left)
        {
            var box = Ui.Box(name, content, Theme.PanelRaised).rectTransform.HBand(true, top, height,
                left ? 0 : SectionGap / 2, left ? SectionGap / 2 : 0, left ? 0 : 0.5f, left ? 0.5f : 1);
            Ui.Label("Heading", box, GameText.Get(heading), Theme.Display, 28, Theme.Safety)
                .Shrink().rectTransform.HBand(true, 12, 32, 24, 24);
            return box;
        }

        void BuildCash(RectTransform box, int cash, int weekly)
        {
            int runway = weekly > 0 ? Mathf.Max(0, cash) / weekly : 999;
            Stats(box, 44, 60,
                (GameText.Get("finance.current_cash"), Theme.Money(cash), cash < 0 ? Theme.Error : Theme.Text),
                (GameText.Get("office.tile.runway"), runway >= 999 ? "-" : GameText.Format("finance.weeks", runway), RunwayColor(runway)));
            var values = new List<int>();
            foreach (var settlement in Company.Data.history) values.Add(settlement.cashAfter);
            Chart(box, GameText.Get("finance.caption.cash"), values, Theme.MoneyShort, 110, 102);
            if (Company.Last != null)
                Note(box, GameText.Get("finance.last_profit") + " · " + Signed(Company.Last.Profit, Theme.Money), 326, 22);
        }

        void BuildPlanning(RectTransform box)
        {
            Note(box, GameText.Get("overview.value_position") + " · " +
                GameText.Format("finance.position", Company.ValuePosition, Company.Ranking.Count), 46, 26);
            Planning(box);
        }

        /// <summary>Projeção de caixa e margem das propostas do mural no plano e no prazo limite.</summary>
        void Planning(RectTransform box)
        {
            var projection = CashPlanning.Projection(Company, 4);
            Note(box, GameText.Format("finance.projection", Theme.Money(CashPlanning.AverageProfit(Company.Data)), Theme.Money(projection[projection.Count - 1])), 76, 56);
            var header = Ui.Rect("OfferHeader", box).HBand(true, 138, 24, 24, 24);
            Ui.Label("ClientCaption", header, GameText.Get("finance.budget.client"), Theme.MonoBold, 15, Theme.TextMuted)
                .Shrink().rectTransform.HBand(true, 0, 24, 12, 6, 0, 0.48f);
            Ui.Label("PlanCaption", header, GameText.Get("finance.budget.margin"), Theme.MonoBold, 15, Theme.TextMuted, TextAnchor.MiddleRight)
                .Shrink().rectTransform.HBand(true, 0, 24, 6, 6, 0.48f, 0.74f);
            Ui.Label("DeadlineCaption", header, GameText.Get("finance.budget.deadline"), Theme.MonoBold, 15, Theme.TextMuted, TextAnchor.MiddleRight)
                .Shrink().rectTransform.HBand(true, 0, 24, 6, 12, 0.74f, 1);
            float y = 164;
            foreach (var offer in Company.Offers)
            {
                var budget = CashPlanning.BudgetOf(Company, offer);
                string duration = budget.Days == budget.DeadlineDays
                    ? GameText.Format("finance.weeks", budget.Days)
                    : GameText.Format("finance.weeks_range", budget.Days, budget.DeadlineDays);
                var row = Ui.Box("OfferBudget", box, Theme.Panel).rectTransform.HBand(true, y, 32, 24, 24);
                Ui.Label("Client", row, offer.client + " · " + duration, Theme.Body, 16, Theme.Text)
                    .Shrink().rectTransform.HBand(true, 1, 30, 12, 6, 0, 0.48f);
                Ui.Label("Margin", row, Signed(budget.Margin, Theme.Money), Theme.MonoBold, 17, DeltaColor(budget.Margin), TextAnchor.MiddleRight)
                    .Shrink().rectTransform.HBand(true, 1, 30, 6, 6, 0.48f, 0.74f);
                Ui.Label("DeadlineMargin", row, Signed(budget.DeadlineMargin, Theme.Money), Theme.MonoBold, 17, DeltaColor(budget.DeadlineMargin), TextAnchor.MiddleRight)
                    .Shrink().rectTransform.HBand(true, 1, 30, 6, 12, 0.74f, 1);
                y += 36;
            }
            Note(box, GameText.Get("escritorio.finance_panel.a_folha_conta_salarios_e"), y + 6, 58);
        }

        // ---- Custo semanal ----------------------------------------------------------------

        void BuildCost(RectTransform box, int weekly)
        {
            int payroll = Company.Payroll;
            Stats(box, 44, 60,
                (GameText.Get("overview.cost.total"), Theme.Money(weekly), Theme.Text),
                (GameText.Get("overview.cost.salaries"), Theme.Money(payroll), Theme.Text),
                (GameText.Get("overview.cost.services"), Theme.Money(weekly - payroll), Theme.Text));
            Caption(box, GameText.Get("overview.cost.team"), 104);
            float y = 130;
            foreach (var person in Company.Data.team)
            {
                var row = Ui.Box("Person", box, Theme.Panel).rectTransform.HBand(true, y, 24, 24, 24);
                Ui.Label("Name", row, person.name + " · " + PeopleUi.Level(person.seniority) + " · " + PeopleUi.Area(person.skill), Theme.Body, 17, Theme.Text)
                    .Shrink().rectTransform.HBand(true, 0, 24, 12, 8, 0, 0.7f);
                Ui.Label("Salary", row, Theme.Money(Economy.WeeklySalary(person, Company.Settings.salaryPercent)), Theme.MonoBold, 17, Theme.Text, TextAnchor.MiddleRight)
                    .Shrink().rectTransform.HBand(true, 0, 24, 8, 12, 0.7f, 1);
                y += 27;
            }
        }

        void BuildDeliveries(RectTransform box)
        {
            var d = Company.Data;
            Stats(box, 44, 58,
                (GameText.Get("overview.deliveries.completed"), d.completed.ToString(), Theme.Text),
                (GameText.Get("overview.deliveries.on_time"), d.onTimeDeliveries.ToString(), Theme.Ok),
                (GameText.Get("overview.deliveries.failed"), d.failed.ToString(), d.failed > 0 ? Theme.Partial : Theme.Text),
                (GameText.Get("office.ranking.reputation"), Theme.Thousands(Company.ReputationPoints), Theme.Text));
            Note(box, GameText.Format("overview.deliveries.position", Company.Position, Company.Ranking.Count), 104, 22);
            Note(box, GameText.Format("overview.deliveries.stars", d.fiveStarDeliveries), 128, 22);

            var values = new List<int>();
            foreach (var settlement in d.history) values.Add(settlement.reputationAfter);
            Chart(box, GameText.Get("overview.deliveries.reputation_chart"), values, Theme.Thousands, 154, 76);
        }

        // ---- Peças ------------------------------------------------------------------------

        static void Stats(RectTransform parent, float y, float height, params (string caption, string value, Color color)[] cells)
        {
            var box = Ui.Rect("Stats", parent).HBand(true, y, height);
            for (int i = 0; i < cells.Length; i++)
            {
                float left = (float)i / cells.Length, right = (float)(i + 1) / cells.Length;
                Ui.Label("Caption" + i, box, cells[i].caption, Theme.MonoBold, 16, Theme.TextMuted)
                    .Shrink().rectTransform.HBand(true, 4, 20, 24, 16, left, right);
                Ui.Label("Value" + i, box, cells[i].value, Theme.Display, 36, cells[i].color)
                    .Shrink(18).rectTransform.HBand(true, 26, height - 28, 24, 16, left, right);
            }
        }

        /// <summary>Barras de uma série por projeto (os últimos <see cref="ChartBars"/>), com o número de cada um.</summary>
        void Chart(RectTransform box, string caption, List<int> values, Func<int, string> format, float y, float plotHeight)
        {
            Caption(box, caption, y);
            if (values.Count == 0)
            {
                Note(box, GameText.Get("finance.history_empty"), y + 34, 56);
                return;
            }
            int start = Mathf.Max(0, values.Count - ChartBars);
            int min = 0, max = 1;
            for (int i = start; i < values.Count; i++)
            {
                min = Mathf.Min(min, values[i]);
                max = Mathf.Max(max, values[i]);
            }
            float span = (float)max - min, zero = plotHeight * max / span;
            var plot = Ui.Rect("Chart", box).HBand(true, y + 32, plotHeight + 80, 24, 24);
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
