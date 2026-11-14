using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Objeto do cenário que se clica (ADR-0052): ao passar o mouse, ganha moldura amarela, cresce um pouco e mostra
    /// uma etiqueta com o que faz. O clique é um <see cref="Button"/> comum, para os testes e o teclado.
    /// </summary>
    public class SceneObject : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        const float Border = 4, HintHeight = 26;

        GameObject frame, hint;
        Button button;

        /// <summary>Objeto novo: área transparente com o desenho e, se houver, uma placa com título e detalhe.</summary>
        public static SceneObject Create(string name, RectTransform parent, Sprite sprite, Vector2 artSize, string hint, Action onClick)
        {
            var rt = Ui.Rect(name, parent);
            var hit = rt.gameObject.AddComponent<Image>();
            hit.color = new Color(1, 1, 1, 0);
            var b = rt.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.targetGraphic = hit;
            if (onClick != null) b.onClick.AddListener(() => onClick());

            var art = Ui.Rect("Art", rt).gameObject.AddComponent<Image>();
            art.sprite = sprite;
            art.raycastTarget = false;
            art.rectTransform.Place(Vector2.zero, Vector2.zero, artSize);
            rt.sizeDelta = artSize;
            return Attach(rt, hint);
        }

        /// <summary>Dá a qualquer retângulo clicável a moldura e a etiqueta de hover.</summary>
        public static SceneObject Attach(RectTransform target, string hint)
        {
            var o = target.gameObject.AddComponent<SceneObject>();
            o.button = target.GetComponent<Button>();
            o.frame = Ui.Rect("HoverFrame", target).gameObject;
            var f = (RectTransform)o.frame.transform;
            f.Fill();
            f.offsetMin = new Vector2(-Border * 2, -Border * 2);
            f.offsetMax = new Vector2(Border * 2, Border * 2);
            Edge(f, true, true);
            Edge(f, true, false);
            Edge(f, false, true);
            Edge(f, false, false);
            o.frame.SetActive(false);

            var chip = Ui.Box("Hint", target, Theme.Safety).rectTransform;
            chip.anchorMin = chip.anchorMax = new Vector2(0.5f, 1);
            chip.pivot = new Vector2(0.5f, 0);
            float width = Mathf.Max(120, hint.Length * 9 + 28);
            chip.sizeDelta = new Vector2(width, HintHeight);
            chip.anchoredPosition = new Vector2(0, Border * 2 + 6);
            Ui.Label("Text", chip, hint, Theme.MonoBold, 13, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.Fill();
            o.hint = chip.gameObject;
            o.hint.SetActive(false);
            return o;
        }

        static void Edge(RectTransform f, bool horizontal, bool first)
        {
            var e = Ui.Box("Edge", f, Theme.Safety).rectTransform;
            if (horizontal) e.HBand(first, 0, Border);
            else e.VBand(first, 0, Border);
        }

        public RectTransform Rect => (RectTransform)transform;

        public Button Button => button;

        public void OnPointerEnter(PointerEventData e)
        {
            if (button != null && !button.IsInteractable()) return;

            frame.SetActive(true);
            hint.SetActive(true);
            hint.transform.SetAsLastSibling();
            Tween.Pop(transform, 1.03f, 0.18f);
            Core.SynthAudioService.Instance.Play(Core.Sfx.Hover);
        }

        public void OnPointerExit(PointerEventData e)
        {
            frame.SetActive(false);
            hint.SetActive(false);
        }

        void OnDisable()
        {
            if (frame != null) frame.SetActive(false);
            if (hint != null) hint.SetActive(false);
        }
    }
}
