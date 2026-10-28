using System;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Barra inferior. Mostra o retorno da última ação (acerto, erro com a regra violada, dica)
    /// ou o evento de decisão: "EVENTO: defeito crítico nos testes → [Investigar] [Realocar profissional] [Ignorar]".
    /// À direita, o botão de encerrar o dia.
    /// </summary>
    public class BottomBar : MonoBehaviour
    {
        public const float Height = 168f;
        const float EndDayWidth = 360f;

        RectTransform feedback, eventArea;
        Image stamp;
        Text stampText, heading, message;
        Text eventTitle, eventDesc;
        RectTransform optionRow;
        readonly List<Ui.UiButton> options = new List<Ui.UiButton>();
        Ui.UiButton endDay;
        Text endDayCaption;
        Action<int> onOption;

        public static BottomBar Create(Transform parent, Action onEndDay, Action<int> onOption)
        {
            var rt = Ui.Rect("BottomBar", parent);
            rt.HBand(false, 0, Height);
            var b = rt.gameObject.AddComponent<BottomBar>();
            b.Build(rt, onEndDay, onOption);
            return b;
        }

        void Build(RectTransform rt, Action onEndDay, Action<int> onOptionChosen)
        {
            onOption = onOptionChosen;
            var bg = Ui.Box("Bg", rt, Theme.Panel);
            bg.rectTransform.Fill();
            var rule = Ui.Box("Rule", rt, Theme.Rule);
            rule.rectTransform.HBand(true, 0, 2);

            // Retorno da última ação
            feedback = Ui.Rect("Feedback", rt);
            feedback.Anchor(0, 0, 1, 1, Theme.Gutter, 16, EndDayWidth + Theme.Gutter * 2, 18);
            stamp = Ui.Box("Stamp", feedback, Theme.Rule);
            stamp.rectTransform.Place(new Vector2(0, 1), Vector2.zero, new Vector2(128, 40));
            stampText = Ui.Label("StampText", stamp.transform, "", Theme.Display, 26, Theme.Ink, TextAnchor.MiddleCenter);
            stampText.rectTransform.Fill();
            heading = Ui.Label("Heading", feedback, "", Theme.MonoBold, 15, Theme.TextMuted);
            heading.rectTransform.HBand(true, 0, 40, 148, 0);
            message = Ui.Label("Message", feedback, "", Theme.Body, Theme.SizeBody, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            message.rectTransform.HBand(true, 52, 84, 0, 0);

            // Evento de decisão
            eventArea = Ui.Rect("Event", rt);
            eventArea.Anchor(0, 0, 1, 1, Theme.Gutter, 16, EndDayWidth + Theme.Gutter * 2, 18);
            var evStamp = Ui.Box("EventStamp", eventArea, Theme.Safety);
            evStamp.rectTransform.Place(new Vector2(0, 1), Vector2.zero, new Vector2(128, 44));
            var evStampText = Ui.Label("Text", evStamp.transform, "EVENTO", Theme.Display, 26, Theme.Ink, TextAnchor.MiddleCenter);
            evStampText.rectTransform.Fill();
            eventTitle = Ui.Label("Title", eventArea, "", Theme.Display, 32, Theme.Text);
            eventTitle.rectTransform.HBand(true, 0, 44, 148, 0);
            eventDesc = Ui.Label("Desc", eventArea, "", Theme.Body, 19, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            eventDesc.rectTransform.HBand(true, 50, 44, 148, 0);
            optionRow = Ui.Rect("Options", eventArea);
            optionRow.HBand(false, 0, 44, 148, 0);
            eventArea.gameObject.SetActive(false);

            // Encerrar o dia
            endDay = Ui.Button("EndDay", rt, "ENCERRAR DIA", Ui.ButtonStyle.Primary, onEndDay, 40);
            endDay.Rect.Place(new Vector2(1, 0.5f), new Vector2(-Theme.Gutter, 0), new Vector2(EndDayWidth, 96));
            endDay.Label.rectTransform.Anchor(0, 0, 1, 1, 0, 26, 0, 0);
            endDayCaption = Ui.Label("Caption", endDay.Background.transform, "", Theme.MonoBold, 13, Theme.Ink, TextAnchor.MiddleCenter);
            endDayCaption.rectTransform.HBand(false, 12, 18);
        }

        public void SetDayInfo(int day, int cost, bool enabled)
        {
            endDay.Label.text = "ENCERRAR DIA " + day.ToString("00");
            endDayCaption.text = "A EQUIPE TRABALHA · CUSTO " + Theme.Money(cost);
            endDay.Button.interactable = enabled;
        }

        public void ShowFeedback(string stampLabel, Color stampColor, string head, string body, bool shake = false)
        {
            eventArea.gameObject.SetActive(false);
            feedback.gameObject.SetActive(true);
            stamp.color = stampColor;
            stampText.text = stampLabel;
            heading.text = head;
            message.text = body;
            Tween.Pop(stamp.transform, 1.12f, 0.25f);
            if (shake) Tween.Shake(stamp.rectTransform, 6f, 0.25f);
        }

        public void ShowEvent(ActiveEvent ev)
        {
            feedback.gameObject.SetActive(false);
            eventArea.gameObject.SetActive(true);
            eventTitle.text = ev.Def.title.ToUpperInvariant() + "  <color=#959CA6>·  O QUE A EQUIPE FAZ?</color>";
            eventDesc.text = ev.Description;
            foreach (var o in options) Destroy(o.Background.gameObject);
            options.Clear();
            float x = 0;
            for (int i = 0; i < ev.Def.options.Length; i++)
            {
                int idx = i;
                var label = ev.Def.options[i].label;
                float w = Mathf.Max(170, label.Length * 12.5f + 44);
                var b = Ui.Button("Option" + i, optionRow, label.ToUpperInvariant(), Ui.ButtonStyle.Option, () => onOption(idx), 22);
                b.Rect.Place(new Vector2(0, 1), new Vector2(x, 0), new Vector2(w, 44));
                x += w + Theme.Gap;
                options.Add(b);
                b.Rect.localScale = Vector3.one * 0.85f;
                Tween.Scale(b.Rect, 1f, 0.3f, Ease.OutBack, 0.05f * i);
            }
            Tween.Pop(eventArea, 1.02f, 0.25f);
        }
    }
}
