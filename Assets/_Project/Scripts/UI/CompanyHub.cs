using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Visão geral da empresa (ADR-0058), a primeira aba do menu da empresa: os números principais em blocos e um
    /// resumo de cada área (porte, finanças, stack e último projeto) com o atalho para a aba dela.
    /// </summary>
    public class OverviewPanel : OfficeModal
    {
        const float Left = 660, Right = 684, RightX = 720, TileW = 210, TileH = 104, TileGap = 15;

        RectTransform content;

        OverviewPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static OverviewPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new OverviewPanel(c, onChanged);
            p.BuildHubFrame(root, "OverviewPanel", HubOverview);
            p.content = Ui.Rect("Content", p.Body);
            p.content.Fill();
            return p;
        }

        protected override void Refresh()
        {
            Clear(content);
            var d = Company.Data;
            Ui.Label("Name", content, d.name, Theme.Display, 44, Theme.Text).rectTransform.Place(new Vector2(0, 1), Vector2.zero, new Vector2(Left, 52));
            Ui.Label("Tier", content, Company.CurrentTier.Name.ToUpperInvariant() + " · " + Difficulties.Name(d.difficulty).ToUpperInvariant() +
                                      " · VOCÊ TEM " + Company.Ownership + "% DA EMPRESA", Theme.MonoBold, 14, Theme.Safety)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -56), new Vector2(Left, 20));

            int runway = Company.RunwayDays;
            Tile(0, "CAIXA", Theme.Money(d.cash), Company.TotalDebt > 0 ? "deve " + Theme.Money(Company.TotalDebt) : "sem dívida", d.cash < 0 ? Theme.Error : Theme.Text);
            Tile(1, "FÔLEGO", runway >= 999 ? "-" : runway + " dias", "de folha no caixa", RunwayColor(runway));
            Tile(2, "VALOR DE MERCADO", Theme.MoneyShort(Company.MarketValue), Company.ValuePosition + "º em valor", Theme.Text);
            Tile(3, "REPUTAÇÃO", d.reputation.ToString(), Company.Position + "º no ranking", Theme.Text);
            Tile(4, "ENTREGAS", d.completed.ToString(), d.failed + " com multa · " + d.onTimeStreak + " seguidas no prazo", Theme.Ok);
            Tile(5, "EQUIPE", d.team.Count + " de " + Company.Seats, "mesas · folha " + Theme.Money(Company.Payroll) + "/dia", Theme.Text);

            int promotable = d.team.FindAll(Hiring.CanPromote).Count;
            string people = (promotable > 0 ? promotable + (promotable == 1 ? " pessoa pode ser promovida. " : " pessoas podem ser promovidas. ") : "") +
                            "No escritório, clique em alguém para ver o perfil, promover ou demitir; clique numa mesa vazia para abrir uma vaga.";
            var team = Ui.Label("People", content, people, Theme.Body, 17, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            team.rectTransform.Place(new Vector2(0, 1), new Vector2(0, -330), new Vector2(Left, 60));
            for (int i = 0; i < d.team.Count; i++)
            {
                var head = Ui.Rect("Head" + i, content).gameObject.AddComponent<Image>();
                head.sprite = Crew.Head(d.team[i].appearance);
                head.rectTransform.Place(new Vector2(0, 1), new Vector2(i * 56, -400), new Vector2(48, 44));
            }

            Section(0, "PORTE", TierText(), 190, HubTier);
            Section(1, "FINANÇAS", FinanceText(), 140, HubFinance);
            Section(2, "STACK E PROCESSOS", StackText(), 120, HubStack);
            Section(3, "ÚLTIMO PROJETO", LastText(), 190, -1);
        }

        void Tile(int i, string caption, string value, string detail, Color color)
        {
            var t = Ui.Box("Tile" + i, content, Theme.PanelRaised).rectTransform;
            t.Place(new Vector2(0, 1), new Vector2(i % 3 * (TileW + TileGap), -96 - i / 3 * (TileH + TileGap)), new Vector2(TileW, TileH));
            Ui.Label("Caption", t, caption, Theme.MonoBold, 12, Theme.TextMuted).rectTransform.HBand(true, 12, 16, 14, 10);
            Ui.Label("Value", t, value, Theme.Display, 34, color).rectTransform.HBand(true, 30, 42, 14, 10);
            Ui.Label("Detail", t, detail, Theme.Mono, 12, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true).rectTransform.HBand(true, 74, 28, 14, 10);
        }

        float sectionY;

        void Section(int i, string title, string text, float height, int tab)
        {
            if (i == 0) sectionY = 0;
            var s = Ui.Box("Section" + i, content, Theme.PanelRaised).rectTransform;
            s.Place(new Vector2(0, 1), new Vector2(RightX, -sectionY), new Vector2(Right, height));
            Ui.Box("Mark", s, Theme.Safety).rectTransform.VBand(true, 0, 6);
            Ui.Label("Title", s, title, Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 12, 18, 22, 160);
            Ui.Label("Text", s, text, Theme.Body, 16, Theme.Text, TextAnchor.UpperLeft, wrap: true).rectTransform.Anchor(0, 0, 1, 1, 22, 10, 22, 38);
            if (tab >= 0)
            {
                var open = Ui.Button("Open" + i, s, "ABRIR", Ui.ButtonStyle.Secondary, () => HubNavigate?.Invoke(tab), 16);
                open.Rect.Place(new Vector2(1, 1), new Vector2(-12, -8), new Vector2(130, 34));
            }
            sectionY += height + 12;
        }

        string TierText()
        {
            var next = Company.NextTier;
            if (next == null) return Texts.Get("tier.max");

            var goals = Company.NextTierProgress;
            var lines = new List<string> { "Para virar " + next.Name + ": " + goals.FindAll(g => g.Done).Count + " de " + goals.Count + " metas" };
            foreach (var g in goals) lines.Add((g.Done ? "<color=#5FA777>OK</color> " : "· ") + Tiers.Describe(g));
            return string.Join("\n", lines);
        }

        string FinanceText()
        {
            int offers = Company.InvestorOffers.Count;
            return "Fôlego de " + Company.RunwayDays + " dias · deve " + Theme.Money(Company.TotalDebt) + " · crédito " + Theme.Money(Company.CreditAvailable) + "\n" +
                   (offers > 0 ? "<color=#F2B705>" + offers + (offers == 1 ? " rodada de investimento disponível" : " rodadas de investimento disponíveis") + "</color>"
                       : "Nenhuma rodada de investimento aberta no porte atual") +
                   (Company.Data.equity > 0 ? " · investidores têm " + Company.Data.equity + "%" : "");
        }

        string StackText()
        {
            int used = 0, open = 0;
            foreach (var t in Tools.All)
            {
                if (t.Starter) continue;
                bool owned = t.IsSubscription ? Company.HasLicense(t.Id) : Company.HasUpgrade(t.Id);
                if (owned) used++;
                else if (t.Tier <= Company.Tier) open++;
            }
            return used + " itens em uso · " + (open > 0 ? "<color=#F2B705>" + open + " liberados para comprar</color>" : "nada novo liberado") + "\n" +
                   "IA: " + Tools.Ai(Company.Data.aiPlan).Name + " · licenças " + Theme.Money(Company.LicenseCostPerDay) + "/dia";
        }

        string LastText()
        {
            var s = Company.Last;
            if (s == null) return "Nenhum projeto fechado ainda. O mural na parede tem as propostas.";

            return s.client + " · " + (s.completed ? "<color=#5FA777>entregue</color>" : "<color=#E0533D>multa</color>") +
                   (s.deadline > 0 ? " · " + s.days + " de " + s.deadline + " dias" : "") + "\n" +
                   "Receita " + Theme.Money(s.Net) + " · custo " + Theme.Money(s.cost) + " · lucro " + Theme.Money(s.Profit) +
                   (s.investors > 0 ? "\nInvestidores levaram " + Theme.Money(s.investors) : "") +
                   "\nReputação " + s.reputationBefore + " → " + s.reputationAfter;
        }

        public static Color RunwayColor(int days) => days < 10 ? Theme.Error : days < 25 ? Theme.Partial : Theme.Ok;
    }

    /// <summary>
    /// Finanças da empresa (ADR-0025, ADR-0050, ADR-0058), a aba do banco no menu da empresa. À esquerda: fôlego de
    /// caixa, despesa por dia e o gráfico dos últimos projetos com o prazo. À direita: investidores por porte,
    /// empréstimos e o que está em aberto.
    /// </summary>
    public class FinancePanel : OfficeModal
    {
        const float Half = 668, RightX = 736, RoundH = 60, LoanH = 50, OpenH = 44, Gap = 6, ChartH = 190;

        RectTransform content;

        FinancePanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static FinancePanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new FinancePanel(c, onChanged);
            p.BuildHubFrame(root, "Bank", HubFinance);
            p.content = Ui.Rect("Content", p.Body);
            p.content.Fill();
            return p;
        }

        protected override void Refresh()
        {
            Clear(content);
            Runway();
            Expenses();
            Chart();
            Investors();
            Loans();
            OpenItems();
        }

        // ---- Esquerda ------------------------------------------------------------------------

        void Runway()
        {
            int days = Company.RunwayDays;
            Caption("RunwayCaption", "FÔLEGO DE CAIXA", 0, 0);
            Ui.Label("RunwayDays", content, days >= 999 ? "-" : days + " dias", Theme.Display, 40, OverviewPanel.RunwayColor(days))
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -22), new Vector2(200, 48));
            Ui.Label("RunwayText", content, "de folha com o caixa de hoje: " + Theme.Money(Company.Cash) + " ÷ " + Theme.Money(Company.Payroll) + " por dia de projeto.",
                Theme.Body, 16, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true).rectTransform.Place(new Vector2(0, 1), new Vector2(200, -22), new Vector2(Half - 200, 48));
            var track = Ui.Box("RunwayTrack", content, Theme.Rule).rectTransform;
            track.Place(new Vector2(0, 1), new Vector2(0, -78), new Vector2(Half, 12));
            var fill = Ui.Box("Fill", track, OverviewPanel.RunwayColor(days)).rectTransform;
            fill.Anchor(0, 0, Mathf.Clamp(days / 60f, 0.02f, 1f), 1);
        }

        void Expenses()
        {
            int salaries = Company.SalariesPerDay, licenses = Company.LicenseCostPerDay, ai = Company.AiCostPerDayMax;
            int total = Mathf.Max(1, salaries + licenses + ai);
            Caption("CostCaption", "DESPESA POR DIA DE PROJETO", 0, 112);
            var bar = Ui.Rect("CostBar", content);
            bar.Place(new Vector2(0, 1), new Vector2(0, -136), new Vector2(Half, 22));
            float x = 0;
            Segment(bar, ref x, salaries / (float)total, Theme.Steel);
            Segment(bar, ref x, licenses / (float)total, Theme.Safety);
            Segment(bar, ref x, ai / (float)total, Theme.Partial);
            Ui.Label("CostLegend", content,
                    "<color=#4A7FA8>SALÁRIOS</color> " + Theme.Money(salaries) + "   <color=#F2B705>LICENÇAS</color> " + Theme.Money(licenses) +
                    (ai > 0 ? "   <color=#D98E2B>IA</color> até " + Theme.Money(ai) + " se todos usarem" : "   sem plano de IA"),
                    Theme.Mono, 13, Theme.TextMuted)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -164), new Vector2(Half, 20));
        }

        static void Segment(RectTransform bar, ref float x, float share, Color color)
        {
            if (share <= 0) return;

            var s = Ui.Box("Segment", bar, color).rectTransform;
            s.Anchor(x, 0, x + share, 1);
            x += share;
        }

        /// <summary>Receita e custo de cada projeto em barras, com o prazo usado embaixo: o atraso também é custo.</summary>
        void Chart()
        {
            var h = Company.Data.history;
            Caption("ChartCaption", "ÚLTIMOS PROJETOS · RECEITA, CUSTO E PRAZO", 0, 206);
            if (h.Count == 0)
            {
                Ui.Label("Empty", content, "Nenhum projeto fechado ainda. Cada projeto entregue aparece aqui com receita, custo e dias usados do prazo.",
                    Theme.Body, 17, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true).rectTransform.Place(new Vector2(0, 1), new Vector2(0, -236), new Vector2(Half, 60));
                return;
            }

            int max = 1;
            foreach (var s in h) max = Mathf.Max(max, Mathf.Max(s.Net, s.cost));
            float group = Half / Company.HistorySize;
            var area = Ui.Rect("Chart", content);
            area.Place(new Vector2(0, 1), new Vector2(0, -232), new Vector2(Half, ChartH + 70));
            Ui.Box("Axis", area, Theme.Rule).rectTransform.HBand(true, 22 + ChartH, 2);
            int revenue = 0, cost = 0;
            for (int i = 0; i < h.Count; i++)
            {
                var s = h[i];
                revenue += s.Net;
                cost += s.cost;
                float x = i * group + 10;
                Bar(area, x, Mathf.Max(0, s.Net) / (float)max, Theme.Steel);
                Bar(area, x + 24, Mathf.Max(0, s.cost) / (float)max, s.fine > 0 ? Theme.Error : Theme.TextMuted);
                Ui.Label("Profit", area, Theme.MoneyShort(s.Profit), Theme.MonoBold, 12, s.Profit >= 0 ? Theme.Ok : Theme.Error, TextAnchor.MiddleCenter)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(x - 12, 0), new Vector2(72, 18));
                string late = s.deadline > 0 ? s.days + "/" + s.deadline + "d" : "";
                Ui.Label("Client", area, Short(s.client) + "\n" + late, Theme.Mono, 11, s.completed ? Theme.TextMuted : Theme.Error, TextAnchor.UpperCenter)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(x - 12, -(28 + ChartH)), new Vector2(72, 34));
            }
            Ui.Label("Legend", content, "<color=#4A7FA8>RECEITA</color>   CUSTO   <color=#E0533D>CUSTO COM MULTA</color>   dias usados/prazo embaixo",
                Theme.Mono, 12, Theme.TextMuted).rectTransform.Place(new Vector2(0, 1), new Vector2(0, -(306 + ChartH)), new Vector2(Half, 18));
            Ui.Label("Totals", content,
                    "NESTES PROJETOS  receita " + Theme.MoneyShort(revenue) + " · custo " + Theme.MoneyShort(cost) + " · lucro " + Theme.MoneyShort(revenue - cost) + "\n" +
                    "Juros de emergência pagos " + Theme.Money(Company.Data.interestPaid) + " · repasse a investidores " + Theme.Money(Company.Data.dividendsPaid),
                    Theme.MonoBold, 13, Theme.Text, TextAnchor.UpperLeft)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -(332 + ChartH)), new Vector2(Half, 40));
        }

        static void Bar(RectTransform area, float x, float share, Color color)
        {
            float height = Mathf.Max(2, share * ChartH);
            Ui.Box("Bar", area, color).rectTransform.Place(new Vector2(0, 1), new Vector2(x, -(22 + ChartH - height)), new Vector2(22, height));
        }

        static string Short(string client)
        {
            string s = (client ?? "").Split(' ')[0];
            return s.Length > 9 ? s.Substring(0, 9) : s;
        }

        // ---- Direita ---------------------------------------------------------------------------

        void Investors()
        {
            Caption("InvestorsCaption", "INVESTIDORES · VOCÊ TEM " + Company.Ownership + "% DA EMPRESA", RightX, 0);
            var s = Company.Settings;
            for (int i = 0; i < Gameplay.Investors.All.Length; i++)
            {
                var r = Gameplay.Investors.All[i];
                bool taken = Company.HasRound(r.Id), open = r.Tier <= Company.Tier;
                var row = Row("Round" + i, 26 + i * (RoundH + Gap), RoundH, taken);
                Ui.Label("Name", row, r.Name.ToUpperInvariant() + " · " + Theme.Money(Gameplay.Investors.CashOf(r, s)) + " por " + r.Percent + "%", Theme.MonoBold, 15,
                    open ? Theme.Text : Theme.TextMuted).rectTransform.Place(new Vector2(0, 1), new Vector2(16, -6), new Vector2(470, 20));
                Ui.Label("Detail", row, r.Investor + ". " + r.Detail, Theme.Body, 13, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(16, -25), new Vector2(480, 34));
                string label = taken ? "ACEITO" : open ? "ACEITAR" : Texts.Format("tier.locked", Tiers.Get(r.Tier).Short.ToUpperInvariant());
                string id = r.Id;
                var b = SmallButton("Invest" + i, row, label, !taken && open && Company.CanChangeTeam, () => Act(() => Company.TakeInvestment(id), Sfx.Coin), Ui.ButtonStyle.Primary);
                b.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 40));
            }
        }

        void Loans()
        {
            float y = 26 + Gameplay.Investors.All.Length * (RoundH + Gap) + 14;
            Caption("LoansCaption", "EMPRÉSTIMOS · LIMITE DISPONÍVEL " + Theme.Money(Company.CreditAvailable), RightX, y);
            var list = Company.LoanOffers;
            for (int i = 0; i < list.Count; i++)
            {
                var o = list[i];
                var row = Row("Offer" + i, y + 26 + i * (LoanH + Gap), LoanH, false);
                Ui.Label("Name", row, o.Name.ToUpperInvariant() + " · " + Theme.Money(o.Principal), Theme.MonoBold, 15, Theme.Text)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(16, -5), new Vector2(420, 20));
                Ui.Label("Terms", row, o.Installments + " parcelas de " + Theme.Money(o.Installment) + " · total " + Theme.Money(o.Total) + " (juros " + o.FeePercent + "%)",
                    Theme.Body, 13, Theme.TextMuted).rectTransform.Place(new Vector2(0, 1), new Vector2(16, -26), new Vector2(460, 20));
                bool can = !Company.HasActive && !Company.IsBankrupt && o.Total <= Company.CreditAvailable;
                string id = o.Id;
                var take = SmallButton("Take" + i, row, "CONTRATAR", can, () => Act(() => Company.TakeLoan(id), Sfx.Coin), Ui.ButtonStyle.Secondary);
                take.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 38));
            }
        }

        /// <summary>Empréstimos em aberto e a dívida de emergência, uma linha cada.</summary>
        void OpenItems()
        {
            var d = Company.Data;
            float y = 26 + Gameplay.Investors.All.Length * (RoundH + Gap) + 14 + 26 + Company.LoanOffers.Count * (LoanH + Gap) + 14;
            Caption("OpenCaption", "EM ABERTO", RightX, y);
            y += 26;
            int rows = 0;
            if (d.debt > 0)
            {
                var row = Row("Debt", y, OpenH, false);
                Ui.Label("Name", row, "EMERGÊNCIA · " + Theme.Money(d.debt) + " · juros " + Theme.Money(Company.DailyInterest) + "/dia", Theme.MonoBold, 14, Theme.Error)
                    .rectTransform.Place(new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(340, 20));
                var small = SmallButton("Repay1000", row, "PAGAR 1.000", Company.Cash > 0, () => Act(() => Company.Repay(1000) > 0));
                small.Rect.Place(new Vector2(1, 0.5f), new Vector2(-176, 0), new Vector2(150, 34));
                var all = SmallButton("RepayAll", row, "QUITAR", Company.Cash > 0, () => Act(() => Company.Repay(d.debt) > 0), Ui.ButtonStyle.Primary);
                all.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 34));
                y += OpenH + Gap;
                rows++;
            }
            for (int i = 0; i < d.loans.Count && rows < 2; i++, rows++)
            {
                var l = d.loans[i];
                var row = Row("Loan" + i, y, OpenH, false);
                Ui.Label("Name", row, l.name.ToUpperInvariant() + " · falta " + Theme.Money(l.Remaining) + " · " + l.paidInstallments + "/" + l.installments + " parcelas",
                    Theme.MonoBold, 14, Theme.Text).rectTransform.Place(new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(440, 20));
                int index = i;
                var pay = SmallButton("PayOff" + i, row, "QUITAR " + Theme.MoneyShort(l.Remaining), Company.Cash >= l.Remaining, () => Act(() => Company.PayOffLoan(index)));
                pay.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 34));
                y += OpenH + Gap;
            }
            if (rows == 0)
                Ui.Label("None", content, "Nada em aberto: sem empréstimos e sem dívida de emergência. Parcela que o caixa não cobre vira dívida de emergência, com juros por dia.",
                        Theme.Body, 15, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(RightX, -y), new Vector2(Half, 48));
        }

        RectTransform Row(string name, float y, float height, bool done)
        {
            var row = Ui.Box(name, content, done ? Theme.Floor : Theme.PanelRaised).rectTransform;
            row.Place(new Vector2(0, 1), new Vector2(RightX, -y), new Vector2(Half, height));
            if (done) Ui.Box("Mark", row, Theme.Ok).rectTransform.VBand(true, 0, 4);
            return row;
        }

        void Caption(string name, string text, float x, float y) =>
            Ui.Label(name, content, text, Theme.MonoBold, 13, Theme.Safety).rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(Half, 18));
    }
}
