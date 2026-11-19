using KanbanFactory.Gameplay;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Diagrama de fluxo cumulativo (CFD) do projeto (ADR-0056): uma barra por dia, empilhando os cartões de cada
    /// coluna, com o Pronto embaixo e o Backlog em cima. Faixa que engorda é trabalho acumulando naquela etapa.
    /// </summary>
    public static class FlowChart
    {
        const float LegendHeight = 26, TitleHeight = 22;

        public static RectTransform Build(RectTransform parent, List<int[]> flow, List<string> columns, Vector2 pos, Vector2 size)
        {
            var root = Ui.Rect("FlowChart", parent);
            root.Place(new Vector2(0, 1), pos, size);
            Ui.Label("Title", root, GameText.Get("quadro.flow_chart.diagrama_de_fluxo_cumulativo_cfd"), Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 0, TitleHeight);

            var plot = Ui.Box("Plot", root, Theme.Floor).rectTransform;
            plot.Anchor(0, 0, 1, 1, 0, LegendHeight + 6, 0, TitleHeight + 4);
            if (flow == null || flow.Count == 0 || columns.Count == 0)
            {
                Ui.Label("Empty", plot, GameText.Get("quadro.flow_chart.sem_dias_jogados"), Theme.Body, 15, Theme.TextMuted, TextAnchor.MiddleCenter).rectTransform.Fill();
                return root;
            }

            int max = 1;
            foreach (var day in flow)
            {
                int total = 0;
                foreach (int n in day) total += n;
                if (total > max) max = total;
            }

            float plotWidth = size.x, plotHeight = size.y - LegendHeight - TitleHeight - 10;
            float barWidth = plotWidth / flow.Count;
            for (int d = 0; d < flow.Count; d++)
            {
                float y = 0;
                // De baixo para cima: da última coluna (Pronto) até a primeira (Backlog).
                for (int c = flow[d].Length - 1; c >= 0; c--)
                {
                    float h = plotHeight * flow[d][c] / max;
                    if (h <= 0) continue;

                    var seg = Ui.Box("D" + d + "C" + c, plot, ColorOf(c, flow[d].Length)).rectTransform;
                    seg.Place(Vector2.zero, new Vector2(d * barWidth, y), new Vector2(Mathf.Max(1, barWidth - 1), h));
                    y += h;
                }
            }

            Legend(root, columns);
            return root;
        }

        static void Legend(RectTransform root, List<string> columns)
        {
            float x = 0;
            for (int c = 0; c < columns.Count; c++)
            {
                Ui.Box("Swatch" + c, root, ColorOf(c, columns.Count)).rectTransform.Place(Vector2.zero, new Vector2(x, 6), new Vector2(14, 14));
                var label = Ui.Label("Name" + c, root, columns[c], Theme.MonoBold, 12, Theme.TextMuted);
                label.rectTransform.Place(Vector2.zero, new Vector2(x + 20, 2), new Vector2(110, 22));
                x += 130;
            }
        }

        /// <summary>Filas em cinza, trabalho em azul e laranja, entregue em verde.</summary>
        static Color ColorOf(int column, int count)
        {
            if (column == count - 1) return Theme.Ok;
            if (column == 0) return Theme.Rule;
            if (column == 1) return Theme.CrewDeskTop;
            return column % 2 == 0 ? Theme.Steel : Theme.Partial;
        }
    }
}
