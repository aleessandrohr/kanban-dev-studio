using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Barra superior (empresa, projeto, dia, orçamento, pontuação, dica e volta) e faixa de métricas (ADR-0063):
    /// concluídos, WIP por coluna e ritmo; com equipe, a ponta mostra moral e rendimento médios e o custo do dia.
    /// </summary>
    public class Hud : MonoBehaviour
    {
        public const float TopHeight = 72f, MetricsHeight = 48f;
        public const float MilestoneHeight = 38f;
        const float BackWidth = 290f;

        GameState state;
        Text day, budget, score, project, logo;
        Text delivered, streak, help;
        Text[] wip;
        Column[] wipColumns;
        Ui.UiButton hint, back, milestone, flowButton;
        WeeklyFlowOverlay weeklyFlow;
        bool milestoneHighlighted;
        int shownScore, shownTier;
        GameObject[] scoreParts;

        /// <param name="title">Nome no canto: a empresa na Campanha, o jogo fora dela.</param>
        /// <param name="backLabel">Rótulo do botão de volta (ao escritório ou ao menu).</param>
        public static Hud Create(Transform parent, System.Action onHint, System.Action onBack, string title, string backLabel)
        {
            var rt = Ui.Rect("Hud", parent);
            rt.Fill();
            var h = rt.gameObject.AddComponent<Hud>();
            h.Build(rt, onHint, onBack, title, backLabel);
            return h;
        }

        void Build(RectTransform rt, System.Action onHint, System.Action onBack, string title, string backLabel)
        {
            var top = Ui.Box("TopBar", rt, Theme.Panel);
            top.rectTransform.HBand(true, 0, TopHeight);
            var rule = Ui.Box("Rule", top.transform, Theme.Safety);
            rule.rectTransform.HBand(false, 0, 3);

            logo = Ui.Label("Logo", top.transform, title, Theme.Display, 34, Theme.Text, TextAnchor.MiddleLeft, wrap: true);
            logo.resizeTextForBestFit = true;
            logo.resizeTextMinSize = 18;
            logo.resizeTextMaxSize = 34;
            logo.verticalOverflow = VerticalWrapMode.Truncate;
            logo.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(Theme.Gutter, 0), new Vector2(290, 60));

            float x = 330;
            project = Segment(top.transform, ref x, 270, GameText.Get("quadro.hud.projeto"), "");
            day = Segment(top.transform, ref x, 130, GameText.Get("quadro.hud.dia"), "");
            day.horizontalOverflow = HorizontalWrapMode.Wrap;
            day.verticalOverflow = VerticalWrapMode.Truncate;
            project.horizontalOverflow = HorizontalWrapMode.Wrap;
            project.verticalOverflow = VerticalWrapMode.Truncate;
            budget = Segment(top.transform, ref x, 200, GameText.Get("quadro.hud.orcamento"), "");
            score = Segment(top.transform, ref x, 200, GameText.Get("quadro.hud.pontuacao"), "");
            // Campanha (ADR-0106, etapa 4): a pontuação fica só por dentro; o separador, a legenda e o valor somem juntos.
            scoreParts = new GameObject[3];
            for (int i = 0; i < 3; i++) scoreParts[i] = top.transform.GetChild(top.transform.childCount - 3 + i).gameObject;

            back = Ui.Button("Menu", top.transform, backLabel, Ui.ButtonStyle.Ghost, onBack, 20);
            back.Rect.Place(new Vector2(1, 0.5f), new Vector2(-Theme.Gutter, 0), new Vector2(BackWidth, 44));
            hint = Ui.Button("Hint", top.transform, GameText.Get("quadro.hud.dica_0"), Ui.ButtonStyle.Secondary, onHint, 22);
            hint.Rect.Place(new Vector2(1, 0.5f), new Vector2(-Theme.Gutter - BackWidth - Theme.Gap, 0), new Vector2(190, 44));
            flowButton = Ui.Button("FlowMetrics", top.transform, GameText.Get("quadro.availability.flow_button"),
                Ui.ButtonStyle.Ghost, () => weeklyFlow.Open(state), 20);
            flowButton.Rect.Place(new Vector2(1, 0.5f), new Vector2(-Theme.Gutter - BackWidth - 190 - 2 * Theme.Gap, 0), new Vector2(128, 44));
            flowButton.Rect.gameObject.SetActive(false);
            weeklyFlow = WeeklyFlowOverlay.Create(rt.parent);

            var mark = Ui.Box("HintMark", hint.Background.transform, Theme.Safety);
            mark.rectTransform.VBand(true, 0, 4);

            var stripBg = Ui.Box("MetricsBg", rt, Theme.Floor);
            stripBg.rectTransform.HBand(true, TopHeight, MetricsHeight);
            var strip = Ui.Rect("Metrics", rt);
            strip.HBand(true, TopHeight, MetricsHeight, Theme.Gutter, Theme.Gutter);
            // Larguras proporcionais: a faixa acompanha a janela sem as métricas se encostarem.
            float mx = 0;
            delivered = Metric(strip, ref mx, 0.13f);
            wip = new Text[2];
            wip[0] = Metric(strip, ref mx, 0.16f);
            wip[1] = Metric(strip, ref mx, 0.15f);
            // Ritmo: acertos seguidos (bônus a partir de 3).
            streak = Metric(strip, ref mx, 0.14f);
            help = Ui.Label("Help", strip, GameText.Get("quadro.hud.arraste_duplo_clique_puxa"),
                Theme.Mono, 15, Theme.TextMuted, TextAnchor.MiddleRight);
            help.rectTransform.Anchor(0, 0, 1, 1);
            var under = Ui.Box("Under", strip, Theme.Rule);
            under.rectTransform.HBand(false, 0, 1);
        }

        static Text Segment(Transform parent, ref float x, float width, string caption, string value)
        {
            var sep = Ui.Box("Sep", parent, Theme.Rule);
            sep.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(x - 16, 0), new Vector2(1, 40));
            var cap = Ui.Label(caption, parent, caption, Theme.Mono, 14, Theme.TextMuted);
            cap.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -12), new Vector2(width, 16));
            var val = Ui.Label(caption + "Value", parent, value, Theme.MonoBold, 24, Theme.Text);
            val.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -28), new Vector2(width, 32));
            x += width + 16;
            return val;
        }

        static Text Metric(RectTransform parent, ref float x, float fraction)
        {
            var t = Ui.Label("Metric", parent, "", Theme.Mono, 17, Theme.TextMuted);
            t.rectTransform.Anchor(x, 0, x + fraction, 1);
            x += fraction;
            return t;
        }

        public void Bind(GameState s)
        {
            state = s;
            flowButton.Rect.gameObject.SetActive(s.UsesWeeklyAvailability);
            wipColumns = new Column[2];
            int k = 0;
            foreach (var c in s.Board.Columns)
                if (c.HasLimit && k < 2) wipColumns[k++] = c;
            project.text = s.Def.projectName;
            shownScore = s.Score;
            shownTier = s.StreakTier;
            foreach (var part in scoreParts) part.SetActive(!s.Def.tradeOffEvents);
            score.text = Theme.Thousands(shownScore);
            Refresh();
        }

        static string M(string caption, string value, string color = "#E9E6DF") =>
            caption + ("  " + "<color=") + color + "><b>" + value + "</b></color>";

        public void Refresh()
        {
            if (state == null) return;
            var d = state.Def;
            day.transform.parent.GetChild(day.transform.GetSiblingIndex() - 1).GetComponent<Text>().text = GameText.Get(state.ExtensionWeeks > 0 ? "quadro.deadline.extended" : state.IsWeekly ? "quadro.week.label" : "quadro.hud.dia");
            int currentWeek = Mathf.Min(state.Day, state.FinalDeadline);
            day.text = d.weekly ? (state.IsFinalWeekDelivery ? GameText.Get("quadro.week.final_label")
                : GameText.Format("quadro.week.count", currentWeek, state.FinalDeadline))
                : currentWeek.ToString("00") + "/" + state.ContractDeadline.ToString("00");
            day.resizeTextForBestFit = true;
            day.resizeTextMinSize = Ui.MinFont - 3;
            day.resizeTextMaxSize = 24;
            project.text = state.ContractPhaseName;
            project.resizeTextForBestFit = true;
            project.resizeTextMinSize = 15;
            project.resizeTextMaxSize = 24;
            day.color = state.FinalDeadline - state.Day < 4 ? Theme.Safety : Theme.Text;
            budget.text = Theme.Money(state.Budget);
            budget.color = state.Budget < 3000 ? Theme.Error : Theme.Text;
            if (state.Score != shownScore)
            {
                int from = shownScore;
                shownScore = state.Score;
                Tween.Count(score, from, shownScore, 0.4f, v => Theme.Thousands(v));
                Tween.Pop(score.transform, 1.12f, 0.25f);
            }

            var contract = state.Def.sequentialDelivery ? state.ContractProgress() : default;
            delivered.text = M(GameText.Get(state.Def.sequentialDelivery ? "quadro.phase.delivered" : "quadro.hud.concluidos"),
                state.Def.sequentialDelivery ? contract.PhaseAccepted + "/" + contract.PhaseTotal : state.Delivered + "/" + state.TotalCards);
            for (int i = 0; i < 2; i++)
            {
                var c = wipColumns[i];
                if (c == null) { wip[i].text = ""; continue; }
                wip[i].text = M((GameText.Get("quadro.hud.wip") + " ") + c.Def.shortTitle, c.Count + "/" + c.WipLimit, c.IsFull ? "#F2B705" : "#E9E6DF");
            }
            if (state.HasTeam) help.text = TeamText();
            hint.Label.text = (GameText.Get("quadro.hud.dica") + " ") + state.HintsUsed;

            int tier = state.StreakTier;
            streak.text = state.Def.sequentialDelivery ? M(GameText.Get("quadro.phase.caption"), state.ContractPhaseIndex + "/2")
                + "  " + M(GameText.Get("quadro.phase.project_progress"), contract.ProjectAccepted + "/" + state.ContractCardCount)
                : state.HasMilestones && !state.Def.progressiveContracts ? MilestoneText() : M(GameText.Get("quadro.hud.ritmo"), state.Streak.ToString(), tier > 0 ? "#F2B705" : "#E9E6DF");
            if (tier > shownTier) Tween.Pop(streak.transform, 1.3f, 0.3f);
            shownTier = tier;
            if (milestone != null)
            {
                var m = state.Milestones[0];
                var cards = state.CardsOf(m);
                string amount = Theme.Money(m.Closed ? m.Paid : MilestoneRules.PaidOf(m.Def, false));
                milestone.Label.text = m.Closed
                    ? GameText.Format("quadro.week.milestone_received", m.Def.name, amount)
                    : GameText.Format("quadro.week.milestone_button", m.Def.name, cards.FindAll(state.IsAcceptedForContract).Count, cards.Count, amount, m.Def.dueDay);
                milestone.Background.color = milestoneHighlighted ? Theme.PanelRaised : Theme.Panel;
            }
        }

        public void EnableWeeklyMilestone(System.Action<bool> highlight)
        {
            milestone = Ui.Button("Milestone", transform, "", Ui.ButtonStyle.Ghost, () =>
            {
                milestoneHighlighted = !milestoneHighlighted;
                highlight(milestoneHighlighted);
                Refresh();
            }, 17);
            milestone.Rect.HBand(true, TopHeight + MetricsHeight, MilestoneHeight, Theme.Gutter, Theme.Gutter);
            Refresh();
        }

        /// <summary>Com equipe, a ponta da faixa mostra o custo do próximo dia ou semana (ADR-0035); os pontos ficam em cada pessoa (beta.76).</summary>
        string TeamText() => M(state.IsWeekly ? GameText.Get("quadro.week.cost_short") : GameText.Get("quadro.hud.cost_day"), Theme.Money(state.DailyCost));

        /// <summary>Com marcos (ADR-0076), a faixa troca o ritmo pelo próximo marco: quantos cartões da camada já foram entregues e até que dia.</summary>
        string MilestoneText()
        {
            var m = state.NextMilestone;
            if (m == null) return M(GameText.Get("quadro.hud.marcos"), GameText.Get("quadro.hud.todos_pagos"), "#5FA777");

            var cards = state.CardsOf(m);
            int done = cards.FindAll(c => c.IsDelivered).Count;
            bool late = state.Day > m.Def.dueDay;
            return M(GameText.Format("quadro.hud.milestone", m.Def.index), GameText.Format("quadro.hud.milestone_progress", done, cards.Count, m.Def.dueDay.ToString("00")), late ? "#E0533D" : "#F2B705");
        }

        /// <summary>
        /// Botão MAPA na ponta direita da faixa de métricas, quando o projeto tem mapa de dependências (ADR-0076). Fica na
        /// faixa, e não no topo, para caber também em 4:3.
        /// </summary>
        public void EnableMap(System.Action onMap)
        {
            var strip = transform.Find("Metrics");
            if (strip == null || strip.Find("Map") != null) return;

            var map = Ui.Button("Map", strip, GameText.Get("quadro.hud.mapa_do_projeto"), Ui.ButtonStyle.Secondary, onMap, 16);
            map.Rect.Place(new Vector2(1, 0.5f), Vector2.zero, new Vector2(190, 36));
            Ui.Box("Mark", map.Background.transform, Theme.Safety).rectTransform.VBand(true, 0, 4);
            help.rectTransform.offsetMax = new Vector2(-206, help.rectTransform.offsetMax.y);
        }

        /// <summary>Onde o caixa aparece no topo, para as moedas chegarem (ADR-0106, etapa 6).</summary>
        public RectTransform BudgetRect => budget.rectTransform;

        public void PulseDay() => Tween.Pop(day.transform, 1.15f, 0.3f);
    }

    sealed class WeeklyFlowOverlay : Overlay
    {
        Text metrics;
        RectTransform chart;

        public static WeeklyFlowOverlay Create(Transform parent)
        {
            var panel = new GameObject("WeeklyFlow", typeof(RectTransform)).AddComponent<WeeklyFlowOverlay>();
            panel.BuildFrame(parent, new Vector2(860, 580));
            DialogEscape.Bind(panel.transform, panel.Hide);
            panel.Caption(GameText.Get("quadro.availability.flow_title"), 34);
            panel.metrics = Ui.Label("Metrics", panel.Panel, "", Theme.Body, 22, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            panel.metrics.rectTransform.HBand(true, 78, 105, 56, 56);
            var close = Ui.Button("CloseFlow", panel.Panel, GameText.Get("escritorio.offers_panel.fechar"), Ui.ButtonStyle.Secondary, panel.Hide, 22);
            close.Rect.Place(new Vector2(1, 0), new Vector2(-56, 30), new Vector2(140, 50));
            panel.Hide();
            return panel;
        }

        public void Open(GameState state)
        {
            int active = 0, oldest = 0;
            var columns = new System.Collections.Generic.List<string>();
            foreach (var column in state.Board.Columns) columns.Add(column.Def.shortTitle);
            foreach (var card in state.Board.AllCards)
            {
                if (card.StartDay < 0 || card.IsDelivered) continue;
                active++;
                oldest = Mathf.Max(oldest, state.Day - card.StartDay);
            }
            string donePerWeek = state.DaysPlayed > 0
                ? Theme.Number(state.Board.DeliveredCount / (double)state.DaysPlayed) : "—";
            string cycle = state.Board.DeliveredCount > 0 ? Theme.Number(state.Board.AverageCycleTime) : "—";
            metrics.text = GameText.Format("quadro.availability.flow_metrics", active, donePerWeek, oldest, cycle);
            if (chart != null) Destroy(chart.gameObject);
            if (state.Def.flowDiagram)
                chart = FlowChart.Build(Panel, state.Flow, columns, new Vector2(56, -210), new Vector2(748, 265));
            else
            {
                var advice = Ui.Label("FlowAdvice", Panel, GameText.Get("quadro.availability.flow_advice"), Theme.Body, 22,
                    Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
                chart = advice.rectTransform.HBand(true, 216, 130, 56, 56);
            }
            Show();
        }
    }
}
