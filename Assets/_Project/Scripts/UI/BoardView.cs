using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Quadro: monta colunas e cartões a partir do modelo e repassa intenções (arrastar, duplo clique) ao GameState.
    /// Reage aos eventos do GameState para animar acertos e erros.
    /// </summary>
    public partial class BoardView : MonoBehaviour
    {
        public GameState State { get; private set; }

        RectTransform rect, dragLayer;
        readonly List<ColumnView> columns = new List<ColumnView>();
        readonly Dictionary<string, CardView> cards = new Dictionary<string, CardView>();
        Image blocker;
        RectTransform tooltip;
        Text tooltipText;
        ColumnView hovered;
        CardView activeDrag;
        Vector2 dragScreen;
        Camera dragCamera;
        IAudioService audioService;
        bool layoutDirty;

        public static BoardView Create(Transform parent, IAudioService audio)
        {
            var rt = Ui.Rect("Board", parent);
            var v = rt.gameObject.AddComponent<BoardView>();
            v.rect = rt;
            v.audioService = audio;
            return v;
        }

        public void Bind(GameState state)
        {
            if (State != null)
            {
                State.MoveResolved -= OnMoveResolved;
                State.DayEnded -= OnDayEnded;
                State.Changed -= OnChanged;
            }
            State = state;
            State.MoveResolved += OnMoveResolved;
            State.DayEnded += OnDayEnded;
            State.Changed += OnChanged;
            Rebuild();
        }

        void OnDestroy()
        {
            if (State == null) return;
            State.MoveResolved -= OnMoveResolved;
            State.DayEnded -= OnDayEnded;
            State.Changed -= OnChanged;
        }

        /// <summary>Reconstrói tudo (início e "Jogar de novo").</summary>
        public void Rebuild()
        {
            foreach (Transform child in rect) Destroy(child.gameObject);
            columns.Clear();
            cards.Clear();
            selectedStaffCard = draggedStaffCard = null;

            int n = State.Board.Columns.Count;
            int member = 0;
            for (int i = 0; i < n; i++)
            {
                var column = State.Board.Columns[i];
                var cv = ColumnView.Create(column, rect, member);
                if (State.HasTeam && column.Kind == ColumnKind.Work) cv.UseTeam(State, OnDeveloperClicked, OnStaffToggle);
                if (column.Kind == ColumnKind.Work) member += Mathf.Max(1, column.Def.wipLimit);
                float w = 1f / n;
                cv.Rect.Anchor(i * w, 0, (i + 1) * w, 1, i == 0 ? 0 : Theme.Gap / 2, 0, i == n - 1 ? 0 : Theme.Gap / 2, 0);
                columns.Add(cv);
            }

            blocker = Ui.Box("Blocker", rect, new Color(Theme.Floor.r, Theme.Floor.g, Theme.Floor.b, 0.55f), raycast: true);
            blocker.rectTransform.Fill();
            blocker.gameObject.SetActive(false);

            dragLayer = Ui.Rect("DragLayer", rect);
            dragLayer.Fill();

            tooltip = Ui.Box("Tooltip", dragLayer, Theme.Floor).rectTransform;
            tooltip.sizeDelta = new Vector2(340, 100);
            tooltip.anchorMin = tooltip.anchorMax = new Vector2(0, 1);
            tooltip.pivot = new Vector2(0, 1);
            var edge = Ui.Box("Edge", tooltip, Theme.Safety);
            edge.rectTransform.HBand(true, 0, 3);
            tooltipText = Ui.Label("Text", tooltip, "", Theme.Body, 18, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            tooltipText.rectTransform.Fill(12);
            tooltipText.rectTransform.offsetMax = new Vector2(-12, -14);
            tooltip.gameObject.SetActive(false);

            // O layout das âncoras só fica disponível no próximo frame; posiciona sem animação.
            Canvas.ForceUpdateCanvases();
            SyncCards(animate: false);
        }

        // A janela do navegador mudou de tamanho: cartões acompanham a largura das colunas.
        void OnRectTransformDimensionsChange() => layoutDirty = true;

        void LateUpdate()
        {
            CheckStaffCancel();
            if (activeDrag != null && State.Def.weeklyFlow) UpdateDragTarget(activeDrag, dragScreen, dragCamera, scroll: true);
            if (!layoutDirty || State == null || columns.Count == 0) return;
            layoutDirty = false;
            SyncCards(animate: false);
        }

        void OnChanged()
        {
            ShowCardDetail(null);
            blocker.gameObject.SetActive(State.Phase == GamePhase.Event);
            blocker.transform.SetSiblingIndex(columns.Count);
            if (selectedStaffCard != null && !State.CanSelectWeeklyAssignee(selectedStaffCard.Card)) CancelStaffSelection();
            SyncCards(animate: true);
        }

        /// <summary>Garante uma view por cartão e leva cada uma ao seu lugar.</summary>
        void SyncCards(bool animate)
        {
            if (State.Def.weeklyPlanning) weeklyForecast = State.ForecastWeeks();
            foreach (var col in columns)
            {
                col.Refresh();
                col.SyncCrew();
                col.SetContentCount(col.Column.Count);
                float width = col.CardWidth;
                for (int i = 0; i < col.Column.Cards.Count; i++)
                {
                    var card = col.Column.Cards[i];
                    bool isNew = !cards.TryGetValue(card.Id, out var view);
                    if (isNew)
                    {
                        view = CardView.Create(this, card, col.CardArea);
                        cards[card.Id] = view;
                        view.Rect.anchoredPosition = col.SlotPosition(i);
                        if (animate)
                        {
                            view.Rect.localScale = Vector3.one * 0.6f;
                            Tween.Scale(view.Rect, 1f, 0.35f, Ease.OutBack);
                            if (i == 0) col.ScrollToTop();
                        }
                    }
                    view.SetWidth(width);
                    if (view.Dragging)
                    {
                        view.SetWorker(-1);
                        continue;
                    }
                    bool reparent = view.Rect.parent != col.CardArea;
                    if (reparent) view.Rect.SetParent(col.CardArea, true);
                    view.Rect.SetSiblingIndex(i);
                    var target = col.SlotPosition(i);
                    if (!animate || isNew)
                        view.Rect.anchoredPosition = target;
                    else if (reparent || (view.SlotTarget - target).sqrMagnitude > 1f)
                        Tween.Move(view.Rect, target, 0.24f, Ease.OutBack);
                    view.SlotTarget = target;
                    view.Refresh();
                    view.SetWorker(col.MemberOf(card));
                }
            }
            if (selectedStaffCard != null || draggedStaffCard != null) RefreshStaffTargets();
        }

        // ---- Arrasto --------------------------------------------------------------------------

        public CardView ViewOf(string cardId) => cards.TryGetValue(cardId, out var v) ? v : null;

        public RectTransform ColumnRect(int index) => columns[index].Rect;

        public void BeginDrag(CardView view)
        {
            ShowCardDetail(null);
            view.Rect.SetParent(dragLayer, true);
            view.Rect.SetAsLastSibling();
            draggedStaffCard = State.Def.weeklyPlanning && State.CanSelectWeeklyAssignee(view.Card) ? view : null;
            CancelStaffSelection();
            draggedStaffCard?.SetStaffSelected(true);
        }

        public void DragOver(CardView view, Vector2 screen, Camera cam)
        {
            activeDrag = view;
            dragScreen = screen;
            dragCamera = cam;
            UpdateDragTarget(view, screen, cam, scroll: false);
        }

        bool CanReorder(Column column) => column.Kind == ColumnKind.Queue || (State.Def.weeklyFlow && column.Kind == ColumnKind.Work);

        ColumnView DropColumnAt(Vector2 screen, Camera cam)
        {
            var col = ColumnAt(screen, cam);
            return State.Def.weeklyFlow && col != null && !col.ContainsCardArea(screen, cam) ? null : col;
        }

        void UpdateDragTarget(CardView view, Vector2 screen, Camera cam, bool scroll)
        {
            if (draggedStaffCard != null) HoverStaffTargets(screen, cam);
            var col = State.Def.weeklyPlanning && StaffTargetAt(screen, cam) != null ? null : DropColumnAt(screen, cam);
            if (col != hovered)
            {
                hovered?.SetDropState(false, false);
                hovered?.ShowInsertion(-1);
                hovered = col;
            }
            if (col == null) return;
            bool sameColumn = col.Column.Index == view.Card.ColumnIndex;
            bool valid = sameColumn ? CanReorder(col.Column) : State.Preview(view.Card.Id, col.Column.Index).Ok;
            col.SetDropState(!sameColumn, valid);
            if (!State.Def.weeklyFlow) return;
            if (scroll) col.ScrollWhileDragging(screen, cam);
            col.ShowInsertion(valid && col.Column.Kind != ColumnKind.Done ? col.InsertionAt(screen, cam) : -1);
        }

        public void Drop(CardView view, Vector2 screen, Camera cam)
        {
            activeDrag = null;
            hovered?.SetDropState(false, false);
            hovered?.ShowInsertion(-1);
            hovered = null;
            draggedStaffCard?.SetStaffSelected(false);
            draggedStaffCard = null;
            if (State.Def.weeklyPlanning) RefreshStaffTargets();
            var dev = State.Def.weeklyPlanning ? StaffTargetAt(screen, cam) : null;
            if (dev != null)
            {
                SnapBack(view);
                ChooseAssignee(view, dev);
                return;
            }
            var col = DropColumnAt(screen, cam);
            if (col != null && col.Column.Index == view.Card.ColumnIndex && CanReorder(col.Column) && State.CanAct)
            {
                int index = State.Def.weeklyFlow ? col.InsertionAt(screen, cam) : col.SlotAt(screen, cam);
                if (State.Def.weeklyFlow && index > col.Column.Cards.IndexOf(view.Card)) index--;
                if (!State.Reorder(view.Card.Id, index)) SnapBack(view);
                return;
            }
            if (col == null || col.Column.Index == view.Card.ColumnIndex || !State.CanAct)
            {
                SnapBack(view);
                return;
            }
            State.TryMove(view.Card.Id, col.Column.Index,
                State.Def.weeklyFlow && col.Column.Kind != ColumnKind.Done ? col.InsertionAt(screen, cam) : -1);
        }

        public void PullNext(CardView view)
        {
            if (view.Card.ColumnIndex + 1 < columns.Count) State.TryMove(view.Card.Id, view.Card.ColumnIndex + 1);
        }

        ColumnView ColumnAt(Vector2 screen, Camera cam)
        {
            foreach (var c in columns)
                if (RectTransformUtility.RectangleContainsScreenPoint(c.Rect, screen, cam)) return c;
            return null;
        }

        void SnapBack(CardView view)
        {
            var col = columns[view.Card.ColumnIndex];
            view.Rect.SetParent(col.CardArea, true);
            int idx = col.Column.Cards.IndexOf(view.Card);
            view.Rect.SetSiblingIndex(Mathf.Max(0, idx));
            Tween.Move(view.Rect, col.SlotPosition(idx), 0.18f, Ease.OutQuad);
        }

        // ---- Reações ao modelo ----------------------------------------------------------------

        void OnMoveResolved(MoveOutcome o)
        {
            if (o.Card == null || !cards.TryGetValue(o.Card.Id, out var view)) return;
            if (o.Check.Ok)
            {
                audioService.Play(o.Delivered ? Sfx.Deliver : Sfx.Drop);
                columns[o.To].PulseHeader();
                view.FlashBody(Theme.Ok);
                if (o.Delivered) Tween.Pop(view.Rect, 1.1f, 0.3f);
            }
            else
            {
                audioService.Play(Sfx.Error);
                if (o.To >= 0 && o.To < columns.Count) columns[o.To].FlashError();
                var col = columns[view.Card.ColumnIndex];
                view.Rect.SetParent(col.CardArea, true);
                int idx = col.Column.Cards.IndexOf(view.Card);
                view.Rect.SetSiblingIndex(Mathf.Max(0, idx));
                var r = view.Rect;
                var slot = col.SlotPosition(idx);
                view.SlotTarget = slot;
                view.FlashBody(Theme.Error);
                Tween.Move(r, slot, 0.16f, Ease.OutQuad, () => Tween.Shake(r, 9f, 0.3f));
            }
        }

        void OnDayEnded(DayReport report)
        {
            foreach (var col in columns) col.PulseCrew();
            // XP de quem concluiu etapa (ADR-0065); som de subir de nível para quem ficou pronto para promover.
            bool ready = false;
            foreach (var col in columns) ready |= col.ShowXp(report);
            if (ready) audioService.Play(Sfx.LevelUp);
            foreach (var c in report.Finished)
                if (cards.TryGetValue(c.Id, out var v)) Tween.Pop(v.Rect, 1.06f, 0.28f);
            foreach (var c in report.Delayed)
                if (cards.TryGetValue(c.Id, out var v))
                {
                    v.FlashBody(Theme.Error);
                    Tween.Shake(v.Rect, 6f, 0.3f);
                }
            foreach (var s in report.Setbacks)
                if (s.Card != null && cards.TryGetValue(s.Card.Id, out var v))
                {
                    v.FlashBody(Theme.Error);
                    Tween.Shake(v.Rect, 6f, 0.3f);
                }
        }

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
            string work = (GameText.Get("quadro.board_view.dev") + " ") + card.TotalWork(0) + (GameText.Get("quadro.board_view.d_testes") + " ") + card.TotalWork(1) + "d";
            if (State.IsWeekly) work = GameText.Format("quadro.week.card_effort", card.TotalWork(0) * State.Team.Def.pointsPerDay, card.TotalWork(1) * State.Team.Def.pointsPerDay);
            if (card.DueDay >= 0) work += " " + GameText.Get(State.IsWeekly ? "quadro.week.deadline" : "quadro.board_view.prazo_dia") + " " + card.DueDay;
            if (card.DependencyKnown) work += (GameText.Get("quadro.board_view.ndepende_de") + " ") + card.Def.dependsOn + (card.IsBlocked ? (" " + GameText.Get("quadro.board_view.travado")) : (" " + GameText.Get("quadro.board_view.liberado")));
            if (State.Def.weeklyPlanning)
            {
                work = GameText.Format("quadro.week.plan_detail", WeeklyStageDetail(card, 0), WeeklyStageDetail(card, 1));
                var dependency = State.Board.Find(card.Def.dependsOn);
                if (dependency != null && State.WaitsForDependency(card))
                    work += "\n" + GameText.Format("quadro.week.depends_detail", dependency.Title, dependency.Id);
                if (State.Team.On(card).Count > 0 && State.Board.Columns[card.ColumnIndex].Area == Skill.Development)
                    work += "\n" + GameText.Format("quadro.week.bug_risk", Theme.Number(State.Team.GetBugModifier(State.Team.On(card), card, State.Board)));
                tooltip.sizeDelta = new Vector2(390, 186);
            }
            else if (State.Def.progressiveContracts)
            {
                string dev = WeeklyEstimate(card, 0);
                string qa = WeeklyEstimate(card, 1);
                work = GameText.Format("quadro.week.card_weeks_detail", dev, qa);
                var dependency = State.Board.Find(card.Def.dependsOn);
                if (dependency != null && State.WaitsForDependency(card))
                    work += "\n" + GameText.Format("quadro.week.depends_detail", dependency.Title, dependency.Id);
                if (card.Def.milestone > 0 && State.HasMilestones)
                    work += "\n" + GameText.Format("quadro.week.milestone_tag", State.Milestones[0].Def.name);
                tooltip.sizeDelta = new Vector2(340, 158);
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
