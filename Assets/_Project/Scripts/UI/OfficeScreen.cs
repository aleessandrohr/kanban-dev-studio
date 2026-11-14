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
        const float DevZoneWidth = 760, TestZoneWidth = 520, MaxSlot = 240;
        const int WorkerScale = 6, WalkerScale = 4, PropScale = 5;
        const float WalkSpeed = 220, CoffeeEvery = 5f, CoffeePause = 1.6f, CorridorAbove = 72;

        Company company;
        RectTransform root, crew;
        Text caption, cashLabel, statsLabel, lastLabel, rankingLabel, message, bankLabel, teamLabel;
        Ui.UiButton reputationTab, valueTab;
        RankingKind rankingKind = RankingKind.Reputation;
        RectTransform doorAction, noProject, muralNotes;
        Button muralButton;
        OffersPanel offers;
        BankPanel bank;
        TeamPanel teamPanel;
        CampaignPanel campaign;
        readonly List<WorkerView> workers = new List<WorkerView>();
        readonly List<DeveloperDef> workerDefs = new List<DeveloperDef>();
        RectTransform coffee;
        WorkerView walker;
        int crewVersion, nextCoffee;

        void Start()
        {
            Ui.EnsureEventSystem();
            company = CompanyStore.Current;
            Build();
            Refresh();
            // A empresa nasce no menu (ADR-0045): sem save, volta para fundar uma.
            if (!CompanyStore.HasCampaign)
            {
                StartCoroutine(FoundCompanyNextFrame());
                return;
            }
            if (company.IsBankrupt) campaign.Show();
            StartCoroutine(CoffeeRuns());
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
            BuildDoor();
            BuildFloor();
            BuildBottom();
            offers = OffersPanel.Create(root, company, Accept);
            bank = BankPanel.Create(root, company, OnChanged);
            teamPanel = TeamPanel.Create(root, company, OnChanged);
            campaign = CampaignPanel.Create(root, company, NewCompany, GoToMenu);
        }

        // ---- Cenário ---------------------------------------------------------------------

        void BuildRoom()
        {
            Ui.Box("Floor", root, Theme.Floor).rectTransform.Fill();
            var grid = Ui.Rect("Grid", root).gameObject.AddComponent<RawImage>();
            grid.texture = Sprites.GridTexture;
            grid.uvRect = new Rect(0, 0, Ui.RefWidth / 128f, Ui.RefHeight / 128f);
            grid.raycastTarget = false;
            grid.rectTransform.Fill();
            Ui.Box("Wall", root, Theme.Panel).rectTransform.HBand(true, TopHeight, WallBottom - TopHeight);
            Ui.Box("Baseboard", root, Theme.Rule).rectTransform.HBand(true, WallBottom, 10);
        }

        void BuildTopBar()
        {
            var bar = Ui.Box("TopBar", root, Theme.PanelRaised).rectTransform;
            bar.HBand(true, 0, TopHeight);
            caption = Ui.Label("Caption", bar, "", Theme.MonoBold, 13, Theme.Safety);
            caption.rectTransform.HBand(true, 14, 18, 40, 0);
            Ui.Label("Title", bar, company.Data.name, Theme.Display, 44, Theme.Text).rectTransform.HBand(true, 32, 52, 40, 0);

            cashLabel = Ui.Label("Cash", bar, "", Theme.Display, 40, Theme.Text, TextAnchor.MiddleRight);
            cashLabel.rectTransform.Place(new Vector2(1, 1), new Vector2(-600, -20), new Vector2(360, 60));
            Ui.Label("CashCaption", bar, Texts.Get("office.cash"), Theme.MonoBold, 12, Theme.TextMuted, TextAnchor.MiddleRight)
                .rectTransform.Place(new Vector2(1, 1), new Vector2(-600, -8), new Vector2(360, 16));
            statsLabel = Ui.Label("Stats", bar, "", Theme.MonoBold, 14, Theme.TextMuted, TextAnchor.MiddleLeft);
            statsLabel.rectTransform.Place(new Vector2(1, 1), new Vector2(-200, -12), new Vector2(380, 72));

            var menu = Ui.Button("Menu", bar, Texts.Get("common.menu"), Ui.ButtonStyle.Ghost, GoToMenu, 24);
            menu.Rect.Place(new Vector2(1, 1), new Vector2(-40, -22), new Vector2(140, 52));
        }

        /// <summary>Mural de cortiça com as 3 propostas presas: clicar abre os contratos.</summary>
        void BuildMural()
        {
            var mural = Ui.Button("Mural", root, "", Ui.ButtonStyle.Secondary, ShowOffers);
            mural.Rect.Place(new Vector2(0, 1), new Vector2(Margin, -(TopHeight + 36)), new Vector2(560, 300));
            var cork = Ui.Box("Cork", mural.Rect, Theme.SafetyDark).rectTransform;
            cork.Anchor(0, 0, 1, 1, 14, 14, 14, 52);
            Ui.Label("Heading", mural.Rect, Texts.Get("office.mural"), Theme.Display, 26, Theme.Text).rectTransform.HBand(true, 10, 34, 18, 18);
            Ui.Label("Hint", mural.Rect, Texts.Get("office.mural.hint"), Theme.MonoBold, 12, Theme.Safety, TextAnchor.MiddleRight).rectTransform.HBand(true, 18, 20, 18, 18);
            muralButton = mural.Button;
            muralNotes = Ui.Rect("Notes", cork);
            muralNotes.Fill();
        }

        void BuildLastContract()
        {
            var poster = Ui.Box("LastContract", root, Theme.Paper).rectTransform;
            poster.Place(new Vector2(0, 1), new Vector2(Margin + 590, -(TopHeight + 36)), new Vector2(400, 300));
            Ui.Box("Stripe", poster, Theme.Steel).rectTransform.HBand(true, 0, 8);
            Ui.Label("Heading", poster, Texts.Get("office.last"), Theme.MonoBold, 14, Theme.InkMuted).rectTransform.HBand(true, 24, 20, 24, 24);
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
            Ui.Label("Heading", board, Texts.Get("office.ranking"), Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 18, 18, 16, 16);
            // ADR-0048: duas abas, reputação e valor de mercado.
            reputationTab = Ui.Button("TabReputation", board, Texts.Get("office.ranking.reputation"), Ui.ButtonStyle.Ghost, () => ShowRanking(RankingKind.Reputation), 13);
            reputationTab.Rect.Place(new Vector2(0, 1), new Vector2(12, -44), new Vector2(110, 30));
            valueTab = Ui.Button("TabValue", board, Texts.Get("office.ranking.value"), Ui.ButtonStyle.Ghost, () => ShowRanking(RankingKind.MarketValue), 13);
            valueTab.Rect.Place(new Vector2(0, 1), new Vector2(128, -44), new Vector2(110, 30));
            rankingLabel = Ui.Label("List", board, "", Theme.Mono, 14, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            rankingLabel.lineSpacing = 1.4f;
            rankingLabel.rectTransform.HBand(true, 84, 206, 16, 12);
        }

        void ShowRanking(RankingKind kind)
        {
            rankingKind = kind;
            RefreshRanking();
        }

        void BuildDoor()
        {
            var frame = Ui.Box("Door", root, Theme.Rule).rectTransform;
            frame.Place(new Vector2(1, 1), new Vector2(-Margin, -(TopHeight + 40)), new Vector2(220, WallBottom - TopHeight - 40));
            Ui.Box("Leaf", frame, Theme.CrewChairDark).rectTransform.Anchor(0, 0, 1, 1, 12, 0, 12, 12);
            Ui.Label("Sign", frame, Texts.Get("office.door"), Theme.MonoBold, 16, Theme.Text, TextAnchor.UpperCenter).rectTransform.HBand(true, 34, 48, 16, 16);

            var enter = Ui.Button("Enter", frame, Texts.Get("office.door.enter"), Ui.ButtonStyle.Primary, EnterProject, 24);
            enter.Rect.HBand(false, 28, 84, 24, 24);
            doorAction = enter.Rect;
            noProject = Ui.Label("NoProject", frame, Texts.Get("office.door.none"), Theme.MonoBold, 14, Theme.TextMuted, TextAnchor.MiddleCenter).rectTransform;
            noProject.HBand(false, 40, 60, 16, 16);
        }

        /// <summary>Chão: as áreas da equipe e, na frente, a mesa do banco e o RH.</summary>
        void BuildFloor()
        {
            // Desenvolvimento preso à esquerda e Testes à direita: cabe de 4:3 a 16:9.
            BuildZone(Texts.Get("office.zone.dev"), 0, Margin, DevZoneWidth);
            BuildZone(Texts.Get("office.zone.test"), 1, -Margin, TestZoneWidth);
            crew = Ui.Rect("Crew", root);
            crew.Fill();

            var bankDesk = Ui.Button("BankDesk", root, "", Ui.ButtonStyle.Secondary, () => bank.Show());
            bankDesk.Rect.Place(Vector2.zero, new Vector2(Margin, BottomHeight + 20), new Vector2(360, 64));
            bankLabel = Station(bankDesk, Texts.Get("office.bank"));
            var hr = Ui.Button("HrDesk", root, "", Ui.ButtonStyle.Secondary, () => teamPanel.Show());
            hr.Rect.Place(Vector2.zero, new Vector2(Margin + 380, BottomHeight + 20), new Vector2(360, 64));
            teamLabel = Station(hr, Texts.Get("office.hr"));
            BuildProps();
        }

        /// <summary>Canto do café, à direita no chão: máquina, planta e estante. Quem está livre vai até a máquina.</summary>
        void BuildProps()
        {
            coffee = Prop(OfficeProps.Prop.Coffee, -Margin);
            Prop(OfficeProps.Prop.Plant, -Margin - 100);
            Prop(OfficeProps.Prop.Shelf, -Margin - 220);
            Ui.Label("CoffeeSign", coffee, Texts.Get("office.coffee"), Theme.MonoBold, 11, Theme.TextMuted, TextAnchor.MiddleCenter)
                .rectTransform.HBand(true, -18, 14, -20, -20);
        }

        RectTransform Prop(OfficeProps.Prop p, float x)
        {
            var size = OfficeProps.Size(p);
            var img = Ui.Rect("Prop " + p, root).gameObject.AddComponent<Image>();
            img.sprite = OfficeProps.Get(p);
            img.raycastTarget = false;
            img.rectTransform.Place(new Vector2(1, 0), new Vector2(x, BottomHeight + 20), new Vector2(size.x * PropScale, size.y * PropScale));
            return img.rectTransform;
        }

        static Text Station(Ui.UiButton b, string title)
        {
            Ui.Box("Mark", b.Background.transform, Theme.Safety).rectTransform.VBand(true, 0, 6);
            Ui.Label("Title", b.Rect, title, Theme.Display, 22, Theme.Text).rectTransform.HBand(true, 6, 30, 20, 12);
            var detail = Ui.Label("Detail", b.Rect, "", Theme.Mono, 13, Theme.TextMuted);
            detail.rectTransform.HBand(false, 8, 20, 20, 12);
            return detail;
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
            message.rectTransform.Fill(32);
        }

        // ---- Estado -----------------------------------------------------------------------

        void OnChanged()
        {
            CompanyStore.Save();
            Refresh();
        }

        void Refresh()
        {
            var d = company.Data;
            caption.text = Texts.Format("office.caption", Difficulties.Name(d.difficulty).ToUpperInvariant());
            cashLabel.text = Theme.Money(company.Cash);
            cashLabel.color = company.Cash < 0 ? Theme.Error : Theme.Text;
            statsLabel.text = Texts.Format("office.stats", d.reputation, company.Position, Theme.Money(company.TotalDebt), Theme.Money(company.Payroll), d.completed, d.failed,
                Theme.MoneyShort(company.MarketValue), company.ValuePosition);
            bankLabel.text = company.TotalDebt > 0
                ? Texts.Format("office.bank.debt", Theme.Money(company.TotalDebt), Theme.Money(company.DailyInterest))
                : Texts.Format("office.bank.free", Theme.Money(company.CreditAvailable));
            teamLabel.text = Texts.Plural("office.hr.detail", company.Candidates.Count, d.team.Count);
            doorAction.gameObject.SetActive(company.HasActive);
            noProject.gameObject.SetActive(!company.HasActive);
            RefreshNotes();
            RefreshLast();
            RefreshRanking();
            RebuildCrew();
            message.text = MessageText();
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
                lastLabel.text = Texts.Get("office.last.none");
                return;
            }

            lastLabel.text = s.client + "\n" +
                             Texts.Format(s.completed ? "office.last.delivered" : "office.last.failed", s.delivered, s.total) + "\n" +
                             Texts.Format("office.last.revenue", Theme.Money(s.earned)) + (s.fine > 0 ? Texts.Format("office.last.fine", Theme.Money(-s.fine)) : "") + "\n" +
                             Texts.Format("office.last.cost", Theme.Money(-s.cost)) + (s.interest > 0 ? Texts.Format("office.last.interest", Theme.Money(s.interest)) : "") + "\n" +
                             Texts.Format("office.last.profit", Theme.Money(s.Profit)) + (s.repaid > 0 ? Texts.Format("office.last.repaid", Theme.Money(s.repaid)) : "") +
                             (s.loanPaid > 0 ? Texts.Format("office.last.loan", Theme.Money(s.loanPaid)) : "") + "\n" +
                             Texts.Format("office.last.reputation", s.reputationBefore, s.reputationAfter);
        }

        void RefreshRanking()
        {
            var ranking = company.RankingBy(rankingKind);
            var lines = new List<string>();
            for (int i = 0; i < ranking.Count; i++)
            {
                var e = ranking[i];
                string score = rankingKind == RankingKind.Reputation ? e.Reputation.ToString() : Theme.MoneyShort(e.Value);
                string line = (i + 1) + ". " + e.Name + "  " + score;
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

            var team = company.Data.team;
            var devs = team.FindAll(m => m.skill == Skill.Development);
            var testers = team.FindAll(m => m.skill == Skill.Testing);
            PlaceArea(devs, 0, Margin + 40, DevZoneWidth);
            PlaceArea(testers, 1, Margin + 40, TestZoneWidth);
        }

        void PlaceArea(List<DeveloperDef> members, float side, float inset, float zoneWidth)
        {
            float width = Crew.W * WorkerScale;
            float slot = members.Count <= 1 ? MaxSlot : Mathf.Min(MaxSlot, (zoneWidth - 80 - width) / (members.Count - 1));
            for (int i = 0; i < members.Count; i++)
            {
                var m = members[i];
                var w = WorkerView.Create(crew, m.appearance, WorkerScale, true);
                float x = side == 0 ? inset + i * slot : -inset - (members.Count - 1 - i) * slot;
                w.Rect.Place(new Vector2(side, 1), new Vector2(x, -(ZoneTop + 70)), w.Rect.sizeDelta);
                w.SetName(m.name + " · " + ColumnView.SeniorityTag(m.seniority));
                ShowState(w, m);
                workers.Add(w);
                workerDefs.Add(m);
            }
        }

        // ---- Pessoas andando ----------------------------------------------------------------

        /// <summary>
        /// Entre projetos, uma pessoa por vez levanta da mesa, vai até a máquina de café e volta. É só ambiente:
        /// não muda nenhum número. Durante o projeto todos estão no quadro; na falência ninguém anda.
        /// </summary>
        IEnumerator CoffeeRuns()
        {
            var wait = new WaitForSeconds(CoffeeEvery);
            while (true)
            {
                yield return wait;
                if (company.HasActive || company.IsBankrupt || workers.Count == 0) continue;

                yield return CoffeeTrip(nextCoffee++ % workers.Count, crewVersion);
            }
        }

        IEnumerator CoffeeTrip(int index, int version)
        {
            var desk = workers[index];
            var member = workerDefs[index];
            // Corredor entre as mesas e as estações; a pessoa para logo atrás da máquina (fica desenhada atrás dela).
            var machine = LocalOf(coffee, new Vector2(0.5f, 0));
            float y = machine.y + CorridorAbove;
            var start = new Vector2(LocalOf(desk.Rect, new Vector2(0.5f, 0)).x, y);
            var spot = new Vector2(machine.x, y);

            desk.Set(Pose.Absent, Texts.Get("office.state.coffee"), Theme.TextMuted);
            walker = WorkerView.Create(crew, member.appearance, WalkerScale, false);
            walker.Rect.anchorMin = walker.Rect.anchorMax = new Vector2(0.5f, 0.5f);
            walker.Rect.pivot = new Vector2(0.5f, 0);
            walker.Rect.anchoredPosition = start;
            walker.Set(Pose.Walk, "", Theme.Text);

            yield return Walk(start, spot, version);
            if (version == crewVersion)
            {
                walker.Hold(true);
                yield return new WaitForSeconds(CoffeePause);
            }
            if (version == crewVersion) walker.Hold(false);
            yield return Walk(spot, start, version);

            if (version != crewVersion) yield break;
            Destroy(walker.gameObject);
            ShowState(desk, member);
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
            string area = Texts.Get(m.skill == Skill.Development ? "office.area.dev" : "office.area.test");
            if (company.IsBankrupt) w.Set(Pose.Absent, Texts.Get("office.state.bankrupt"), Theme.Error);
            else if (company.HasActive) w.Set(Pose.Work, Texts.Get("office.state.project"), Theme.Safety);
            else if (Hiring.CanPromote(m)) w.Set(Pose.Happy, Texts.Get("office.state.promote"), Theme.Safety);
            else if (last != null && last.completed) w.Set(Pose.Happy, Texts.Get("office.state.delivered"), Theme.Ok);
            else if (last != null) w.Set(Pose.Stuck, Texts.Get("office.state.fined"), Theme.Error);
            else w.Set(Pose.Idle, Texts.Format("office.state.free", area), Theme.TextMuted);
        }

        string MessageText()
        {
            if (company.IsBankrupt) return Texts.Get("office.msg.bankrupt");
            if (company.HasActive)
                return Texts.Format("office.msg.active", company.Active.client);

            var s = company.Last;
            if (s == null)
                return Texts.Get("office.msg.welcome");
            if (company.Data.Contracts == 2)
                return Texts.Get("office.msg.ai");
            if (company.Data.debt > 0)
                return Texts.Format("office.msg.debt", Theme.Money(company.DailyInterest));
            return s.completed
                ? Texts.Get("office.msg.delivered")
                : Texts.Get("office.msg.failed");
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

            CompanyStore.Save();
            EnterProject();
        }

        void EnterProject()
        {
            if (!company.HasActive) return;

            GameSession.OfficeRun = true;
            SceneManager.LoadScene(GameSession.GameScene);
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
