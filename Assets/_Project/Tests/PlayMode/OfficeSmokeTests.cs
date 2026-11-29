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
        public IEnumerator Office_ShowsTheCompany_OpensFinanceAndUsesHr()
        {
            CompanyStore.StartNew("Teste e Cia", Gameplay.Difficulty.Facil);
            var company = CompanyStore.Current;
            company.Data.wellbeing.Add(new DeveloperWellbeing { id = company.Data.team[0].id, vacationWeeksLeft = 1 });
            company.Data.wellbeing.Add(new DeveloperWellbeing { id = company.Data.team[1].id, stamina = 10 });
            company.Data.wellbeing.Add(new DeveloperWellbeing { id = company.Data.team[2].id, stamina = 100, absentLastWeek = true });
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return null;
            yield return null;
            Assert.IsFalse(IsActive("Campaign"), "Empresa nova não abre o painel de falência.");
            var crew = GameObject.Find("Crew");
            var vacation = FindDeskWithState(crew, "quadro.column_view_team.ferias");
            Assert.That(vacation, Is.Not.Null, "A mesa indica férias mesmo com cansaço alto.");
            Assert.That(FindDeskWithState(crew, "crew.exhausted"), Is.Not.Null);
            Assert.That(FindDeskWithState(crew, "pessoas.availability.absence_short"), Is.Not.Null);
            var emptyDesk = GameObject.Find("EmptyDesk0");
            Assert.That(emptyDesk, Is.Not.Null);

            var overview = GameObject.Find("OverviewBoard");
            Assert.That(overview.GetComponentsInChildren<Button>().Length, Is.EqualTo(1));
            Assert.That(overview.transform.Find("Metric0/Caption").GetComponent<Text>().text,
                Is.EqualTo(GameText.Get("office.cash")));
            Assert.That(overview.transform.Find("Metric4"), Is.Null);
            Assert.That(GameObject.Find("OverviewPanel"), Is.Null);
            foreach (var (button, destination) in new[] { ("TileTier", "TierPanel"), ("LastContract", "Projects"), ("OverviewBoard", "OverviewDetail") })
            {
                Click(button);
                yield return null;
                var panel = GameObject.Find(destination);
                Assert.That(panel, Is.Not.Null, button + " deve abrir " + destination);
                panel.transform.Find("Panel/Close").GetComponent<Button>().onClick.Invoke();
                Assert.That(panel.activeInHierarchy, Is.False);
            }
            Assert.That(FindDeskWithState(crew, "quadro.column_view_team.ferias"), Is.SameAs(vacation),
                "Abrir os painéis preserva o personagem e seu estado.");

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

            // A mesa abre as fichas, sem custo, e a entrevista revela só a escolhida.
            int cash = CompanyStore.Current.Cash;
            Click("EmptyDesk0");
            yield return null;
            Assert.That(GameObject.Find("EmptyDesk0"), Is.SameAs(emptyDesk));
            Assert.AreEqual(cash, CompanyStore.Current.Cash);
            Assert.That(GameObject.Find("Candidate2"), Is.Not.Null);
            Assert.That(emptyDesk.GetComponent<UI.WorkerView>().Area, Is.EqualTo(Skill.Testing));
            for (int i = 0; i < 3; i++)
                Assert.That(GameObject.Find("Candidate" + i).transform.Find("Area").GetComponent<Text>().text,
                    Is.EqualTo(GameText.Get("pessoas.people_panels.testes_qa")));
            Assert.That(GameObject.Find("Details"), Is.Null);
            Assert.That(GameObject.Find("Profile0"), Is.Null);
            Assert.That(GameObject.Find("Hire1").GetComponentInChildren<Text>().text,
                Is.EqualTo(GameText.Get("pessoas.recruit.blind_hire")));
            Click("Interview0");
            yield return null;
            Assert.AreEqual(cash - CompanyStore.Current.InterviewCost, CompanyStore.Current.Cash);
            Assert.That(GameObject.Find("Candidate0").transform.Find("Details/Points"), Is.Not.Null);
            Assert.That(GameObject.Find("Candidate1").transform.Find("Details"), Is.Null);
            Click("Hire1");
            yield return null;
            Assert.AreEqual(4, CompanyStore.Current.Data.team.Count, "Contratou um candidato.");
            Assert.That(emptyDesk == null, Is.True, "A contratação recalcula as mesas.");
        }

        static UI.WorkerView FindDeskWithState(GameObject crew, string stateKey)
        {
            string state = GameText.Get(stateKey);
            foreach (var worker in crew.GetComponentsInChildren<UI.WorkerView>())
            {
                var label = worker.transform.Find("State");
                if (label != null && label.GetComponent<Text>().text == state) return worker;
            }
            return null;
        }

        /// <summary>O clique nos objetos do escritório é ambiental e preserva o caixa.</summary>
        [UnityTest]
        public IEnumerator Office_SceneObjects_ShowTips_WithoutChangingTheCompany()
        {
            CompanyStore.StartNew("Teste e Cia", Gameplay.Difficulty.Normal);
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return null;
            yield return null;
            int cash = CompanyStore.Current.Cash;

            Assert.IsNotNull(GameObject.Find("Lounge"), "A área de descanso substitui a antiga porta do projeto.");
            Assert.IsNull(GameObject.Find("Door"), "A porta duplicada da sala do projeto foi removida.");
            Assert.IsNull(GameObject.Find("Prop Coffee").GetComponent<Button>(), "A pausa para o café é espontânea.");
            var message = GameObject.Find("Message").GetComponent<Text>();
            foreach (string name in new[] { "Server", "Shelf", "Plant" })
            {
                var item = GameObject.Find(name);
                Assert.That(item, Is.Not.Null);
                Assert.That(item.transform.Find("Hint"), Is.Null);
                Assert.That(item.transform.Find("HoverFrame"), Is.Null);
                string previous = message.text;
                Click(name);
                Assert.That(message.text, Is.Not.EqualTo(previous));
            }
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
            // Aceitar o contrato abre o quadro diretamente.
            for (float t = 0; t < 8 && SceneManager.GetActiveScene().name != GameSession.GameScene; t += Time.unscaledDeltaTime) yield return null;

            Assert.IsTrue(CompanyStore.Current.HasActive, "O contrato fica aberto.");
            Assert.Greater(CompanyStore.Current.Cash, cash, "O sinal entra no caixa.");
            Assert.IsTrue(GameSession.OfficeRun);
            Assert.AreEqual(GameSession.GameScene, SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator SavedPhasedContract_ContinuesItsSecondPhaseDirectlyOnTheBoard()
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
            company.Active.rulesVersion = OfficeContent.RevisedProductionRules;
            company.Active.sequentialDelivery = true;
            company.Data.boardSeed = 7102;
            company.Active.days = 120;
            GameSession.OfficeRun = true;
            SceneManager.LoadScene(GameSession.GameScene);
            yield return null;
            yield return null;

            var board = Object.FindFirstObjectByType<UI.BoardView>();
            var state = board.State;
            Assert.IsTrue(state.Def.sequentialDelivery);
            // Beta.76: o contrato grande tem o escopo da proposta, e o quadro abre só com os cartões da fase I.
            Assert.AreEqual(offer.cards, state.TotalCards);
            int firstPhase = System.Array.FindAll(state.Def.cards, c => c.milestone == 1).Length;
            Assert.AreEqual(firstPhase, state.Board.CardCount);
            Assert.AreEqual((0, firstPhase, 0), state.ContractProgress());
            Assert.IsFalse(IsActive("Map"));
            Assert.IsFalse(IsActive("Milestone"));

            Click("Start");
            Assert.IsTrue(state.Team.IsAuto(state.Board.Columns[2]));
            Assert.IsTrue(state.Team.IsAuto(state.Board.Columns[3]));
            Assert.IsFalse(state.SetAutoStaffing(2, false));
            for (int i = 0; i < 1000 && (state.Phase == GamePhase.Playing || state.Phase == GamePhase.Event); i++)
                AutoPlayer.Step(state, true);
            Assert.AreEqual(GamePhase.PhaseAccepted, state.Phase);
            int week = state.Day;
            int cash = state.Budget;
            int reputation = company.ReputationPoints;
            Assert.IsTrue(IsActive("Receipt"));
            Assert.IsTrue(IsActive("ProjectFeedback"));
            Assert.IsFalse(IsActive("ProjectMedals"));

            Click("Replay");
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
            // Só o aditivo de escopo da fase I (pedido urgente) continua em Pronto; ele não conta na fase II.
            int carried = next.ScopeAdditions.Count;
            Assert.AreEqual(carried, next.Board.DoneColumn.Count);
            int secondPhase = offer.cards - firstPhase;
            Assert.AreEqual((0, secondPhase, secondPhase + carried), next.ContractProgress());
            Assert.AreEqual(reputation, company.ReputationPoints);
            Assert.IsNull(company.Last);

            Click("Start");
            for (int i = 0; i < 1000 && (next.Phase == GamePhase.Playing || next.Phase == GamePhase.Event); i++)
                AutoPlayer.Step(next, true);
            Assert.AreEqual(EndReason.AllDelivered, next.Result?.Reason);
            yield return new WaitForSeconds(1);
            // ADR-0106, etapa 4: a entrega tem o que o cliente disse, o acerto e a retrospectiva; sem medalhas.
            Assert.IsTrue(IsActive("Column0"));
            Assert.IsTrue(IsActive("Column1"));
            Assert.IsTrue(IsActive("Column2"));
            Assert.IsFalse(IsActive("Receipt"));
            var settlement = company.Last;
            Assert.AreEqual(offer.cards + next.ScopeAdditions.Count, settlement.total);
            Assert.AreEqual(state.Milestones[0].Paid, settlement.milestonePaid);
            Assert.AreEqual(company.Data.cash, settlement.cashAfter);
            Assert.AreEqual(company.Position, settlement.positionAfter);
            // ADR-0106: a reputação vem da nota do cliente, não da pontuação do quadro.
            Assert.IsNotNull(next.Result.Rating);
            Assert.AreEqual(ClientRating.ReputationPoints(next.Result), settlement.reputationAfter - reputation);
            Assert.IsFalse(IsActive("ProjectMedals"));
            CollectionAssert.Contains(settlement.milestones, "primeira-entrega");
            Assert.IsTrue(IsActive("Milestones"), "O primeiro contrato entregue conquista o primeiro marco da empresa.");
        }

        [UnityTest]
        public IEnumerator DeveloperScenario_PlaysToSmallAndReturnsToTheOriginalCampaign()
        {
            var original = CompanyStore.StartNew("Campanha original", Gameplay.Difficulty.Normal);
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
            Assert.IsFalse(original.HasActive);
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
