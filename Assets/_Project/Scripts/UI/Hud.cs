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
        const float BackWidth = 290f;

        GameState state;
        Text day, budget, score, project, logo;
        Text delivered, streak, help;
        Text[] wip;
        Column[] wipColumns;
        Ui.UiButton hint, back;
        int shownScore, shownTier;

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
            project = Segment(top.transform, ref x, 270, "PROJETO", "");
            day = Segment(top.transform, ref x, 130, "DIA", "");
            budget = Segment(top.transform, ref x, 200, "ORÇAMENTO", "");
            score = Segment(top.transform, ref x, 200, "PONTUAÇÃO", "");

            back = Ui.Button("Menu", top.transform, backLabel, Ui.ButtonStyle.Ghost, onBack, 20);
            back.Rect.Place(new Vector2(1, 0.5f), new Vector2(-Theme.Gutter, 0), new Vector2(BackWidth, 44));
            hint = Ui.Button("Hint", top.transform, "DICA · 0", Ui.ButtonStyle.Secondary, onHint, 22);
            hint.Rect.Place(new Vector2(1, 0.5f), new Vector2(-Theme.Gutter - BackWidth - Theme.Gap, 0), new Vector2(190, 44));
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
            help = Ui.Label("Help", strip, "ARRASTE · DUPLO CLIQUE PUXA",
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
            if (state.HasTeam) help.text = TeamText();
            hint.Label.text = "DICA · " + state.HintsUsed;

            int tier = state.StreakTier;
            streak.text = M("RITMO", state.Streak.ToString(), tier > 0 ? "#F2B705" : "#E9E6DF");
            if (tier > shownTier) Tween.Pop(streak.transform, 1.3f, 0.3f);
            shownTier = tier;
        }

        /// <summary>Com equipe, a ponta da faixa mostra moral e rendimento médios (ADR-0063) e o custo do próximo dia (ADR-0035).</summary>
        string TeamText()
        {
            var team = state.Team;
            int morale = team.Morale;
            string moraleColor = morale < TeamState.LowMoraleBelow ? "#E0533D" : morale > TeamState.HighMoraleAbove ? "#5FA777" : "#E9E6DF";
            int performance = team.PerformancePercent;
            string performanceColor = performance < 60 ? "#E0533D" : performance >= 80 ? "#5FA777" : "#E9E6DF";
            return M("MORAL", morale.ToString(), moraleColor) + "    " + M("RENDIMENTO", performance + "%", performanceColor) + "    " +
                   M("CUSTO/DIA", Theme.Money(state.DailyCost));
        }

        public void PulseDay() => Tween.Pop(day.transform, 1.15f, 0.3f);
    }
}
