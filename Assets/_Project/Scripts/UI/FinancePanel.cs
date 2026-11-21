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
        protected override string LockedDuringProject => GameText.Get("escritorio.finance_panel.emprestimos_e_investidores_so_entre");

        const float Half = 668, RightX = 736, TabH = 44, RoundH = 60, LoanH = 50, OpenH = 44, Gap = 6, ChartH = 190;

        enum View
        {
            CashFlow,
            Projects,
            Bank
        }

        static readonly string[] ViewNames = { GameText.Get("escritorio.finance_panel.fluxo_de_caixa"), GameText.Get("escritorio.finance_panel.projetos"), GameText.Get("escritorio.finance_panel.banco_e_investidores") };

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
                    var active = Company.Active?.Progressive == true ? Company.ResumeProject() : null;
                    CashChart();
                    Runway(390, active?.Budget ?? Company.Cash);
                    Expenses(500);
                    if (active == null) Statement();
                    else ActiveContractStatement(active);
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
            Caption("CashCaption", Company.HasCashPlanning ? GameText.Get("escritorio.finance_panel.caixa_projeto_a_projeto_e") : GameText.Get("escritorio.finance_panel.caixa_projeto_a_projeto"), 0, 0);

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
                ? GameText.Get("escritorio.finance_panel.cada_projeto_fechado_vira_uma")
                : GameText.Plural("escritorio.finance_panel.history_line", real - 1, Theme.MoneyShort(history[0]), Theme.MoneyShort(history[real - 1]));
            Ui.Label("CashLegend", content, legend, Theme.Body, 15, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -(ChartH + 96)), new Vector2(Half, 40));
        }

        void Runway(float y, int cash)
        {
            int weekly = Company.WeeklyOperatingCost;
            int days = weekly > 0 ? Mathf.Max(0, cash) / weekly : 999;
            Caption("RunwayCaption", GameText.Get("escritorio.finance_panel.folego_de_caixa"), 0, y);
            Ui.Label("RunwayDays", content, days >= 999 ? "-" : days + (" " + GameText.Get("escritorio.finance_panel.dias")), Theme.Display, 36, OverviewPanel.RunwayColor(days))
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -(y + 20)), new Vector2(180, 44));
            Ui.Label("RunwayText", content, (GameText.Get("escritorio.finance_panel.de_folha_com_o_caixa") + " ") + Theme.Money(cash) + " ÷ " + Theme.Money(weekly) + (" " + GameText.Get("escritorio.finance_panel.por_dia_de_projeto")),
                Theme.Body, 15, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true).rectTransform.Place(new Vector2(0, 1), new Vector2(180, -(y + 20)), new Vector2(Half - 180, 44));
            var track = Ui.Box("RunwayTrack", content, Theme.Rule).rectTransform;
            track.Place(new Vector2(0, 1), new Vector2(0, -(y + 70)), new Vector2(Half, 10));
            Ui.Box("Fill", track, OverviewPanel.RunwayColor(days)).rectTransform.Anchor(0, 0, Mathf.Clamp(days / 12f, 0.02f, 1f), 1);
        }

        void Expenses(float y)
        {
            // Sem assinatura (ADR-0073): a despesa por dia é só a folha; melhorias e IA saem do caixa na compra.
            Caption("CostCaption", GameText.Get("escritorio.finance_panel.despesa_por_dia_de_projeto"), 0, y);
            var bar = Ui.Rect("CostBar", content);
            bar.Place(new Vector2(0, 1), new Vector2(0, -(y + 24)), new Vector2(Half, 20));
            float x = 0;
            Segment(bar, ref x, 1f, Theme.Steel);
            Ui.Label("CostLegend", content, (GameText.Get("escritorio.finance_panel.color_4a7fa8_salarios_color") + " ") + Theme.Money(Company.Payroll) + " · " + GameText.Format("escritorio.week.licenses", Theme.Money(Company.WeeklyOperatingCost - Company.Payroll)),
                    Theme.Mono, 13, Theme.TextMuted)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -(y + 50)), new Vector2(Half, 20));
            Ui.Label("CostNote", content, GameText.Get("escritorio.finance_panel.despesas_so_correm_em_dia"), Theme.Body, 14, Theme.TextMuted)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -(y + 76)), new Vector2(Half, 20));
        }

        static void Segment(RectTransform bar, ref float x, float share, Color color)
        {
            if (share <= 0) return;

            Ui.Box("Segment", bar, color).rectTransform.Anchor(x, 0, x + share, 1);
            x += share;
        }

        /// <summary>Demonstrativo do último projeto: do valor do contrato até o que mudou no caixa.</summary>
        void ActiveContractStatement(GameState state)
        {
            Caption("ActiveStatement", GameText.Get("escritorio.week.contract_cash"), RightX, 0);
            Note(GameText.Format("escritorio.week.cash_open", Theme.Money(state.Budget), Theme.Money(Company.Active.Deposit)), RightX, 28, 42);
            if (state.HasMilestones)
            {
                var m = state.Milestones[0];
                string line = m.Closed
                    ? GameText.Format(state.Def.sequentialDelivery ? "escritorio.phase.received" : "escritorio.week.milestone_received", m.Def.name, m.ClosedDay, Theme.Money(m.Paid))
                    : GameText.Format(state.Def.sequentialDelivery ? "escritorio.phase.due" : "escritorio.week.milestone_due", m.Def.name, Theme.Money(MilestoneRules.PaidOf(m.Def, false)));
                Note(line, RightX, 74, 48);
            }
        }

        void Statement()
        {
            Caption("StatementCaption", GameText.Get("escritorio.finance_panel.demonstrativo_do_ultimo_projeto"), RightX, 0);
            var s = Company.Last;
            if (s == null)
            {
                Note(GameText.Get("escritorio.finance_panel.nenhum_projeto_fechado_ainda_aqui"), RightX, 26, 60);
                return;
            }

            var rows = new List<(string, int, bool)>
            {
                (GameText.Get("escritorio.finance_panel.valor_do_contrato") + s.client + ")", s.completed && s.milestonePaid == 0 ? s.value : s.earned, false),
                // Marcos (ADR-0076): parte do valor já entrou no caixa durante o projeto.
                (s.milestonePaidWeek > 0 ? GameText.Format(s.phased ? "escritorio.phase.history" : "escritorio.week.milestone_history", s.milestonePaidWeek, s.milestoneName)
                    : "  " + GameText.Get("escritorio.finance_panel.dos_quais_recebidos_nos_marcos"), s.milestonePaid, false),
                (GameText.Get("resultado.project.bonus"), s.performanceBonus, false),
                (GameText.Get("escritorio.finance_panel.multa_por_nao_concluir"), -s.fine, false),
                (GameText.Get("escritorio.finance_panel.custo_do_projeto_salarios_e"), -s.cost, false),
                (GameText.Get("escritorio.finance_panel.lucro_do_projeto"), s.Profit, true),
                (GameText.Get("escritorio.finance_panel.parte_dos_investidores"), -s.investors, false),
                (GameText.Get("escritorio.finance_panel.parcelas_de_emprestimo"), -s.loanPaid, false),
                (GameText.Get("escritorio.finance_panel.abatimento_da_divida_de_emergencia"), -s.repaid, false)
            };
            var hist = Company.Data.cashHistory;
            if (hist.Count >= 2) rows.Add((GameText.Get("escritorio.finance_panel.variacao_do_caixa"), hist[hist.Count - 1] - hist[hist.Count - 2], true));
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
            if (s.interest > 0) Note((GameText.Get("escritorio.finance_panel.juros_de_emergencia_pagos_durante") + " ") + Theme.Money(s.interest) + ".", RightX, y + 4, 24);
        }

        /// <summary>Projeção e orçamento (ADR-0059): só com a gestão financeira (ERP); sem ela, o convite para assinar.</summary>
        void Planning()
        {
            const float y = 320;
            Caption("PlanningCaption", GameText.Get("escritorio.finance_panel.projecao_e_orcamento"), RightX, y);
            if (!Company.HasCashPlanning)
            {
                var erp = Tools.Find(Tools.Erp);
                var box = Ui.Box("Locked", content, Theme.PanelRaised).rectTransform;
                box.Place(new Vector2(0, 1), new Vector2(RightX, -(y + 26)), new Vector2(Half, 150));
                Ui.Box("Mark", box, Theme.Safety).rectTransform.VBand(true, 0, 6);
                Ui.Label("Text", box,
                        (GameText.Get("escritorio.finance_panel.com_a_melhoria") + " ") + erp.Name + (GameText.Get("escritorio.finance_panel.esta_area_mostra_para_onde") + " ") +
                        (GameText.Get("escritorio.finance_panel.quanto_a_folha_custa_no") + " ") + (Company.IsUpgradeUnlocked(Tools.Erp) ? GameText.Get("escritorio.finance_panel.ja_liberada_no_seu_porte") : (GameText.Get("escritorio.finance_panel.libera_na") + " ") + Tiers.Get(erp.Tier).Name + "."),
                        Theme.Body, 16, Theme.Text, TextAnchor.UpperLeft, wrap: true)
                    .rectTransform.Anchor(0, 0, 1, 1, 22, 14, 22, 14);
                return;
            }

            var d = Company.Data;
            var p = CashPlanning.Projection(Company, 4);
            int loansEnd = CashPlanning.LoansEndAfter(d);
            Note((GameText.Get("escritorio.finance_panel.se_os_proximos_projetos_renderem") + " ") + Theme.Money(CashPlanning.AverageProfit(d)) + (" " + GameText.Get("escritorio.finance_panel.cada_ja_sem_investidores") + " ") +
                 (GameText.Get("escritorio.finance_panel.o_caixa_chega_a") + " ") + Theme.Money(p[p.Count - 1]) + (" " + GameText.Get("escritorio.finance_panel.em_4_projetos")) + (loansEnd > 0 ? GameText.Plural("escritorio.finance_panel.loans_end", loansEnd) : "."),
                RightX, y + 26, 66);
            float row = y + 100;
            Ui.Label("BudgetHead", content, GameText.Get("escritorio.finance_panel.proposta_prazo_folha_no_prazo"), Theme.MonoBold, 12, Theme.TextMuted)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(RightX, -row), new Vector2(Half, 18));
            foreach (var o in Company.Offers)
            {
                row += 30;
                var b = CashPlanning.BudgetOf(Company, o);
                string name = o.client.Length > 16 ? o.client.Substring(0, 16) : o.client;
                Ui.Label("Budget", content, name.PadRight(18) + (b.Days + GameText.Get("escritorio.week.short")).PadRight(8) + Theme.MoneyShort(b.Cost).PadRight(17) + Theme.MoneyShort(b.Margin),
                        Theme.Mono, 14, b.Margin >= 0 ? Theme.Text : Theme.Error)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(RightX, -row), new Vector2(Half, 22));
            }
            Note((GameText.Get("escritorio.finance_panel.a_folha_conta_salarios_e") + " ") +
                 string.Join(", ", Company.Offers.ConvertAll(o => CashPlanning.BudgetOf(Company, o).BreakEvenDays + GameText.Get("escritorio.week.short"))) + ".", RightX, row + 34, 44);
        }

        // ---- Projetos ------------------------------------------------------------------------

        void ProjectChart()
        {
            var h = Company.Data.history;
            Caption("ChartCaption", GameText.Get("escritorio.finance_panel.receita_e_custo_de_cada"), 0, 0);
            if (h.Count == 0)
            {
                Note(GameText.Get("escritorio.finance_panel.nenhum_projeto_fechado_ainda_cada"), 0, 26, 60);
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
                Ui.Label("Client", area, Short(s.client) + "\n" + (s.deadline > 0 ? s.days + "/" + s.deadline + GameText.Get("escritorio.week.short") : ""), Theme.Mono, 11,
                    s.completed ? Theme.TextMuted : Theme.Error, TextAnchor.UpperCenter).rectTransform.Place(new Vector2(0, 1), new Vector2(x - 12, -(28 + ChartH)), new Vector2(72, 34));
            }
            Ui.Label("Legend", content, GameText.Get("escritorio.finance_panel.color_4a7fa8_receita_color_custo"),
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
            Caption("TableCaption", GameText.Get("escritorio.finance_panel.historico"), RightX, 0);
            Cell(GameText.Get("escritorio.finance_panel.cliente"), 0, 26, 240, Theme.TextMuted, true);
            Cell(GameText.Get("escritorio.finance_panel.prazo"), 250, 26, 90, Theme.TextMuted, true);
            Cell(GameText.Get("escritorio.finance_panel.receita"), 350, 26, 100, Theme.TextMuted, true);
            Cell(GameText.Get("escritorio.finance_panel.custo"), 460, 26, 100, Theme.TextMuted, true);
            Cell(GameText.Get("escritorio.finance_panel.lucro"), 570, 26, 100, Theme.TextMuted, true);
            int revenue = 0, cost = 0;
            for (int i = h.Count - 1, row = 0; i >= 0; i--, row++)
            {
                var s = h[i];
                float y = 56 + row * 30;
                revenue += s.Net;
                cost += s.cost;
                Cell(s.client, 0, y, 240, s.completed ? Theme.Text : Theme.Error, false);
                Cell(s.deadline > 0 ? s.days + "/" + s.deadline + GameText.Get("escritorio.week.short") : "-", 250, y, 90, s.deadline > 0 && s.days > s.deadline ? Theme.Error : Theme.Text, false);
                Cell(Theme.MoneyShort(s.Net), 350, y, 100, Theme.Text, false);
                Cell(Theme.MoneyShort(s.cost), 460, y, 100, Theme.Text, false);
                Cell(Theme.MoneyShort(s.Profit), 570, y, 100, s.Profit >= 0 ? Theme.Ok : Theme.Error, false);
            }
            if (h.Count > 0)
                Note((GameText.Get("escritorio.finance_panel.nestes_projetos_receita") + " ") + Theme.MoneyShort(revenue) + (" " + GameText.Get("escritorio.finance_panel.custo_2") + " ") + Theme.MoneyShort(cost) + (" " + GameText.Get("escritorio.finance_panel.lucro_2") + " ") + Theme.MoneyShort(revenue - cost) + "\n" +
                     (GameText.Get("escritorio.finance_panel.juros_de_emergencia_pagos") + " ") + Theme.Money(Company.Data.interestPaid) + (" " + GameText.Get("escritorio.finance_panel.repasse_a_investidores") + " ") + Theme.Money(Company.Data.dividendsPaid),
                    RightX, 66 + h.Count * 30, 44);
        }

        void Cell(string text, float x, float y, float w, Color color, bool head) =>
            Ui.Label("Cell", content, text, head ? Theme.MonoBold : Theme.Mono, head ? 12 : 14, color)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(RightX + x, -y), new Vector2(w, 24));

        // ---- Banco e investidores ------------------------------------------------------------

        void Investors()
        {
            Caption("InvestorsCaption", (GameText.Get("escritorio.finance_panel.investidores_voce_tem") + " ") + Company.Ownership + GameText.Get("escritorio.finance_panel.da_empresa"), 0, 0);
            var s = Company.Settings;
            for (int i = 0; i < Gameplay.Investors.All.Length; i++)
            {
                var r = Gameplay.Investors.All[i];
                bool taken = Company.HasRound(r.Id), open = r.Tier <= Company.Tier;
                var row = Row("Round" + i, 0, 26 + i * (RoundH + Gap), RoundH, taken);
                Ui.Label("Name", row, r.Name.ToUpperInvariant() + " · " + Theme.Money(Gameplay.Investors.CashOf(r, s)) + (" " + GameText.Get("escritorio.finance_panel.por") + " ") + r.Percent + "%", Theme.MonoBold, 15,
                    open ? Theme.Text : Theme.TextMuted).rectTransform.Place(new Vector2(0, 1), new Vector2(16, -6), new Vector2(470, 20));
                Ui.Label("Detail", row, r.Investor + ". " + r.Detail, Theme.Body, 13, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(16, -25), new Vector2(480, 34));
                string label = taken ? GameText.Get("escritorio.finance_panel.aceito") : Company.HasActive ? BetweenProjects : open ? GameText.Get("escritorio.finance_panel.aceitar") : GameText.Format("tier.locked", Tiers.Get(r.Tier).Short.ToUpperInvariant());
                string id = r.Id;
                var b = SmallButton("Invest" + i, row, label, !taken && open && Company.CanChangeTeam, () => Act(() => Company.TakeInvestment(id), Sfx.Coin), Ui.ButtonStyle.Primary);
                b.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 40));
            }
            Note((GameText.Get("escritorio.finance_panel.investimento_nao_e_emprestimo_nao") + " ") +
                 (GameText.Get("escritorio.finance_panel.ja_repassado") + " ") + Theme.Money(Company.Data.dividendsPaid) + ".", 0, 26 + Gameplay.Investors.All.Length * (RoundH + Gap) + 8, 48);
        }

        void Loans()
        {
            Caption("LoansCaption", (GameText.Get("escritorio.finance_panel.emprestimos_limite_disponivel") + " ") + Theme.Money(Company.CreditAvailable), RightX, 0);
            var list = Company.LoanOffers;
            for (int i = 0; i < list.Count; i++)
            {
                var o = list[i];
                var row = Row("Offer" + i, RightX, 26 + i * (LoanH + Gap), LoanH, false);
                Ui.Label("Name", row, o.Name.ToUpperInvariant() + " · " + Theme.Money(o.Principal), Theme.MonoBold, 15, Theme.Text)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(16, -5), new Vector2(420, 20));
                Ui.Label("Terms", row, o.Installments + (" " + GameText.Get("escritorio.finance_panel.parcelas_de") + " ") + Theme.Money(o.Installment) + (" " + GameText.Get("escritorio.finance_panel.total") + " ") + Theme.Money(o.Total) + (" " + GameText.Get("escritorio.finance_panel.juros") + " ") + o.FeePercent + "%)",
                    Theme.Body, 13, Theme.TextMuted).rectTransform.Place(new Vector2(0, 1), new Vector2(16, -26), new Vector2(460, 20));
                bool can = !Company.HasActive && !Company.IsBankrupt && o.Total <= Company.CreditAvailable;
                string id = o.Id;
                var take = SmallButton("Take" + i, row, LockedOr(GameText.Get("escritorio.finance_panel.contratar")), can, () => Act(() => Company.TakeLoan(id), Sfx.Coin), Ui.ButtonStyle.Secondary);
                take.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 38));
            }
        }

        /// <summary>Empréstimos em aberto e a dívida de emergência, uma linha cada.</summary>
        void OpenItems()
        {
            var d = Company.Data;
            float y = 26 + Company.LoanOffers.Count * (LoanH + Gap) + 20;
            Caption("OpenCaption", GameText.Get("escritorio.finance_panel.em_aberto"), RightX, y);
            y += 26;
            int rows = 0;
            if (d.debt > 0)
            {
                var row = Row("Debt", RightX, y, OpenH, false);
                Ui.Label("Name", row, (GameText.Get("escritorio.finance_panel.emergencia") + " ") + Theme.Money(d.debt) + (" " + GameText.Get("escritorio.finance_panel.juros_2") + " ") + Theme.Money(Company.DailyInterest) + GameText.Get("pessoas.salary.per_week"), Theme.MonoBold, 14, Theme.Error)
                    .rectTransform.Place(new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(340, 20));
                var small = SmallButton("Repay1000", row, GameText.Get("escritorio.finance_panel.pagar_1_000"), Company.Cash > 0, () => Act(() => Company.Repay(1000) > 0));
                small.Rect.Place(new Vector2(1, 0.5f), new Vector2(-176, 0), new Vector2(150, 34));
                var all = SmallButton("RepayAll", row, GameText.Get("escritorio.finance_panel.quitar"), Company.Cash > 0, () => Act(() => Company.Repay(d.debt) > 0), Ui.ButtonStyle.Primary);
                all.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 34));
                y += OpenH + Gap;
                rows++;
            }
            for (int i = 0; i < d.loans.Count && rows < 5; i++, rows++)
            {
                var l = d.loans[i];
                var row = Row("Loan" + i, RightX, y, OpenH, false);
                Ui.Label("Name", row, l.name.ToUpperInvariant() + (" " + GameText.Get("escritorio.finance_panel.falta") + " ") + Theme.Money(l.Remaining) + " · " + l.paidInstallments + "/" + l.installments + (" " + GameText.Get("escritorio.finance_panel.parcelas")),
                    Theme.MonoBold, 14, Theme.Text).rectTransform.Place(new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(440, 20));
                int index = i;
                var pay = SmallButton("PayOff" + i, row, (GameText.Get("escritorio.finance_panel.quitar") + " ") + Theme.MoneyShort(l.Remaining), Company.Cash >= l.Remaining, () => Act(() => Company.PayOffLoan(index)));
                pay.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(160, 34));
                y += OpenH + Gap;
            }
            if (rows == 0) Note(GameText.Get("escritorio.finance_panel.nada_em_aberto_sem_emprestimos"), RightX, y, 24);
            Note((GameText.Get("escritorio.finance_panel.a_parcela_sai_do_caixa") + " ") +
                 GameText.Get("escritorio.finance_panel.metade_do_lucro_de_cada"), RightX, y + (rows == 0 ? 34 : 8), 66);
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
