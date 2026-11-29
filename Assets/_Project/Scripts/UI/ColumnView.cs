using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Coluna do quadro: cabeçalho com WIP (medidor + faixa zebrada no limite) e área de cartões.</summary>
    public partial class ColumnView : MonoBehaviour
    {
        public const float HeaderHeight = 72f;
        /// <summary>Faixa da equipe, na base das colunas de trabalho.</summary>
        public const float CrewHeight = 160f; const float CardGap = 10f, CardMargin = 12f;

        public Column Column { get; private set; }
        public RectTransform Rect { get; private set; }
        public RectTransform CardArea { get; private set; }

        Image bg, header, heat;
        Pulse heatPulse;
        Text title, wip;
        RawImage hazard;
        readonly List<Image> gauge = new List<Image>();
        readonly Image[] frame = new Image[4];
        Image dropTint;
        ScrollRect scroll;
        Image insertionLine;
        readonly List<WorkerView> workers = new List<WorkerView>();
        /// <summary>Cartão com cada pessoa (estado só da tela; o modelo não sabe quem trabalha em quê).</summary>
        string[] slotCard = new string[0];
        int firstMember;
        /// <param name="firstMember">Primeiro integrante da equipe desta coluna (as colunas de trabalho dividem a equipe).</param>
        public static ColumnView Create(Column column, Transform parent, int firstMember = 0)
        {
            var rt = Ui.Rect("Column " + column.Id, parent);
            var v = rt.gameObject.AddComponent<ColumnView>();
            v.firstMember = firstMember;
            v.Build(column, rt);
            return v;
        }

        void Build(Column column, RectTransform rt)
        {
            Column = column;
            Rect = rt;
            float bottom = column.Kind == ColumnKind.Work ? CrewHeight : 0;
            bg = Ui.Box("Bg", rt, Theme.Panel);
            bg.rectTransform.Fill();

            header = Ui.Box("Header", rt, Theme.PanelRaised);
            header.rectTransform.HBand(true, 0, HeaderHeight);
            // ADR-0106, etapa 6: coluna lotada esquenta o cabeçalho, num pulso laranja discreto.
            heat = Ui.Box("Heat", header.transform, Theme.Partial);
            heat.raycastTarget = false;
            heat.rectTransform.Fill();
            heat.enabled = false;
            heatPulse = Pulse.For(heat, 0.04f, 3f, 0.22f);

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
            viewport.Anchor(0, 0, 1, 1, 0, 8 + bottom, 0, HeaderHeight + 8);
            viewport.gameObject.AddComponent<RectMask2D>();
            CardArea = Ui.Rect("Cards", viewport);
            CardArea.anchorMin = new Vector2(0, 1);
            CardArea.anchorMax = new Vector2(1, 1);
            CardArea.pivot = new Vector2(0.5f, 1);
            CardArea.offsetMin = CardArea.offsetMax = Vector2.zero;

            insertionLine = Ui.Box("InsertionLine", CardArea, Theme.Safety);
            insertionLine.gameObject.SetActive(false);
            scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = CardArea;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.inertia = false;
            scroll.scrollSensitivity = 40f;

            var track = Ui.Box("ScrollTrack", rt, Theme.Floor, raycast: true);
            track.rectTransform.VBand(false, 2, 8, 8 + bottom, HeaderHeight + 8);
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

            if (column.Kind == ColumnKind.Work) BuildCrew(rt);
            Refresh();
        }

        /// <summary>Uma pessoa por vaga de WIP, sentada à mesa na base da coluna.</summary>
        void BuildCrew(RectTransform rt)
        {
            var strip = Ui.Box("Crew", rt, Theme.Floor);
            crewStrip = strip.rectTransform;
            strip.rectTransform.HBand(false, 0, CrewHeight);
            strip.transform.SetSiblingIndex(1);
            var line = Ui.Box("Line", strip.transform, Theme.Rule);
            line.rectTransform.HBand(true, 0, 2);
            int n = Mathf.Max(1, Column.Def.wipLimit);
            slotCard = new string[n];
            for (int i = 0; i < n; i++)
            {
                var slot = Ui.Rect("Slot" + i, strip.transform);
                slot.Anchor(i / (float)n, 0, (i + 1) / (float)n, 1);
                var w = WorkerView.Create(slot, firstMember + i, 4, true);
                w.Rect.Place(new Vector2(0.5f, 0), new Vector2(0, 2), w.Rect.sizeDelta);
                workers.Add(w);
            }
        }

        /// <summary>
        /// Cada cartão fica com a mesma pessoa enquanto estiver na coluna; quem chega pega a primeira mesa livre.
        /// Depois o boneco mostra o estado do cartão: digitando, pronto, travado, livre ou ausente.
        /// </summary>
        public void SyncCrew()
        {
            if (team != null)
            {
                SyncTeamCrew();
                return;
            }
            if (workers.Count == 0) return;
            var cards = Column.Cards;
            for (int i = 0; i < slotCard.Length; i++)
                if (slotCard[i] != null && FindCard(slotCard[i]) == null) slotCard[i] = null;
            foreach (var card in cards)
            {
                if (System.Array.IndexOf(slotCard, card.Id) >= 0) continue;
                int free = -1;
                for (int i = 0; i < slotCard.Length && free < 0; i++)
                    if (slotCard[i] == null) free = i;
                if (free >= 0) slotCard[free] = card.Id;
            }
            // WIP reduzido (férias): as mesas vazias de trás para a frente ficam sem ninguém.
            int away = slotCard.Length - Column.WipLimit;
            var onLeave = new bool[slotCard.Length];
            for (int i = slotCard.Length - 1; i >= 0 && away > 0; i--)
                if (slotCard[i] == null) { onLeave[i] = true; away--; }
            int stage = Column.WorkStage;
            for (int i = 0; i < workers.Count; i++)
            {
                var card = slotCard[i] != null ? FindCard(slotCard[i]) : null;
                var w = workers[i];
                if (onLeave[i]) w.Set(Pose.Absent, GameText.Get("quadro.column_view.ferias"), Theme.TextMuted);
                else if (Column.Stopped && stage == 0) w.Set(Pose.Absent, GameText.Get("quadro.column_view.faltou"), Theme.Error);
                else if (Column.Stopped) w.Set(Pose.Stuck, GameText.Get("quadro.column_view.sem_ambiente"), Theme.Error);
                else if (card == null) w.Set(Pose.Idle, GameText.Get("quadro.column_view.livre"), Theme.TextMuted);
                else if (card.Delayed) w.Set(Pose.Stuck, card.Id + (" " + GameText.Get("quadro.column_view.travou")), Theme.Error);
                else if (card.Remaining[stage] == 0) w.Set(Pose.Happy, card.Id + (" " + GameText.Get("quadro.column_view.pronto")), Theme.Ok);
                else w.Set(Pose.Work, card.Id, Theme.Text);
            }
        }

        Card FindCard(string id)
        {
            foreach (var c in Column.Cards)
                if (c.Id == id) return c;
            return null;
        }

        /// <summary>Integrante com o cartão, ou -1 (coluna sem equipe ou todas as mesas ocupadas).</summary>
        public int MemberOf(Card card)
        {
            if (team != null) return TeamMemberOf(card);
            int i = System.Array.IndexOf(slotCard, card.Id);
            return i < 0 ? -1 : firstMember + i;
        }

        /// <summary>Fim do dia: a equipe se mexe junto.</summary>
        public void PulseCrew()
        {
            foreach (var w in workers) w.Pulse();
        }

        static string Subtitle(Column c)
        {
            switch (c.Kind)
            {
                case ColumnKind.Done: return GameText.Get("quadro.column_view.entregue_ao_cliente");
                case ColumnKind.Queue: return c.Index == 0 ? GameText.Get("quadro.column_view.pedidos_do_cliente") : GameText.Get("quadro.column_view.fila_priorizada");
                default: return "";
            }
        }

        public void Refresh()
        {
            var c = Column;
            if (c.HasLimit)
            {
                wip.text = (c.Stopped ? (GameText.Get("quadro.column_view.parada") + " ") : "") + (GameText.Get("quadro.column_view.wip") + " ") + c.Count + "/" + c.WipLimit;
                bool full = c.IsFull;
                wip.color = c.Stopped ? Theme.Error : full ? Theme.Safety : Theme.TextMuted;
                hazard.enabled = full;
                heat.enabled = full;
                heatPulse.On = full;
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

        public bool ContainsCardArea(Vector2 screen, Camera cam) =>
            RectTransformUtility.RectangleContainsScreenPoint(scroll.viewport, screen, cam);

        public int InsertionAt(Vector2 screen, Camera cam)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(CardArea, screen, cam, out var local)) return 0;
            float step = CardView.Height + CardGap;
            return Mathf.Clamp(Mathf.FloorToInt((-local.y + step * 0.5f) / step), 0, Column.Count);
        }

        public void ShowInsertion(int index)
        {
            insertionLine.gameObject.SetActive(index >= 0);
            if (index < 0) return;
            insertionLine.rectTransform.HBand(true, Mathf.Max(0, -SlotPosition(index).y - CardGap / 2), 3, 8, 12);
            insertionLine.transform.SetAsLastSibling();
        }

        public void ScrollWhileDragging(Vector2 screen, Camera cam)
        {
            var viewport = scroll.viewport;
            float hidden = CardArea.rect.height - viewport.rect.height;
            if (hidden <= 0 || !RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, screen, cam, out var local)) return;
            const float edge = 42f;
            float up = Mathf.Clamp01(1f - (viewport.rect.yMax - local.y) / edge);
            float down = Mathf.Clamp01(1f - (local.y - viewport.rect.yMin) / edge);
            scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition + (up - down) * 430f * Time.unscaledDeltaTime / hidden);
        }

        public void ScrollToTop() => scroll.verticalNormalizedPosition = 1f;

        public Vector2 SlotPosition(int index) => new Vector2(0, -index * (CardView.Height + CardGap));

        /// <summary>A posição da fila sob o ponto da tela (ADR-0082): soltar o cartão ali o coloca nessa posição.</summary>
        public int SlotAt(Vector2 screen, Camera cam)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(CardArea, screen, cam, out var local)) return 0;
            int index = Mathf.FloorToInt(-local.y / (CardView.Height + CardGap));
            return Mathf.Clamp(index, 0, Mathf.Max(0, Column.Cards.Count - 1));
        }
    }
}
