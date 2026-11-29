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
        IAudioService audioService;
        BottomBar bottom;
        bool layoutDirty;

        public static BoardView Create(Transform parent, IAudioService audio, BottomBar bottom)
        {
            var rt = Ui.Rect("Board", parent);
            var v = rt.gameObject.AddComponent<BoardView>();
            v.rect = rt;
            v.audioService = audio;
            v.bottom = bottom;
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
        void Rebuild()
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
                if (State.HasTeam && column.Kind == ColumnKind.Work) cv.UseTeam(State, OnDeveloperClicked, OnStaffToggle, OnDeveloperHovered);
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
            HideWorkerTooltip();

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
            HideWorkerTooltip();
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
                    var target = col.SlotPosition(i);
                    bool isNew = !cards.TryGetValue(card.Id, out var view);
                    if (isNew)
                    {
                        view = CardView.Create(this, card, col.CardArea);
                        cards[card.Id] = view;
                        view.Rect.anchoredPosition = target;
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
                    if (!animate || isNew)
                        view.Rect.anchoredPosition = target;
                    // Também leva de volta o cartão parado fora da vaga (beta.71): antes, só a vaga nova disparava o Move.
                    else if (reparent || (view.SlotTarget - target).sqrMagnitude > 1f
                        || !Tween.IsMoving(view.Rect) && (view.Rect.anchoredPosition - target).sqrMagnitude > 1f)
                        Tween.Move(view.Rect, target, 0.24f, Ease.OutBack);
                    view.SlotTarget = target;
                    view.Refresh();
                    view.SetWorker(col.MemberOf(card));
                }
            }
            if (selectedStaffCard != null || draggedStaffCard != null) RefreshStaffTargets();
        }

        public CardView ViewOf(string cardId) => cards.TryGetValue(cardId, out var v) ? v : null;

        public RectTransform ColumnRect(int index) => columns[index].Rect;

        // ---- Reações ao modelo ----------------------------------------------------------------

        void OnMoveResolved(MoveOutcome o)
        {
            if (o.Card == null || !cards.TryGetValue(o.Card.Id, out var view)) return;
            if (o.Check.Ok)
            {
                audioService.Play(o.Delivered ? Sfx.Deliver : Sfx.Drop);
                columns[o.To].PulseHeader();
                view.FlashBody(Theme.Ok);
                if (o.Delivered)
                {
                    // ADR-0106, etapa 6: a entrega é o que mais se celebra. Na campanha a pontuação fica por dentro.
                    Tween.Pop(view.Rect, 1.1f, 0.3f);
                    Fx.Confetti(view.Rect);
                    Fx.Float(view.Rect, State.Def.tradeOffEvents ? GameText.Get("quadro.fx.delivered")
                        : GameText.Format("quadro.fx.points", o.ScoreDelta), Theme.Safety);
                }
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
            else if (report.Finished.Count > 0) audioService.Play(Sfx.Finish);
            foreach (var c in report.Finished)
                if (cards.TryGetValue(c.Id, out var v))
                {
                    Tween.Pop(v.Rect, 1.06f, 0.28f);
                    Fx.Sparkle(v.Rect);
                }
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


    }
}
