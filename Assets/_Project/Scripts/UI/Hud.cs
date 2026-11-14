using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Barra superior (projeto, dia, orçamento, pontuação, dica) e faixa de métricas Kanban (Q5):
    /// concluídos, WIP por coluna, tempo de ciclo médio e vazão.
    /// </summary>
    public class Hud : MonoBehaviour
    {
        public const float TopHeight = 72f, MetricsHeight = 48f;

        GameState state;
        Text day, budget, score, project, streak;
        Text delivered, cycle, throughput, help;
        Text[] wip;
        Column[] wipColumns;
        Ui.UiButton hint;
        int shownScore, shownTier;

        public static Hud Create(Transform parent, System.Action onHint, System.Action onMenu)
        {
            var rt = Ui.Rect("Hud", parent);
            rt.Fill();
            var h = rt.gameObject.AddComponent<Hud>();
            h.Build(rt, onHint, onMenu);
            return h;
        }

        void Build(RectTransform rt, System.Action onHint, System.Action onMenu)
        {
            var top = Ui.Box("TopBar", rt, Theme.Panel);
            top.rectTransform.HBand(true, 0, TopHeight);
            var rule = Ui.Box("Rule", top.transform, Theme.Safety);
            rule.rectTransform.HBand(false, 0, 3);

            var logo = Ui.Label("Logo", top.transform, Texts.Get("game.name"), Theme.Display, 34, Theme.Text);
            logo.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(Theme.Gutter, 0), new Vector2(300, 60));

            float x = 330;
            project = Segment(top.transform, ref x, 270, "PROJETO", "");
            day = Segment(top.transform, ref x, 130, "DIA", "");
            budget = Segment(top.transform, ref x, 200, "ORÇAMENTO", "");
            float scoreX = x;
            score = Segment(top.transform, ref x, 200, "PONTUAÇÃO", "");
            // Ritmo: acertos seguidos, ao lado da pontuação.
            streak = Ui.Label("Streak", top.transform, "", Theme.MonoBold, 16, Theme.TextMuted);
            streak.rectTransform.Place(new Vector2(0, 1), new Vector2(scoreX + 96, -34), new Vector2(112, 24));

            var menu = Ui.Button("Menu", top.transform, "MENU", Ui.ButtonStyle.Ghost, onMenu, 20);
            menu.Rect.Place(new Vector2(1, 0.5f), new Vector2(-Theme.Gutter, 0), new Vector2(110, 44));
            hint = Ui.Button("Hint", top.transform, "DICA · 0", Ui.ButtonStyle.Secondary, onHint, 22);
            hint.Rect.Place(new Vector2(1, 0.5f), new Vector2(-Theme.Gutter - 110 - Theme.Gap, 0), new Vector2(190, 44));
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
            wip[0] = Metric(strip, ref mx, 0.15f);
            wip[1] = Metric(strip, ref mx, 0.14f);
            cycle = Metric(strip, ref mx, 0.24f);
            throughput = Metric(strip, ref mx, 0.14f);
            help = Ui.Label("Help", strip, "ARRASTE · DUPLO CLIQUE PUXA",
                Theme.Mono, 13, Theme.TextMuted, TextAnchor.MiddleRight);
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
            wipColumns = new Column[2];
            int k = 0;
            foreach (var c in s.Board.Columns)
                if (c.HasLimit && k < 2) wipColumns[k++] = c;
            project.text = s.Def.projectName;
            shownScore = s.Score;
            shownTier = s.StreakTier;
            score.text = Theme.Thousands(shownScore);
            Refresh();
        }

        static string M(string caption, string value, string color = "#E9E6DF") =>
            caption + "  <color=" + color + "><b>" + value + "</b></color>";

        public void Refresh()
        {
            if (state == null) return;
            var d = state.Def;
            day.text = Mathf.Min(state.Day, d.totalDays).ToString("00") + "/" + d.totalDays.ToString("00");
            day.color = d.totalDays - state.Day < 4 ? Theme.Safety : Theme.Text;
            budget.text = Theme.Money(state.Budget);
            budget.color = state.Budget < 3000 ? Theme.Error : Theme.Text;
            if (state.Score != shownScore)
            {
                int from = shownScore;
                shownScore = state.Score;
                Tween.Count(score, from, shownScore, 0.4f, v => Theme.Thousands(v));
                Tween.Pop(score.transform, 1.12f, 0.25f);
            }

            delivered.text = M("CONCLUÍDOS", state.Delivered + "/" + state.TotalCards);
            for (int i = 0; i < 2; i++)
            {
                var c = wipColumns[i];
                if (c == null) { wip[i].text = ""; continue; }
                wip[i].text = M("WIP " + c.Def.shortTitle, c.Count + "/" + c.WipLimit, c.IsFull ? "#F2B705" : "#E9E6DF");
            }
            var avg = state.AverageCycleTime;
            string cycleValue = state.Delivered == 0 ? "—" : Theme.Number(avg) + " d";
            string cycleColor = state.Delivered == 0 ? "#E9E6DF" : avg <= d.targetCycleTime ? "#5FA777" : "#D98E2B";
            cycle.text = M("CICLO MÉDIO", cycleValue, cycleColor) + "   meta " + d.targetCycleTime + " d";
            throughput.text = M("VAZÃO", Theme.Number(state.Throughput) + " /dia");
            if (state.HasTeam) help.text = TeamText();
            hint.Label.text = "DICA · " + state.HintsUsed;

            int tier = state.StreakTier;
            streak.text = state.Streak >= 2 ? "RITMO " + state.Streak : "";
            streak.color = tier > 0 ? Theme.Safety : Theme.TextMuted;
            if (tier > shownTier) Tween.Pop(streak.transform, 1.3f, 0.3f);
            shownTier = tier;
        }

        /// <summary>Com equipe, a ponta da faixa mostra moral (ADR-0034) e o custo do próximo dia (ADR-0035).</summary>
        string TeamText()
        {
            int morale = state.Team.Morale;
            string color = morale < TeamState.LowMoraleBelow ? "#E0533D" : morale > TeamState.HighMoraleAbove ? "#5FA777" : "#E9E6DF";
            return M("MORAL", morale.ToString(), color) + "    " + M("CUSTO/DIA", Theme.Money(state.DailyCost));
        }

        public void PulseDay() => Tween.Pop(day.transform, 1.15f, 0.3f);
    }
}
