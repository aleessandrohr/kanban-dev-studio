using UnityEngine;
using KanbanFactory.Gameplay;

namespace KanbanFactory.UI
{
    public partial class BoardView
    {
        ColumnView hovered;
        CardView activeDrag;
        Vector2 dragScreen;
        Camera dragCamera;

        public void BeginDrag(CardView view)
        {
            HideWorkerTooltip();
            ShowCardDetail(null);
            Tween.StopPosition(view.Rect);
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
            foreach (var col in columns)
            {
                if (!RectTransformUtility.RectangleContainsScreenPoint(col.Rect, screen, cam)) continue;
                return State.Def.weeklyFlow && !col.ContainsCardArea(screen, cam) ? null : col;
            }
            return null;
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
            if (col == null || !State.CanAct)
            {
                SnapBack(view);
                return;
            }
            if (col.Column.Index == view.Card.ColumnIndex)
            {
                if (CanReorder(col.Column))
                {
                    int index = State.Def.weeklyFlow ? col.InsertionAt(screen, cam) : col.SlotAt(screen, cam);
                    if (State.Def.weeklyFlow && index > col.Column.Cards.IndexOf(view.Card)) index--;
                    if (State.Reorder(view.Card.Id, index)) return;
                }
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

        void SnapBack(CardView view)
        {
            var col = columns[view.Card.ColumnIndex];
            view.Rect.SetParent(col.CardArea, true);
            int idx = col.Column.Cards.IndexOf(view.Card);
            view.Rect.SetSiblingIndex(Mathf.Max(0, idx));
            Tween.Move(view.Rect, col.SlotPosition(idx), 0.18f, Ease.OutQuad);
        }
    }
}
