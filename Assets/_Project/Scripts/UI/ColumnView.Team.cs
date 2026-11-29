using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    // Modo com equipe (ADR-0030, ADR-0031): a faixa da coluna mostra as pessoas reais, não as vagas de WIP.
    public partial class ColumnView
    {
        RectTransform crewStrip;
        Image staffEdge;
        TeamState team;
        Board board;
        GameState crewState;
        Action<Developer> developerClicked;
        Action<WorkerView, Developer> developerHovered;
        readonly List<string> shownIds = new List<string>();

        /// <summary>Liga a faixa da equipe ao modelo: quem está em cartão desta coluna, ou livre e desta área.</summary>
        /// <param name="onStaffToggle">Clique no botão Manual/Automático da coluna (ADR-0068).</param>
        public void UseTeam(GameState state, Action<Developer> onClick, Action<Column> onStaffToggle, Action<WorkerView, Developer> onHover)
        {
            crewState = state;
            team = state.Team;
            board = state.Board;
            developerClicked = onClick;
            developerHovered = onHover;
            staffToggled = onStaffToggle;
            ClearWorkers();
            BuildStaffToggle();
        }

        // ---- Escala manual ou automática (ADR-0068) ----------------------------------------------

        Action<Column> staffToggled;
        Ui.UiButton staffToggle;

        /// <summary>Botão no canto da faixa da equipe: "MANUAL" (amarelo se dá para trocar, apagado sem a melhoria) ou "AUTO".</summary>
        void BuildStaffToggle()
        {
            if (crewStrip == null || staffToggle != null) return;

            staffToggle = Ui.Button("StaffMode" + Column.Id, crewStrip, "", Ui.ButtonStyle.Ghost, () => staffToggled?.Invoke(Column), 11);
            staffToggle.Rect.Place(new Vector2(1, 1), new Vector2(-4, -2), new Vector2(84, 24));
            staffToggle.Rect.SetAsLastSibling();
        }

        void RefreshStaffToggle()
        {
            if (staffToggle == null) return;

            var role = TeamState.RoleOf(Column);
            bool auto = team.IsAuto(role), can = team.CanAutomate(role);
            // Curto para caber na coluna estreita; o clique explica o modo e onde está a melhoria.
            staffToggle.Label.text = auto ? GameText.Get("quadro.column_view_team.auto") : GameText.Get("quadro.column_view_team.manual");
            staffToggle.Label.color = auto ? Theme.Ok : can ? Theme.Safety : Theme.TextMuted;
            staffToggle.Rect.SetAsLastSibling();
        }

        void SyncTeamCrew()
        {
            if (crewStrip == null) return;

            var shown = team.Members.FindAll(IsShownHere);
            if (!IsSameList(shown)) RebuildTeamSlots(shown);

            RefreshStaffToggle();
            for (int i = 0; i < shown.Count; i++)
                ShowDeveloper(workers[i], shown[i]);
        }

        public Developer DeveloperAt(Vector2 screen, Camera cam)
        {
            for (int i = 0; i < shownIds.Count; i++)
                if (RectTransformUtility.RectangleContainsScreenPoint(workers[i].Rect, screen, cam))
                    return team.Find(shownIds[i]);
            return null;
        }

        public void RefreshStaffTargets(GameState state, Card card)
        {
            if (team == null) return;
            bool relevant = card != null && state.Board.Columns[card.ColumnIndex] == Column;
            if (relevant && staffEdge == null)
            {
                staffEdge = Ui.Box("StaffEdge", crewStrip, Theme.Safety);
                staffEdge.rectTransform.HBand(true, 0, 2);
            }
            if (staffEdge != null) staffEdge.gameObject.SetActive(relevant);
            for (int i = 0; i < shownIds.Count; i++)
            {
                var dev = team.Find(shownIds[i]);
                var worker = workers[i];
                ShowDeveloper(worker, dev);
                var option = relevant ? state.WeeklyStaffOption(card, dev) : AssignOption.Unavailable;
                bool eligible = option == AssignOption.Free || option == AssignOption.Replace;
                worker.SetStaffCue(relevant ? BoardView.StaffOptionText(option) : null, eligible, option == AssignOption.OnCard);
            }
        }

        public void HoverStaff(Developer hovered)
        {
            for (int i = 0; i < shownIds.Count; i++)
                workers[i].HoverStaff(hovered?.Id == shownIds[i]);
        }

        public void ConfirmStaff(Developer dev)
        {
            int index = shownIds.IndexOf(dev.Id);
            if (index < 0) return;
            workers[index].Pulse();
            workers[index].FloatText(GameText.Get("quadro.staff.confirmed"), Theme.Ok, size: 13);
        }

        /// <summary>Cada pessoa fica sempre na coluna da própria área (ADR-0063): ninguém troca de área.</summary>
        bool IsShownHere(Developer d) => team.HomeColumn(d, board) == Column;

        bool IsSameList(List<Developer> shown)
        {
            if (shown.Count != shownIds.Count) return false;

            RefreshStaffToggle();
            for (int i = 0; i < shown.Count; i++)
                if (shown[i].Id != shownIds[i]) return false;
            return true;
        }

        void RebuildTeamSlots(List<Developer> shown)
        {
            ClearWorkers();
            int n = Mathf.Max(1, shown.Count);
            RefreshStaffToggle();
            for (int i = 0; i < shown.Count; i++)
            {
                var dev = shown[i];
                var slot = Ui.Rect("Slot" + i, crewStrip);
                slot.Anchor(i / (float)n, 0, (i + 1) / (float)n, 1);
                bool compact = team.Def.weekly && n >= 4;
                var w = WorkerView.Create(slot, dev.Def.appearance, compact ? (n >= 6 ? 2 : 3) : 4, true, dev.Def.skill);
                if (compact)
                {
                    float height = w.Rect.sizeDelta.y;
                    w.Rect.anchorMin = Vector2.zero;
                    w.Rect.anchorMax = Vector2.right;
                    w.Rect.offsetMin = new Vector2(2, 2);
                    w.Rect.offsetMax = new Vector2(-2, height + 2);
                    w.FitLabelsToSlot();
                }
                else w.Rect.Place(new Vector2(0.5f, 0), new Vector2(0, 2), w.Rect.sizeDelta);
                w.SetClickable(true);
                w.Clicked += () => developerClicked?.Invoke(dev);
                w.Hovered += (worker, over) => developerHovered?.Invoke(worker, over ? dev : null);
                workers.Add(w);
                shownIds.Add(dev.Id);
            }
        }

        /// <summary>
        /// Fim do dia (ADR-0065): "+XP" sobe da cabeça de quem concluiu etapa, e quem ficou pronto para promover
        /// ganha o aviso dourado. Devolve se alguém daqui ficou pronto (para o som).
        /// </summary>
        public bool ShowXp(DayReport report)
        {
            if (team == null) return false;

            bool ready = false;
            for (int i = 0; i < workers.Count && i < shownIds.Count; i++)
            {
                int xp = 0;
                foreach (var g in report.Xp)
                    if (g.Developer.Id == shownIds[i]) xp += g.Amount;
                if (xp > 0) workers[i].FloatText("+" + xp + (" " + GameText.Get("quadro.column_view_team.xp")), Theme.Safety, i * 0.12f);
                // Promover só existe na campanha (RH do escritório).
                if (GameSession.OfficeRun && report.ReadyToPromote.Exists(d => d.Id == shownIds[i]))
                {
                    workers[i].FloatText(GameText.Get("quadro.column_view_team.pronto_p_promover"), Theme.Ok, 1.2f + i * 0.12f, 13);
                    ready = true;
                }
            }
            return ready;
        }

        void ClearWorkers()
        {
            foreach (var w in workers) Destroy(w.transform.parent.gameObject);
            workers.Clear();
            shownIds.Clear();
        }

        /// <summary>
        /// Nome, a barra de energia e o estado da pessoa (ADR-0063). O cartão não aparece: quem pega cada um o jogo decide
        /// ao encerrar o dia, e o perfil conta o que a pessoa fez.
        /// </summary>
        void ShowDeveloper(WorkerView w, Developer d)
        {
            w.SetName(d.Name + " · " + SeniorityTag(d.Def.seniority));
            w.SetSelected(false);
            w.SetWellbeing(d.Stamina);

            w.AllowAmbientCoffee(crewState.UsesWeeklyAvailability && team.CanWorkThisTurn(d));
            if (crewState.UsesWeeklyAvailability && d.IsExhausted && !d.OnVacation)
            {
                w.Set(Pose.Tired, GameText.Get("crew.exhausted"), Theme.Error);
                return;
            }
            if (crewState.UsesWeeklyAvailability && !d.OnVacation && !d.Absent && !Column.Stopped)
            {
                ShowWeeklyDeveloper(w, d);
                return;
            }

            if (d.OnVacation) w.Set(Pose.Absent, GameText.Get("quadro.column_view_team.ferias"), Theme.Steel);
            else if (d.Absent) w.Set(Pose.Absent, GameText.Get("quadro.column_view_team.faltou"), Theme.Error);
            else if (d.Resting) w.Set(Pose.Idle, GameText.Get("quadro.column_view_team.folga"), Theme.Ok);
            else if (Column.Stopped) w.Set(Pose.Stuck, GameText.Get("quadro.column_view_team.sem_ambiente"), Theme.Error);
            else if (d.Overtime) w.Set(WorkPose(d), LastWork(d, GameText.Get("quadro.column_view_team.hora_extra")), Theme.Safety);
            // Exausto (abaixo de 25) troca a pose (ADR-0033); cansado só mostra o aviso no texto.
            else if (d.IsTired) w.Set(d.IsExhausted ? Pose.Tired : WorkPose(d), LastWork(d, GameText.Get(d.IsExhausted ? "crew.exhausted" : "crew.tired")), Theme.Partial);
            else if (d.VacationStartsIn > 0) w.Set(WorkPose(d), (GameText.Get("quadro.column_view_team.ferias_em") + " ") + d.VacationStartsIn + (team.Def.weekly ? " " + GameText.Get("quadro.week.unit_plural") : " D"), Theme.Partial);
            // Escala manual (ADR-0068): quem está livre fica em destaque, esperando o jogador escolher o cartão.
            else if (d.IsFree && !team.IsAuto(Column)) w.Set(Pose.Idle, GameText.Get("quadro.column_view_team.livre_atribuir"), Theme.Safety);
            else if (team.Def.weekly && !d.IsFree) w.Set(WorkPose(d), WeekPoints(d), Theme.Text);
            else if (!d.IsFree && !team.IsAuto(Column)) w.Set(WorkPose(d), (GameText.Get("quadro.column_view_team.em") + " ") + d.CardId + " · " + DayPoints(d), Theme.Text);
            else if (team.Def.weekly && shownIds.Count >= 4) w.Set(Pose.Idle, GameText.Get("quadro.week.crew_free"), Theme.TextMuted);
            else if (d.LastCardId != null) w.Set(WorkPose(d), LastWork(d, DayPoints(d)), Theme.Text);
            else w.Set(Pose.Idle, (GameText.Get("quadro.column_view_team.sem_cartao") + " ") + DayPoints(d), Theme.TextMuted);
        }

        /// <summary>Beta.76: os pontos que a pessoa rende na semana, no lugar da porcentagem e da contagem de cartões.</summary>
        string WeekPoints(Developer d) => GameText.Format("quadro.crew.points_week", crewState.UsesWeeklyAvailability
            ? team.ProductionThisWeek(d).Total : team.PointsPerDayOf(d) * GameState.WorkUnitsPerWeek);

        string DayPoints(Developer d) => GameText.Format("quadro.crew.points_day", team.PointsPerDayOf(d));

        void ShowWeeklyDeveloper(WorkerView w, Developer d)
        {
            var assigned = Column.Cards.FindAll(card => d.HasCard(card.Id));
            bool active = assigned.Exists(card => !card.IsBlocked && !crewState.WaitsForDependency(card)
                && card.Remaining[Column.WorkStage] > 0);
            if (d.HasPartialAbsence)
            {
                w.Set(active ? WorkPose(d) : Pose.Idle, GameText.Get("pessoas.production.partial_absence"), Theme.Partial);
                return;
            }
            if (d.AbsentLastWeek && d.VacationStartsIn == 0)
            {
                w.Set(active ? WorkPose(d) : Pose.Idle, GameText.Get("pessoas.availability.absence_short"), Theme.Partial);
                return;
            }
            if (d.NeedsVacation)
            {
                w.Set(active ? WorkPose(d) : Pose.Tired, GameText.Get("pessoas.availability.vacation_recommended"), Theme.Partial);
                return;
            }
            if (!active && assigned.Count > 0)
            {
                bool blocked = assigned.Exists(card => card.IsBlocked || crewState.WaitsForDependency(card));
                w.Set(blocked ? Pose.Stuck : Pose.Happy,
                    GameText.Get(blocked ? "quadro.availability.blocked" : "quadro.availability.ready"), Theme.Partial);
                return;
            }

            var pose = active ? WorkPose(d) : Pose.Idle;
            if (d.VacationStartsIn > 0) w.Set(pose, GameText.Get("pessoas.availability.vacation_next"), Theme.Partial);
            else if (d.IsTired) w.Set(pose, GameText.Get(d.IsExhausted ? "crew.exhausted" : "crew.tired"), Theme.Partial);
            else if (active) w.Set(pose, WeekPoints(d), Theme.Text);
            else w.Set(pose, GameText.Get("quadro.column_view_team.livre_atribuir"), Theme.Safety);
        }

        /// <summary>O que a pessoa fez no último dia (ADR-0063): cartão e pontos, seguido do estado.</summary>
        static string LastWork(Developer d, string state) =>
            d.LastCardId == null ? state : d.LastCardId + " +" + d.LastPoints + " · " + state;

        /// <summary>Quem trabalha com IA ganha a tela cor de aço (ADR-0037).</summary>
        static Pose WorkPose(Developer d) => d.UsingAi ? Pose.AiWork : Pose.Work;


        /// <summary>
        /// Rosto no cartão: quem está nele agora (ADR-0068, ADR-0069). Na escala manual, quem o jogador pôs; na automática,
        /// quem a escala pôs ao o cartão chegar. Some quando o cartão muda de etapa.
        /// </summary>
        int TeamMemberOf(Card card)
        {
            var dev = team.Members.Find(d => d.HasCard(card.Id));
            return dev != null ? dev.Def.appearance : -1;
        }

        internal static string SeniorityTag(Seniority s)
        {
            switch (s)
            {
                case Seniority.Junior: return GameText.Get("quadro.column_view_team.jr");
                case Seniority.Senior: return GameText.Get("quadro.column_view_team.sr");
                case Seniority.TechLead: return GameText.Get("quadro.column_view_team.tl");
                default: return GameText.Get("quadro.column_view_team.pl");
            }
        }
    }
}
