using System.Collections;
using KanbanFactory.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KanbanFactory.Tests
{
    /// <summary>Fumaça do menu: a cena abre, os painéis abrem e fecham e as opções gravam e apagam os dados.</summary>
    public class MenuSmokeTests
    {
        [SetUp]
        public void UseMemoryStorage()
        {
            Storage.Use(new MemoryStorage());
            ProgressStore.ResetCache();
            OptionsStore.Reset();
        }

        [TearDown]
        public void ForgetOptions() => OptionsStore.Reset();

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
        public IEnumerator Options_SaveOnTheSpot_AndEraseNeedsTwoClicks()
        {
            yield return LoadMenu();
            Storage.Current.Write(TutorialStore.Key, "2");

            Click("Options");
            yield return null;
            Assert.IsTrue(IsActive("OPÇÕES"), "As opções abrem.");
            Click("VolumeDown");
            Assert.AreEqual(6, OptionsStore.Current.volume);
            StringAssert.Contains("\"volume\":6", Storage.Current.Read(OptionsStore.Key), "Gravou na hora.");

            Click("Erase");
            Assert.AreEqual("2", Storage.Current.Read(TutorialStore.Key), "O primeiro clique só pede confirmação.");
            Click("Erase");
            yield return null;
            yield return null;

            Assert.IsNull(Storage.Current.Read(TutorialStore.Key));
            Assert.IsNull(Storage.Current.Read(OptionsStore.Key));
            Assert.AreEqual(7, OptionsStore.Current.volume, "Voltou ao padrão.");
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
