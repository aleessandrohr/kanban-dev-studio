using System;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Mural de propostas aberto no escritório (ADR-0023 e ADR-0043): 3 contratos lado a lado,
    /// com valor, sinal, multa e a previsão da própria equipe.
    /// </summary>
    public class OffersPanel
    {
        const float CardWidth = 440, CardHeight = 520, CardGap = 28;

        static readonly Dictionary<string, OfferForecast> forecasts = new Dictionary<string, OfferForecast>();

        readonly Company company;
        readonly Action<ProjectOffer> onAccept;
        RectTransform cards;

        public RectTransform Rect { get; private set; }
        public bool IsOpen => Rect.gameObject.activeSelf;

        OffersPanel(Company company, Action<ProjectOffer> onAccept)
        {
            this.company = company;
            this.onAccept = onAccept;
        }

        public static OffersPanel Create(RectTransform root, Company company, Action<ProjectOffer> onAccept)
        {
            var p = new OffersPanel(company, onAccept);
            p.Build(root);
            return p;
        }

        public void Show()
        {
            Rebuild();
            Rect.gameObject.SetActive(true);
            Tween.Pop(cards, 1.02f, 0.2f);
        }

        public void Hide() => Rect.gameObject.SetActive(false);

        void Build(RectTransform root)
        {
            var dim = Ui.Box("Offers", root, Theme.Shadow, raycast: true);
            dim.rectTransform.Fill();
            Rect = dim.rectTransform;

            var panel = Ui.Box("MURAL", Rect, Theme.Panel, raycast: true).rectTransform;
            panel.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1480, 720));
            Ui.Box("Rule", panel, Theme.Safety).rectTransform.HBand(true, 0, 4);
            Ui.Label("Heading", panel, GameText.Get("escritorio.offers_panel.mural_de_propostas"), Theme.Display, 40, Theme.Text).rectTransform.HBand(true, 22, 46, 52, 240);
            var sub = Ui.Label("Sub", panel,
                GameText.Get("escritorio.project.offer_intro"),
                Theme.Body, 18, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            sub.rectTransform.HBand(true, 76, 50, 52, 240);
            var close = Ui.Button("Close", panel, GameText.Get("escritorio.offers_panel.fechar"), Ui.ButtonStyle.Secondary, Hide, 24);
            close.Rect.Place(new Vector2(1, 1), new Vector2(-40, -28), new Vector2(160, 52));

            cards = Ui.Rect("Cards", panel);
            cards.HBand(true, 150, CardHeight, 52, 52);
            Hide();
        }

        void Rebuild()
        {
            for (int i = cards.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(cards.GetChild(i).gameObject);

            var offers = company.Offers;
            for (int i = 0; i < offers.Count; i++) BuildCard(offers[i], i);
        }

        /// <summary>
        /// Cartão da proposta em blocos (ADR-0047): tipo e risco, cliente, escopo, pagamento, a conta dos
        /// salários no prazo e, no Fácil ou com a ferramenta, a previsão de entrega.
        /// </summary>
        void BuildCard(ProjectOffer offer, int index)
        {
            var def = OfficeContent.ProjectFor(offer, 0, company.Data.difficulty, company.BuildTeamDef());
            var card = Ui.Box("Offer" + index, cards, Theme.Paper).rectTransform;
            card.Place(new Vector2(0, 1), new Vector2(index * (CardWidth + CardGap), 0), new Vector2(CardWidth, CardHeight));

            var color = FitColor(offer.fit);
            Ui.Box("Fit", card, color).rectTransform.HBand(true, 0, 8);
            Ui.Label("FitName", card, OfficeContent.FitName(offer.fit) + ProjectTemplates.TagOf(offer.template), Theme.MonoBold, 14, color)
                .rectTransform.HBand(true, 22, 20, 28, 150);
            BuildRiskPips(card, offer.fit);

            Ui.Label("Client", card, offer.client, Theme.Display, 34, Theme.Ink, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.HBand(true, 48, 80, 28, 28);
            Ui.Label("Project", card, offer.projectName, Theme.BodyBold, 17, Theme.Ink)
                .rectTransform.HBand(true, 113, 24, 28, 28);
            Ui.Label("Scope", card, GameText.Format("escritorio.project.offer_scope", def.cards.Length, def.totalDays),
                Theme.Body, 16, Theme.Ink).rectTransform.HBand(true, 138, 24, 28, 28);

            Stat(card, 0, GameText.Get("escritorio.offers_panel.valor"), Theme.Money(offer.value), Theme.Ink);
            Stat(card, 1, GameText.Get("escritorio.offers_panel.sinal_ao_aceitar"), Theme.Money(offer.Deposit), Theme.Ink);
            Stat(card, 2, GameText.Get("escritorio.project.offer_fine"),
                offer.Progressive ? offer.finePercent + "%" : Theme.Money(offer.Fine), Theme.Error);

            BuildMath(card, offer);
            bool hasMilestone = offer.Progressive && def.milestones.Length > 0;
            if (hasMilestone)
            {
                var first = def.milestones[0];
                Ui.Label("MilestoneAdvance", card, GameText.Format("escritorio.project.offer_phase", first.name,
                    Theme.Money(MilestoneRules.PaidOf(first, false))), Theme.Body, 15, Theme.Ink,
                    TextAnchor.UpperLeft, wrap: true).rectTransform.HBand(true, 344, 46, 28, 28);
            }
            if (company.ForecastVisible) BuildForecast(card, offer, hasMilestone);

            var accept = Ui.Button("Accept" + index, card, GameText.Get("escritorio.offers_panel.aceitar_contrato"), Ui.ButtonStyle.Primary, () => onAccept?.Invoke(offer), 26);
            accept.Rect.HBand(false, 24, 60, 28, 28);
        }

        /// <summary>RISCO BAIXO, MÉDIO ou ALTO com 1 a 3 blocos, no canto do cartão.</summary>
        static void BuildRiskPips(RectTransform card, OfferFit fit)
        {
            int level = fit == OfferFit.Segura ? 1 : fit == OfferFit.NoTamanho ? 2 : 3;
            string name = level == 1 ? GameText.Get("escritorio.offers_panel.baixo") : level == 2 ? GameText.Get("escritorio.offers_panel.medio") : GameText.Get("escritorio.offers_panel.alto");
            Ui.Label("RiskName", card, (GameText.Get("escritorio.offers_panel.risco") + " ") + name, Theme.MonoBold, 12, Theme.InkMuted, TextAnchor.MiddleRight)
                .rectTransform.Place(new Vector2(1, 1), new Vector2(-28 - 3 * 16, -22), new Vector2(120, 20));
            for (int i = 0; i < 3; i++)
            {
                var pip = Ui.Box("Pip" + i, card, i < level ? FitColor(fit) : Theme.PaperDone).rectTransform;
                pip.Place(new Vector2(1, 1), new Vector2(-28 - (2 - i) * 16, -25), new Vector2(12, 14));
            }
        }

        /// <summary>Um número do pagamento: rótulo pequeno em cima, valor em mono.</summary>
        static void Stat(RectTransform card, int column, string label, string value, Color color)
        {
            float w = (CardWidth - 56) / 3f;
            var cell = Ui.Rect("Stat" + column, card);
            cell.Place(new Vector2(0, 1), new Vector2(28 + column * w, -166), new Vector2(w, 50));
            Ui.Label("Label", cell, label, Theme.MonoBold, 11, Theme.InkMuted).rectTransform.HBand(true, 0, 16);
            Ui.Label("Value", cell, value, Theme.MonoBold, 19, color).rectTransform.HBand(true, 18, 28);
        }

        /// <summary>A conta que vale em toda dificuldade: salários do prazo inteiro e o lucro se entregar tudo.</summary>
        void BuildMath(RectTransform card, ProjectOffer offer)
        {
            int salaries = OfficeContent.PayrollCost(offer, company.WeeklyOperatingCost);
            int profit = offer.value - salaries;
            var box = Ui.Box("Math", card, Theme.PaperDone).rectTransform;
            box.HBand(true, 228, 104, 20, 20);
            Ui.Label("Caption", box, GameText.Get("escritorio.offers_panel.se_entregar_no_prazo"), Theme.MonoBold, 12, Theme.InkMuted).rectTransform.HBand(true, 12, 16, 16, 16);
            Ui.Label("Salaries", box, GameText.Format("escritorio.project.offer_cost", Theme.Money(salaries)), Theme.Body, 16, Theme.Ink)
                .rectTransform.HBand(true, 32, 22, 16, 16);
            Ui.Label("Profit", box, (GameText.Get("escritorio.offers_panel.lucro") + " ") + (profit >= 0 ? "" : "− ") + Theme.Money(Mathf.Abs(profit)), Theme.Display, 30, profit > 0 ? Theme.Ok : Theme.Error)
                .rectTransform.HBand(true, 56, 38, 16, 16);
        }

        /// <summary>No Fácil ou com a previsão de entrega comprada (ADR-0047, ADR-0056): a previsão numa linha, abaixo do risco.</summary>
        void BuildForecast(RectTransform card, ProjectOffer offer, bool hasMilestone)
        {
            var f = ForecastOf(offer);
            string text = f.OnTime == f.Runs
                ? GameText.Format("escritorio.offers.forecast_all", Theme.Number(f.AverageDays), f.TotalDays, Theme.Money(f.AverageProfit))
                : f.OnTime == 0 ? GameText.Get("escritorio.project.forecast_risk") : GameText.Get("escritorio.project.forecast_uncertain");
            Ui.Label("Forecast", card, text, Theme.Body, 14, Theme.Ink, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.HBand(true, hasMilestone ? 393 : 344, 39, 28, 28);
        }
        /// <summary>Previsão com o caixa, a equipe e a dificuldade de hoje (o mesmo quadro que o jogador vai jogar).</summary>
        OfferForecast ForecastOf(ProjectOffer offer)
        {
            var d = company.Data;
            string key = offer.id + "@" + d.cash + "/" + d.debt + "/" + d.difficulty + "/" + TeamKey(d.team);
            if (!forecasts.TryGetValue(key, out var f))
            {
                f = company.ForecastOf(offer);
                forecasts[key] = f;
            }
            return f;
        }

        static string TeamKey(List<DeveloperDef> team)
        {
            var parts = new List<string>();
            foreach (var m in team) parts.Add(m.id + ":" + (int)m.seniority);
            return string.Join(",", parts);
        }

        public static Color FitColor(OfferFit fit) =>
            fit == OfferFit.Segura ? Theme.Ok : fit == OfferFit.NoTamanho ? Theme.Steel : Theme.Error;
    }
}
