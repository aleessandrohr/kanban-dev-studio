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
}
