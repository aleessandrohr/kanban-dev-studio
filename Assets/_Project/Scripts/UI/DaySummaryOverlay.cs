using System;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Resumo do fim do dia (ADR-0062), no lugar da daily: só abre nos dias com algo importante (bug, imprevisto,
    /// atraso, dependência, exaustão ou falta). Mostra o que aconteceu, o que andou, o custo e como a equipe ficou.
    /// </summary>
    public class DaySummaryOverlay : Overlay
    {
        const float RowHeight = 46, PersonHeight = 44;
        const int MaxRows = 8;

        Text caption, headline;
        RectTransform events, people;
        Action onClose;

        public static DaySummaryOverlay Create(Transform parent, Action onClose)
        {
            var go = new GameObject("DaySummary", typeof(RectTransform));
            var o = go.AddComponent<DaySummaryOverlay>();
            o.onClose = onClose;
            o.Build(parent);
            return o;
        }

        void Build(Transform parent)
        {
            BuildFrame(parent, new Vector2(1400, 740));
            caption = Caption("", 34);
            headline = Ui.Label("Title", Panel, "", Theme.Display, 44, Theme.Text);
            headline.rectTransform.HBand(true, 60, 52, 56, 56);

            Ui.Label("EventsCaption", Panel, "O QUE ACONTECEU", Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 126, 18, 56, 560);
            events = Ui.Rect("Events", Panel);
            events.Anchor(0, 0, 0.62f, 1, 56, 130, 20, 152);

            Ui.Label("PeopleCaption", Panel, "A EQUIPE", Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 126, 18, 900, 56);
            people = Ui.Rect("People", Panel);
            people.Anchor(0.62f, 0, 1, 1, 24, 130, 56, 152);

            var close = Ui.Button("CloseSummary", Panel, "CONTINUAR", Ui.ButtonStyle.Primary, () => onClose?.Invoke(), 30);
            close.Rect.Place(new Vector2(0, 0), new Vector2(56, 40), new Vector2(300, 68));
            Ui.Label("Tip", Panel, "Clique numa pessoa no quadro para pedir hora extra, dar folga ou ligar a IA.", Theme.Body, 16, Theme.TextMuted, TextAnchor.MiddleRight, wrap: true)
                .rectTransform.HBand(false, 40, 68, 400, 56);
        }

        public void Bind(GameState s, DayReport r)
        {
            caption.text = "FIM DO DIA " + r.Day.ToString("00") + " · CUSTO " + Theme.Money(r.Cost) + (r.Interest > 0 ? " · JUROS " + Theme.Money(r.Interest) : "") +
                           " · MORAL " + r.MoraleBefore + " → " + r.MoraleAfter;
            headline.text = Headline(r);
            RebuildEvents(r);
            RebuildPeople(s);
        }

        static string Headline(DayReport r)
        {
            if (r.Blocked.Count > 0) return "UM CARTÃO TRAVOU POR DEPENDÊNCIA";
            if (r.Exhausted.Count > 0) return "ALGUÉM CHEGOU À EXAUSTÃO";
            if (r.Setbacks.Count > 0) return "UM DIA COM IMPREVISTOS";
            if (r.Unblocked.Count > 0) return "O CARTÃO TRAVADO PODE SEGUIR";
            return "RESUMO DO DIA";
        }

        void RebuildEvents(DayReport r)
        {
            Clear(events);
            var rows = new List<(Color, string)>();
            foreach (var s in r.Setbacks) rows.Add((Theme.Error, "<b>" + s.Title + "</b> · " + s.Text));
            foreach (var c in r.Unblocked) rows.Add((Theme.Ok, "<b>DESTRAVOU</b> · " + c.Id + " já pode terminar: a dependência ficou pronta."));
            foreach (var d in r.Exhausted) rows.Add((Theme.Partial, "<b>EXAUSTÃO</b> · " + d.Name + " está exausto: rende menos e erra mais. Dê folga."));
            if (r.Finished.Count > 0) rows.Add((Theme.Ok, "<b>ANDOU</b> · " + Ids(r.Finished) + (r.Finished.Count == 1 ? " terminou a etapa e pode ser puxado." : " terminaram a etapa e podem ser puxados.")));
            else if (r.Progressed > 0) rows.Add((Theme.Steel, "<b>ANDOU</b> · " + r.Progressed + " cartão(ões) avançaram, nenhuma etapa terminou."));
            if (r.Unstaffed.Count > 0) rows.Add((Theme.Partial, "<b>SEM GENTE</b> · " + Ids(r.Unstaffed) + " ficou sem ninguém da área hoje."));

            int n = Mathf.Min(MaxRows, rows.Count);
            for (int i = 0; i < n; i++)
            {
                var row = Ui.Box("Event" + i, events, Theme.PanelRaised).rectTransform;
                row.HBand(true, i * (RowHeight + 6), RowHeight);
                Ui.Box("Kind", row, rows[i].Item1).rectTransform.VBand(true, 0, 6);
                var t = Ui.Label("Text", row, rows[i].Item2, Theme.Body, 16, Theme.Text, TextAnchor.MiddleLeft, wrap: true);
                t.supportRichText = true;
                t.rectTransform.Fill().offsetMin = new Vector2(18, 0);
                t.rectTransform.offsetMax = new Vector2(-10, 0);
            }
        }

        void RebuildPeople(GameState s)
        {
            Clear(people);
            if (!s.HasTeam) return;

            var members = s.Team.Members;
            for (int i = 0; i < members.Count; i++)
            {
                var d = members[i];
                var row = Ui.Box("Person" + i, people, Theme.PanelRaised).rectTransform;
                row.HBand(true, i * (PersonHeight + 6), PersonHeight);
                var head = Ui.Rect("Head", row).gameObject.AddComponent<Image>();
                head.sprite = Crew.Head(d.Def.appearance);
                head.preserveAspect = true;
                head.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(8, 0), new Vector2(34, 34));
                Ui.Label("Name", row, d.Name + " · " + ColumnView.SeniorityTag(d.Def.seniority), Theme.MonoBold, 15, Theme.Text)
                    .rectTransform.Place(new Vector2(0, 0.5f), new Vector2(50, 0), new Vector2(130, 24));
                var bg = Ui.Box("Stamina", row, Theme.Rule).rectTransform;
                bg.Place(new Vector2(0, 0.5f), new Vector2(186, 0), new Vector2(110, 10));
                var fill = Ui.Box("Fill", bg, WorkerView.StaminaColor(d.Stamina)).rectTransform;
                fill.Anchor(0, 0, d.Stamina / 100f, 1);
                Ui.Label("State", row, StateOf(d), Theme.MonoBold, 12, d.IsTired || d.Absent ? Theme.Partial : Theme.TextMuted, TextAnchor.MiddleRight)
                    .rectTransform.Place(new Vector2(1, 0.5f), new Vector2(-10, 0), new Vector2(150, 24));
            }
        }

        static string StateOf(Developer d)
        {
            if (d.Absent) return "FALTA AMANHÃ";
            if (d.IsExhausted) return "EXAUSTO";
            if (d.IsTired) return "CANSADO";
            if (d.Overtime) return "HORA EXTRA";
            return "OK · " + d.Stamina;
        }

        static string Ids(List<Card> cards)
        {
            var ids = new List<string>();
            foreach (var c in cards) ids.Add(c.Id);
            return string.Join(", ", ids);
        }

        static void Clear(RectTransform rt)
        {
            for (int i = rt.childCount - 1; i >= 0; i--) Destroy(rt.GetChild(i).gameObject);
        }
    }
}
