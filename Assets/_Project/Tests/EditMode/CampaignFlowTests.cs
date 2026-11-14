using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0049: fluxo da campanha por etapas, revisão do cliente no Pronto e Tech Lead.</summary>
    public class CampaignFlowTests
    {
        static GameState Start(PhaseDefinition def, double reviewChance, params CardDef[] cards)
        {
            def.cards = cards;
            def.seed = 3;
            def.risk = new RiskDef(0, 0, 0);
            def.events = new EventDef[0];
            def.clientReviewChance = reviewChance;
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        /// <summary>Cartão sem trabalho: anda uma coluna por vez até ser entregue ou abrir um evento.</summary>
        static void Walk(GameState s, string id)
        {
            for (int guard = 0; guard < 20; guard++)
            {
                var card = s.Board.Find(id);
                if (card.IsDelivered || s.Phase != GamePhase.Playing) return;
                s.TryMove(id, card.ColumnIndex + 1);
            }
        }

        static CardDef Quick(string id) => new CardDef(id, "Cartão " + id, "", CardKind.Funcionalidade, 0, 0, 0, 0);

        [Test]
        public void FirstContract_HasCodeReview_AndNoClientReview()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic, 0);
            var b = new Board(def.columns);

            Assert.IsTrue(b.HasReview, "Code Review é padrão na campanha.");
            Assert.AreEqual(3, b.WorkStages);
            Assert.AreEqual(0, def.clientReviewChance);
            Assert.AreEqual(-1, b.IndexOf(ProjectTemplates.DeployId));
            foreach (var c in def.cards) Assert.AreEqual(3, c.work.Length, c.id);
        }

        [Test]
        public void SecondContract_TurnsOnTheClientReviewInPronto()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic, ProjectTemplates.ClientReviewFrom);
            var last = def.columns[def.columns.Length - 1];

            Assert.Greater(def.clientReviewChance, 0);
            Assert.AreEqual(ColumnKind.Done, last.kind);
            Assert.IsTrue(last.clientReview);
        }

        [Test]
        public void ThirdContract_AddsDeployAfterPronto()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic, ProjectTemplates.DeployFrom);
            var b = new Board(def.columns);
            int ready = b.IndexOf(ProjectTemplates.ReadyId);

            Assert.AreEqual(ColumnKind.Queue, b.Columns[ready].Kind);
            Assert.IsTrue(b.Columns[ready].Def.clientReview);
            Assert.AreEqual(ready + 1, b.IndexOf(ProjectTemplates.DeployId));
            Assert.AreEqual(ColumnKind.Done, b.Columns[b.Columns.Count - 1].Kind);
            Assert.AreEqual(4, b.WorkStages);
        }

        [Test]
        public void ClientReview_OpensAnEvent_AndTheAdjustmentGoesToTheBacklogTop()
        {
            var s = Start(ProjectTemplates.Create(ProjectTemplates.Academic, 1), 1.0, Quick("A"), Quick("B"));

            Walk(s, "A");

            Assert.AreEqual(GamePhase.Event, s.Phase, "O cliente revisou e pediu ajuste.");
            Assert.AreEqual(1, s.ClientReviews);
            s.ChooseOption(0);
            var adjust = s.Board.Find("AJ-01");
            Assert.IsNotNull(adjust);
            Assert.AreEqual(0, adjust.ColumnIndex);
            Assert.IsTrue(adjust.Def.rework, "Ajuste é retrabalho: não vale pontos de entrega.");
            Assert.AreEqual(GamePhase.Playing, s.Phase);
        }

        [Test]
        public void ClientReview_OnTheLastCard_WaitsForTheDecision_AndRefusingCostsMoney()
        {
            var s = Start(ProjectTemplates.Create(ProjectTemplates.Academic, 1), 1.0, Quick("A"));
            int budget = s.Budget;

            Walk(s, "A");
            Assert.AreEqual(GamePhase.Event, s.Phase, "Não fecha a partida antes da decisão.");

            s.ChooseOption(2);
            Assert.AreEqual(GamePhase.Result, s.Phase);
            Assert.AreEqual(budget + ClientReviewContent.RefuseBudget, s.Budget);
        }

        [Test]
        public void ClientReview_IsLimitedPerProject_AndSkipsRework()
        {
            var s = Start(ProjectTemplates.Create(ProjectTemplates.Academic, 1), 1.0, Quick("A"), Quick("B"), Quick("C"), Quick("D"));
            foreach (var id in new[] { "A", "B", "C" })
            {
                Walk(s, id);
                if (s.Phase == GamePhase.Event) s.ChooseOption(0);
            }

            Assert.AreEqual(2, s.ClientReviews, "No máximo 2 pedidos por projeto.");
            Walk(s, "AJ-01");
            Assert.AreEqual(GamePhase.Playing, s.Phase, "O ajuste não passa de novo pela revisão.");
        }

        [Test]
        public void ClassicBoard_NeverHasClientReview()
        {
            var def = TeamContent.Create();
            Assert.AreEqual(0, def.clientReviewChance);
            foreach (var c in def.columns) Assert.IsFalse(c.clientReview, c.id);
        }

        [Test]
        public void Senior_BecomesTechLead_OnlyOnePerCompany()
        {
            var c = Company.New(Difficulty.Normal);
            int xp = Hiring.XpToPromote(Seniority.Senior);
            var senior = new DeveloperDef("s", "S", Seniority.Senior, Skill.Development, 8) { xp = xp };
            c.Data.team.Add(senior);
            Assert.IsFalse(c.Promote(senior.id), "Tech Lead só na grande empresa (ADR-0055).");
            c.Data.tier = Tiers.Large;

            Assert.IsTrue(c.Promote(senior.id));
            Assert.AreEqual(Seniority.TechLead, senior.seniority);
            Assert.IsTrue(c.HasTechLead);

            var other = new DeveloperDef("x", "X", Seniority.Senior, Skill.Development, 9) { xp = xp };
            c.Data.team.Add(other);
            Assert.IsFalse(c.Promote("x"), "Só um Tech Lead.");
        }

        [Test]
        public void TechLead_ReviewsFaster()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic, 0);
            var team = new TeamState(def.team);
            var board = new Board(def.columns);
            var card = board.Add(new CardDef("R", "R", "", CardKind.Funcionalidade, 0, 3, 0), 0);
            board.Move(card, board.IndexOf(ProjectTemplates.ReviewId));
            var dev = team.Members.Find(m => m.Def.skill == Skill.Development && m.Def.seniority == Seniority.Senior);

            int senior = team.GetOutput(dev, card, board, false);
            dev.Def.seniority = Seniority.TechLead;
            int lead = team.GetOutput(dev, card, board, false);

            Assert.AreEqual(senior * 150 / 100, lead, 1);
        }
    }
}
