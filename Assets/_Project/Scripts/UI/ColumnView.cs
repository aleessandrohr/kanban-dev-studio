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
        const float CardGap = 10f, CardMargin = 12f;

        public Column Column { get; private set; }
        public RectTransform Rect { get; private set; }
        public RectTransform CardArea { get; private set; }

        Image bg, header;
        Text title, wip;
        RawImage hazard;
        readonly List<Image> gauge = new List<Image>();
        readonly Image[] frame = new Image[4];
        Image dropTint;
        ScrollRect scroll;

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
            wip = Ui.Label("Wip", header.transform, "", Theme.MonoBold, 18, Theme.TextMuted, TextAnchor.MiddleRight);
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
                var sub = Ui.Label("Sub", header.transform, Subtitle(column), Theme.Mono, 15, Theme.TextMuted);
                sub.rectTransform.HBand(false, 8, 18, 16, 16);
            }

            hazard = Ui.Hazard("Hazard", header.transform);
            hazard.rectTransform.HBand(false, 0, 6);
            Ui.SetHazardTiling(hazard, 360, 6);
            hazard.enabled = false;

            dropTint = Ui.Box("DropTint", rt, new Color(1, 1, 1, 0));
            dropTint.rectTransform.Fill();

            // Área de cartões com rolagem: roda do mouse, arrasto no vazio ou barra à direita.
            var viewport = Ui.Box("Viewport", rt, new Color(0, 0, 0, 0), raycast: true).rectTransform;
            viewport.Anchor(0, 0, 1, 1, 0, 8, 0, HeaderHeight + 8);
            viewport.gameObject.AddComponent<RectMask2D>();
            CardArea = Ui.Rect("Cards", viewport);
            CardArea.anchorMin = new Vector2(0, 1);
            CardArea.anchorMax = new Vector2(1, 1);
            CardArea.pivot = new Vector2(0.5f, 1);
            CardArea.offsetMin = CardArea.offsetMax = Vector2.zero;

            scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = CardArea;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.inertia = false;
            scroll.scrollSensitivity = 40f;

            var track = Ui.Box("ScrollTrack", rt, Theme.Floor, raycast: true);
            track.rectTransform.VBand(false, 2, 8, 8, HeaderHeight + 8);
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
                wip.text = (c.Stopped ? "PARADA · " : "") + "WIP " + c.Count + "/" + c.WipLimit;
                bool full = c.IsFull;
                wip.color = c.Stopped ? Theme.Error : full ? Theme.Safety : Theme.TextMuted;
                hazard.enabled = full;
                for (int i = 0; i < gauge.Count; i++)
                {
                    gauge[i].gameObject.SetActive(i < c.WipLimit);
                    gauge[i].color = i < c.Count ? (full ? Theme.Safety : Theme.Text) : Theme.Rule;
                }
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

        /// <summary>Largura do cartão: acompanha a coluna em qualquer tamanho de janela.</summary>
        public float CardWidth => Mathf.Max(180f, CardArea.rect.width - CardMargin * 2);

        /// <summary>Altura rolável para <paramref name="count"/> cartões. Cartão nunca sobrepõe outro.</summary>
        public void SetContentCount(int count)
        {
            CardArea.sizeDelta = new Vector2(0, count == 0 ? 0 : count * (CardView.Height + CardGap));
        }

        public void ScrollToTop() => scroll.verticalNormalizedPosition = 1f;

        public Vector2 SlotPosition(int index) => new Vector2(0, -index * (CardView.Height + CardGap));
    }
}
