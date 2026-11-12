using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Raiz da cena 03_Office (ADR-0043): o hub da campanha em 2D. Parede com mural, quadro do último
    /// contrato e porta da sala do projeto; chão com a equipe nas mesas. Cada objeto é uma decisão.
    /// </summary>
    public class OfficeScreen : MonoBehaviour
    {
        const float TopHeight = 96, WallBottom = 452, BottomHeight = 88;
        const float Margin = 60, WorkerSlot = 240;
        const int WorkerScale = 6;

        Company company;
        int payroll;
        Text cashLabel, contractsLabel, lastLabel, message;
        RectTransform doorAction, noProject, muralNotes;
        Button muralButton;
        OffersPanel offers;
        readonly System.Collections.Generic.List<WorkerView> workers = new System.Collections.Generic.List<WorkerView>();

        void Start()
        {
            Ui.EnsureEventSystem();
            company = CompanyStore.Current;
            Build();
            Refresh();
        }

        void Build()
        {
            var root = (RectTransform)Ui.CreateCanvas("OfficeCanvas").transform;

            BuildRoom(root);
            BuildTopBar(root);
            BuildMural(root);
            BuildLastContract(root);
            BuildComingSoon(root);
            BuildDoor(root);
            BuildTeam(root);
            BuildBottom(root);
            offers = OffersPanel.Create(root, company, Accept);
        }

        // ---- Cenário ---------------------------------------------------------------------

        static void BuildRoom(RectTransform root)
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

        void BuildTopBar(RectTransform root)
        {
            var bar = Ui.Box("TopBar", root, Theme.PanelRaised).rectTransform;
            bar.HBand(true, 0, TopHeight);
            Ui.Label("Caption", bar, "CAMPANHA · PROTÓTIPO DO ESCRITÓRIO", Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 14, 18, 40, 0);
            Ui.Label("Title", bar, company.Data.name, Theme.Display, 44, Theme.Text).rectTransform.HBand(true, 32, 52, 40, 0);

            cashLabel = Ui.Label("Cash", bar, "", Theme.Display, 40, Theme.Text, TextAnchor.MiddleRight);
            cashLabel.rectTransform.Place(new Vector2(1, 1), new Vector2(-640, -20), new Vector2(420, 60));
            Ui.Label("CashCaption", bar, "CAIXA DA EMPRESA", Theme.MonoBold, 12, Theme.TextMuted, TextAnchor.MiddleRight)
                .rectTransform.Place(new Vector2(1, 1), new Vector2(-640, -8), new Vector2(420, 16));
            contractsLabel = Ui.Label("Contracts", bar, "", Theme.MonoBold, 16, Theme.TextMuted, TextAnchor.MiddleLeft);
            contractsLabel.rectTransform.Place(new Vector2(1, 1), new Vector2(-210, -18), new Vector2(200, 60));

            var menu = Ui.Button("Menu", bar, "MENU", Ui.ButtonStyle.Ghost, GoToMenu, 24);
            menu.Rect.Place(new Vector2(1, 1), new Vector2(-40, -22), new Vector2(140, 52));
        }

        /// <summary>Mural de cortiça com as 3 propostas presas: clicar abre os contratos.</summary>
        void BuildMural(RectTransform root)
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

        void BuildLastContract(RectTransform root)
        {
            var poster = Ui.Box("LastContract", root, Theme.Paper).rectTransform;
            poster.Place(new Vector2(0, 1), new Vector2(Margin + 590, -(TopHeight + 36)), new Vector2(440, 300));
            Ui.Box("Stripe", poster, Theme.Steel).rectTransform.HBand(true, 0, 8);
            Ui.Label("Heading", poster, "ÚLTIMO CONTRATO", Theme.MonoBold, 14, Theme.InkMuted).rectTransform.HBand(true, 24, 20, 28, 28);
            lastLabel = Ui.Label("Body", poster, "", Theme.Body, 19, Theme.Ink, TextAnchor.UpperLeft, wrap: true);
            lastLabel.lineSpacing = 1.2f;
            lastLabel.rectTransform.HBand(true, 54, 230, 28, 28);
        }

        /// <summary>Faixa de obra no chão: o que ainda não existe no escritório, sem botão falso.</summary>
        static void BuildComingSoon(RectTransform root)
        {
            var plaque = Ui.Box("ComingSoon", root, Theme.PanelRaised).rectTransform;
            plaque.Place(new Vector2(1, 0), new Vector2(-Margin, BottomHeight + 24), new Vector2(600, 48));
            var tape = Ui.Hazard("Tape", plaque);
            tape.rectTransform.VBand(true, 0, 16);
            Ui.SetHazardTiling(tape, 16, 48);
            Ui.Label("Body", plaque, "EM OBRA: banco · contratação · ranking", Theme.MonoBold, 15, Theme.TextMuted)
                .rectTransform.Fill().offsetMin = new Vector2(32, 0);
        }

        void BuildDoor(RectTransform root)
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

        /// <summary>As mesmas pessoas do quadro, nas mesas da sua área.</summary>
        void BuildTeam(RectTransform root)
        {
            var team = TeamContent.CreateTeam();
            payroll = new TeamState(team).DailyCost();
            // Desenvolvimento preso à esquerda e Testes à direita: cabe de 4:3 a 16:9.
            BuildZone(root, "DESENVOLVIMENTO", 0, Margin, 760);
            BuildZone(root, "TESTES", 1, -Margin, 520);

            int testers = 0, dev = 0, test = 0;
            foreach (var m in team.members)
                if (m.skill == Skill.Testing) testers++;

            foreach (var m in team.members)
            {
                bool isDev = m.skill == Skill.Development;
                var w = WorkerView.Create(root, m.appearance, WorkerScale, true);
                var anchor = new Vector2(isDev ? 0 : 1, 1);
                float x = isDev ? Margin + 60 + dev++ * WorkerSlot : -(Margin + 60) - (testers - 1 - test++) * WorkerSlot;
                w.Rect.Place(anchor, new Vector2(x, -(WallBottom + 120)), w.Rect.sizeDelta);
                w.SetName(m.name + " · " + ColumnView.SeniorityTag(m.seniority));
                workers.Add(w);
            }
        }

        static void BuildZone(RectTransform root, string title, float side, float x, float width)
        {
            var zone = Ui.Box("Zone " + title, root, new Color(1, 1, 1, 0.03f)).rectTransform;
            zone.Place(new Vector2(side, 1), new Vector2(x, -(WallBottom + 50)), new Vector2(width, 300));
            var tape = Ui.Hazard("Tape", zone, 0.5f);
            tape.rectTransform.HBand(true, 0, 6);
            Ui.SetHazardTiling(tape, width, 6);
            Ui.Label("Title", zone, title, Theme.MonoBold, 14, Theme.TextMuted).rectTransform.HBand(true, 16, 20, 20, 20);
        }

        void BuildBottom(RectTransform root)
        {
            var bar = Ui.Box("BottomBar", root, Theme.PanelRaised).rectTransform;
            bar.HBand(false, 0, BottomHeight);
            Ui.Box("Rule", bar, Theme.Safety).rectTransform.VBand(true, 0, 6);
            message = Ui.Label("Message", bar, "", Theme.Body, 21, Theme.Text, TextAnchor.MiddleLeft, wrap: true);
            message.rectTransform.Fill(32);
        }

        // ---- Estado -----------------------------------------------------------------------

        void Refresh()
        {
            cashLabel.text = Theme.Money(company.Cash);
            cashLabel.color = company.Cash < 0 ? Theme.Error : Theme.Text;
            contractsLabel.text = company.Data.completed + " ENTREGUE(S)\n" + company.Data.failed + " COM MULTA\nFOLHA " + Theme.Money(payroll) + "/DIA";
            doorAction.gameObject.SetActive(company.HasActive);
            noProject.gameObject.SetActive(!company.HasActive);
            RefreshNotes();
            RefreshLast();
            RefreshTeam();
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
            muralButton.interactable = !company.HasActive;
        }

        void RefreshLast()
        {
            var s = company.Last;
            if (s == null)
            {
                lastLabel.text = "Nenhum contrato ainda.\nEscolha uma proposta no mural: a previsão mostra quanto a sua equipe comporta.";
                return;
            }

            lastLabel.text = s.client + "\n" +
                             (s.completed ? "Entregue: " : "Não concluído: ") + s.delivered + " de " + s.total + " cartões\n" +
                             "Receita " + Theme.Money(s.earned) + (s.fine > 0 ? " · multa " + Theme.Money(-s.fine) : "") + "\n" +
                             "Custo do projeto " + Theme.Money(-s.cost) + "\n" +
                             "<b>Lucro " + Theme.Money(s.Profit) + "</b>";
        }

        void RefreshTeam()
        {
            var team = TeamContent.CreateTeam();
            var last = company.Last;
            for (int i = 0; i < workers.Count; i++)
            {
                var m = team.members[i];
                string area = m.skill == Skill.Development ? "DESENV." : "TESTES";
                if (company.HasActive) workers[i].Set(Pose.Work, "NO PROJETO", Theme.Safety);
                else if (last != null && last.completed) workers[i].Set(Pose.Happy, "ENTREGAMOS", Theme.Ok);
                else if (last != null) workers[i].Set(Pose.Stuck, "DEU MULTA", Theme.Error);
                else workers[i].Set(Pose.Idle, area + " · LIVRE", Theme.TextMuted);
            }
        }

        string MessageText()
        {
            if (company.HasActive)
                return "Contrato com " + company.Active.client + " em andamento. Entre na sala do projeto para trabalhar no quadro Kanban.";

            var s = company.Last;
            if (s == null)
                return "Bem-vindo ao escritório. Clique no mural para ver as propostas dos clientes e escolher o primeiro projeto.";
            return s.completed
                ? "Projeto entregue e pago. O mural tem propostas novas: escolha o próximo do tamanho que o fluxo comporta."
                : "Projeto não concluído: a empresa pagou a multa. Antes de aceitar de novo, compare a previsão com o prazo.";
        }

        // ---- Intenções do jogador ---------------------------------------------------------

        void ShowOffers()
        {
            if (company.HasActive) return;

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

        void GoToMenu()
        {
            GameSession.OfficeRun = false;
            SceneManager.LoadScene(GameSession.MenuScene);
        }
    }
}
