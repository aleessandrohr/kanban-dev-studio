using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Perfil da pessoa no quadro. Na campanha, mostra a capacidade da semana, a energia, a escala e as férias.
    /// </summary>
    public class DevMenu : Overlay
    {
        const float Width = 1300, Height = 900, Side = 56, CardW = 380, InfoX = Side + CardW + 40, InfoW = Width - InfoX - Side;

        const float CompactWidth = 1024, CompactHeight = 648, CompactSide = 32, CompactCard = 240;
        const float CompactInfoX = CompactSide + CompactCard + 32, CompactInfoW = CompactWidth - CompactInfoX - CompactSide;

        bool compact;
        GameState state;
        Developer dev;
        RectTransform content;
        Text heading, caption;
        Ui.UiButton rest;
        Action onClose;

        public static DevMenu Create(Transform parent, bool compact, Action onClose)
        {
            var go = new GameObject("DevMenu", typeof(RectTransform));
            var m = go.AddComponent<DevMenu>();
            m.onClose = onClose;
            m.compact = compact;
            m.Build(parent);
            return m;
        }

        void Build(Transform parent)
        {
            BuildFrame(parent, compact ? new Vector2(CompactWidth, CompactHeight) : new Vector2(Width, Height));
            DialogEscape.Bind(transform, onClose);
            float margin = compact ? CompactSide : Side;
            heading = Ui.Label("Heading", Panel, GameText.Get("pessoas.profile.team_title"), Theme.Display, compact ? 34 : 42, Theme.Text);
            heading.rectTransform.HBand(true, compact ? 20 : 24, compact ? 40 : 47, margin, margin);
            caption = Caption("", 30, margin);
            content = Ui.Rect("Content", Panel);

            rest = Ui.Button("DevRest", Panel, GameText.Get("pessoas.dev_menu.dar_folga_hoje"), Ui.ButtonStyle.Secondary, ToggleRest, compact ? 20 : 24);
            rest.Rect.Place(new Vector2(0, 0), new Vector2(compact ? CompactInfoX : InfoX, compact ? 24 : 36),
                compact ? new Vector2(240, 48) : new Vector2(340, 64));
            var close = Ui.Button("CloseDevMenu", Panel, GameText.Get("pessoas.dev_menu.voltar_ao_quadro"), Ui.ButtonStyle.Primary, onClose, compact ? 20 : 26);
            close.Rect.Place(new Vector2(1, 0), new Vector2(-margin, compact ? 24 : 36),
                compact ? new Vector2(240, 48) : new Vector2(340, 64));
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
            bool changed = state.UsesWeeklyAvailability ? state.SetVacation(dev.Id, dev.VacationStartsIn == 0) : state.SetRest(dev.Id, !dev.Resting);
            if (changed) Refresh();
        }

        void Refresh()
        {
            caption.text = (GameText.Get(state.IsWeekly ? "quadro.week.label" : "pessoas.dev_menu.dia") + " ") + state.Day.ToString("00");
            for (int i = content.childCount - 1; i >= 0; i--) Destroy(content.GetChild(i).gameObject);

            bool campaign = state.UsesWeeklyAvailability;
            heading.gameObject.SetActive(campaign);
            float margin = compact ? CompactSide : Side;
            caption.rectTransform.HBand(true, campaign ? 64 : 30, 20, margin, margin);
            content.Anchor(0, 0, 1, 1, 0, compact ? 88 : 120, 0, campaign ? 96 : 60);
            if (campaign) BuildWeekly();
            else
            {
                BuildCard();
                BuildToday();
                BuildBars();
                BuildTrait();
                BuildProfile();
                BuildAssign();
            }
            RefreshRest();
        }

        void BuildWeekly()
        {
            var card = state.Board.Find(dev.CardId);
            PeopleUi.TeamIdentity(content, dev.Def, CompactSide, CompactCard, 360, PortraitPose(card), compact: true);
            var summary = Ui.Rect("WeekSummary", content);
            summary.Place(new Vector2(0, 1), new Vector2(CompactInfoX, 0), new Vector2(CompactInfoW, 464));
            ProfileProduction.Build(summary, state.Team.ProductionThisWeek(dev), dev.Def, state.Team.Def, dev, state);

            var (status, color) = StatusFor(state, dev);
            const float recentWidth = 176;
            PeopleUi.Label(summary, status, Theme.Display, 28, color, 0, 272,
                dev.AbsentLastWeek ? CompactInfoW - recentWidth : CompactInfoW, 32).Shrink();
            if (dev.AbsentLastWeek)
                PeopleUi.Label(summary, GameText.Get("pessoas.availability.recent_history"),
                    Theme.MonoBold, 15, Theme.TextMuted, CompactInfoW - recentWidth, 272, recentWidth, 32).Shrink();

            const float energyWidth = 208;
            const float detailX = energyWidth + 24;
            if (!dev.IsFree && dev.VacationStartsIn > 0)
                PeopleUi.Label(summary, GameText.Get("pessoas.availability.vacation_next"),
                    Theme.Body, 18, Theme.Partial, detailX, 312, CompactInfoW - detailX, 24).Shrink();

            var energy = Ui.Rect("Energy", summary);
            energy.Place(new Vector2(0, 1), new Vector2(0, -312), new Vector2(energyWidth, 36));
            Ui.Label("EnergyLabel", energy, GameText.Get("pessoas.production.energy"), Theme.MonoBold, 16, Theme.Safety)
                .rectTransform.HBand(true, 0, 24);
            Ui.Label("EnergyValue", energy, GameText.Format("pessoas.production.energy_value", dev.Stamina),
                Theme.MonoBold, 18, Theme.Text, TextAnchor.MiddleRight).rectTransform.HBand(true, 0, 24);
            var track = Ui.Box("Track", energy, Theme.Rule).rectTransform;
            track.HBand(true, 28, 8);
            Ui.Box("Fill", track, WorkerView.StaminaColor(dev.Stamina)).rectTransform.Anchor(0, 0, dev.Stamina / 100f, 1);

            Ui.Box("CardRule", summary, Theme.Rule).rectTransform.HBand(true, 360, 1);
            PeopleUi.Label(summary, GameText.Get("pessoas.production.card"), Theme.MonoBold, 16, Theme.Safety, 0, 376, CompactInfoW, 24);
            if (card != null)
            {
                PeopleUi.Label(summary, card.Id + " · " + card.Title, Theme.Display, 24, Theme.Text, 0, 400, CompactInfoW, 40, true).Shrink();
                var column = state.Board.Columns[card.ColumnIndex];
                string detail = column.Title;
                if (card.IsBlocked || state.WaitsForDependency(card))
                    detail += " · " + GameText.Get("pessoas.production.blocked");
                else if (column.Kind == ColumnKind.Work)
                {
                    int weeks = state.EstimatedWeeksRemaining(card, column.WorkStage);
                    if (weeks > 0) detail += " · " + GameText.Format("pessoas.production.card_eta", weeks);
                }
                PeopleUi.Label(summary, detail, Theme.Body, 18, Theme.TextMuted, 0, 440, CompactInfoW, 24).Shrink();
            }
            else
            {
                PeopleUi.Label(summary, GameText.Get("pessoas.production.no_card"), Theme.Body, 20, Theme.Text, 0, 400, CompactInfoW, 24);
                if (state.Team.CanWorkThisTurn(dev))
                    PeopleUi.Label(summary, GameText.Get("pessoas.availability.assign"), Theme.Body, 18, Theme.TextMuted, 0, 424, CompactInfoW, 40, true).Shrink();
            }
        }

        Pose PortraitPose(Card card)
        {
            var usual = PeopleUi.PortraitPose(dev.Def.trait);
            if (dev.OnVacation) return usual;
            if (dev.IsTired) return Pose.Tired;
            if (card == null) return usual;
            if (card.Delayed || card.IsBlocked || state.WaitsForDependency(card)) return Pose.Stuck;
            var column = state.Board.Columns[card.ColumnIndex];
            return column.Kind == ColumnKind.Work && card.Remaining[column.WorkStage] <= 0 ? Pose.Happy : Pose.Work;
        }

        internal static (string, Color) StatusFor(GameState state, Developer dev)
        {
            if (!state.UsesWeeklyAvailability) return TodayText(state, dev);
            if (dev.OnVacation) return (GameText.Get("pessoas.availability.vacation_now"), Theme.Steel);
            if (dev.IsExhausted) return (GameText.Get("pessoas.availability.exhausted"), Theme.Error);
            if (dev.Absent || dev.HasPartialAbsence)
                return (GameText.Get(dev.HasPartialAbsence ? "pessoas.production.partial_absence" : "pessoas.production.absence"), Theme.Partial);
            if (!dev.IsFree) return (GameText.Get("pessoas.production.assigned"), Theme.Text);
            return TodayText(state, dev);
        }

        // ---- Cartão da pessoa (igual ao do escritório) ---------------------------------------------

        void BuildCard()
        {
            var d = dev.Def;
            var card = Ui.Box("Card", content, Theme.Paper).rectTransform;
            card.Place(new Vector2(0, 1), new Vector2(Side, -20), new Vector2(CardW, 560));
            Ui.Box("Stripe", card, Theme.Safety).rectTransform.HBand(true, 0, 8);
            PeopleUi.Portrait(card, d.appearance, 12, new Vector2(0, -28), d.skill);
            Ui.Label("Name", card, d.name, Theme.Display, 44, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.HBand(true, 300, 52, 12, 12);
            Ui.Label("Role", card, PeopleUi.Area(d.skill).ToUpperInvariant() + " · " + PeopleUi.Level(d.seniority).ToUpperInvariant(), Theme.MonoBold, 15, Theme.InkMuted,
                TextAnchor.MiddleCenter).rectTransform.HBand(true, 354, 22, 12, 12);
            Ui.Label("Salary", card, Theme.Money(state.Team.SalaryOf(dev)) + (" " + GameText.Get(state.IsWeekly ? "pessoas.salary.per_week" : "pessoas.dev_menu.hoje")) + (dev.Overtime ? (" " + GameText.Get("pessoas.dev_menu.hora_extra")) : ""), Theme.Body, 18, Theme.Ink, TextAnchor.MiddleCenter)
                .rectTransform.HBand(true, 388, 26, 12, 12);
            BuildXp(card);
            Ui.Label("Quote", card, Profiles.Of(d).ManiaQuote, Theme.Body, 16, Theme.InkMuted, TextAnchor.UpperCenter, wrap: true).rectTransform.HBand(true, 462, 90, 24, 24);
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
            string text = top ? GameText.Get("pessoas.dev_menu.nivel_maximo_da_carreira")
                : fill >= 1f ? GameText.Get("pessoas.dev_menu.pronto_p_promover_no_rh")
                : (GameText.Get("pessoas.dev_menu.xp") + " ") + xp + (" " + GameText.Get("pessoas.dev_menu.de") + " ") + need + " P/ " + PeopleUi.Level(Hiring.Next(d.seniority)).ToUpperInvariant();
            if (dev.XpEarned > 0) text += " · +" + dev.XpEarned + (" " + GameText.Get("pessoas.dev_menu.neste_projeto"));
            Ui.Label("Xp", card, text, Theme.MonoBold, 12, fill >= 1f ? Theme.Ok : Theme.InkMuted, TextAnchor.MiddleCenter).rectTransform.HBand(true, 436, 18, 12, 12);
        }

        // ---- Hoje -----------------------------------------------------------------------------------

        void BuildToday()
        {
            Label("TodayCaption", GameText.Get(state.IsWeekly ? "quadro.week.label" : "pessoas.dev_menu.hoje_2"), Theme.MonoBold, 13, Theme.Safety, 20, 18);
            var (text, color) = TodayText(state, dev);
            Label("Today", text, Theme.Display, 30, color, 42, 40);
            Label("Last", LastDayText(), Theme.Body, 18, Theme.TextMuted, 86, 50, true);
        }

        static (string, Color) TodayText(GameState state, Developer dev)
        {
            if (state.UsesWeeklyAvailability && dev.OnVacation) return (GameText.Get("pessoas.availability.vacation_now"), Theme.Steel);
            if (state.UsesWeeklyAvailability && dev.IsExhausted) return (GameText.Get("pessoas.availability.exhausted"), Theme.Error);
            if (state.UsesWeeklyAvailability && dev.VacationStartsIn > 0) return (GameText.Get("pessoas.availability.vacation_next"), Theme.Partial);
            if (state.UsesWeeklyAvailability && dev.NeedsVacation) return (GameText.Get("pessoas.availability.vacation_recommended"), Theme.Partial);
            if (dev.OnVacation) return ((GameText.Get("pessoas.dev_menu.de_ferias_ate_o_dia") + " ") + state.VacationEndDay(dev).ToString("00"), Theme.Steel);
            if (dev.Absent) return (GameText.Get("pessoas.dev_menu.faltou_hoje"), Theme.Error);
            if (dev.Resting) return (GameText.Get("pessoas.dev_menu.de_folga_hoje"), Theme.Ok);
            if (dev.Overtime) return (GameText.Get("pessoas.dev_menu.hora_extra_hoje_para_terminar"), Theme.Safety);
            if (dev.VacationStartsIn > 0) return ((GameText.Get("pessoas.dev_menu.trabalha_ferias_a_partir_do") + " ") + state.VacationStartDay(dev).ToString("00"), Theme.Partial);
            return (GameText.Get(state.IsWeekly ? "pessoas.availability.available" : "pessoas.dev_menu.trabalha_hoje"), Theme.Text);
        }

        string LastDayText()
        {
            if (state.IsWeekly)
                return dev.AbsentLastWeek ? GameText.Format("pessoas.availability.absence_details", dev.LastPoints)
                    : GameText.Format("pessoas.salary.weekly_status", dev.AssignedCount, state.Team.AssignmentLimit(dev), dev.LastPoints);
            if (dev.LastCardId == null) return GameText.Get("pessoas.dev_menu.no_ultimo_dia_nao_trabalhou") + (state.Team.IsAuto(state.Team.HomeColumn(dev, state.Board)) ? (" " + GameText.Get("pessoas.dev_menu.ao_encerrar_o_dia_a")) : (" " + GameText.Get("pessoas.dev_menu.escolha_o_cartao_abaixo")));

            var card = state.Board.Find(dev.LastCardId);
            string title = card != null ? " · " + card.Title : "";
            return (GameText.Get("pessoas.dev_menu.no_ultimo_dia_trabalhou_em") + " ") + dev.LastCardId + title + (" " + GameText.Get("pessoas.dev_menu.e_rendeu") + " ") + dev.LastPoints + (" " + GameText.Get("pessoas.dev_menu.pontos_um_dia_de_trabalho") + " ") + state.Team.Def.pointsPerDay + ").";
        }

        // ---- Energia e pontos ------------------------------------------------------------------------

        void BuildBars()
        {
            var team = state.Team;
            Label("WellCaption", GameText.Get("pessoas.dev_menu.energy_caption"), Theme.MonoBold, 13, Theme.Safety, 150, 18);
            Bar("Stamina", GameText.Get("pessoas.dev_menu.stamina"), dev.Stamina, WorkerView.StaminaColor(dev.Stamina), 176);
            bool unavailable = state.UsesWeeklyAvailability && !team.CanWorkThisTurn(dev);
            Label("PerformanceWhy", GameText.Get(unavailable ? "pessoas.availability.no_output" : "pessoas.availability.output_factors"), Theme.Mono, 14, Theme.TextMuted, 240, 20)
                .rectTransform.sizeDelta = new Vector2(InfoW - 220, 20);

            int performance = unavailable ? 0 : team.PerformancePercentOf(dev);
            int points = unavailable ? 0 : team.PointsPerDayOf(dev) * (state.IsWeekly ? GameState.WorkUnitsPerWeek : 1);
            var box = Ui.Box("Performance", content, Theme.PanelRaised).rectTransform;
            box.Place(new Vector2(1, 1), new Vector2(-Side, -170), new Vector2(200, 82));
            Ui.Label("Caption", box, GameText.Get(state.IsWeekly ? "pessoas.dev_menu.points_week" : "pessoas.dev_menu.points_day"), Theme.MonoBold, 12, Theme.TextMuted, TextAnchor.MiddleCenter).rectTransform.HBand(true, 8, 16);
            Ui.Label("Value", box, points.ToString(), Theme.Display, 44, performance >= 80 ? Theme.Ok : performance >= 60 ? Theme.Text : Theme.Partial, TextAnchor.MiddleCenter)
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
            Label("TraitCaption", GameText.Get("pessoas.dev_menu.traco"), Theme.MonoBold, 13, Theme.Safety, 262, 18);
            var box = Ui.Box("Trait", content, Theme.PanelRaised).rectTransform;
            box.Place(new Vector2(0, 1), new Vector2(InfoX, -286), new Vector2(InfoW, 80));
            Ui.Box("Mark", box, Theme.Safety).rectTransform.VBand(true, 0, 6);
            PeopleUi.Label(box, t.Name.ToUpperInvariant(), Theme.Display, 26, Theme.Text, 22, 8, InfoW - 40, 32);
            PeopleUi.Label(box, t.Detail, Theme.Body, 15, Theme.TextMuted, 22, 42, InfoW - 40, 36, true);
        }

        void BuildProfile()
        {
            var team = state.Team;
            var level = team.LevelOf(dev);
            Label("ProfileCaption", GameText.Get("pessoas.dev_menu.no_quadro"), Theme.MonoBold, 13, Theme.Safety, 386, 18);
            string ai = dev.UsingAi ? (" " + GameText.Get("pessoas.dev_menu.trabalha_com_a_ia_do")) : "";
            string profile = state.IsWeekly
                ? GameText.Format("pessoas.availability.profile", level.output * GameState.WorkUnitsPerWeek)
                : (GameText.Get("pessoas.dev_menu.rende") + " ") + level.output + (" " + GameText.Get("pessoas.dev_menu.pontos_por_dia_no_nivel") + " ") + PeopleUi.Level(dev.Def.seniority).ToLowerInvariant() + (GameText.Get("pessoas.dev_menu.vezes_o_rendimento_de_hoje") + " ") +
                GameText.Get("pessoas.dev_menu.hard_tasks") + ai;
            Label("Numbers", profile, Theme.Body, 18, Theme.Text, 410, 80, true);
            Label("Advice", Advice(), Theme.Body, 18, Theme.Safety, 496, 60, true);
        }

        // ---- Cartão da pessoa na escala manual (ADR-0068) ---------------------------------------------

        /// <summary>
        /// Onde a pessoa está (ajustes, parte 6). A atribuição saiu do perfil: quem escolhe a pessoa é o avatar no próprio
        /// cartão, como no Trello e no Linear.
        /// </summary>
        void BuildAssign()
        {
            var card = state.Board.Find(dev.CardId);
            string where = card == null ? GameText.Get("pessoas.dev_menu.livre_agora") : (GameText.Get("pessoas.dev_menu.em") + " ") + card.Id + ", \"" + card.Title + (GameText.Get("pessoas.dev_menu.em_2") + " ") + state.Board.Columns[card.ColumnIndex].Title + ".";
            Label("AssignCaption", GameText.Get("pessoas.dev_menu.cartao"), Theme.MonoBold, 13, Theme.Safety, 566, 18);
            Label("AssignWhere", where, Theme.Body, 18, Theme.Text, 590, 26, true);
            Label("AssignHow", GameText.Get(state.IsWeekly ? "pessoas.availability.assign" : "pessoas.dev_menu.para_escolher_o_cartao_clique"), Theme.Body, 16, Theme.TextMuted, 620, 40, true);
        }

        string Advice()
        {
            if (dev.OnVacation || dev.Absent) return "";
            if (dev.IsExhausted) return GameText.Get(state.UsesWeeklyAvailability ? "pessoas.availability.exhausted_advice" : "pessoas.dev_menu.exausto_rende_pouco_e_erra");
            if (state.UsesWeeklyAvailability && dev.IsTired) return GameText.Get("pessoas.availability.tired_advice");
            if (dev.Overtime) return GameText.Get("pessoas.dev_menu.hora_extra_cansa_o_quadruplo");
            if (dev.IsTired) return GameText.Get("pessoas.dev_menu.cansado_se_nao_houver_cartao");
            return "";
        }

        void RefreshRest()
        {
            if (state.UsesWeeklyAvailability)
            {
                rest.Label.text = GameText.Get(dev.VacationStartsIn > 0 ? "pessoas.availability.cancel_vacation" : "pessoas.availability.schedule_vacation");
                rest.Button.interactable = state.CanSetVacation(dev);
                return;
            }
            rest.Label.text = dev.Resting ? GameText.Get("pessoas.dev_menu.cancelar_folga") : GameText.Get("pessoas.dev_menu.dar_folga_hoje");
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
