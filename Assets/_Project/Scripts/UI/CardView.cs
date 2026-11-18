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
        Image shadow, body, stripe, readyEdge, face;
        Text idLabel, kindLabel, title, status;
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

            idLabel = Ui.Label("Id", body.transform, card.Id, Theme.MonoBold, 15, Theme.InkMuted);
            idLabel.rectTransform.HBand(true, 8, 18, 20, 0, 0, 0.5f);

            kindLabel = Ui.Label("KindLabel", body.transform, Theme.KindLabel(card.Def.kind), Theme.MonoBold, 13, Theme.KindColor(card.Def.kind), TextAnchor.MiddleRight);
            kindLabel.rectTransform.HBand(true, 8, 18, 0, 16, 0.5f, 1);

            // O título tem altura reservada: nunca invade a linha de DEV/TST.
            title = Ui.Label("Title", body.transform, card.Title, Theme.BodyBold, 19, Theme.Ink, TextAnchor.UpperLeft, wrap: true);
            title.rectTransform.HBand(true, 28, 46, 20, 14);
            title.lineSpacing = 0.92f;
            title.verticalOverflow = VerticalWrapMode.Truncate;
            title.resizeTextForBestFit = true;
            title.resizeTextMinSize = 14;
            title.resizeTextMaxSize = 19;

            BuildStages(card);

            status = Ui.Label("Status", body.transform, "", Theme.MonoBold, 13, Theme.Ok, TextAnchor.MiddleRight);
            status.rectTransform.HBand(true, 8, 18, 0, 16, 0.4f, 1);

            // Rosto de quem está trabalhando no cartão (o mesmo boneco da base da coluna).
            face = Ui.Rect("Face", body.transform).gameObject.AddComponent<Image>();
            face.raycastTarget = false;
            face.rectTransform.Place(new Vector2(1, 1), new Vector2(-12, -32), new Vector2(36, 33));
            face.enabled = false;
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
                    blocks[s].Add(blk);
                }
                // Trabalho maior que os blocos disponíveis vira número, para nunca mostrar conta errada.
                stageCounts[s] = Ui.Label("Count", cell, "", Theme.MonoBold, compactStages ? 11 : 13, Theme.Ink);
                stageCounts[s].rectTransform.Place(new Vector2(0, 0.5f), new Vector2(x, 0), new Vector2(60, 18));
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

                tags[s] = !string.IsNullOrEmpty(col.Def.stageTag) ? col.Def.stageTag : s == 0 ? "DEV" : "TST";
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

            for (int s = 0; s < stageCount; s++)
            {
                int total = Card.TotalWork(s);
                int done = Card.WorkDone(s);
                bool active = col.WorkStage == s;
                bool numeric = compactStages || total > MaxBlocks;
                for (int b = 0; b < blocks[s].Count; b++)
                {
                    var blk = blocks[s][b];
                    blk.gameObject.SetActive(!numeric && b < total);
                    // Preenchido = trabalho feito; claro = falta fazer.
                    blk.color = b < done ? (active ? Theme.Ok : Theme.Ink) : new Color(Theme.Ink.r, Theme.Ink.g, Theme.Ink.b, 0.28f);
                }
                stageCounts[s].text = !numeric ? "" : compactStages ? done + "/" + total : done + "/" + total + "D";
                stageCounts[s].color = active ? Theme.Ok : Theme.Ink;
                stageLabels[s].color = active ? Theme.Ink : Theme.InkMuted;
            }

            bool ready = col.Kind == ColumnKind.Work && Card.Remaining[col.WorkStage] == 0;
            readyEdge.enabled = ready;
            if (delivered)
            {
                status.text = "ENTREGUE · " + Card.CycleTime + "D";
                status.color = Card.CycleTime <= board.State.Def.targetCycleTime ? Theme.Ok : Theme.Partial;
            }
            else if (IsUnassigned(col))
            {
                // Escala manual (ADR-0068): sem ninguém, o cartão não anda ao encerrar o dia.
                status.text = "SEM RESPONSÁVEL";
                status.color = Theme.Partial;
            }
            else if (Card.Rejections > 0 && col.Kind == ColumnKind.Queue)
            {
                // Reprovado no QA (ADR-0064) com o WIP de Desenvolvimento cheio: espera no topo da fila.
                status.text = "REPROVADO NO QA · RETRABALHO";
                status.color = Theme.Error;
            }
            else if (Card.Rejections > 0 && col.Kind == ColumnKind.Work && Card.Remaining[col.WorkStage] > 0)
            {
                int left = Card.Remaining[col.WorkStage];
                status.text = "RETRABALHO · FALTA" + (left > 1 ? "M " : " ") + left + "D";
                status.color = Theme.Partial;
            }
            else if (Card.IsBlocked)
            {
                // Dependência descoberta (ADR-0062): o cartão espera o outro terminar o desenvolvimento.
                status.text = "TRAVADO · ESPERA " + Card.BlockedBy;
                status.color = Theme.Error;
            }
            else if (ready && board.State.Def.stalledAlert && Card.WaitingDays >= Tools.StalledDays)
            {
                // Melhoria do quadro (ADR-0053): pronto e parado há dias, ninguém puxou.
                status.text = "PARADO HÁ " + Card.WaitingDays + "D";
                status.color = Theme.Error;
            }
            else if (ready)
            {
                status.text = "PRONTO P/ PUXAR";
                status.color = Theme.Ok;
            }
            else if (Card.MissedDue)
            {
                status.text = "PRAZO PERDIDO";
                status.color = Theme.Error;
            }
            else if (Card.DueDay >= 0)
            {
                status.text = "PRAZO DIA " + Card.DueDay.ToString("00");
                status.color = Theme.Error;
            }
            else if (col.Kind == ColumnKind.Work)
            {
                int left = Card.Remaining[col.WorkStage];
                // Com equipe, o atraso põe quem estava no cartão em hora extra no dia seguinte (ADR-0063).
                status.text = Card.Delayed && board.State.HasTeam ? "ATRASOU · HORA EXTRA" : (Card.Delayed ? "ATRASOU · " : "") + "FALTA" + (left > 1 ? "M " : " ") + left + "D";
                status.color = Card.Delayed ? Theme.Error : Theme.InkMuted;
            }
            else
            {
                status.text = "";
            }
            // O rótulo do tipo só sai quando há status: a cor da faixa continua mostrando o tipo.
            kindLabel.enabled = status.text.Length == 0;
        }

        public void SetWidth(float width) => Rect.sizeDelta = new Vector2(width, Height);

        /// <summary>Mostra (ou esconde, com -1) o rosto do integrante que está com o cartão.</summary>
        public void SetWorker(int member)
        {
            bool on = member >= 0;
            if (on) face.sprite = Crew.Head(member);
            if (face.enabled == on) return;
            face.enabled = on;
            var r = title.rectTransform;
            r.offsetMax = new Vector2(on ? -56 : -14, r.offsetMax.y);
            if (on) Tween.Pop(face.transform, 1.2f, 0.25f);
        }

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
