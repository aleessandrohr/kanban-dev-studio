using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Evento de decisão (ADR-0063): a única janela que abre sobre o quadro. Quem traz o problema fala no topo, e
    /// cada saída descreve a ação disponível. A ordem das opções é embaralhada de forma estável por partida.
    /// </summary>
    public class EventOverlay : Overlay
    {
        const float Width = 1480, Height = 704, Side = 52, CardGap = 28, CardTop = 288, CardHeight = 360;

        Image stamp, face;
        Text stampText, speaker, title, description;
        RectTransform cards;
        Action<int> onOption;

        /// <summary>Ordem mostrada: posição na tela → índice da opção no evento.</summary>
        public int[] Order { get; private set; } = new int[0];

        public static EventOverlay Create(Transform parent, Action<int> onOption)
        {
            var go = new GameObject("EventOverlay", typeof(RectTransform));
            var o = go.AddComponent<EventOverlay>();
            o.onOption = onOption;
            o.Build(parent);
            return o;
        }

        void Build(Transform parent)
        {
            BuildFrame(parent, new Vector2(Width, Height));

            stamp = Ui.Box("Stamp", Panel, Theme.Safety);
            stamp.rectTransform.Place(new Vector2(0, 1), new Vector2(Side, -36), new Vector2(170, 44));
            stampText = Ui.Label("Text", stamp.transform, GameText.Get("eventos.event_overlay.evento"), Theme.Display, 26, Theme.Ink, TextAnchor.MiddleCenter);
            stampText.rectTransform.Fill();
            title = Ui.Label("Title", Panel, "", Theme.Display, 44, Theme.Text);
            title.rectTransform.HBand(true, 30, 56, Side + 190, Side);
            // Quem traz o problema: retrato e fala, como na caixa de diálogo (ADR-0038).
            var frame = Ui.Box("SpeakerFrame", Panel, Theme.SafetyDark).rectTransform;
            frame.Place(new Vector2(0, 1), new Vector2(Side, -104), new Vector2(150, 150));
            Ui.Box("Back", frame, Theme.Floor).rectTransform.Fill(6);
            face = Ui.Rect("Face", frame).gameObject.AddComponent<Image>();
            face.preserveAspect = true;
            face.raycastTarget = false;
            face.rectTransform.Fill(14);
            speaker = Ui.Label("Speaker", Panel, "", Theme.MonoBold, 16, Theme.Safety);
            speaker.rectTransform.HBand(true, 110, 22, Side + 176, Side);
            description = Ui.Label("Description", Panel, "", Theme.Body, 24, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            description.rectTransform.HBand(true, 138, 116, Side + 176, Side);
            description.lineSpacing = 1.15f;

            Ui.Label("ChooseCaption", Panel, GameText.Get("eventos.event_overlay.como_resolver"), Theme.MonoBold, 14, Theme.Safety).rectTransform.HBand(true, CardTop - 28, 20, Side, Side);
            cards = Ui.Rect("Options", Panel);
            cards.HBand(true, CardTop, CardHeight, Side, Side);
        }

        public void ShowFor(ActiveEvent ev, int seed, int day, bool weekly = false)
        {
            bool forced = ev.Def.forced;
            stamp.color = forced ? Theme.Error : Theme.Safety;
            stampText.text = forced ? GameText.Get("eventos.event_overlay.obrigatorio") : GameText.Get("eventos.event_overlay.evento");
            title.text = ev.Def.title.ToUpperInvariant();
            speaker.text = ev.Def.Speaker.ToUpperInvariant() + (" " + GameText.Get(weekly ? "eventos.event_overlay.semana" : "eventos.event_overlay.dia") + " ") + day.ToString("00");
            description.text = ev.Description;
            face.sprite = Crew.SpeakerHead(ev.Def.Speaker);
            Order = Shuffle(ev.Def.options.Length, seed * 31 + day * 7 + (ev.Def.id ?? "").Length);
            BuildCards(ev);
            Show();
        }

        void BuildCards(ActiveEvent ev)
        {
            for (int i = cards.childCount - 1; i >= 0; i--) Destroy(cards.GetChild(i).gameObject);

            int n = Order.Length;
            float w = (Width - Side * 2 - (n - 1) * CardGap) / Mathf.Max(1, n);
            for (int pos = 0; pos < n; pos++)
            {
                int index = Order[pos];
                var option = ev.Def.options[index];
                var card = Ui.Box("OptionCard" + pos, cards, Theme.Paper).rectTransform;
                card.Place(new Vector2(0, 1), new Vector2(pos * (w + CardGap), 0), new Vector2(w, CardHeight));
                Ui.Box("Stripe", card, Theme.Safety).rectTransform.HBand(true, 0, 8);
                Ui.Label("Letter", card, (GameText.Get("eventos.event_overlay.opcao") + " ") + (char)('A' + pos), Theme.MonoBold, 14, Theme.InkMuted).rectTransform.HBand(true, 24, 20, 26, 26);
                Ui.Label("Label", card, option.label, Theme.Display, w < 380 ? 30 : 34, Theme.Ink, TextAnchor.UpperLeft, wrap: true)
                    .rectTransform.HBand(true, 50, 84, 26, 26);
                var detail = Ui.Label("Detail", card, EventDetails.For(option), Theme.Body, 19, Theme.InkMuted, TextAnchor.UpperLeft, wrap: true);
                detail.lineSpacing = 1.15f;
                detail.rectTransform.HBand(true, 142, 120, 26, 26);

                var choose = Ui.Button("EventOption" + pos, card, GameText.Get("eventos.event_overlay.escolher"), Ui.ButtonStyle.Primary, () => onOption?.Invoke(index), 26);
                choose.Rect.HBand(false, 24, 60, 26, 26);
                card.localScale = Vector3.one * 0.9f;
                Tween.Scale(card, 1f, 0.3f, Ease.OutBack, 0.06f * pos);
            }
        }

        /// <summary>Permutação de 0..n-1 pela semente (Fisher–Yates): a mesma partida, a mesma ordem.</summary>
        public static int[] Shuffle(int n, int seed)
        {
            var order = new int[n];
            for (int i = 0; i < n; i++) order[i] = i;
            var rng = new System.Random(seed);
            for (int i = n - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }
            return order;
        }
    }

    public sealed class DeadlineOverlay : Overlay
    {
        Text client, progress, details, offer;

        public static DeadlineOverlay Create(Transform root, System.Action<bool> choose)
        {
            var view = new GameObject("DeadlineReview", typeof(RectTransform)).AddComponent<DeadlineOverlay>();
            view.BuildFrame(root, new Vector2(1160, 608));
            view.client = view.Caption("", 35);
            view.Line("Title", GameText.Get("quadro.deadline.title"), Theme.Display, 46, 68, 64);
            view.progress = view.Line("Progress", "", Theme.MonoBold, 20, 144, 44);
            view.Line("SettlementTitle", GameText.Get("quadro.deadline.settlement_title"), Theme.MonoBold, 18, 210, 26).color = Theme.Safety;
            view.details = view.Line("Details", "", Theme.Body, 22, 243, 106);
            view.Line("ExtensionTitle", GameText.Get("quadro.deadline.extension_title"), Theme.MonoBold, 18, 370, 26).color = Theme.Safety;
            view.offer = view.Line("Offer", "", Theme.Body, 22, 403, 94);
            Ui.Button("FinishContract", view.Panel, GameText.Get("quadro.deadline.finish"), Ui.ButtonStyle.Secondary,
                () => choose(false), 24).Rect.Place(new Vector2(0, 0), new Vector2(56, 32), new Vector2(370, 60));
            Ui.Button("ExtendContract", view.Panel, GameText.Get("quadro.deadline.accept"), Ui.ButtonStyle.Primary,
                () => choose(true), 24).Rect.Place(new Vector2(1, 0), new Vector2(-56, 32), new Vector2(370, 60));
            view.Hide();
            return view;
        }

        Text Line(string name, string value, Font font, int size, int top, int height)
        {
            var text = Ui.Label(name, Panel, value, font, size, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            text.rectTransform.HBand(true, top, height, 56, 56);
            return text;
        }

        public void Open(GameState state, ProjectOffer contract)
        {
            int weeks = state.AvailableExtensionWeeks;
            client.text = contract.client.ToUpperInvariant();
            int accepted = state.ContractProgress().ProjectAccepted;
            int pending = Mathf.Max(0, state.ContractCardCount - accepted);
            int recognized = state.RecognizedContractValue;
            int milestones = state.ContractMilestonesPaid;
            progress.text = GameText.Format("quadro.deadline.progress", state.ContractDeadline, accepted, state.ContractCardCount, pending);
            details.text = GameText.Format("quadro.deadline.review",
                Theme.Money(recognized), Theme.Money(contract.Deposit), Theme.Money(milestones), Theme.Money(state.DeadlineFine),
                Theme.Money(recognized - contract.Deposit - milestones - state.DeadlineFine));
            offer.text = GameText.Format("quadro.deadline.offer", state.ContractDeadline + weeks,
                weeks, Theme.Money(weeks * (state.Team?.DailyCost() ?? state.Def.dailyCost)));
            Show();
        }
    }
}
