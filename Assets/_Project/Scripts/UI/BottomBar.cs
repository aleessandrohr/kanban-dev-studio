using KanbanFactory.Gameplay;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Um aviso da barra de baixo: carimbo, cor, título e texto.</summary>
    public class Notice
    {
        public string Stamp;
        public Color Color;
        public string Head;
        public string Body;

        public Notice(string stamp, Color color, string head, string body)
        {
            Stamp = stamp;
            Color = color;
            Head = head;
            Body = body;
        }
    }

    /// <summary>
    /// Barra inferior (ADR-0063). À esquerda, todos os avisos do quadro num só lugar: acerto, erro, parcial, dica, o que
    /// aconteceu no fim do dia com os cartões e com as pessoas. Vários avisos de uma vez viram páginas (‹ 1/4 ›).
    /// À direita, o botão de encerrar o dia. O evento de decisão abre a <see cref="EventOverlay"/>.
    /// </summary>
    public class BottomBar : MonoBehaviour
    {
        public const float Height = 168f;
        public const float EndDayWidth = 360f;
        const int MaxNotices = 40;

        RectTransform feedback, staffPrompt, workerPreview;
        Text workerName, workerStatus, workerMetrics, workerCard;
        Text staffMessage;
        Ui.UiButton removeStaff;
        Image stamp;
        Text stampText, heading, message, counter;
        Ui.UiButton previous, next;
        Ui.UiButton endDay;
        Text endDayCaption;
        readonly List<Notice> notices = new List<Notice>();
        int current = -1, batchEnd = -1;

        public static BottomBar Create(Transform parent, Action onEndDay)
        {
            var rt = Ui.Rect("BottomBar", parent);
            rt.HBand(false, 0, Height);
            var b = rt.gameObject.AddComponent<BottomBar>();
            b.Build(rt, onEndDay);
            return b;
        }

        void Build(RectTransform rt, Action onEndDay)
        {
            var bg = Ui.Box("Bg", rt, Theme.Panel);
            bg.rectTransform.Fill();
            var rule = Ui.Box("Rule", rt, Theme.Rule);
            rule.rectTransform.HBand(true, 0, 2);

            feedback = Ui.Rect("Feedback", rt);
            feedback.Anchor(0, 0, 1, 1, Theme.Gutter, 16, EndDayWidth + Theme.Gutter * 2, 18);
            stamp = Ui.Box("Stamp", feedback, Theme.Rule);
            stamp.rectTransform.Place(new Vector2(0, 1), Vector2.zero, new Vector2(128, 40));
            stampText = Ui.Label("StampText", stamp.transform, "", Theme.Display, 26, Theme.Ink, TextAnchor.MiddleCenter);
            stampText.rectTransform.Fill();
            heading = Ui.Label("Heading", feedback, "", Theme.MonoBold, 16, Theme.TextMuted);
            heading.rectTransform.HBand(true, 0, 40, 148, 190);
            message = Ui.Label("Message", feedback, "", Theme.Body, 22, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            message.rectTransform.HBand(true, 52, 84, 0, 0);

            // Páginas dos avisos
            previous = Ui.Button("NoticePrev", feedback, "<", Ui.ButtonStyle.Ghost, () => Page(-1), 26);
            previous.Rect.Place(new Vector2(1, 1), new Vector2(-186, 0), new Vector2(40, 40));
            counter = Ui.Label("NoticeCount", feedback, "", Theme.MonoBold, 15, Theme.TextMuted, TextAnchor.MiddleCenter);
            counter.rectTransform.Place(new Vector2(1, 1), new Vector2(-52, 0), new Vector2(132, 40));
            next = Ui.Button("NoticeNext", feedback, ">", Ui.ButtonStyle.Ghost, () => Page(1), 26);
            next.Rect.Place(new Vector2(1, 1), Vector2.zero, new Vector2(48, 40));

            endDay = Ui.Button("EndDay", rt, GameText.Get("comum.bottom_bar.encerrar_dia"), Ui.ButtonStyle.Primary, onEndDay, 40);
            endDay.Rect.Place(new Vector2(1, 0.5f), new Vector2(-Theme.Gutter, 0), new Vector2(EndDayWidth, 96));
            endDay.Label.rectTransform.Anchor(0, 0, 1, 1, 0, 26, 0, 0);
            endDayCaption = Ui.Label("Caption", endDay.Background.transform, "", Theme.MonoBold, 14, Theme.Ink, TextAnchor.MiddleCenter);
            endDayCaption.rectTransform.HBand(false, 12, 18);
            RefreshPager();
        }

        public void BindStaffPrompt(Action remove, Action cancel)
        {
            staffPrompt = Ui.Rect("StaffPrompt", transform);
            staffPrompt.Anchor(0, 0, 1, 1, Theme.Gutter, 16, EndDayWidth + Theme.Gutter * 2, 18);
            staffMessage = Ui.Label("StaffInstruction", staffPrompt, "", Theme.Body, 22, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            staffMessage.rectTransform.HBand(true, 6, 62);
            staffMessage.resizeTextForBestFit = true;
            staffMessage.resizeTextMinSize = 14;
            staffMessage.resizeTextMaxSize = 22;
            staffMessage.verticalOverflow = VerticalWrapMode.Truncate;
            removeStaff = Ui.Button("RemoveAssignee", staffPrompt, GameText.Get("quadro.staff.remove"), Ui.ButtonStyle.Secondary, remove, 19);
            removeStaff.Rect.Place(new Vector2(0, 0), new Vector2(0, 2), new Vector2(230, 40));
            var dismiss = Ui.Button("CancelAssignee", staffPrompt, GameText.Get("quadro.staff.cancel"), Ui.ButtonStyle.Ghost, cancel, 19);
            dismiss.Rect.Place(new Vector2(1, 0), new Vector2(0, 2), new Vector2(112, 40));
            SetStaffPrompt(null, false);
        }

        public void SetStaffPrompt(string instruction, bool canRemove)
        {
            bool open = instruction != null;
            staffPrompt.gameObject.SetActive(open);
            feedback.gameObject.SetActive(!open && (workerPreview == null || !workerPreview.gameObject.activeSelf));
            staffMessage.text = instruction ?? "";
            removeStaff.Rect.gameObject.SetActive(canRemove);
        }

        public void ShowWorkerPreview(string name, string status, Color color, string metrics, string card)
        {
            if (workerPreview == null) BuildWorkerPreview();
            workerName.text = name;
            workerStatus.text = status;
            workerStatus.color = color;
            workerMetrics.text = metrics;
            workerCard.text = card;
            workerPreview.sizeDelta = new Vector2(464, card.Length == 0 ? 112 : 152);
            workerPreview.gameObject.SetActive(true);
            feedback.gameObject.SetActive(false);
        }

        public void HideWorkerPreview()
        {
            if (workerPreview == null || !workerPreview.gameObject.activeSelf) return;
            workerPreview.gameObject.SetActive(false);
            feedback.gameObject.SetActive(!staffPrompt.gameObject.activeSelf);
        }

        void BuildWorkerPreview()
        {
            var area = Ui.Rect("WorkerPreviewArea", transform);
            area.Anchor(0, 0, 1, 1, Theme.Gutter, 8, EndDayWidth + Theme.Gutter * 2, 8);
            workerPreview = Ui.Box("WorkerTooltip", area, Theme.Floor).rectTransform;
            workerPreview.Place(new Vector2(1, 0.5f), Vector2.zero, new Vector2(464, 152));
            Ui.Box("Edge", workerPreview, Theme.Safety).rectTransform.HBand(true, 0, 3);
            workerName = PreviewLine("WorkerName", 12, 28, Theme.Display, 23);
            workerStatus = PreviewLine("WorkerStatus", 44, 24, Theme.BodyBold, 18);
            workerMetrics = PreviewLine("WorkerMetrics", 72, 24, Theme.Mono, 17);
            workerCard = PreviewLine("WorkerCard", 102, 42, Theme.Body, 18);

            Text PreviewLine(string name, int top, int height, Font font, int size)
            {
                var text = Ui.Label(name, workerPreview, "", font, size, Theme.Text, wrap: true).Shrink();
                text.supportRichText = false;
                text.rectTransform.HBand(true, top, height, 16, 16);
                return text;
            }
        }

        public void SetDayInfo(int day, int cost, bool enabled, bool weekly, bool finalDelivery)
        {
            endDay.Label.text = finalDelivery ? GameText.Get("quadro.week.finish")
                : (GameText.Get(weekly ? "quadro.week.end" : "comum.bottom_bar.encerrar_dia") + " ") + day.ToString("00");
            endDayCaption.text = finalDelivery ? GameText.Get("quadro.week.finish_help")
                : (GameText.Get(weekly ? "quadro.week.cost" : "comum.bottom_bar.a_equipe_trabalha_custo") + " ") + Theme.Money(cost);
            endDay.Button.interactable = enabled;
        }

        /// <summary>Um aviso novo: entra no fim da lista e aparece já.</summary>
        public void ShowFeedback(string stampLabel, Color stampColor, string head, string body, bool shake = false)
        {
            Add(new Notice(stampLabel, stampColor, head, body));
            batchEnd = -1;
            Display(notices.Count - 1);
            if (shake) Tween.Shake(stamp.rectTransform, 6f, 0.25f);
        }

        /// <summary>Vários avisos de uma vez (fim do dia): aparece o primeiro, e o contador chama para os outros.</summary>
        public void ShowBatch(List<Notice> batch)
        {
            if (batch.Count == 0) return;

            foreach (var n in batch) Add(n);
            int first = Mathf.Max(0, notices.Count - batch.Count);
            batchEnd = notices.Count - 1;
            Display(first);
            if (batch.Count > 1) Tween.Pop(counter.transform, 1.3f, 0.3f);
        }

        void Add(Notice n)
        {
            notices.Add(n);
            if (notices.Count <= MaxNotices) return;

            notices.RemoveAt(0);
            if (batchEnd >= 0) batchEnd--;
        }

        void Page(int delta)
        {
            int target = Mathf.Clamp(current + delta, 0, notices.Count - 1);
            if (target != current) Display(target);
        }

        void Display(int index)
        {
            if (index < 0 || index >= notices.Count) return;

            current = index;
            var n = notices[index];
            stamp.color = n.Color;
            stampText.text = n.Stamp;
            heading.text = n.Head;
            message.text = n.Body;
            Tween.Pop(stamp.transform, 1.12f, 0.25f);
            RefreshPager();
        }

        void RefreshPager()
        {
            bool any = notices.Count > 1;
            previous.Rect.gameObject.SetActive(any);
            next.Rect.gameObject.SetActive(any);
            counter.text = any ? GameText.Format("quadro.week.notice_index", current + 1, notices.Count) : "";
            previous.Button.interactable = current > 0;
            next.Button.interactable = current < notices.Count - 1;
            // Ainda há aviso novo do dia para ler: o contador fica amarelo.
            counter.color = batchEnd > current ? Theme.Safety : Theme.TextMuted;
        }
    }
}
