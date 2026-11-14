using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>IA no desenvolvimento e projetos com Code Review e Deploy (ADR-0037, curva P5–P6).</summary>
    public class AiTests
    {
        const int Dev = 2;

        static GameState Team(PhaseDefinition def, params CardDef[] cards)
        {
            def.events = new EventDef[0];
            def.seed = 7;
            def.totalDays = 40;
            if (cards.Length > 0) def.cards = cards;
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        static CardDef Card(string id, params int[] work) => new CardDef(id, "Cartão " + id, "", CardKind.Funcionalidade, work);

        static void Pull(GameState s, string id, int to)
        {
            for (int c = s.Board.Find(id).ColumnIndex + 1; c <= to; c++) s.TryMove(id, c);
        }

        [Test]
        public void Ai_RaisesOutput_AndCostsALicense()
        {
            var s = Team(TeamContent.Create(), Card("A", 5, 1));
            Pull(s, "A", Dev);
            var ana = s.Team.Find("ana");
            int cost = s.DailyCost;

            Assert.IsTrue(s.SetAi("ana", true));

            Assert.AreEqual(14, s.Team.GetOutput(ana, s.Board.Find("A"), s.Board, false), "Pleno com IA em Desenvolvimento: ×1,4.");
            Assert.AreEqual(cost + s.Team.Def.aiLicensePerDay, s.DailyCost);
            Assert.IsTrue(ana.UsingAi);
            s.EndDay();
            Assert.IsTrue(ana.UsingAi, "A IA continua ligada no dia seguinte.");
        }

        [Test]
        public void Ai_IsBlockedWhenTheCompanyHasNoLicense()
        {
            var def = TeamContent.Create();
            def.team.aiAvailable = false;
            var s = Team(def, Card("A", 1, 1));

            Assert.IsFalse(s.SetAi("ana", true));
        }

        [Test]
        public void AiRisk_DependsOnCodeReview_AndOnJuniorWithoutSenior()
        {
            var plain = Team(TeamContent.Create(), Card("A", 1, 1));
            var portal = Team(ProjectTemplates.Create(ProjectTemplates.Portal));
            var ana = plain.Team.Find("ana");
            var beto = plain.Team.Find("beto");

            Assert.AreEqual(1.8, plain.Team.AiBugModifier(ana, false, plain.Board), 1e-9, "Sem Code Review.");
            Assert.AreEqual(1.1, portal.Team.AiBugModifier(portal.Team.Find("ana"), false, portal.Board), 1e-9, "Com Code Review.");
            Assert.AreEqual(1.8 * 1.5, plain.Team.AiBugModifier(beto, false, plain.Board), 1e-9, "Júnior sozinho com IA.");
            Assert.AreEqual(1.8, plain.Team.AiBugModifier(beto, true, plain.Board), 1e-9, "Júnior em par com sênior.");
        }

        [Test]
        public void BugsFromAiCards_AreCountedApart()
        {
            var def = TeamContent.Create();
            def.risk = new RiskDef(0, 1.0, 5);
            var s = Team(def, Card("A", 1, 1));
            s.SetAi("ana", true);
            Pull(s, "A", Dev);
            s.EndDay();
            Pull(s, "A", Dev + 1);
            s.EndDay();

            Pull(s, "A", Dev + 2);

            Assert.AreEqual(1, s.AiBugs, "A entrega trouxe bug e o cartão foi feito com IA.");
        }

        [Test]
        public void Portal_HasACodeReviewColumnForDevelopers()
        {
            var s = Team(ProjectTemplates.Create(ProjectTemplates.Portal));
            var review = s.Board.Columns[s.Board.IndexOf(ProjectTemplates.ReviewId)];

            Assert.IsTrue(s.Board.HasReview);
            Assert.AreEqual(Skill.Development, review.Area);
            Assert.IsTrue(s.Team.IsHome(s.Team.Find("ana"), review), "Revisar é trabalho de quem desenvolve.");
            Assert.IsFalse(s.Team.IsHome(s.Team.Find("duda"), review));
            Assert.AreEqual(3, s.Board.WorkStages);
        }

        [Test]
        public void App_HasReviewTestAndDeploy()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.App, ProjectTemplates.DeployFrom);
            var s = Team(def);

            Assert.AreEqual(4, s.Board.WorkStages);
            Assert.AreEqual(Skill.Development, s.Board.Columns[s.Board.IndexOf(ProjectTemplates.DeployId)].Area, "Deploy é de quem desenvolve (ADR-0049).");
            Assert.Less(s.Board.IndexOf(ProjectTemplates.ReadyId), s.Board.IndexOf(ProjectTemplates.DeployId), "Pronto vem antes do Deploy.");
            foreach (var c in def.cards) Assert.AreEqual(4, c.work.Length, c.id);
        }

        [Test]
        public void CardWalksThroughEveryStage_InTheApp()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.App, ProjectTemplates.DeployFrom);
            def.clientReviewChance = 0;
            var s = Team(def, Card("A", 1, 1, 1, 1));
            int done = s.Board.Columns.Count - 1;

            for (int day = 0; day < 12 && !s.Board.Find("A").IsDelivered; day++)
            {
                var card = s.Board.Find("A");
                if (card.ColumnIndex < Dev || s.Board.Columns[card.ColumnIndex].Kind != ColumnKind.Work || card.Remaining[s.Board.Columns[card.ColumnIndex].WorkStage] == 0)
                    Pull(s, "A", System.Math.Min(done, System.Math.Max(Dev, card.ColumnIndex + 1)));
                if (!s.Board.Find("A").IsDelivered) s.EndDay();
            }

            Assert.IsTrue(s.Board.Find("A").IsDelivered, "Dev → Review → Testes → Pronto → Deploy → Em produção.");
        }

        [Test]
        public void Campaign_UnlocksReviewProjectsAndAiAsTheCompanyGrows()
        {
            Assert.AreEqual(ProjectTemplates.Academic, OfficeContent.OffersFor(0)[1].template);
            Assert.AreEqual(ProjectTemplates.Portal, OfficeContent.OffersFor(2)[1].template);
            Assert.AreEqual(ProjectTemplates.App, OfficeContent.OffersFor(4)[2].template);
            Assert.AreEqual(ProjectTemplates.Academic, OfficeContent.OffersFor(4)[0].template, "A segura continua pequena e sem revisão.");

            var c = Company.New(Difficulty.Normal);
            Assert.IsFalse(c.SetAiPlan(AiPlan.Assistant), "Na garagem a IA ainda não chegou (ADR-0055).");
            Assert.IsFalse(c.BuildTeamDef().aiAvailable);
            c.Data.tier = Tiers.Micro;
            Assert.IsTrue(c.SetAiPlan(AiPlan.Assistant));
            Assert.IsTrue(c.BuildTeamDef().aiAvailable);
        }
    }
}
