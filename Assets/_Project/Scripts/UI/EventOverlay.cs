using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Evento de decisão (ADR-0063): a única janela que abre sobre o quadro. Quem traz o problema fala no topo, e
    /// cada saída é um cartão de papel, no estilo do mural de propostas, com o que ela faz (sem custo nem veredito). A ordem das opções é embaralhada (a certa
    /// não fica sempre no mesmo lugar), mas a mesma partida mostra sempre a mesma ordem.
    /// </summary>
    public class EventOverlay : Overlay
    {
        const float Width = 1480, Height = 760, Side = 52, CardGap = 28, CardTop = 300, CardHeight = 360;

        Image stamp, face;
        Text stampText, speaker, title, description, hint;
        RectTransform cards;
        Action<int> onOption;
        Action onHint;

        /// <summary>Ordem mostrada: posição na tela → índice da opção no evento.</summary>
        public int[] Order { get; private set; } = new int[0];

        public static EventOverlay Create(Transform parent, Action<int> onOption, Action onHint)
        {
            var go = new GameObject("EventOverlay", typeof(RectTransform));
            var o = go.AddComponent<EventOverlay>();
            o.onOption = onOption;
            o.onHint = onHint;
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
            title.rectTransform.HBand(true, 30, 56, Side + 190, 260);
            var hintButton = Ui.Button("EventHint", Panel, GameText.Get("eventos.event_overlay.pedir_dica"), Ui.ButtonStyle.Secondary, () => onHint?.Invoke(), 22);
            hintButton.Rect.Place(new Vector2(1, 1), new Vector2(-Side, -32), new Vector2(200, 52));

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

            hint = Ui.Label("Hint", Panel, "", Theme.Body, 18, Theme.Safety, TextAnchor.UpperLeft, wrap: true);
            hint.rectTransform.HBand(false, 26, 56, Side, Side);
        }

        public void ShowFor(ActiveEvent ev, int seed, int day, bool weekly = false, bool tradeOff = false)
        {
            this.tradeOff = tradeOff;
            bool forced = ev.Def.forced;
            stamp.color = forced ? Theme.Error : Theme.Safety;
            stampText.text = forced ? GameText.Get("eventos.event_overlay.obrigatorio") : GameText.Get("eventos.event_overlay.evento");
            title.text = ev.Def.title.ToUpperInvariant();
            speaker.text = ev.Def.Speaker.ToUpperInvariant() + (" " + GameText.Get(weekly ? "eventos.event_overlay.semana" : "eventos.event_overlay.dia") + " ") + day.ToString("00");
            description.text = ev.Description;
            face.sprite = Crew.SpeakerHead(ev.Def.Speaker);
            hint.text = "";
            Order = Shuffle(ev.Def.options.Length, seed * 31 + day * 7 + (ev.Def.id ?? "").Length);
            BuildCards(ev);
            Show();
        }

        bool tradeOff;

        public void ShowHint(string text)
        {
            hint.text = (GameText.Get("eventos.event_overlay.dica") + " ") + text;
            Tween.Pop(hint.transform, 1.04f, 0.2f);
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
                // O que a opção faz, sem dizer se é certa. Na campanha (ADR-0106) o custo da troca aparece antes da escolha.
                var detail = Ui.Label("Detail", card, EventDetails.For(option), Theme.Body, 19, Theme.InkMuted, TextAnchor.UpperLeft, wrap: true);
                detail.lineSpacing = 1.15f;
                detail.rectTransform.HBand(true, 142, tradeOff ? 80 : 120, 26, 26);
                if (tradeOff)
                {
                    // Duas linhas: dinheiro e trabalho na primeira, o cliente costuma cair na segunda.
                    var cost = Ui.Label("Cost", card, EventDetails.Costs(option), Theme.MonoBold, 15, Theme.Ink, TextAnchor.LowerLeft, wrap: true);
                    cost.lineSpacing = 1.1f;
                    cost.verticalOverflow = VerticalWrapMode.Overflow;
                    cost.rectTransform.HBand(true, 224, 46, 26, 26);
                }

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
        Text client, details, offer;

        public static DeadlineOverlay Create(Transform root, System.Action<bool> choose)
        {
            var view = new GameObject("DeadlineReview", typeof(RectTransform)).AddComponent<DeadlineOverlay>();
            view.BuildFrame(root, new Vector2(1040, 460));
            view.client = view.Caption("", 35);
            view.Line("Title", GameText.Get("quadro.deadline.title"), Theme.Display, 46, 68, 64);
            view.details = view.Line("Details", "", Theme.Body, 22, 145, 88);
            view.offer = view.Line("Offer", "", Theme.Body, 22, 243, 85);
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

        public void Open(GameState state, string clientName)
        {
            int weeks = state.AvailableExtensionWeeks;
            client.text = clientName.ToUpperInvariant();
            details.text = GameText.Format("quadro.deadline.details", state.ContractDeadline,
                state.ContractProgress().ProjectAccepted, state.ContractCardCount, Theme.Money(state.DeadlineFine));
            offer.text = GameText.Format("quadro.deadline.offer", state.ContractDeadline + weeks,
                weeks, Theme.Money(weeks * (state.Team?.DailyCost() ?? state.Def.dailyCost)));
            Show();
        }
    }
}
