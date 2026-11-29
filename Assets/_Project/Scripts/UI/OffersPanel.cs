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
        const float CardWidth = 440, CardHeight = 500, CardGap = 28, CardInset = 28;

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
            DialogEscape.Bind(Rect, Hide);

            var panel = Ui.Box("MURAL", Rect, Theme.Panel, raycast: true).rectTransform;
            panel.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1480, 668));
            Ui.Box("Rule", panel, Theme.Safety).rectTransform.HBand(true, 0, 4);
            Ui.Label("Heading", panel, GameText.Get("escritorio.offers_panel.mural_de_propostas"), Theme.Display, 40, Theme.Text).rectTransform.HBand(true, 22, 46, 52, 224);
            var sub = Ui.Label("Sub", panel,
                GameText.Get("escritorio.project.offer_intro"),
                Theme.Body, 18, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            sub.rectTransform.HBand(true, 76, 32, 52, 224);
            var close = Ui.Button("Close", panel, GameText.Get("escritorio.offers_panel.fechar"), Ui.ButtonStyle.Secondary, Hide, 24);
            close.Rect.Place(new Vector2(1, 1), new Vector2(-40, -28), new Vector2(160, 52));

            cards = Ui.Rect("Cards", panel);
            cards.HBand(true, 122, CardHeight, 52, 52);
            Hide();
        }

        void Rebuild()
        {
            for (int i = cards.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(cards.GetChild(i).gameObject);

            var offers = company.Offers;
            for (int i = 0; i < offers.Count; i++) BuildCard(offers[i], i);
        }

        /// <summary>
        /// Cartão da proposta com risco, prazo, escopo e condições financeiras.
        /// </summary>
        void BuildCard(ProjectOffer offer, int index)
        {
            var def = OfficeContent.ProjectFor(offer, 0, company.Data.difficulty, company.BuildTeamDef());
            var card = Ui.Box("Offer" + index, cards, Theme.Paper).rectTransform;
            card.Place(new Vector2(0, 1), new Vector2(index * (CardWidth + CardGap), 0), new Vector2(CardWidth, CardHeight));

            var color = FitColor(offer.fit);
            Ui.Box("Fit", card, color).rectTransform.HBand(true, 0, 8);
            BuildRiskPips(card, offer.fit);

            Ui.Label("Client", card, offer.client, Theme.Display, 34, Theme.Ink, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.HBand(true, 50, 70, CardInset, CardInset);
            Ui.Label("Project", card, offer.projectName, Theme.BodyBold, 17, Theme.Ink)
                .Shrink().rectTransform.HBand(true, 121, 24, CardInset, CardInset);

            Stat(card, CardInset, 158, 147, GameText.Get("office.tile.deliveries"), def.cards.Length.ToString(), Theme.Ink);
            Stat(card, CardInset + 158, 158, 198, GameText.Get("escritorio.offers.deadline"),
                GameText.Format("escritorio.offers.weeks", def.totalDays), Theme.Ink);
            Ui.Box("Divider", card, Theme.PaperDone).rectTransform.HBand(true, 211, 2, CardInset, CardInset);
            Stat(card, CardInset, 225, 148, GameText.Get("escritorio.offers_panel.valor"), Theme.Money(offer.value), Theme.Ink);
            Stat(card, CardInset + 158, 225, 148, GameText.Get("escritorio.offers_panel.sinal_ao_aceitar"), Theme.Money(offer.Deposit), Theme.Ink);
            Stat(card, CardInset + 316, 225, 68, GameText.Get("escritorio.project.offer_fine"),
                offer.Progressive ? offer.finePercent + "%" : Theme.Money(offer.Fine), Theme.Error);

            BuildMath(card, offer);
            bool hasMilestone = offer.Progressive && def.milestones.Length > 0;
            if (hasMilestone)
            {
                var first = def.milestones[0];
                Ui.Label("MilestoneAdvance", card, GameText.Format("escritorio.project.offer_phase", first.name,
                    Theme.Money(MilestoneRules.PaidOf(first, false))), Theme.Body, 15, Theme.Ink,
                    TextAnchor.UpperLeft, wrap: true).rectTransform.HBand(true, 346, 44, CardInset, CardInset);
            }
            if (company.ForecastVisible) BuildForecast(card, offer, hasMilestone);

            var accept = Ui.Button("Accept" + index, card, GameText.Get("escritorio.offers_panel.aceitar_contrato"), Ui.ButtonStyle.Primary, () => onAccept?.Invoke(offer), 26);
            accept.Rect.HBand(false, 16, 48, CardInset, CardInset);
        }

        static int RiskLevel(OfferFit fit) => fit == OfferFit.Segura ? 1 : fit == OfferFit.NoTamanho ? 2 : 3;

        public static string RiskName(OfferFit fit)
        {
            string name = GameText.Get(fit == OfferFit.Segura ? "escritorio.offers_panel.baixo"
                : fit == OfferFit.NoTamanho ? "escritorio.offers_panel.medio" : "escritorio.offers_panel.alto");
            return GameText.Get("escritorio.offers_panel.risco") + " " + name;
        }

        /// <summary>Risco da proposta com sua escala de três blocos.</summary>
        static void BuildRiskPips(RectTransform card, OfferFit fit)
        {
            int level = RiskLevel(fit);
            Ui.Label("RiskName", card, RiskName(fit), Theme.MonoBold, 14, Theme.Ink)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(CardInset, -20), new Vector2(130, 20));
            for (int i = 0; i < 3; i++)
            {
                var pip = Ui.Box("Pip" + i, card, i < level ? FitColor(fit) : Theme.PaperDone).rectTransform;
                pip.Place(new Vector2(0, 1), new Vector2(145 + i * 16, -23), new Vector2(12, 14));
            }
        }

        static void Stat(RectTransform card, float x, float y, float width, string label, string value, Color color)
        {
            var cell = Ui.Rect(label, card);
            cell.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(width, 46));
            Ui.Label("Label", cell, label, Theme.MonoBold, 13, Theme.InkMuted).rectTransform.HBand(true, 0, 16);
            Ui.Label("Value", cell, value, Theme.MonoBold, 21, color).Shrink().rectTransform.HBand(true, 18, 28);
        }

        /// <summary>
        /// Estimativa financeira para a duração planejada da entrega.
        /// </summary>
        void BuildMath(RectTransform card, ProjectOffer offer)
        {
            int weekly = company.WeeklyOperatingCost;
            int planned = offer.plannedWeeks > 0 ? offer.plannedWeeks : offer.days;
            int profit = offer.value - weekly * planned;
            var box = Ui.Box("Math", card, Theme.PaperDone).rectTransform;
            box.HBand(true, 280, 62, CardInset, CardInset);
            Ui.Label("Caption", box, GameText.Format("escritorio.offers.math_plan", planned), Theme.MonoBold, 12, Theme.InkMuted).Shrink().rectTransform.HBand(true, 8, 20, 16, 16);
            Ui.Label("Profit", box, (GameText.Get(profit < 0 ? "escritorio.offers_panel.prejuizo" : "escritorio.offers_panel.lucro") + " ") + Theme.Money(Mathf.Abs(profit)), Theme.Display, 30, profit >= 0 ? Theme.Ok : Theme.Error)
                .Shrink().rectTransform.HBand(true, 25, 33, 16, 16);
        }

        /// <summary>No Fácil ou com a previsão de entrega comprada (ADR-0047, ADR-0056): a previsão numa linha, abaixo do risco.</summary>
        void BuildForecast(RectTransform card, ProjectOffer offer, bool hasMilestone)
        {
            var f = ForecastOf(offer);
            string text = f.OnTime == f.Runs
                ? GameText.Format("escritorio.offers.your_team", Theme.Number(f.AverageDays), f.TotalDays, Theme.Money(f.AverageProfit))
                : f.OnTime == 0 ? GameText.Get("escritorio.project.forecast_risk") : GameText.Get("escritorio.project.forecast_uncertain");
            Ui.Label("Forecast", card, text, Theme.Body, 14, Theme.Ink, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.HBand(true, hasMilestone ? 391 : 346, 44, CardInset, CardInset);
        }
        /// <summary>Previsão com o caixa, a equipe e a dificuldade de hoje (o mesmo quadro que o jogador vai jogar).</summary>
        OfferForecast ForecastOf(ProjectOffer offer)
        {
            var d = company.Data;
            string key = offer.id + "@" + d.cash + "/" + d.difficulty + "/" + TeamKey(d.team) + "/" + string.Join(",", d.upgrades) + "/" + (int)d.aiPlan;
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
