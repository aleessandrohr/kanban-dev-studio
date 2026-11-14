using System.Collections;
using System.IO;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Raiz da cena 01_Menu (ADR-0045): o jogo é a campanha. JOGAR continua o último save (ou funda a primeira
    /// empresa), NOVA CAMPANHA funda outra, CARREGAR troca de empresa; à direita, o resumo do último save.
    /// A Partida rápida e o Tutorial ficam fora do menu, abertos só pela URL da validação em sala.
    /// </summary>
    public class MenuScreen : MonoBehaviour
    {
        const float Left = 160, Gap = 16;
        const float PlayWidth = 456, HalfWidth = (PlayWidth - Gap) / 2;
        const float CardWidth = 560, CrewSlot = 112;

        public PhaseConfig[] phases;

        static bool handledArgs;

        RectTransform root, credits;
        OptionsPanel options;
        NewCampaignPanel newCampaign;
        LoadPanel load;
        Ui.UiButton playButton, loadButton;

        void Start()
        {
            Ui.EnsureEventSystem();
            Build();
            if (GameSession.AutoShotDir != null || GameSession.AutoPlay)
            {
                StartCoroutine(AutoRun());
                return;
            }
            if (GameSession.OpenNewCampaign)
            {
                GameSession.OpenNewCampaign = false;
                ShowNewCampaign();
                return;
            }
            if (!handledArgs)
            {
                handledArgs = true;
                // Troca de cena só depois do primeiro quadro: dentro do Start, o WebGL deixou parte da UI sem desenhar.
                StartCoroutine(HandleArgsNextFrame());
            }
        }

        void Build()
        {
            root = (RectTransform)Ui.CreateCanvas("MenuCanvas").transform;

            BuildBackground(root);
            BuildTitle(root);
            BuildActions(root);
            BuildSaveCard(root);
            BuildVersion(root);
            BuildPanels(root);
        }

        // ---- Cenário e título -------------------------------------------------------------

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
            var sub = Ui.Label("Sub", root, Texts.Get("menu.subtitle"), Theme.Body, 24, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            sub.rectTransform.HBand(true, 496, 70, Left, 0, 0, 0.5f);
        }

        /// <summary>Tudo à esquerda de x = 940: o cartão do save ocupa a direita até em telas 4:3.</summary>
        void BuildActions(RectTransform root)
        {
            playButton = Ui.Button("Play", root, "", Ui.ButtonStyle.Primary, Play, 40);
            playButton.Rect.Place(new Vector2(0, 1), new Vector2(Left, -588), new Vector2(PlayWidth, 96));
            RefreshPlay();

            var fresh = Ui.Button("NewCampaign", root, Texts.Get("menu.new"), Ui.ButtonStyle.Secondary, ShowNewCampaign, 24);
            fresh.Rect.Place(new Vector2(0, 1), new Vector2(Left, -700), new Vector2(HalfWidth, 64));
            loadButton = Ui.Button("Load", root, Texts.Get("menu.load"), Ui.ButtonStyle.Secondary, ShowLoad, 24);
            loadButton.Rect.Place(new Vector2(0, 1), new Vector2(Left + HalfWidth + Gap, -700), new Vector2(HalfWidth, 64));
            loadButton.Button.interactable = CompanyStore.HasCampaign;

            var creditsButton = Ui.Button("Credits", root, Texts.Get("menu.credits"), Ui.ButtonStyle.Secondary, () => Show(credits), 22);
            creditsButton.Rect.Place(new Vector2(0, 1), new Vector2(Left, -780), new Vector2(HalfWidth, 56));
            var optionsButton = Ui.Button("Options", root, Texts.Get("menu.options"), Ui.ButtonStyle.Secondary, ShowOptions, 22);
            optionsButton.Rect.Place(new Vector2(0, 1), new Vector2(Left + HalfWidth + Gap, -780), new Vector2(HalfWidth, 56));

            if (Application.platform == RuntimePlatform.WebGLPlayer) return;

            var quit = Ui.Button("Quit", root, Texts.Get("menu.quit"), Ui.ButtonStyle.Ghost, Application.Quit, 22);
            quit.Rect.Place(new Vector2(0, 1), new Vector2(Left, -852), new Vector2(120, 48));
        }

        void RefreshPlay()
        {
            string sub = CompanyStore.HasCampaign
                ? Texts.Format("menu.play.continue", CompanyStore.Current.Data.name)
                : Texts.Get("menu.play.first");
            playButton.Label.text = Texts.Get("menu.play") + "\n<size=16>" + sub + "</size>";
        }

        // ---- Último save ------------------------------------------------------------------

        /// <summary>Cartão à direita com o resumo do último save e a equipe dele (ou o convite para fundar a empresa).</summary>
        void BuildSaveCard(RectTransform root)
        {
            var shadow = Ui.Box("Shadow", root, Theme.Shadow);
            shadow.rectTransform.Place(new Vector2(1, 1), new Vector2(-152, -208), new Vector2(CardWidth, 380));
            var card = Ui.Box("SaveCard", root, Theme.Paper);
            card.rectTransform.Place(new Vector2(1, 1), new Vector2(-160, -200), new Vector2(CardWidth, 380));
            Ui.Box("Stripe", card.transform, Theme.Steel).rectTransform.VBand(true, 0, 10);

            bool has = CompanyStore.HasCampaign;
            var c = has ? CompanyStore.Current : null;
            string caption = has ? Texts.Format("menu.save.caption", c.Data.savedAt) : Texts.Get("menu.save.none");
            Ui.Label("Id", card.transform, caption, Theme.MonoBold, 14, Theme.InkMuted).rectTransform.HBand(true, 28, 20, 40, 32);
            Ui.Label("Name", card.transform, has ? c.Data.name : Texts.Get("menu.save.empty.name"), Theme.Display, 48, Theme.Ink)
                .rectTransform.HBand(true, 54, 64, 40, 32);
            var meta = Ui.Label("Meta", card.transform, has ? SaveCard.Lines(c) : Texts.Get("menu.save.empty.body"), Theme.Body, 21, Theme.Ink, TextAnchor.UpperLeft, wrap: true);
            meta.lineSpacing = 1.25f;
            meta.rectTransform.HBand(true, 136, 180, 40, 32);
            int saves = CompanyStore.List(Storage.Current).Count;
            Ui.Label("Saves", card.transform, Texts.Format("menu.save.count", saves), Theme.MonoBold, 12, Theme.Steel, TextAnchor.MiddleLeft)
                .rectTransform.HBand(false, 26, 20, 40, 32);

            BuildCrew(root, has ? c.Data.team : null);
        }

        /// <summary>A equipe do último save (ou a inicial), com os mesmos bonecos do quadro e do escritório.</summary>
        void BuildCrew(RectTransform root, System.Collections.Generic.List<DeveloperDef> team)
        {
            var members = team ?? new System.Collections.Generic.List<DeveloperDef>(TeamContent.CreateTeam().members);
            string caption = Texts.Format(team != null ? "menu.crew.saved" : "menu.crew.start", members.Count);
            Ui.Label("CrewCaption", root, caption, Theme.MonoBold, 14, Theme.TextMuted)
                .rectTransform.Place(new Vector2(1, 1), new Vector2(-160, -616), new Vector2(CardWidth, 20));

            float slot = Mathf.Min(CrewSlot, CardWidth / Mathf.Max(1, members.Count));
            for (int i = 0; i < members.Count; i++)
            {
                var m = members[i];
                var w = WorkerView.Create(root, m.appearance, members.Count > 5 ? 4 : 5, true);
                float x = -160 - (members.Count - 1 - i) * slot - (slot - w.Rect.sizeDelta.x) / 2;
                w.Rect.Place(new Vector2(1, 1), new Vector2(x, -648), w.Rect.sizeDelta);
                bool dev = m.skill == Skill.Development;
                w.SetName(m.name + " · " + ColumnView.SeniorityTag(m.seniority));
                w.Set(dev ? Pose.Work : Pose.Idle, Texts.Get(dev ? "office.area.dev" : "office.area.test"), dev ? Theme.Safety : Theme.Ok);
            }
        }

        /// <summary>Versão no canto (Fase 11): quem testa informa qual build jogou.</summary>
        static void BuildVersion(RectTransform root)
        {
            var v = Ui.Label("Version", root, GameVersion.Label, Theme.Mono, 13, Theme.TextMuted, TextAnchor.LowerRight);
            v.rectTransform.Place(new Vector2(1, 0), new Vector2(-24, 16), new Vector2(320, 20));
        }

        // ---- Painéis ----------------------------------------------------------------------

        void BuildPanels(RectTransform root)
        {
            credits = CreditsPanel.Create(root, HidePanels);
            options = OptionsPanel.Create(root, HidePanels, Reload);
            newCampaign = NewCampaignPanel.Create(root, HidePanels, Found);
            load = LoadPanel.Create(root, HidePanels, OpenSave, Reload);
        }

        void ShowOptions()
        {
            options.Show();
            Show(options.Rect);
        }

        void ShowNewCampaign()
        {
            newCampaign.Show();
            Show(newCampaign.Rect);
        }

        void ShowLoad()
        {
            load.Show();
            Show(load.Rect);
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
            credits.gameObject.SetActive(false);
            options.gameObject.SetActive(false);
            newCampaign.gameObject.SetActive(false);
            load.gameObject.SetActive(false);
        }

        /// <summary>Saves mudaram (apagar dados ou apagar uma empresa): o menu recarrega com o resumo novo.</summary>
        static void Reload() => SceneManager.LoadScene(GameSession.MenuScene);

        // ---- Intenções do jogador ---------------------------------------------------------

        /// <summary>JOGAR: continua o último save; sem nenhum, abre a fundação da empresa.</summary>
        void Play()
        {
            if (!CompanyStore.HasCampaign)
            {
                ShowNewCampaign();
                return;
            }

            OpenSave(CompanyStore.LastId(Storage.Current));
        }

        static void Found(string name, Difficulty d)
        {
            CompanyStore.StartNew(name, d);
            OpenOffice();
        }

        static void OpenSave(string id)
        {
            if (CompanyStore.Open(id) == null) return;

            OpenOffice();
        }

        static void OpenOffice()
        {
            GameSession.OfficeRun = false;
            GameSession.TutorialLesson = -1;
            SceneManager.LoadScene(GameSession.OfficeScene);
        }

        // ---- Entradas pela URL (validação em sala e verificação do build) ----------------

        /// <summary>
        /// <c>?escritorio</c> abre a campanha; <c>?validacao</c> a partida com equipe e semente 2026 do protocolo;
        /// <c>?tutorial</c> a próxima lição do mentor. Fora do menu enquanto a campanha é refeita (ADR-0045).
        /// </summary>
        IEnumerator HandleArgsNextFrame()
        {
            yield return null;
            if (GameSession.HasArg("-validacao")) PlayValidation();
            else if (GameSession.HasArg("-tutorial")) OpenTutorial();
            else if (GameSession.HasArg("-escritorio")) Play();
        }

        void PlayValidation()
        {
            GameSession.TeamMode = true;
            GameSession.FixedSeed = GameSession.ValidationSeed;
            GameSession.SelectedDifficulty = Difficulty.Normal;
            PlayQuick();
        }

        /// <summary>Continua da próxima lição não feita; depois de todas, recomeça da primeira.</summary>
        static void OpenTutorial()
        {
            int next = TutorialStore.Completed;
            GameSession.TutorialLesson = TutorialContent.Lesson(next) != null ? next : 0;
            GameSession.OfficeRun = false;
            SceneManager.LoadScene(GameSession.GameScene);
        }

        /// <summary>Partida avulsa da Fase 1 (validação e jogador automático); o modo clássico continua coberto pelo golden master.</summary>
        void PlayQuick()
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
            PlayQuick();
        }
    }
}
