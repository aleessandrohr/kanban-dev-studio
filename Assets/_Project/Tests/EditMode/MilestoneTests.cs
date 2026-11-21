using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0076: mapa de dependências em camadas e marcos de entrega com parcela própria.</summary>
    public class MilestoneTests
    {
        const int Value = 10000;

        static CardDef Card(string id, int milestone, string dependsOn = null) =>
            new CardDef(id, "Cartão " + id, "", CardKind.Funcionalidade, 1, 1) { milestone = milestone, dependsOn = dependsOn };

        /// <summary>Quadro com equipe, sem riscos nem eventos, mapa ligado e marcos montados para um contrato de R$ 10 mil.</summary>
        static PhaseDefinition Mapped(int totalDays, params CardDef[] cards)
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.seed = 3;
            def.totalDays = totalDays;
            def.startBudget = 100000;
            def.cards = cards;
            def.risk = new RiskDef(0, 0, 0);
            def.setbackChance = 0;
            def.clientReviewChance = 0;
            def.team.absenceChance = 0;
            def.team.vacationChance = 0;
            def.dependencyMap = true;
            MilestoneRules.Build(def, Value);
            return def;
        }

        static GameState Play(PhaseDefinition def)
        {
            var s = new GameState(def);
            s.UseAutomaticStaffing();
            AutoPlayer.PlayToEnd(s, true);
            return s;
        }

        [Test]
        public void Build_MakesOneMilestonePerLayer_SplittingTheValue()
        {
            var def = Mapped(30, Card("A", 1), Card("B", 1), Card("C", 2, "A"), Card("D", 3, "C"));

            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, def.milestones.Select(m => m.index).ToArray());
            Assert.AreEqual(Value, def.milestones.Sum(m => m.value), "As parcelas somam o contrato.");
            Assert.AreEqual(Value / 2, def.milestones[0].value, "A base tem metade dos cartões.");
            Assert.AreEqual(30, def.milestones.Last().dueDay, "O último marco vence no prazo do contrato.");
            Assert.That(def.milestones.Select(m => m.dueDay), Is.Ordered, "Os prazos andam com as camadas.");
        }

        [Test]
        public void Build_DropsDependenciesOutOfTheScope_AndSkipsEmptyLayers()
        {
            var def = Mapped(20, Card("B", 1, "FORA"), Card("C", 3, "B"));

            Assert.IsNull(def.cards[0].dependsOn, "O mapa não aponta para cartão que não está no contrato.");
            Assert.AreEqual("B", def.cards[1].dependsOn);
            CollectionAssert.AreEqual(new[] { 1, 3 }, def.milestones.Select(m => m.index).ToArray());
        }

        [Test]
        public void WithTheMap_DependenciesShowFromTheStart()
        {
            var s = new GameState(Mapped(20, Card("A", 1), Card("C", 2, "A")));

            Assert.IsTrue(s.Board.Find("C").DependencyKnown, "ADR-0076: o mapa mostra a dependência antes de travar.");
            Assert.IsTrue(s.WaitsForDependency(s.Board.Find("C")));
            Assert.IsFalse(s.Board.Find("A").DependencyKnown);

            var hidden = TeamContent.Create();
            Assert.IsFalse(new GameState(hidden).Board.AllCards.Any(c => c.DependencyKnown), "O sistema acadêmico continua com dependência escondida.");
        }

        [Test]
        public void ClosingAMilestone_PaysItsShare_AndTheSettlementBalances()
        {
            var def = Mapped(40, Card("A", 1), Card("B", 1), Card("C", 2, "A"));
            var s = Play(def);

            Assert.IsTrue(s.Milestones.All(m => m.Closed && !m.Late));
            Assert.AreEqual(Value, s.Result.MilestoneEarned);
            int deposits = def.milestones.Sum(m => Contract.DepositOf(m.value));
            Assert.AreEqual(Value - deposits, s.Result.MilestonePaid, "Cada marco paga o que falta da parcela depois do sinal.");

            var offer = new ProjectOffer { value = Value };
            var settlement = Contract.Settle(offer, s.Result, def.startBudget);
            Assert.IsTrue(settlement.completed);
            Assert.AreEqual(Value, settlement.Net);
            Assert.That(settlement.Payment, Is.InRange(-2, 2), "No fim não falta pagar nada: as parcelas já entraram.");
            Assert.AreEqual(def.startBudget - (s.Result.BudgetLeft - s.Result.MilestonePaid), settlement.cost);
        }

        [Test]
        public void WeeklyIntermediatePayment_IsPaidOnceAndDeductedAtSettlement()
        {
            var def = Mapped(20, Card("A", 1), Card("B", 0, "A"));
            def.weekly = def.progressiveContracts = def.team.weekly = true;
            def.dependencyMap = false;
            MilestoneRules.Build(def, Value, weeklyMilestone: true);
            def.milestones[0].dueDay = 0;
            var state = new GameState(def);
            state.Begin();
            state.TryMove("B", 1);
            int before = state.Budget;
            var blocked = state.TryMove("B", 2);
            Assert.AreEqual(MoveError.DependencyPending, blocked.Check.Error);
            Assert.AreEqual(1, state.Board.Find("B").ColumnIndex);
            Assert.Less(state.Budget, before);

            AutoPlayer.PlayToEnd(state, true);
            Assert.AreEqual(EndReason.AllDelivered, state.Result.Reason);
            Assert.AreEqual(3500, state.Result.MilestonePaid);
            var settlement = Contract.Settle(new ProjectOffer { value = Value, finePercent = 30 }, state.Result, def.startBudget);
            Assert.AreEqual(Value, settlement.Net);
            Assert.AreEqual(3500, settlement.Payment);
            var replay = new GameState(def);
            replay.Replay(state.Journal);
            Assert.AreEqual(state.Budget, replay.Budget);
            Assert.AreEqual(3500, replay.Result.MilestonePaid);
        }

        [TestCase(20, 5000)]
        [TestCase(30, 7500)]
        [TestCase(40, 10000)]
        public void WeeklySettlement_ChargesTheOfferedRateOnTheUndeliveredValue(int rate, int fine)
        {
            var result = new GameResult
            {
                Weekly = true, Reason = EndReason.OutOfDays, HasMilestones = true,
                ContractCards = 4, ContractDelivered = 3, MilestoneCards = 2, MilestoneDelivered = 2,
                MilestoneEarned = 50000, MilestonePaid = 35000
            };
            var offer = new ProjectOffer { value = 100000, finePercent = rate };
            var settlement = Contract.Settle(offer, result, 0);
            Assert.AreEqual(100000 * rate / 100, offer.Fine);
            Assert.AreEqual(75000, settlement.earned);
            Assert.AreEqual(fine, settlement.fine);
            Assert.AreEqual(10000 - fine, settlement.Payment);
        }

        [Test]
        public void LateMilestone_PaysEightyPercent()
        {
            var def = Mapped(40, Card("A", 1), Card("C", 2, "A"));
            def.milestones[0].dueDay = 0;

            var s = Play(def);

            var first = s.Milestones[0];
            Assert.IsTrue(first.Late);
            Assert.AreEqual(def.milestones[0].value * MilestoneRules.LatePercent / 100, first.Earned);
            Assert.AreEqual(first.Earned - Contract.DepositOf(def.milestones[0].value), first.Paid);
            Assert.IsFalse(s.Milestones[1].Late);
        }

        [Test]
        public void UnfinishedProject_EarnsOnlyTheClosedMilestones_AndPaysTheFine()
        {
            var def = Mapped(40, Card("A", 1), Card("C", 2, "A"));
            var r = new GameResult { Delivered = 1, TotalCards = 2, Reason = EndReason.OutOfDays, HasMilestones = true, MilestoneEarned = 5000, MilestonePaid = 3500 };

            var s = Contract.Settle(new ProjectOffer { value = Value }, r, 100000);

            Assert.IsFalse(s.completed);
            Assert.AreEqual(5000, s.earned, "Só o marco fechado rende.");
            Assert.AreEqual(5000 - Contract.DepositOf(Value) - Contract.FineOf(Value) - 3500, s.Payment, "Devolve o sinal do que não fechou e paga a multa.");
        }

        [Test]
        public void PortalAndApp_HaveTheMap_InThreeLayers_WithOneDependencyAtMost()
        {
            foreach (var template in new[] { ProjectTemplates.Portal, ProjectTemplates.App })
            {
                var def = ProjectTemplates.Create(template, 2);
                Assert.IsTrue(def.dependencyMap);
                Assert.IsTrue(def.cards.All(c => c.milestone >= 1 && c.milestone <= 3), "Todo cartão numa camada.");
                foreach (var c in def.cards.Where(c => c.dependsOn != null))
                    Assert.Less(def.cards.First(d => d.id == c.dependsOn).milestone, c.milestone, c.id + ": a dependência fica numa camada de baixo.");
            }
            Assert.IsFalse(ProjectTemplates.Create(ProjectTemplates.Academic, 0).dependencyMap, "O primeiro contrato não tem mapa.");
        }
    }
}
