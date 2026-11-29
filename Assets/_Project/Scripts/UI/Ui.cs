using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Fábrica de elementos UGUI montados em código: nada depende de prefab ou de referência perdida na cena.</summary>
    public static class Ui
    {
        public const float RefWidth = 1920f, RefHeight = 1080f;

        /// <summary>Menor corpo de texto da interface, na resolução de referência. Abaixo disso o texto fica borrado em janelas menores.</summary>
        public const int MinFont = 18;

        /// <summary>Legenda em mono (rótulos em caixa alta, etiquetas): menor que o texto, para manter a hierarquia.</summary>
        public const int MinCaption = 16;

        /// <summary>Piso do corpo para a fonte: a mono das legendas pode ficar em 16; o resto, em 18.</summary>
        public static int FloorFor(Font font) => font == Theme.Mono || font == Theme.MonoBold ? MinCaption : MinFont;

        public static Canvas CreateCanvas(string name, int sortOrder = 0)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;
            canvas.pixelPerfect = false;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(RefWidth, RefHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem));
            go.AddComponent<InputSystemUIInputModule>();
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        /// <summary>Âncoras e margens em uma chamada. Margens: esquerda, baixo, direita, cima.</summary>
        public static RectTransform Anchor(this RectTransform rt, float minX, float minY, float maxX, float maxY,
            float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = new Vector2(minX, minY);
            rt.anchorMax = new Vector2(maxX, maxY);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static RectTransform Fill(this RectTransform rt, float margin = 0) => rt.Anchor(0, 0, 1, 1, margin, margin, margin, margin);

        /// <summary>Faixa horizontal de altura fixa presa ao topo (ou à base) do pai, entre as âncoras minX e maxX.</summary>
        public static RectTransform HBand(this RectTransform rt, bool top, float edge, float height,
            float left = 0, float right = 0, float minX = 0, float maxX = 1)
        {
            float y = top ? 1 : 0;
            rt.anchorMin = new Vector2(minX, y);
            rt.anchorMax = new Vector2(maxX, y);
            rt.pivot = new Vector2(0.5f, y);
            if (top)
            {
                rt.offsetMin = new Vector2(left, -edge - height);
                rt.offsetMax = new Vector2(-right, -edge);
            }
            else
            {
                rt.offsetMin = new Vector2(left, edge);
                rt.offsetMax = new Vector2(-right, edge + height);
            }
            return rt;
        }

        /// <summary>Faixa vertical de largura fixa presa à esquerda (ou à direita) do pai.</summary>
        public static RectTransform VBand(this RectTransform rt, bool leftSide, float edge, float width, float bottom = 0, float top = 0)
        {
            float x = leftSide ? 0 : 1;
            rt.anchorMin = new Vector2(x, 0);
            rt.anchorMax = new Vector2(x, 1);
            rt.pivot = new Vector2(x, 0.5f);
            if (leftSide)
            {
                rt.offsetMin = new Vector2(edge, bottom);
                rt.offsetMax = new Vector2(edge + width, -top);
            }
            else
            {
                rt.offsetMin = new Vector2(-edge - width, bottom);
                rt.offsetMax = new Vector2(-edge, -top);
            }
            return rt;
        }

        /// <summary>Retângulo de tamanho fixo preso a um canto (pivot no mesmo canto).</summary>
        public static RectTransform Place(this RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static Image Box(string name, Transform parent, Color color, bool raycast = false)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = Sprites.White;
            img.color = color;
            img.raycastTarget = raycast;
            return img;
        }

        public static Text Label(string name, Transform parent, string text, Font font, int size, Color color,
            TextAnchor align = TextAnchor.MiddleLeft, bool wrap = false)
        {
            var rt = Rect(name, parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = Mathf.Max(size, FloorFor(font));
            t.color = color;
            t.text = text;
            t.alignment = align;
            t.supportRichText = true;
            t.raycastTarget = false;
            t.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            if (wrap)
            {
                // Texto corrido encolhe até caber na caixa (nunca abaixo de MinFont - 2) em vez de vazar para o vizinho.
                t.verticalOverflow = VerticalWrapMode.Truncate;
                t.resizeTextForBestFit = true;
                t.resizeTextMinSize = MinFont - 2;
                t.resizeTextMaxSize = t.fontSize;
            }
            t.lineSpacing = 1.05f;
            return t;
        }

        /// <summary>Texto de uma linha que encolhe até caber na largura da caixa (nunca abaixo de <paramref name="min"/>).</summary>
        public static Text Shrink(this Text t, int min = MinFont - 3)
        {
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = min;
            t.resizeTextMaxSize = t.fontSize;
            return t;
        }

        public enum ButtonStyle { Primary, Secondary, Ghost, Option }

        public class UiButton
        {
            public Button Button;
            public Image Background;
            public Text Label;
            public RectTransform Rect => (RectTransform)Button.transform;
        }

        /// <summary>Botão retangular: fundo sólido, rótulo em caixa alta, pressão desloca 2 px (sem sombra difusa).</summary>
        public static UiButton Button(string name, Transform parent, string text, ButtonStyle style, Action onClick, int fontSize = 22)
        {
            var bg = Box(name, parent, Color.white, raycast: true);
            Color normal, hover, textColor;
            switch (style)
            {
                case ButtonStyle.Primary: normal = Theme.Safety; hover = Color.Lerp(Theme.Safety, Color.white, 0.18f); textColor = Theme.Ink; break;
                case ButtonStyle.Option: normal = Theme.Paper; hover = Color.white; textColor = Theme.Ink; break;
                case ButtonStyle.Ghost: normal = new Color(1, 1, 1, 0f); hover = new Color(1, 1, 1, 0.08f); textColor = Theme.Text; break;
                default: normal = Theme.PanelRaised; hover = Color.Lerp(Theme.PanelRaised, Color.white, 0.12f); textColor = Theme.Text; break;
            }
            var btn = bg.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            var colors = btn.colors;
            colors.normalColor = normal;
            colors.highlightedColor = hover;
            colors.selectedColor = normal;
            colors.pressedColor = Color.Lerp(normal, Color.black, 0.15f);
            colors.disabledColor = new Color(normal.r, normal.g, normal.b, 0.35f);
            colors.fadeDuration = 0.06f;
            btn.colors = colors;
            var nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;

            if (style == ButtonStyle.Ghost || style == ButtonStyle.Secondary)
            {
                var outline = bg.gameObject.AddComponent<Outline>();
                outline.effectColor = style == ButtonStyle.Ghost ? Theme.Rule : new Color(1, 1, 1, 0.06f);
                outline.effectDistance = new Vector2(1, -1);
            }

            var label = Label("Label", bg.transform, text, Theme.Display, fontSize, textColor, TextAnchor.MiddleCenter);
            label.rectTransform.Fill();
            bg.gameObject.AddComponent<PressFeedback>().Init(label.rectTransform);
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            return new UiButton { Button = btn, Background = bg, Label = label };
        }

        /// <summary>Campo de texto de uma linha: fundo papel, texto grafite, dica em cinza quando vazio.</summary>
        public static InputField Input(string name, Transform parent, string placeholder, int maxLength, int fontSize = 30)
        {
            var bg = Box(name, parent, Theme.Paper, raycast: true);
            var field = bg.gameObject.AddComponent<InputField>();
            field.targetGraphic = bg;
            field.characterLimit = maxLength;
            field.lineType = InputField.LineType.SingleLine;
            var nav = field.navigation;
            nav.mode = Navigation.Mode.None;
            field.navigation = nav;

            var hint = Label("Placeholder", bg.transform, placeholder, Theme.Display, fontSize, Theme.InkMuted);
            hint.rectTransform.Fill().offsetMin = new Vector2(20, 0);
            var text = Label("Text", bg.transform, "", Theme.Display, fontSize, Theme.Ink);
            text.supportRichText = false;
            text.rectTransform.Fill().offsetMin = new Vector2(20, 0);
            field.textComponent = text;
            field.placeholder = hint;
            field.caretColor = Theme.Ink;
            field.selectionColor = new Color(Theme.Safety.r, Theme.Safety.g, Theme.Safety.b, 0.5f);
            return field;
        }

        /// <summary>Faixa zebrada amarelo/preto (sinalização de limite).</summary>
        public static RawImage Hazard(string name, Transform parent, float alpha = 1f)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<RawImage>();
            img.texture = Sprites.HazardTexture;
            img.color = new Color(1, 1, 1, alpha);
            img.raycastTarget = false;
            return img;
        }

        public static void SetHazardTiling(RawImage img, float widthPx, float heightPx)
        {
            img.uvRect = new Rect(0, 0, widthPx / 32f, heightPx / 32f);
        }
    }
}
