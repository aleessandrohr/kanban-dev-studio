using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Mapa do projeto (ADR-0076): os cartões em três camadas, como um diagrama de classes simplificado (base,
    /// funcionalidades, integrações). Cada camada é um marco, com prazo, parcela e situação; a seta liga o cartão à
    /// dependência dele. A cor da caixa diz onde o cartão está: na fila, em andamento ou entregue.
    /// </summary>
    public class ProjectMap : Overlay
    {
        const float Width = 1500, Height = 820, Top = 150, ColGap = 60, BoxH = 70, BoxGap = 16;

        GameState state;
        RectTransform content;
        readonly Dictionary<string, RectTransform> boxes = new Dictionary<string, RectTransform>();

        public static ProjectMap Create(Transform parent)
        {
            var go = new GameObject("ProjectMap", typeof(RectTransform));
            var m = go.AddComponent<ProjectMap>();
            m.Build(parent);
            return m;
        }

        void Build(Transform parent)
        {
            BuildFrame(parent, new Vector2(Width, Height));
            Caption(GameText.Get("quadro.project_map.mapa_do_projeto_dependencias_e"), 44);
            Ui.Label("Sub", Panel, GameText.Get("quadro.project_map.a_seta_mostra_o_que"),
                Theme.Body, 18, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true).rectTransform.HBand(true, 78, 52, 56, 240);
            var close = Ui.Button("Close", Panel, GameText.Get("quadro.project_map.fechar"), Ui.ButtonStyle.Secondary, Hide, 24);
            close.Rect.Place(new Vector2(1, 1), new Vector2(-40, -28), new Vector2(160, 52));
            content = Ui.Rect("Content", Panel);
            content.Anchor(0, 0, 1, 1, 56, 40, 56, Top);
            Hide();
        }

        void Update()
        {
            var k = UnityEngine.InputSystem.Keyboard.current;
            if (k != null && k.escapeKey.wasPressedThisFrame) Hide();
        }

        /// <summary>Redesenha o mapa com o quadro de agora e abre.</summary>
        public void Open(GameState s)
        {
            state = s;
            Show();
            Rebuild();
        }

        void Rebuild()
        {
            foreach (Transform c in content) Destroy(c.gameObject);
            boxes.Clear();
            float colW = (Width - 112 - ColGap * 2) / 3f;
            for (int layer = 1; layer <= 3; layer++)
            {
                float x = (layer - 1) * (colW + ColGap);
                Header(layer, x, colW);
                int row = 0;
                foreach (var card in CardsOf(layer)) boxes[card.Id] = Box(card, x, 76 + row++ * (BoxH + BoxGap), colW);
            }
            // Setas depois das caixas, para ficarem por baixo delas.
            foreach (var card in state.Board.AllCards)
                if (card.DependencyKnown && boxes.TryGetValue(card.Id, out var to) && boxes.TryGetValue(card.Def.dependsOn, out var from))
                    Arrow(from, to, state.WaitsForDependency(card));
        }

        List<Card> CardsOf(int layer)
        {
            var list = new List<Card>();
            foreach (var c in state.Board.AllCards)
                if (c.Def.milestone == layer && !c.Def.rework) list.Add(c);
            list.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
            return list;
        }

        void Header(int layer, float x, float w)
        {
            MilestoneState m = null;
            foreach (var ms in state.Milestones)
                if (ms.Def.index == layer) m = ms;
            var head = Ui.Box("Layer" + layer, content, Theme.PanelRaised).rectTransform;
            head.Place(new Vector2(0, 1), new Vector2(x, 0), new Vector2(w, 62));
            Ui.Box("Mark", head, Theme.Safety).rectTransform.VBand(true, 0, 5);
            Ui.Label("Name", head, (GameText.Get("quadro.project_map.camada") + " ") + layer + " · " + MilestoneRules.NameOf(layer).ToUpperInvariant(), Theme.MonoBold, 15, Theme.Safety)
                .rectTransform.HBand(true, 8, 20, 18, 12);
            var (text, color) = m == null ? (GameText.Get("quadro.project_map.sem_cartoes_neste_contrato"), Theme.TextMuted) : StatusOf(m);
            Ui.Label("Status", head, text, Theme.Mono, 13, color).rectTransform.HBand(true, 32, 20, 18, 12);
        }

        (string, Color) StatusOf(MilestoneState m)
        {
            string money = Theme.Money(m.Def.value);
            if (m.Closed) return ((GameText.Get("quadro.project_map.marco") + " ") + m.Def.index + (" " + GameText.Get("quadro.project_map.pago") + " ") + Theme.Money(m.Earned) + (m.Late ? (" " + GameText.Get("quadro.project_map.atrasado_80")) : (" " + GameText.Get("quadro.project_map.no_prazo"))), m.Late ? Theme.Partial : Theme.Ok);
            if (state.Day > m.Def.dueDay) return ((GameText.Get("quadro.project_map.marco") + " ") + m.Def.index + " · " + money + (" " + GameText.Get("quadro.project_map.atrasado_desde_o_dia") + " ") + m.Def.dueDay.ToString("00"), Theme.Error);
            return ((GameText.Get("quadro.project_map.marco") + " ") + m.Def.index + " · " + money + (" " + GameText.Get("quadro.project_map.ate_o_dia") + " ") + m.Def.dueDay.ToString("00"), Theme.Text);
        }

        RectTransform Box(Card card, float x, float y, float w)
        {
            bool done = card.IsDelivered;
            var col = state.Board.Columns[card.ColumnIndex];
            bool working = !done && col.Kind != ColumnKind.Queue;
            var stripe = done ? Theme.Ok : working ? Theme.Safety : Theme.Rule;
            var box = Ui.Box("Card " + card.Id, content, done ? Theme.PaperDone : Theme.Paper).rectTransform;
            box.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(w, BoxH));
            Ui.Box("Stripe", box, stripe).rectTransform.VBand(true, 0, 8);
            Ui.Label("Id", box, card.Id + " · " + (done ? GameText.Get("quadro.project_map.entregue") : col.Def.shortTitle.ToUpperInvariant()), Theme.MonoBold, 12, Theme.InkMuted)
                .rectTransform.HBand(true, 8, 16, 20, 12);
            var title = Ui.Label("Title", box, card.Title, Theme.BodyBold, 17, Theme.Ink, TextAnchor.UpperLeft);
            title.rectTransform.HBand(true, 26, 22, 20, 12);
            title.horizontalOverflow = HorizontalWrapMode.Wrap;
            title.verticalOverflow = VerticalWrapMode.Truncate;
            if (card.DependencyKnown && state.WaitsForDependency(card))
                Ui.Label("Needs", box, (GameText.Get("quadro.project_map.precisa_de") + " ") + card.Def.dependsOn, Theme.MonoBold, 11, Theme.Error).rectTransform.HBand(false, 6, 14, 20, 12);
            return box;
        }

        /// <summary>Seta do lado direito da dependência ao lado esquerdo do cartão (ou de cima para baixo na mesma camada).</summary>
        void Arrow(RectTransform from, RectTransform to, bool waiting)
        {
            Vector2 a = Edge(from, true), b = Edge(to, false);
            var color = waiting ? Theme.Error : Theme.Ok;
            var line = Ui.Box("Arrow", content, color).rectTransform;
            line.SetAsFirstSibling();
            Vector2 d = b - a;
            line.anchorMin = line.anchorMax = new Vector2(0, 1);
            line.pivot = new Vector2(0, 0.5f);
            line.anchoredPosition = a;
            line.sizeDelta = new Vector2(d.magnitude, 3);
            line.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            var head = Ui.Box("Head", content, color).rectTransform;
            head.anchorMin = head.anchorMax = new Vector2(0, 1);
            head.anchoredPosition = b;
            head.sizeDelta = new Vector2(10, 10);
            head.localRotation = Quaternion.Euler(0, 0, 45);
        }

        static Vector2 Edge(RectTransform box, bool right)
        {
            var p = box.anchoredPosition;
            var s = box.sizeDelta;
            return new Vector2(right ? p.x + s.x : p.x, p.y - s.y / 2);
        }
    }
}
