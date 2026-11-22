using System.Collections;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Raiz da cena 03_Office (ADR-0043): o hub da campanha em 2D. Parede com mural, último contrato, ranking e a
    /// porta da sala do projeto; chão com a equipe nas mesas, a mesa do banco e o RH. Cada objeto é uma decisão.
    /// </summary>
    public class OfficeScreen : MonoBehaviour
    {
        const float TopHeight = 96, WallBottom = 452, BottomHeight = 88;
        const float Margin = 60, ZoneTop = WallBottom + 50;
        const float DevZoneWidth = 560, TestZoneWidth = 500, MaxSlot = 240;
        /// <summary>Coluna central entre Dev e QA (ADR-0059): a porta da sala do projeto e os blocos do menu.</summary>
        const float HubWidth = 400, DoorHeight = 270, DoorTop = WallBottom + 50;
        /// <summary>Quadro de visão geral na parede (ADR-0060), depois do ranking, e a janela no canto.</summary>
        const float OverviewX = 1290, OverviewWidth = 260, MenuWidth = 240, MenuTileHeight = 96, MenuTileGap = 6;
        const float NarrowTileHeight = 170;
        /// <summary>Equipe andando até a porta e de volta (ADR-0061): velocidade e intervalo entre uma pessoa e a próxima.</summary>
        const float ParadeSpeed = 620, ParadeStagger = 0.14f;
        const int WorkerScale = 6, WalkerScale = 4, PropScale = 5;
        const float WalkSpeed = 220, ErrandEvery = 4f, ErrandPause = 2.2f, CorridorAbove = 72, PropGap = 24;

        /// <summary>Falas curtas de quem anda pelo escritório, por destino (ADR-0052). Só ambiente.</summary>
        static readonly string[] CoffeeLines = { "office.chat.coffee.0", "office.chat.coffee.1", "office.chat.coffee.2" };
        static readonly string[] MuralLines = { "office.chat.mural.0", "office.chat.mural.1", "office.chat.mural.2" };
        static readonly string[] DeskLines = { "office.chat.desk.0", "office.chat.desk.1", "office.chat.desk.2", "office.chat.desk.3" };
        static readonly string[] ServerLines = { "office.chat.server.0", "office.chat.server.1" };

        Company company;
        TeamState activeCrew;
        RectTransform root, crew;
        Text caption, cashLabel, statsLabel, lastLabel, rankingLabel, message, doorActionLabel;
        Ui.UiButton reputationTab, valueTab;
        RankingKind rankingKind = RankingKind.Reputation;
        RectTransform doorAction, noProject, muralNotes;
        Button muralButton;
        OffersPanel offers;
        OverviewPanel overview;
        FinancePanel finance;
        ToolsPanel tools;
        ProfilePanel profile;
        VacancyPanel vacancy;
        OfficeModal[] hub;
        RectTransform menuTiles, doorFrame, blocker;
        readonly RectTransform[] tileIcons = new RectTransform[3], tileRects = new RectTransform[3];
        readonly Text[] tileTitles = new Text[3];
        Image doorLeaf;
        bool parading;
        Text doorClient;
        readonly Text[] tileStatus = new Text[3];
        readonly List<RectTransform> emptyDesks = new List<RectTransform>();
        CampaignPanel campaign;
        TierPanel tierPanel;
        TierUpPanel tierUp;
        DevPanel dev;
        /// <summary>Téo na campanha (ADR-0072): fala no escritório quando há coisa nova para explicar.</summary>
        RectTransform decor, plant;
        RawImage grid;
        Ui.UiButton tierBadge;
        float lastWidth = -1;
        int decorTier = -1;
        readonly List<WorkerView> workers = new List<WorkerView>();
        readonly List<DeveloperDef> workerDefs = new List<DeveloperDef>();
        RectTransform coffee, server, shelf, muralRect;
        Button doorButton;
        WorkerView walker;
        int crewVersion, nextErrand;

        void Start()
        {
            Ui.EnsureEventSystem();
            MusicPlayer.Play(Track.Office);
            company = CompanyStore.Current;
            Build();
            Refresh();
            // A empresa nasce no menu (ADR-0045): sem save, volta para fundar uma.
            if (!CompanyStore.HasCampaign)
            {
                StartCoroutine(FoundCompanyNextFrame());
                return;
            }
            // De volta do quadro (ADR-0061): a equipe sai pela porta e volta para as mesas.
            bool back = GameSession.OfficeRun;
            GameSession.OfficeRun = false;
            if (back && workers.Count > 0) StartCoroutine(WalkOutOfProject());
            if (company.IsBankrupt) campaign.Show();
            else if (company.HasNewTier) tierUp.Show();
            StartCoroutine(Errands());
            ShowMentor();
        }

        IEnumerator FoundCompanyNextFrame()
        {
            yield return null;
            NewCompany();
        }

        void Build()
        {
            root = (RectTransform)Ui.CreateCanvas("OfficeCanvas").transform;

            BuildRoom();
            BuildTopBar();
            BuildMural();
            BuildLastContract();
            BuildRanking();
            BuildOverviewBoard();
            BuildMenuTiles();
            BuildFloor();
            BuildBottom();
            offers = OffersPanel.Create(root, company, Accept);
            overview = OverviewPanel.Create(root, company, OnChanged);
            finance = FinancePanel.Create(root, company, OnChanged);
            tools = ToolsPanel.Create(root, company, OnChanged);
            tierPanel = TierPanel.Create(root, company, OnChanged);
            hub = new OfficeModal[] { overview, finance, tools, tierPanel };
            profile = ProfilePanel.Create(root, company, OnChanged);
            vacancy = VacancyPanel.Create(root, company, OnChanged, profile);
            campaign = CampaignPanel.Create(root, company, NewCompany, GoToMenu);
            tierUp = TierUpPanel.Create(root, company);
            dev = DevPanel.Create(root, company, OnDevChanged, this);


        }

        /// <summary>Cada menu da empresa abre sozinho, pelo seu objeto no escritório (ADR-0060).</summary>
        void OpenHub(int tab) => hub[Mathf.Clamp(tab, 0, hub.Length - 1)].Show();

        void Update()
        {
            // Modo desenvolvedor (ADR-0055): F2 ou Ctrl+Shift+D abre e fecha o painel de testes.
            FitWidth();
            var k = UnityEngine.InputSystem.Keyboard.current;
            if (k == null) return;
            bool ctrlShift = k.ctrlKey.isPressed && k.shiftKey.isPressed;
            if (k.f2Key.wasPressedThisFrame || (ctrlShift && k.dKey.wasPressedThisFrame))
            {
                if (dev.IsOpen) dev.Hide();
                else dev.Show();
            }
        }

        // ---- Cenário ---------------------------------------------------------------------

        void BuildRoom()
        {
            Ui.Box("Floor", root, Theme.Floor).rectTransform.Fill();
            grid = Ui.Rect("Grid", root).gameObject.AddComponent<RawImage>();
            grid.texture = Sprites.GridTexture;
            grid.uvRect = new Rect(0, 0, Ui.RefWidth / 128f, Ui.RefHeight / 128f);
            grid.raycastTarget = false;
            grid.rectTransform.Fill();
            Ui.Box("Wall", root, Theme.Panel).rectTransform.HBand(true, TopHeight, WallBottom - TopHeight);
            Ui.Box("Baseboard", root, Theme.Rule).rectTransform.HBand(true, WallBottom, 10);
            decor = Ui.Rect("Decor", root);
            decor.Fill();
        }

        /// <summary>
        /// Blocos de Finanças, Melhorias e Porte (ADR-0061): na parede, no canto direito, um embaixo do outro. Em tela
        /// estreita (4:3) não cabem ao lado do quadro de visão geral e descem para baixo da porta, lado a lado.
        /// </summary>
        void BuildMenuTiles()
        {
            menuTiles = Ui.Rect("MenuTiles", root);
            string[] names = { "TileFinance", "TileUpgrades", "TileTier" };
            string[] titles = { GameText.Get("escritorio.office_screen.financas"), GameText.Get("escritorio.office_screen.melhorias"), GameText.Get("escritorio.office_screen.porte") };
            string[] icons = { "R$", "+", "P" };
            int[] tabs = { OfficeModal.HubFinance, OfficeModal.HubStack, OfficeModal.HubTier };
            for (int i = 0; i < 3; i++)
            {
                int tab = tabs[i];
                var tile = Ui.Button(names[i], menuTiles, "", Ui.ButtonStyle.Secondary, () => OpenHub(tab), 13);
                Ui.Box("Mark", tile.Rect, Theme.Safety).rectTransform.VBand(true, 0, 5);
                var icon = Ui.Box("Icon", tile.Rect, Theme.Safety).rectTransform;
                icon.Place(new Vector2(0, 1), new Vector2(16, -12), new Vector2(32, 32));
                icon.GetComponent<Image>().raycastTarget = false;
                Ui.Label("Glyph", icon, icons[i], Theme.Display, 18, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.Fill();
                var title = Ui.Label("Title", tile.Rect, titles[i], Theme.Display, 19, Theme.Text);
                title.rectTransform.Place(new Vector2(0, 1), new Vector2(58, -12), new Vector2(170, 30));
                title.raycastTarget = false;
                var status = Ui.Label("Status", tile.Rect, "", Theme.Mono, 11, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
                status.rectTransform.Anchor(0, 0, 1, 1, 16, 4, 8, 44);
                status.raycastTarget = false;
                tileStatus[i] = status;
                tileIcons[i] = icon;
                tileTitles[i] = title;
                tileRects[i] = tile.Rect;
                SceneObject.Attach(tile.Rect, titles[i]);
            }
        }

        /// <summary>Parede (16:9) ou embaixo da porta (4:3).</summary>
        void LayoutMenuTiles(bool onWall)
        {
            if (onWall)
            {
                menuTiles.Place(new Vector2(1, 1), new Vector2(-Margin, -(TopHeight + 36)), new Vector2(MenuWidth, 3 * MenuTileHeight + 2 * MenuTileGap));
                for (int i = 0; i < 3; i++)
                    tileRects[i].Place(new Vector2(0, 1), new Vector2(0, -i * (MenuTileHeight + MenuTileGap)), new Vector2(MenuWidth, MenuTileHeight));
            }
            else
            {
                // Em 4:3 os blocos são estreitos: ficam mais altos, para o texto de situação caber (ADR-0080).
                menuTiles.Place(new Vector2(0.5f, 1), new Vector2(0, -(DoorTop + DoorHeight + MenuTileGap * 2)), new Vector2(HubWidth, NarrowTileHeight));
                float w = (HubWidth - 2 * MenuTileGap) / 3;
                for (int i = 0; i < 3; i++)
                    tileRects[i].Place(new Vector2(0, 1), new Vector2(i * (w + MenuTileGap), 0), new Vector2(w, NarrowTileHeight));
            }
            for (int i = 0; i < 3; i++)
            {
                tileIcons[i].gameObject.SetActive(onWall);
                tileTitles[i].rectTransform.anchoredPosition = new Vector2(onWall ? 58 : 16, -12);
            }
        }

        /// <summary>A decoração e os blocos dependem da largura da tela: redesenha quando ela muda (4:3 a 16:9).</summary>
        void FitWidth()
        {
            float width = root.rect.width;
            if (Mathf.Approximately(width, lastWidth)) return;

            lastWidth = width;
            LayoutMenuTiles(width + 2 >= Margin + OverviewX + OverviewWidth + 10 + MenuWidth + Margin);
            BuildDecor();
        }
        /// <summary>
        /// Quadro de visão geral na parede (ADR-0060), à direita do ranking: caixa, fôlego, reputação, valor, dívida, folha
        /// e entregas. Clicar abre a visão geral completa.
        /// </summary>
        void BuildOverviewBoard()
        {
            var board = Ui.Button("OverviewBoard", root, "", Ui.ButtonStyle.Secondary, () => OpenHub(OfficeModal.HubOverview), 13);
            board.Rect.Place(new Vector2(0, 1), new Vector2(Margin + OverviewX, -(TopHeight + 36)), new Vector2(OverviewWidth, 300));
            Ui.Box("Stripe", board.Rect, Theme.Safety).rectTransform.HBand(true, 0, 6);
            var heading = Ui.Label("Heading", board.Rect, GameText.Get("office.overview"), Theme.MonoBold, 13, Theme.Safety);
            heading.rectTransform.HBand(true, 18, 18, 16, 16);
            heading.raycastTarget = false;
            var cashCaption = Ui.Label("CashCaption", board.Rect, GameText.Get("office.cash"), Theme.MonoBold, 11, Theme.TextMuted);
            cashCaption.rectTransform.HBand(true, 46, 14, 16, 16);
            cashCaption.raycastTarget = false;
            cashLabel = Ui.Label("Cash", board.Rect, "", Theme.Display, 38, Theme.Text);
            cashLabel.rectTransform.HBand(true, 60, 46, 16, 12);
            cashLabel.raycastTarget = false;
            statsLabel = Ui.Label("Stats", board.Rect, "", Theme.Body, 15, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            statsLabel.lineSpacing = 1.25f;
            statsLabel.rectTransform.HBand(true, 112, 176, 16, 12);
            statsLabel.raycastTarget = false;
            SceneObject.Attach(board.Rect, GameText.Get("office.hint.hub"));
        }

        /// <summary>
        /// O escritório cresce com o porte (ADR-0055, ADR-0059): a garagem tem portão de enrolar e caixas; depois vêm
        /// planta, quadro Kanban, recepção, bebedouro, mesa de RH, sofá, impressora, pingue-pongue, troféus, mesa do financeiro,
        /// fliperama e luminária (ADR-0080) e, no Gigante do software,
        /// o letreiro luminoso. Os objetos vão nas faixas do chão dos dois lados da coluna central; o que não cabe na
        /// tela fica de fora.
        /// </summary>
        void BuildDecor()
        {
            decorTier = company.Tier;
            for (int i = decor.childCount - 1; i >= 0; i--) Destroy(decor.GetChild(i).gameObject);

            int t = decorTier;
            bool garage = t == Tiers.Garage;
            grid.enabled = !garage;
            if (plant != null) plant.gameObject.SetActive(!garage);
            if (garage)
                for (float y = TopHeight + 14; y < WallBottom - 6; y += 26)
                    Ui.Box("Slat", decor, Theme.Rule).rectTransform.HBand(true, y, 4);
            if (t >= Tiers.Medium) Ui.Box("Accent", decor, Theme.Steel).rectTransform.HBand(true, TopHeight + 8, 6);
            if (t >= Tiers.Giant)
            {
                Ui.Box("Neon", decor, Theme.Safety).rectTransform.HBand(true, TopHeight + 28, 4);
                var sign = Ui.Box("NeonPlate", decor, Theme.Floor).rectTransform;
                sign.Place(new Vector2(0.5f, 1), new Vector2(0, -(TopHeight + 2)), new Vector2(Mathf.Max(240, (company.Data.name.Length + 22) * 13 + 40), 30));
                Ui.Label("NeonSign", sign, company.Data.name + (" " + GameText.Get("escritorio.office_screen.gigante_do_software")), Theme.Display, 20, Theme.Safety, TextAnchor.MiddleCenter).rectTransform.Fill();
            }

            float width = root.rect.width > 0 ? root.rect.width : Ui.RefWidth;
            float leftEnd = width / 2 - HubWidth / 2 - 24;
            float rightStart = width / 2 + HubWidth / 2 + 24;
            float rightEnd = server != null ? width + server.anchoredPosition.x - server.sizeDelta.x - 24 : width - 480;
            float x = Margin;
            bool onLeft = true;
            foreach (var p in DecorFor(t))
            {
                float w = OfficeProps.Size(p).x * PropScale;
                if (onLeft && x + w > leftEnd)
                {
                    onLeft = false;
                    x = rightStart;
                }
                if (!onLeft && x + w > rightEnd) continue;

                var img = Ui.Rect("Decor " + p, decor).gameObject.AddComponent<Image>();
                img.sprite = OfficeProps.Get(p);
                img.raycastTarget = false;
                img.rectTransform.Place(Vector2.zero, new Vector2(x, BottomHeight + 20), (Vector2)OfficeProps.Size(p) * PropScale);
                x += w + 30;
            }
        }

        /// <summary>O que o chão tem em cada porte, do mais importante para o menos (o fim da lista some em tela estreita).</summary>
        static List<OfficeProps.Prop> DecorFor(int t)
        {
            var list = new List<OfficeProps.Prop>();
            if (t == Tiers.Garage)
            {
                list.AddRange(new[] { OfficeProps.Prop.Boxes, OfficeProps.Prop.Boxes, OfficeProps.Prop.Lamp, OfficeProps.Prop.Boxes });
                return list;
            }
            list.Add(OfficeProps.Prop.Plant);
            list.Add(OfficeProps.Prop.Board);
            list.Add(t >= Tiers.Small ? OfficeProps.Prop.Reception : OfficeProps.Prop.Boxes);
            if (t >= Tiers.Small) list.Add(OfficeProps.Prop.WaterCooler);
            if (t >= Tiers.Medium) list.Add(OfficeProps.Prop.Hr);
            if (t >= Tiers.Small) list.Add(OfficeProps.Prop.Sofa);
            if (t >= Tiers.Medium) list.Add(OfficeProps.Prop.Printer);
            if (t >= Tiers.Medium) list.Add(OfficeProps.Prop.PingPong);
            if (t >= Tiers.Large) list.Add(OfficeProps.Prop.Trophies);
            if (t >= Tiers.Large) list.Add(OfficeProps.Prop.Bank);
            if (t >= Tiers.Large) list.Add(OfficeProps.Prop.Arcade);
            list.Add(OfficeProps.Prop.Lamp);
            if (t >= Tiers.Giant) list.Add(OfficeProps.Prop.Plant);
            return list;
        }

        void BuildTopBar()
        {
            var bar = Ui.Box("TopBar", root, Theme.PanelRaised).rectTransform;
            bar.HBand(true, 0, TopHeight);
            caption = Ui.Label("Caption", bar, "", Theme.MonoBold, 13, Theme.Safety);
            caption.rectTransform.HBand(true, 14, 18, 40, 0);
            Ui.Label("Title", bar, company.Data.name, Theme.Display, 44, Theme.Text).rectTransform.HBand(true, 32, 52, 40, 0);

            // Porte sempre à vista no topo (ADR-0055); a placa da parede só aparece onde cabe antes da porta.
            tierBadge = Ui.Button("TierBadge", bar, "", Ui.ButtonStyle.Ghost, () => OpenHub(OfficeModal.HubTier), 13);
            tierBadge.Rect.Place(new Vector2(0, 1), new Vector2(330, -6), new Vector2(300, 26));
            tierBadge.Label.alignment = TextAnchor.MiddleLeft;
            tierBadge.Label.color = Theme.Safety;

            var menu = Ui.Button("Menu", bar, GameText.Get("common.menu"), Ui.ButtonStyle.Ghost, GoToMenu, 24);
            menu.Rect.Place(new Vector2(1, 1), new Vector2(-40, -22), new Vector2(140, 52));
        }

        /// <summary>Mural de cortiça com as 3 propostas presas: clicar abre os contratos.</summary>
        void BuildMural()
        {
            var mural = Ui.Button("Mural", root, "", Ui.ButtonStyle.Secondary, ShowOffers);
            mural.Rect.Place(new Vector2(0, 1), new Vector2(Margin, -(TopHeight + 36)), new Vector2(560, 300));
            var cork = Ui.Box("Cork", mural.Rect, Theme.SafetyDark).rectTransform;
            cork.Anchor(0, 0, 1, 1, 14, 14, 14, 52);
            Ui.Label("Heading", mural.Rect, GameText.Get("office.mural"), Theme.Display, 26, Theme.Text).rectTransform.HBand(true, 10, 34, 18, 18);
            Ui.Label("Hint", mural.Rect, GameText.Get("office.mural.hint"), Theme.MonoBold, 12, Theme.Safety, TextAnchor.MiddleRight).rectTransform.HBand(true, 18, 20, 18, 18);
            muralButton = mural.Button;
            muralNotes = Ui.Rect("Notes", cork);
            muralNotes.Fill();
            muralRect = mural.Rect;
            SceneObject.Attach(mural.Rect, GameText.Get("office.hint.mural"));
        }

        void BuildLastContract()
        {
            var poster = Ui.Box("LastContract", root, Theme.Paper).rectTransform;
            poster.Place(new Vector2(0, 1), new Vector2(Margin + 590, -(TopHeight + 36)), new Vector2(400, 300));
            Ui.Box("Stripe", poster, Theme.Steel).rectTransform.HBand(true, 0, 8);
            Ui.Label("Heading", poster, GameText.Get("office.last"), Theme.MonoBold, 14, Theme.InkMuted).rectTransform.HBand(true, 24, 20, 24, 24);
            lastLabel = Ui.Label("Body", poster, "", Theme.Body, 17, Theme.Ink, TextAnchor.UpperLeft, wrap: true);
            lastLabel.lineSpacing = 1.15f;
            lastLabel.rectTransform.HBand(true, 52, 236, 24, 24);
        }

        /// <summary>Quadro do ranking de mercado (ADR-0027): a meta visível da campanha.</summary>
        void BuildRanking()
        {
            var board = Ui.Box("Ranking", root, Theme.PanelRaised).rectTransform;
            board.Place(new Vector2(0, 1), new Vector2(Margin + 1010, -(TopHeight + 36)), new Vector2(250, 300));
            Ui.Box("Stripe", board, Theme.Safety).rectTransform.HBand(true, 0, 6);
            Ui.Label("Heading", board, GameText.Get("office.ranking"), Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 18, 18, 16, 16);
            // ADR-0048: duas abas, reputação e valor de mercado.
            reputationTab = Ui.Button("TabReputation", board, GameText.Get("office.ranking.reputation"), Ui.ButtonStyle.Ghost, () => ShowRanking(RankingKind.Reputation), 12);
            reputationTab.Rect.Place(new Vector2(0, 1), new Vector2(12, -44), new Vector2(110, 30));
            valueTab = Ui.Button("TabValue", board, GameText.Get("office.ranking.value"), Ui.ButtonStyle.Ghost, () => ShowRanking(RankingKind.MarketValue), 13);
            valueTab.Rect.Place(new Vector2(0, 1), new Vector2(128, -44), new Vector2(110, 30));
            rankingLabel = Ui.Label("List", board, "", Theme.Mono, 14, Theme.Text, TextAnchor.UpperLeft);
            rankingLabel.lineSpacing = 1.4f;
            rankingLabel.rectTransform.HBand(true, 84, 206, 16, 12);
        }

        void ShowRanking(RankingKind kind)
        {
            rankingKind = kind;
            RefreshRanking();
        }

        /// <summary>
        /// Sala do projeto no centro do chão, entre Dev e QA (ADR-0061): uma porta grande com o cliente do contrato e o
        /// botão de entrar. A equipe entra por ela ao começar e sai por ela ao voltar.
        /// </summary>
        void BuildCenter()
        {
            var frame = Ui.Box("Door", root, Theme.Rule).rectTransform;
            frame.Place(new Vector2(0.5f, 1), new Vector2(0, -DoorTop), new Vector2(HubWidth, DoorHeight));
            doorFrame = frame;
            var door = frame.gameObject.AddComponent<Button>();
            door.transition = Selectable.Transition.None;
            door.onClick.AddListener(EnterProject);
            doorButton = door;
            SceneObject.Attach(frame, GameText.Get("office.hint.door"));
            Ui.Label("Sign", frame, GameText.Get("office.door"), Theme.MonoBold, 16, Theme.Text, TextAnchor.MiddleCenter).rectTransform.HBand(true, 10, 24, 16, 16);
            var leaf = Ui.Box("Leaf", frame, Theme.CrewChairDark).rectTransform;
            leaf.Anchor(0, 0, 1, 1, 14, 0, 14, 42);
            doorLeaf = leaf.GetComponent<Image>();
            Ui.Box("Glass", leaf, Theme.Panel).rectTransform.HBand(true, 18, 70, 40, 40);
            Ui.Box("Knob", leaf, Theme.Safety).rectTransform.Place(new Vector2(1, 0.5f), new Vector2(-18, -20), new Vector2(12, 12));
            doorClient = Ui.Label("Client", leaf, "", Theme.Display, 26, Theme.Safety, TextAnchor.MiddleCenter, wrap: true);
            doorClient.rectTransform.HBand(true, 22, 62, 48, 48);
            doorClient.raycastTarget = false;
            var enter = Ui.Button("Enter", leaf, GameText.Get("office.door.enter"), Ui.ButtonStyle.Primary, EnterProject, 22);
            enter.Rect.HBand(false, 24, 56, 50, 50);
            doorAction = enter.Rect;
            doorActionLabel = enter.Label;
            noProject = Ui.Label("NoProject", leaf, GameText.Get("office.door.none"), Theme.MonoBold, 14, Theme.TextMuted, TextAnchor.MiddleCenter, wrap: true).rectTransform;
            noProject.HBand(false, 30, 60, 30, 30);
        }

        /// <summary>O resumo de cada bloco: o que pede atenção aparece em amarelo.</summary>
        void RefreshTiles(int runway)
        {
            int offers = company.InvestorOffers.Count;
            SetTile(0, (runway >= 999 ? GameText.Get("escritorio.office_screen.sem_folha") : (GameText.Get("escritorio.office_screen.folego_de") + " ") + runway + (" " + GameText.Get("escritorio.office_screen.dias"))) + "\n" +
                       (company.TotalDebt > 0 ? (GameText.Get("escritorio.office_screen.deve") + " ") + Theme.MoneyShort(company.TotalDebt) : offers > 0 ? GameText.Plural("escritorio.office_screen.investors_waiting", offers) : GameText.Get("escritorio.office_screen.sem_dividas")),
                runway < 25 || company.TotalDebt > 0 || offers > 0);
            int used = company.LevelsOwned, open = company.LevelsAvailable;
            // Contrato ativo (ADR-0070): o bloco já diz que as melhorias esperam o fim do projeto.
            SetTile(1, used + (" " + GameText.Get("escritorio.office_screen.em_uso_n")) + (company.HasActive ? GameText.Get("escritorio.office_screen.travado_no_projeto") : open > 0 ? open + (" " + GameText.Get("escritorio.office_screen.para_comprar")) : GameText.Get("escritorio.office_screen.nada_novo")), open > 0 && !company.HasActive);
            var next = company.NextTier;
            if (next == null) SetTile(2, company.CurrentTier.Name + (" " + GameText.Get("escritorio.office_screen.no_topo")), false);
            else
            {
                var goals = company.NextTierProgress;
                int done = goals.FindAll(g => g.Done).Count;
                SetTile(2, company.CurrentTier.Name + (GameText.Get("escritorio.office_screen.nmetas") + " ") + done + (" " + GameText.Get("escritorio.office_screen.de") + " ") + goals.Count + (" " + GameText.Get("escritorio.office_screen.para_virar") + " ") + next.Name, done == goals.Count - 1);
            }
        }

        void SetTile(int i, string text, bool attention)
        {
            tileStatus[i].text = text;
            tileStatus[i].color = attention ? Theme.Safety : Theme.TextMuted;
        }

        /// <summary>Chão: as áreas da equipe com uma mesa por estação do porte e, no canto, o que o escritório já tem.</summary>
        void BuildFloor()
        {
            // Desenvolvimento preso à esquerda e Testes à direita: cabe de 4:3 a 16:9.
            BuildZone(GameText.Get("office.zone.dev"), 0, Margin, DevZoneWidth);
            BuildZone(GameText.Get("office.zone.test"), 1, -Margin, TestZoneWidth);
            BuildCenter();
            crew = Ui.Rect("Crew", root);
            crew.Fill();
            BuildProps();
        }

        /// <summary>
        /// Objetos do canto direito: servidor, estante, planta e café. São cenário (ADR-0058): a gestão fica no menu da
        /// empresa e nas mesas. O café ainda manda alguém para uma pausa.
        /// </summary>
        void BuildProps()
        {
            var right = new Vector2(1, 0);
            float x = -Margin;
            coffee = Prop("Coffee", OfficeProps.Prop.Coffee, right, x, PropScale, null, null);
            x -= coffee.sizeDelta.x + PropGap;
            plant = Prop("Plant", OfficeProps.Prop.Plant, right, x, PropScale, null, null);
            x -= plant.sizeDelta.x + PropGap;
            shelf = Prop("Shelf", OfficeProps.Prop.Shelf, right, x, PropScale, null, null);
            x -= shelf.sizeDelta.x + PropGap * 2;
            server = Prop("Server", OfficeProps.Prop.Server, right, x, 4, null, null);
            Ui.Label("CoffeeSign", coffee, GameText.Get("office.coffee"), Theme.MonoBold, 11, Theme.TextMuted, TextAnchor.MiddleCenter)
                .rectTransform.HBand(true, -18, 14, -20, -20);
            StartCoroutine(BlinkServer());
        }

        /// <summary>Objeto do chão. Com <paramref name="hint"/>, vira objeto clicável com destaque.</summary>
        RectTransform Prop(string name, OfficeProps.Prop p, Vector2 anchor, float x, int scale, string hint, System.Action onClick)
        {
            var size = (Vector2)OfficeProps.Size(p) * scale;
            RectTransform rt;
            if (hint != null) rt = SceneObject.Create(name, root, OfficeProps.Get(p), size, hint, onClick).Rect;
            else
            {
                var img = Ui.Rect("Prop " + name, root).gameObject.AddComponent<Image>();
                img.sprite = OfficeProps.Get(p);
                img.raycastTarget = false;
                rt = img.rectTransform;
            }
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(anchor.x, 0);
            rt.anchoredPosition = new Vector2(x, BottomHeight + 20);
            rt.sizeDelta = size;
            return rt;
        }

        void Tip(string key)
        {
            message.text = GameText.Get(key);
            Tween.Flash(message, Theme.Safety);
        }

        /// <summary>As luzes do servidor piscam devagar: o escritório parece ligado.</summary>
        IEnumerator BlinkServer()
        {
            var art = server.GetComponent<Image>();
            var wait = new WaitForSeconds(0.7f);
            bool dim = false;
            while (true)
            {
                yield return wait;
                dim = !dim;
                art.color = dim ? new Color(0.85f, 0.85f, 0.85f) : Color.white;
            }
        }

        void BuildZone(string title, float side, float x, float width)
        {
            var zone = Ui.Box("Zone " + title, root, new Color(1, 1, 1, 0.03f)).rectTransform;
            zone.Place(new Vector2(side, 1), new Vector2(x, -ZoneTop), new Vector2(width, 300));
            var tape = Ui.Hazard("Tape", zone, 0.5f);
            tape.rectTransform.HBand(true, 0, 6);
            Ui.SetHazardTiling(tape, width, 6);
            Ui.Label("Title", zone, title, Theme.MonoBold, 14, Theme.TextMuted).rectTransform.HBand(true, 16, 20, 20, 20);
        }

        void BuildBottom()
        {
            var bar = Ui.Box("BottomBar", root, Theme.PanelRaised).rectTransform;
            bar.HBand(false, 0, BottomHeight);
            Ui.Box("Rule", bar, Theme.Safety).rectTransform.VBand(true, 0, 6);
            message = Ui.Label("Message", bar, "", Theme.Body, 21, Theme.Text, TextAnchor.MiddleLeft, wrap: true);
            message.rectTransform.Anchor(0, 0, 1, 1, 32, 12, 32, 12);
        }

        // ---- Estado -----------------------------------------------------------------------

        void OnChanged()
        {
            CompanyStore.Save();
            Refresh();
            // Contratou: a mesa deixou de estar livre e a vaga fechou.
            if (vacancy.IsOpen && !company.IsRecruiting && !company.HasFreeSeat) vacancy.Hide();
            // Promover ou quitar um empréstimo pode completar as metas do porte.
            if (company.HasNewTier && !tierUp.IsOpen) tierUp.Show();
            ShowMentor();
        }

        /// <summary>
        /// Téo (ADR-0072): a próxima fala do escritório ainda não vista, se houver e se nenhuma estiver na tela. Ao terminar,
        /// marca como vista, salva e passa para a seguinte (uma compra pode liberar mais de uma mecânica).
        /// </summary>
        void ShowMentor()
        {
            if (MentorTour.IsRunning || company == null || company.IsBankrupt || !CompanyStore.HasCampaign) return;

            var topic = MentorGuide.Next(company, MentorPlace.Office);
            if (topic == null) return;

            // Tour guiado (ADR-0075): fundo desfocado, o que o Téo cita fica nítido.
            MentorTour.Run(root, topic, () =>
            {
                company.MarkMentorSeen(topic.Id);
                // PULAR TOUR pula tudo o que estava na fila desta tela, e não só a apresentação aberta.
                if (MentorTour.LastSkipped) MentorGuide.SkipAll(company, MentorPlace.Office);
                CompanyStore.Save();
                if (!MentorTour.LastSkipped) ShowMentor();
            });
        }

        /// <summary>O painel de testes pode trocar a empresa inteira: redesenha tudo e mostra o porte novo.</summary>
        void OnDevChanged()
        {
            CompanyStore.Save();
            company = CompanyStore.Current;
            Refresh();
            if (company.HasNewTier && !tierUp.IsOpen) tierUp.Show();
        }

        void Refresh()
        {
            var d = company.Data;
            caption.text = CompanyStore.IsScenario ? GameText.Format("office.scenario.caption", Difficulties.Name(d.difficulty).ToUpperInvariant())
                : GameText.Format("office.caption", Difficulties.Name(d.difficulty).ToUpperInvariant());
            var contract = company.Active?.Progressive == true ? company.ResumeProject() : null;
            activeCrew = contract?.Team;
            int cash = contract?.Budget ?? company.Cash;
            int weekly = company.WeeklyOperatingCost;
            cashLabel.text = Theme.Money(cash);
            cashLabel.color = cash < 0 ? Theme.Error : Theme.Text;
            int runway = weekly > 0 ? Mathf.Max(0, cash) / weekly : 999;
            statsLabel.text =
                GameText.Get("escritorio.office_screen.folego_b") + (runway >= 999 ? "-" : runway + (" " + GameText.Get("escritorio.office_screen.dias"))) + GameText.Get("escritorio.office_screen.b_de_folha_n") +
                (GameText.Get("escritorio.office_screen.reputacao") + " ") + Theme.Thousands(company.ReputationPoints) + " · " + company.Position + GameText.Get("escritorio.office_screen.no_ranking_n") +
                (GameText.Get("escritorio.office_screen.valor") + " ") + Theme.MoneyShort(company.MarketValue) + " · " + company.ValuePosition + GameText.Get("escritorio.office_screen.em_valor_n") +
                (company.TotalDebt > 0 ? (GameText.Get("escritorio.office_screen.color_e0533d_deve") + " ") + Theme.Money(company.TotalDebt) + "</color>" : GameText.Get("escritorio.office_screen.sem_dividas")) + (" " + GameText.Get("escritorio.office_screen.folha") + " ") + Theme.Money(company.Payroll) + GameText.Get("pessoas.salary.per_week") + "\n" +
                d.completed + (" " + GameText.Get("escritorio.office_screen.entregas") + " ") + d.failed + (" " + GameText.Get("escritorio.office_screen.com_multa"));
            doorAction.gameObject.SetActive(company.HasActive);
            doorButton.interactable = company.HasActive;
            noProject.gameObject.SetActive(!company.HasActive);
            bool nextPhase = contract?.Phase == GamePhase.BetweenPhases;
            doorClient.text = nextPhase ? contract.Def.finalDeliveryName : company.HasActive ? company.Active.client : "";
            doorActionLabel.text = contract?.Def.sequentialDelivery == true
                ? GameText.Get(nextPhase || contract.ContractPhaseIndex == 2 ? "escritorio.phase.enter_ii" : "escritorio.phase.enter_i")
                : GameText.Get("office.door.enter");
            RefreshNotes();
            RefreshLast();
            RefreshRanking();
            RebuildCrew();
            RefreshTier();
            RefreshTiles(runway);
            message.text = MessageText();
        }

        void RefreshTier()
        {
            if (decorTier != company.Tier) BuildDecor();
            var next = company.NextTier;

            int done = company.NextTierProgress.FindAll(g => g.Done).Count, total = company.NextTierProgress.Count;
            tierBadge.Label.text = GameText.Get("tier.plaque") + ": " + company.CurrentTier.Name.ToUpperInvariant() +
                                   (next == null ? "" : (" " + GameText.Get("escritorio.office_screen.metas") + " ") + done + "/" + total + (" " + GameText.Get("escritorio.office_screen.para") + " ") + next.Short.ToUpperInvariant());
        }

        void RefreshNotes()
        {
            for (int i = muralNotes.childCount - 1; i >= 0; i--) Destroy(muralNotes.GetChild(i).gameObject);

            var list = company.Offers;
            for (int i = 0; i < list.Count; i++)
            {
                var o = list[i];
                var note = Ui.Box("Note" + i, muralNotes, Theme.Paper).rectTransform;
                note.Place(new Vector2(0, 1), new Vector2(16 + i * 176, -20), new Vector2(160, 196));
                note.localRotation = Quaternion.Euler(0, 0, (i - 1) * -2.5f);
                Ui.Box("Pin", note, Theme.Error).rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(12, 12));
                Ui.Box("Fit", note, OffersPanel.FitColor(o.fit)).rectTransform.HBand(true, 24, 6, 14, 14);
                Ui.Label("FitName", note, OfficeContent.FitName(o.fit), Theme.MonoBold, 12, Theme.InkMuted).rectTransform.HBand(true, 38, 16, 14, 14);
                Ui.Label("Client", note, o.client, Theme.Display, 22, Theme.Ink, TextAnchor.UpperLeft, wrap: true).rectTransform.HBand(true, 58, 80, 14, 14);
                Ui.Label("Value", note, Theme.Money(o.value), Theme.MonoBold, 16, Theme.Ink).rectTransform.HBand(false, 14, 22, 14, 14);
            }
            muralButton.interactable = !company.HasActive && !company.IsBankrupt;
        }

        void RefreshLast()
        {
            var s = company.Last;
            if (s == null)
            {
                lastLabel.text = GameText.Get("office.last.none");
                return;
            }

            lastLabel.text = s.client + "\n" +
                             GameText.Format(s.deliveredLate ? "office.last.delivered_late" : s.completed ? "office.last.delivered" : "office.last.failed", s.delivered, s.total) + "\n" +
                             GameText.Format("office.last.revenue", Theme.Money(s.earned + s.performanceBonus)) + (s.fine > 0 ? GameText.Format("office.last.fine", Theme.Money(-s.fine)) : "") + "\n" +
                             GameText.Format("office.last.cost", Theme.Money(-s.cost)) + (s.interest > 0 ? GameText.Format("office.last.interest", Theme.Money(s.interest)) : "") + "\n" +
                             GameText.Format("office.last.profit", Theme.Money(s.Profit)) + (s.repaid > 0 ? GameText.Format("office.last.repaid", Theme.Money(s.repaid)) : "") +
                             (s.loanPaid > 0 ? GameText.Format("office.last.loan", Theme.Money(s.loanPaid)) : "") + "\n" +
                             GameText.Format("office.last.reputation", s.reputationBefore, s.reputationAfter);
        }

        void RefreshRanking()
        {
            var ranking = company.RankingBy(rankingKind);
            var lines = new List<string>();
            for (int i = 0; i < ranking.Count; i++)
            {
                var e = ranking[i];
                string score = rankingKind == RankingKind.Reputation ? Theme.Thousands(e.Reputation) : Theme.MoneyShort(e.Value);
                string name = (i + 1) + ". " + e.Name;
                int nameWidth = 25 - score.Length;
                if (name.Length > nameWidth) name = name.Substring(0, nameWidth - 1) + "…";
                string line = name.PadRight(nameWidth) + " " + score;
                lines.Add(e.IsPlayer ? "<color=#F2B705><b>" + line + "</b></color>" : line);
            }
            rankingLabel.text = string.Join("\n", lines);
            reputationTab.Label.color = rankingKind == RankingKind.Reputation ? Theme.Safety : Theme.TextMuted;
            valueTab.Label.color = rankingKind == RankingKind.MarketValue ? Theme.Safety : Theme.TextMuted;
        }

        /// <summary>A equipe da empresa nas mesas da sua área; o espaço entre as mesas encolhe quando a equipe cresce.</summary>
        void RebuildCrew()
        {
            foreach (var w in workers) Destroy(w.gameObject);
            workers.Clear();
            workerDefs.Clear();
            crewVersion++;
            if (walker != null) Destroy(walker.gameObject);
            walker = null;

            foreach (var e in emptyDesks) Destroy(e.gameObject);
            emptyDesks.Clear();

            var team = company.Data.team;
            var devs = team.FindAll(m => m.skill == Skill.Development);
            var testers = team.FindAll(m => m.skill == Skill.Testing);
            // Mesas livres do porte (ADR-0058): vão para a área com mais espaço sobrando.
            int devEmpty = 0, testEmpty = 0;
            for (int i = company.Seats - team.Count; i > 0; i--)
            {
                if ((devs.Count + devEmpty) / DevZoneWidth <= (testers.Count + testEmpty) / TestZoneWidth) devEmpty++;
                else testEmpty++;
            }
            PlaceArea(devs, devEmpty, 0, Margin + 40, DevZoneWidth);
            PlaceArea(testers, testEmpty, 1, Margin + 40, TestZoneWidth);
        }

        void PlaceArea(List<DeveloperDef> members, int empty, float side, float inset, float zoneWidth)
        {
            float width = Crew.W * WorkerScale;
            int count = members.Count + empty;
            float slot = count <= 1 ? MaxSlot : Mathf.Min(MaxSlot, (zoneWidth - 80 - width) / (count - 1));
            for (int i = 0; i < count; i++)
            {
                float x = side == 0 ? inset + i * slot : -inset - (count - 1 - i) * slot;
                if (i >= members.Count)
                {
                    EmptyDesk(side, x);
                    continue;
                }

                var m = members[i];
                var w = WorkerView.Create(crew, m.appearance, WorkerScale, true, m.skill);
                w.Rect.Place(new Vector2(side, 1), new Vector2(x, -(ZoneTop + 70)), w.Rect.sizeDelta);
                w.SetName(m.name + " · " + ColumnView.SeniorityTag(m.seniority));
                ShowState(w, m);
                w.SetClickable(true);
                w.Clicked += () => profile.ShowFor(m, false);
                SceneObject.Attach(w.Rect, GameText.Format("office.hint.person", m.name));
                workers.Add(w);
                workerDefs.Add(m);
            }
        }

        /// <summary>Estação livre: cadeira vazia na mesa; clicar abre a vaga no RH (ADR-0058).</summary>
        void EmptyDesk(float side, float x)
        {
            var w = WorkerView.Create(crew, 0, WorkerScale, true);
            w.name = "EmptyDesk" + emptyDesks.Count;
            w.Rect.Place(new Vector2(side, 1), new Vector2(x, -(ZoneTop + 70)), w.Rect.sizeDelta);
            w.SetName(GameText.Get("office.desk.free"));
            bool open = company.IsRecruiting;
            w.Set(Pose.Absent, GameText.Get(open ? "office.desk.open" : "office.desk.hire"), open ? Theme.Safety : Theme.TextMuted);
            var button = w.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => vacancy.Show());
            w.SetClickable(true);
            SceneObject.Attach(w.Rect, GameText.Get("office.hint.desk"));
            emptyDesks.Add(w.Rect);
        }

        // ---- Pessoas andando ----------------------------------------------------------------

        enum Errand
        {
            Coffee,
            Mural,
            Desk,
            Server,
            Shelf,
            Plant
        }

        /// <summary>
        /// Entre projetos, uma pessoa por vez levanta da mesa e vai ao café, ao mural, à mesa de um colega ou ao
        /// servidor. As visitas acompanham o porte e mostram uma fala curta no destino.
        /// </summary>
        IEnumerator Errands()
        {
            float waited = 0;
            while (true)
            {
                yield return null;
                waited += Time.deltaTime;
                if (waited < ErrandEvery) continue;

                waited = 0;
                if (parading || company.IsBankrupt || workers.Count == 0 || OptionsStore.Current.reduceMotion) continue;

                int n = nextErrand++;
                int index = n % workers.Count;
                var member = workerDefs[index];
                var current = activeCrew?.Find(member.id);
                var saved = company.Data.wellbeing.Find(d => d.id == member.id);
                if (current != null ? current.OnVacation || current.IsExhausted
                    : saved != null && (saved.vacationWeeksLeft > 0 || saved.stamina < TeamState.ExhaustedBelow)) continue;

                int destinations = Mathf.Min(6, 2 + company.Tier);
                var errand = (Errand)((n / workers.Count + n) % destinations);
                if (errand == Errand.Desk && workers.Count < 2) errand = Errand.Coffee;
                yield return Trip(index, errand, n / destinations, crewVersion);
            }
        }

        IEnumerator Trip(int index, Errand errand, int n, int version)
        {
            var desk = workers[index];
            var member = workerDefs[index];
            // Corredor entre as mesas e as estações; no café a pessoa para logo atrás da máquina.
            float y = LocalOf(coffee, new Vector2(0.5f, 0)).y + CorridorAbove;
            var start = new Vector2(LocalOf(desk.Rect, new Vector2(0.5f, 0)).x, y);
            var spot = new Vector2(DestinationX(errand, index), y);
            string line = GameText.Get(LineOf(errand, n));

            desk.Set(Pose.Absent, GameText.Get(errand == Errand.Coffee ? "office.state.coffee" : "office.state.away"), Theme.TextMuted);
            walker = WorkerView.Create(crew, member.appearance, WalkerScale, false, member.skill);
            walker.Rect.anchorMin = walker.Rect.anchorMax = new Vector2(0.5f, 0.5f);
            walker.Rect.pivot = new Vector2(0.5f, 0);
            walker.Rect.anchoredPosition = start;
            walker.Set(Pose.Walk, "", Theme.Text);

            yield return Walk(start, spot, version);
            if (version == crewVersion && walker != null)
            {
                walker.Hold(errand == Errand.Coffee);
                walker.Set(errand == Errand.Coffee ? Pose.Walk : Pose.Idle, "", Theme.Text);
                var balloon = Balloon(walker.Rect, line);
                yield return new WaitForSeconds(ErrandPause);
                if (balloon != null) Destroy(balloon.gameObject);
            }
            if (version == crewVersion && walker != null)
            {
                walker.Hold(false);
                walker.Set(Pose.Walk, "", Theme.Text);
            }
            yield return Walk(spot, start, version);

            if (version != crewVersion) yield break;
            if (walker != null) Destroy(walker.gameObject);
            walker = null;
            ShowState(desk, member);
        }

        float DestinationX(Errand errand, int index)
        {
            switch (errand)
            {
                case Errand.Mural: return LocalOf(muralRect, new Vector2(0.5f, 0)).x;
                case Errand.Shelf: return LocalOf(shelf, new Vector2(0.5f, 0)).x;
                case Errand.Plant: return LocalOf(plant, new Vector2(0.5f, 0)).x;
                case Errand.Server: return LocalOf(server, new Vector2(0.5f, 0)).x;
                case Errand.Desk:
                    var mate = workers[(index + 1) % workers.Count];
                    return LocalOf(mate.Rect, new Vector2(0.5f, 0)).x + 70;
                default: return LocalOf(coffee, new Vector2(0.5f, 0)).x;
            }
        }

        string LineOf(Errand errand, int n)
        {
            if (errand == Errand.Shelf) return n % 2 == 0 ? "office.chat.shelf.0" : "office.chat.shelf.1";
            if (errand == Errand.Plant) return n % 2 == 0 ? "office.chat.plant.0" : "office.chat.plant.1";
            if (company.HasActive && errand == Errand.Desk) return "office.chat.active.desk";
            if (company.HasActive && errand == Errand.Mural) return "office.chat.active.mural";
            var lines = errand == Errand.Mural ? MuralLines : errand == Errand.Desk ? DeskLines : errand == Errand.Server ? ServerLines : CoffeeLines;
            return lines[n % lines.Length];
        }

        /// <summary>Balão de fala em papel acima da cabeça, com a ponta para baixo.</summary>
        static RectTransform Balloon(RectTransform walker, string text)
        {
            var b = Ui.Box("Balloon", walker, Theme.Paper).rectTransform;
            b.anchorMin = b.anchorMax = new Vector2(0.5f, 1);
            b.pivot = new Vector2(0.5f, 0);
            b.sizeDelta = new Vector2(Mathf.Clamp(text.Length * 9 + 28, 120, 360), 36);
            b.anchoredPosition = new Vector2(0, 14);
            b.GetComponent<Image>().raycastTarget = false;
            Ui.Box("Tail", b, Theme.Paper).rectTransform.Place(new Vector2(0.5f, 0), new Vector2(0, -6), new Vector2(12, 8));
            var label = Ui.Label("Text", b, text, Theme.MonoBold, 14, Theme.Ink, TextAnchor.MiddleCenter);
            label.raycastTarget = false;
            label.rectTransform.Fill();
            Tween.Pop(b, 1.1f, 0.2f);
            SynthAudioService.Instance.Play(Sfx.Chat);
            return b;
        }
        IEnumerator Walk(Vector2 from, Vector2 to, int version)
        {
            float duration = Vector2.Distance(from, to) / WalkSpeed;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                if (version != crewVersion || walker == null) yield break;
                walker.Rect.anchoredPosition = Vector2.Lerp(from, to, t / duration);
                yield return null;
            }
            if (version == crewVersion && walker != null) walker.Rect.anchoredPosition = to;
        }

        /// <summary>Ponto de um retângulo (0..1 dentro dele) no espaço da camada da equipe.</summary>
        Vector2 LocalOf(RectTransform rt, Vector2 normalized)
        {
            var r = rt.rect;
            var local = new Vector2(r.xMin + r.width * normalized.x, r.yMin + r.height * normalized.y);
            return crew.InverseTransformPoint(rt.TransformPoint(local));
        }

        void ShowState(WorkerView w, DeveloperDef m)
        {
            var last = company.Last;
            string area = GameText.Get(m.skill == Skill.Development ? "office.area.dev" : "office.area.test");
            var current = activeCrew?.Find(m.id);
            var saved = company.Data.wellbeing.Find(d => d.id == m.id);
            int stamina = current?.Stamina ?? saved?.stamina ?? 100;
            bool onVacation = current?.OnVacation ?? (saved?.vacationWeeksLeft > 0);
            bool vacationBooked = (current?.VacationStartsIn ?? saved?.vacationStartsIn ?? 0) > 0;
            bool absentLastWeek = current?.AbsentLastWeek ?? saved?.absentLastWeek ?? false;
            if (company.IsBankrupt) w.Set(Pose.Absent, GameText.Get("office.state.bankrupt"), Theme.Error);
            else if (onVacation) w.Set(Pose.Absent, GameText.Get("quadro.column_view_team.ferias"), Theme.Steel);
            else if (stamina < TeamState.ExhaustedBelow) w.Set(Pose.Tired, GameText.Get("crew.exhausted"), Theme.Error);
            else if (vacationBooked) w.Set(Pose.Idle, GameText.Get("pessoas.availability.vacation_next"), Theme.Partial);
            else if (absentLastWeek) w.Set(Pose.Idle, GameText.Get("pessoas.availability.absence_short"), Theme.Partial);
            else if (stamina < TeamState.VacationRecommendedBelow) w.Set(Pose.Tired, GameText.Get("pessoas.availability.vacation_recommended"), Theme.Partial);
            else if (company.HasActive) w.Set(Pose.Work, GameText.Get("office.state.project"), Theme.Safety);
            else if (Hiring.CanPromote(m)) w.Set(Pose.Happy, GameText.Get("office.state.promote"), Theme.Safety);
            else if (last != null && last.completed) w.Set(Pose.Happy, GameText.Get("office.state.delivered"), Theme.Ok);
            else if (last != null) w.Set(Pose.Stuck, GameText.Get("office.state.fined"), Theme.Error);
            else w.Set(Pose.Idle, GameText.Format("office.state.free", area), Theme.TextMuted);
        }

        string MessageText()
        {
            if (company.IsBankrupt) return GameText.Get("office.msg.bankrupt");
            if (company.HasActive)
                return GameText.Format("office.msg.active", company.Active.client);

            var s = company.Last;
            if (s == null)
                return GameText.Get("office.msg.welcome");
            if (company.IsAiUnlocked(AiPlan.Assistant) && company.Data.aiPlan == AiPlan.None && company.Tier == Tiers.Micro)
                return GameText.Get("office.msg.ai");
            if (company.Data.debt > 0)
                return GameText.Format("office.msg.debt", Theme.Money(company.DailyInterest));
            return s.completed
                ? GameText.Get("office.msg.delivered")
                : GameText.Get("office.msg.failed");
        }

        // ---- Equipe entrando e saindo pela porta (ADR-0061) ------------------------------------

        /// <summary>Entrar no projeto: cada pessoa levanta da mesa e anda até a porta; quando a última entra, o quadro abre.</summary>
        IEnumerator WalkIntoProject()
        {
            parading = true;
            Block(true);
            StopErrand();
            doorLeaf.color = Theme.Ink;
            SynthAudioService.Instance.Play(Sfx.Whoosh);
            var door = DoorPoint();
            int running = 0;
            for (int i = 0; i < workers.Count; i++)
            {
                var desk = workers[i];
                var from = LocalOf(desk.Rect, new Vector2(0.5f, 0));
                desk.Set(Pose.Absent, "", Theme.TextMuted);
                running++;
                StartCoroutine(Parade(workerDefs[i].appearance, from, door, () => running--));
                yield return new WaitForSeconds(ParadeStagger);
            }
            while (running > 0) yield return null;
            yield return new WaitForSeconds(0.15f);

            GameSession.OfficeRun = true;
            SceneManager.LoadScene(GameSession.GameScene);
        }

        /// <summary>De volta do projeto: a equipe sai pela porta e cada um volta para a sua mesa.</summary>
        IEnumerator WalkOutOfProject()
        {
            parading = true;
            yield return null; // espera o layout para as posições valerem
            doorLeaf.color = Theme.Ink;
            var door = DoorPoint();
            foreach (var w in workers) w.Set(Pose.Absent, "", Theme.TextMuted);
            int running = 0;
            for (int i = 0; i < workers.Count; i++)
            {
                var desk = workers[i];
                var member = workerDefs[i];
                var to = LocalOf(desk.Rect, new Vector2(0.5f, 0));
                running++;
                StartCoroutine(Parade(member.appearance, door, to, () =>
                {
                    running--;
                    if (desk != null) ShowState(desk, member);
                }));
                yield return new WaitForSeconds(ParadeStagger);
            }
            while (running > 0) yield return null;
            doorLeaf.color = Theme.CrewChairDark;
            parading = false;
        }

        IEnumerator Parade(int appearance, Vector2 from, Vector2 to, System.Action done)
        {
            var w = WorkerView.Create(crew, appearance, WalkerScale, false);
            w.Rect.anchorMin = w.Rect.anchorMax = new Vector2(0.5f, 0.5f);
            w.Rect.pivot = new Vector2(0.5f, 0);
            w.Rect.anchoredPosition = from;
            w.Set(Pose.Walk, "", Theme.Text);
            float duration = Mathf.Max(0.3f, Vector2.Distance(from, to) / ParadeSpeed);
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                if (w == null) break;
                w.Rect.anchoredPosition = Vector2.Lerp(from, to, t / duration);
                yield return null;
            }
            if (w != null) Destroy(w.gameObject);
            done();
        }

        /// <summary>O pé da porta, no espaço da camada da equipe.</summary>
        Vector2 DoorPoint() => LocalOf(doorFrame, new Vector2(0.5f, 0)) + new Vector2(0, 6);

        /// <summary>Durante a entrada ninguém clica em nada: um véu transparente segura os cliques.</summary>
        void Block(bool on)
        {
            if (blocker == null)
            {
                blocker = Ui.Box("ParadeBlocker", root, new Color(0, 0, 0, 0), raycast: true).rectTransform;
                blocker.Fill();
            }
            blocker.gameObject.SetActive(on);
            blocker.SetAsLastSibling();
        }

        /// <summary>Interrompe a ida ao café de alguém: a pessoa volta para a mesa na hora.</summary>
        void StopErrand()
        {
            crewVersion++;
            if (walker != null) Destroy(walker.gameObject);
            walker = null;
        }

        // ---- Intenções do jogador ---------------------------------------------------------

        void ShowOffers()
        {
            if (company.HasActive || company.IsBankrupt) return;

            offers.Show();
        }

        void Accept(ProjectOffer offer)
        {
            if (!company.Accept(offer.id)) return;

            SynthAudioService.Instance.Play(Sfx.Coin);

            CompanyStore.Save();
            offers.Hide();
            Refresh();
            EnterProject();
        }

        /// <summary>A equipe entra pela porta (ADR-0061) e o quadro do contrato abre.</summary>
        void EnterProject()
        {
            if (!company.HasActive || parading) return;

            StartCoroutine(WalkIntoProject());
        }

        /// <summary>Depois da falência: o menu abre direto na fundação de outra empresa (a falida continua nos saves).</summary>
        void NewCompany()
        {
            GameSession.OpenNewCampaign = true;
            GoToMenu();
        }

        void GoToMenu()
        {
            GameSession.OfficeRun = false;
            SceneManager.LoadScene(GameSession.MenuScene);
        }
    }
}
