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
            Assert.IsTrue(IsActive(GameText.Get("newcampaign.title")), "O menu abre na fundação da empresa.");
        }

        [UnityTest]
        public IEnumerator Office_ShowsTheCompany_UsesBankAndHr()
        {
            CompanyStore.StartNew("Teste e Cia", Gameplay.Difficulty.Facil);
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return null;
            yield return null;
            Assert.IsFalse(IsActive("Campaign"), "Empresa nova não abre o painel de falência.");

            // ADR-0058: o caixa no topo abre o menu da empresa; as abas trocam entre visão geral, finanças e stack.
            Click("OverviewBoard");
            yield return null;
            Assert.IsTrue(IsActive("OverviewPanel"), "O quadro da parede abre a visão geral (ADR-0060).");
            Click("Close");
            yield return null;
            Click("TileFinance");
            yield return null;
            Click("View2");
            yield return null;
            Click("Take0");
            yield return null;
            Assert.AreEqual(1, CompanyStore.Current.Data.loans.Count, "Contratou o capital de giro em Finanças.");
            Click("Invest0");
            yield return null;
            Assert.AreEqual(10, CompanyStore.Current.Data.equity, "Aceitou o investimento-anjo.");

            Click("Close");
            yield return null;
            Click("TileUpgrades");
            yield return null;
            // ADR-0067: o nobreak é o nível I de Entrega contínua, na aba Infraestrutura.
            Click("Tab" + ToolTab.Infrastructure);
            yield return null;
            Click("Takeentrega");
            yield return null;
            Assert.IsTrue(CompanyStore.Current.HasUpgrade(Tools.Backup), "Comprou o nobreak em Melhorias.");
            Click("Close");
            yield return null;

            // A mesa vazia abre a vaga; com a vaga aberta, os candidatos aparecem.
            Click("EmptyDesk0");
            yield return null;
            Click("OpenVacancy");
            yield return null;
            Assert.IsTrue(CompanyStore.Current.IsRecruiting);
            Click("Interview0");
            yield return null;
            Click("Hire0");
            yield return null;
            Assert.AreEqual(4, CompanyStore.Current.Data.team.Count, "Contratou um candidato.");
        }

        /// <summary>ADR-0052 e ADR-0058: o café ainda manda alguém para a pausa; o resto do canto é cenário.</summary>
        [UnityTest]
        public IEnumerator Office_SceneObjects_ShowTips_WithoutChangingTheCompany()
        {
            CompanyStore.StartNew("Teste e Cia", Gameplay.Difficulty.Normal);
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return null;
            yield return null;
            int cash = CompanyStore.Current.Cash;

            Assert.IsNull(GameObject.Find("Prop Server").GetComponent<UI.SceneObject>(), "O servidor é só cenário (ADR-0058).");
            Click("Coffee");
            yield return null;
            Assert.AreEqual(GameText.Get("office.tip.coffee"), GameObject.Find("Message").GetComponent<Text>().text);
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
            // ADR-0061: a equipe anda até a porta antes de o quadro abrir.
            for (float t = 0; t < 8 && SceneManager.GetActiveScene().name != GameSession.GameScene; t += Time.unscaledDeltaTime) yield return null;

            Assert.IsTrue(CompanyStore.Current.HasActive, "O contrato fica aberto.");
            Assert.Greater(CompanyStore.Current.Cash, cash, "O sinal entra no caixa.");
            Assert.IsTrue(GameSession.OfficeRun);
            Assert.AreEqual(GameSession.GameScene, SceneManager.GetActiveScene().name);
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
