using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0106, etapa 4: fim do contrato como entrega (comentários do cliente, retrospectiva) e marcos da empresa.</summary>
    public class ContractDeliveryTests
    {
        static ContractSettlement Settled(ClientRating rating, bool completed = true) => new ContractSettlement
        {
            client = "Cliente", completed = completed, delivered = 5, total = 5, rating = rating, stars = rating?.stars ?? 0
        };

        static ClientRating Rating(int deadline, int quality, int value, int communication = -1) =>
            new ClientRating { deadline = deadline, quality = quality, value = value, communication = communication, stars = 4 };

        [Test]
        public void Comments_OnePerAxis_CommunicationOnlyWithClientEvents()
        {
            var without = ContractDelivery.Comments(Settled(Rating(5, 4, 4)));
            Assert.AreEqual(3, without.Count);
            CollectionAssert.DoesNotContain(without.Select(c => c.Axis), GameText.Get("entrega.axis.communication"));

            var with = ContractDelivery.Comments(Settled(Rating(5, 4, 4, communication: 2)));
            Assert.AreEqual(4, with.Count);
            foreach (var c in with)
            {
                Assert.IsFalse(string.IsNullOrEmpty(c.Text) || c.Text.StartsWith("entrega.") || c.Text.Contains("{"), c.Axis + ": " + c.Text);
                Assert.IsFalse(c.Axis.StartsWith("entrega."), c.Axis);
            }
            Assert.IsEmpty(ContractDelivery.Comments(Settled(null)), "Contrato antigo, sem nota do cliente: sem comentários.");
        }

        [Test]
        public void Comments_ChangeWithTheScore()
        {
            var good = ContractDelivery.Comments(Settled(Rating(5, 5, 5)));
            var bad = ContractDelivery.Comments(Settled(Rating(1, 1, 1)));
            for (int i = 0; i < good.Count; i++) Assert.AreNotEqual(good[i].Text, bad[i].Text, good[i].Axis);
            for (int stars = 1; stars <= 5; stars++)
            {
                var s = Settled(new ClientRating { deadline = 3, quality = 3, value = 3, stars = stars });
                StringAssert.DoesNotStartWith("entrega.", ContractDelivery.Verdict(s));
            }
        }

        [Test]
        public void Retrospective_ExplainsBoardErrors_WithTheKanbanLesson()
        {
            var s = Settled(Rating(5, 5, 4));
            s.errors = 3;
            s.concepts.Add(new ProjectConcept { concept = (int)Concept.LimiteWip, correct = 4, wrong = 1 });
            s.concepts.Add(new ProjectConcept { concept = (int)Concept.Fluxo, correct = 2, wrong = 2 });
            var retro = ContractDelivery.Retro(s);
            Assert.AreEqual(3, retro.BoardErrors);
            Assert.AreEqual(Concepts.Name(Concept.Fluxo), retro.Concept, "A lição é do conceito com mais erros.");
            Assert.AreEqual(Concepts.Lesson(Concept.Fluxo), retro.Lesson);
            Assert.IsNotEmpty(retro.Went, "Entrega no prazo e sem bug aparece no que funcionou.");
        }

        [Test]
        public void Retrospective_WithoutErrors_HasNoLesson_AndAlwaysSomethingThatWorked()
        {
            var failed = Settled(Rating(1, 1, 1), completed: false);
            failed.delivered = 0;
            failed.bottleneck = "Testes";
            var retro = ContractDelivery.Retro(failed);
            Assert.IsNull(retro.Lesson);
            Assert.IsNotEmpty(retro.Went);
            Assert.IsNotEmpty(retro.Improve, "Contrato com multa e gargalo tem o que melhorar.");
        }

        [Test]
        public void Milestones_AreCountedByTheCompany_AndAnnouncedOnce()
        {
            var c = Company.New(Difficulty.Normal);
            CollectionAssert.IsEmpty(c.Data.milestones);

            var s = Settled(new ClientRating { deadline = 5, quality = 5, value = 4, stars = 5 });
            CompanyMilestones.Count(c.Data, s);
            c.Data.completed = 1;
            var earned = CompanyMilestones.Check(c);
            CollectionAssert.Contains(earned, "primeira-entrega");
            CollectionAssert.Contains(earned, "cinco-estrelas");
            CollectionAssert.Contains(earned, "sem-bug");
            CollectionAssert.Contains(earned, "fluxo-limpo");
            CollectionAssert.IsEmpty(CompanyMilestones.Check(c), "Marco conquistado não volta a ser anunciado.");

            var late = Settled(Rating(3, 3, 4));
            late.deliveredLate = true;
            late.bugs = 2;
            int onTime = c.Data.onTimeDeliveries, clean = c.Data.cleanDeliveries;
            CompanyMilestones.Count(c.Data, late);
            Assert.AreEqual(onTime, c.Data.onTimeDeliveries);
            Assert.AreEqual(clean, c.Data.cleanDeliveries);
            CompanyMilestones.Count(c.Data, Settled(Rating(5, 5, 5), completed: false));
            Assert.AreEqual(onTime, c.Data.onTimeDeliveries, "Contrato não concluído não conta para os marcos.");
        }

        [Test]
        public void EveryMilestone_HasANameAndARule()
        {
            foreach (var m in CompanyMilestones.All)
            {
                Assert.IsTrue(GameText.Has("marcos." + m.Id + ".name"), m.Id);
                Assert.IsTrue(GameText.Has("marcos." + m.Id + ".text"), m.Id);
            }
            Assert.AreEqual(CompanyMilestones.All.Length, CompanyMilestones.All.Select(m => m.Id).Distinct().Count());
        }

        [Test]
        public void OldSave_CountsTheHistory_WithoutAnnouncing()
        {
            var data = Company.New(Difficulty.Normal).Data;
            data.milestonesReady = false;
            data.milestones.Clear();
            data.completed = 1;
            data.history.Add(Settled(new ClientRating { deadline = 5, quality = 5, value = 4, stars = 5 }));
            var c = new Company(data);
            Assert.IsTrue(c.Data.milestonesReady);
            CollectionAssert.Contains(c.Data.milestones, "primeira-entrega");
            Assert.AreEqual(1, c.Data.fiveStarDeliveries);
        }

        [Test]
        public void Settle_RecordsTheMilestonesOfTheContract()
        {
            var company = Company.New(Difficulty.Normal);
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            var def = company.CreateProject();
            def.totalDays = 20;
            def.risk = null;
            def.team.absenceChance = 0;
            def.setbackChance = def.clientReviewChance = 0;
            def.events = System.Array.Empty<EventDef>();
            def.campaignEvents = null;
            var board = new GameState(def);
            board.Begin();
            var result = AutoPlayer.PlayToEnd(board, true);
            Assert.AreEqual(EndReason.AllDelivered, result.Reason);
            var s = company.Settle(result);
            CollectionAssert.Contains(s.milestones, "primeira-entrega");
            CollectionAssert.Contains(company.Data.milestones, "primeira-entrega");
            Assert.IsNotEmpty(ContractDelivery.Comments(s), "O acerto guarda a nota que a tela de entrega comenta.");
        }
    }
}
