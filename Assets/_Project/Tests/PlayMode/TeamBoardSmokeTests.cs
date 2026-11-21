using System.Collections;
using KanbanFactory.Core;
using KanbanFactory.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KanbanFactory.Tests
{
    /// <summary>Fumaça do quadro com equipe (ADR-0062, ADR-0063): sem daily; clicar numa pessoa abre o perfil, a folga funciona e ele fecha.</summary>
    public class TeamBoardSmokeTests
    {
        [SetUp]
        public void UseTeamMode()
        {
            Storage.Use(new MemoryStorage());
            GameSession.TeamMode = true;
            GameSession.OfficeRun = false;
        }

        [TearDown]
        public void Restore() => GameSession.TeamMode = false;

        [UnityTest]
        public IEnumerator TeamGame_HasNoDaily_AndThePersonMenuOpens()
        {
            SceneManager.LoadScene(GameSession.GameScene);
            yield return null;
            yield return null;

            Click("Start");
            yield return null;
            Assert.IsFalse(IsActive("Daily"), "A daily saiu do jogo.");

            var workers = Object.FindObjectsByType<WorkerView>(FindObjectsInactive.Exclude);
            Assert.IsNotEmpty(workers, "A equipe aparece no quadro.");
            foreach (var w in workers)
            {
                if (IsActive("DevMenu")) break;
                ExecuteEvents.Execute(w.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
            }
            yield return null;
            Assert.IsTrue(IsActive("DevMenu"), "Clicar na pessoa abre o menu dela.");

            Click("DevRest");
            yield return null;
            Assert.IsNull(GameObject.Find("DevOvertime"), "Hora extra não se escolhe: acontece depois de um atraso (ADR-0063).");
            Click("CloseDevMenu");
            yield return null;
            Assert.IsFalse(IsActive("DevMenu"), "Fechar o menu volta ao quadro.");
        }

        [UnityTest]
        public IEnumerator WeeklyBoard_HighlightsTheExistingCrewOnClickAndDrag()
        {
            CompanyStore.ResetCache();
            CompanyStore.StartNew(Gameplay.Difficulty.Normal);
            var company = CompanyStore.Current;
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            GameSession.OfficeRun = true;
            SceneManager.LoadScene(GameSession.GameScene);
            yield return null;
            yield return null;

            var board = Object.FindAnyObjectByType<BoardView>();
            var state = board.State;
            state.Begin();
            var card = state.Board.Columns[0].Cards[0];
            state.TryMove(card.Id, 1);
            state.TryMove(card.Id, 2);
            yield return null;

            var view = board.ViewOf(card.Id);
            view.GetComponentInChildren<Button>().onClick.Invoke();
            Assert.IsTrue(IsActive("StaffPrompt"));
            Assert.IsFalse(IsActive("AssignMenu"));
            var workers = Object.FindObjectsByType<WorkerView>(FindObjectsInactive.Exclude);
            int highlighted = 0;
            foreach (var worker in workers)
                if (worker.transform.Find("Figure/EligibleStaff")?.gameObject.activeInHierarchy == true)
                {
                    Assert.AreEqual(Gameplay.Skill.Development, worker.Area);
                    highlighted++;
                }
            Assert.AreEqual(2, highlighted);
            var owner = state.Team.Members[0];
            var workerA = System.Array.Find(workers, w => w.Area == owner.Def.skill && w.Member == owner.Def.appearance);
            ExecuteEvents.Execute(workerA.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
            Assert.IsFalse(IsActive("StaffPrompt"));
            Assert.IsTrue(owner.HasCard(card.Id));

            var substitute = state.Team.Members[1];
            var workerB = System.Array.Find(workers, w => w.Area == substitute.Def.skill && w.Member == substitute.Def.appearance);
            Vector2 position = RectTransformUtility.WorldToScreenPoint(null, workerB.Rect.TransformPoint(workerB.Rect.rect.center));
            var pointer = new PointerEventData(EventSystem.current) { position = position };
            view.OnBeginDrag(pointer);
            Assert.IsTrue(workerB.transform.Find("Figure/EligibleStaff").gameObject.activeInHierarchy);
            view.OnEndDrag(pointer);
            Assert.AreEqual(2, card.ColumnIndex);
            Assert.IsTrue(substitute.HasCard(card.Id));
            Assert.IsFalse(owner.HasCard(card.Id));

            view.GetComponentInChildren<Button>().onClick.Invoke();
            Click("RemoveAssignee");
            Assert.IsEmpty(state.Team.On(card));
            Assert.IsFalse(IsActive("StaffPrompt"));
            GameSession.OfficeRun = false;
            CompanyStore.ResetCache();
        }

        static void Click(string buttonName)
        {
            foreach (var b in Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude))
            {
                if (b.name != buttonName) continue;

                b.onClick.Invoke();
                return;
            }
            Assert.Fail("Botão não encontrado: " + buttonName);
        }

        static bool IsActive(string objectName)
        {
            var go = GameObject.Find(objectName);
            return go != null && go.activeInHierarchy;
        }
    }
}
