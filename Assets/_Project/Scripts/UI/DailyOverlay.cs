using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Daily no início de cada dia com equipe (ADR-0036): o quadro da direita para a esquerda e, ao lado,
    /// cada pessoa com stamina, alerta e as escolhas do dia (hora extra ou descanso).
    /// </summary>
    public class DailyOverlay : Overlay
    {
        const float ItemHeight = 40, PersonHeight = 64;
        const int MaxItems = 9, StandScale = 3;
        const float StandSlot = 52;

        GameState state;
        Text caption, summary;
        RectTransform items, people, standing;
        Action onClose, onSkipAll;

        public static DailyOverlay Create(Transform parent, Action onClose, Action onSkipAll)
        {
            var go = new GameObject("Daily", typeof(RectTransform));
            var o = go.AddComponent<DailyOverlay>();
            o.onClose = onClose;
            o.onSkipAll = onSkipAll;
            o.Build(parent);
            return o;
        }

        void Build(Transform parent)
        {
            BuildFrame(parent, new Vector2(1500, 780));
            caption = Caption("", 36);
            Ui.Label("Title", Panel, "DAILY · DA DIREITA PARA A ESQUERDA", Theme.Display, 48, Theme.Text).rectTransform.HBand(true, 60, 56, 56, 56);
            summary = Ui.Label("Summary", Panel, "", Theme.Body, 19, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            summary.rectTransform.HBand(true, 120, 28, 56, 56);

            Ui.Label("BoardCaption", Panel, "O QUADRO · DO MAIS PERTO DE PRONTO À FILA", Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 166, 18, 56, 760);
            items = Ui.Rect("Items", Panel);
            items.Anchor(0, 0, 0.5f, 1, 56, 130, 20, 192);

            Ui.Label("PeopleCaption", Panel, "A EQUIPE HOJE", Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 166, 18, 780, 56);
            people = Ui.Rect("People", Panel);
            people.Anchor(0.5f, 0, 1, 1, 30, 130, 56, 192);
            standing = Ui.Rect("Standing", Panel);
            standing.Place(new Vector2(1, 1), new Vector2(-56, -40), new Vector2(StandSlot * 8, Crew.H * StandScale));

            var go = Ui.Button("CloseDaily", Panel, "IR PARA O QUADRO", Ui.ButtonStyle.Primary, () => onClose?.Invoke(), 30);
            go.Rect.Place(new Vector2(0, 0), new Vector2(56, 40), new Vector2(360, 68));
            var skip = Ui.Button("SkipDaily", Panel, "PULAR AS PRÓXIMAS DAILIES", Ui.ButtonStyle.Ghost, () => onSkipAll?.Invoke(), 22);
            skip.Rect.Place(new Vector2(0, 0), new Vector2(56 + 360 + 16, 40), new Vector2(380, 68));
            Ui.Label("Tip", Panel, "Hora extra rende 150%, mas cansa e custa mais. Quem descansa não trabalha hoje e recupera a energia.\nA IA acelera e cobra licença; sem revisão por Pull Request, o código volta como bug.", Theme.Body, 15, Theme.TextMuted, TextAnchor.MiddleRight, wrap: true)
                .rectTransform.HBand(false, 40, 68, 860, 56);
        }

        public void Bind(GameState s)
        {
            state = s;
            Refresh();
        }

        void Refresh()
        {
            var brief = state.BuildDaily();
            if (brief == null) return;

            caption.text = "DIA " + brief.Day.ToString("00") + " · MORAL " + brief.Morale + " · CUSTO DO DIA " + Theme.Money(brief.Cost);
            summary.text = SummaryText(brief);
            RebuildItems(brief);
            RebuildPeople(brief);
            RebuildStanding(brief);
        }

        /// <summary>A sala da daily: quem veio hoje fica de pé no canto, como na reunião em frente ao quadro.</summary>
        void RebuildStanding(DailyBrief b)
        {
            Clear(standing);
            int slot = 0;
            for (int i = b.People.Count - 1; i >= 0; i--)
            {
                var d = b.People[i].Developer;
                if (d.Absent) continue;

                var w = WorkerView.Create(standing, d.Def.appearance, StandScale, false);
                w.Rect.Place(new Vector2(1, 0), new Vector2(-slot++ * StandSlot, 0), w.Rect.sizeDelta);
                w.Set(Pose.Walk, "", Theme.Text);
                w.Hold(true);
            }
        }

        static string SummaryText(DailyBrief b)
        {
            int ready = b.Items.FindAll(i => i.Kind == DailyItemKind.ReadyToPull).Count;
            int empty = b.Items.FindAll(i => i.Kind == DailyItemKind.Unstaffed).Count;
            if (ready > 0) return "Tem cartão pronto esperando. Puxe esses primeiro e só depois abra trabalho novo.";
            if (empty > 0) return "Tem cartão começado sem ninguém hoje. Mande alguém livre para ele antes de puxar outro.";
            return "O quadro está andando. Antes de pedir hora extra, veja quem já está cansado.";
        }

        void RebuildItems(DailyBrief b)
        {
            Clear(items);
            int n = Mathf.Min(MaxItems, b.Items.Count);
            for (int i = 0; i < n; i++)
            {
                var item = b.Items[i];
                var row = Ui.Box("Item" + i, items, Theme.PanelRaised).rectTransform;
                row.HBand(true, i * (ItemHeight + 6), ItemHeight);
                Ui.Box("Kind", row, KindColor(item.Kind)).rectTransform.VBand(true, 0, 6);
                Ui.Label("Text", row, item.Text, Theme.Body, 17, Theme.Text, TextAnchor.MiddleLeft, wrap: true).rectTransform.Fill().offsetMin = new Vector2(20, 0);
            }
            if (b.Items.Count == 0)
                Ui.Label("Empty", items, "Nenhum cartão em trabalho. Puxe um do A Fazer.", Theme.Body, 18, Theme.TextMuted).rectTransform.HBand(true, 0, ItemHeight);
        }

        void RebuildPeople(DailyBrief b)
        {
            Clear(people);
            for (int i = 0; i < b.People.Count; i++) BuildPerson(b.People[i], i);
        }

        void BuildPerson(DailyPerson p, int index)
        {
            var d = p.Developer;
            var row = Ui.Box("Person" + index, people, Theme.PanelRaised).rectTransform;
            row.HBand(true, index * (PersonHeight + 8), PersonHeight);

            var head = Ui.Rect("Head", row).gameObject.AddComponent<Image>();
            head.sprite = Crew.Head(d.Def.appearance);
            head.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(40, 40));

            string where = p.Card != null ? p.Card.Id : "sem cartão";
            Ui.Label("Name", row, d.Name + " · " + ColumnView.SeniorityTag(d.Def.seniority) + "  ·  " + where, Theme.MonoBold, 16, Theme.Text)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(64, -8), new Vector2(300, 22));
            BuildStaminaBar(row, d.Stamina);
            Ui.Label("Alert", row, p.Alert, Theme.MonoBold, 12, p.IsWarning ? Theme.Partial : Theme.TextMuted)
                .rectTransform.Place(new Vector2(0, 0), new Vector2(64 + 132, 6), new Vector2(148, 24));

            if (d.Absent) return;

            // A escolha ligada fica amarela (estilo primário): um sinal só, sem glifo que a fonte pode não ter.
            var overtime = Ui.Button("Overtime" + index, row, "HORA EXTRA", d.Overtime ? Ui.ButtonStyle.Primary : Ui.ButtonStyle.Secondary,
                () => Toggle(() => state.SetOvertime(d.Id, !d.Overtime)), 17);
            overtime.Rect.Place(new Vector2(1, 0.5f), new Vector2(-126, 0), new Vector2(124, 44));
            var rest = Ui.Button("Rest" + index, row, "DESCANSO", d.Resting ? Ui.ButtonStyle.Primary : Ui.ButtonStyle.Secondary,
                () => Toggle(() => state.SetRest(d.Id, !d.Resting)), 17);
            rest.Rect.Place(new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(112, 44));
            if (!state.AiAvailable) return;

            // ADR-0037: a IA fica ligada até desligar e paga licença por dia.
            var ai = Ui.Button("Ai" + index, row, "IA", d.UsingAi ? Ui.ButtonStyle.Primary : Ui.ButtonStyle.Secondary,
                () => Toggle(() => state.SetAi(d.Id, !d.UsingAi)), 17);
            ai.Rect.Place(new Vector2(1, 0.5f), new Vector2(-256, 0), new Vector2(60, 44));
        }

        static void BuildStaminaBar(RectTransform row, int stamina)
        {
            var bg = Ui.Box("Stamina", row, Theme.Rule).rectTransform;
            bg.Place(new Vector2(0, 0), new Vector2(64, 14), new Vector2(120, 10));
            var fill = Ui.Box("Fill", bg, StaminaColor(stamina)).rectTransform;
            fill.Anchor(0, 0, stamina / 100f, 1);
        }

        public static Color StaminaColor(int stamina) =>
            stamina < TeamState.ExhaustedBelow ? Theme.Error : stamina < TeamState.TiredBelow ? Theme.Partial : Theme.Ok;

        void Toggle(Func<bool> change)
        {
            if (change()) Refresh();
        }

        static void Clear(RectTransform rt)
        {
            for (int i = rt.childCount - 1; i >= 0; i--) Destroy(rt.GetChild(i).gameObject);
        }

        static Color KindColor(DailyItemKind k)
        {
            switch (k)
            {
                case DailyItemKind.ReadyToPull: return Theme.Ok;
                case DailyItemKind.Blocked: return Theme.Error;
                case DailyItemKind.Unstaffed: return Theme.Partial;
                case DailyItemKind.Queue: return Theme.Rule;
                default: return Theme.Steel;
            }
        }
    }
}
