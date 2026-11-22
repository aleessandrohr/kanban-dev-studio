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
            Assert.IsNull(GameObject.Find("Prop Coffee").GetComponent<UI.SceneObject>(), "A máquina de café é só cenário.");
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

        [UnityTest]
        public IEnumerator WeeklyLargeContract_ReturnsToOfficeThenOpensItsSecondPhase()
        {
            CompanyStore.StartNew(Difficulty.Normal);
            var company = CompanyStore.Current;
            company.Data.tier = Tiers.Giant;
            company.Data.completed = 12;
            company.Data.cash = 1000000;
            company.Data.upgrades.Add(Tools.AutoDev);
            company.Data.upgrades.Add(Tools.AutoQa);
            for (int i = 0; i < 5; i++)
                company.Data.team.Add(new DeveloperDef("phase-test-" + i, "Pessoa " + i, Seniority.Senior,
                    i % 2 == 0 ? Skill.Testing : Skill.Development, 0));
            var offer = company.Offers[2];
            Assert.IsTrue(company.Accept(offer.id));
            // Este cenário verifica a integração das duas fases. O prazo comercial é calibrado no simulador.
            company.Data.boardSeed = 7102;
            company.Active.days = 36;
            GameSession.OfficeRun = true;
            SceneManager.LoadScene(GameSession.GameScene);
            yield return null;
            yield return null;

            var board = Object.FindFirstObjectByType<UI.BoardView>();
            var state = board.State;
            Assert.IsTrue(state.Def.sequentialDelivery);
            Assert.AreEqual(10, state.TotalCards);
            Assert.AreEqual(5, state.Board.CardCount);
            Assert.AreEqual((0, 5, 0), state.ContractProgress());
            Assert.IsFalse(IsActive("Map"));
            Assert.IsFalse(IsActive("Milestone"));

            Click("Start");
            Assert.IsTrue(state.SetAutoStaffing(2, true));
            Assert.IsTrue(state.SetAutoStaffing(3, true));
            for (int i = 0; i < 200 && (state.Phase == GamePhase.Playing || state.Phase == GamePhase.Event); i++)
                AutoPlayer.Step(state, true);
            Assert.AreEqual(GamePhase.PhaseAccepted, state.Phase);
            int week = state.Day;
            int cash = state.Budget;
            int reputation = company.ReputationPoints;
            Assert.IsTrue(IsActive("Receipt"));
            Assert.IsTrue(IsActive("ProjectFeedback"));
            Assert.IsFalse(IsActive("ProjectMedals"));
            Click("Replay");
            yield return null;
            yield return null;
            Assert.AreEqual(GameSession.OfficeScene, SceneManager.GetActiveScene().name);
            Assert.AreEqual(GamePhase.BetweenPhases, company.ResumeProject().Phase);
            // A porta só aceita cliques depois que a equipe volta às mesas.
            yield return new WaitForSeconds(3);
            Click("Enter");
            for (float time = 0; time < 8 && SceneManager.GetActiveScene().name != GameSession.GameScene; time += Time.unscaledDeltaTime)
                yield return null;
            yield return null;
            yield return null;

            Assert.AreEqual(GameSession.GameScene, SceneManager.GetActiveScene().name);
            var next = Object.FindFirstObjectByType<UI.BoardView>().State;
            Assert.AreEqual(2, next.ContractPhaseIndex);
            Assert.AreEqual(GamePhase.Briefing, next.Phase);
            Assert.AreEqual(week, next.Day);
            Assert.AreEqual(cash, next.Budget);
            Assert.AreEqual(0, next.Board.DoneColumn.Count);
            Assert.AreEqual((0, 5, 5), next.ContractProgress());
            Assert.AreEqual(reputation, company.ReputationPoints);
            Assert.IsNull(company.Last);

            Click("Start");
            for (int i = 0; i < 300 && (next.Phase == GamePhase.Playing || next.Phase == GamePhase.Event); i++)
                AutoPlayer.Step(next, true);
            Assert.AreEqual(EndReason.AllDelivered, next.Result?.Reason);
            yield return new WaitForSeconds(1);
            Assert.IsTrue(IsActive("Receipt"));
            var settlement = company.Last;
            Assert.AreEqual(offer.cards, settlement.total);
            Assert.AreEqual(state.Milestones[0].Paid, settlement.milestonePaid);
            Assert.AreEqual(company.Data.cash, settlement.cashAfter);
            Assert.AreEqual(company.Position, settlement.positionAfter);
            Assert.AreEqual(next.Result.Score, settlement.reputationAfter - reputation);
            Assert.IsTrue(IsActive("ProjectMedals"));
        }

        [UnityTest]
        public IEnumerator DeveloperScenario_PlaysToSmallAndReturnsToTheOriginalCampaign()
        {
            var original = CompanyStore.StartNew("Campanha original", Gameplay.Difficulty.Normal);
            Assert.IsTrue(original.Accept(original.Offers[0].id));
            Assert.IsTrue(CompanyStore.Save());
            string originalId = original.Data.id;
            var storage = Storage.Current;
            string snapshot = storage.Read(CompanyStore.SlotKey(originalId));
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return null;
            yield return null;

            GameObject.Find("OfficeCanvas").transform.Find("DevPanel").gameObject.SetActive(true);
            Click("Tier2");
            float timeout = Time.realtimeSinceStartup + 60;
            while (!CompanyStore.IsScenario && Time.realtimeSinceStartup < timeout) yield return null;
            Assert.IsTrue(CompanyStore.IsScenario);
            yield return null;
            yield return null;

            var preview = CompanyStore.Current;
            Assert.AreEqual(Tiers.Small, preview.Tier);
            Assert.GreaterOrEqual(preview.Data.completed, 5);
            Assert.AreEqual(5, preview.Data.team.Count);
            Assert.IsTrue(preview.Data.team.Exists(d => d.seniority > Seniority.Junior));
            Assert.IsTrue(preview.HasUpgrade(Tools.Backup));
            Assert.IsNotNull(preview.Last);
            Assert.Greater(preview.Data.campaignWeeksPlayed, 0);
            Assert.IsFalse(preview.HasActive);
            Assert.IsTrue(CompanyStore.Save());
            Assert.AreEqual(originalId, CompanyStore.LastId(storage));
            Assert.AreEqual(snapshot, storage.Read(CompanyStore.SlotKey(originalId)));

            GameObject.Find("OfficeCanvas").transform.Find("DevPanel").gameObject.SetActive(true);
            Click("LeaveScenario");
            yield return null;
            yield return null;
            Assert.IsFalse(CompanyStore.IsScenario);
            Assert.AreSame(original, CompanyStore.Current);
            Assert.IsTrue(original.HasActive);
            Assert.AreEqual(snapshot, storage.Read(CompanyStore.SlotKey(originalId)));
        }

        [UnityTest]
        public IEnumerator WeeklyContract_ShowsTheClientOfferAndStartsAnExtraWeek()
        {
            var company = CompanyStore.StartNew(Difficulty.Normal);
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            company.Active.days = 1;
            GameSession.OfficeRun = true;
            SceneManager.LoadScene(GameSession.GameScene);
            yield return null;
            yield return null;

            Click("Start");
            var state = Object.FindFirstObjectByType<UI.BoardView>().State;
            state.EndDay();
            state.EndDay();
            Assert.AreEqual(GamePhase.DeadlineReview, state.Phase);
            Assert.IsTrue(IsActive("DeadlineReview"));
            int originalFine = state.DeadlineFine;
            Assert.Greater(originalFine, 0);
            Click("ExtendContract");
            Assert.IsFalse(IsActive("DeadlineReview"));
            Assert.AreEqual(2, state.Day);
            Assert.AreEqual(2, state.FinalDeadline);
            Assert.AreEqual(originalFine, company.ResumeProject().DeadlineFine);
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
