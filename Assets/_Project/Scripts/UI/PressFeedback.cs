using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Microinteração do botão: o rótulo afunda 2 px ao pressionar.</summary>
    public class PressFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler
    {
        RectTransform label;
        Vector2 rest;

        public void Init(RectTransform target)
        {
            label = target;
            rest = target.anchoredPosition;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (label) label.anchoredPosition = rest + new Vector2(0, -2);
            Core.SynthAudioService.Instance.Play(Core.Sfx.Click);
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (label) label.anchoredPosition = rest;
        }

        public void OnPointerEnter(PointerEventData e) { }
    }
}
