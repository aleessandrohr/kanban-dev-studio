using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using KanbanFactory.Gameplay;

namespace KanbanFactory.UI
{
    public partial class BoardView
    {
        RectTransform tooltip;
        Text tooltipText;
        IReadOnlyDictionary<string, int> weeklyForecast;

        public int? WeeksFor(Card card, int stage)
        {
            if (State.WorkPointsRemaining(card, stage) == 0) return 0;
            var column = State.Board.Columns[card.ColumnIndex];
            return column.WorkStage == stage && weeklyForecast != null && weeklyForecast.TryGetValue(card.Id, out int weeks)
                ? weeks : (int?)null;
        }

        public string UnavailableReason(Card card, int stage)
        {
            var column = State.Board.Columns[card.ColumnIndex];
            if (column.WorkStage != stage) return GameText.Get("quadro.week.awaiting_assignee");
            if (column.Stopped) return GameText.Get("quadro.week.environment_stopped");
            var owners = State.Team.On(card);
            if (owners.Count == 0) return GameText.Get("quadro.week.awaiting_assignee");
            return GameText.Get(State.Team.CanWorkThisTurn(owners[0]) ? "quadro.week.no_capacity" : "quadro.week.assignee_unavailable");
        }

        string WeeklyStageDetail(Card card, int stage)
        {
            int total = State.WorkPointsTotal(card, stage);
            int done = total - State.WorkPointsRemaining(card, stage);
            var weeks = WeeksFor(card, stage);
            string estimate = weeks == 0 ? GameText.Get("quadro.week.stage_complete") :
                weeks.HasValue ? GameText.Format("quadro.week.estimate_weeks", weeks.Value > GameState.ForecastLimit
                    ? ">" + GameState.ForecastLimit : weeks.Value.ToString()) :
                UnavailableReason(card, stage);
            return GameText.Format("quadro.week.stage_detail", done, total, estimate);
        }

        string WeeklyEstimate(Card card, int stage)
        {
            int weeks = State.EstimatedWeeksRemaining(card, stage);
            return weeks < 0 ? GameText.Get("quadro.week.est_unavailable") : weeks.ToString();
        }

        public bool MilestoneHighlighted { get; private set; }

        public void HighlightMilestone(bool on)
        {
            MilestoneHighlighted = on;
            foreach (var card in cards.Values) card.Refresh();
        }

        public void ShowCardDetail(CardView view)
        {
            if (tooltip == null) return;
            if (view == null || selectedStaffCard != null || draggedStaffCard != null) { tooltip.gameObject.SetActive(false); return; }
            var card = view.Card;
            bool weeklyPlan = State.Def.weeklyPlanning;
            string work;
            if (weeklyPlan || State.Def.progressiveContracts)
            {
                work = weeklyPlan
                    ? GameText.Format("quadro.week.plan_detail", WeeklyStageDetail(card, 0), WeeklyStageDetail(card, 1))
                    : GameText.Format("quadro.week.card_weeks_detail", WeeklyEstimate(card, 0), WeeklyEstimate(card, 1));
                var dependency = State.Board.Find(card.Def.dependsOn);
                if (dependency != null && State.WaitsForDependency(card))
                    work += "\n" + GameText.Format("quadro.week.depends_detail", dependency.Title, dependency.Id);
                if (weeklyPlan && State.Board.Columns[card.ColumnIndex].Kind == ColumnKind.Work)
                {
                    var owners = State.Team.On(card);
                    if (owners.Count > 0)
                        work += "\n" + GameText.Format("quadro.week.owner_detail", owners[0].Name, owners[0].Stamina);
                }
                if (!weeklyPlan && card.Def.milestone > 0 && State.HasMilestones)
                    work += "\n" + GameText.Format("quadro.week.milestone_tag", State.Milestones[0].Def.name);
                tooltip.sizeDelta = weeklyPlan ? new Vector2(390, 186) : new Vector2(340, 158);
            }
            else
            {
                work = State.IsWeekly
                    ? GameText.Format("quadro.week.card_effort", card.TotalWork(0) * State.Team.Def.pointsPerDay, card.TotalWork(1) * State.Team.Def.pointsPerDay)
                    : GameText.Get("quadro.board_view.dev") + " " + card.TotalWork(0) + GameText.Get("quadro.board_view.d_testes") + " " + card.TotalWork(1) + "d";
                if (card.DueDay >= 0)
                    work += " " + GameText.Get(State.IsWeekly ? "quadro.week.deadline" : "quadro.board_view.prazo_dia") + " " + card.DueDay;
                if (card.DependencyKnown)
                    work += GameText.Get("quadro.board_view.ndepende_de") + " " + card.Def.dependsOn + " "
                        + GameText.Get(card.IsBlocked ? "quadro.board_view.travado" : "quadro.board_view.liberado");
            }
            tooltipText.text = "<b>" + card.Title + "</b>\n" + card.Def.detail + "\n<color=#959CA6>" + work + "</color>";
            tooltip.gameObject.SetActive(true);
            tooltip.SetAsLastSibling();
            // Ao lado do cartão; na última coluna, à esquerda.
            var corners = new Vector3[4];
            view.Rect.GetWorldCorners(corners);
            bool left = view.Card.ColumnIndex >= columns.Count - 1;
            var world = left ? corners[1] : corners[2];
            tooltip.position = world;
            var p = tooltip.anchoredPosition;
            tooltip.anchoredPosition = new Vector2(left ? p.x - tooltip.sizeDelta.x - 8 : p.x + 8, p.y);
        }
    }
}
