using System;
using System.Collections;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Tour guiado do mentor (ADR-0075). O fundo fica desfocado e escurecido, a parte que o Téo cita fica nítida, com uma
    /// moldura pulsando. Num passo de clique, só o destaque recebe o clique; quando o painel abre, ele vira o destaque e o
    /// Téo detalha a mecânica. No fim do passo, o painel fecha. "PULAR" encerra o tour e conta como visto.
    /// </summary>
    public class MentorTour : MonoBehaviour
    {
        const float Pad = 12, FrameW = 4, DialogueH = 170;
        const int Downscale = 4;

        static MentorTour running;

        Transform screen;
        RectTransform root, hole, frame, dialogueRect;
        RawImage[] blur = new RawImage[4];
        Image[] edges = new Image[4];
        DialogueBox dialogue;
        Canvas canvas;
        RenderTexture blurred;
        RectTransform target;
        readonly List<RectTransform> targets = new List<RectTransform>();
        MentorTopic topic;
        Action finished;
        int stepIndex;
        bool waitingPanel, inDetails, dialogueOnTop, dirty = true;
        Image holeBlock;
        Button clickTarget;
        float clickedAt = -1;

        /// <summary>Há um tour na tela.</summary>
        public static bool IsRunning => running != null;

        /// <summary>O tour na tela (para testes).</summary>
        public static MentorTour Current => running;

        public int Step => stepIndex;

        /// <summary>Começa o tour do tópico sobre a tela; <paramref name="done"/> roda ao fim ou ao pular.</summary>
        public static void Run(Transform screenRoot, MentorTopic topic, Action done)
        {
            if (running != null || topic == null) return;

            var canvas = Ui.CreateCanvas("MentorTour", 900);
            var tour = canvas.gameObject.AddComponent<MentorTour>();
            tour.Build(canvas, screenRoot, topic, done);
            running = tour;
        }

        /// <summary>Fecha o tour sem marcar nada (a tela saiu).</summary>
        public static void Cancel()
        {
            if (running != null) Destroy(running.gameObject);
            running = null;
        }

        void Build(Canvas c, Transform screenRoot, MentorTopic t, Action done)
        {
            canvas = c;
            screen = screenRoot;
            topic = t;
            finished = done;
            root = (RectTransform)c.transform;

            // Quatro pedaços do fundo desfocado em volta do destaque: o buraco do meio não pega clique nem cobre a tela.
            for (int i = 0; i < 4; i++)
            {
                blur[i] = Ui.Rect("Blur" + i, root).gameObject.AddComponent<RawImage>();
                blur[i].color = new Color(0.12f, 0.13f, 0.15f, 0.88f);
                blur[i].raycastTarget = true;
            }
            // Na fala, o destaque só se mostra; no passo de clique e nos detalhes, o clique passa para a tela.
            holeBlock = Ui.Box("Spotlight", root, new Color(0, 0, 0, 0), raycast: true);
            hole = holeBlock.rectTransform;
            frame = Ui.Rect("Frame", root);
            for (int i = 0; i < 4; i++)
            {
                edges[i] = Ui.Box("Edge" + i, frame, Theme.Safety);
                edges[i].raycastTarget = false;
            }
            edges[0].rectTransform.HBand(true, -FrameW, FrameW, -FrameW, -FrameW);
            edges[1].rectTransform.HBand(false, -FrameW, FrameW, -FrameW, -FrameW);
            edges[2].rectTransform.VBand(true, -FrameW, FrameW);
            edges[3].rectTransform.VBand(false, -FrameW, FrameW);

            dialogue = DialogueBox.Create(root, 0, DialogueH);
            dialogueRect = dialogue.Rect;
            var skip = Ui.Button("TourSkip", root, "PULAR", Ui.ButtonStyle.Ghost, Finish, 18);
            skip.Rect.Place(new Vector2(1, 1), new Vector2(-24, -20), new Vector2(120, 44));

            StartCoroutine(Begin());
        }

        IEnumerator Begin()
        {
            // Um quadro para a tela terminar o layout antes de achar os alvos.
            yield return null;
            ShowStep();
        }

        void OnDestroy()
        {
            Unlisten();
            if (blurred != null) blurred.Release();
            if (running == this) running = null;
        }

        // ---- Passos -------------------------------------------------------------------------------

        MentorStep CurrentStep => topic.Steps[stepIndex];

        void ShowStep()
        {
            var step = CurrentStep;
            Unlisten();
            target = Aim(step.Target);
            waitingPanel = step.WaitsForClick;
            if (waitingPanel && target != null && (clickTarget = target.GetComponent<Button>()) != null) clickTarget.onClick.AddListener(OnTargetClicked);
            inDetails = false;
            if (dirty) StartCoroutine(Recapture());
            dirty = false;
            dialogue.Say(Speakers.Mentor, Crew.MentorHead(), true, new[] { step.Text }, step.WaitsForClick ? step.Task : null, NextStep);
        }

        void NextStep()
        {
            stepIndex++;
            if (stepIndex >= topic.Steps.Length)
            {
                Finish();
                return;
            }
            ShowStep();
        }

        /// <summary>O painel do passo abriu: ele vira o destaque e o Téo detalha.</summary>
        void ShowDetails()
        {
            var step = CurrentStep;
            Unlisten();
            waitingPanel = false;
            inDetails = true;
            dirty = true;
            target = Aim(step.Panel);
            StartCoroutine(Recapture());
            if (step.Details.Length == 0)
            {
                ClosePanel();
                NextStep();
                return;
            }
            dialogue.Say(Speakers.Mentor, Crew.MentorHead(), true, step.Details, null, () =>
            {
                ClosePanel();
                NextStep();
            });
        }

        void OnTargetClicked() => clickedAt = Time.unscaledTime;

        void Unlisten()
        {
            if (clickTarget != null) clickTarget.onClick.RemoveListener(OnTargetClicked);
            clickTarget = null;
            clickedAt = -1;
        }

        void ClosePanel()
        {
            var close = Find(CurrentStep.Close);
            var button = close != null ? close.GetComponent<Button>() : null;
            if (button != null && close.gameObject.activeInHierarchy) button.onClick.Invoke();
        }

        void Finish()
        {
            var done = finished;
            finished = null;
            Destroy(gameObject);
            running = null;
            done?.Invoke();
        }

        void Update()
        {
            if (screen == null)
            {
                Cancel();
                return;
            }
            if (waitingPanel)
            {
                var panel = Find(CurrentStep.Panel);
                bool opened = panel != null && panel.gameObject.activeInHierarchy;
                // O clique que não abre o painel (ele pode estar travado agora) não prende o tour: os detalhes vêm assim mesmo.
                if (opened || (clickedAt >= 0 && Time.unscaledTime - clickedAt > 0.6f)) ShowDetails();
            }
            Layout();
        }

        // ---- Destaque -----------------------------------------------------------------------------

        /// <summary>Recorta o desfoque em volta do alvo, põe a moldura e tira a caixa de diálogo de cima dele.</summary>
        void Layout()
        {
            var r = root.rect;
            Rect spot = new Rect(r.center, Vector2.zero);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            var corners = new Vector3[4];
            foreach (var t in targets)
            {
                if (t == null || !t.gameObject.activeInHierarchy) continue;
                t.GetWorldCorners(corners);
                min = Vector2.Min(min, root.InverseTransformPoint(corners[0]));
                max = Vector2.Max(max, root.InverseTransformPoint(corners[2]));
            }
            bool has = min.x <= max.x;
            if (has)
            {
                spot = Rect.MinMaxRect(Mathf.Max(r.xMin, min.x - Pad), Mathf.Max(r.yMin, min.y - Pad), Mathf.Min(r.xMax, max.x + Pad), Mathf.Min(r.yMax, max.y + Pad));
            }

            Piece(0, Rect.MinMaxRect(r.xMin, spot.yMax, r.xMax, r.yMax));
            Piece(1, Rect.MinMaxRect(r.xMin, r.yMin, r.xMax, spot.yMin));
            Piece(2, Rect.MinMaxRect(r.xMin, spot.yMin, spot.xMin, spot.yMax));
            Piece(3, Rect.MinMaxRect(spot.xMax, spot.yMin, r.xMax, spot.yMax));
            Place(hole, spot);
            Place(frame, spot);
            frame.gameObject.SetActive(has);
            holeBlock.raycastTarget = !(waitingPanel || inDetails);
            float pulse = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 4f);
            foreach (var e in edges) e.color = new Color(Theme.Safety.r, Theme.Safety.g, Theme.Safety.b, pulse);

            // A caixa de diálogo vai para cima quando o destaque está na faixa de baixo da tela.
            bool top = has && spot.yMin < r.yMin + DialogueH + 20 && spot.height < r.height * 0.7f;
            if (top != dialogueOnTop)
            {
                dialogueOnTop = top;
                dialogueRect.HBand(top, top ? 70 : 0, DialogueH, 0, 0);
            }
        }

        void Piece(int i, Rect area)
        {
            var img = blur[i];
            img.gameObject.SetActive(area.width > 0.5f && area.height > 0.5f);
            Place(img.rectTransform, area);
            var r = root.rect;
            img.uvRect = new Rect((area.xMin - r.xMin) / r.width, (area.yMin - r.yMin) / r.height, area.width / r.width, area.height / r.height);
        }

        void Place(RectTransform rt, Rect area)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = area.center;
            rt.sizeDelta = area.size;
        }

        /// <summary>
        /// Tira uma foto da tela sem o tour, reduz e amplia de novo (filtro bilinear) para virar desfoque. Sem a foto
        /// (plataforma que não captura), o fundo fica só escurecido.
        /// </summary>
        IEnumerator Recapture()
        {
            canvas.enabled = false;
            yield return new WaitForEndOfFrame();
            Texture2D shot = null;
            try
            {
                shot = ScreenCapture.CaptureScreenshotAsTexture();
            }
            catch (Exception)
            {
                shot = null;
            }
            canvas.enabled = true;
            if (shot == null) yield break;

            int w = Mathf.Max(8, shot.width / Downscale), h = Mathf.Max(8, shot.height / Downscale);
            if (blurred == null || blurred.width != w || blurred.height != h)
            {
                if (blurred != null) blurred.Release();
                blurred = new RenderTexture(w, h, 0) { filterMode = FilterMode.Bilinear };
            }
            // Reduz em degraus e volta: cada passo bilinear espalha a imagem um pouco mais.
            var a = RenderTexture.GetTemporary(w / 2, h / 2, 0);
            var b = RenderTexture.GetTemporary(w / 4, h / 4, 0);
            var c = RenderTexture.GetTemporary(w / 8, h / 8, 0);
            a.filterMode = b.filterMode = c.filterMode = FilterMode.Bilinear;
            Graphics.Blit(shot, blurred);
            Graphics.Blit(blurred, a);
            Graphics.Blit(a, b);
            Graphics.Blit(b, c);
            Graphics.Blit(c, b);
            Graphics.Blit(b, a);
            Graphics.Blit(a, blurred);
            RenderTexture.ReleaseTemporary(a);
            RenderTexture.ReleaseTemporary(b);
            RenderTexture.ReleaseTemporary(c);
            Destroy(shot);

            foreach (var img in blur)
            {
                img.texture = blurred;
                img.color = new Color(0.62f, 0.64f, 0.68f, 1f);
            }
        }

        // ---- Alvos --------------------------------------------------------------------------------

        /// <summary>Mira o destaque: o alvo do caminho e, com "*", todos os irmãos que casam (a equipe inteira, por exemplo).</summary>
        RectTransform Aim(string path)
        {
            targets.Clear();
            var first = Find(path);
            if (first == null) return null;

            targets.Add(first);
            if (path.EndsWith("*") && first.parent != null)
            {
                string key = path.Substring(path.LastIndexOf('/') + 1).TrimEnd('*');
                foreach (Transform s in first.parent)
                    if (s != first && s.name.StartsWith(key) && s.gameObject.activeInHierarchy && s is RectTransform r) targets.Add(r);
            }
            return first;
        }

        /// <summary>Acha o alvo pelo caminho: o primeiro nome em qualquer nível da tela, o resto abaixo dele; "*" no fim casa o começo.</summary>
        RectTransform Find(string path)
        {
            if (string.IsNullOrEmpty(path) || screen == null) return null;

            var parts = path.Split('/');
            var first = Search(screen, parts[0]);
            if (first == null) return null;

            Transform t = first;
            for (int i = 1; i < parts.Length && t != null; i++) t = t.Find(parts[i]);
            return t as RectTransform;
        }

        static Transform Search(Transform parent, string name)
        {
            bool prefix = name.EndsWith("*");
            string key = prefix ? name.Substring(0, name.Length - 1) : name;
            foreach (Transform child in parent)
            {
                if (prefix ? child.name.StartsWith(key) && child.gameObject.activeInHierarchy : child.name == key) return child;

                var found = Search(child, name);
                if (found != null) return found;
            }
            return null;
        }
    }
}
