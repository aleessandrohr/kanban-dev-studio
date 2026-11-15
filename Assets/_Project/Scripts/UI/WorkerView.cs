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
    public class WorkerView : MonoBehaviour, IPointerClickHandler
    {
        public RectTransform Rect { get; private set; }
        public int Member { get; private set; }

        /// <summary>Clique no boneco; só chega quando <see cref="SetClickable"/> está ligado.</summary>
        public event Action Clicked;

        Image figure, hitArea, selection, staminaBar;
        Text nameLabel, stateLabel;
        Pose pose = Pose.Idle;
        int frame = -1;
        float clock;
        bool posed, held;

        /// <param name="scale">Pixels de tela por pixel do desenho.</param>
        public static WorkerView Create(Transform parent, int member, int scale, bool labels)
        {
            var rt = Ui.Rect("Worker " + Crew.Name(member), parent);
            float h = Crew.H * scale + (labels ? 34 : 0);
            rt.sizeDelta = new Vector2(Mathf.Max(Crew.W * scale, 96), h);
            var v = rt.gameObject.AddComponent<WorkerView>();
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
                nameLabel.rectTransform.HBand(false, 16, 16);
                stateLabel = Ui.Label("State", rt, "", Theme.Mono, 12, Theme.TextMuted, TextAnchor.MiddleCenter);
                stateLabel.rectTransform.HBand(false, 0, 16);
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

        public void SetClickable(bool on) => hitArea.raycastTarget = on;

        /// <summary>Barra curta de stamina sob o boneco (ADR-0033); só aparece no modo com equipe.</summary>
        public void SetStamina(int stamina)
        {
            if (staminaBar == null)
            {
                var bg = Ui.Box("Stamina", Rect, Theme.Rule).rectTransform;
                bg.HBand(false, nameLabel != null ? 32 : 0, 3, Rect.sizeDelta.x * 0.2f, Rect.sizeDelta.x * 0.2f);
                staminaBar = Ui.Box("Fill", bg, Theme.Ok);
                staminaBar.rectTransform.Fill();
            }
            float f = Mathf.Clamp01(stamina / 100f);
            staminaBar.rectTransform.anchorMax = new Vector2(f, 1);
            staminaBar.color = StaminaColor(stamina);
        }

        /// <summary>Verde descansado, amarelo cansado, vermelho exausto.</summary>
        public static Color StaminaColor(int stamina) =>
            stamina < TeamState.ExhaustedBelow ? Theme.Error : stamina < TeamState.TiredBelow ? Theme.Partial : Theme.Ok;

        public void SetSelected(bool on)
        {
            selection.gameObject.SetActive(on);
            if (nameLabel != null) nameLabel.color = on ? Theme.Safety : Theme.Text;
        }

        public void Pulse() => Tween.Pop(figure.transform, 1.1f, 0.22f);

        /// <summary>Para a animação no quadro 1 (de pé, pernas juntas, para quem anda) ou solta de novo.</summary>
        public void Hold(bool on)
        {
            held = on;
            if (!on) return;

            clock = 0;
            frame = -1;
            figure.sprite = Crew.Get(Member, pose, 1);
        }

        public void OnPointerClick(PointerEventData e) => Clicked?.Invoke();

        void Update()
        {
            if (held) return;

            clock += Time.unscaledDeltaTime;
            Apply();
        }

        void Apply()
        {
            int f = Crew.FrameAt(pose, clock);
            if (f == frame) return;

            frame = f;
            figure.sprite = Crew.Get(Member, pose, f);
            figure.color = pose == Pose.Absent ? new Color(1, 1, 1, 0.7f) : Color.white;
        }
    }
}
