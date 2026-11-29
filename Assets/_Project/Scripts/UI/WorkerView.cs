using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Um integrante da equipe na tela: boneco animado, nome e o que está fazendo.
    /// No modo com equipe pode ser clicado (escolher quem realocar) e mostra a seleção.
    /// </summary>
    public class WorkerView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public RectTransform Rect { get; private set; }
        public int Member { get; private set; }
        /// <summary>Área da pessoa, para a roupa (ADR-0080); sem área, roupa lisa.</summary>
        public Skill? Area { get; private set; }

        /// <summary>Clique no boneco; só chega quando <see cref="SetClickable"/> está ligado.</summary>
        public event Action Clicked;
        public event Action<WorkerView, bool> Hovered;

        Image figure, hitArea, selection, staminaBar, staffTint;
        Text nameLabel, stateLabel;
        bool staffCueHovered;
        Pose pose = Pose.Idle;
        int frame = -1;
        float clock;
        bool posed, held;
        bool ambientCoffee;
        float coffeeInterval, coffeeOffset;
        Pose renderedPose;

        public void AllowAmbientCoffee(bool on)
        {
            ambientCoffee = on;
            if (!on || coffeeInterval > 0) return;
            coffeeInterval = UnityEngine.Random.Range(17f, 28f);
            coffeeOffset = UnityEngine.Random.Range(0f, coffeeInterval);
        }

        /// <param name="scale">Pixels de tela por pixel do desenho.</param>
        public static WorkerView Create(Transform parent, int member, int scale, bool labels, Skill? area = null)
        {
            var rt = Ui.Rect("Worker " + Crew.Name(member), parent);
            float h = Crew.H * scale + (labels ? 52 : 0);
            rt.sizeDelta = new Vector2(Mathf.Max(Crew.W * scale, 96), h);
            var v = rt.gameObject.AddComponent<WorkerView>();
            v.Area = area;
            v.Build(rt, member, scale, labels);
            return v;
        }

        void Build(RectTransform rt, int member, int scale, bool labels)
        {
            Rect = rt;
            Member = member;
            // Cada um começa a animação num ponto diferente, para a equipe não piscar em coro.
            clock = (member * 0.37f) % 1f;

            hitArea = rt.gameObject.AddComponent<Image>();
            hitArea.color = new Color(1, 1, 1, 0);
            hitArea.raycastTarget = false;
            selection = Ui.Box("Selection", rt, Theme.Safety);
            selection.rectTransform.HBand(false, 0, 3);
            selection.gameObject.SetActive(false);

            var fr = Ui.Rect("Figure", rt);
            fr.Place(new Vector2(0.5f, 1), Vector2.zero, new Vector2(Crew.W * scale, Crew.H * scale));
            figure = fr.gameObject.AddComponent<Image>();
            figure.raycastTarget = false;
            if (labels)
            {
                nameLabel = Ui.Label("Name", rt, Crew.Name(member), Theme.MonoBold, 12, Theme.Text, TextAnchor.MiddleCenter);
                nameLabel.rectTransform.HBand(false, 26, 26, -14, -14);
                stateLabel = Ui.Label("State", rt, "", Theme.Mono, 12, Theme.TextMuted, TextAnchor.MiddleCenter);
                stateLabel.rectTransform.HBand(false, 0, 26, -14, -14);
                FitLabels();
            }
            Apply();
        }

        /// <summary>Muda a pose; o boneco dá um pulinho quando o estado muda.</summary>
        public void Set(Pose p, string state, Color stateColor)
        {
            if (stateLabel != null)
            {
                stateLabel.text = state;
                stateLabel.color = stateColor;
            }
            if (posed && p == pose) return;

            bool changed = posed;
            pose = p;
            posed = true;
            frame = -1;
            Apply();
            if (changed) Tween.Pop(figure.transform, 1.15f, 0.25f);
        }

        public void SetName(string text)
        {
            if (nameLabel != null) nameLabel.text = text;
        }

        public void FitLabelsToSlot()
        {
            nameLabel.rectTransform.HBand(false, 26, 26, 0, 0);
            stateLabel.rectTransform.HBand(false, 0, 26, 0, 0);
            // Slot estreito (equipe grande no quadro): a fonte de texto é mais estreita que a mono e cabe mais letras.
            nameLabel.font = Theme.BodyBold;
            stateLabel.font = Theme.Body;
        }

        /// <summary>Nome e estado encolhem até caber na largura da mesa, em vez de vazar para a mesa do lado.</summary>
        void FitLabels()
        {
            foreach (var label in new[] { nameLabel, stateLabel })
            {
                label.horizontalOverflow = HorizontalWrapMode.Wrap;
                label.verticalOverflow = VerticalWrapMode.Truncate;
                label.resizeTextForBestFit = true;
                label.resizeTextMinSize = Ui.MinFont - 3;
                label.resizeTextMaxSize = Ui.MinCaption;
            }
        }

        public void SetClickable(bool on) => hitArea.raycastTarget = on;

        /// <summary>Barra curta de energia sob o boneco (ADR-0063, beta.76); só no modo com equipe.</summary>
        public void SetWellbeing(int stamina)
        {
            if (staminaBar == null) staminaBar = MiniBar("Stamina", nameLabel != null ? 53 : 0);
            staminaBar.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(stamina / 100f), 1);
            staminaBar.color = StaminaColor(stamina);
        }

        Image MiniBar(string name, float bottom)
        {
            var bg = Ui.Box(name, Rect, Theme.Rule).rectTransform;
            bg.HBand(false, bottom, 3, Rect.sizeDelta.x * 0.2f, Rect.sizeDelta.x * 0.2f);
            var fill = Ui.Box("Fill", bg, Theme.Ok);
            fill.rectTransform.Fill();
            return fill;
        }

        /// <summary>Verde descansado, amarelo cansado, vermelho exausto.</summary>
        public static Color StaminaColor(int stamina) =>
            stamina < TeamState.ExhaustedBelow ? Theme.Error : stamina < TeamState.TiredBelow ? Theme.Partial : Theme.Ok;


        public void SetSelected(bool on)
        {
            selection.gameObject.SetActive(on);
            if (nameLabel != null) nameLabel.color = on ? Theme.Safety : Theme.Text;
        }

        public void SetStaffCue(string hint, bool eligible, bool current)
        {
            if (eligible && staffTint == null)
            {
                staffTint = Ui.Box("EligibleStaff", figure.transform, Color.clear);
                staffTint.rectTransform.Fill(-5);
                staffTint.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
                var frame = staffTint.transform;
                Ui.Box("Top", frame, Theme.Safety).rectTransform.HBand(true, 0, 2);
                Ui.Box("Bottom", frame, Theme.Safety).rectTransform.HBand(false, 0, 2);
                Ui.Box("Left", frame, Theme.Safety).rectTransform.VBand(true, 0, 2);
                Ui.Box("Right", frame, Theme.Safety).rectTransform.VBand(false, 0, 2);
            }
            if (staffTint != null && staffTint.gameObject.activeSelf != eligible)
            {
                if (!eligible) HoverStaff(false);
                staffTint.gameObject.SetActive(eligible);
                if (eligible && !Core.OptionsStore.Current.reduceMotion) Pulse();
            }
            SetSelected(eligible);
            if (hint == null || stateLabel == null) return;
            stateLabel.text = hint;
            stateLabel.color = current ? Theme.Ok : eligible ? Theme.Safety : Theme.TextMuted;
        }

        public void HoverStaff(bool hovered)
        {
            if (staffTint == null || !staffTint.gameObject.activeSelf || staffCueHovered == hovered) return;
            staffCueHovered = hovered;
            foreach (Transform edge in staffTint.transform)
                edge.GetComponent<Image>().color = hovered ? Theme.Text : Theme.Safety;
            staffTint.color = hovered ? new Color(Theme.Safety.r, Theme.Safety.g, Theme.Safety.b, 0.18f) : Color.clear;
            if (hovered) Pulse();
        }

        public void Pulse() => Tween.Pop(figure.transform, 1.1f, 0.22f);

        /// <summary>
        /// Texto que sobe da cabeça e some (ADR-0065), como o "+10 XP" do fim do dia. Com "reduzir movimento",
        /// aparece parado e some do mesmo jeito.
        /// </summary>
        public void FloatText(string text, Color color, float delay = 0f, int size = 16)
        {
            var label = Ui.Label("Float", Rect, text, Theme.Display, size, color, TextAnchor.MiddleCenter);
            label.raycastTarget = false;
            var rt = label.rectTransform;
            rt.Place(new Vector2(0.5f, 1), new Vector2(0, 14), new Vector2(220, 26));
            var outline = label.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.7f);
            label.color = new Color(color.r, color.g, color.b, 0);
            float rise = Core.OptionsStore.Current.reduceMotion ? 0f : 34f;
            var start = rt.anchoredPosition;
            Tween.Run(label, 1, 1.4f, Ease.Linear, k =>
            {
                rt.anchoredPosition = start + new Vector2(0, rise * Tween.Apply(Ease.OutCubic, k));
                float alpha = k < 0.15f ? k / 0.15f : k > 0.7f ? (1 - k) / 0.3f : 1f;
                label.color = new Color(color.r, color.g, color.b, alpha);
            }, () => Destroy(label.gameObject), delay);
        }

        /// <summary>Para a animação no quadro 1 (de pé, pernas juntas, para quem anda) ou solta de novo.</summary>
        public void Hold(bool on)
        {
            held = on;
            if (!on) return;

            clock = 0;
            frame = -1;
            figure.sprite = Crew.Get(Member, pose, 1, Area);
        }

        public void OnPointerClick(PointerEventData e) => Clicked?.Invoke();
        public void OnPointerEnter(PointerEventData e) => Hovered?.Invoke(this, true);
        public void OnPointerExit(PointerEventData e) => Hovered?.Invoke(this, false);

        void OnDisable() => Hovered?.Invoke(this, false);

        void Update()
        {
            if (held) return;

            clock += Time.unscaledDeltaTime;
            Apply();
        }

        void Apply()
        {
            bool staticPose = Core.OptionsStore.Current.reduceMotion;
            float sipClock = ambientCoffee ? (clock + coffeeOffset) % coffeeInterval : 0;
            var visible = !staticPose && ambientCoffee && sipClock < 1.3f
                && (pose == Pose.Work || pose == Pose.AiWork || pose == Pose.Idle) ? Pose.Coffee : pose;
            int f = staticPose ? 0 : Crew.FrameAt(visible, visible == Pose.Coffee ? sipClock : clock);
            if (f == frame && visible == renderedPose) return;

            renderedPose = visible;
            frame = f;
            figure.sprite = Crew.Get(Member, visible, f, Area);
            figure.color = pose == Pose.Absent ? new Color(1, 1, 1, 0.7f) : Color.white;
        }
    }
}
