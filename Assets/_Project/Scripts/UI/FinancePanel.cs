using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Finanças da empresa (ADR-0025, ADR-0050, ADR-0058, ADR-0059), a aba do banco no menu da empresa, em três partes:
    /// fluxo de caixa (caixa projeto a projeto, demonstrativo do último projeto, fôlego e despesa por dia; com a gestão
    /// financeira, a projeção e o orçamento das propostas), projetos (receita, custo e prazo) e banco e investidores.
    /// </summary>
    public class FinancePanel : OfficeModal
    {
        protected override string LockedDuringProject => "empréstimos e investidores só entre projetos. Caixa, dívidas e o fluxo de caixa você acompanha aqui.";

        const float Half = 668, RightX = 736, TabH = 44, RoundH = 60, LoanH = 50, OpenH = 44, Gap = 6, ChartH = 190;

        enum View
        {
            CashFlow,
            Projects,
            Bank
        }

        static readonly string[] ViewNames = { "FLUXO DE CAIXA", "PROJETOS", "BANCO E INVESTIDORES" };

        RectTransform content;
        Ui.UiButton[] viewButtons;
        View view = View.CashFlow;

        FinancePanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static FinancePanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new FinancePanel(c, onChanged);
            p.BuildHubFrame(root, "Bank", HubFinance);
            p.viewButtons = new Ui.UiButton[ViewNames.Length];
            for (int i = 0; i < ViewNames.Length; i++)
            {
                var v = (View)i;
                var b = Ui.Button("View" + i, p.Body, ViewNames[i], Ui.ButtonStyle.Ghost, () => p.ShowView(v), 15);
                b.Rect.Place(new Vector2(0, 1), new Vector2(i * 300, 0), new Vector2(288, TabH));
                p.viewButtons[i] = b;
            }
            p.content = Ui.Rect("Content", p.Body);
            p.content.Anchor(0, 0, 1, 1, 0, 0, 0, TabH + 16);
            return p;
        }

        void ShowView(View v)
        {
            view = v;
            Refresh();
        }

        protected override void Refresh()
        {
            Clear(content);
            for (int i = 0; i < viewButtons.Length; i++)
            {
                bool on = (int)view == i;
                viewButtons[i].Label.color = on ? Theme.Safety : Theme.TextMuted;
                viewButtons[i].Background.color = on ? Theme.PanelRaised : Theme.Panel;
            }
            switch (view)
            {
                case View.CashFlow:
                    CashChart();
                    Runway(390);
                    Expenses(500);
                    Statement();
                    Planning();
                    break;
                case View.Projects:
                    ProjectChart();
                    ProjectTable();
                    break;
                default:
                    Investors();
                    Loans();
                    OpenItems();
                    break;
            }
        }

        // ---- Fluxo de caixa ------------------------------------------------------------------

        /// <summary>
        /// Caixa no fim de cada projeto em barras (o primeiro é o caixa inicial). Com a gestão financeira, as próximas
        /// barras, em tom apagado, são a projeção.
        /// </summary>
        void CashChart()
        {
            var history = Company.Data.cashHistory;
            var projection = Company.HasCashPlanning ? CashPlanning.Projection(Company, 4) : new List<int>();
            Caption("CashCaption", Company.HasCashPlanning ? "CAIXA PROJETO A PROJETO · E A PROJEÇÃO DOS PRÓXIMOS 4" : "CAIXA PROJETO A PROJETO", 0, 0);

            var values = new List<int>(history);
            int real = values.Count;
            for (int i = 1; i < projection.Count; i++) values.Add(projection[i]);
            int max = 1, min = 0;
            foreach (int v in values)
            {
                max = Mathf.Max(max, v);
                min = Mathf.Min(min, v);
            }
            float span = max - min, zeroY = ChartH * max / span;
            var area = Ui.Rect("CashChart", content);
            area.Place(new Vector2(0, 1), new Vector2(0, -50), new Vector2(Half, ChartH + 40));
            Ui.Box("Zero", area, Theme.Rule).rectTransform.Place(new Vector2(0, 1), new Vector2(0, -zeroY), new Vector2(Half, 2));
            float slot = Half / Mathf.Max(8, values.Count);
            for (int i = 0; i < values.Count; i++)
            {
                int v = values[i];
                bool projected = i >= real;
                float h = Mathf.Max(2, Mathf.Abs(v) / span * ChartH);
                float top = v >= 0 ? zeroY - h : zeroY;
                var color = projected ? new Color(Theme.Safety.r, Theme.Safety.g, Theme.Safety.b, 0.35f) : v < 0 ? Theme.Error : Theme.Steel;
                Ui.Box("Cash" + i, area, color).rectTransform.Place(new Vector2(0, 1), new Vector2(i * slot + 6, -top), new Vector2(slot - 12, h));
                if (i == real - 1 || i == values.Count - 1 || i == 0)
                    Ui.Label("Value" + i, area, Theme.MoneyShort(v), Theme.MonoBold, 11, projected ? Theme.Safety : Theme.Text, TextAnchor.MiddleCenter)
                        .rectTransform.Place(new Vector2(0, 1), new Vector2(i * slot - 10, -(v >= 0 ? top - 16 : top + h + 2)), new Vector2(slot + 20, 14));
            }
            string legend = real <= 1
                ? "Cada projeto fechado vira uma barra: o caixa que sobrou no fim dele."
                : "Início " + Theme.MoneyShort(history[0]) + " → agora " + Theme.MoneyShort(history[real - 1]) + " em " + (real - 1) + " projeto(s).";
            Ui.Label("CashLegend", content, legend, Theme.Body, 15, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -(ChartH + 96)), new Vector2(Half, 40));
        }

        void Runway(float y)
        {
            int days = Company.RunwayDays;
            Caption("RunwayCaption", "FÔLEGO DE CAIXA", 0, y);
            Ui.Label("RunwayDays", content, days >= 999 ? "-" : days + " dias", Theme.Display, 36, OverviewPanel.RunwayColor(days))
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -(y + 20)), new Vector2(180, 44));
            Ui.Label("RunwayText", content, "de folha com o caixa de hoje: " + Theme.Money(Company.Cash) + " ÷ " + Theme.Money(Company.Payroll) + " por dia de projeto.",
                Theme.Body, 15, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true).rectTransform.Place(new Vector2(0, 1), new Vector2(180, -(y + 20)), new Vector2(Half - 180, 44));
            var track = Ui.Box("RunwayTrack", content, Theme.Rule).rectTransform;
            track.Place(new Vector2(0, 1), new Vector2(0, -(y + 70)), new Vector2(Half, 10));
            Ui.Box("Fill", track, OverviewPanel.RunwayColor(days)).rectTransform.Anchor(0, 0, Mathf.Clamp(days / 60f, 0.02f, 1f), 1);
        }

        void Expenses(float y)
        {
            int salaries = Company.SalariesPerDay, licenses = Company.LicenseCostPerDay, ai = Company.AiCostPerDayMax;
            int total = Mathf.Max(1, salaries + licenses + ai);
            Caption("CostCaption", "DESPESA POR DIA DE PROJETO", 0, y);
            var bar = Ui.Rect("CostBar", content);
            bar.Place(new Vector2(0, 1), new Vector2(0, -(y + 24)), new Vector2(Half, 20));
            float x = 0;
            Segment(bar, ref x, salaries / (float)total, Theme.Steel);
            Segment(bar, ref x, licenses / (float)total, Theme.Safety);
            Segment(bar, ref x, ai / (float)total, Theme.Partial);
            Ui.Label("CostLegend", content,
                    "<color=#4A7FA8>SALÁRIOS</color> " + Theme.Money(salaries) + "   <color=#F2B705>LICENÇAS</color> " + Theme.Money(licenses) +
                    (ai > 0 ? "   <color=#D98E2B>IA</color> até " + Theme.Money(ai) + " se todos usarem" : "   sem plano de IA"),
                    Theme.Mono, 13, Theme.TextMuted)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -(y + 50)), new Vector2(Half, 20));
            Ui.Label("CostNote", content, "Despesas só correm em dia de projeto: entre projetos, o escritório não gasta.", Theme.Body, 14, Theme.TextMuted)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -(y + 76)), new Vector2(Half, 20));
        }

        static void Segment(RectTransform bar, ref float x, float share, Color color)
        {
            if (share <= 0) return;

            Ui.Box("Segment", bar, color).rectTransform.Anchor(x, 0, x + share, 1);
            x += share;
        }

        /// <summary>Demonstrativo do último projeto: do valor do contrato até o que mudou no caixa.</summary>
        void Statement()
        {
            Caption("StatementCaption", "DEMONSTRATIVO DO ÚLTIMO PROJETO", RightX, 0);
            var s = Company.Last;
            if (s == null)
            {
                Note("Nenhum projeto fechado ainda. Aqui aparece, linha a linha, do valor do contrato até o que sobrou no caixa.", RightX, 26, 60);
                return;
            }

            var rows = new List<(string, int, bool)>
            {
                ("Valor do contrato (" + s.client + ")", s.completed ? s.value : s.earned, false),
                ("Multa por não concluir", -s.fine, false),
                ("Custo do projeto: salários, licenças, IA e imprevistos", -s.cost, false),
                ("Lucro do projeto", s.Profit, true),
                ("Parte dos investidores", -s.investors, false),
                ("Parcelas de empréstimo", -s.loanPaid, false),
                ("Abatimento da dívida de emergência", -s.repaid, false)
            };
            var hist = Company.Data.cashHistory;
            if (hist.Count >= 2) rows.Add(("Variação do caixa", hist[hist.Count - 1] - hist[hist.Count - 2], true));
            float y = 30;
            foreach (var (label, value, total) in rows)
            {
                if (value == 0 && !total) continue;
                if (total) Ui.Box("Rule", content, Theme.Rule).rectTransform.Place(new Vector2(0, 1), new Vector2(RightX, -(y - 3)), new Vector2(Half, 1));
                Ui.Label("Item", content, label, total ? Theme.MonoBold : Theme.Body, 15, total ? Theme.Text : Theme.TextMuted)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(RightX, -y), new Vector2(Half - 150, 24));
                Ui.Label("Value", content, (value > 0 ? "+" : "") + Theme.Money(value), Theme.MonoBold, 15, value < 0 ? Theme.Error : total ? Theme.Ok : Theme.Text, TextAnchor.MiddleRight)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(RightX + Half - 150, -y), new Vector2(150, 24));
                y += 28;
            }
            if (s.interest > 0) Note("Juros de emergência pagos durante o projeto (já no custo): " + Theme.Money(s.interest) + ".", RightX, y + 4, 24);
        }

        /// <summary>Projeção e orçamento (ADR-0059): só com a gestão financeira (ERP); sem ela, o convite para assinar.</summary>
        void Planning()
        {
            const float y = 320;
            Caption("PlanningCaption", "PROJEÇÃO E ORÇAMENTO", RightX, y);
            if (!Company.HasCashPlanning)
            {
                var erp = Tools.Find(Tools.Erp);
                var box = Ui.Box("Locked", content, Theme.PanelRaised).rectTransform;
                box.Place(new Vector2(0, 1), new Vector2(RightX, -(y + 26)), new Vector2(Half, 150));
                Ui.Box("Mark", box, Theme.Safety).rectTransform.VBand(true, 0, 6);
                Ui.Label("Text", box,
                        "Com a licença " + erp.Name + ", esta área mostra para onde o caixa vai nos próximos projetos e o orçamento de cada proposta do mural: " +
                        "quanto a folha custa no prazo e quanto sobra. Ela fica em Melhorias, na aba Infraestrutura. " + (Company.IsLicenseUnlocked(Tools.Erp) ? "Já liberada no seu porte." : "Libera na " + Tiers.Get(erp.Tier).Name + "."),
                        Theme.Body, 16, Theme.Text, TextAnchor.UpperLeft, wrap: true)
                    .rectTransform.Anchor(0, 0, 1, 1, 22, 14, 22, 14);
                return;
            }

            var d = Company.Data;
            var p = CashPlanning.Projection(Company, 4);
            int loansEnd = CashPlanning.LoansEndAfter(d);
            Note("Se os próximos projetos renderem como a média dos últimos (lucro de " + Theme.Money(CashPlanning.AverageProfit(d)) + " cada, já sem investidores), " +
                 "o caixa chega a " + Theme.Money(p[p.Count - 1]) + " em 4 projetos" + (loansEnd > 0 ? "; os empréstimos acabam em " + loansEnd + " projeto(s)." : "."),
                RightX, y + 26, 66);
            float row = y + 100;
            Ui.Label("BudgetHead", content, "PROPOSTA          PRAZO   FOLHA NO PRAZO   SOBRA", Theme.MonoBold, 12, Theme.TextMuted)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(RightX, -row), new Vector2(Half, 18));
            foreach (var o in Company.Offers)
            {
                row += 30;
                var b = CashPlanning.BudgetOf(Company, o);
                string name = o.client.Length > 16 ? o.client.Substring(0, 16) : o.client;
                Ui.Label("Budget", content, name.PadRight(18) + (b.Days + "d").PadRight(8) + Theme.MoneyShort(b.Cost).PadRight(17) + Theme.MoneyShort(b.Margin),
                        Theme.Mono, 14, b.Margin >= 0 ? Theme.Text : Theme.Error)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(RightX, -row), new Vector2(Half, 22));
            }
            Note("A folha conta salários e licenças; a IA e os imprevistos do quadro ficam de fora. O valor paga a folha por até tantos dias: " +
                 string.Join(", ", Company.Offers.ConvertAll(o => CashPlanning.BudgetOf(Company, o).BreakEvenDays + "d")) + ".", RightX, row + 34, 44);
        }

        // ---- Projetos ------------------------------------------------------------------------

        void ProjectChart()
        {
            var h = Company.Data.history;
            Caption("ChartCaption", "RECEITA E CUSTO DE CADA PROJETO", 0, 0);
            if (h.Count == 0)
            {
                Note("Nenhum projeto fechado ainda. Cada projeto aparece aqui com receita, custo e dias usados do prazo.", 0, 26, 60);
                return;
            }

            int max = 1;
            foreach (var s in h) max = Mathf.Max(max, Mathf.Max(s.Net, s.cost));
            float group = Half / Company.HistorySize;
            var area = Ui.Rect("Chart", content);
            area.Place(new Vector2(0, 1), new Vector2(0, -26), new Vector2(Half, ChartH + 70));
            Ui.Box("Axis", area, Theme.Rule).rectTransform.HBand(true, 22 + ChartH, 2);
            for (int i = 0; i < h.Count; i++)
            {
                var s = h[i];
                float x = i * group + 10;
                Bar(area, x, Mathf.Max(0, s.Net) / (float)max, Theme.Steel);
                Bar(area, x + 24, Mathf.Max(0, s.cost) / (float)max, s.fine > 0 ? Theme.Error : Theme.TextMuted);
                Ui.Label("Profit", area, Theme.MoneyShort(s.Profit), Theme.MonoBold, 12, s.Profit >= 0 ? Theme.Ok : Theme.Error, TextAnchor.MiddleCenter)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(x - 12, 0), new Vector2(72, 18));
                Ui.Label("Client", area, Short(s.client) + "\n" + (s.deadline > 0 ? s.days + "/" + s.deadline + "d" : ""), Theme.Mono, 11,
                    s.completed ? Theme.TextMuted : Theme.Error, TextAnchor.UpperCenter).rectTransform.Place(new Vector2(0, 1), new Vector2(x - 12, -(28 + ChartH)), new Vector2(72, 34));
            }
            Ui.Label("Legend", content, "<color=#4A7FA8>RECEITA</color>   CUSTO   <color=#E0533D>CUSTO COM MULTA</color>   dias usados/prazo embaixo",
                Theme.Mono, 12, Theme.TextMuted).rectTransform.Place(new Vector2(0, 1), new Vector2(0, -(100 + ChartH)), new Vector2(Half, 18));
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

        void ProjectTable()
        {
            var h = Company.Data.history;
            Caption("TableCaption", "HISTÓRICO", RightX, 0);
            Cell("CLIENTE", 0, 26, 240, Theme.TextMuted, true);
            Cell("PRAZO", 250, 26, 90, Theme.TextMuted, true);
            Cell("RECEITA", 350, 26, 100, Theme.TextMuted, true);
            Cell("CUSTO", 460, 26, 100, Theme.TextMuted, true);
            Cell("LUCRO", 570, 26, 100, Theme.TextMuted, true);
            int revenue = 0, cost = 0;
            for (int i = h.Count - 1, row = 0; i >= 0; i--, row++)
            {
                var s = h[i];
                float y = 56 + row * 30;
                revenue += s.Net;
                cost += s.cost;
                Cell(s.client, 0, y, 240, s.completed ? Theme.Text : Theme.Error, false);
                Cell(s.deadline > 0 ? s.days + "/" + s.deadline + "d" : "-", 250, y, 90, s.deadline > 0 && s.days > s.deadline ? Theme.Error : Theme.Text, false);
                Cell(Theme.MoneyShort(s.Net), 350, y, 100, Theme.Text, false);
                Cell(Theme.MoneyShort(s.cost), 460, y, 100, Theme.Text, false);
                Cell(Theme.MoneyShort(s.Profit), 570, y, 100, s.Profit >= 0 ? Theme.Ok : Theme.Error, false);
            }
            if (h.Count > 0)
                Note("NESTES PROJETOS  receita " + Theme.MoneyShort(revenue) + " · custo " + Theme.MoneyShort(cost) + " · lucro " + Theme.MoneyShort(revenue - cost) + "\n" +
                     "Juros de emergência pagos " + Theme.Money(Company.Data.interestPaid) + " · repasse a investidores " + Theme.Money(Company.Data.dividendsPaid),
                    RightX, 66 + h.Count * 30, 44);
        }

        void Cell(string text, float x, float y, float w, Color color, bool head) =>
            Ui.Label("Cell", content, text, head ? Theme.MonoBold : Theme.Mono, head ? 12 : 14, color)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(RightX + x, -y), new Vector2(w, 24));

        // ---- Banco e investidores ------------------------------------------------------------

        void Investors()
        {
            Caption("InvestorsCaption", "INVESTIDORES · VOCÊ TEM " + Company.Ownership + "% DA EMPRESA", 0, 0);
            var s = Company.Settings;
            for (int i = 0; i < Gameplay.Investors.All.Length; i++)
            {
                var r = Gameplay.Investors.All[i];
                bool taken = Company.HasRound(r.Id), open = r.Tier <= Company.Tier;
                var row = Row("Round" + i, 0, 26 + i * (RoundH + Gap), RoundH, taken);
                Ui.Label("Name", row, r.Name.ToUpperInvariant() + " · " + Theme.Money(Gameplay.Investors.CashOf(r, s)) + " por " + r.Percent + "%", Theme.MonoBold, 15,
                    open ? Theme.Text : Theme.TextMuted).rectTransform.Place(new Vector2(0, 1), new Vector2(16, -6), new Vector2(470, 20));
                Ui.Label("Detail", row, r.Investor + ". " + r.Detail, Theme.Body, 13, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(16, -25), new Vector2(480, 34));
                string label = taken ? "ACEITO" : Company.HasActive ? BetweenProjects : open ? "ACEITAR" : Texts.Format("tier.locked", Tiers.Get(r.Tier).Short.ToUpperInvariant());
                string id = r.Id;
                var b = SmallButton("Invest" + i, row, label, !taken && open && Company.CanChangeTeam, () => Act(() => Company.TakeInvestment(id), Sfx.Coin), Ui.ButtonStyle.Primary);
                b.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 40));
            }
            Note("Investimento não é empréstimo: não tem parcela nem juros, mas os investidores levam a parte deles do lucro de cada projeto, para sempre. " +
                 "Já repassado: " + Theme.Money(Company.Data.dividendsPaid) + ".", 0, 26 + Gameplay.Investors.All.Length * (RoundH + Gap) + 8, 48);
        }

        void Loans()
        {
            Caption("LoansCaption", "EMPRÉSTIMOS · LIMITE DISPONÍVEL " + Theme.Money(Company.CreditAvailable), RightX, 0);
            var list = Company.LoanOffers;
            for (int i = 0; i < list.Count; i++)
            {
                var o = list[i];
                var row = Row("Offer" + i, RightX, 26 + i * (LoanH + Gap), LoanH, false);
                Ui.Label("Name", row, o.Name.ToUpperInvariant() + " · " + Theme.Money(o.Principal), Theme.MonoBold, 15, Theme.Text)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(16, -5), new Vector2(420, 20));
                Ui.Label("Terms", row, o.Installments + " parcelas de " + Theme.Money(o.Installment) + " · total " + Theme.Money(o.Total) + " (juros " + o.FeePercent + "%)",
                    Theme.Body, 13, Theme.TextMuted).rectTransform.Place(new Vector2(0, 1), new Vector2(16, -26), new Vector2(460, 20));
                bool can = !Company.HasActive && !Company.IsBankrupt && o.Total <= Company.CreditAvailable;
                string id = o.Id;
                var take = SmallButton("Take" + i, row, LockedOr("CONTRATAR"), can, () => Act(() => Company.TakeLoan(id), Sfx.Coin), Ui.ButtonStyle.Secondary);
                take.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 38));
            }
        }

        /// <summary>Empréstimos em aberto e a dívida de emergência, uma linha cada.</summary>
        void OpenItems()
        {
            var d = Company.Data;
            float y = 26 + Company.LoanOffers.Count * (LoanH + Gap) + 20;
            Caption("OpenCaption", "EM ABERTO", RightX, y);
            y += 26;
            int rows = 0;
            if (d.debt > 0)
            {
                var row = Row("Debt", RightX, y, OpenH, false);
                Ui.Label("Name", row, "EMERGÊNCIA · " + Theme.Money(d.debt) + " · juros " + Theme.Money(Company.DailyInterest) + "/dia", Theme.MonoBold, 14, Theme.Error)
                    .rectTransform.Place(new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(340, 20));
                var small = SmallButton("Repay1000", row, "PAGAR 1.000", Company.Cash > 0, () => Act(() => Company.Repay(1000) > 0));
                small.Rect.Place(new Vector2(1, 0.5f), new Vector2(-176, 0), new Vector2(150, 34));
                var all = SmallButton("RepayAll", row, "QUITAR", Company.Cash > 0, () => Act(() => Company.Repay(d.debt) > 0), Ui.ButtonStyle.Primary);
                all.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 34));
                y += OpenH + Gap;
                rows++;
            }
            for (int i = 0; i < d.loans.Count && rows < 5; i++, rows++)
            {
                var l = d.loans[i];
                var row = Row("Loan" + i, RightX, y, OpenH, false);
                Ui.Label("Name", row, l.name.ToUpperInvariant() + " · falta " + Theme.Money(l.Remaining) + " · " + l.paidInstallments + "/" + l.installments + " parcelas",
                    Theme.MonoBold, 14, Theme.Text).rectTransform.Place(new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(440, 20));
                int index = i;
                var pay = SmallButton("PayOff" + i, row, "QUITAR " + Theme.MoneyShort(l.Remaining), Company.Cash >= l.Remaining, () => Act(() => Company.PayOffLoan(index)));
                pay.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 34));
                y += OpenH + Gap;
            }
            if (rows == 0) Note("Nada em aberto: sem empréstimos e sem dívida de emergência.", RightX, y, 24);
            Note("A parcela sai do caixa no fim de cada projeto; se faltar caixa, o banco cobre com dívida de emergência, que cobra juros por dia. " +
                 "Metade do lucro de cada projeto abate a dívida de emergência sozinha.", RightX, y + (rows == 0 ? 34 : 8), 66);
        }

        // ---- Peças -------------------------------------------------------------------------------

        RectTransform Row(string name, float x, float y, float height, bool done)
        {
            var row = Ui.Box(name, content, done ? Theme.Floor : Theme.PanelRaised).rectTransform;
            row.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(Half, height));
            if (done) Ui.Box("Mark", row, Theme.Ok).rectTransform.VBand(true, 0, 4);
            return row;
        }

        void Caption(string name, string text, float x, float y) =>
            Ui.Label(name, content, text, Theme.MonoBold, 13, Theme.Safety).rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(Half, 18));

        void Note(string text, float x, float y, float height) =>
            Ui.Label("Note", content, text, Theme.Body, 15, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(Half, height));
    }
}
