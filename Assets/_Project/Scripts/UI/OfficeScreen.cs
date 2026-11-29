using System.Collections;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Raiz da cena 03_Office (ADR-0043): o hub da campanha em 2D. Parede com mural, último contrato, ranking e a
    /// porta da sala do projeto; chão com a equipe nas mesas, a mesa do banco e o RH. Cada objeto é uma decisão.
    /// </summary>
    public partial class OfficeScreen : MonoBehaviour
    {
        const float TopHeight = 96, WallBottom = 452, BottomHeight = 88;
        const float Margin = 60, ZoneTop = WallBottom + 50;
        const float ZoneGap = 40, MinZoneWidth = 440, MaxZoneWidth = 700;
        /// <summary>Coluna central entre Dev e QA (ADR-0059): a porta da sala do projeto e os blocos do menu.</summary>
        const float HubWidth = 400, DoorHeight = 270, DoorTop = WallBottom + 50;
        /// <summary>
        /// Parede (beta.76), da esquerda para a direita: mural, card de Projetos, ranking, visão geral e os blocos de
        /// Melhorias e Porte. As posições contam a partir da margem.
        /// </summary>
        const float LastX = 590, LastWidth = 300, RankingX = 920, RankingWidth = 272;
        const float OverviewX = 1210, OverviewWidth = 380, MenuWidth = 200, MenuTileHeight = 147, MenuTileGap = 6;
        const int TileCount = 2;
        const float NarrowTileHeight = 170;
        /// <summary>Equipe andando até a porta e de volta (ADR-0061): velocidade e intervalo entre uma pessoa e a próxima.</summary>
        const float ParadeSpeed = 620, ParadeStagger = 0.14f;
        const int PropScale = 5;
        const float PropGap = 24;

        Company company;
        RectTransform root, crew;
        Text caption, lastLabel, lastClient, message, doorActionLabel;
        Ui.UiButton reputationTab, valueTab;
        RectTransform rankingRows;
        readonly Text[] rankNames = new Text[7], rankScores = new Text[7], rankPlaces = new Text[7];
        readonly Image[] rankRows = new Image[7], rankMarks = new Image[7];
        RankingKind rankingKind = RankingKind.Reputation;
        RectTransform doorAction, noProject, muralNotes;
        Button muralButton;
        Text muralHint;
        OffersPanel offers;
        OverviewDetailPanel overviewDetail;
        ProjectsPanel projects;
        ToolsPanel tools;
        ProfilePanel profile;
        VacancyPanel vacancy;
        RectTransform menuTiles, doorFrame;
        readonly RectTransform[] tileIcons = new RectTransform[TileCount], tileRects = new RectTransform[TileCount];
        readonly Text[] tileTitles = new Text[TileCount];
        Image doorLeaf;
        bool parading;
        bool openingProject;
        Text doorClient;
        readonly Text[] tileStatus = new Text[TileCount];
        RectTransform devZone, testZone;
        RawImage devTape, testTape;
        float ZoneWidth => Mathf.Clamp(((root.rect.width > 0 ? root.rect.width : Ui.RefWidth) - 2 * Margin - HubWidth - 2 * ZoneGap) / 2, MinZoneWidth, MaxZoneWidth);
        CampaignPanel campaign;
        TierPanel tierPanel;
        TierUpPanel tierUp;
        DevPanel dev;
        /// <summary>Téo na campanha (ADR-0072): fala no escritório quando há coisa nova para explicar.</summary>
        RectTransform decor, plant;
        RawImage grid;
        float lastWidth = -1;
        int decorTier = -1;
        RectTransform coffee, server, shelf, muralRect;
        Button doorButton;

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
            if (back && company.Last != null && !company.HasActive) StartCoroutine(CelebrateReturn(company.Last));
            if (company.IsBankrupt) campaign.Show();
            else if (company.HasNewTier) tierUp.Show();
            StartCoroutine(Errands());
            ShowMentor();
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
            BuildPanels();
        }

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

        void FitZones()
        {
            if (devZone == null || testZone == null) return;
            float zoneWidth = ZoneWidth;
            foreach (var (zone, tape) in new[] { (devZone, devTape), (testZone, testTape) })
            {
                zone.sizeDelta = new Vector2(zoneWidth, zone.sizeDelta.y);
                Ui.SetHazardTiling(tape, zoneWidth, 6);
            }
            if (company != null && crew != null) RefreshCrew();
        }

        /// <summary>A decoração e os blocos dependem da largura da tela: redesenha quando ela muda (4:3 a 16:9).</summary>
        void FitWidth()
        {
            float width = root.rect.width;
            if (Mathf.Approximately(width, lastWidth)) return;

            lastWidth = width;
            FitZones();
            bool onWall = width + 2 >= Margin + OverviewX + OverviewWidth + 10 + MenuWidth + Margin;
            LayoutMenuTiles(onWall);
            // Na parede, a visão geral vai até os blocos; em tela estreita, os blocos descem e ela fica no tamanho base.
            LayoutOverview(onWall ? Mathf.Max(OverviewWidth, width - Margin - MenuWidth - 20 - (Margin + OverviewX)) : OverviewWidth);
            BuildDecor();
        }
        /// <summary>
        /// O escritório muda com o porte (ADR-0055), sem móveis que só ocupam espaço (beta.76): a Startup tem o portão de
        /// enrolar na parede, a Média ganha a faixa de cor e a Multinacional o letreiro com o nome da empresa. O chão fica
        /// livre para as mesas.
        /// </summary>
        void BuildDecor()
        {
            decorTier = company.Tier;
            for (int i = decor.childCount - 1; i >= 0; i--) Destroy(decor.GetChild(i).gameObject);

            int t = decorTier;
            bool garage = t == Tiers.Garage;
            grid.enabled = !garage;
            if (garage)
                for (float y = TopHeight + 14; y < WallBottom - 6; y += 26)
                    Ui.Box("Slat", decor, Theme.Rule).rectTransform.HBand(true, y, 4);
            if (t >= Tiers.Medium) Ui.Box("Accent", decor, Theme.Steel).rectTransform.HBand(true, TopHeight + 8, 6);
            if (t >= Tiers.Giant)
            {
                Ui.Box("Neon", decor, Theme.Safety).rectTransform.HBand(true, TopHeight + 28, 4);
                var sign = Ui.Box("NeonPlate", decor, Theme.Floor).rectTransform;
                sign.Place(new Vector2(0.5f, 1), new Vector2(0, -(TopHeight + 2)), new Vector2(Mathf.Max(240, (company.Data.name.Length + 16) * 13 + 40), 30));
                Ui.Label("NeonSign", sign, company.Data.name + (" " + GameText.Get("escritorio.office_screen.multinacional")), Theme.Display, 20, Theme.Safety, TextAnchor.MiddleCenter).rectTransform.Fill();
            }
        }

        void BuildTopBar()
        {
            var bar = Ui.Box("TopBar", root, Theme.PanelRaised).rectTransform;
            bar.HBand(true, 0, TopHeight);
            caption = Ui.Label("Caption", bar, "", Theme.MonoBold, 13, Theme.Safety);
            caption.rectTransform.Place(new Vector2(0, 1), new Vector2(40, -10), new Vector2(380, 26));
            Ui.Label("Title", bar, company.Data.name, Theme.Display, 44, Theme.Text).rectTransform.HBand(true, 32, 52, 40, 0);

            var menu = Ui.Button("Menu", bar, GameText.Get("common.menu"), Ui.ButtonStyle.Ghost, GoToMenu, 24);
            menu.Rect.Place(new Vector2(1, 1), new Vector2(-40, -22), new Vector2(140, 52));
        }

        /// <summary>Atalho de Projetos com o resumo da última entrega.</summary>
        void BuildLastContract()
        {
            var card = Ui.Button("LastContract", root, "", Ui.ButtonStyle.Secondary, () => projects.Show(), 13);
            var poster = card.Rect;
            poster.Place(new Vector2(0, 1), new Vector2(Margin + LastX, -(TopHeight + 36)), new Vector2(LastWidth, 300));
            Ui.Box("Stripe", poster, Theme.Steel).rectTransform.HBand(true, 0, 8);
            var heading = Ui.Label("Heading", poster, GameText.Get("office.last"), Theme.MonoBold, 14, Theme.TextMuted);
            heading.rectTransform.HBand(true, 22, 20, 20, 20);
            heading.raycastTarget = false;
            lastClient = Ui.Label("Client", poster, "", Theme.Display, 22, Theme.Text, TextAnchor.UpperLeft).Shrink();
            lastClient.rectTransform.HBand(true, 46, 30, 20, 20);
            lastClient.raycastTarget = false;
            lastLabel = Ui.Label("Body", poster, "", Theme.Body, 16, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            lastLabel.lineSpacing = 1.15f;
            lastLabel.rectTransform.HBand(true, 95, 140, 20, 20);
            lastLabel.raycastTarget = false;
            var more = Ui.Label("More", poster, GameText.Get("office.last.open"), Theme.MonoBold, 13, Theme.Steel, TextAnchor.MiddleLeft);
            more.rectTransform.HBand(false, 14, 20, 20, 20);
            more.raycastTarget = false;
            SceneObject.Attach(poster, GameText.Get("office.hint.projects"));
        }

        void BuildRanking()
        {
            var board = Ui.Box("Ranking", root, Theme.PanelRaised).rectTransform;
            board.Place(new Vector2(0, 1), new Vector2(Margin + RankingX, -(TopHeight + 36)), new Vector2(RankingWidth, 300));
            Ui.Box("Stripe", board, Theme.Safety).rectTransform.HBand(true, 0, 6);
            Ui.Label("Heading", board, GameText.Get("office.ranking"), Theme.MonoBold, 16, Theme.Safety)
                .rectTransform.HBand(true, 14, 22, 16, 16);

            // ADR-0106, etapa 5: duas abas sobre a mesma lista. Valor = o caixa de hoje; os rivais crescem a cada contrato.
            reputationTab = Ui.Button("TabReputation", board, GameText.Get("office.ranking.reputation"), Ui.ButtonStyle.Secondary,
                () => ShowRanking(RankingKind.Reputation), 18);
            valueTab = Ui.Button("TabValue", board, GameText.Get("office.ranking.value"), Ui.ButtonStyle.Secondary,
                () => ShowRanking(RankingKind.MarketValue), 18);
            reputationTab.Rect.Anchor(0, 1, 0.5f, 1, 16, -76, 4, 42);
            valueTab.Rect.Anchor(0.5f, 1, 1, 1, 4, -76, 16, 42);
            reputationTab.Label.Shrink();

            const float rowHeight = 27, rowGap = 2;
            rankingRows = Ui.Rect("RankingRows", board);
            rankingRows.HBand(true, 86, rankNames.Length * (rowHeight + rowGap), 16, 16);
            for (int i = 0; i < rankNames.Length; i++)
            {
                rankRows[i] = Ui.Box("Rank" + i, rankingRows, Theme.Panel);
                var row = rankRows[i].rectTransform;
                row.HBand(true, i * (rowHeight + rowGap), rowHeight);
                rankMarks[i] = Ui.Box("Mark", row, Theme.Safety);
                rankMarks[i].rectTransform.VBand(true, 0, 4);
                rankPlaces[i] = Ui.Label("Place", row, (i + 1) + "º", Theme.MonoBold, 15, Theme.TextMuted, TextAnchor.MiddleCenter);
                rankPlaces[i].rectTransform.Anchor(0, 0, 0, 1, 4, 0, -30, 0);
                rankNames[i] = Ui.Label("Name", row, "", Theme.Display, 18, Theme.Text);
                rankNames[i].supportRichText = false;
                rankNames[i].rectTransform.Anchor(0, 0, 1, 1, 32, 0, 108, 0);
                rankScores[i] = Ui.Label("Score", row, "", Theme.MonoBold, 16, Theme.Text, TextAnchor.MiddleRight).Shrink();
                rankScores[i].rectTransform.Anchor(1, 0, 1, 1, -104, 0, 8, 0);
            }
        }

        void ShowRanking(RankingKind kind)
        {
            rankingKind = kind;
            RefreshRanking(company.OperatingCash);
        }

        void BuildFloor()
        {
            // Desenvolvimento preso à esquerda e Testes à direita: cabe de 4:3 a 16:9.
            devZone = BuildZone(GameText.Get("office.zone.dev"), 0, Margin, out devTape);
            testZone = BuildZone(GameText.Get("office.zone.test"), 1, -Margin, out testTape);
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
            coffee = Prop("Coffee", OfficeProps.Prop.Coffee, right, x, PropScale);
            x -= coffee.sizeDelta.x + PropGap;
            plant = Prop("Plant", OfficeProps.Prop.Plant, right, x, PropScale, () => InspectProp(Errand.Plant));
            x -= plant.sizeDelta.x + PropGap;
            shelf = Prop("Shelf", OfficeProps.Prop.Shelf, right, x, PropScale, () => InspectProp(Errand.Shelf));
            x -= shelf.sizeDelta.x + PropGap * 2;
            server = Prop("Server", OfficeProps.Prop.Server, right, x, 4, () => InspectProp(Errand.Server));
            Ui.Label("CoffeeSign", coffee, GameText.Get("office.coffee"), Theme.MonoBold, 11, Theme.TextMuted, TextAnchor.MiddleCenter)
                .rectTransform.HBand(true, -18, 14, -20, -20);
            StartCoroutine(BlinkServer());
        }

        /// <summary>Posiciona um objeto no chão, com clique opcional.</summary>
        RectTransform Prop(string name, OfficeProps.Prop p, Vector2 anchor, float x, int scale, System.Action onClick = null)
        {
            var size = (Vector2)OfficeProps.Size(p) * scale;
            RectTransform rt;
            if (onClick != null) rt = SceneObject.Create(name, root, OfficeProps.Get(p), size, onClick);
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

        /// <summary>As luzes do servidor piscam devagar: o escritório parece ligado.</summary>
        IEnumerator BlinkServer()
        {
            var art = server.Find("Art").GetComponent<Image>();
            var wait = new WaitForSeconds(0.7f);
            bool dim = false;
            while (true)
            {
                yield return wait;
                dim = !dim;
                art.color = dim ? new Color(0.85f, 0.85f, 0.85f) : Color.white;
            }
        }

        RectTransform BuildZone(string title, float side, float x, out RawImage tape)
        {
            float width = ZoneWidth;
            var zone = Ui.Box("Zone " + title, root, new Color(1, 1, 1, 0.03f)).rectTransform;
            zone.Place(new Vector2(side, 1), new Vector2(x, -ZoneTop), new Vector2(width, 300));
            tape = Ui.Hazard("Tape", zone, 0.5f);
            tape.rectTransform.HBand(true, 0, 6);
            Ui.SetHazardTiling(tape, width, 6);
            Ui.Label("Title", zone, title, Theme.MonoBold, 14, Theme.TextMuted).rectTransform.HBand(true, 16, 20, 20, 20);
            return zone;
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
            // Promover pode completar as metas do porte.
            if (company.HasNewTier && !tierUp.IsOpen) tierUp.Show();
            ShowMentor();
        }

        /// <summary>
        /// Téo (ADR-0072): a próxima fala do escritório ainda não vista, se houver e se nenhuma estiver na tela. Ao terminar,
        /// marca como vista e salva. Outras falas esperam a próxima ação de gestão ou visita.
        /// </summary>
        void ShowMentor()
        {
            if (MentorTour.IsRunning || company == null || company.IsBankrupt || !CompanyStore.HasCampaign) return;

            var topic = MentorGuide.Next(company, MentorPlace.Office);
            if (topic == null)
            {
                ShowOfficeTip();
                return;
            }

            // Tour guiado (ADR-0075): a sombra deixa livre o destaque da fala.
            MentorTour.Run(root, topic, () =>
            {
                company.MarkMentorSeen(topic.Id);
                // PULAR TOUR pula tudo o que estava na fila desta tela, e não só a apresentação aberta.
                if (MentorTour.LastSkipped) MentorGuide.SkipAll(company, MentorPlace.Office);
                CompanyStore.Save();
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
                : GameText.Get("office.caption");
            var contract = company.Active?.Progressive == true ? company.ResumeProject() : null;
            activeCrew = contract?.Team;
            int cash = contract?.Budget ?? company.Cash;
            int weekly = company.WeeklyOperatingCost;
            int runway = weekly > 0 ? Mathf.Max(0, cash) / weekly : 999;
            RefreshOverview(cash, runway);
            RefreshProjectDoor(contract);
            RefreshNotes();
            RefreshLast();
            RefreshRanking(cash);
            RefreshCrew();
            RefreshTier();
            RefreshTiles();
            message.text = MessageText();
        }

        void RefreshTier()
        {
            if (decorTier != company.Tier) BuildDecor();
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
                Ui.Label("Risk", note, OffersPanel.RiskName(o.fit), Theme.MonoBold, 12, Theme.InkMuted).rectTransform.HBand(true, 38, 16, 14, 14);
                Ui.Label("Client", note, o.client, Theme.Display, 22, Theme.Ink, TextAnchor.UpperLeft, wrap: true).rectTransform.HBand(true, 58, 80, 14, 14);
                Ui.Label("Value", note, Theme.Money(o.value), Theme.MonoBold, 16, Theme.Ink).rectTransform.HBand(false, 14, 22, 14, 14);
            }
            muralButton.interactable = !company.HasActive && !company.IsBankrupt;
            muralHint.enabled = muralButton.interactable;
        }

        void RefreshLast()
        {
            var s = company.Last;
            if (s == null)
            {
                lastClient.text = "";
                lastLabel.text = GameText.Get("office.last.none");
                return;
            }

            lastClient.text = s.client;
            lastLabel.text =
                GameText.Format(s.deliveredLate ? "office.last.delivered_late" : s.completed ? "office.last.delivered" : "office.last.failed", s.delivered, s.total) + "\n" +
                GameText.Format("office.last.profit", Theme.Money(s.Profit)) + "\n" +
                GameText.Format("office.last.reputation", Theme.Thousands(s.reputationBefore), Theme.Thousands(s.reputationAfter));
        }

        void RefreshRanking(int cash)
        {
            bool showReputation = rankingKind == RankingKind.Reputation;
            OverviewDetailPanel.StyleTab(reputationTab, showReputation);
            OverviewDetailPanel.StyleTab(valueTab, !showReputation);

            var ranking = company.RankingBy(rankingKind);
            for (int i = 0; i < rankNames.Length; i++)
            {
                var row = rankRows[i].gameObject;
                row.SetActive(i < ranking.Count);
                if (i >= ranking.Count) continue;
                var entry = ranking[i];
                var label = rankNames[i];
                string name = entry.Name;
                rankRows[i].color = entry.IsPlayer ? Theme.PanelRaised : Theme.Panel;
                rankMarks[i].enabled = entry.IsPlayer;
                rankPlaces[i].color = i < 3 ? Theme.Safety : Theme.TextMuted;
                var settings = label.GetGenerationSettings(Vector2.zero);
                var measure = label.cachedTextGeneratorForLayout;
                float width = (RankingWidth - 32 - 32 - 108) * label.pixelsPerUnit;
                if (measure.GetPreferredWidth(name, settings) > width)
                {
                    do { name = name.Substring(0, name.Length - 1); }
                    while (name.Length > 0 && measure.GetPreferredWidth(name + "…", settings) > width);
                    name += "…";
                }
                label.text = name;
                rankScores[i].text = showReputation ? Theme.Thousands(entry.Reputation) : Theme.MoneyShort(entry.Value);
                rankNames[i].color = entry.IsPlayer ? Theme.Safety : Theme.Text;
                rankScores[i].color = entry.Value < 0 && !showReputation ? Theme.Error : entry.IsPlayer ? Theme.Safety : Theme.Text;
            }
        }

        /// <summary>Dica de mecânica nova (ADR-0106): fica na barra de baixo até a próxima visita ao escritório.</summary>
        string officeTip;

        void ShowOfficeTip()
        {
            var tip = CampaignTips.Next(company, MentorPlace.Office);
            if (tip == null) return;
            company.MarkMentorSeen(tip.Id);
            CompanyStore.Save();
            officeTip = GameText.Format("office.tip.format", tip.Title, tip.Text(company));
            message.text = MessageText();
        }

        string MessageText()
        {
            if (company.IsBankrupt) return GameText.Get("office.msg.bankrupt");
            if (company.HasActive)
                return GameText.Format("office.msg.active", company.Active.client);

            var s = company.Last;
            // A dica de mecânica nova (ADR-0106) só ocupa a barra quando não há multa nem contrato perdido para avisar.
            if (s == null)
                return officeTip ?? GameText.Get("office.msg.welcome");
            if (s.fine > 0)
                return GameText.Format(s.completed ? "office.msg.late_fine" : "office.msg.incomplete_fine", Theme.Money(s.fine));
            return s.completed ? officeTip ?? GameText.Get("office.msg.delivered") : GameText.Get("office.msg.failed");
        }


    }
}
