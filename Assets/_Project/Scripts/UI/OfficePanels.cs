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
            SynthAudioService.Instance.Play(Sfx.Whoosh);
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
        protected void Act(Func<bool> action, Sfx sound = Sfx.Purchase)
        {
            if (!action()) return;

            SynthAudioService.Instance.Play(sound);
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

    /// <summary>
    /// Banco como central financeira (ADR-0025 e ADR-0050): à esquerda, os números da empresa e o histórico dos
    /// projetos; à direita, os empréstimos parcelados e a dívida de emergência.
    /// </summary>
    public class BankPanel : OfficeModal
    {
        const float Half = 668, RowHeight = 58, RowGap = 8;

        Text summary, totals, note;
        RectTransform history, offers, loans;
        Ui.UiButton repaySmall, repayAll;

        BankPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static BankPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new BankPanel(c, onChanged);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildFrame(root, "Bank", "BANCO", new Vector2(1500, 780), true);

            Caption("FinanceCaption", "FINANÇAS DA EMPRESA", 0, 0);
            summary = Ui.Label("Summary", Body, "", Theme.Body, 18, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            summary.lineSpacing = 1.25f;
            summary.rectTransform.Place(new Vector2(0, 1), new Vector2(0, -26), new Vector2(Half, 170));
            Caption("HistoryCaption", "ÚLTIMOS PROJETOS", 0, 210);
            history = Ui.Rect("History", Body);
            history.Place(new Vector2(0, 1), new Vector2(0, -236), new Vector2(Half, 300));
            totals = Ui.Label("Totals", Body, "", Theme.MonoBold, 15, Theme.Text, TextAnchor.UpperLeft);
            totals.rectTransform.Place(new Vector2(0, 1), new Vector2(0, -548), new Vector2(Half, 24));

            float x = Half + 68;
            Caption("OffersCaption", "EMPRÉSTIMOS", x, 0);
            offers = Ui.Rect("Offers", Body);
            offers.Place(new Vector2(0, 1), new Vector2(x, -26), new Vector2(Half, 3 * (RowHeight + RowGap)));
            Caption("LoansCaption", "EM ABERTO", x, 236);
            loans = Ui.Rect("Loans", Body);
            loans.Place(new Vector2(0, 1), new Vector2(x, -262), new Vector2(Half, 2 * (RowHeight + RowGap)));

            Caption("DebtCaption", "DÍVIDA DE EMERGÊNCIA", x, 420);
            repaySmall = SmallButton("Repay1000", Body, "PAGAR R$ 1.000", true, () => Act(() => Company.Repay(1000) > 0));
            repaySmall.Rect.Place(new Vector2(0, 1), new Vector2(x, -446), new Vector2(200, 50));
            repayAll = SmallButton("RepayAll", Body, "QUITAR DÍVIDA", true, () => Act(() => Company.Repay(Company.Data.debt) > 0), Ui.ButtonStyle.Primary);
            repayAll.Rect.Place(new Vector2(0, 1), new Vector2(x + 214, -446), new Vector2(220, 50));

            note = Ui.Label("Note", Body, "", Theme.Body, 16, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            note.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -512), new Vector2(Half, 120));
        }

        void Caption(string name, string text, float x, float y) =>
            Ui.Label(name, Body, text, Theme.MonoBold, 13, Theme.Safety).rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(Half, 18));

        protected override void Refresh()
        {
            var d = Company.Data;
            var s = Company.Settings;
            summary.text =
                "Caixa <b>" + Theme.Money(d.cash) + "</b> · valor de mercado " + Theme.Money(Company.MarketValue) + "\n" +
                "Folha de salários " + Theme.Money(Company.Payroll) + " por dia de projeto\n" +
                "Deve " + Theme.Money(Company.TotalDebt) + ": emergência " + Theme.Money(d.debt) + " (" + Theme.Number(s.dailyInterestPermille / 10.0, "0.0") +
                "% ao dia, " + Theme.Money(Company.DailyInterest) + "/dia) e empréstimos " + Theme.Money(Company.LoanBalance) + "\n" +
                "Limite de crédito " + Theme.Money(Company.CreditLimit) + " pela reputação " + d.reputation + " · disponível " + Theme.Money(Company.CreditAvailable) + "\n" +
                "Juros de emergência pagos na campanha: " + Theme.Money(d.interestPaid);
            RebuildHistory(d);
            RebuildOffers();
            RebuildLoans(d);
            repaySmall.Button.interactable = d.debt > 0 && Company.Cash > 0;
            repayAll.Button.interactable = d.debt > 0 && Company.Cash > 0;
            note.text = Company.HasActive
                ? "Empréstimo novo só entre projetos. A parcela de cada empréstimo sai do caixa no fim do projeto."
                : "A parcela sai do caixa no fim de cada projeto; se faltar caixa, o banco cobre com dívida de emergência, que cobra juros por dia. " +
                  "Metade do lucro de cada projeto abate a dívida de emergência sozinha.";
        }

        void RebuildHistory(CompanyData d)
        {
            Clear(history);
            HistoryRow(-1, "CLIENTE", "RESULTADO", "RECEITA", "CUSTO", "LUCRO", Theme.TextMuted);
            int revenue = 0, cost = 0;
            for (int i = d.history.Count - 1, row = 0; i >= 0 && row < 7; i--, row++)
            {
                var h = d.history[i];
                revenue += h.Net;
                cost += h.cost;
                HistoryRow(row, h.client, h.completed ? "entregue" : "multa", Theme.MoneyShort(h.Net), Theme.MoneyShort(h.cost), Theme.MoneyShort(h.Profit),
                    h.Profit >= 0 ? Theme.Ok : Theme.Error);
            }
            if (d.history.Count == 0)
                Ui.Label("Empty", history, "Nenhum projeto fechado ainda.", Theme.Body, 17, Theme.TextMuted).rectTransform.HBand(true, 34, 26);
            totals.text = d.history.Count == 0 ? "" : "NESTES PROJETOS  receita " + Theme.MoneyShort(revenue) + " · custo " + Theme.MoneyShort(cost) + " · lucro " + Theme.MoneyShort(revenue - cost);
        }

        void HistoryRow(int row, string client, string result, string revenue, string cost, string profit, Color profitColor)
        {
            float y = (row + 1) * 34;
            bool head = row < 0;
            Color c = head ? Theme.TextMuted : Theme.Text;
            Cell(client, 0, y, 260, c, head);
            Cell(result, 270, y, 110, head ? c : result == "entregue" ? Theme.Ok : Theme.Error, head);
            Cell(revenue, 390, y, 90, c, head);
            Cell(cost, 490, y, 90, c, head);
            Cell(profit, 590, y, 90, head ? c : profitColor, head);
        }

        void Cell(string text, float x, float y, float w, Color color, bool head) =>
            Ui.Label("Cell", history, text, head ? Theme.MonoBold : Theme.Mono, head ? 12 : 15, color)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(w, 28));

        void RebuildOffers()
        {
            Clear(offers);
            var list = Company.LoanOffers;
            for (int i = 0; i < list.Count; i++)
            {
                var o = list[i];
                var row = Ui.Box("Offer" + i, offers, Theme.PanelRaised).rectTransform;
                row.HBand(true, i * (RowHeight + RowGap), RowHeight);
                Ui.Label("Name", row, o.Name.ToUpperInvariant() + " · " + Theme.Money(o.Principal), Theme.MonoBold, 16, Theme.Text)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(16, -6), new Vector2(420, 22));
                Ui.Label("Terms", row, o.Installments + " parcelas de " + Theme.Money(o.Installment) + " · total " + Theme.Money(o.Total) + " (juros " + o.FeePercent + "%)",
                    Theme.Body, 15, Theme.TextMuted).rectTransform.Place(new Vector2(0, 1), new Vector2(16, -30), new Vector2(460, 22));
                bool can = !Company.HasActive && !Company.IsBankrupt && o.Total <= Company.CreditAvailable;
                string id = o.Id;
                var take = SmallButton("Take" + i, row, "CONTRATAR", can, () => Act(() => Company.TakeLoan(id), Sfx.Coin), Ui.ButtonStyle.Primary);
                take.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(170, 44));
            }
        }

        void RebuildLoans(CompanyData d)
        {
            Clear(loans);
            if (d.loans.Count == 0)
            {
                Ui.Label("None", loans, "Nenhum empréstimo em aberto.", Theme.Body, 17, Theme.TextMuted).rectTransform.HBand(true, 0, 30);
                return;
            }
            for (int i = 0; i < d.loans.Count && i < 2; i++)
            {
                var l = d.loans[i];
                var row = Ui.Box("Loan" + i, loans, Theme.PanelRaised).rectTransform;
                row.HBand(true, i * (RowHeight + RowGap), RowHeight);
                Ui.Label("Name", row, l.name.ToUpperInvariant() + " · falta " + Theme.Money(l.Remaining), Theme.MonoBold, 16, Theme.Text)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(16, -6), new Vector2(440, 22));
                Ui.Label("Terms", row, "próxima parcela " + Theme.Money(l.NextInstallment) + " · " + l.paidInstallments + " de " + l.installments + " pagas",
                    Theme.Body, 15, Theme.TextMuted).rectTransform.Place(new Vector2(0, 1), new Vector2(16, -30), new Vector2(460, 22));
                int index = i;
                var pay = SmallButton("PayOff" + i, row, "QUITAR " + Theme.MoneyShort(l.Remaining), Company.Cash >= l.Remaining, () => Act(() => Company.PayOffLoan(index)));
                pay.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(170, 44));
            }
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
                : "Cada etapa de cartão terminada dá XP a quem trabalhou nela. Promover paga um bônus e sobe o salário; demitir custa mais quanto mais sênior. " +
                  "Com Tech Lead (um por empresa), júnior aprende mais rápido. Cada pessoa precisa de uma estação; o escritório ganha uma a cada porte. Equipe: " + team.Count + " de " + Company.Seats + " estações" +
                  " · folha " + Theme.Money(Company.Payroll) + "/dia.";
        }

        void TeamRow(DeveloperDef d, int index, CampaignSettings s)
        {
            var row = Row(teamList, "Member" + index, index, d);
            bool top = d.seniority == Seniority.TechLead;
            int need = Hiring.XpToPromote(d.seniority);
            string xp = top ? "nível máximo"
                : d.seniority == Seniority.Senior && Company.HasTechLead ? "XP " + d.xp + " · já há Tech Lead"
                : d.seniority == Seniority.Senior && !Tiers.TechLeadFor(Company.Tier) ? "XP " + d.xp + " · Tech Lead na " + Tiers.Get(Tiers.Large).Name
                : "XP " + Mathf.Min(d.xp, need) + "/" + need;
            Detail(row, Area(d.skill) + " · " + Theme.Money(Hiring.SalaryOf(d, s)) + "/dia · " + xp, 300);
            XpBar(row, top ? 1f : Mathf.Clamp01(d.xp / (float)need));

            bool free = Company.CanChangeTeam;
            string promoteText = top ? "TECH LEAD" : "PROMOVER " + Theme.MoneyShort(Hiring.PromoteCost(d, s));
            var promote = SmallButton("Promote" + index, row, promoteText, Company.CanPromote(d), () => Act(() => Company.Promote(d.id), Sfx.LevelUp));
            promote.Rect.Place(new Vector2(1, 0.5f), new Vector2(-176, 0), new Vector2(176, 44));
            int fireCost = Hiring.FireCost(d, s);
            var fire = SmallButton("Fire" + index, row, "DEMITIR " + Theme.MoneyShort(fireCost), free && Company.Cash >= fireCost, () => Act(() => Company.Fire(d.id), Sfx.Fire), Ui.ButtonStyle.Ghost);
            fire.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 44));
        }

        void CandidateRow(DeveloperDef d, int index, CampaignSettings s)
        {
            var row = Row(candidateList, "Candidate" + index, index, d);
            Detail(row, Area(d.skill) + " · pede " + Theme.Money(Hiring.SalaryOf(d, s)) + "/dia" + AskNote(d.PayPercent));

            int cost = Hiring.HireCost(d, s);
            bool seat = Company.HasFreeSeat;
            bool can = Company.CanChangeTeam && seat && Company.Cash >= cost;
            string label = seat ? "CONTRATAR " + Theme.Money(cost) : Company.NextTier != null ? "MESA NOVA: " + Company.NextTier.Short.ToUpperInvariant() : "SEM ESTAÇÃO LIVRE";
            var hire = SmallButton("Hire" + index, row, label, can, () => Act(() => Company.Hire(d.id)), Ui.ButtonStyle.Primary);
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

        static string AskNote(int payPercent) =>
            payPercent < 100 ? " (abaixo do mercado)" : payPercent > 100 ? " (acima do mercado)" : "";

        /// <summary>Barra de XP ao lado do nome: enche até a próxima promoção.</summary>
        static void XpBar(RectTransform row, float fill)
        {
            var track = Ui.Box("Xp", row, Theme.Rule).rectTransform;
            track.Place(new Vector2(0, 1), new Vector2(196, -14), new Vector2(110, 8));
            var bar = Ui.Box("Fill", track, fill >= 1f ? Theme.Ok : Theme.Safety).rectTransform;
            bar.Anchor(0, 0, Mathf.Max(0.02f, fill), 1, 0, 0, 0, 0);
        }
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
