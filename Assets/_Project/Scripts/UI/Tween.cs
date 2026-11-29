using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    public enum Ease { Linear, OutQuad, InQuad, OutBack, OutCubic }

    /// <summary>
    /// Tweens mínimos com easing (GAME_STANDARD §5.2: nada linear). PrimeTween ficou de fora para não
    /// depender de registro externo de pacotes; ver DECISIONS (KF-004).
    /// </summary>
    public class Tween : MonoBehaviour
    {
        static Tween runner;
        readonly Dictionary<(UnityEngine.Object, int), Coroutine> running = new Dictionary<(UnityEngine.Object, int), Coroutine>();

        static Tween Runner
        {
            get
            {
                if (runner == null)
                {
                    var go = new GameObject("Tween");
                    runner = go.AddComponent<Tween>();
                }
                return runner;
            }
        }

        public static float Apply(Ease ease, float t)
        {
            switch (ease)
            {
                case Ease.OutQuad: return 1 - (1 - t) * (1 - t);
                case Ease.InQuad: return t * t;
                case Ease.OutCubic: return 1 - Mathf.Pow(1 - t, 3);
                case Ease.OutBack:
                {
                    const float c1 = 1.70158f, c3 = c1 + 1;
                    return 1 + c3 * Mathf.Pow(t - 1, 3) + c1 * Mathf.Pow(t - 1, 2);
                }
                default: return t;
            }
        }

        /// <summary>Executa um tween por chave (objeto + canal). Um novo tween no mesmo canal cancela o anterior.</summary>
        public static void Run(UnityEngine.Object owner, int channel, float duration, Ease ease, Action<float> step, Action done = null, float delay = 0f)
        {
            if (owner == null) return;
            var key = (owner, channel);
            var r = Runner;
            if (r.running.TryGetValue(key, out var co) && co != null) r.StopCoroutine(co);
            r.running[key] = r.StartCoroutine(r.Play(key, owner, duration, ease, step, done, delay));
        }

        IEnumerator Play((UnityEngine.Object, int) key, UnityEngine.Object owner, float duration, Ease ease, Action<float> step, Action done, float delay)
        {
            if (delay > 0) yield return new WaitForSecondsRealtime(delay);
            float t = 0;
            while (t < duration)
            {
                if (owner == null) { running.Remove(key); yield break; }
                step(Apply(ease, t / duration));
                t += Time.unscaledDeltaTime;
                yield return null;
            }
            if (owner != null) step(1f);
            running.Remove(key);
            done?.Invoke();
        }

        /// <summary>Opção "reduzir movimento": sem pulinhos, tremidas nem contagens animadas.</summary>
        static bool ReduceMotion => Core.OptionsStore.Current.reduceMotion;

        const int ChMove = 1, ChScale = 2, ChColor = 3, ChShake = 4, ChAlpha = 5, ChValue = 6;

        /// <summary>Deslocamento que a tremida em curso somou à posição de cada objeto.</summary>
        static readonly Dictionary<RectTransform, Vector2> shakeOffsets = new Dictionary<RectTransform, Vector2>();

        static bool IsRunning(UnityEngine.Object owner, int channel) =>
            runner != null && runner.running.TryGetValue((owner, channel), out var co) && co != null;

        /// <summary>Há um Move em curso no objeto.</summary>
        public static bool IsMoving(RectTransform rt) => IsRunning(rt, ChMove);

        public static void StopPosition(RectTransform rt)
        {
            StopShake(rt);
            if (runner != null && runner.running.TryGetValue((rt, ChMove), out var move) && move != null)
                runner.StopCoroutine(move);
            runner?.running.Remove((rt, ChMove));
        }

        /// <summary>Para a tremida e tira o deslocamento dela da posição (beta.71).</summary>
        static void StopShake(RectTransform rt)
        {
            if (runner != null && runner.running.TryGetValue((rt, ChShake), out var co) && co != null) runner.StopCoroutine(co);
            runner?.running.Remove((rt, ChShake));
            if (shakeOffsets.TryGetValue(rt, out var offset)) rt.anchoredPosition -= offset;
            shakeOffsets.Remove(rt);
        }

        /// <summary>
        /// Leva o objeto até <paramref name="to"/>. Uma tremida em curso para antes (beta.71): ela guardava a posição de
        /// partida e, no fim, devolvia o cartão para lá, escondendo-o atrás de outro até a próxima mudança de vaga.
        /// </summary>
        public static void Move(RectTransform rt, Vector2 to, float duration, Ease ease = Ease.OutCubic, Action done = null)
        {
            StopShake(rt);
            var from = rt.anchoredPosition;
            Run(rt, ChMove, duration, ease, k => rt.anchoredPosition = Vector2.LerpUnclamped(from, to, k), done);
        }

        public static void Scale(Transform tr, float to, float duration, Ease ease = Ease.OutBack, float delay = 0f)
        {
            var from = tr.localScale;
            var target = Vector3.one * to;
            Run(tr, ChScale, duration, ease, k => tr.localScale = Vector3.LerpUnclamped(from, target, k), null, delay);
        }

        /// <summary>Pop: escala até <paramref name="peak"/> e volta a 1.</summary>
        public static void Pop(Transform tr, float peak = 1.08f, float duration = 0.22f)
        {
            if (ReduceMotion) return;

            Run(tr, ChScale, duration, Ease.Linear, k =>
            {
                float s = k < 0.4f ? Mathf.Lerp(1f, peak, Apply(Ease.OutQuad, k / 0.4f)) : Mathf.Lerp(peak, 1f, Apply(Ease.OutQuad, (k - 0.4f) / 0.6f));
                tr.localScale = Vector3.one * s;
            });
        }

        public static void Color(Graphic g, Color to, float duration, Ease ease = Ease.OutQuad)
        {
            var from = g.color;
            Run(g, ChColor, duration, ease, k => g.color = UnityEngine.Color.LerpUnclamped(from, to, k));
        }

        /// <summary>Pisca uma cor e volta à cor original.</summary>
        public static void Flash(Graphic g, Color flash, float duration = 0.35f)
        {
            var baseColor = g.color;
            Run(g, ChColor, duration, Ease.Linear, k => g.color = UnityEngine.Color.Lerp(flash, baseColor, Apply(Ease.OutQuad, k)));
        }

        /// <summary>Tremida horizontal curta, usada em erro.</summary>
        public static void Shake(RectTransform rt, float amplitude = 10f, float duration = 0.28f)
        {
            // Em movimento, a tremida brigaria com o Move pela mesma posição.
            if (ReduceMotion || rt == null || IsRunning(rt, ChMove)) return;

            StopShake(rt);
            Run(rt, ChShake, duration, Ease.Linear, k =>
            {
                float damp = 1 - k;
                var offset = new Vector2(Mathf.Sin(k * Mathf.PI * 7) * amplitude * damp, 0);
                shakeOffsets.TryGetValue(rt, out var last);
                rt.anchoredPosition += offset - last;
                shakeOffsets[rt] = offset;
            }, () => shakeOffsets.Remove(rt));
        }

        public static void Fade(CanvasGroup g, float to, float duration, Action done = null)
        {
            float from = g.alpha;
            Run(g, ChAlpha, duration, Ease.OutQuad, k => g.alpha = Mathf.Lerp(from, to, k), done);
        }

        public static void Count(Text label, int from, int to, float duration, Func<int, string> format, float delay = 0f)
        {
            if (ReduceMotion)
            {
                label.text = format(to);
                return;
            }

            Run(label, ChValue, duration, Ease.OutCubic, k => label.text = format(Mathf.RoundToInt(Mathf.Lerp(from, to, k))), null, delay);
        }
    }
}
