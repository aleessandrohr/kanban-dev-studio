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
            Ui.Label("Heading", panel, "MURAL DE PROPOSTAS", Theme.Display, 40, Theme.Text).rectTransform.HBand(true, 22, 46, 52, 240);
            var sub = Ui.Label("Sub", panel,
                "Ao aceitar, o cliente paga 30% de sinal e os salários passam a sair do caixa todo dia. No fim você recebe pelos cartões entregues; se o projeto não fechar, a multa é de 30%.",
                Theme.Body, 18, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            sub.rectTransform.HBand(true, 76, 50, 52, 240);
            var close = Ui.Button("Close", panel, "FECHAR", Ui.ButtonStyle.Secondary, Hide, 24);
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

        void BuildCard(ProjectOffer offer, int index)
        {
            var def = OfficeContent.ProjectFor(offer, 0, company.Data.difficulty, company.BuildTeamDef());
            var card = Ui.Box("Offer" + index, cards, Theme.Paper).rectTransform;
            card.Place(new Vector2(0, 1), new Vector2(index * (CardWidth + CardGap), 0), new Vector2(CardWidth, CardHeight));

            var color = FitColor(offer.fit);
            Ui.Box("Fit", card, color).rectTransform.HBand(true, 0, 8);
            Ui.Label("FitName", card, "PROPOSTA " + OfficeContent.FitName(offer.fit) + ProjectTemplates.TagOf(offer.template), Theme.MonoBold, 14, color)
                .rectTransform.HBand(true, 24, 20, 28, 28);
            Ui.Label("Client", card, offer.client, Theme.Display, 34, Theme.Ink, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.HBand(true, 50, 84, 28, 28);
            Ui.Label("Scope", card, offer.projectName + " · " + def.cards.Length + " cartões\nPrazo: " + def.totalDays + " dias · riscos " + Difficulties.Name(company.Data.difficulty),
                Theme.Body, 18, Theme.Ink, TextAnchor.UpperLeft, wrap: true).rectTransform.HBand(true, 136, 52, 28, 28);
            var money = Ui.Label("Money", card,
                "VALOR  " + Theme.Money(offer.value) + "\nSINAL  " + Theme.Money(offer.Deposit) + " ao aceitar\nMULTA  " + Theme.Money(offer.Fine) + " se não concluir",
                Theme.MonoBold, 17, Theme.Ink, TextAnchor.UpperLeft);
            money.lineSpacing = 1.2f;
            money.rectTransform.HBand(true, 200, 80, 28, 28);

            BuildForecast(card, offer);
            Ui.Label("Risk", card, Theme.RiskShort(def.risk), Theme.Mono, 13, Theme.InkMuted, TextAnchor.MiddleLeft, wrap: true)
                .rectTransform.HBand(true, 404, 20, 28, 28);

            var accept = Ui.Button("Accept" + index, card, "ACEITAR CONTRATO", Ui.ButtonStyle.Primary, () => onAccept?.Invoke(offer), 26);
            accept.Rect.HBand(false, 24, 60, 28, 28);
        }

        void BuildForecast(RectTransform card, ProjectOffer offer)
        {
            var box = Ui.Box("Forecast", card, Theme.PaperDone).rectTransform;
            box.HBand(true, 292, 100, 20, 20);
            if (!company.Settings.forecastVisible)
            {
                // ADR-0022: no Difícil e no Pesadelo, quem estima é o jogador.
                Ui.Label("Hidden", box, "SEM PREVISÃO NESTA DIFICULDADE\nQuem estima é você: compare escopo e prazo com quantos cartões a equipe fecha por dia.",
                    Theme.MonoBold, 13, Theme.InkMuted, TextAnchor.MiddleLeft, wrap: true).rectTransform.Fill(16);
                return;
            }

            var f = ForecastOf(offer);
            Ui.Label("Caption", box, "PREVISÃO DA SUA EQUIPE · " + f.Runs + " SIMULAÇÕES", Theme.MonoBold, 12, Theme.InkMuted)
                .rectTransform.HBand(true, 12, 16, 16, 16);
            string head = f.OnTime == f.Runs
                ? "Termina em ~" + Theme.Number(f.AverageDays) + " de " + f.TotalDays + " dias."
                : f.OnTime == 0
                    ? "Não cabe no prazo: a equipe entrega ~" + Mathf.RoundToInt((float)f.DeliveredRate * 100) + "% do escopo."
                    : "Arriscado: fecha no prazo em " + f.OnTime + " de " + f.Runs + " simulações.";
            // ADR-0035: custo dos salários e lucro esperado ao lado do preço.
            string text = head + "\nCusto ~" + Theme.Money(f.AverageCost) + " · lucro ~" + Theme.Money(f.AverageProfit);
            Ui.Label("Text", box, text, Theme.Body, 17, Theme.Ink, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.HBand(true, 34, 56, 16, 16);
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
