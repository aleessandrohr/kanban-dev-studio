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
            Section(2, "MELHORIAS", StackText(), 120, HubStack);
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
}
