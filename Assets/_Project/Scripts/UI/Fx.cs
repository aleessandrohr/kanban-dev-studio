using System;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Efeitos de recompensa (ADR-0106, etapa 6), com o tween próprio do projeto (ADR-0005). Celebram o que termina:
    /// confete na entrega, texto que sobe, moedas indo para o caixa, brilho na promoção e no marco. Os alertas (bug,
    /// bloqueio, coluna lotada) pulsam com <see cref="Pulse"/>. Tudo nasce na camada mais alta do canvas, sem raycast,
    /// e se destrói ao terminar.
    /// </summary>
    public static class Fx
    {
        /// <summary>Desliga os efeitos (testes de layout e capturas automáticas não precisam deles).</summary>
        public static bool Enabled = true;

        static readonly Color[] ConfettiColors = { Theme.Safety, Theme.Ok, Theme.Steel, Theme.Partial, Theme.Paper };

        static Transform Layer(RectTransform source)
        {
            var canvas = source != null ? source.GetComponentInParent<Canvas>() : null;
            return canvas != null ? canvas.rootCanvas.transform : null;
        }

        static RectTransform Piece(Transform layer, Vector3 position, Color color, float size)
        {
            var img = Ui.Box("Fx", layer, color);
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size, size);
            rt.position = position;
            rt.SetAsLastSibling();
            return rt;
        }

        /// <summary>Confete saindo do centro de <paramref name="source"/>: sobe, espalha, cai e some.</summary>
        public static void Confetti(RectTransform source, int count = 16, float spread = 160f, float delay = 0f)
        {
            if (!Enabled || source == null) return;
            var layer = Layer(source);
            if (layer == null) return;
            var center = source.position;
            float scale = layer.lossyScale.x;
            var rng = new System.Random(source.name.GetHashCode() ^ Time.frameCount ^ (int)(Time.unscaledTime * 1000));
            for (int i = 0; i < count; i++)
            {
                var color = ConfettiColors[i % ConfettiColors.Length];
                var piece = Piece(layer, center, color, 6 + rng.Next(0, 6));
                var img = piece.GetComponent<Image>();
                img.color = new Color(color.r, color.g, color.b, 0);
                float angle = (float)(rng.NextDouble() * Math.PI * 2);
                float power = spread * (0.5f + (float)rng.NextDouble() * 0.6f);
                var velocity = new Vector2(Mathf.Cos(angle), Mathf.Abs(Mathf.Sin(angle)) * 1.3f + 0.4f) * power * scale;
                float spin = (float)(rng.NextDouble() * 720 - 360);
                float life = 0.9f + (float)rng.NextDouble() * 0.4f;
                Tween.Run(piece, 900, life, Ease.Linear, t =>
                {
                    float fall = 1.6f * spread * scale * t * t;
                    piece.position = center + new Vector3(velocity.x * t, velocity.y * t - fall, 0);
                    piece.localRotation = Quaternion.Euler(0, 0, spin * t);
                    img.color = new Color(color.r, color.g, color.b, 1 - t * t);
                }, () => UnityEngine.Object.Destroy(piece.gameObject), delay);
            }
        }

        /// <summary>Faísca curta e pequena: etapa concluída, sem o peso de uma entrega.</summary>
        public static void Sparkle(RectTransform source) => Confetti(source, 6, 70f);

        /// <summary>Texto que sobe do elemento e some (pontos, "ENTREGUE", valor recebido).</summary>
        public static void Float(RectTransform source, string text, Color color, float delay = 0f)
        {
            if (!Enabled || source == null || string.IsNullOrEmpty(text)) return;
            var layer = Layer(source);
            if (layer == null) return;
            var label = Ui.Label("FxText", layer, text, Theme.Display, 26, color, TextAnchor.MiddleCenter);
            label.raycastTarget = false;
            var outline = label.gameObject.AddComponent<Outline>();
            outline.effectColor = Theme.Ink;
            outline.effectDistance = new Vector2(2, -2);
            var rt = label.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(320, 40);
            var start = source.position;
            float rise = 70 * layer.lossyScale.x;
            rt.position = start;
            rt.SetAsLastSibling();
            label.color = new Color(color.r, color.g, color.b, 0);
            Tween.Run(rt, 901, 1.1f, Ease.OutCubic, t =>
            {
                rt.position = start + new Vector3(0, rise * t, 0);
                float alpha = t < 0.15f ? t / 0.15f : 1 - Mathf.Max(0, t - 0.6f) / 0.4f;
                label.color = new Color(color.r, color.g, color.b, alpha);
                rt.localScale = Vector3.one * (t < 0.2f ? Mathf.Lerp(0.6f, 1.1f, t / 0.2f) : Mathf.Lerp(1.1f, 1f, (t - 0.2f) / 0.8f));
            }, () => UnityEngine.Object.Destroy(rt.gameObject), delay);
        }

        /// <summary>Moedas saindo de <paramref name="from"/> até <paramref name="to"/> (o caixa no topo), uma atrás da outra.</summary>
        public static void Coins(RectTransform from, RectTransform to, int count = 6, Action arrived = null)
        {
            if (!Enabled || from == null || to == null)
            {
                arrived?.Invoke();
                return;
            }
            var layer = Layer(from);
            if (layer == null) return;
            var start = from.position;
            var end = to.position;
            float arc = 90 * layer.lossyScale.x;
            for (int i = 0; i < count; i++)
            {
                var coin = Piece(layer, start, Theme.Safety, 14);
                var rim = Ui.Box("Rim", coin, Theme.SafetyDark);
                rim.raycastTarget = false;
                rim.rectTransform.Fill(4);
                bool last = i == count - 1;
                float side = (i % 2 == 0 ? 1 : -1) * (20 + i * 6) * layer.lossyScale.x;
                Tween.Run(coin, 902, 0.6f, Ease.InQuad, t =>
                {
                    var p = Vector3.Lerp(start, end, t);
                    p.y += Mathf.Sin(t * Mathf.PI) * arc;
                    p.x += Mathf.Sin(t * Mathf.PI) * side;
                    coin.position = p;
                    coin.localScale = Vector3.one * Mathf.Lerp(1.2f, 0.7f, t);
                }, () =>
                {
                    UnityEngine.Object.Destroy(coin.gameObject);
                    if (last)
                    {
                        Tween.Pop(to, 1.15f, 0.25f);
                        Core.SynthAudioService.Instance.Play(Core.Sfx.Coin);
                        arrived?.Invoke();
                    }
                }, i * 0.06f);
            }
        }

        /// <summary>Brilho: contorno amarelo que acende e apaga duas vezes (promoção, marco conquistado).</summary>
        public static void Glow(RectTransform target, float delay = 0f)
        {
            if (!Enabled || target == null) return;
            var layer = Layer(target);
            if (layer == null) return;
            var halo = Ui.Box("FxGlow", target, new Color(0, 0, 0, 0));
            halo.raycastTarget = false;
            var rt = halo.rectTransform;
            rt.Fill(-6);
            var edges = new Image[4];
            for (int i = 0; i < 4; i++)
            {
                edges[i] = Ui.Box("Edge", rt, new Color(Theme.Safety.r, Theme.Safety.g, Theme.Safety.b, 0));
                edges[i].raycastTarget = false;
            }
            edges[0].rectTransform.HBand(true, 0, 3);
            edges[1].rectTransform.HBand(false, 0, 3);
            edges[2].rectTransform.VBand(true, 0, 3);
            edges[3].rectTransform.VBand(false, 0, 3);
            Tween.Run(rt, 903, 1.2f, Ease.Linear, t =>
            {
                float a = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 2));
                foreach (var e in edges) e.color = new Color(Theme.Safety.r, Theme.Safety.g, Theme.Safety.b, a);
            }, () => UnityEngine.Object.Destroy(rt.gameObject), delay);
        }
    }

    /// <summary>
    /// Pulso contínuo do alfa de um gráfico (bug, bloqueio, coluna lotada). Fica no objeto e liga e desliga com
    /// <see cref="On"/>; mexe só no alfa, depois de a tela pintar a cor, para não brigar com o Refresh.
    /// </summary>
    public class Pulse : MonoBehaviour
    {
        Graphic target;
        bool on;
        float min = 0.45f, max = 1f, speed = 5f;

        public static Pulse For(Graphic g, float minAlpha = 0.45f, float speed = 5f, float maxAlpha = 1f)
        {
            var p = g.GetComponent<Pulse>() ?? g.gameObject.AddComponent<Pulse>();
            p.target = g;
            p.min = minAlpha;
            p.max = maxAlpha;
            p.speed = speed;
            return p;
        }

        public bool On
        {
            get => on;
            set
            {
                if (on == value) return;
                on = value;
                if (!on && target != null)
                {
                    var c = target.color;
                    target.color = new Color(c.r, c.g, c.b, max);
                }
            }
        }

        /// <summary>Condição avaliada a cada quadro; com ela, o pulso liga e desliga sozinho.</summary>
        public Func<bool> When;

        void LateUpdate()
        {
            if (When != null) On = When();
            if (!on || target == null || !Fx.Enabled) return;
            var c = target.color;
            float k = (Mathf.Sin(Time.unscaledTime * speed) + 1) / 2;
            target.color = new Color(c.r, c.g, c.b, Mathf.Lerp(min, max, k));
        }
    }
}
