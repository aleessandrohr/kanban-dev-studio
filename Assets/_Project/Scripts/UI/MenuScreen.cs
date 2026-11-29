using System.Collections;
using System.Collections.Generic;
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
    /// empresa), NOVA CAMPANHA funda outra, CARREGAR troca de empresa. A tela é um canto do estúdio em 2D: parede com
    /// o título e o crachá da empresa, chão com o quadro Kanban, a equipe nas mesas e alguém passando.
    /// A Partida rápida e o Tutorial ficam fora do menu, abertos só pela URL da validação em sala.
    /// </summary>
    public class MenuScreen : MonoBehaviour
    {
        const float Pad = 120, Top = 104, Gap = 16, FloorHeight = 236;
        const float PlayWidth = 456, HalfWidth = (PlayWidth - Gap) / 2, ThirdWidth = (PlayWidth - 2 * Gap) / 3;
        const float CardWidth = 600, CardHeight = 452, TileHeight = 82;
        const float ShadowOffset = 6, DeskSlot = 128, WalkSpeed = 90;
        const int DeskScale = 5, WalkerScale = 4;

        public PhaseConfig[] phases;

        static bool handledArgs;

        RectTransform root, credits, floor;
        GameObject panelShade;
        OptionsPanel options;
        NewCampaignPanel newCampaign;
        LoadPanel load;
        Ui.UiButton playButton;
        Text playSub;

        void Start()
        {
            Ui.EnsureEventSystem();
            MusicPlayer.Play(Track.Menu);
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

            BuildRoom();
            BuildTitle();
            BuildActions();
            BuildCompanyCard();
            BuildFloor();
            BuildVersion();
            BuildPanels();
        }

        // ---- Cenário ----------------------------------------------------------------------

        /// <summary>Parede lisa em cima, chão quadriculado embaixo e o rodapé entre os dois, como no escritório.</summary>
        void BuildRoom()
        {
            Ui.Box("Wall", root, Theme.Panel).rectTransform.Fill();
            floor = Ui.Box("Floor", root, Theme.Floor).rectTransform;
            floor.HBand(false, 0, FloorHeight);
            var grid = Ui.Rect("Grid", floor).gameObject.AddComponent<RawImage>();
            grid.texture = Sprites.GridTexture;
            grid.uvRect = new Rect(0, 0, Ui.RefWidth / 128f, FloorHeight / 128f);
            grid.raycastTarget = false;
            grid.rectTransform.Fill();
            Ui.Box("Baseboard", root, Theme.Rule).rectTransform.HBand(false, FloorHeight, 12);
            var tape = Ui.Hazard("Tape", root, 0.35f);
            tape.rectTransform.HBand(false, FloorHeight - 8, 8);
            Ui.SetHazardTiling(tape, Ui.RefWidth, 8);
        }

        /// <summary>Título com sombra dura (pixel), "DEV STUDIO" em amarelo de sinalização.</summary>
        void BuildTitle()
        {
            Ui.Label("Caption", root, GameText.Get("menu.caption"), Theme.MonoBold, 16, Theme.Safety).rectTransform.HBand(true, Top, 22, Pad, Pad);

            string[] lines = GameText.Get("menu.title").Split('\n');
            string text = lines[0] + (lines.Length > 1 ? "\n<color=#" + ColorUtility.ToHtmlStringRGB(Theme.Safety) + ">" + lines[1] + "</color>" : "");
            var title = Ui.Label("Title", root, text, Theme.Display, Theme.SizeHero, Theme.Text, TextAnchor.UpperLeft);
            title.lineSpacing = 0.82f;
            title.rectTransform.HBand(true, Top + 30, 260, Pad, Pad);
            var shadow = title.gameObject.AddComponent<Shadow>();
            shadow.effectColor = Theme.Ink;
            shadow.effectDistance = new Vector2(ShadowOffset, -ShadowOffset);

            var hazard = Ui.Hazard("Hazard", root);
            hazard.rectTransform.Place(new Vector2(0, 1), new Vector2(Pad, -(Top + 302)), new Vector2(PlayWidth + 200, 12));
            Ui.SetHazardTiling(hazard, PlayWidth + 200, 12);
            var sub = Ui.Label("Sub", root, GameText.Get("menu.subtitle"), Theme.Body, 22, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            sub.rectTransform.Place(new Vector2(0, 1), new Vector2(Pad, -(Top + 332)), new Vector2(PlayWidth + 200, 64));
        }

        /// <summary>Botões grandes com sombra dura, à esquerda; nada passa de x = 776, então cabe até em 4:3.</summary>
        void BuildActions()
        {
            float y = Top + 420;
            playButton = GameButton("Play", GameText.Get("menu.play"), Ui.ButtonStyle.Primary, Play, 44, new Vector2(Pad, -y), new Vector2(PlayWidth, 100));
            var main = playButton.Label.rectTransform;
            main.anchorMin = new Vector2(0, 0.38f);
            main.anchorMax = Vector2.one;
            main.offsetMin = main.offsetMax = Vector2.zero;
            playSub = Ui.Label("PlaySub", playButton.Rect, "", Theme.MonoBold, 15, Theme.Ink, TextAnchor.MiddleCenter);
            playSub.raycastTarget = false;
            var subRect = playSub.rectTransform;
            subRect.anchorMin = new Vector2(0, 0.1f);
            subRect.anchorMax = new Vector2(1, 0.4f);
            subRect.offsetMin = subRect.offsetMax = Vector2.zero;
            RefreshPlay();

            y += 100 + 22;
            GameButton("NewCampaign", GameText.Get("menu.new"), Ui.ButtonStyle.Secondary, ShowNewCampaign, 24, new Vector2(Pad, -y), new Vector2(HalfWidth, 64));
            var loadButton = GameButton("Load", GameText.Get("menu.load"), Ui.ButtonStyle.Secondary, ShowLoad, 24, new Vector2(Pad + HalfWidth + Gap, -y), new Vector2(HalfWidth, 64));
            loadButton.Button.interactable = CompanyStore.HasCampaign;

            y += 64 + 18;
            bool desktop = Application.platform != RuntimePlatform.WebGLPlayer;
            float w = desktop ? ThirdWidth : HalfWidth;
            GameButton("Credits", GameText.Get("menu.credits"), Ui.ButtonStyle.Secondary, () => Show(credits), 20, new Vector2(Pad, -y), new Vector2(w, 52));
            GameButton("Options", GameText.Get("menu.options"), Ui.ButtonStyle.Secondary, ShowOptions, 20, new Vector2(Pad + w + Gap, -y), new Vector2(w, 52));
            if (desktop)
                GameButton("Quit", GameText.Get("menu.quit"), Ui.ButtonStyle.Secondary, Application.Quit, 20, new Vector2(Pad + 2 * (w + Gap), -y), new Vector2(w, 52));
        }

        /// <summary>Botão com uma sombra grafite deslocada embaixo, como peça de jogo 2D.</summary>
        Ui.UiButton GameButton(string name, string label, Ui.ButtonStyle style, System.Action onClick, int size, Vector2 pos, Vector2 dims)
        {
            if (style != Ui.ButtonStyle.Ghost)
                Ui.Box(name + "Shadow", root, Theme.Ink).rectTransform.Place(new Vector2(0, 1), pos + new Vector2(ShadowOffset, -ShadowOffset), dims);
            var b = Ui.Button(name, root, label, style, onClick, size);
            b.Rect.Place(new Vector2(0, 1), pos, dims);
            return b;
        }

        void RefreshPlay()
        {
            bool has = CompanyStore.HasCampaign;
            playButton.Label.text = GameText.Get(has ? "menu.continue" : "menu.play");
            string sub = has
                ? GameText.Format("menu.play.continue", CompanyStore.Current.Data.name)
                : GameText.Get(CompanyStore.HasPreviousCampaign ? "menu.week.old_save" : "menu.play.first");
            playSub.text = sub.ToUpperInvariant();
        }

        // ---- Crachá da empresa ------------------------------------------------------------

        /// <summary>O último save como crachá: cordão, faixa, nome, dificuldade e quatro números grandes.</summary>
        void BuildCompanyCard()
        {
            bool has = CompanyStore.HasCampaign;
            var c = has ? CompanyStore.Current : null;

            Ui.Box("Strap", root, Theme.Steel).rectTransform.Place(new Vector2(1, 1), new Vector2(-(Pad + CardWidth / 2 - 14), -(Top - 40)), new Vector2(28, 44));
            Ui.Box("CardShadow", root, Theme.Ink).rectTransform.Place(new Vector2(1, 1), new Vector2(-Pad + ShadowOffset, -Top - ShadowOffset), new Vector2(CardWidth, CardHeight));
            var card = Ui.Box("CompanyCard", root, Theme.Paper).rectTransform;
            card.Place(new Vector2(1, 1), new Vector2(-Pad, -Top), new Vector2(CardWidth, CardHeight));
            Ui.Box("Clip", card, Theme.CrewDeskTop).rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(64, 20));

            var band = Ui.Box("Band", card, Theme.Steel).rectTransform;
            band.HBand(true, 0, 52);
            string caption = has ? GameText.Format("menu.save.caption", c.Data.savedAt) : GameText.Get("menu.save.none");
            Ui.Label("Caption", band, caption, Theme.MonoBold, 14, Theme.Text).rectTransform.Fill(0).offsetMin = new Vector2(32, 0);

            Ui.Label("Name", card, has ? c.Data.name : GameText.Get("menu.save.empty.name"), Theme.Display, 50, Theme.Ink).rectTransform.HBand(true, 70, 60, 32, 32);
            if (has) BuildSaved(card, c);
            else BuildEmpty(card);
        }

        void BuildSaved(RectTransform card, Company c)
        {
            var d = c.Data;
            Chip(card, c.CurrentTier.Name.ToUpperInvariant(), Theme.Safety, 32);
            string status = d.bankrupt ? GameText.Get("save.line.bankrupt") : d.hasActive ? GameText.Format("save.line.active", d.active.client) : GameText.Get("save.line.idle");
            Ui.Label("Status", card, status, Theme.Body, 15, d.bankrupt ? Theme.Error : Theme.InkMuted, TextAnchor.MiddleLeft, wrap: true)
                .rectTransform.HBand(true, 138, 44, 230, 32);

            float tileWidth = (CardWidth - 64 - 16) / 2;
            int cash = c.OperatingCash;
            Tile(card, 0, 0, tileWidth, GameText.Get("menu.stat.cash"), Theme.Money(cash), cash < 0 ? Theme.Error : Theme.Ink, "");
            Tile(card, 1, 0, tileWidth, GameText.Get("menu.stat.reputation"), Theme.Thousands(c.ReputationPoints), Theme.Ink, "");
            Tile(card, 0, 1, tileWidth, GameText.Get("menu.stat.ranking"), GameText.Format("menu.stat.position", c.Position, c.Ranking.Count), Theme.Ink, "");
            Tile(card, 1, 1, tileWidth, GameText.Get("menu.stat.contracts"), d.completed.ToString(), Theme.Ok, GameText.Plural("menu.stat.fined", d.failed));

            int saves = CompanyStore.List(Storage.Current).Count;
            Ui.Label("Saves", card, GameText.Plural("menu.save.count", saves), Theme.MonoBold, 12, Theme.Steel).rectTransform.HBand(false, 22, 18, 32, 32);
        }

        void BuildEmpty(RectTransform card)
        {
            var body = Ui.Label("Body", card, GameText.Get("menu.save.empty.body"), Theme.Body, 21, Theme.Ink, TextAnchor.UpperLeft, wrap: true);
            body.lineSpacing = 1.3f;
            body.rectTransform.HBand(true, 146, 200, 32, 32);
        }

        static void Chip(RectTransform card, string text, Color color, float x)
        {
            var chip = Ui.Box("Chip", card, color).rectTransform;
            chip.Place(new Vector2(0, 1), new Vector2(x, -140), new Vector2(182, 30));
            Ui.Label("Text", chip, text, Theme.Display, 20, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.Fill();
        }

        /// <summary>Número grande com rótulo, como placar de jogo.</summary>
        static void Tile(RectTransform card, int col, int row, float width, string label, string value, Color valueColor, string note)
        {
            var tile = Ui.Box("Tile" + col + row, card, Theme.PaperDone).rectTransform;
            tile.Place(new Vector2(0, 1), new Vector2(32 + col * (width + 16), -(186 + row * (TileHeight + 12))), new Vector2(width, TileHeight));
            Ui.Label("Label", tile, label, Theme.MonoBold, 12, Theme.InkMuted).rectTransform.HBand(true, 8, 16, 14, 10);
            Ui.Label("Value", tile, value, Theme.Display, 36, valueColor).rectTransform.HBand(true, 24, 42, 14, 10);
            if (note.Length > 0)
                Ui.Label("Note", tile, note, Theme.Mono, 11, Theme.InkMuted, TextAnchor.MiddleRight).rectTransform.HBand(false, 8, 16, 14, 12);
        }

        // ---- Chão: quadro, equipe e quem passa ---------------------------------------------

        void BuildFloor()
        {
            var board = Prop(OfficeProps.Prop.Board, new Vector2(Pad, 36), 6);
            var plant = Prop(OfficeProps.Prop.Plant, new Vector2(Pad + board.sizeDelta.x + 24, 36), 5);
            // Objetos de empresa (ADR-0052): o servidor pisca e a recepção recebe quem chega.
            float propX = plant.anchoredPosition.x + plant.sizeDelta.x + 32;
            var server = Prop(OfficeProps.Prop.Server, new Vector2(propX, 36), 5);
            StartCoroutine(Blink(server.GetComponent<Image>()));
            propX += server.sizeDelta.x + 32;
            var desk = Prop(OfficeProps.Prop.Reception, new Vector2(propX, 36), 5);
            Ui.Label("ReceptionSign", desk, GameText.Get("menu.reception"), Theme.MonoBold, 11, Theme.TextMuted, TextAnchor.MiddleCenter)
                .rectTransform.HBand(true, -18, 14, -20, -20);
            // Meio do chão (ADR-0080): bebedouro, sofá e luminária, e a janela da cidade na parede, de dia ou de noite.
            propX += desk.sizeDelta.x + 48;
            foreach (var p in new[] { OfficeProps.Prop.WaterCooler, OfficeProps.Prop.Sofa, OfficeProps.Prop.Lamp })
            {
                var r = Prop(p, new Vector2(propX, 36), 5);
                propX += r.sizeDelta.x + 40;
            }
            var window = Prop(OfficeProps.WindowNow(), Vector2.zero, 5);
            window.Place(new Vector2(0.5f, 0), new Vector2(0, FloorHeight + 24), window.sizeDelta);
            float visitorStart = propX + 20;

            bool has = CompanyStore.HasCampaign;
            var team = has ? CompanyStore.Current.Data.team : Hiring.StartingTeam();
            float slot = Mathf.Min(DeskSlot, (CardWidth + 120) / Mathf.Max(1, team.Count));
            float right = -Pad;
            for (int i = 0; i < team.Count; i++)
            {
                var m = team[i];
                var w = WorkerView.Create(root, m.appearance, team.Count > 6 ? 4 : DeskScale, true, m.skill);
                float x = right - (team.Count - 1 - i) * slot - (slot - w.Rect.sizeDelta.x) / 2;
                w.Rect.Place(new Vector2(1, 0), new Vector2(x, 34), w.Rect.sizeDelta);
                bool dev = m.skill == Skill.Development;
                w.SetName(m.name + " · " + ColumnView.SeniorityTag(m.seniority));
                w.Set(dev ? Pose.Work : Pose.Idle, GameText.Get(dev ? "office.area.dev" : "office.area.test"), dev ? Theme.Safety : Theme.Ok);
            }
            string caption = GameText.Plural(has ? "menu.crew.saved" : "menu.crew.start", team.Count);
            Ui.Label("CrewCaption", root, caption, Theme.MonoBold, 13, Theme.TextMuted, TextAnchor.MiddleRight)
                .rectTransform.Place(new Vector2(1, 0), new Vector2(-Pad, FloorHeight - 44), new Vector2(CardWidth + 120, 18));

            StartCoroutine(Visitor(visitorStart, team.Count * slot + Pad + 40));
        }

        RectTransform Prop(OfficeProps.Prop p, Vector2 pos, int scale)
        {
            var size = OfficeProps.Size(p);
            var img = Ui.Rect("Prop " + p, root).gameObject.AddComponent<Image>();
            img.sprite = OfficeProps.Get(p);
            img.raycastTarget = false;
            img.rectTransform.Place(Vector2.zero, pos, new Vector2(size.x * scale, size.y * scale));
            return img.rectTransform;
        }

        static IEnumerator Blink(Image art)
        {
            var wait = new WaitForSeconds(0.7f);
            bool dim = false;
            while (true)
            {
                yield return wait;
                dim = !dim;
                art.color = dim ? new Color(0.85f, 0.85f, 0.85f) : Color.white;
            }
        }

        /// <summary>Alguém do estúdio atravessa o chão de vez em quando, entre o quadro e as mesas. Só ambiente.</summary>
        IEnumerator Visitor(float fromLeft, float fromRight)
        {
            var walker = WorkerView.Create(root, Crew.Count + 2, WalkerScale, false);
            walker.Rect.anchorMin = walker.Rect.anchorMax = Vector2.zero;
            walker.Rect.pivot = new Vector2(0.5f, 0);
            walker.Set(Pose.Walk, "", Theme.Text);
            walker.gameObject.SetActive(false);
            var wait = new WaitForSeconds(4f);
            while (true)
            {
                yield return wait;
                float a = fromLeft, b = Mathf.Max(fromLeft + 80, root.rect.width - fromRight);
                walker.gameObject.SetActive(true);
                yield return Walk(walker, a, b);
                walker.Hold(true);
                yield return new WaitForSeconds(1.5f);
                walker.Hold(false);
                yield return Walk(walker, b, a);
                walker.gameObject.SetActive(false);
            }
        }

        static IEnumerator Walk(WorkerView w, float from, float to)
        {
            float duration = Mathf.Abs(to - from) / WalkSpeed;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                w.Rect.anchoredPosition = new Vector2(Mathf.Lerp(from, to, t / duration), 120);
                yield return null;
            }
            w.Rect.anchoredPosition = new Vector2(to, 120);
        }

        /// <summary>Versão no canto (Fase 11): quem testa informa qual build jogou.</summary>
        void BuildVersion()
        {
            var v = Ui.Label("Version", root, GameVersion.Label, Theme.Mono, 13, Theme.TextMuted, TextAnchor.LowerRight);
            v.rectTransform.Place(new Vector2(1, 0), new Vector2(-24, 10), new Vector2(320, 18));
        }

        // ---- Painéis ----------------------------------------------------------------------

        void BuildPanels()
        {
            var shade = Ui.Box("PanelShade", root, Theme.Shadow, raycast: true);
            shade.rectTransform.Fill();
            panelShade = shade.gameObject;
            panelShade.SetActive(false);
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
            panelShade.SetActive(show);
            panel.gameObject.SetActive(show);
            if (show) Tween.Pop(panel, 1.02f, 0.2f);
        }

        void HidePanels()
        {
            panelShade.SetActive(false);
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

        static void Found(string name)
        {
            CompanyStore.StartNew(name, Difficulty.Normal);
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
