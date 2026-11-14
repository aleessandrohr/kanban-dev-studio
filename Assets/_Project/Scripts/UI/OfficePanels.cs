using System;
using KanbanFactory.Core;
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
                        "Se o caixa zerar no meio do projeto, o banco cobre a diferença sozinho, até o limite. No fim de cada projeto, metade do lucro vai para a dívida. " +
                        "Os juros correm todo dia de projeto, então vale pagar assim que sobrar caixa.";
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
                ? "Durante um contrato a equipe fica como está. Contratações e demissões voltam quando o projeto terminar."
                : "Contratar e demitir custam uma semana de salário cada. Para promover, júnior precisa de 2 projetos, pleno de 3 e sênior de 4 (vira Tech Lead, um por empresa). " +
                  "Equipe: " + team.Count + " de " + CampaignRules.MaxTeam + " · folha " + Theme.Money(Company.Payroll) + "/dia.";
        }

        void TeamRow(DeveloperDef d, int index, CampaignSettings s)
        {
            var row = Row(teamList, "Member" + index, index, d);
            int need = Hiring.ProjectsToPromote(d.seniority);
            string xp = d.seniority == Seniority.TechLead ? "topo"
                : d.seniority == Seniority.Senior && Company.HasTechLead ? "já há Tech Lead"
                : "sobe com " + d.projects + "/" + need;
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

        static string Area(Skill s) => s == Skill.Development ? "Dev" : "QA";
    }

    /// <summary>Falência (ADR-0026): definitiva. A empresa falida continua nos saves; a próxima nasce no menu (ADR-0045).</summary>
    public class CampaignPanel : OfficeModal
    {
        readonly Action onNew;
        readonly Action onMenu;
        Text intro;

        CampaignPanel(Company c, Action onNew, Action onMenu) : base(c, null)
        {
            this.onNew = onNew;
            this.onMenu = onMenu;
        }

        public static CampaignPanel Create(RectTransform root, Company c, Action onNew, Action onMenu)
        {
            var p = new CampaignPanel(c, onNew, onMenu);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildFrame(root, "Campaign", Texts.Get("bankrupt.title"), new Vector2(1100, 460), false);
            intro = Ui.Label("Intro", Body, "", Theme.Body, 21, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            intro.lineSpacing = 1.25f;
            intro.rectTransform.HBand(true, 0, 200);
            var fresh = Ui.Button("NewCompany", Body, Texts.Get("bankrupt.new"), Ui.ButtonStyle.Primary, () => onNew?.Invoke(), 26);
            fresh.Rect.Place(new Vector2(1, 0), Vector2.zero, new Vector2(300, 64));
            var menu = Ui.Button("CampaignMenu", Body, Texts.Get("common.menu"), Ui.ButtonStyle.Ghost, () => onMenu?.Invoke(), 22);
            menu.Rect.Place(Vector2.zero, Vector2.zero, new Vector2(160, 64));
        }

        protected override void Refresh()
        {
            var d = Company.Data;
            intro.text = Texts.Plural("bankrupt.body", d.completed, d.name, d.failed, Theme.Money(d.interestPaid), Company.Position);
        }
    }
}
