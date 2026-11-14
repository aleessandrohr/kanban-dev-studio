using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0053: estações, licenças por projeto, plano de IA e melhorias do quadro.</summary>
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
            c.Data.completed = ProjectTemplates.DeployFrom;
            var offer = c.Offers[0];

            CollectionAssert.Contains(c.MissingFor(offer), Tools.Cloud);
            Assert.IsFalse(c.Accept(offer.id), "Projeto com Deploy pede a nuvem.");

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

            Assert.AreEqual(100, c.BuildTeamDef().testToolPercent);
            c.SetLicense(Tools.TestKit, true);
            Assert.AreEqual(Tools.TestKitPercent, c.BuildTeamDef().testToolPercent);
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
