using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Caixa de diálogo estilo RPG (ADR-0038): retrato, nome de quem fala e texto que aparece letra a letra.
    /// Clique ou tecla mostra a fala inteira na hora; nada depende de tempo para ler. Fica sobre a área de
    /// retorno da barra inferior, deixando o ENCERRAR DIA e o quadro livres.
    /// </summary>
    public class DialogueBox : MonoBehaviour, IPointerClickHandler
    {
        Image portrait;
        Text speaker, body, task;
        Ui.UiButton next;
        RectTransform clipboard;
        string[] lines = new string[0];
        string pendingTask;
        int line;
        float shown;
        bool typing;
        Action onFinished;

        public RectTransform Rect { get; private set; }
        public bool IsTyping => typing;

        public static DialogueBox Create(Transform parent, float rightInset, float height)
        {
            var rt = Ui.Rect("Dialogue", parent);
            rt.HBand(false, 0, height, 0, rightInset);
            var d = rt.gameObject.AddComponent<DialogueBox>();
            d.Build(rt);
            return d;
        }

        void Build(RectTransform rt)
        {
            Rect = rt;
            var bg = Ui.Box("Bg", rt, Theme.PanelRaised, raycast: true);
            bg.rectTransform.Fill();
            Ui.Box("Rule", rt, Theme.Safety).rectTransform.HBand(true, 0, 4);

            var frame = Ui.Box("PortraitFrame", rt, Theme.Floor).rectTransform;
            frame.Place(new Vector2(0, 0.5f), new Vector2(Theme.Gutter, 0), new Vector2(112, 112));
            portrait = Ui.Rect("Portrait", frame).gameObject.AddComponent<Image>();
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;
            portrait.rectTransform.Fill(8);
            // Marca do mentor: prancheta com um mini quadro Kanban (personagens.md).
            clipboard = BuildClipboard(frame);

            speaker = Ui.Label("Speaker", rt, "", Theme.MonoBold, 15, Theme.Safety);
            speaker.rectTransform.HBand(true, 16, 20, 160, 220);
            body = Ui.Label("Body", rt, "", Theme.Body, 21, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            body.lineSpacing = 1.15f;
            body.rectTransform.Anchor(0, 0, 1, 1, 160, 40, 220, 42);
            task = Ui.Label("Task", rt, "", Theme.MonoBold, 15, Theme.Safety);
            task.rectTransform.HBand(false, 14, 22, 160, 220);

            next = Ui.Button("DialogueNext", rt, GameText.Get("comum.dialogue_box.continuar"), Ui.ButtonStyle.Primary, Next, 22);
            next.Rect.Place(new Vector2(1, 0.5f), new Vector2(-Theme.Gutter, 0), new Vector2(180, 56));
        }

        static RectTransform BuildClipboard(RectTransform frame)
        {
            var board = Ui.Box("Clipboard", frame, Theme.Paper).rectTransform;
            board.Place(new Vector2(1, 0), new Vector2(10, -6), new Vector2(34, 42));
            Ui.Box("Clip", board, Theme.Steel).rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0, 3), new Vector2(14, 6));
            for (int i = 0; i < 3; i++)
            {
                var col = Ui.Box("Col" + i, board, Theme.Rule).rectTransform;
                col.Place(new Vector2(0, 0), new Vector2(4 + i * 9, 5), new Vector2(7, 26));
                Ui.Box("Card", col, i == 2 ? Theme.Ok : Theme.Safety).rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0, -3), new Vector2(5, 5));
            }
            return board;
        }

        /// <summary>
        /// Mostra as falas. Com <paramref name="taskText"/>, a última fala fica na tela com a tarefa e sem botão
        /// (o jogo avança quando o jogador faz a ação); sem tarefa, o botão CONTINUAR chama <paramref name="finished"/>.
        /// </summary>
        public void Say(string who, Sprite face, bool isMentor, string[] text, string taskText, Action finished)
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            speaker.text = who;
            portrait.sprite = face;
            clipboard.gameObject.SetActive(isMentor);
            lines = text ?? new string[0];
            task.text = "";
            pendingTask = taskText;
            onFinished = finished;
            line = 0;
            StartLine();
            Tween.Pop(Rect, 1.01f, 0.2f);
        }

        public void Hide() => gameObject.SetActive(false);

        public void OnPointerClick(PointerEventData e) => Skip();

        void Update()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (typing && keyboard != null && keyboard.anyKey.wasPressedThisFrame) Skip();
            if (!typing) return;

            float speed = Core.OptionsStore.Current.CharsPerSecond;
            if (speed <= 0)
            {
                Skip();
                return;
            }

            shown += Time.unscaledDeltaTime * speed;
            string full = lines.Length > 0 ? lines[line] : "";
            int n = Mathf.Min(full.Length, Mathf.FloorToInt(shown));
            body.text = full.Substring(0, n);
            if (n >= full.Length) EndLine();
        }

        void StartLine()
        {
            shown = 0;
            typing = true;
            body.text = "";
            next.Rect.gameObject.SetActive(false);
        }

        /// <summary>Clique na caixa: completa a fala que está aparecendo.</summary>
        void Skip()
        {
            if (!typing) return;

            shown = float.MaxValue;
            body.text = lines.Length > 0 ? lines[line] : "";
            EndLine();
        }

        void EndLine()
        {
            typing = false;
            bool last = line >= lines.Length - 1;
            bool waitsForAction = last && !string.IsNullOrEmpty(pendingTask);
            next.Rect.gameObject.SetActive(!waitsForAction);
            next.Label.text = last ? GameText.Get("comum.dialogue_box.continuar") : GameText.Get("comum.dialogue_box.proximo");
            if (waitsForAction) task.text = (GameText.Get("comum.dialogue_box.faca_agora") + " ") + pendingTask.ToUpperInvariant();
        }

        void Next()
        {
            if (typing)
            {
                Skip();
                return;
            }
            if (line < lines.Length - 1)
            {
                line++;
                StartLine();
                return;
            }
            onFinished?.Invoke();
        }

        /// <summary>Fala do mentor no Tutorial.</summary>
        public void Mentor(TutorialStep step, Action finished) =>
            Say(Speakers.Mentor, Crew.MentorHead(), true, step.lines, step.goal == TutorialGoal.Continue ? null : step.task, finished);
    }
}
