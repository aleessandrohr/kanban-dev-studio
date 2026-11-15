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

            var workers = Object.FindObjectsByType<WorkerView>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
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

        static void Click(string buttonName)
        {
            foreach (var b in Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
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
