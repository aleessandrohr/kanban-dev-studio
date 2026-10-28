using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Coluna do quadro: cabeçalho com WIP (medidor + faixa zebrada no limite) e área de cartões.</summary>
    public class ColumnView : MonoBehaviour
    {
        public const float HeaderHeight = 72f;

        public Column Column { get; private set; }
        public RectTransform Rect { get; private set; }
        public RectTransform CardArea { get; private set; }

        Image bg, header;
        Text title, wip;
        RawImage hazard;
        readonly List<Image> gauge = new List<Image>();
        readonly Image[] frame = new Image[4];
        Image dropTint;

        public static ColumnView Create(Column column, Transform parent)
        {
            var rt = Ui.Rect("Column " + column.Id, parent);
            var v = rt.gameObject.AddComponent<ColumnView>();
            v.Build(column, rt);
            return v;
        }

        void Build(Column column, RectTransform rt)
        {
            Column = column;
            Rect = rt;

            bg = Ui.Box("Bg", rt, Theme.Panel);
            bg.rectTransform.Fill();

            header = Ui.Box("Header", rt, Theme.PanelRaised);
            header.rectTransform.HBand(true, 0, HeaderHeight);

            title = Ui.Label("Title", header.transform, column.Def.shortTitle, Theme.Display, Theme.SizeH2, Theme.Text);
            title.rectTransform.HBand(true, 10, 34, 16, 16);

            bool limited = column.HasLimit;
            wip = Ui.Label("Wip", header.transform, "", Theme.MonoBold, Theme.SizeSmall, Theme.TextMuted, TextAnchor.MiddleRight);
            wip.rectTransform.HBand(true, 10, 34, 16, 16);

            // Medidor de WIP: um segmento por vaga.
            if (limited)
            {
                float segW = 28, segGap = 4;
                for (int i = 0; i < column.WipLimit; i++)
                {
                    var seg = Ui.Box("Seg" + i, header.transform, Theme.Rule);
                    seg.rectTransform.Place(new Vector2(0, 0), new Vector2(16 + i * (segW + segGap), 14), new Vector2(segW, 8));
                    gauge.Add(seg);
                }
            }
            else
            {
                var sub = Ui.Label("Sub", header.transform, Subtitle(column), Theme.Mono, Theme.SizeCaption, Theme.TextMuted);
                sub.rectTransform.HBand(false, 8, 18, 16, 16);
            }

            hazard = Ui.Hazard("Hazard", header.transform);
            hazard.rectTransform.HBand(false, 0, 6);
            Ui.SetHazardTiling(hazard, 360, 6);
            hazard.enabled = false;

            dropTint = Ui.Box("DropTint", rt, new Color(1, 1, 1, 0));
            dropTint.rectTransform.Fill();

            CardArea = Ui.Rect("Cards", rt);
            CardArea.Anchor(0, 0, 1, 1, 0, 12, 0, HeaderHeight + 12);

            for (int i = 0; i < 4; i++)
            {
                frame[i] = Ui.Box("Frame" + i, rt, new Color(0, 0, 0, 0));
            }
            frame[0].rectTransform.HBand(true, 0, 3);
            frame[1].rectTransform.HBand(false, 0, 3);
            frame[2].rectTransform.VBand(true, 0, 3);
            frame[3].rectTransform.VBand(false, 0, 3);

            Refresh();
        }

        static string Subtitle(Column c)
        {
            switch (c.Kind)
            {
                case ColumnKind.Done: return "entregue ao cliente";
                case ColumnKind.Queue: return c.Index == 0 ? "pedidos do cliente" : "fila priorizada";
                default: return "";
            }
        }

        public void Refresh()
        {
            var c = Column;
            if (c.HasLimit)
            {
                wip.text = "WIP " + c.Count + "/" + c.WipLimit;
                bool full = c.IsFull;
                wip.color = full ? Theme.Safety : Theme.TextMuted;
                hazard.enabled = full;
                for (int i = 0; i < gauge.Count; i++)
                    gauge[i].color = i < c.Count ? (full ? Theme.Safety : Theme.Text) : Theme.Rule;
            }
            else
            {
                wip.text = c.Count.ToString("00");
            }
        }

        /// <summary>Destaque durante o arrasto: verde = pode soltar, vermelho = regra violada.</summary>
        public void SetDropState(bool active, bool valid)
        {
            var col = active ? (valid ? Theme.Ok : Theme.Error) : new Color(0, 0, 0, 0);
            foreach (var f in frame) f.color = col;
            dropTint.color = active ? new Color(col.r, col.g, col.b, 0.07f) : new Color(1, 1, 1, 0);
        }

        public void FlashError()
        {
            foreach (var f in frame) Tween.Flash(f, Theme.Error, 0.45f);
            Tween.Flash(dropTint, new Color(Theme.Error.r, Theme.Error.g, Theme.Error.b, 0.18f), 0.45f);
            Tween.Shake(header.rectTransform, 6f, 0.3f);
        }

        public void PulseHeader()
        {
            Tween.Pop(wip.transform, 1.2f, 0.25f);
        }

        /// <summary>Posições dos cartões: pilha de cima para baixo, comprimida quando não cabe.</summary>
        public Vector2 SlotPosition(int index, int count)
        {
            float available = CardArea.rect.height;
            float step = CardView.Height + 10f;
            if (count > 1)
            {
                float fit = (available - CardView.Height) / (count - 1);
                step = Mathf.Min(step, Mathf.Max(28f, fit));
            }
            return new Vector2(0, -index * step);
        }
    }
}
