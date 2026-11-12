using System.Collections;
using System.IO;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Raiz da cena 01_Menu: título, fase disponível, dificuldade, como jogar, histórico e créditos.</summary>
    public class MenuScreen : MonoBehaviour
    {
        const float Left = 160;
        const float ActionWidth = 182, ActionGap = 16;

        public PhaseConfig[] phases;

        static bool openedOffice;

        RectTransform howTo, credits;
        HistoryPanel history;
        Text phaseMeta;
        Ui.UiButton modeButton;
        readonly Ui.UiButton[] difficultyButtons = new Ui.UiButton[Difficulties.All.Length];
        readonly Image[] difficultyMarks = new Image[Difficulties.All.Length];

        void Start()
        {
            Ui.EnsureEventSystem();
            Build();
            // ?escritorio na URL (ou -escritorio) abre direto o hub da campanha. Troca de cena só depois do
            // primeiro quadro: trocar dentro do Start deixou a cena nova sem desenhar parte da UI no WebGL.
            if (GameSession.HasArg("-escritorio") && !openedOffice)
            {
                openedOffice = true;
                StartCoroutine(OpenOfficeNextFrame());
                return;
            }
            if (GameSession.AutoShotDir != null || GameSession.AutoPlay) StartCoroutine(AutoRun());
        }

        void Build()
        {
            var canvas = Ui.CreateCanvas("MenuCanvas");
            var root = (RectTransform)canvas.transform;

            BuildBackground(root);
            BuildTitle(root);
            BuildDifficulty(root);
            BuildActions(root);
            BuildPhaseCard(root);
            BuildCrew(root);
            BuildPanels(root);

            SelectDifficulty(GameSession.SelectedDifficulty);
        }

        static void BuildBackground(RectTransform root)
        {
            Ui.Box("Floor", root, Theme.Floor).rectTransform.Fill();
            var grid = Ui.Rect("Grid", root).gameObject.AddComponent<RawImage>();
            grid.texture = Sprites.GridTexture;
            grid.uvRect = new Rect(0, 0, Ui.RefWidth / 128f, Ui.RefHeight / 128f);
            grid.raycastTarget = false;
            grid.rectTransform.Fill();
        }

        static void BuildTitle(RectTransform root)
        {
            var cap = Ui.Label("Caption", root, "JOGO DIDÁTICO · ENGENHARIA DE SOFTWARE", Theme.MonoBold, 16, Theme.Safety);
            cap.rectTransform.HBand(true, 150, 24, Left, 160);
            var title = Ui.Label("Title", root, "KANBAN\nFACTORY", Theme.Display, Theme.SizeHero, Theme.Text, TextAnchor.UpperLeft);
            title.lineSpacing = 0.82f;
            title.rectTransform.HBand(true, 182, 260, Left, 160);
            var hazard = Ui.Hazard("Hazard", root);
            hazard.rectTransform.HBand(true, 458, 14, Left, 0, 0, 0.42f);
            Ui.SetHazardTiling(hazard, 640, 14);
            var sub = Ui.Label("Sub", root, "Organize a produção de um sistema real: puxe cartões, respeite o WIP e entregue no prazo.",
                Theme.Body, 24, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            sub.rectTransform.HBand(true, 496, 70, Left, 0, 0, 0.5f);
        }

        void BuildDifficulty(RectTransform root)
        {
            var diffCap = Ui.Label("DifficultyCaption", root, "DIFICULDADE", Theme.MonoBold, 14, Theme.TextMuted);
            diffCap.rectTransform.HBand(true, 572, 20, Left, 160);

            const float diffGap = 10, diffWidth = 112;
            for (int i = 0; i < Difficulties.All.Length; i++)
            {
                var d = Difficulties.All[i];
                var b = Ui.Button("Difficulty" + i, root, Difficulties.Name(d).ToUpperInvariant(), Ui.ButtonStyle.Secondary, () => SelectDifficulty(d), 22);
                b.Rect.Place(new Vector2(0, 1), new Vector2(Left + i * (diffWidth + diffGap), -596), new Vector2(diffWidth, 52));
                var mark = Ui.Box("Mark", b.Background.transform, d == Difficulty.Pesadelo ? Theme.Error : Theme.Safety);
                mark.rectTransform.HBand(false, 0, 5);
                difficultyButtons[i] = b;
                difficultyMarks[i] = mark;
            }
        }

        void BuildActions(RectTransform root)
        {
            var play = Ui.Button("Play", root, "JOGAR · FASE 1", Ui.ButtonStyle.Primary, Play, 36);
            play.Rect.Place(new Vector2(0, 1), new Vector2(Left, -664), new Vector2(380, 80));
            modeButton = Ui.Button("Mode", root, "", Ui.ButtonStyle.Secondary, ToggleMode, 22);
            modeButton.Rect.Place(new Vector2(0, 1), new Vector2(Left + 380 + ActionGap, -664), new Vector2(ActionWidth, 80));
            RefreshMode();
            var office = Ui.Button("Office", root, "ESCRITÓRIO\nCAMPANHA", Ui.ButtonStyle.Secondary, OpenOffice, 22);
            office.Rect.Place(new Vector2(0, 1), new Vector2(Left + 380 + ActionWidth + 2 * ActionGap, -664), new Vector2(ActionWidth, 80));
            office.Label.color = Theme.Safety;

            string[] labels = { "COMO JOGAR", "HISTÓRICO", "CRÉDITOS" };
            System.Action[] actions = { () => Show(howTo), ShowHistory, () => Show(credits) };
            string[] names = { "How", "History", "Credits" };
            for (int i = 0; i < labels.Length; i++)
            {
                var b = Ui.Button(names[i], root, labels[i], Ui.ButtonStyle.Secondary, actions[i], 26);
                b.Rect.Place(new Vector2(0, 1), new Vector2(Left + i * (ActionWidth + ActionGap), -760), new Vector2(ActionWidth, 56));
            }

            if (Application.platform == RuntimePlatform.WebGLPlayer) return;

            var quit = Ui.Button("Quit", root, "SAIR", Ui.ButtonStyle.Ghost, Application.Quit, 24);
            quit.Rect.Place(new Vector2(0, 1), new Vector2(Left, -832), new Vector2(120, 48));
        }

        /// <summary>Ficha da fase, à direita.</summary>
        void BuildPhaseCard(RectTransform root)
        {
            var phase = PhaseInfo();
            var card = Ui.Box("PhaseCard", root, Theme.Paper);
            card.rectTransform.Place(new Vector2(1, 1), new Vector2(-160, -200), new Vector2(560, 380));
            var shadow = Ui.Box("Shadow", root, Theme.Shadow);
            shadow.rectTransform.Place(new Vector2(1, 1), new Vector2(-152, -208), new Vector2(560, 380));
            shadow.transform.SetSiblingIndex(card.transform.GetSiblingIndex());

            var stripe = Ui.Box("Stripe", card.transform, Theme.Steel);
            stripe.rectTransform.VBand(true, 0, 10);
            var pid = Ui.Label("Id", card.transform, "ORDEM DE PRODUÇÃO · FASE 1", Theme.MonoBold, 14, Theme.InkMuted);
            pid.rectTransform.HBand(true, 28, 20, 40, 32);
            var pname = Ui.Label("Name", card.transform, phase.projectName, Theme.Display, 52, Theme.Ink);
            pname.rectTransform.HBand(true, 54, 64, 40, 32);
            phaseMeta = Ui.Label("Meta", card.transform, "", Theme.Body, 21, Theme.Ink, TextAnchor.UpperLeft, wrap: true);
            phaseMeta.lineSpacing = 1.25f;
            phaseMeta.rectTransform.HBand(true, 136, 200, 40, 32);
            var concepts = Ui.Label("Concepts", card.transform, "FLUXO · WIP · DEFINIÇÃO DE PRONTO · IMPEDIMENTOS · PRIORIZAÇÃO",
                Theme.MonoBold, 12, Theme.Steel, TextAnchor.MiddleLeft, wrap: true);
            concepts.rectTransform.HBand(false, 26, 20, 40, 32);
        }

        /// <summary>A equipe do projeto, abaixo da ficha: os mesmos bonecos que trabalham no quadro.</summary>
        void BuildCrew(RectTransform root)
        {
            var cap = Ui.Label("CrewCaption", root, "SUA EQUIPE · 3 NO DESENVOLVIMENTO, 2 NOS TESTES", Theme.MonoBold, 14, Theme.TextMuted);
            cap.rectTransform.Place(new Vector2(1, 1), new Vector2(-160, -616), new Vector2(560, 20));

            Pose[] poses = { Pose.Work, Pose.Work, Pose.Idle, Pose.Happy, Pose.Work };
            string[] roles = { "DESENV.", "DESENV.", "DESENV.", "TESTES", "TESTES" };
            const float slot = 112;
            for (int i = 0; i < poses.Length; i++)
            {
                var w = WorkerView.Create(root, i, 5, true);
                w.Rect.Place(new Vector2(1, 1), new Vector2(-160 - (poses.Length - 1 - i) * slot - (slot - w.Rect.sizeDelta.x) / 2, -648), w.Rect.sizeDelta);
                w.Set(poses[i], roles[i], i < 3 ? Theme.Safety : Theme.Ok);
            }
        }

        void BuildPanels(RectTransform root)
        {
            howTo = Panel(root, "COMO JOGAR",
                "1. Arraste um cartão para a coluna seguinte. Duplo clique também puxa.\n" +
                "2. Desenvolvimento e Testes têm limite de WIP: cheio, não entra.\n" +
                "3. Encerre o dia para a equipe trabalhar. Blocos verdes = trabalho feito.\n" +
                "4. Só avança quem terminou a etapa (borda verde: pronto para puxar).\n" +
                "5. Eventos pedem decisão; toda escolha é explicada.\n" +
                "6. Etapa pode atrasar e entrega pode gerar bug: a chance sobe com a dificuldade.\n" +
                "7. O jogo termina quando tudo é entregue, o prazo acaba ou o dinheiro acaba.");
            history = HistoryPanel.Create(root, HidePanels);
            credits = CreditsPanel.Create(root, HidePanels);
        }

        PhaseDefinition PhaseInfo() =>
            phases != null && phases.Length > 0 && phases[0] != null ? phases[0].definition : Phase1Content.Create();

        /// <summary>Marca a dificuldade escolhida e mostra na ficha os dias e o orçamento dela.</summary>
        void SelectDifficulty(Difficulty d)
        {
            GameSession.SelectedDifficulty = d;
            for (int i = 0; i < Difficulties.All.Length; i++)
            {
                bool on = Difficulties.All[i] == d;
                difficultyMarks[i].gameObject.SetActive(on);
                difficultyButtons[i].Label.color = !on ? Theme.TextMuted : Difficulties.All[i] == Difficulty.Pesadelo ? Theme.Error : Theme.Safety;
            }

            var phase = PhaseInfo();
            var s = Difficulties.Settings(phase, d);
            string extra = d == Difficulty.Pesadelo ? " + bugs, atrasos e hotfixes" : " no backlog + pedidos urgentes";
            phaseMeta.text = s.totalDays + " dias de projeto\n" + phase.cards.Length + " cartões" + extra + "\n" +
                             "Orçamento inicial " + Theme.Money(s.startBudget) + "\n" + Difficulties.EventCount(phase, d) + " eventos de decisão\n" + Theme.RiskShort(s.risk);
        }

        static RectTransform Panel(RectTransform root, string heading, string body)
        {
            var p = Ui.Box(heading, root, Theme.Panel, raycast: true).rectTransform;
            p.Place(new Vector2(1, 0), new Vector2(-160, 120), new Vector2(760, 330));
            var rule = Ui.Box("Rule", p, Theme.Safety);
            rule.rectTransform.HBand(true, 0, 4);
            var h = Ui.Label("Heading", p, heading, Theme.Display, 32, Theme.Text);
            h.rectTransform.HBand(true, 20, 40, 32, 32);
            var t = Ui.Label("Body", p, body, Theme.Body, 19, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            t.lineSpacing = 1.25f;
            t.rectTransform.HBand(true, 70, 250, 32, 32);
            p.gameObject.SetActive(false);
            return p;
        }

        /// <summary>Partida rápida no modo clássico ou com equipe de verdade (ADR-0028, ADR-0030).</summary>
        void ToggleMode()
        {
            GameSession.TeamMode = !GameSession.TeamMode;
            RefreshMode();
        }

        void RefreshMode()
        {
            modeButton.Label.text = GameSession.TeamMode ? "MODO: COM EQUIPE" : "MODO: CLÁSSICO";
            modeButton.Label.color = GameSession.TeamMode ? Theme.Safety : Theme.Text;
        }

        void ShowHistory()
        {
            history.Refresh();
            Show(history.Rect);
        }

        /// <summary>Abre o painel (ou fecha, se já estava aberto); só um painel por vez.</summary>
        void Show(RectTransform panel)
        {
            bool show = !panel.gameObject.activeSelf;
            HidePanels();
            panel.gameObject.SetActive(show);
            if (show) Tween.Pop(panel, 1.02f, 0.2f);
        }

        void HidePanels()
        {
            howTo.gameObject.SetActive(false);
            credits.gameObject.SetActive(false);
            history.gameObject.SetActive(false);
        }

        /// <summary>Hub da campanha (ADR-0043).</summary>
        static void OpenOffice()
        {
            GameSession.OfficeRun = false;
            SceneManager.LoadScene(GameSession.OfficeScene);
        }

        static IEnumerator OpenOfficeNextFrame()
        {
            yield return null;
            OpenOffice();
        }

        void Play()
        {
            GameSession.OfficeRun = false;
            GameSession.SelectedPhase = phases != null && phases.Length > 0 ? phases[0] : null;
            SceneManager.LoadScene(GameSession.GameScene);
        }

        IEnumerator AutoRun()
        {
            yield return new WaitForSeconds(0.8f);

            var dir = GameSession.AutoShotDir;
            if (dir != null)
            {
                yield return new WaitForEndOfFrame();
                Directory.CreateDirectory(dir);
                ScreenCapture.CaptureScreenshot(Path.Combine(dir, "01_menu.png"));
                yield return null;
                yield return null;
            }
            Play();
        }
    }
}
