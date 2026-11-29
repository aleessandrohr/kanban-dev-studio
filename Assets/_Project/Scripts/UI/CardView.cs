using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Cartão no quadro. Arrastar com encaixe (snap) na coluna; duplo clique puxa para a próxima coluna.
    /// Só lê o modelo e repassa intenções ao BoardView.
    /// </summary>
    public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler,
        IPointerEnterHandler, IPointerExitHandler
    {
        public const float Height = 104f;
        const int MaxBlocks = 5;

        public Card Card { get; private set; }
        public RectTransform Rect { get; private set; }
        public bool Dragging { get; private set; }

        BoardView board;
        Image shadow, body, stripe, readyEdge, face, ghost, plus, slot;
        Text idLabel, kindLabel, title, status;
        Image milestoneUnderline, staffUnderline;
        List<Image>[] blocks;
        Text[] stageLabels, stageCounts;
        int stageCount;
        bool compactStages;
        Vector2 grabOffset;
        CanvasGroup group;

        public static CardView Create(BoardView board, Card card, Transform parent)
        {
            var rt = Ui.Rect("Card " + card.Id, parent);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(280, Height);
            var v = rt.gameObject.AddComponent<CardView>();
            v.Build(board, card, rt);
            return v;
        }

        void Build(BoardView owner, Card card, RectTransform rt)
        {
            board = owner;
            Card = card;
            Rect = rt;
            group = gameObject.AddComponent<CanvasGroup>();

            // Sombra dura deslocada, não difusa.
            shadow = Ui.Box("Shadow", rt, Theme.Shadow);
            shadow.rectTransform.Fill();
            shadow.rectTransform.offsetMin += new Vector2(4, -4);
            shadow.rectTransform.offsetMax += new Vector2(4, -4);

            body = Ui.Box("Body", rt, Theme.Paper, raycast: true);
            body.rectTransform.Fill();

            stripe = Ui.Box("Kind", body.transform, Theme.KindColor(card.Def.kind));
            stripe.rectTransform.VBand(true, 0, 8);

            readyEdge = Ui.Box("Ready", body.transform, Theme.Ok);
            readyEdge.rectTransform.VBand(false, 0, 6);

            // Beta.76: a complexidade é regra interna; o cartão mostra só o id. A dificuldade aparece nos pontos e nos bugs.
            string idText = card.Id;
            idLabel = Ui.Label("Id", body.transform, idText, Theme.MonoBold, 15, Theme.InkMuted);
            idLabel.rectTransform.HBand(true, 8, 18, 20, 0, 0, 0.5f);

            kindLabel = Ui.Label("KindLabel", body.transform, Theme.KindLabel(card.Def.kind), Theme.MonoBold, 13, Theme.KindColor(card.Def.kind), TextAnchor.MiddleRight);
            kindLabel.rectTransform.HBand(true, 6, 22, 0, 16, 0.5f, 1);
            kindLabel.Shrink();

            // O título tem altura reservada: nunca invade a linha de DEV/TST.
            title = Ui.Label("Title", body.transform, card.Title, Theme.BodyBold, 19, Theme.Ink, TextAnchor.UpperLeft, wrap: true);
            title.rectTransform.HBand(true, 28, 46, 20, 14);
            title.lineSpacing = 0.92f;
            title.verticalOverflow = VerticalWrapMode.Truncate;
            title.resizeTextForBestFit = true;
            title.resizeTextMinSize = Ui.MinFont - 3;
            title.resizeTextMaxSize = 19;

            if (board.State.Def.progressiveContracts && !board.State.Def.weeklyPlanning && card.Def.milestone > 0 && board.State.HasMilestones)
            {
                idLabel.text = GameText.Format("quadro.week.card_milestone_short", card.Id);
                milestoneUnderline = Ui.Box("MilestoneStripe", body.transform, Theme.Safety);
                milestoneUnderline.rectTransform.HBand(false, 0, 3);
            }

            BuildStages(card);

            status = Ui.Label("Status", body.transform, "", Theme.MonoBold, 13, Theme.Ok, TextAnchor.MiddleRight);
            status.rectTransform.HBand(true, 6, 22, 0, 16, 0.4f, 1);
            // ADR-0106, etapa 6: alerta vermelho (travado, prazo, dependência) e bug pulsam até serem resolvidos.
            Pulse.For(status, 0.35f).When = () => !Card.IsDelivered && SameColor(status.color, Theme.Error);
            Pulse.For(stripe, 0.3f, 4f).When = () => !Card.IsDelivered && Card.Def.kind == CardKind.Defeito;
            if (board.State.Def.weeklyPlanning)
            {
                status.horizontalOverflow = HorizontalWrapMode.Wrap;
                status.verticalOverflow = VerticalWrapMode.Truncate;
                status.resizeTextForBestFit = true;
                status.resizeTextMinSize = Ui.MinFont - 3;
                status.resizeTextMaxSize = Ui.MinFont;
            }

            // Rosto de quem está trabalhando no cartão (o mesmo boneco da base da coluna).
            face = Ui.Rect("Face", body.transform).gameObject.AddComponent<Image>();
            face.raycastTarget = false;
            face.rectTransform.Place(new Vector2(1, 1), new Vector2(-12, -32), new Vector2(36, 33));
            face.enabled = false;

            // Responsável (ADR-0074): o rosto de quem está no cartão, ou um avatar fantasma com "+" quando a escala é manual
            // e não há ninguém. Clicar abre o menu com as pessoas da área, como em Trello, Linear e Notion.
            ghost = Ui.Rect("Ghost", body.transform).gameObject.AddComponent<Image>();
            ghost.sprite = Crew.Head(0);
            ghost.color = new Color(Theme.Ink.r, Theme.Ink.g, Theme.Ink.b, 0.3f);
            ghost.raycastTarget = false;
            ghost.rectTransform.Place(new Vector2(1, 1), new Vector2(-12, -32), new Vector2(36, 33));
            plus = Ui.Box("Plus", ghost.transform, Theme.Safety);
            plus.rectTransform.Place(new Vector2(1, 0), new Vector2(4, -4), new Vector2(16, 16));
            Ui.Label("Sign", plus.transform, "+", Theme.MonoBold, 15, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.Fill();
            slot = Ui.Box("Assignee", body.transform, new Color(0, 0, 0, 0.001f), raycast: true);
            slot.rectTransform.Place(new Vector2(1, 1), new Vector2(-4, -26), new Vector2(50, 56));
            var pick = slot.gameObject.AddComponent<Button>();
            pick.transition = Selectable.Transition.None;
            pick.onClick.AddListener(ChooseAssignee);
            // Beta.72: o "×" no canto do rosto tira o responsável; o cartão fica livre para outra pessoa.
            remove = Ui.Box("RemoveAssignee", body.transform, Theme.Error, raycast: true);
            remove.rectTransform.Place(new Vector2(1, 1), new Vector2(-4, -26), new Vector2(18, 18));
            Ui.Label("Sign", remove.transform, "X", Theme.MonoBold, 16, Theme.Text, TextAnchor.MiddleCenter).rectTransform.Fill();
            var unpick = remove.gameObject.AddComponent<Button>();
            unpick.transition = Selectable.Transition.None;
            unpick.onClick.AddListener(() => board.RemoveAssigneeOf(this));
            remove.gameObject.SetActive(false);
            if (board.State.Def.weeklyPlanning)
            {
                staffUnderline = Ui.Box("SelectedForStaffing", body.transform, Theme.Safety);
                staffUnderline.rectTransform.HBand(true, 0, 4);
                staffUnderline.gameObject.SetActive(false);
            }
            Refresh();
        }

        /// <summary>
        /// Linha de progresso: uma célula por etapa. Com 2 etapas, blocos (um por dia); com 3 ou 4 (Code Review,
        /// Deploy), a célula fica estreita e mostra feito/total, com a sigla da coluna.
        /// </summary>
        void BuildStages(Card card)
        {
            int n = Mathf.Clamp(card.Remaining.Length, 0, 4);
            stageCount = n;
            compactStages = n > 2;
            blocks = new List<Image>[n];
            stageLabels = new Text[n];
            stageCounts = new Text[n];
            var names = StageTags(n);
            for (int s = 0; s < n; s++)
            {
                blocks[s] = new List<Image>();
                var cell = Ui.Rect("Stage" + s, body.transform);
                cell.HBand(false, 7, 18, s == 0 ? 20 : 4, 2, s / (float)n, (s + 1) / (float)n);
                var lbl = Ui.Label("Name", cell, names[s], Theme.MonoBold, compactStages ? 11 : 13, Theme.InkMuted);
                lbl.rectTransform.Place(new Vector2(0, 0.5f), Vector2.zero, new Vector2(compactStages ? 26 : 32, 18));
                stageLabels[s] = lbl;
                float x = compactStages ? 26 : 34;
                for (int b = 0; b < (compactStages ? 0 : MaxBlocks); b++)
                {
                    var blk = Ui.Box("B" + b, cell, Theme.Ink);
                    blk.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(x + b * 13, 0), new Vector2(10, 10));
                    // Parte do dia já trabalhada: quem rende menos de um dia cheio enche o bloco aos poucos.
                    Ui.Box("Part", blk.transform, Theme.Ok).rectTransform.Anchor(0, 0, 0, 1);
                    blocks[s].Add(blk);
                }
                // Trabalho maior que os blocos disponíveis vira número, para nunca mostrar conta errada.
                stageCounts[s] = Ui.Label("Count", cell, "", Theme.MonoBold, compactStages ? 11 : 13, Theme.Ink).Shrink();
                stageCounts[s].rectTransform.Place(new Vector2(0, 0.5f), new Vector2(x, 0), new Vector2(60, 24));
            }
        }

        /// <summary>Siglas das etapas, da coluna (<c>stageTag</c>) ou DEV/TST no quadro clássico.</summary>
        string[] StageTags(int n)
        {
            var tags = new string[n];
            int s = 0;
            foreach (var col in board.State.Board.Columns)
            {
                if (col.Kind != ColumnKind.Work || s >= n) continue;

                tags[s] = !string.IsNullOrEmpty(col.Def.stageTag) ? col.Def.stageTag : s == 0 ? GameText.Get("quadro.card_view.dev") : GameText.Get("quadro.card_view.tst");
                s++;
            }
            return tags;
        }

        /// <summary>Cartão com trabalho numa coluna de escala manual e ninguém nele (ADR-0068).</summary>
        bool IsUnassigned(Column col)
        {
            var s = board.State;
            return s.HasTeam && col.Kind == ColumnKind.Work && !s.Team.IsAuto(col) && !Card.IsBlocked &&
                   Card.Remaining[col.WorkStage] > 0 && s.Team.On(Card).Count == 0;
        }

        /// <summary>Atualiza a aparência a partir do modelo.</summary>
        public void Refresh()
        {
            var col = board.State.Board.Columns[Card.ColumnIndex];
            bool delivered = Card.IsDelivered;
            body.color = delivered ? Theme.PaperDone : Theme.Paper;
            if (milestoneUnderline != null)
            {
                milestoneUnderline.enabled = board.MilestoneHighlighted;
                idLabel.color = board.MilestoneHighlighted ? Theme.Ink : Theme.InkMuted;
            }

            for (int s = 0; s < stageCount; s++)
            {
                int total = Card.TotalWork(s);
                int done = Card.WorkDone(s);
                bool active = col.WorkStage == s;
                float partDone = active ? PartialDay(s) : 0;
                if (board.State.Def.weeklyPlanning)
                {
                    RefreshWeeklyStage(s, active);
                    continue;
                }
                if (board.State.Def.progressiveContracts)
                {
                    int unit = GameState.WorkUnitsPerWeek;
                    float progress = (done + partDone) / unit;
                    total = (total + unit - 1) / unit;
                    done = Card.Remaining[s] == 0 ? total : Mathf.FloorToInt(progress);
                    partDone = Card.Remaining[s] == 0 ? 0 : progress - done;
                }
                bool numeric = compactStages || total > MaxBlocks;
                for (int b = 0; b < blocks[s].Count; b++)
                {
                    var blk = blocks[s][b];
                    blk.gameObject.SetActive(!numeric && b < total);
                    // Preenchido = trabalho feito; claro = falta fazer.
                    blk.color = b < done ? (active ? Theme.Ok : Theme.Ink) : new Color(Theme.Ink.r, Theme.Ink.g, Theme.Ink.b, 0.28f);
                    var part = (RectTransform)blk.transform.Find("Part");
                    float frac = b == done ? partDone : 0;
                    part.anchorMax = new Vector2(frac, 1);
                    part.gameObject.SetActive(frac > 0);
                }
                stageCounts[s].text = !numeric ? "" : compactStages ? done + "/" + total : done + "/" + total + (board.State.Def.progressiveContracts ? GameText.Get("quadro.week.card_unit") : "D");
                stageCounts[s].color = active ? Theme.Ok : Theme.Ink;
                stageLabels[s].color = active ? Theme.Ink : Theme.InkMuted;
            }

            bool ready = col.Kind == ColumnKind.Work && Card.Remaining[col.WorkStage] == 0;
            readyEdge.enabled = ready;
            if (delivered)
            {
                status.text = (GameText.Get("quadro.card_view.entregue") + " ") + Card.CycleTime + (board.State.IsWeekly ? GameText.Get("quadro.week.card_unit") : "D");
                status.color = Card.CycleTime <= board.State.Def.targetCycleTime ? Theme.Ok : Theme.Partial;
            }
            else if (Card.DependencyKnown && !Card.IsBlocked && board.State.WaitsForDependency(Card))
            {
                // Mapa do projeto (ADR-0076): a dependência aparece antes de travar o cartão.
                status.text = (GameText.Get("quadro.card_view.precisa_de") + " ") + Card.Def.dependsOn;
                status.color = Theme.Error;
            }
            else if (IsUnassigned(col))
            {
                // Escala manual (ADR-0068): sem ninguém, o cartão não anda ao encerrar o dia.
                status.text = GameText.Get(board.State.Def.weeklyPlanning ? "quadro.week.awaiting_assignee" : "quadro.card_view.sem_responsavel");
                status.color = Theme.Partial;
            }
            else if (Card.Rejections > 0 && col.Kind == ColumnKind.Queue)
            {
                // Reprovado no QA (ADR-0064) com o WIP de Desenvolvimento cheio: espera no topo da fila.
                status.text = GameText.Get("quadro.card_view.reprovado_no_qa_retrabalho");
                status.color = Theme.Error;
            }
            else if (Card.Rejections > 0 && col.Kind == ColumnKind.Work && Card.Remaining[col.WorkStage] > 0)
            {
                int left = Card.Remaining[col.WorkStage];
                status.text = board.State.IsWeekly
                    ? GameText.Format("quadro.week.rework", left * board.State.Team.Def.pointsPerDay - Card.Points[col.WorkStage])
                    : GameText.Get("quadro.card_view.retrabalho_falta") + (left > 1 ? "M " : " ") + left + "D";
                status.color = Theme.Partial;
            }
            else if (Card.IsBlocked)
            {
                // Dependência descoberta (ADR-0062): o cartão espera o outro terminar o desenvolvimento.
                status.text = (GameText.Get("quadro.card_view.travado_espera") + " ") + Card.BlockedBy;
                status.color = Theme.Error;
            }
            else if (ready && board.State.Def.stalledAlert && Card.WaitingDays >= Tools.StalledDays)
            {
                // Melhoria do quadro (ADR-0053): pronto e parado há dias, ninguém puxou.
                status.text = (GameText.Get("quadro.card_view.parado_ha") + " ") + Card.WaitingDays + (board.State.IsWeekly ? GameText.Get("escritorio.week.short") : "D");
                status.color = Theme.Error;
            }
            else if (ready)
            {
                status.text = GameText.Get("quadro.card_view.pronto_p_puxar");
                status.color = Theme.Ok;
            }
            else if (Card.MissedDue)
            {
                status.text = GameText.Get("quadro.card_view.prazo_perdido");
                status.color = Theme.Error;
            }
            else if (Card.DueDay >= 0)
            {
                status.text = (GameText.Get(board.State.IsWeekly ? "quadro.week.deadline" : "quadro.card_view.prazo_dia") + " ") + Card.DueDay.ToString("00");
                status.color = Theme.Error;
            }
            else if (col.Kind == ColumnKind.Work)
            {
                if (board.State.Def.weeklyPlanning && !board.WeeksFor(Card, col.WorkStage).HasValue)
                {
                    status.text = board.UnavailableReason(Card, col.WorkStage);
                    status.color = Theme.Partial;
                    kindLabel.enabled = false;
                    RefreshAssignee();
                    return;
                }
                int left = Card.Remaining[col.WorkStage];
                // Com equipe, o atraso põe quem estava no cartão em hora extra no dia seguinte (ADR-0063).
                status.text = Card.Delayed && board.State.HasTeam ? GameText.Get("quadro.card_view.atrasou_hora_extra") : (Card.Delayed ? (GameText.Get("quadro.card_view.atrasou") + " ") : "") + GameText.Get("quadro.card_view.falta") + (left > 1 ? "M " : " ") + left + "D";
                if (board.State.IsWeekly)
                    status.text = Card.Delayed ? GameText.Get("quadro.week.delayed")
                        : GameText.Format("quadro.week.remaining", left * board.State.Team.Def.pointsPerDay - Card.Points[col.WorkStage]);
                int pct = board.State.IsWeekly ? 0 : Mathf.RoundToInt(PartialDay(col.WorkStage) * 100);
                if (pct > 0 && !Card.Delayed) status.text += " · " + pct + "%";
                status.color = Card.Delayed ? Theme.Error : Theme.InkMuted;
            }
            else
            {
                status.text = "";
            }
            // O rótulo do tipo só sai quando há status: a cor da faixa continua mostrando o tipo.
            kindLabel.enabled = status.text.Length == 0;
            RefreshAssignee();
        }


        /// <summary>Avatar fantasma e o clique do menu de responsável (ADR-0074).</summary>
        void RefreshWeeklyStage(int stage, bool active)
        {
            int? weeks = board.WeeksFor(Card, stage);
            bool drawn = weeks.HasValue && weeks.Value > 0 && weeks.Value <= MaxBlocks;
            for (int index = 0; index < blocks[stage].Count; index++)
            {
                var block = blocks[stage][index];
                block.gameObject.SetActive(drawn && index < weeks.GetValueOrDefault());
                block.color = new Color(Theme.Ink.r, Theme.Ink.g, Theme.Ink.b, 0.55f);
                var partial = block.transform.Find("Part");
                partial.gameObject.SetActive(false);
            }
            int remaining = board.State.WorkPointsRemaining(Card, stage);
            stageCounts[stage].text = drawn ? "" : weeks == 0 ? "✓" : weeks.HasValue
                ? GameText.Format("quadro.week.estimate_weeks_short", weeks.Value > GameState.ForecastLimit ? ">" + GameState.ForecastLimit : weeks.Value.ToString())
                : GameText.Format("quadro.week.points_short", remaining);
            stageCounts[stage].color = weeks == 0 ? Theme.Ok : Theme.Ink;
            stageLabels[stage].color = active ? Theme.Ink : Theme.InkMuted;
        }

        void RefreshAssignee()
        {
            var s = board.State;
            bool canStaff = !Dragging && (s.Def.weeklyPlanning ? s.CanSelectWeeklyAssignee(Card) : s.CanStaffCard(Card));
            var people = s.HasTeam && !Dragging ? s.Team.On(Card) : null;
            bool empty = people == null || people.Count == 0;
            ghost.enabled = plus.enabled = canStaff && empty;
            plus.GetComponentInChildren<Text>().enabled = ghost.enabled;

            slot.raycastTarget = canStaff;
            if (remove != null) remove.gameObject.SetActive(canStaff && !empty && s.Def.weeklyPlanning && !s.Team.IsAuto(s.Board.Columns[Card.ColumnIndex]));

            var r = title.rectTransform;
            r.offsetMax = new Vector2(face.enabled || ghost.enabled ? -56 : -14, r.offsetMax.y);
        }

        Image remove;

        bool staffSelected;

        public void SetStaffSelected(bool value)
        {
            staffSelected = value;
            if (value && staffUnderline != null) staffUnderline.color = Theme.Safety;
            if (staffUnderline != null) staffUnderline.gameObject.SetActive(value);
        }

        public void ConfirmStaff()
        {
            if (staffUnderline == null) return;
            staffUnderline.color = Theme.Ok;
            staffUnderline.gameObject.SetActive(true);
            Tween.Run(staffUnderline, 12, 0.55f, Ease.Linear, _ => { }, () =>
            {
                if (staffUnderline == null) return;
                staffUnderline.color = Theme.Safety;
                staffUnderline.gameObject.SetActive(staffSelected);
            });
        }

        void ChooseAssignee()
        {
            if (Dragging || !board.State.CanStaffCard(Card)) return;
            if (board.State.Def.weeklyPlanning)
            {
                board.SelectAssignee(this);
                return;
            }

            Core.SynthAudioService.Instance.Play(Core.Sfx.Click);
            board.ShowCardDetail(null);
            AssignMenu.Open(board.State, Card, Rect);
        }
        /// <summary>Quanto do dia de trabalho atual da etapa já foi feito (0 a 1), pelos pontos acumulados.</summary>
        float PartialDay(int stage)
        {
            var s = board.State;
            int perDay = s.HasTeam ? s.Team.Def.pointsPerDay : 0;
            return perDay > 0 && stage < Card.Points.Length ? Mathf.Clamp01(Card.Points[stage] / (float)perDay) : 0;
        }

        public void SetWidth(float width) => Rect.sizeDelta = new Vector2(width, Height);

        /// <summary>Mostra (ou esconde, com -1) o rosto do integrante que está com o cartão.</summary>
        public void SetWorker(int member)
        {
            bool on = member >= 0;
            if (on) face.sprite = Crew.Head(member);
            if (face.enabled != on)
            {
                face.enabled = on;
                if (on) Tween.Pop(face.transform, 1.2f, 0.25f);
            }
            RefreshAssignee();
        }

        static bool SameColor(Color a, Color b) => Mathf.Abs(a.r - b.r) < 0.01f && Mathf.Abs(a.g - b.g) < 0.01f && Mathf.Abs(a.b - b.b) < 0.01f;

        /// <summary>Posição de destino atual na coluna (evita reiniciar animações já em curso).</summary>
        public Vector2 SlotTarget { get; set; }

        /// <summary>Tinge o papel por um instante: verde no acerto, vermelho no erro.</summary>
        public void FlashBody(Color tint)
        {
            var baseColor = Card.IsDelivered ? Theme.PaperDone : Theme.Paper;
            body.color = baseColor;
            Tween.Flash(body, Color.Lerp(baseColor, tint, 0.55f), 0.45f);
        }

        bool CanDrag => board.State.CanAct && !Card.IsDelivered;

        public void OnBeginDrag(PointerEventData e)
        {
            if (!CanDrag) { e.pointerDrag = null; return; }
            Dragging = true;
            board.BeginDrag(this);
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)Rect.parent, e.position, e.pressEventCamera, out var local);
            grabOffset = Rect.anchoredPosition - local;
            group.blocksRaycasts = false;
            Tween.Scale(Rect, 1.04f, 0.12f, Ease.OutQuad);
            shadow.rectTransform.offsetMin = new Vector2(10, -10);
            shadow.rectTransform.offsetMax = new Vector2(10, -10);
            Core.SynthAudioService.Instance.Play(Core.Sfx.Pick);
        }

        public void OnDrag(PointerEventData e)
        {
            if (!Dragging) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)Rect.parent, e.position, e.pressEventCamera, out var local))
                Rect.anchoredPosition = local + grabOffset;
            board.DragOver(this, e.position, e.pressEventCamera);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!Dragging) return;
            Dragging = false;
            group.blocksRaycasts = true;
            Tween.Scale(Rect, 1f, 0.14f, Ease.OutQuad);
            shadow.rectTransform.offsetMin = new Vector2(4, -4);
            shadow.rectTransform.offsetMax = new Vector2(4, -4);
            board.Drop(this, e.position, e.pressEventCamera);
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (e.clickCount == 2 && CanDrag && !Dragging) board.PullNext(this);
        }

        public void OnPointerEnter(PointerEventData e)
        {
            if (!Dragging && CanDrag) board.ShowCardDetail(this);
        }

        public void OnPointerExit(PointerEventData e)
        {
            if (!Dragging) board.ShowCardDetail(null);
        }
    }
}
