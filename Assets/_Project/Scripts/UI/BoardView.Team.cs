using System;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    // Modo com equipe (ADR-0062, ADR-0068): clicar numa pessoa abre o perfil dela, onde se escolhe o cartão na escala
    // manual; o botão da coluna troca a escala entre manual e automática.
    public partial class BoardView
    {
        /// <summary>Mensagem para a barra de baixo: etiqueta, cor, título e texto.</summary>
        public event Action<string, Color, string, string> Feedback;

        /// <summary>Clicaram numa pessoa da equipe: a tela abre o menu dela.</summary>
        public event Action<Developer> DeveloperClicked;

        public event Action<string, bool> StaffPromptChanged;
        CardView selectedStaffCard, draggedStaffCard;

        WorkerView hoveredWorker;

        void OnDeveloperHovered(WorkerView worker, Developer dev)
        {
            if (dev == null)
            {
                if (hoveredWorker == worker) HideWorkerTooltip();
                return;
            }
            if (!State.CanAct || selectedStaffCard != null || activeDrag != null || AssignMenu.Current != null) return;
            ShowCardDetail(null);
            hoveredWorker = worker;
            var card = State.Board.Find(dev.CardId);
            var (status, color) = DevMenu.StatusFor(State, dev);
            string name = dev.Name + " · " + ColumnView.SeniorityTag(dev.Def.seniority);
            int points = State.IsWeekly ? State.Team.ProductionThisWeek(dev).Total
                : State.Team.CanWorkThisTurn(dev) ? State.Team.PointsPerDayOf(dev) : 0;
            string production = GameText.Format(State.IsWeekly ? "pessoas.profile.weekly_points" : "pessoas.profile.daily_points", points);
            string metrics = GameText.Format("pessoas.profile.hover_metrics", production, dev.Stamina);
            bottom.ShowWorkerPreview(name, status, color, metrics, card == null ? "" : card.Id + " · " + card.Title);
        }

        void HideWorkerTooltip()
        {
            if (hoveredWorker == null) return;
            hoveredWorker = null;
            if (bottom != null) bottom.HideWorkerPreview();
        }

        void OnDeveloperClicked(Developer dev)
        {
            HideWorkerTooltip();
            if (selectedStaffCard != null) ChooseAssignee(selectedStaffCard, dev);
            else if (State.CanAct) DeveloperClicked?.Invoke(dev);
        }

        public void SelectAssignee(CardView view)
        {
            if (!State.CanSelectWeeklyAssignee(view.Card)) return;
            SetStaffSelection(selectedStaffCard == view ? null : view);
        }

        public void CancelStaffSelection() => SetStaffSelection(null);

        void SetStaffSelection(CardView view)
        {
            HideWorkerTooltip();
            selectedStaffCard?.SetStaffSelected(false);
            selectedStaffCard = view;
            view?.SetStaffSelected(true);
            ShowCardDetail(null);
            RefreshStaffTargets();
        }

        void RefreshStaffTargets()
        {
            var view = draggedStaffCard != null ? draggedStaffCard : selectedStaffCard;
            foreach (var col in columns) col.RefreshStaffTargets(State, view?.Card);
            StaffPromptChanged?.Invoke(view == null ? null : GameText.Format(
                draggedStaffCard != null ? "quadro.staff.drag" : "quadro.staff.select", view.Card.Id, view.Card.Title),
                selectedStaffCard != null && State.Team.On(selectedStaffCard.Card).Count > 0);
        }

        Developer StaffTargetAt(Vector2 screen, Camera cam)
        {
            foreach (var col in columns)
            {
                var dev = col.DeveloperAt(screen, cam);
                if (dev != null) return dev;
            }
            return null;
        }

        void HoverStaffTargets(Vector2 screen, Camera cam)
        {
            var target = StaffTargetAt(screen, cam);
            foreach (var col in columns) col.HoverStaff(target);
        }

        void CheckStaffCancel()
        {
            if (selectedStaffCard == null) return;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null)
            {
                var canvas = GetComponentInParent<Canvas>();
                HoverStaffTargets(mouse.position.ReadValue(), canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null);
            }
            if (!DialogEscape.HandledThisFrame && UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame == true)
                CancelStaffSelection();
            else if (mouse?.leftButton.wasReleasedThisFrame == true)
            {
                var screen = mouse.position.ReadValue();
                var canvas = GetComponentInParent<Canvas>();
                var cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
                if (StaffTargetAt(screen, cam) == null && !RectTransformUtility.RectangleContainsScreenPoint(selectedStaffCard.Rect, screen, cam))
                    CancelStaffSelection();
            }
        }

        void ChooseAssignee(CardView view, Developer dev)
        {
            var card = view.Card;
            var option = State.WeeklyStaffOption(card, dev);
            var from = State.Board.Find(dev.CardId);
            var owners = State.Team.On(card);
            string previous = owners.Count > 0 ? owners[0].Name : null;
            CancelStaffSelection();
            string stamp = GameText.Get("quadro.board_view_team.escala");
            if (!State.SetWeeklyAssignee(card.Id, dev.Id))
            {
                Feedback?.Invoke(stamp, Theme.Partial, card.Title, GameText.Format("quadro.staff.rejected", dev.Name, StaffOptionText(option)));
                return;
            }
            var col = State.Board.Columns[card.ColumnIndex];
            var weeks = WeeksFor(card, col.WorkStage);
            string estimate = weeks.HasValue ? GameText.Format("quadro.week.estimate_weeks",
                weeks.Value > GameState.ForecastLimit ? ">" + GameState.ForecastLimit : weeks.Value.ToString())
                : UnavailableReason(card, col.WorkStage);
            string result = option == AssignOption.Switch && from != null ? GameText.Format("quadro.staff.switched", dev.Name, from.Title)
                : option == AssignOption.Replace ? GameText.Format("quadro.staff.replaced", previous, dev.Name)
                : GameText.Format("quadro.staff.assigned", dev.Name);
            columns[card.ColumnIndex].ConfirmStaff(dev);
            view.ConfirmStaff();
            audioService.Play(Sfx.Click);
            Feedback?.Invoke(stamp, Theme.Ok, card.Title, result + " · " + estimate);
        }

        /// <summary>O "×" do cartão: tira o responsável sem precisar selecionar antes (beta.72).</summary>
        public void RemoveAssigneeOf(CardView view)
        {
            CancelStaffSelection();
            if (State.ClearWeeklyAssignee(view.Card.Id))
                Feedback?.Invoke(GameText.Get("quadro.board_view_team.escala"), Theme.Steel, view.Card.Title, GameText.Get("quadro.staff.removed"));
        }

        public void RemoveSelectedAssignee()
        {
            if (selectedStaffCard == null) return;
            var card = selectedStaffCard.Card;
            CancelStaffSelection();
            if (State.ClearWeeklyAssignee(card.Id))
                Feedback?.Invoke(GameText.Get("quadro.board_view_team.escala"), Theme.Steel, card.Title, GameText.Get("quadro.staff.removed"));
        }

        internal static string StaffOptionText(AssignOption option) => GameText.Get(option switch
        {
            AssignOption.Free => "quadro.staff.ready",
            AssignOption.Replace => "quadro.staff.replace",
            AssignOption.Switch => "quadro.staff.switch",
            AssignOption.OnCard => "quadro.staff.current",
            AssignOption.Full => "quadro.staff.full",
            AssignOption.Away => "quadro.staff.away",
            AssignOption.WrongArea => "quadro.staff.wrong_area",
            AssignOption.Automatic => "quadro.staff.auto",
            _ => "quadro.staff.unavailable"
        });

        /// <summary>Botão "ESCALA" da coluna: troca entre manual e automática; sem a melhoria, explica onde ela fica.</summary>
        void OnStaffToggle(Column col)
        {
            if (!State.CanAct || !State.HasTeam) return;

            var role = TeamState.RoleOf(col);
            bool on = !State.Team.IsAuto(role);
            if (State.SetAutoStaffing(col.Index, on))
            {
                audioService.Play(Sfx.Click);
                Feedback?.Invoke(GameText.Get("quadro.board_view_team.escala"), Theme.Steel, col.Title.ToUpperInvariant() + (GameText.Get("quadro.board_view_team.escala_2") + " ") + (on ? GameText.Get("quadro.board_view_team.automatica") : GameText.Get("quadro.board_view_team.manual")),
                    on ? GameText.Get("quadro.board_view_team.ao_encerrar_o_dia_o")
                       : GameText.Get("quadro.board_view_team.voce_escolhe_quem_pega_cada"));
                return;
            }
            audioService.Play(Sfx.Error);
            Feedback?.Invoke(GameText.Get("quadro.board_view_team.escala"), Theme.Partial, GameText.Get("quadro.board_view_team.escala_automatica_bloqueada"),
                (GameText.Get("quadro.board_view_team.a_escala_automatica_de") + " ") + RoleName(role) + (" " + GameText.Get("quadro.board_view_team.e_uma_melhoria_da_empresa")));
        }

        static string RoleName(StaffRole r) => r == StaffRole.Dev ? "Dev" : r == StaffRole.Qa ? GameText.Get("quadro.board_view_team.qa") : GameText.Get("quadro.board_view_team.code_review");
    }
}
