using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Base das janelas do escritório: fundo que bloqueia o cenário, painel, título e FECHAR.</summary>
    public abstract class OfficeModal
    {
        protected readonly Company Company;
        protected readonly Action OnChanged;
        protected RectTransform Panel, Body;

        public RectTransform Rect { get; private set; }
        public bool IsOpen => Rect.gameObject.activeSelf;

        protected OfficeModal(Company company, Action onChanged)
        {
            Company = company;
            OnChanged = onChanged;
        }

        public void Show()
        {
            Refresh();
            Rect.gameObject.SetActive(true);
            Rect.SetAsLastSibling();
            Tween.Pop(Panel, 1.02f, 0.2f);
        }

        public void Hide() => Rect.gameObject.SetActive(false);

        protected abstract void Refresh();

        protected void BuildFrame(RectTransform root, string name, string heading, Vector2 size, bool closable)
        {
            var dim = Ui.Box(name, root, Theme.Shadow, raycast: true);
            dim.rectTransform.Fill();
            Rect = dim.rectTransform;
            Panel = Ui.Box("Panel", Rect, Theme.Panel, raycast: true).rectTransform;
            Panel.Place(new Vector2(0.5f, 0.5f), Vector2.zero, size);
            Ui.Box("Rule", Panel, Theme.Safety).rectTransform.HBand(true, 0, 4);
            Ui.Label("Heading", Panel, heading, Theme.Display, 40, Theme.Text).rectTransform.HBand(true, 22, 46, 48, 220);
            if (closable)
            {
                var close = Ui.Button("Close", Panel, "FECHAR", Ui.ButtonStyle.Secondary, Hide, 24);
                close.Rect.Place(new Vector2(1, 1), new Vector2(-40, -26), new Vector2(160, 52));
            }
            Body = Ui.Rect("Body", Panel);
            Body.Anchor(0, 0, 1, 1, 48, 36, 48, 92);
            Hide();
        }

        /// <summary>Executa a ação do jogador e, se mudou algo, salva e redesenha.</summary>
        protected void Act(Func<bool> action)
        {
            if (!action()) return;

            OnChanged?.Invoke();
            Refresh();
        }

        protected static void Clear(RectTransform rt)
        {
            for (int i = rt.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(rt.GetChild(i).gameObject);
        }

        protected static Ui.UiButton SmallButton(string name, Transform parent, string text, bool enabled, Action onClick, Ui.ButtonStyle style = Ui.ButtonStyle.Secondary)
        {
            var b = Ui.Button(name, parent, text, style, onClick, 18);
            b.Button.interactable = enabled;
            return b;
        }
    }

    /// <summary>Mesa do banco (ADR-0025): dívida, limite pela reputação, juros por dia, pegar e pagar.</summary>
    public class BankPanel : OfficeModal
    {
        Text info;
        Ui.UiButton borrowSmall, borrowBig, repaySmall, repayAll;

        BankPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static BankPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new BankPanel(c, onChanged);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildFrame(root, "Bank", "BANCO", new Vector2(900, 560), true);
            info = Ui.Label("Info", Body, "", Theme.Body, 21, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            info.lineSpacing = 1.3f;
            info.rectTransform.HBand(true, 0, 300);
            borrowSmall = SmallButton("Borrow1000", Body, "PEGAR R$ 1.000", true, () => Act(() => Company.Borrow(1000) > 0));
            borrowSmall.Rect.Place(Vector2.zero, new Vector2(0, 0), new Vector2(190, 56));
            borrowBig = SmallButton("Borrow5000", Body, "PEGAR R$ 5.000", true, () => Act(() => Company.Borrow(5000) > 0));
            borrowBig.Rect.Place(Vector2.zero, new Vector2(204, 0), new Vector2(190, 56));
            repaySmall = SmallButton("Repay1000", Body, "PAGAR R$ 1.000", true, () => Act(() => Company.Repay(1000) > 0));
            repaySmall.Rect.Place(Vector2.zero, new Vector2(408, 0), new Vector2(190, 56));
            repayAll = SmallButton("RepayAll", Body, "QUITAR", true, () => Act(() => Company.Repay(Company.Data.debt) > 0), Ui.ButtonStyle.Primary);
            repayAll.Rect.Place(Vector2.zero, new Vector2(612, 0), new Vector2(190, 56));
        }

        protected override void Refresh()
        {
            var d = Company.Data;
            var s = Company.Settings;
            info.text = "Dívida <b>" + Theme.Money(d.debt) + "</b> · limite " + Theme.Money(Company.CreditLimit) + " (pela reputação " + d.reputation + ")\n" +
                        "Juros de " + Theme.Number(s.dailyInterestPermille / 10.0, "0.0") + "% ao dia: " + Theme.Money(Company.DailyInterest) + " por dia com a dívida de hoje\n" +
                        "Juros pagos na campanha: " + Theme.Money(d.interestPaid) + "\n\n" +
                        "Se o caixa zerar no meio do projeto, o banco cobre sozinho até o limite. No fim de cada projeto, metade do lucro abate a dívida. " +
                        "Dívida parada custa todo dia, como cartão parado no quadro.";
            borrowSmall.Button.interactable = Company.CreditAvailable > 0 && !Company.IsBankrupt;
            borrowBig.Button.interactable = Company.CreditAvailable > 0 && !Company.IsBankrupt;
            repaySmall.Button.interactable = d.debt > 0 && Company.Cash > 0;
            repayAll.Button.interactable = d.debt > 0 && Company.Cash > 0;
        }
    }

    /// <summary>Recursos humanos: a equipe (promover, demitir) e os candidatos da rodada (contratar).</summary>
    public class TeamPanel : OfficeModal
    {
        const float RowHeight = 56, RowGap = 8;

        RectTransform teamList, candidateList;
        Text note;

        TeamPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static TeamPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new TeamPanel(c, onChanged);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildFrame(root, "TeamPanel", "EQUIPE E CONTRATAÇÃO", new Vector2(1500, 760), true);
            Ui.Label("TeamCaption", Body, "SUA EQUIPE", Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 0, 18, 0, 0, 0, 0.5f);
            teamList = Ui.Rect("Team", Body);
            teamList.Anchor(0, 0, 0.5f, 1, 0, 40, 16, 28);
            Ui.Label("CandidatesCaption", Body, "CANDIDATOS DA RODADA", Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 0, 18, 16, 0, 0.5f, 1);
            candidateList = Ui.Rect("Candidates", Body);
            candidateList.Anchor(0.5f, 0, 1, 1, 16, 40, 0, 28);
            note = Ui.Label("Note", Body, "", Theme.Body, 17, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true);
            note.rectTransform.HBand(false, 0, 32);
        }

        protected override void Refresh()
        {
            Clear(teamList);
            Clear(candidateList);
            var s = Company.Settings;
            var team = Company.Data.team;
            for (int i = 0; i < team.Count; i++) TeamRow(team[i], i, s);
            var candidates = Company.Candidates;
            for (int i = 0; i < candidates.Count; i++) CandidateRow(candidates[i], i, s);

            note.text = Company.HasActive
                ? "A equipe só muda entre projetos: termine o contrato em andamento."
                : "Contratar custa uma semana de salário; demitir também. Promover exige experiência: júnior 2 projetos, pleno 3. " +
                  "Equipe: " + team.Count + " de " + CampaignRules.MaxTeam + " · folha " + Theme.Money(Company.Payroll) + "/dia.";
        }

        void TeamRow(DeveloperDef d, int index, CampaignSettings s)
        {
            var row = Row(teamList, "Member" + index, index, d);
            int need = Hiring.ProjectsToPromote(d.seniority);
            string xp = d.seniority == Seniority.Senior ? "topo" : "sobe com " + d.projects + "/" + need;
            Detail(row, Area(d.skill) + " · " + Theme.Money(Hiring.SalaryOf(d.seniority, s)) + "/dia · " + xp, 300);

            bool free = Company.CanChangeTeam;
            var promote = SmallButton("Promote" + index, row, "PROMOVER", free && Hiring.CanPromote(d), () => Act(() => Company.Promote(d.id)));
            promote.Rect.Place(new Vector2(1, 0.5f), new Vector2(-168, 0), new Vector2(140, 44));
            var fire = SmallButton("Fire" + index, row, "DEMITIR " + Theme.Money(Hiring.FireCost(d.seniority, s)), free, () => Act(() => Company.Fire(d.id)), Ui.ButtonStyle.Ghost);
            fire.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(156, 44));
        }

        void CandidateRow(DeveloperDef d, int index, CampaignSettings s)
        {
            var row = Row(candidateList, "Candidate" + index, index, d);
            Detail(row, Area(d.skill) + " · " + Theme.Money(Hiring.SalaryOf(d.seniority, s)) + "/dia");

            int cost = Hiring.HireCost(d.seniority, s);
            bool can = Company.CanChangeTeam && Company.Data.team.Count < CampaignRules.MaxTeam && Company.Cash >= cost;
            var hire = SmallButton("Hire" + index, row, "CONTRATAR " + Theme.Money(cost), can, () => Act(() => Company.Hire(d.id)), Ui.ButtonStyle.Primary);
            hire.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(220, 44));
        }

        static RectTransform Row(RectTransform list, string name, int index, DeveloperDef d)
        {
            var row = Ui.Box(name, list, Theme.PanelRaised).rectTransform;
            row.HBand(true, index * (RowHeight + RowGap), RowHeight);
            var head = Ui.Rect("Head", row).gameObject.AddComponent<Image>();
            head.sprite = Crew.Head(d.appearance);
            head.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(36, 36));
            Ui.Label("Name", row, d.name + " · " + ColumnView.SeniorityTag(d.seniority), Theme.MonoBold, 16, Theme.Text)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(60, -6), new Vector2(260, 22));
            return row;
        }

        static void Detail(RectTransform row, string text, float width = 360) =>
            Ui.Label("Detail", row, text, Theme.Mono, 13, Theme.TextMuted).rectTransform.Place(new Vector2(0, 0), new Vector2(60, 6), new Vector2(width, 20));

        static string Area(Skill s) => s == Skill.Development ? "Desenv." : "Testes";
    }

    /// <summary>Começo de campanha e falência (ADR-0022, ADR-0026): escolher a dificuldade, sem voltar atrás.</summary>
    public class CampaignPanel : OfficeModal
    {
        readonly Action<Difficulty> onStart;
        readonly Action onMenu;
        Text intro;

        CampaignPanel(Company c, Action<Difficulty> onStart, Action onMenu) : base(c, null)
        {
            this.onStart = onStart;
            this.onMenu = onMenu;
        }

        public static CampaignPanel Create(RectTransform root, Company c, Action<Difficulty> onStart, Action onMenu)
        {
            var p = new CampaignPanel(c, onStart, onMenu);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildFrame(root, "Campaign", "NOVA CAMPANHA", new Vector2(1240, 720), false);
            intro = Ui.Label("Intro", Body, "", Theme.Body, 20, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            intro.lineSpacing = 1.25f;
            intro.rectTransform.HBand(true, 0, 150);
            for (int i = 0; i < Difficulties.All.Length; i++) DifficultyRow(Difficulties.All[i], i);
            var menu = Ui.Button("CampaignMenu", Body, "MENU", Ui.ButtonStyle.Ghost, () => onMenu?.Invoke(), 22);
            menu.Rect.Place(Vector2.zero, Vector2.zero, new Vector2(160, 52));
        }

        void DifficultyRow(Difficulty d, int index)
        {
            var s = CampaignRules.For(d);
            var row = Ui.Box("Difficulty" + index, Body, Theme.PanelRaised).rectTransform;
            row.HBand(true, 166 + index * 82, 72);
            Ui.Box("Mark", row, d == Difficulty.Pesadelo ? Theme.Error : Theme.Safety).rectTransform.VBand(true, 0, 6);
            Ui.Label("Name", row, Difficulties.Name(d).ToUpperInvariant(), Theme.Display, 30, Theme.Text).rectTransform.Place(new Vector2(0, 0.5f), new Vector2(24, 0), new Vector2(200, 50));
            string text = "Caixa " + Theme.Money(s.startCash) + " · juros " + Theme.Number(s.dailyInterestPermille / 10.0, "0.0") + "% ao dia · salários " + s.salaryPercent + "% · " +
                          (s.forecastVisible ? "previsão no mural" : "sem previsão no mural");
            Ui.Label("Text", row, text, Theme.Body, 17, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true).rectTransform.Anchor(0, 0, 1, 1, 230, 0, 230, 0);
            var start = Ui.Button("Start" + index, row, "COMEÇAR", Ui.ButtonStyle.Primary, () => onStart?.Invoke(d), 22);
            start.Rect.Place(new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(190, 52));
        }

        protected override void Refresh()
        {
            var d = Company.Data;
            if (!Company.IsBankrupt)
            {
                intro.text = "Sua empresa começa pequena: 5 pessoas, um caixa e nenhuma reputação. Escolha projetos no mural, entregue com fluxo saudável e suba no ranking. " +
                             "A dificuldade muda só os números (caixa, juros, salários, riscos) e fica até o fim da campanha.";
                return;
            }
            intro.text = "<b>A EMPRESA FALIU.</b> " + d.completed + " projeto(s) entregue(s), " + d.failed + " com multa, juros pagos " + Theme.Money(d.interestPaid) +
                         ", " + Company.Position + "º no ranking. O caixa ficou negativo com o crédito no limite. A falência é definitiva: comece uma campanha nova.";
        }
    }
}
