using KanbanFactory.Gameplay;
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
            CompanyStore.ResetCache();
            OptionsStore.Reset();
        }

        [TearDown]
        public void ForgetOptions()
        {
            OptionsStore.Reset();
            CompanyStore.ResetCache();
        }

        [UnityTest]
        public IEnumerator Menu_OpensCreditsWithTheDev()
        {
            yield return LoadMenu();

            Click("Credits");
            yield return null;
            Assert.IsTrue(IsActive("CRÉDITOS"), "Os créditos abrem.");
            Assert.IsTrue(IsActive("DevSite"), "O cartão do dev tem o link do site.");

            Click("Close");
            yield return null;
            Assert.IsFalse(IsActive("CRÉDITOS"), "Fechar esconde o painel.");
        }

        [UnityTest]
        public IEnumerator Play_WithoutSave_FoundsACompanyWithNameAndDifficulty()
        {
            yield return LoadMenu();

            Click("Play");
            yield return null;
            Assert.IsTrue(IsActive(GameText.Get("newcampaign.title")), "Sem save, JOGAR abre a fundação da empresa.");

            Object.FindAnyObjectByType<UI.NewCampaignPanel>().SetName("fluxo software");
            Click("Difficulty2");
            Click("StartCampaign");
            yield return null;
            yield return null;

            Assert.IsTrue(CompanyStore.HasCampaign);
            Assert.AreEqual("FLUXO SOFTWARE", CompanyStore.Current.Data.name);
            Assert.AreEqual(Gameplay.Difficulty.Dificil, CompanyStore.Current.Data.difficulty);
            Assert.AreEqual(GameSession.OfficeScene, SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator Play_WithSaves_ContinuesTheLast_AndLoadOpensAnother()
        {
            var first = CompanyStore.StartNew("Primeira", Gameplay.Difficulty.Facil);
            CompanyStore.StartNew("Segunda", Gameplay.Difficulty.Normal);
            CompanyStore.ResetCache();
            yield return LoadMenu();

            Click("Load");
            yield return null;
            Assert.IsTrue(IsActive(GameText.Get("load.title")));
            Click("Open1");
            yield return null;
            yield return null;

            Assert.AreEqual(first.Data.id, CompanyStore.Current.Data.id, "A segunda linha é a mais antiga.");
            Assert.AreEqual(GameSession.OfficeScene, SceneManager.GetActiveScene().name);

            yield return LoadMenu();
            Click("Play");
            yield return null;
            yield return null;
            Assert.AreEqual("PRIMEIRA", CompanyStore.Current.Data.name, "JOGAR continua a última aberta.");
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

        static IEnumerator LoadMenu()
        {
            SceneManager.LoadScene(GameSession.MenuScene);
            yield return null;
            yield return null;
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
