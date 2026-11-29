using System.Collections;
using System.IO;
using UnityEngine;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;

namespace KanbanFactory.UI
{
    public partial class GameScreen
    {
        IEnumerator AutoRun()
        {
            var dir = GameSession.AutoShotDir;
            yield return new WaitForSeconds(0.8f);
            yield return Shot(dir, "02_briefing");
            OnBegin();
            if (GameSession.HasArg("-dragtest")) yield return DragTest();
            bool shotEvent = false, shotError = false, shotBoard = false;
            int steps = 0;
            while (state.Phase != GamePhase.Result && steps < 600)
            {
                if (state.Phase == GamePhase.Event && !shotEvent)
                {
                    yield return new WaitForSeconds(0.6f);
                    yield return Shot(dir, "05_evento");
                    shotEvent = true;
                    state.RequestHint();
                    yield return new WaitForSeconds(0.4f);
                    yield return Shot(dir, "06_dica");
                }
                if (steps == 14 && !shotError)
                {
                    // Erro proposital para registrar o feedback: pular etapa a partir do Backlog.
                    var first = state.Board.Columns[0].Cards.Count > 0 ? state.Board.Columns[0].Cards[0] : null;
                    if (first != null) state.TryMove(first.Id, 2);
                    yield return new WaitForSeconds(0.7f);
                    yield return Shot(dir, "04_erro");
                    shotError = true;
                }
                if (steps == 30 && !shotBoard)
                {
                    yield return new WaitForSeconds(0.5f);
                    yield return Shot(dir, "03_quadro");
                    shotBoard = true;
                }
                AutoPlayer.Step(state);
                steps++;
                yield return new WaitForSeconds(dir != null ? 0.05f : 0.12f);
            }
            yield return new WaitForSeconds(2.6f);
            yield return Shot(dir, "07_resultado");
            if (dir != null)
            {
                Debug.Log("[autoshot] fim: " + state.EndReason + " score=" + state.Score + " json=" + lastJson);
                Application.Quit();
            }
        }

        /// <summary>-dragtest: exercita o arrasto (handlers do cartão e encaixe por coluna) com posições de tela.</summary>
        IEnumerator DragTest()
        {
            var card = state.Board.Columns[0].Cards[0];
            yield return Drag(card.Id, 2);
            Debug.Log("[dragtest] Backlog -> Desenv.: coluna=" + card.ColumnIndex + " erros=" + state.Log.Errors);
            yield return Drag(card.Id, 1);
            Debug.Log("[dragtest] Backlog -> A Fazer: coluna=" + card.ColumnIndex + " erros=" + state.Log.Errors);
            yield return new WaitForSeconds(0.4f);
            yield return Shot(GameSession.AutoShotDir, "08_arrasto");
        }

        IEnumerator Drag(string cardId, int column)
        {
            var view = board.ViewOf(cardId);
            var target = board.ColumnRect(column);
            Vector2 from = RectTransformUtility.WorldToScreenPoint(null, view.Rect.TransformPoint(view.Rect.rect.center));
            Vector2 to = RectTransformUtility.WorldToScreenPoint(null, target.TransformPoint(target.rect.center));
            var e = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) { position = from, pressPosition = from };
            view.OnBeginDrag(e);
            for (int i = 1; i <= 12; i++)
            {
                e.position = Vector2.Lerp(from, to, i / 12f);
                view.OnDrag(e);
                yield return null;
            }
            view.OnEndDrag(e);
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator Shot(string dir, string name)
        {
            if (dir == null) yield break;
            yield return new WaitForEndOfFrame();
            Directory.CreateDirectory(dir);
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, name + ".png"));
            yield return null;
            yield return null;
        }
    }
}
