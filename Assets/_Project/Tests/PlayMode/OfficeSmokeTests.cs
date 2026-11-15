using System.Collections;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KanbanFactory.Tests
{
    /// <summary>Fumaça do escritório (ADR-0043): o mural abre e aceitar um contrato leva ao quadro.</summary>
    public class OfficeSmokeTests
    {
        [SetUp]
        public void UseMemoryStorage()
        {
            Storage.Use(new MemoryStorage());
            CompanyStore.ResetCache();
            GameSession.OfficeRun = false;
        }

        [TearDown]
        public void Clear()
        {
            GameSession.OfficeRun = false;
            CompanyStore.ResetCache();
        }

        [UnityTest]
        public IEnumerator Office_WithoutCampaign_SendsToTheMenuToFoundACompany()
        {
            SceneManager.LoadScene(GameSession.OfficeScene);
            for (int i = 0; i < 5; i++) yield return null;

            Assert.AreEqual(GameSession.MenuScene, SceneManager.GetActiveScene().name);
            Assert.IsTrue(IsActive(Texts.Get("newcampaign.title")), "O menu abre na fundação da empresa.");
        }

        [UnityTest]
        public IEnumerator Office_ShowsTheCompany_UsesBankAndHr()
        {
            CompanyStore.StartNew("Teste e Cia", Gameplay.Difficulty.Facil);
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return null;
            yield return null;
            Assert.IsFalse(IsActive("Campaign"), "Empresa nova não abre o painel de falência.");

            Click("BankDesk");
            yield return null;
            Click("Take0");
            yield return null;
            Assert.AreEqual(1, CompanyStore.Current.Data.loans.Count, "Contratou o capital de giro no banco.");
            Click("Close");
            yield return null;

            Click("ToolsPlate");
            yield return null;
            Click("Upgrade" + Tools.Backup);
            yield return null;
            Assert.IsTrue(CompanyStore.Current.HasUpgrade(Tools.Backup), "Comprou o nobreak em Stack e processos.");
            Click("Close");
            yield return null;

            Click("HrDesk");
            yield return null;
            Click("Hire0");
            yield return null;
            Assert.AreEqual(4, CompanyStore.Current.Data.team.Count, "Contratou um candidato.");
        }

        /// <summary>ADR-0052: objetos do cenário são clicáveis; a estante e o café mostram dicas sem mudar a empresa.</summary>
        [UnityTest]
        public IEnumerator Office_SceneObjects_ShowTips_WithoutChangingTheCompany()
        {
            CompanyStore.StartNew("Teste e Cia", Gameplay.Difficulty.Normal);
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return null;
            yield return null;
            int cash = CompanyStore.Current.Cash;

            Assert.IsNotNull(GameObject.Find("Server").GetComponent<UI.SceneObject>());
            Click("Shelf");
            yield return null;
            Assert.AreEqual(Texts.Get("office.tip.shelf"), GameObject.Find("Message").GetComponent<Text>().text);
            Click("Coffee");
            yield return null;
            Assert.AreEqual(cash, CompanyStore.Current.Cash);
        }

        [UnityTest]
        public IEnumerator Office_OpensMuralAndAcceptsAContract()
        {
            CompanyStore.StartNew(Gameplay.Difficulty.Normal);
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return null;
            yield return null;

            Click("Mural");
            yield return null;
            Assert.IsTrue(IsActive("Offers"), "O mural abre as propostas.");

            int cash = CompanyStore.Current.Cash;
            Click("Accept1");
            yield return null;
            yield return null;

            Assert.IsTrue(CompanyStore.Current.HasActive, "O contrato fica aberto.");
            Assert.Greater(CompanyStore.Current.Cash, cash, "O sinal entra no caixa.");
            Assert.IsTrue(GameSession.OfficeRun);
            Assert.AreEqual(GameSession.GameScene, SceneManager.GetActiveScene().name);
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
