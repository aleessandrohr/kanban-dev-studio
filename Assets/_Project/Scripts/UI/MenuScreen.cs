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
        OptionsPanel options;
        Text phaseMeta;
        Ui.UiButton modeButton, seedButton;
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
            BuildVersion(root);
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
            var cap = Ui.Label("Caption", root, Texts.Get("menu.caption"), Theme.MonoBold, 16, Theme.Safety);
            cap.rectTransform.HBand(true, 150, 24, Left, 160);
            var title = Ui.Label("Title", root, Texts.Get("menu.title"), Theme.Display, Theme.SizeHero, Theme.Text, TextAnchor.UpperLeft);
            title.lineSpacing = 0.82f;
            title.rectTransform.HBand(true, 182, 260, Left, 160);
            var hazard = Ui.Hazard("Hazard", root);
            hazard.rectTransform.HBand(true, 458, 14, Left, 0, 0, 0.42f);
            Ui.SetHazardTiling(hazard, 640, 14);
            var sub = Ui.Label("Sub", root, Texts.Get("menu.subtitle"),
                Theme.Body, 24, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            sub.rectTransform.HBand(true, 496, 70, Left, 0, 0, 0.5f);
        }

        void BuildDifficulty(RectTransform root)
        {
            var diffCap = Ui.Label("DifficultyCaption", root, Texts.Get("menu.difficulty"), Theme.MonoBold, 14, Theme.TextMuted);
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

        /// <summary>
        /// Os três modos da escada (ADR-0028): Tutorial → Partida rápida → Campanha. No primeiro acesso o
        /// Tutorial fica em destaque; os outros continuam liberados.
        /// </summary>
        void BuildActions(RectTransform root)
        {
            bool firstTime = TutorialStore.Completed == 0 && ProgressStore.Current.Data.matches.Count == 0;
            // Tudo à esquerda de x = 940: a ficha da fase e a equipe ocupam a direita até em telas 4:3.
            const float modeWidth = 248;
            var tutorial = Ui.Button("Tutorial", root, Texts.Get("menu.tutorial"), firstTime ? Ui.ButtonStyle.Primary : Ui.ButtonStyle.Secondary, OpenTutorial, 30);
            tutorial.Rect.Place(new Vector2(0, 1), new Vector2(Left, -664), new Vector2(modeWidth, 80));
            var play = Ui.Button("Play", root, Texts.Get("menu.quick"), firstTime ? Ui.ButtonStyle.Secondary : Ui.ButtonStyle.Primary, Play, 30);
            play.Rect.Place(new Vector2(0, 1), new Vector2(Left + modeWidth + ActionGap, -664), new Vector2(modeWidth, 80));
            var office = Ui.Button("Office", root, Texts.Get("menu.campaign"), Ui.ButtonStyle.Secondary, OpenOffice, 30);
            office.Rect.Place(new Vector2(0, 1), new Vector2(Left + 2 * (modeWidth + ActionGap), -664), new Vector2(modeWidth, 80));
            if (firstTime) office.Label.color = Theme.Text;

            modeButton = Ui.Button("Mode", root, "", Ui.ButtonStyle.Secondary, ToggleMode, 20);
            modeButton.Rect.Place(new Vector2(0, 1), new Vector2(Left, -760), new Vector2(ActionWidth, 56));
            RefreshMode();
            seedButton = Ui.Button("Seed", root, "", Ui.ButtonStyle.Secondary, ToggleSeed, 20);
            seedButton.Rect.Place(new Vector2(0, 1), new Vector2(Left + ActionWidth + ActionGap, -760), new Vector2(ActionWidth, 56));
            RefreshSeed();

            string[] labels = { Texts.Get("menu.howto"), Texts.Get("menu.history"), Texts.Get("menu.credits"), Texts.Get("menu.options") };
            System.Action[] actions = { () => Show(howTo), ShowHistory, () => Show(credits), ShowOptions };
            string[] names = { "How", "History", "Credits", "Options" };
            for (int i = 0; i < labels.Length; i++)
            {
                int slot = i + 2;
                var b = Ui.Button(names[i], root, labels[i], Ui.ButtonStyle.Secondary, actions[i], 24);
                b.Rect.Place(new Vector2(0, 1), new Vector2(Left + (slot % 3) * (ActionWidth + ActionGap), -760 - (slot / 3) * 72), new Vector2(ActionWidth, 56));
            }

            if (Application.platform == RuntimePlatform.WebGLPlayer) return;

            var quit = Ui.Button("Quit", root, Texts.Get("menu.quit"), Ui.ButtonStyle.Ghost, Application.Quit, 24);
            quit.Rect.Place(new Vector2(0, 1), new Vector2(Left, -904), new Vector2(120, 48));
        }

        /// <summary>Versão no canto (Fase 11): quem testa informa qual build jogou.</summary>
        static void BuildVersion(RectTransform root)
        {
            var v = Ui.Label("Version", root, GameVersion.Label, Theme.Mono, 13, Theme.TextMuted, TextAnchor.LowerRight);
            v.rectTransform.Place(new Vector2(1, 0), new Vector2(-24, 16), new Vector2(320, 20));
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
            var pid = Ui.Label("Id", card.transform, Texts.Get("menu.phase.id"), Theme.MonoBold, 14, Theme.InkMuted);
            pid.rectTransform.HBand(true, 28, 20, 40, 32);
            var pname = Ui.Label("Name", card.transform, phase.projectName, Theme.Display, 52, Theme.Ink);
            pname.rectTransform.HBand(true, 54, 64, 40, 32);
            phaseMeta = Ui.Label("Meta", card.transform, "", Theme.Body, 21, Theme.Ink, TextAnchor.UpperLeft, wrap: true);
            phaseMeta.lineSpacing = 1.25f;
            phaseMeta.rectTransform.HBand(true, 136, 200, 40, 32);
            var concepts = Ui.Label("Concepts", card.transform, Texts.Get("menu.phase.concepts"),
                Theme.MonoBold, 12, Theme.Steel, TextAnchor.MiddleLeft, wrap: true);
            concepts.rectTransform.HBand(false, 26, 20, 40, 32);
        }

        /// <summary>A equipe do projeto, abaixo da ficha: os mesmos bonecos que trabalham no quadro.</summary>
        void BuildCrew(RectTransform root)
        {
            var cap = Ui.Label("CrewCaption", root, Texts.Get("menu.crew.caption"), Theme.MonoBold, 14, Theme.TextMuted);
            cap.rectTransform.Place(new Vector2(1, 1), new Vector2(-160, -616), new Vector2(560, 20));

            Pose[] poses = { Pose.Work, Pose.Work, Pose.Idle, Pose.Happy, Pose.Work };
            string[] roles = { Texts.Get("menu.crew.dev"), Texts.Get("menu.crew.dev"), Texts.Get("menu.crew.dev"), Texts.Get("menu.crew.test"), Texts.Get("menu.crew.test") };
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
            howTo = Panel(root, Texts.Get("menu.howto"), Texts.Get("menu.howto.body"));
            history = HistoryPanel.Create(root, HidePanels);
            credits = CreditsPanel.Create(root, HidePanels);
            options = OptionsPanel.Create(root, HidePanels, OnErased);
        }

        void ShowOptions()
        {
            options.Show();
            Show(options.Rect);
        }

        /// <summary>Depois de apagar os dados, o menu recarrega como no primeiro acesso.</summary>
        static void OnErased() => SceneManager.LoadScene(GameSession.MenuScene);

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
            string extra = Texts.Get(d == Difficulty.Pesadelo ? "menu.phase.extra.nightmare" : "menu.phase.extra.normal");
            phaseMeta.text = Texts.Format("menu.phase.meta", s.totalDays, phase.cards.Length, extra, Theme.Money(s.startBudget),
                Difficulties.EventCount(phase, d), Theme.RiskShort(s.risk));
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
            modeButton.Label.text = GameSession.TeamMode ? Texts.Get("menu.mode.team") : Texts.Get("menu.mode.classic");
            modeButton.Label.color = GameSession.TeamMode ? Theme.Safety : Theme.Text;
        }

        /// <summary>Partida rápida com a semente da validação em sala (mesma partida para toda a turma) ou sorteada.</summary>
        void ToggleSeed()
        {
            GameSession.FixedSeed = GameSession.FixedSeed > 0 ? 0 : GameSession.ValidationSeed;
            RefreshSeed();
        }

        void RefreshSeed()
        {
            bool fixedSeed = GameSession.FixedSeed > 0;
            seedButton.Label.text = fixedSeed ? Texts.Format("menu.seed.fixed", GameSession.FixedSeed) : Texts.Get("menu.seed.random");
            seedButton.Label.color = fixedSeed ? Theme.Safety : Theme.Text;
        }

        /// <summary>Continua da próxima lição não feita; depois de todas, recomeça da primeira.</summary>
        static void OpenTutorial()
        {
            int next = TutorialStore.Completed;
            GameSession.TutorialLesson = TutorialContent.Lesson(next) != null ? next : 0;
            GameSession.OfficeRun = false;
            SceneManager.LoadScene(GameSession.GameScene);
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
            options.gameObject.SetActive(false);
        }

        /// <summary>Hub da campanha (ADR-0043).</summary>
        static void OpenOffice()
        {
            GameSession.OfficeRun = false;
            GameSession.TutorialLesson = -1;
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
            GameSession.TutorialLesson = -1;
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
