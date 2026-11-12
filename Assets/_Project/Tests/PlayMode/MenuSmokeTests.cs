using System.Collections;
using KanbanFactory.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KanbanFactory.Tests
{
    /// <summary>Fumaça do menu: a cena abre e os painéis de histórico e créditos abrem e fecham.</summary>
    public class MenuSmokeTests
    {
        [SetUp]
        public void UseMemoryStorage()
        {
            Storage.Use(new MemoryStorage());
            ProgressStore.ResetCache();
        }

        [UnityTest]
        public IEnumerator Menu_OpensHistoryAndCredits()
        {
            yield return LoadMenu();

            Click("History");
            yield return null;
            Assert.IsTrue(IsActive("HISTÓRICO"), "O histórico abre.");

            Click("Credits");
            yield return null;
            Assert.IsTrue(IsActive("CRÉDITOS"), "Os créditos abrem.");
            Assert.IsFalse(IsActive("HISTÓRICO"), "Só um painel por vez.");

            Click("Close");
            yield return null;
            Assert.IsFalse(IsActive("CRÉDITOS"), "Fechar esconde o painel.");
        }

        [UnityTest]
        public IEnumerator ModeButton_TogglesTheTeamMode()
        {
            GameSession.TeamMode = false;
            yield return LoadMenu();

            Click("Mode");
            yield return null;

            Assert.IsTrue(GameSession.TeamMode);
            GameSession.TeamMode = false;
        }

        static IEnumerator LoadMenu()
        {
            SceneManager.LoadScene(GameSession.MenuScene);
            yield return null;
            yield return null;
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
