using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Pausa para o café (ADR-0082), aberta pela máquina de café do escritório durante um contrato. Mostra a equipe com
    /// energia, moral e onde cada pessoa está no quadro. Mandar para o café é a folga do próximo dia de projeto: a pessoa
    /// não trabalha nesse dia, o salário é pago, e ela volta com mais energia e moral.
    /// </summary>
    public class CoffeePanel : Overlay
    {
        const float Width = 980, RowH = 78, Top = 168;

        Company company;
        RectTransform rows;
        Action<string> sent;

        public static CoffeePanel Create(Transform parent, Company company, Action<string> onSent)
        {
            var go = new GameObject("CoffeePanel", typeof(RectTransform));
            var p = go.AddComponent<CoffeePanel>();
            p.company = company;
            p.sent = onSent;
            p.Build(parent);
            return p;
        }

        void Build(Transform parent)
        {
            int count = Mathf.Max(1, company.Data.team.Count);
            BuildFrame(parent, new Vector2(Width, Top + count * RowH + 40));
            Caption(GameText.Get("escritorio.coffee.title"), 44);
            Ui.Label("Sub", Panel, GameText.Get("escritorio.coffee.sub"), Theme.Body, 17, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.HBand(true, 92, 60, 56, 56);
            var close = Ui.Button("Close", Panel, GameText.Get("common.close"), Ui.ButtonStyle.Secondary, Hide, 24);
            close.Rect.Place(new Vector2(1, 1), new Vector2(-40, -28), new Vector2(160, 52));
            rows = Ui.Rect("Rows", Panel);
            rows.Anchor(0, 0, 1, 1, 56, 30, 56, Top);
            Hide();
        }

        void Update()
        {
            var k = UnityEngine.InputSystem.Keyboard.current;
            if (k != null && k.escapeKey.wasPressedThisFrame) Hide();
        }

        public void Open()
        {
            Show();
            Rebuild();
        }

        void Rebuild()
        {
            foreach (Transform c in rows) Destroy(c.gameObject);
            var state = company.ResumeProject();
            if (state == null || !state.HasTeam) return;
            int i = 0;
            foreach (var d in state.Team.Members) Row(state, d, i++);
        }

        void Row(GameState state, Developer d, int i)
        {
            var row = Ui.Box("Person" + i, rows, Theme.PanelRaised).rectTransform;
            row.Place(new Vector2(0, 1), new Vector2(0, -i * RowH), new Vector2(Width - 112, RowH - 8));
            var head = Ui.Rect("Head", row).gameObject.AddComponent<Image>();
            head.sprite = Crew.Head(d.Def.appearance);
            head.raycastTarget = false;
            head.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(48, 44));
            Ui.Label("Name", row, d.Def.name.ToUpperInvariant() + " · " + ColumnView.SeniorityTag(d.Def.seniority), Theme.Display, 22, Theme.Text)
                .rectTransform.HBand(true, 8, 28, 78, 380);
            Ui.Label("Numbers", row, GameText.Format("escritorio.coffee.numbers", d.Stamina, d.Morale), Theme.Mono, 13, d.Stamina < 40 ? Theme.Partial : Theme.TextMuted)
                .rectTransform.HBand(true, 40, 18, 78, 380);
            Ui.Label("Where", row, WhereOf(state, d), Theme.Body, 15, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true)
                .rectTransform.Anchor(0.42f, 0, 1, 1, 0, 6, 290, 6);

            bool can = state.CanAct && !d.Resting && !d.Absent && !d.OnVacation;
            string label = d.Resting ? GameText.Get("escritorio.coffee.going") : GameText.Get("escritorio.coffee.send");
            string id = d.Id;
            var b = Ui.Button("Coffee" + i, row, label, d.Resting ? Ui.ButtonStyle.Ghost : Ui.ButtonStyle.Primary, () => Send(id), 17);
            b.Rect.Place(new Vector2(1, 0.5f), new Vector2(-14, 0), new Vector2(260, 48));
            b.Button.interactable = can;
        }

        static string WhereOf(GameState state, Developer d)
        {
            if (d.OnVacation) return GameText.Get("escritorio.coffee.vacation");
            if (d.Absent) return GameText.Get("escritorio.coffee.absent");
            if (d.Resting) return GameText.Get("escritorio.coffee.resting");
            var card = state.Board.Find(d.CardId);
            return card == null ? GameText.Get("escritorio.coffee.free") : GameText.Format("escritorio.coffee.on_card", card.Id, card.Title);
        }

        void Send(string id)
        {
            if (!company.SendToCoffee(id)) return;
            sent?.Invoke(id);
            Rebuild();
        }
    }
}
