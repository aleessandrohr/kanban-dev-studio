using System.Collections;
using KanbanFactory.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KanbanFactory.Tests
{
    /// <summary>Fumaça da daily (ADR-0036): com equipe, o dia 1 começa pela daily e ela fecha para o quadro.</summary>
    public class DailySmokeTests
    {
        [SetUp]
        public void UseTeamMode()
        {
            Storage.Use(new MemoryStorage());
            GameSession.TeamMode = true;
            GameSession.OfficeRun = false;
            GameSession.SkipDaily = false;
        }

        [TearDown]
        public void Restore()
        {
            GameSession.TeamMode = false;
            GameSession.SkipDaily = false;
        }

        [UnityTest]
        public IEnumerator TeamGame_StartsWithTheDaily()
        {
            SceneManager.LoadScene(GameSession.GameScene);
            yield return null;
            yield return null;

            Click("Start");
            yield return null;
            Assert.IsTrue(IsActive("Daily"), "Com equipe, o dia começa pela daily.");

            Click("Overtime0");
            yield return null;
            Click("CloseDaily");
            yield return null;
            Assert.IsFalse(IsActive("Daily"), "Fechar a daily volta ao quadro.");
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
