using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Base dos painéis sobrepostos: fundo escurecido que bloqueia o quadro e painel central.</summary>
    public abstract class Overlay : MonoBehaviour
    {
        protected RectTransform Panel;
        RectTransform frame;
        Vector2 frameSize;
        CanvasGroup group;

        protected void BuildFrame(Transform parent, Vector2 size)
        {
            var rt = (RectTransform)transform;
            rt.SetParent(parent, false);
            rt.Fill();
            DialogEscape.Bind(rt);
            group = gameObject.AddComponent<CanvasGroup>();
            var dim = Ui.Box("Dim", rt, new Color(Theme.Floor.r, Theme.Floor.g, Theme.Floor.b, 0.9f), raycast: true);
            dim.rectTransform.Fill();
            // Sombra e painel dentro de uma moldura que encolhe junto em janelas baixas.
            frameSize = size;
            frame = Ui.Rect("Frame", rt);
            frame.Place(new Vector2(0.5f, 0.5f), Vector2.zero, size);
            var shadow = Ui.Box("Shadow", frame, Theme.Shadow).rectTransform;
            shadow.Fill();
            shadow.offsetMin += new Vector2(10, -10);
            shadow.offsetMax += new Vector2(10, -10);
            Panel = Ui.Box("Panel", frame, Theme.Panel).rectTransform;
            Panel.Fill();
            var hazard = Ui.Hazard("Hazard", Panel);
            hazard.rectTransform.HBand(true, 0, 10);
            Ui.SetHazardTiling(hazard, size.x, 10);
        }

        public void Show()
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            group.alpha = 0;
            Tween.Fade(group, 1, 0.25f);
            var area = ((RectTransform)transform).rect;
            float fit = Mathf.Min(1f, (area.height - 32) / frameSize.y, (area.width - 32) / frameSize.x);
            frame.localScale = Vector3.one * fit * 0.96f;
            Tween.Scale(frame, fit, 0.3f, Ease.OutCubic);
        }

        public void Hide() => gameObject.SetActive(false);

        protected Text Caption(string text, float top, float left = 56)
        {
            var t = Ui.Label("Caption", Panel, text, Theme.MonoBold, 14, Theme.Safety);
            t.rectTransform.HBand(true, top, 20, left, 56);
            return t;
        }
    }

    /// <summary>Consulta integral dos registros que aparecem resumidos na entrega e no histórico.</summary>
    static class KanbanMetricsColumn
    {
        public static void Build(RectTransform column, ContractSettlement settlement, float top, float rowHeight, float inset, int fontSize)
        {
            float titleHeight = fontSize >= 17 ? 24 : 20;
            int detailFont = fontSize >= 17 ? fontSize - 1 : fontSize;
            float itemGap = rowHeight >= 88 ? 18 : 12;
            float maxDetailHeight = rowHeight - titleHeight - 6;
            float detailWidth = Mathf.Max(180, column.sizeDelta.x - 2 * inset);
            float y = top;
            foreach (var metric in ContractDelivery.KanbanMetrics(settlement))
            {
                Ui.Label("Metric", column, metric.Label, Theme.BodyBold, fontSize, Theme.Text)
                    .Shrink().rectTransform.HBand(true, y, titleHeight, inset, 4, 0, 0.58f);
                Ui.Label("Value", column, metric.Value, Theme.MonoBold, fontSize, metric.Attention ? Theme.Partial : Theme.Text, TextAnchor.MiddleRight)
                    .Shrink().rectTransform.HBand(true, y, titleHeight, 4, inset, 0.58f, 1);
                var detail = Ui.Label("Detail", column, metric.Detail, Theme.Body, detailFont, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
                var settings = detail.GetGenerationSettings(new Vector2(detailWidth, 0));
                float textHeight = detail.cachedTextGeneratorForLayout.GetPreferredHeight(metric.Detail, settings) / detail.pixelsPerUnit;
                float detailHeight = Mathf.Clamp(Mathf.Ceil(textHeight) + 2, detailFont + 6, maxDetailHeight);
                detail.Shrink().rectTransform.HBand(true, y + titleHeight + 2, detailHeight, inset, inset);
                y += titleHeight + 2 + detailHeight + itemGap;
            }
        }
    }

    sealed class ProjectNotesOverlay : Overlay
    {
        public static void Open(Transform root, string title, string body)
        {
            var panel = new GameObject("ProjectNotes", typeof(RectTransform)).AddComponent<ProjectNotesOverlay>();
            panel.BuildFrame(root, new Vector2(1024, 680));
            void Close() => Destroy(panel.gameObject);
            DialogEscape.Bind(panel.transform, Close);
            Ui.Label("Title", panel.Panel, title, Theme.Display, 34, Theme.Text).rectTransform.HBand(true, 24, 42, 40, 204);
            Ui.Button("CloseNotes", panel.Panel, GameText.Get("escritorio.office_panels.fechar"), Ui.ButtonStyle.Secondary,
                Close, 22).Rect.Place(new Vector2(1, 1), new Vector2(-40, -24), new Vector2(140, 44));
            var view = Ui.Box("Viewport", panel.Panel, Theme.PanelRaised, raycast: true).rectTransform;
            view.Anchor(0, 0, 1, 1, 40, 36, 40, 84);
            view.gameObject.AddComponent<RectMask2D>();
            var content = Ui.Rect("NotesContent", view);
            content.pivot = new Vector2(0.5f, 1);
            var label = Ui.Label("Notes", content, body, Theme.Body, 20, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            label.resizeTextForBestFit = false;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.supportRichText = false;
            var settings = label.GetGenerationSettings(new Vector2(896, 0));
            float height = label.cachedTextGeneratorForLayout.GetPreferredHeight(body, settings) / label.pixelsPerUnit;
            content.HBand(true, 0, Mathf.Max(560, height + 48));
            label.rectTransform.Fill(24);
            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = view;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 70;
            panel.Show();
        }
    }
}
