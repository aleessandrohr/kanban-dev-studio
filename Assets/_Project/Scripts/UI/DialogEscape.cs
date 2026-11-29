using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KanbanFactory.UI
{
    /// <summary>Encaminha Esc apenas à janela visível mais à frente no canvas.</summary>
    [DefaultExecutionOrder(-20)]
    public sealed class DialogEscape : MonoBehaviour
    {
        readonly List<(Transform dialog, Action close)> dialogs = new List<(Transform, Action)>();
        static int handledFrame = -1;

        internal static bool HandledThisFrame => handledFrame == Time.frameCount;

        public static void Bind(Transform dialog, Action close = null)
        {
            var canvas = dialog.GetComponentInParent<Canvas>(true).rootCanvas;
            if (!canvas.TryGetComponent<DialogEscape>(out var keys))
                keys = canvas.gameObject.AddComponent<DialogEscape>();
            keys.dialogs.RemoveAll(entry => entry.dialog == null || entry.dialog == dialog);
            keys.dialogs.Add((dialog, close));
        }

        void Update()
        {
            if (HandledThisFrame || Keyboard.current?.escapeKey.wasPressedThisFrame != true) return;
            if (!FrontDialog(transform, out var close)) return;
            handledFrame = Time.frameCount;
            close?.Invoke();
        }

        bool FrontDialog(Transform parent, out Action close)
        {
            close = null;
            if (!parent.gameObject.activeInHierarchy) return false;
            for (int i = parent.childCount - 1; i >= 0; i--)
                if (FrontDialog(parent.GetChild(i), out close)) return true;
            foreach (var entry in dialogs)
            {
                if (entry.dialog != parent) continue;
                close = entry.close;
                return true;
            }
            return false;
        }
    }
}
