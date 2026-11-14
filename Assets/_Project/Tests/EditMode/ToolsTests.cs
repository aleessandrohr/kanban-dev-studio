using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0053 e ADR-0056: estações, licenças por projeto, plano de IA e ferramentas que mudam o quadro.</summary>
    public class ToolsTests
    {
        [Test]
        public void NewCompany_HasOneSeatPerPerson_AndTheRepository()
        {
            var c = Company.New(Difficulty.Normal);

            Assert.AreEqual(Tools.StartSeats, c.Data.seats);
            Assert.IsFalse(c.HasFreeSeat);
            Assert.IsTrue(c.HasLicense(Tools.Repo));
            Assert.AreEqual(AiPlan.None, c.Data.aiPlan);
        }

        [Test]
        public void Hire_NeedsAFreeSeat_AndSeatsGetPricier()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.IsFalse(c.Hire(c.Candidates[0].id), "Sem estação livre.");

            int first = c.SeatPrice, cash = c.Cash;
            Assert.IsTrue(c.BuySeat());
            Assert.AreEqual(cash - first, c.Cash);
            Assert.Greater(c.SeatPrice, first, "A próxima estação custa mais.");
            Assert.IsTrue(c.Hire(c.Candidates[0].id));
        }

        [Test]
        public void Seats_StopAtTheMaximumTeam()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.cash = 1000000;
            c.Data.tier = Tiers.Large;
            while (c.BuySeat()) { }

            Assert.AreEqual(CampaignRules.MaxTeam, c.Data.seats);
        }

        [Test]
        public void Licenses_AreADailyExpense_InThePayroll()
        {
            var c = Company.New(Difficulty.Normal);
            int payroll = c.Payroll;

            Assert.IsTrue(c.SetLicense(Tools.Cloud, true));

            Assert.AreEqual(payroll + Tools.License(Tools.Cloud).PerDay, c.Payroll);
            Assert.AreEqual(c.LicenseCostPerDay, c.BuildTeamDef().officeCostPerDay);
        }

        [Test]
        public void Accept_NeedsTheLicensesTheProjectAsks()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.completed = 2;
            c.Data.tier = Tiers.Micro;
            var offer = c.Offers[1];

            Assert.AreEqual(ProjectTemplates.Portal, offer.template);
            CollectionAssert.Contains(c.MissingFor(offer), Tools.Cloud);
            Assert.IsFalse(c.Accept(offer.id), "O portal é publicado: pede a nuvem.");
            Assert.AreEqual(0, c.MissingFor(c.Offers[0]).Count, "O sistema acadêmico só pede o repositório.");

            c.SetLicense(Tools.Cloud, true);
            Assert.IsTrue(c.Accept(offer.id));
        }

        [Test]
        public void AppProjects_AskForTestAutomation_ThatSpeedsUpQa()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.completed = 4;
            c.Data.tier = Tiers.Small;
            var app = c.Offers[1];
            Assert.AreEqual(ProjectTemplates.App, app.template);
            CollectionAssert.Contains(Tools.RequiredFor(app), Tools.TestKit);

            Assert.AreEqual(100, c.BuildTeamDef().tools.testPercent);
            c.SetLicense(Tools.TestKit, true);
            Assert.AreEqual(Tools.TestKitPercent, c.BuildTeamDef().tools.testPercent);
        }

        [Test]
        public void TestKit_RaisesOutputOnlyInTesting()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic, 0);
            def.team.testToolPercent = Tools.TestKitPercent;
            var team = new TeamState(def.team);
            var board = new Board(def.columns);
            var card = board.Add(new CardDef("T", "T", "", CardKind.Funcionalidade, 1, 1, 2), 0);
            var qa = team.Members.Find(m => m.Def.skill == Skill.Testing);
            int dev = team.GetOutput(qa, card, board, false);
            board.Move(card, board.IndexOf(Phase1Content.Test));

            int test = team.GetOutput(qa, card, board, false);

            Assert.AreEqual(team.LevelOf(qa).output * Tools.TestKitPercent / 100, test, 1);
            Assert.Less(dev, test);
        }

        [Test]
        public void AiPlan_SetsTheStrengthOfTheAi()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.completed = 2;
            c.Data.tier = Tiers.Medium;
            Assert.IsFalse(c.BuildTeamDef().aiAvailable, "Sem plano, sem IA.");

            c.SetAiPlan(AiPlan.Agent);
            var agent = c.BuildTeamDef();
            c.SetAiPlan(AiPlan.Assistant);
            var assistant = c.BuildTeamDef();

            Assert.IsTrue(agent.aiAvailable);
            Assert.Greater(agent.aiDevPercent, assistant.aiDevPercent);
            Assert.Greater(agent.aiUnreviewedBugModifier, assistant.aiUnreviewedBugModifier, "Mais ganho, mais risco sem revisão.");
            Assert.Greater(agent.aiLicensePerDay, assistant.aiLicensePerDay);
        }

        [Test]
        public void Upgrades_AreBoughtOnce_AndTurnOnTheirInformation()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.IsFalse(c.ForecastVisible, "Normal não mostra a simulação.");
            c.Data.tier = Tiers.Medium;
            int cash = c.Cash;

            Assert.IsTrue(c.BuyUpgrade(Tools.ForecastUpgrade));
            Assert.IsFalse(c.BuyUpgrade(Tools.ForecastUpgrade), "Só uma vez.");
            Assert.IsTrue(c.ForecastVisible);
            Assert.AreEqual(cash - Tools.UpgradePrice(Tools.Upgrade(Tools.ForecastUpgrade), c.Settings), c.Cash);

            Assert.IsTrue(c.BuyUpgrade(Tools.StalledUpgrade));
            c.Accept(c.Offers[0].id);
            Assert.IsTrue(c.CreateProject().stalledAlert);
        }

        [Test]
        public void ToolChanges_AreBlockedDuringAContract()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.cash = 100000;
            c.Accept(c.Offers[0].id);

            Assert.IsFalse(c.BuySeat());
            Assert.IsFalse(c.SetLicense(Tools.Cloud, true));
            Assert.IsFalse(c.SetAiPlan(AiPlan.Agent));
            Assert.IsFalse(c.BuyUpgrade(Tools.StalledUpgrade));
        }

        // ---- ADR-0056: ferramentas que mudam o quadro ------------------------------------------

        [Test]
        public void Catalog_EveryToolHasAnEffectTextConceptAndTier()
        {
            Assert.GreaterOrEqual(Tools.All.Length, 14);
            foreach (var t in Tools.All)
            {
                Assert.IsNotEmpty(t.Name, t.Id);
                Assert.IsNotEmpty(t.Detail, t.Id);
                Assert.IsNotEmpty(t.Concept, t.Id);
                Assert.That(t.Tier, Is.InRange(Tiers.Garage, Tiers.Max), t.Id);
                Assert.AreEqual(t.IsSubscription, t.PerDay + t.PerPersonPerDay > 0, t.Id + ": licença tem custo por dia, compra tem preço.");
            }
            Assert.AreEqual("Previsão de entrega (Monte Carlo)", Tools.Upgrade(Tools.ForecastUpgrade).Name);
        }

        [Test]
        public void Effects_StackOnTheTeam()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Medium;
            c.Data.cash = 100000;
            c.SetLicense(Tools.Lint, true);
            c.BuyUpgrade(Tools.PullRequest);
            c.BuyUpgrade(Tools.Pipeline);

            var t = c.BuildTeamDef().tools;

            Assert.AreEqual(70 * 70 / 100, t.bugPercent, "Análise estática e PR somam.");
            Assert.AreEqual(60, t.delayPercent);
            Assert.IsTrue(t.codeReview);
        }

        [Test]
        public void PullRequest_MakesTheAiSafer()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Portal, 3);
            var plain = new TeamState(def.team);
            var withPr = ProjectTemplates.Create(ProjectTemplates.Portal, 3);
            withPr.team.tools = Tools.Find(Tools.PullRequest).Effects;
            var reviewed = new TeamState(withPr.team);
            var board = new Board(def.columns);

            Assert.Greater(plain.AiBugModifier(plain.Members[0], true, board), reviewed.AiBugModifier(reviewed.Members[0], true, board));
        }

        [Test]
        public void QualityTools_PreventBugs_AndTheResultCountsThem()
        {
            var with = PlayWithBugs(new ToolEffects { bugPercent = 0 });
            var without = PlayWithBugs(new ToolEffects());

            Assert.Greater(without.NewBugs, 0, "Sem ferramenta, a chance de 100% gera bug.");
            Assert.AreEqual(0, without.Tools.BugsPrevented);
            Assert.AreEqual(0, with.NewBugs);
            Assert.Greater(with.Tools.BugsPrevented, 0, "O sorteio que daria bug virou bug evitado.");
        }

        [Test]
        public void Monitoring_BugsSkipTheTests()
        {
            var def = TeamContent.Create();
            def.team.tools = Tools.Find(Tools.Monitoring).Effects;
            def.risk = new RiskDef(0, 1.0, 1);
            def.events = new EventDef[0];
            def.seed = 4;
            var s = new GameState(def);
            var r = AutoPlayer.PlayToEnd(s, true);

            var bug = s.Board.Find("BG-01");
            Assert.IsNotNull(bug);
            Assert.AreEqual(0, bug.Def.work[1], "Bug diagnosticado não passa por Testes.");
            Assert.AreEqual(1, r.Tools.DiagnosedBugs);
        }

        [Test]
        public void Offers_DoNotShrinkWithTheCompanyTools()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Large;
            c.Data.completed = 3;
            var before = c.Offers[1];
            c.Data.cash = 100000;
            c.BuyUpgrade(Tools.Pipeline);
            c.BuyUpgrade(Tools.Ergonomics);
            c.SetLicense(Tools.Lint, true);

            var after = c.Offers[1];

            Assert.AreEqual(before.days, after.days, "O prazo é de mercado: a ferramenta vira lucro, não prazo menor.");
            Assert.AreEqual(before.value, after.value);
        }

        [Test]
        public void Result_HasTheFlowOfEveryDay()
        {
            var def = TeamContent.Create();
            def.seed = 5;
            def.risk = new RiskDef(0, 0, 0);
            def.events = new EventDef[0];
            var s = new GameState(def);
            var r = AutoPlayer.PlayToEnd(s, true);

            Assert.AreEqual(r.DaysPlayed, r.Flow.Count);
            Assert.AreEqual(def.columns.Length, r.FlowColumns.Count);
            int last = 0;
            foreach (int n in r.Flow[r.Flow.Count - 1]) last += n;
            Assert.AreEqual(r.TotalCards, last, "O CFD conta todos os cartões do quadro a cada dia.");
        }

        static GameResult PlayWithBugs(ToolEffects tools)
        {
            var def = TeamContent.Create();
            def.team.tools = tools;
            def.risk = new RiskDef(0, 1.0, 3);
            def.events = new EventDef[0];
            def.seed = 9;
            var s = new GameState(def);
            return AutoPlayer.PlayToEnd(s, true);
        }

        [Test]
        public void OldSaves_GetSeatsRepositoryAndTheOldAi()
        {
            var data = new CompanyData { completed = 3 };
            data.team.AddRange(TeamContent.CreateTeam().members);

            var c = new Company(data);

            Assert.AreEqual(5, c.Data.seats);
            Assert.IsTrue(c.HasLicense(Tools.Repo));
            Assert.AreEqual(AiPlan.Assistant, c.Data.aiPlan);
        }

        [Test]
        public void Tools_SurviveJsonRoundTrip()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Medium;
            c.BuySeat();
            c.SetLicense(Tools.TestKit, true);
            c.SetAiPlan(AiPlan.Agent);
            c.BuyUpgrade(Tools.StalledUpgrade);

            var copy = new Company(JsonUtility.FromJson<CompanyData>(JsonUtility.ToJson(c.Data)));

            Assert.AreEqual(4, copy.Data.seats);
            Assert.IsTrue(copy.HasLicense(Tools.TestKit));
            Assert.AreEqual(AiPlan.Agent, copy.Data.aiPlan);
            Assert.IsTrue(copy.HasUpgrade(Tools.StalledUpgrade));
        }
    }
}
