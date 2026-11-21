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
                                      (" " + GameText.Get("menu.company_hub.voce_tem") + " ") + Company.Ownership + GameText.Get("menu.company_hub.da_empresa"), Theme.MonoBold, 14, Theme.Safety)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(0, -56), new Vector2(Left, 20));

            int cash = Company.OperatingCash;
            int weekly = Company.WeeklyOperatingCost;
            int runway = weekly > 0 ? Mathf.Max(0, cash) / weekly : 999;
            Tile(0, GameText.Get("menu.company_hub.caixa"), Theme.Money(cash), Company.TotalDebt > 0 ? (GameText.Get("menu.company_hub.deve") + " ") + Theme.Money(Company.TotalDebt) : GameText.Get("menu.company_hub.sem_divida"), cash < 0 ? Theme.Error : Theme.Text);
            Tile(1, GameText.Get("menu.company_hub.folego"), runway >= 999 ? "-" : runway + (" " + GameText.Get("menu.company_hub.dias")), GameText.Get("menu.company_hub.de_folha_no_caixa"), RunwayColor(runway));
            Tile(2, GameText.Get("menu.company_hub.valor_de_mercado"), Theme.MoneyShort(Company.MarketValue), Company.ValuePosition + GameText.Get("menu.company_hub.em_valor"), Theme.Text);
            Tile(3, GameText.Get("menu.company_hub.reputacao"), Theme.Thousands(Company.ReputationPoints), Company.Position + GameText.Get("menu.company_hub.no_ranking"), Theme.Text);
            Tile(4, GameText.Get("menu.company_hub.entregas"), d.completed.ToString(), d.failed + (" " + GameText.Get("menu.company_hub.com_multa") + " ") + d.onTimeStreak + (" " + GameText.Get("menu.company_hub.seguidas_no_prazo")), Theme.Ok);
            Tile(5, GameText.Get("menu.company_hub.equipe"), d.team.Count + (" " + GameText.Get("menu.company_hub.de") + " ") + Company.Seats, (GameText.Get("menu.company_hub.mesas_folha") + " ") + Theme.Money(Company.Payroll) + GameText.Get("pessoas.salary.per_week"), Theme.Text);

            int promotable = d.team.FindAll(Hiring.CanPromote).Count;
            string people = (promotable > 0 ? promotable + (promotable == 1 ? (" " + GameText.Get("menu.company_hub.pessoa_pode_ser_promovida") + " ") : (" " + GameText.Get("menu.company_hub.pessoas_podem_ser_promovidas") + " ")) : "") +
                            GameText.Get("menu.company_hub.no_escritorio_clique_em_alguem");
            var team = Ui.Label("People", content, people, Theme.Body, 17, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            team.rectTransform.Place(new Vector2(0, 1), new Vector2(0, -330), new Vector2(Left, 60));
            for (int i = 0; i < d.team.Count; i++)
            {
                var head = Ui.Rect("Head" + i, content).gameObject.AddComponent<Image>();
                head.sprite = Crew.Head(d.team[i].appearance);
                head.rectTransform.Place(new Vector2(0, 1), new Vector2(i * 56, -400), new Vector2(48, 44));
            }

            Section(0, GameText.Get("menu.company_hub.porte"), TierText(), 190, HubTier);
            Section(1, GameText.Get("menu.company_hub.financas"), FinanceText(), 140, HubFinance);
            Section(2, GameText.Get("menu.company_hub.melhorias"), StackText(), 120, HubStack);
            Section(3, GameText.Get("menu.company_hub.ultimo_projeto"), LastText(), 190, -1);
        }

        void Tile(int i, string caption, string value, string detail, Color color)
        {
            var t = Ui.Box("Tile" + i, content, Theme.PanelRaised).rectTransform;
            t.Place(new Vector2(0, 1), new Vector2(i % 3 * (TileW + TileGap), -96 - i / 3 * (TileH + TileGap)), new Vector2(TileW, TileH));
            Ui.Label("Caption", t, caption, Theme.MonoBold, 12, Theme.TextMuted).rectTransform.HBand(true, 12, 16, 14, 10);
            Ui.Label("Value", t, value, Theme.Display, 34, color).rectTransform.HBand(true, 30, 42, 14, 10);
            Ui.Label("Detail", t, detail, Theme.Mono, 12, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true).rectTransform.HBand(true, 74, 30, 14, 10);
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
            sectionY += height + 12;
        }

        string TierText()
        {
            var next = Company.NextTier;
            if (next == null) return GameText.Get("tier.max");

            var goals = Company.NextTierProgress;
            var lines = new List<string> { (GameText.Get("menu.company_hub.para_virar") + " ") + next.Name + ": " + goals.FindAll(g => g.Done).Count + (" " + GameText.Get("menu.company_hub.de") + " ") + goals.Count + (" " + GameText.Get("menu.company_hub.metas")) };
            foreach (var g in goals) lines.Add((g.Done ? (GameText.Get("menu.company_hub.color_5fa777_ok_color") + " ") : "· ") + Tiers.Describe(g));
            return string.Join("\n", lines);
        }

        string FinanceText()
        {
            int offers = Company.InvestorOffers.Count;
            return (GameText.Get("menu.company_hub.folego_de") + " ") + Company.RunwayDays + (" " + GameText.Get("menu.company_hub.dias_deve") + " ") + Theme.Money(Company.TotalDebt) + (" " + GameText.Get("menu.company_hub.credito") + " ") + Theme.Money(Company.CreditAvailable) + "\n" +
                   (offers > 0 ? "<color=#F2B705>" + offers + (offers == 1 ? (" " + GameText.Get("menu.company_hub.rodada_de_investimento_disponivel")) : (" " + GameText.Get("menu.company_hub.rodadas_de_investimento_disponiveis"))) + "</color>"
                       : GameText.Get("menu.company_hub.nenhuma_rodada_de_investimento_aberta")) +
                   (Company.Data.equity > 0 ? (" " + GameText.Get("menu.company_hub.investidores_tem") + " ") + Company.Data.equity + "%" : "");
        }

        string StackText()
        {
            int used = Company.LevelsOwned, open = Company.LevelsAvailable;
            return used + (" " + GameText.Get("menu.company_hub.niveis_de_melhoria") + " ") + (open > 0 ? "<color=#F2B705>" + open + (" " + GameText.Get("menu.company_hub.liberados_para_comprar_color")) : GameText.Get("menu.company_hub.nada_novo_liberado")) + "\n" +
                   (GameText.Get("menu.company_hub.ia") + " ") + Tools.Ai(Company.Data.aiPlan).Name;
        }

        string LastText()
        {
            var s = Company.Last;
            if (s == null) return GameText.Get("menu.company_hub.nenhum_projeto_fechado_ainda_o");

            return s.client + " · " + (s.completed ? "<color=#5FA777>entregue</color>" : "<color=#E0533D>multa</color>") +
                   (s.deadline > 0 ? " · " + s.days + (" " + GameText.Get("menu.company_hub.de") + " ") + s.deadline + (" " + GameText.Get("menu.company_hub.dias")) : "") + "\n" +
                   (GameText.Get("menu.company_hub.receita") + " ") + Theme.Money(s.Net) + (" " + GameText.Get("menu.company_hub.custo") + " ") + Theme.Money(s.cost) + (" " + GameText.Get("menu.company_hub.lucro") + " ") + Theme.Money(s.Profit) +
                   (s.investors > 0 ? (GameText.Get("menu.company_hub.ninvestidores_levaram") + " ") + Theme.Money(s.investors) : "") +
                   (GameText.Get("menu.company_hub.nreputacao") + " ") + s.reputationBefore + " → " + s.reputationAfter;
        }

        public static Color RunwayColor(int days) => days < 2 ? Theme.Error : days < 5 ? Theme.Partial : Theme.Ok;
    }
}
