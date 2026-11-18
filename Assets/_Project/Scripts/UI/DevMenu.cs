using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Perfil da pessoa no quadro (ADR-0063), no mesmo desenho do perfil do escritório: retrato, área e nível, o traço,
    /// stamina e moral em barras e o rendimento que sai dos dois, o que fez no último dia, a folga e, na escala manual
    /// (ADR-0068), o cartão em que a pessoa trabalha.
    /// Hora extra, falta e férias acontecem sozinhas.
    /// </summary>
    public class DevMenu : Overlay
    {
        const float Width = 1300, Height = 900, Side = 56, CardW = 380, InfoX = Side + CardW + 40, InfoW = Width - InfoX - Side;

        GameState state;
        Developer dev;
        RectTransform content;
        Text caption;
        Ui.UiButton rest;
        Action onClose;

        public static DevMenu Create(Transform parent, Action onClose)
        {
            var go = new GameObject("DevMenu", typeof(RectTransform));
            var m = go.AddComponent<DevMenu>();
            m.onClose = onClose;
            m.Build(parent);
            return m;
        }

        void Build(Transform parent)
        {
            BuildFrame(parent, new Vector2(Width, Height));
            caption = Caption("", 30);
            content = Ui.Rect("Content", Panel);
            content.Anchor(0, 0, 1, 1, 0, 120, 0, 60);

            rest = Ui.Button("DevRest", Panel, "DAR FOLGA HOJE", Ui.ButtonStyle.Secondary, ToggleRest, 24);
            rest.Rect.Place(new Vector2(0, 0), new Vector2(InfoX, 36), new Vector2(340, 64));
            var close = Ui.Button("CloseDevMenu", Panel, "VOLTAR AO QUADRO", Ui.ButtonStyle.Primary, () => onClose?.Invoke(), 26);
            close.Rect.Place(new Vector2(1, 0), new Vector2(-Side, 36), new Vector2(340, 64));
        }

        public void ShowFor(GameState s, Developer d)
        {
            state = s;
            dev = d;
            Refresh();
            Show();
        }

        void ToggleRest()
        {
            if (state.SetRest(dev.Id, !dev.Resting)) Refresh();
        }

        void Refresh()
        {
            caption.text = "DIA " + state.Day.ToString("00") + " · EQUIPE: MORAL " + state.Team.Morale + " · RENDIMENTO " + state.Team.PerformancePercent + "%";
            for (int i = content.childCount - 1; i >= 0; i--) Destroy(content.GetChild(i).gameObject);

            BuildCard();
            BuildToday();
            BuildBars();
            BuildTrait();
            BuildProfile();
            BuildAssign();
            RefreshRest();
        }

        // ---- Cartão da pessoa (igual ao do escritório) ---------------------------------------------

        void BuildCard()
        {
            var d = dev.Def;
            var card = Ui.Box("Card", content, Theme.Paper).rectTransform;
            card.Place(new Vector2(0, 1), new Vector2(Side, -20), new Vector2(CardW, 560));
            Ui.Box("Stripe", card, Theme.Safety).rectTransform.HBand(true, 0, 8);
            PeopleUi.Portrait(card, d.appearance, 12, new Vector2(0, -28));
            Ui.Label("Name", card, d.name, Theme.Display, 44, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.HBand(true, 300, 52, 12, 12);
            Ui.Label("Role", card, PeopleUi.Area(d.skill).ToUpperInvariant() + " · " + PeopleUi.Level(d.seniority).ToUpperInvariant(), Theme.MonoBold, 15, Theme.InkMuted,
                TextAnchor.MiddleCenter).rectTransform.HBand(true, 354, 22, 12, 12);
            Ui.Label("Salary", card, Theme.Money(state.Team.SalaryOf(dev)) + " hoje" + (dev.Overtime ? " (hora extra)" : ""), Theme.Body, 18, Theme.Ink, TextAnchor.MiddleCenter)
                .rectTransform.HBand(true, 388, 26, 12, 12);
            BuildXp(card);
            Ui.Label("Quote", card, Profiles.Of(d).Quote, Theme.Body, 16, Theme.InkMuted, TextAnchor.UpperCenter, wrap: true).rectTransform.HBand(true, 462, 90, 24, 24);
        }

        /// <summary>Barra de XP (ADR-0065): a carreira mais o que a pessoa já ganhou neste projeto.</summary>
        void BuildXp(RectTransform card)
        {
            var d = dev.Def;
            bool top = d.seniority == Seniority.TechLead;
            int need = Hiring.XpToPromote(d.seniority);
            int xp = d.xp + dev.XpEarned;
            var track = Ui.Box("XpTrack", card, new Color(Theme.Ink.r, Theme.Ink.g, Theme.Ink.b, 0.18f)).rectTransform;
            track.HBand(true, 422, 10, 40, 40);
            float fill = top ? 1f : Mathf.Clamp01(xp / (float)need);
            Ui.Box("Fill", track, fill >= 1f ? Theme.Ok : Theme.Safety).rectTransform.Anchor(0, 0, Mathf.Max(0.02f, fill), 1);
            string text = top ? "NÍVEL MÁXIMO DA CARREIRA"
                : fill >= 1f ? "PRONTO P/ PROMOVER NO RH"
                : "XP " + xp + " DE " + need + " P/ " + PeopleUi.Level(Hiring.Next(d.seniority)).ToUpperInvariant();
            if (dev.XpEarned > 0) text += " · +" + dev.XpEarned + " NESTE PROJETO";
            Ui.Label("Xp", card, text, Theme.MonoBold, 12, fill >= 1f ? Theme.Ok : Theme.InkMuted, TextAnchor.MiddleCenter).rectTransform.HBand(true, 436, 18, 12, 12);
        }

        // ---- Hoje -----------------------------------------------------------------------------------

        void BuildToday()
        {
            Label("TodayCaption", "HOJE", Theme.MonoBold, 13, Theme.Safety, 20, 18);
            var (text, color) = TodayText();
            Label("Today", text, Theme.Display, 30, color, 42, 40);
            Label("Last", LastDayText(), Theme.Body, 18, Theme.TextMuted, 86, 50, true);
        }

        (string, Color) TodayText()
        {
            if (dev.OnVacation) return ("DE FÉRIAS ATÉ O DIA " + state.VacationEndDay(dev).ToString("00"), Theme.Steel);
            if (dev.Absent) return ("FALTOU HOJE", Theme.Error);
            if (dev.Resting) return ("DE FOLGA HOJE", Theme.Ok);
            if (dev.Overtime) return ("HORA EXTRA HOJE PARA TERMINAR O ATRASO", Theme.Safety);
            if (dev.VacationStartsIn > 0) return ("TRABALHA · FÉRIAS A PARTIR DO DIA " + state.VacationStartDay(dev).ToString("00"), Theme.Partial);
            return ("TRABALHA HOJE", Theme.Text);
        }

        string LastDayText()
        {
            if (dev.LastCardId == null) return "No último dia não trabalhou em cartão." + (state.Team.IsAuto(state.Team.HomeColumn(dev, state.Board)) ? " Ao encerrar o dia, a equipe decide quem pega cada um." : " Escolha o cartão abaixo.");

            var card = state.Board.Find(dev.LastCardId);
            string title = card != null ? " · " + card.Title : "";
            return "No último dia trabalhou em " + dev.LastCardId + title + " e rendeu " + dev.LastPoints + " pontos (um dia de trabalho são " + state.Team.Def.pointsPerDay + ").";
        }

        // ---- Stamina, moral e rendimento ------------------------------------------------------------

        void BuildBars()
        {
            var team = state.Team;
            Label("WellCaption", "ENERGIA E FELICIDADE", Theme.MonoBold, 13, Theme.Safety, 150, 18);
            Bar("Stamina", "STAMINA", dev.Stamina, WorkerView.StaminaColor(dev.Stamina), 176);
            Bar("Morale", "MORAL", dev.Morale, WorkerView.MoraleColor(dev.Morale), 214);
            Label("PerformanceWhy", "Rendimento = média de stamina e moral: (" + dev.Stamina + " + " + dev.Morale + ") ÷ 2.", Theme.Mono, 14, Theme.TextMuted, 240, 20)
                .rectTransform.sizeDelta = new Vector2(InfoW - 220, 20);

            int performance = team.PerformancePercentOf(dev);
            var box = Ui.Box("Performance", content, Theme.PanelRaised).rectTransform;
            box.Place(new Vector2(1, 1), new Vector2(-Side, -170), new Vector2(200, 82));
            Ui.Label("Caption", box, "RENDIMENTO", Theme.MonoBold, 12, Theme.TextMuted, TextAnchor.MiddleCenter).rectTransform.HBand(true, 8, 16);
            Ui.Label("Value", box, performance + "%", Theme.Display, 44, performance >= 80 ? Theme.Ok : performance >= 60 ? Theme.Text : Theme.Partial, TextAnchor.MiddleCenter)
                .rectTransform.HBand(true, 26, 50);
        }

        void Bar(string name, string label, int value, Color color, float y)
        {
            float barW = InfoW - 200 - 190;
            Label(name + "Label", label + " " + value, Theme.MonoBold, 16, Theme.Text, y, 24).rectTransform.sizeDelta = new Vector2(150, 24);
            var bg = Ui.Box(name, content, Theme.Rule).rectTransform;
            bg.Place(new Vector2(0, 1), new Vector2(InfoX + 150, -y - 6), new Vector2(barW, 12));
            Ui.Box("Fill", bg, color).rectTransform.Anchor(0, 0, Mathf.Clamp01(value / 100f), 1);
        }

        // ---- Traço e números do perfil ---------------------------------------------------------------

        void BuildTrait()
        {
            var t = Traits.Get(dev.Def.trait);
            Label("TraitCaption", "TRAÇO", Theme.MonoBold, 13, Theme.Safety, 262, 18);
            var box = Ui.Box("Trait", content, Theme.PanelRaised).rectTransform;
            box.Place(new Vector2(0, 1), new Vector2(InfoX, -286), new Vector2(InfoW, 80));
            Ui.Box("Mark", box, Theme.Safety).rectTransform.VBand(true, 0, 6);
            PeopleUi.Label(box, t.Name.ToUpperInvariant(), Theme.Display, 26, Theme.Text, 22, 8, InfoW - 40, 32);
            PeopleUi.Label(box, t.Detail, Theme.Body, 16, Theme.TextMuted, 22, 44, InfoW - 40, 30);
        }

        void BuildProfile()
        {
            var team = state.Team;
            var level = team.LevelOf(dev);
            Label("ProfileCaption", "NO QUADRO", Theme.MonoBold, 13, Theme.Safety, 386, 18);
            string ai = dev.UsingAi ? " Trabalha com a IA do plano da empresa." : "";
            Label("Numbers",
                "Rende " + level.output + " pontos por dia no nível " + PeopleUi.Level(dev.Def.seniority).ToLowerInvariant() + ", vezes o rendimento de hoje. " +
                "Dá conta de cartões até complexidade " + level.maxComplexity + "; acima disso rende metade e erra o dobro. Risco de bug ×" + level.bugModifier.ToString("0.0") + "." + ai,
                Theme.Body, 18, Theme.Text, 410, 80, true);
            Label("Advice", Advice(), Theme.Body, 18, Theme.Safety, 496, 60, true);
        }

        // ---- Cartão da pessoa na escala manual (ADR-0068) ---------------------------------------------

        /// <summary>
        /// Escolher o cartão: na escala manual, um botão por cartão em que a pessoa pode entrar (o atual primeiro, para
        /// tirar); na automática, só diz que o jogo decide. Trocar de cartão começado custa a troca de contexto.
        /// </summary>
        void BuildAssign()
        {
            var team = state.Team;
            var home = team.HomeColumn(dev, state.Board);
            bool manual = home != null && !team.IsAuto(home);
            Label("AssignCaption", manual ? "CARTÃO · ESCALA MANUAL" : "CARTÃO · ESCALA AUTOMÁTICA", Theme.MonoBold, 13, Theme.Safety, 566, 18);
            if (!manual)
            {
                Label("AssignAuto", "Nesta área a escala é automática: ao encerrar o dia, o jogo põe cada pessoa livre no cartão que mais precisa.",
                    Theme.Body, 18, Theme.TextMuted, 590, 50, true);
                return;
            }
            if (!dev.WorksToday)
            {
                Label("AssignAway", "Não trabalha hoje: escolha o cartão de quem está no escritório.", Theme.Body, 18, Theme.TextMuted, 590, 50, true);
                return;
            }

            var cards = team.AssignableFor(dev, state.Board);
            if (cards.Count == 0)
            {
                Label("AssignNone", "Nenhum cartão para " + dev.Name + " agora. Puxe um cartão para uma coluna desta área.", Theme.Body, 18, Theme.TextMuted, 590, 50, true);
                return;
            }

            const int PerRow = 3;
            float w = (InfoW - (PerRow - 1) * 10) / PerRow;
            for (int i = 0; i < cards.Count && i < 6; i++)
            {
                var card = cards[i];
                var col = state.Board.Columns[card.ColumnIndex];
                bool current = dev.CardId == card.Id;
                int people = team.On(card).Count;
                string text = (current ? "EM " : "") + card.Id + " · " + col.Def.shortTitle.ToUpperInvariant() + " · " + card.Remaining[col.WorkStage] + "D" +
                              (current ? " · TIRAR" : people > 0 ? " · PAR" : "");
                var b = Ui.Button("Assign" + card.Id, content, text, current ? Ui.ButtonStyle.Primary : Ui.ButtonStyle.Secondary, () => Choose(card), 14);
                b.Rect.Place(new Vector2(0, 1), new Vector2(InfoX + i % PerRow * (w + 10), -592 - i / PerRow * 52), new Vector2(w, 44));
            }
            Label("AssignWhy", dev.SwitchedContext ? "Trocou de cartão no meio da etapa: amanhã rende menos (troca de contexto)."
                : "Até 2 pessoas por cartão. Sair de um cartão começado custa rendimento no dia seguinte.", Theme.Mono, 13, Theme.TextMuted, 700, 20);
        }

        void Choose(Card card)
        {
            bool ok = dev.CardId == card.Id ? state.Unassign(dev.Id) : state.Assign(dev.Id, card.Id);
            Core.SynthAudioService.Instance.Play(ok ? Core.Sfx.Click : Core.Sfx.Error);
            Refresh();
        }

        string Advice()
        {
            if (dev.OnVacation || dev.Absent) return "";
            if (dev.IsExhausted) return "Exausto: rende pouco e erra mais. Uma folga hoje recupera bastante.";
            if (dev.IsUnhappy) return "Moral baixa: rende menos, erra mais e pode faltar. Folga e etapas terminadas sem atraso animam.";
            if (dev.Overtime) return "Hora extra cansa o quádruplo, custa 50% a mais e baixa a moral. Ela acontece quando o cartão atrasa.";
            if (dev.IsTired) return "Cansado: se não houver cartão urgente, uma folga devolve a energia.";
            return "";
        }

        void RefreshRest()
        {
            rest.Label.text = dev.Resting ? "CANCELAR FOLGA" : "DAR FOLGA HOJE";
            rest.Button.interactable = state.CanAct && !dev.OnVacation && !dev.Absent;
        }

        Text Label(string name, string text, Font font, int size, Color color, float y, float h, bool wrap = false)
        {
            var t = PeopleUi.Label(content, text, font, size, color, InfoX, y, InfoW, h, wrap);
            t.name = name;
            return t;
        }
    }
}
