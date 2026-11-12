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
        const int WorkerScale = 6;

        Company company;
        RectTransform root, crew;
        Text caption, cashLabel, statsLabel, lastLabel, rankingLabel, message, bankLabel, teamLabel;
        RectTransform doorAction, noProject, muralNotes;
        Button muralButton;
        OffersPanel offers;
        BankPanel bank;
        TeamPanel teamPanel;
        CampaignPanel campaign;
        readonly List<WorkerView> workers = new List<WorkerView>();

        void Start()
        {
            Ui.EnsureEventSystem();
            company = CompanyStore.Current;
            Build();
            Refresh();
            if (!CompanyStore.HasCampaign || company.IsBankrupt) campaign.Show();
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
            campaign = CampaignPanel.Create(root, company, StartCampaign, GoToMenu);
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
            Ui.Label("CashCaption", bar, "CAIXA DA EMPRESA", Theme.MonoBold, 12, Theme.TextMuted, TextAnchor.MiddleRight)
                .rectTransform.Place(new Vector2(1, 1), new Vector2(-600, -8), new Vector2(360, 16));
            statsLabel = Ui.Label("Stats", bar, "", Theme.MonoBold, 14, Theme.TextMuted, TextAnchor.MiddleLeft);
            statsLabel.rectTransform.Place(new Vector2(1, 1), new Vector2(-200, -12), new Vector2(380, 72));

            var menu = Ui.Button("Menu", bar, "MENU", Ui.ButtonStyle.Ghost, GoToMenu, 24);
            menu.Rect.Place(new Vector2(1, 1), new Vector2(-40, -22), new Vector2(140, 52));
        }

        /// <summary>Mural de cortiça com as 3 propostas presas: clicar abre os contratos.</summary>
        void BuildMural()
        {
            var mural = Ui.Button("Mural", root, "", Ui.ButtonStyle.Secondary, ShowOffers);
            mural.Rect.Place(new Vector2(0, 1), new Vector2(Margin, -(TopHeight + 36)), new Vector2(560, 300));
            var cork = Ui.Box("Cork", mural.Rect, Theme.SafetyDark).rectTransform;
            cork.Anchor(0, 0, 1, 1, 14, 14, 14, 52);
            Ui.Label("Heading", mural.Rect, "MURAL DE PROPOSTAS", Theme.Display, 26, Theme.Text).rectTransform.HBand(true, 10, 34, 18, 18);
            Ui.Label("Hint", mural.Rect, "CLIQUE PARA ABRIR", Theme.MonoBold, 12, Theme.Safety, TextAnchor.MiddleRight).rectTransform.HBand(true, 18, 20, 18, 18);
            muralButton = mural.Button;
            muralNotes = Ui.Rect("Notes", cork);
            muralNotes.Fill();
        }

        void BuildLastContract()
        {
            var poster = Ui.Box("LastContract", root, Theme.Paper).rectTransform;
            poster.Place(new Vector2(0, 1), new Vector2(Margin + 590, -(TopHeight + 36)), new Vector2(400, 300));
            Ui.Box("Stripe", poster, Theme.Steel).rectTransform.HBand(true, 0, 8);
            Ui.Label("Heading", poster, "ÚLTIMO CONTRATO", Theme.MonoBold, 14, Theme.InkMuted).rectTransform.HBand(true, 24, 20, 24, 24);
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
            Ui.Label("Heading", board, "RANKING DE MERCADO", Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 20, 18, 16, 16);
            rankingLabel = Ui.Label("List", board, "", Theme.Mono, 14, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            rankingLabel.lineSpacing = 1.5f;
            rankingLabel.rectTransform.HBand(true, 50, 236, 16, 12);
        }

        void BuildDoor()
        {
            var frame = Ui.Box("Door", root, Theme.Rule).rectTransform;
            frame.Place(new Vector2(1, 1), new Vector2(-Margin, -(TopHeight + 40)), new Vector2(220, WallBottom - TopHeight - 40));
            Ui.Box("Leaf", frame, Theme.CrewChairDark).rectTransform.Anchor(0, 0, 1, 1, 12, 0, 12, 12);
            Ui.Label("Sign", frame, "SALA DO\nPROJETO", Theme.MonoBold, 16, Theme.Text, TextAnchor.UpperCenter).rectTransform.HBand(true, 34, 48, 16, 16);

            var enter = Ui.Button("Enter", frame, "ENTRAR NO\nPROJETO", Ui.ButtonStyle.Primary, EnterProject, 24);
            enter.Rect.HBand(false, 28, 84, 24, 24);
            doorAction = enter.Rect;
            noProject = Ui.Label("NoProject", frame, "SEM PROJETO\nATIVO", Theme.MonoBold, 14, Theme.TextMuted, TextAnchor.MiddleCenter).rectTransform;
            noProject.HBand(false, 40, 60, 16, 16);
        }

        /// <summary>Chão: as áreas da equipe e, na frente, a mesa do banco e o RH.</summary>
        void BuildFloor()
        {
            // Desenvolvimento preso à esquerda e Testes à direita: cabe de 4:3 a 16:9.
            BuildZone("DESENVOLVIMENTO", 0, Margin, DevZoneWidth);
            BuildZone("TESTES", 1, -Margin, TestZoneWidth);
            crew = Ui.Rect("Crew", root);
            crew.Fill();

            var bankDesk = Ui.Button("BankDesk", root, "", Ui.ButtonStyle.Secondary, () => bank.Show());
            bankDesk.Rect.Place(Vector2.zero, new Vector2(Margin, BottomHeight + 20), new Vector2(360, 64));
            bankLabel = Station(bankDesk, "MESA DO BANCO");
            var hr = Ui.Button("HrDesk", root, "", Ui.ButtonStyle.Secondary, () => teamPanel.Show());
            hr.Rect.Place(Vector2.zero, new Vector2(Margin + 380, BottomHeight + 20), new Vector2(360, 64));
            teamLabel = Station(hr, "RH · EQUIPE E CONTRATAÇÃO");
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
            caption.text = "CAMPANHA · DIFICULDADE " + Difficulties.Name(d.difficulty).ToUpperInvariant();
            cashLabel.text = Theme.Money(company.Cash);
            cashLabel.color = company.Cash < 0 ? Theme.Error : Theme.Text;
            statsLabel.text = "REPUTAÇÃO " + d.reputation + " · " + company.Position + "º NO RANKING\n" +
                              "DÍVIDA " + Theme.Money(d.debt) + " · FOLHA " + Theme.Money(company.Payroll) + "/DIA\n" +
                              d.completed + " ENTREGUE(S) · " + d.failed + " COM MULTA";
            bankLabel.text = d.debt > 0 ? "Dívida " + Theme.Money(d.debt) + " · juros " + Theme.Money(company.DailyInterest) + "/dia" : "Sem dívida · crédito " + Theme.Money(company.CreditLimit);
            teamLabel.text = d.team.Count + " pessoas · " + company.Candidates.Count + " candidato(s) na rodada";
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
                lastLabel.text = "Nenhum contrato ainda.\nEscolha uma proposta no mural: o escopo, o prazo e a previsão mostram quanto a sua equipe comporta.";
                return;
            }

            lastLabel.text = s.client + "\n" +
                             (s.completed ? "Entregue: " : "Não concluído: ") + s.delivered + " de " + s.total + " cartões\n" +
                             "Receita " + Theme.Money(s.earned) + (s.fine > 0 ? " · multa " + Theme.Money(-s.fine) : "") + "\n" +
                             "Custo do projeto " + Theme.Money(-s.cost) + (s.interest > 0 ? " (juros " + Theme.Money(s.interest) + ")" : "") + "\n" +
                             "<b>Lucro " + Theme.Money(s.Profit) + "</b>" + (s.repaid > 0 ? " · abateu " + Theme.Money(s.repaid) + " da dívida" : "") + "\n" +
                             "Reputação " + s.reputationBefore + " → " + s.reputationAfter;
        }

        void RefreshRanking()
        {
            var ranking = company.Ranking;
            var lines = new List<string>();
            for (int i = 0; i < ranking.Count; i++)
            {
                var e = ranking[i];
                string line = (i + 1) + ". " + e.Name + "  " + e.Reputation;
                lines.Add(e.IsPlayer ? "<color=#F2B705><b>" + line + "</b></color>" : line);
            }
            rankingLabel.text = string.Join("\n", lines);
        }

        /// <summary>A equipe da empresa nas mesas da sua área; o espaço entre as mesas encolhe quando a equipe cresce.</summary>
        void RebuildCrew()
        {
            foreach (var w in workers) Destroy(w.gameObject);
            workers.Clear();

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
            }
        }

        void ShowState(WorkerView w, DeveloperDef m)
        {
            var last = company.Last;
            string area = m.skill == Skill.Development ? "DESENV." : "TESTES";
            if (company.IsBankrupt) w.Set(Pose.Absent, "SEM EMPRESA", Theme.Error);
            else if (company.HasActive) w.Set(Pose.Work, "NO PROJETO", Theme.Safety);
            else if (Hiring.CanPromote(m)) w.Set(Pose.Happy, "PODE SUBIR", Theme.Safety);
            else if (last != null && last.completed) w.Set(Pose.Happy, "ENTREGAMOS", Theme.Ok);
            else if (last != null) w.Set(Pose.Stuck, "DEU MULTA", Theme.Error);
            else w.Set(Pose.Idle, area + " · LIVRE", Theme.TextMuted);
        }

        string MessageText()
        {
            if (company.IsBankrupt) return "A empresa faliu. A falência é definitiva: comece uma campanha nova.";
            if (company.HasActive)
                return "Contrato com " + company.Active.client + " em andamento. Entre na sala do projeto para trabalhar no quadro Kanban.";

            var s = company.Last;
            if (s == null)
                return "Bem-vindo ao escritório. Clique no mural para ver as propostas, ou passe no RH e no banco antes do primeiro projeto.";
            if (company.Data.Contracts == 2)
                return "A empresa cresceu: chegaram projetos com Code Review e licenças de IA. Na daily, ligue a IA por pessoa e veja o risco de código sem revisão.";
            if (company.Data.debt > 0)
                return "A dívida rende " + Theme.Money(company.DailyInterest) + " de juros por dia de projeto. Pague no banco quando sobrar caixa.";
            return s.completed
                ? "Projeto entregue e pago. O mural tem propostas novas: escolha o próximo do tamanho que o fluxo comporta."
                : "Projeto não concluído: a empresa pagou a multa e perdeu reputação. Compare o escopo com a capacidade antes de aceitar.";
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

        /// <summary>Campanha nova: troca a empresa salva e recarrega o escritório com ela.</summary>
        void StartCampaign(Difficulty d)
        {
            CompanyStore.StartNew(d);
            SceneManager.LoadScene(GameSession.OfficeScene);
        }

        void GoToMenu()
        {
            GameSession.OfficeRun = false;
            SceneManager.LoadScene(GameSession.MenuScene);
        }
    }
}
