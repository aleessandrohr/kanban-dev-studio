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

        [Test]
        public void TwoPhaseContract_UsesOneClockAndPaysOnlyOnceAcrossTheOffice()
        {
            var def = Mapped(18, Card("A", 1), Card("B", 0, "A"));
            def.weekly = def.weeklyPlanning = def.progressiveContracts = def.sequentialDelivery = def.team.weekly = true;
            def.dependencyMap = false;
            MilestoneRules.Build(def, Value, weeklyMilestone: true);
            var state = new GameState(def);
            Assert.IsNull(state.Board.Find("B"));

            for (int i = 0; i < 80 && state.Phase != GamePhase.PhaseAccepted; i++) AutoPlayer.Step(state, true);
            Assert.AreEqual(GamePhase.PhaseAccepted, state.Phase);
            Assert.AreEqual(3500, state.Milestones[0].Paid);
            int week = state.Day;
            int cash = state.Budget;
            Assert.IsTrue(state.ConfirmPhaseDelivery());
            Assert.IsFalse(state.ConfirmPhaseDelivery());

            var replay = new GameState(def);
            replay.Replay(state.Journal);
            Assert.AreEqual(GamePhase.BetweenPhases, replay.Phase);
            Assert.AreEqual(cash, replay.Budget);
            Assert.IsTrue(replay.OpenNextPhase());
            Assert.IsFalse(replay.OpenNextPhase());
            Assert.AreEqual(week, replay.Day);
            Assert.AreEqual(cash, replay.Budget);
            Assert.AreEqual(0, replay.Board.DoneColumn.Count);
            Assert.IsTrue(replay.Board.Find("A").IsDelivered);
            Assert.IsFalse(replay.WaitsForDependency(replay.Board.Find("B")));
            Assert.AreEqual(1, replay.PhaseCards);
            Assert.AreEqual((0, 1, 1), replay.ContractProgress());

            var result = AutoPlayer.PlayToEnd(replay, true);
            Assert.AreEqual(EndReason.AllDelivered, result.Reason);
            Assert.AreEqual(3500, result.MilestonePaid);
            var contract = new ProjectOffer { value = Value, finePercent = 30, sequentialDelivery = true };
            Assert.AreEqual(3500, Contract.Settle(contract, result, def.startBudget).Payment);
        }

        static PhaseDefinition Negotiable(params CardDef[] cards)
        {
            var def = Mapped(3, cards);
            def.weekly = def.weeklyPlanning = def.progressiveContracts = def.projectResults = def.team.weekly = true;
            def.dependencyMap = false;
            def.milestones = System.Array.Empty<MilestoneDef>();
            def.contractValue = Value;
            def.contractFinePercent = 20;
            return def;
        }

        [Test]
        public void Extension_KeepsTheOriginalFineAfterLateAcceptanceAndReplays()
        {
            var def = Negotiable(Card("A", 0), Card("B", 0));
            var state = new GameState(def);
            state.UseAutomaticStaffing();
            state.Begin();
            state.TryMove("A", 1);
            state.TryMove("A", 2);
            state.EndDay();
            state.TryMove("A", 3);
            state.EndDay();
            Assert.IsTrue(state.TryMove("A", 4).Delivered);
            state.TryMove("B", 1);
            state.TryMove("B", 2);
            state.EndDay();
            state.TryMove("B", 3);
            int cash = state.Budget;
            state.EndDay();

            Assert.AreEqual(GamePhase.DeadlineReview, state.Phase);
            Assert.AreEqual(1000, state.DeadlineFine);
            Assert.AreEqual(cash, state.Budget);
            var replay = new GameState(def);
            replay.UseAutomaticStaffing();
            replay.Replay(state.Journal);
            Assert.AreEqual(GamePhase.DeadlineReview, replay.Phase);
            Assert.AreEqual(1000, replay.DeadlineFine);

            Assert.IsTrue(state.ResolveDeadline(true));
            Assert.IsFalse(state.ResolveDeadline(true));
            Assert.AreEqual(4, state.FinalDeadline);
            state.EndDay();
            Assert.IsTrue(state.TryMove("B", 4).Delivered);
            var offer = new ProjectOffer { value = Value, finePercent = 20, projectResults = true };
            var settlement = Contract.Settle(offer, state.Result, def.startBudget);
            Assert.IsTrue(settlement.deliveredLate);
            Assert.AreEqual(Value, settlement.earned);
            Assert.AreEqual(1000, settlement.fine);
            Assert.AreEqual(0, settlement.performanceBonus);

            replay = new GameState(def);
            replay.UseAutomaticStaffing();
            replay.Replay(state.Journal);
            Assert.AreEqual(1, replay.ExtensionWeeks);
            Assert.AreEqual(state.Budget, replay.Budget);
            Assert.AreEqual(state.Result.Reason, replay.Result.Reason);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Extension_FinishesAtTheFinalLimitOrByDeclining(bool accept)
        {
            var state = new GameState(Negotiable(Card("A", 0)));
            state.Begin();
            for (int week = 0; week < 4; week++) state.EndDay();
            Assert.AreEqual(GamePhase.DeadlineReview, state.Phase);
            Assert.IsTrue(state.ResolveDeadline(accept));
            if (accept)
            {
                state.EndDay();
                state.EndDay();
            }
            Assert.AreEqual(EndReason.OutOfDays, state.Result.Reason);
            Assert.AreEqual(2000, state.Result.DeadlineFine);
            Assert.AreEqual(accept ? 4 : 3, state.DaysPlayed);
        }

        [Test]
        public void Extension_CarriesTheClockAndTheFineAcrossPhases()
        {
            var def = Negotiable(Card("A", 1), Card("B", 0, "A"));
            def.totalDays = 6;
            def.sequentialDelivery = true;
            MilestoneRules.Build(def, Value, weeklyMilestone: true);
            var state = new GameState(def);
            state.UseAutomaticStaffing();
            state.Begin();
            for (int week = 0; week < 5; week++) state.EndDay();
            state.TryMove("A", 1);
            state.TryMove("A", 2);
            state.EndDay();
            state.TryMove("A", 3);
            state.EndDay();
            Assert.AreEqual(GamePhase.DeadlineReview, state.Phase);
            Assert.IsTrue(state.ResolveDeadline(true));

            state.EndDay();
            Assert.IsTrue(state.TryMove("A", 4).Delivered);
            Assert.AreEqual(GamePhase.PhaseAccepted, state.Phase);
            int cash = state.Budget;
            Assert.IsTrue(state.ConfirmPhaseDelivery());
            Assert.IsTrue(state.OpenNextPhase());
            Assert.AreEqual(2, state.ContractPhaseIndex);
            Assert.AreEqual(8, state.Day);
            Assert.AreEqual(8, state.FinalDeadline);
            Assert.AreEqual(cash, state.Budget);
            Assert.AreEqual(2000, state.DeadlineFine);
        }

        [TestCase(ProjectTemplates.App)]
        [TestCase(ProjectTemplates.Portal)]
        public void LargeOffers_BalanceTheFirstPhaseAndKeepItsPrerequisites(int template)
        {
            var offer = new ProjectOffer
            {
                cards = 10, tier = Tiers.Giant, fit = OfferFit.Ambiciosa, template = template
            };
            var scope = ProjectTemplates.WeeklyScope(offer, ProjectTemplates.Create(template).cards);
            var first = System.Array.FindAll(scope, c => c.milestone == 1);
            Assert.AreEqual(10, scope.Length);
            Assert.AreEqual(5, first.Length);
            Assert.That(System.Array.FindAll(first, c => string.IsNullOrEmpty(c.dependsOn)).Length, Is.GreaterThanOrEqualTo(3));
            Assert.IsTrue(System.Array.TrueForAll(first, c => string.IsNullOrEmpty(c.dependsOn)
                || System.Array.Exists(first, prerequisite => prerequisite.id == c.dependsOn)));
        }

        [Test]
        public void ExpiredFirstPhase_IncludesTheSecondPhaseInTheUnacceptedScope()
        {
            var def = Mapped(1, Card("A", 1), Card("B", 0));
            def.weekly = def.weeklyPlanning = def.progressiveContracts = def.sequentialDelivery = def.team.weekly = true;
            MilestoneRules.Build(def, Value, weeklyMilestone: true);
            var state = new GameState(def);
            state.Begin();
            state.EndDay();
            state.EndDay();
            Assert.AreEqual(EndReason.OutOfDays, state.Result.Reason);
            Assert.AreEqual(2, state.Result.TotalCards);
            Assert.AreEqual(2, state.Result.ContractCards);
            Assert.AreEqual(0, state.Result.MilestonePaid);
            Assert.IsFalse(state.OpenNextPhase());
        }

        [Test]
        public void WeeklyDependencyAttempt_LosesPointsWithoutChangingMoneyOrWeek()
        {
            var def = Mapped(12, Card("A", 0), Card("B", 0, "A"));
            def.weekly = def.weeklyPlanning = def.progressiveContracts = def.team.weekly = true;
            var state = new GameState(def);
            state.Begin();
            state.TryMove("B", 1);
            int score = state.Score;
            int cash = state.Budget;
            var outcome = state.TryMove("B", 2);
            Assert.AreEqual(MoveError.DependencyPending, outcome.Check.Error);
            Assert.AreEqual(Concept.Impedimentos, outcome.Check.Concept);
            Assert.AreEqual(score - 25, state.Score);
            Assert.AreEqual(cash, state.Budget);
            Assert.AreEqual(0, state.DaysPlayed);
            Assert.AreEqual(1, state.Board.Find("B").ColumnIndex);
        }

        [Test]
        public void WeeklyFlow_DependencyRequiresAcceptedDelivery()
        {
            var def = Mapped(12, Card("A", 0), Card("B", 0, "A"));
            def.weekly = def.weeklyPlanning = def.weeklyFlow = def.progressiveContracts = def.team.weekly = true;
            var state = new GameState(def);
            state.Begin();
            Assert.IsTrue(state.TryMove("A", 1).Check.Ok);
            Assert.IsTrue(state.TryMove("A", 2).Check.Ok);
            Assert.IsTrue(state.TryMove("B", 1).Check.Ok);
            state.EndDay();
            Assert.IsTrue(state.TryMove("A", 3).Check.Ok);
            Assert.IsFalse(state.Preview("B", 2).Ok);
            state.EndDay();
            Assert.IsFalse(state.Preview("B", 2).Ok);
            Assert.IsTrue(state.TryMove("A", 4).Check.Ok);
            var adjustment = Card("AJ", 0);
            adjustment.acceptanceFor = "A";
            state.Board.Add(adjustment, 0);
            Assert.AreEqual(MoveError.DependencyPending, state.Preview("B", 2).Error);
            Assert.IsTrue(state.TryMove("AJ", 1).Check.Ok);
            Assert.IsTrue(state.TryMove("AJ", 2).Check.Ok);
            state.EndDay();
            Assert.IsTrue(state.TryMove("AJ", 3).Check.Ok);
            state.EndDay();
            Assert.IsTrue(state.TryMove("AJ", 4).Check.Ok);
            Assert.IsTrue(state.Preview("B", 2).Ok);
        }

        [Test]
        public void WeeklyFlow_ClosingWithBlockedWorkCostsPointsOnceAndPreservesTheWeek()
        {
            var def = Mapped(12, Card("A", 0), Card("B", 0, "A"));
            def.weekly = def.weeklyPlanning = def.weeklyFlow = def.progressiveContracts = def.team.weekly = true;
            var state = new GameState(def);
            state.Begin();
            // Simula um pré-requisito que voltou a estar pendente enquanto o dependente já estava no quadro.
            var dependent = state.Board.Find("B");
            state.Board.Move(dependent, 3);
            int cash = state.Budget;
            int score = state.Score;
            Assert.IsNull(state.EndDay());
            Assert.IsNull(state.EndDay());
            Assert.AreEqual(score - 25, state.Score);
            Assert.AreEqual(cash, state.Budget);
            Assert.Zero(state.DaysPlayed);
            Assert.IsTrue(state.TryMove("B", 1).Check.Ok);
            Assert.AreEqual(1, dependent.ColumnIndex);
            Assert.NotNull(state.EndDay());
        }

        [Test]
        public void WeeklyFlow_ReturnAndReorderPreserveWorkAndReplayTheOrder()
        {
            var def = Mapped(12, Card("A", 0), Card("B", 0));
            def.weekly = def.weeklyPlanning = def.weeklyFlow = def.progressiveContracts = def.team.weekly = true;
            var state = new GameState(def);
            state.Begin();
            foreach (string id in new[] { "A", "B" })
            {
                Assert.IsTrue(state.TryMove(id, 1).Check.Ok);
                Assert.IsTrue(state.TryMove(id, 2).Check.Ok);
            }
            state.EndDay();
            int score = state.Score;
            Assert.IsTrue(state.TryMove("A", 1).Check.Ok);
            Assert.IsTrue(state.TryMove("A", 2, 0).Check.Ok);
            Assert.Zero(state.Board.Find("A").Remaining[0]);
            Assert.AreEqual(score, state.Score);
            Assert.IsTrue(state.Reorder("A", 1));
            var replay = new GameState(def);
            replay.Replay(state.Journal);
            CollectionAssert.AreEqual(new[] { "B", "A" }, replay.Board.Columns[2].Cards.Select(c => c.Id));
            Assert.AreEqual(score, replay.Score);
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

        [TestCase(1, 0)]
        [TestCase(2, 2000)]
        [TestCase(3, 5000)]
        public void ProjectStars_AddBonusOnlyToFinalPayment(int stars, int bonus)
        {
            var offer = new ProjectOffer { value = 100000, finePercent = 30, projectResults = true };
            var r = new GameResult
            {
                Weekly = true, Stars = stars, Reason = EndReason.AllDelivered, HasMilestones = true,
                Delivered = 6, TotalCards = 6, ContractCards = 4, ContractDelivered = 4, MilestonePaid = 35000
            };
            var settlement = Contract.Settle(offer, r, 0);
            Assert.AreEqual(4, settlement.total);
            Assert.AreEqual(4, settlement.delivered);
            Assert.AreEqual(bonus, settlement.performanceBonus);
            Assert.AreEqual(35000 + bonus, settlement.Payment);
            Assert.AreEqual(100000 + bonus, settlement.Net);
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
