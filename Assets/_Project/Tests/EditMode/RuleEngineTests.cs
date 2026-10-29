using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    public class RuleEngineTests
    {
        const int Backlog = 0, Todo = 1, Dev = 2, Test = 3, Done = 4;

        Board board;
        RuleEngine rules;

        [SetUp]
        public void SetUp()
        {
            board = new Board(Phase1Content.Create().columns);
            rules = new RuleEngine();
        }

        Card AddCard(string id, int column, int dev = 1, int test = 1) =>
            board.Add(new CardDef(id, "Tarefa " + id, "", CardKind.Funcionalidade, dev, test), column);

        [Test]
        public void NextColumn_IsValid()
        {
            var c = AddCard("A", Backlog);
            var check = rules.Validate(board, c, Todo);
            Assert.IsTrue(check.Ok);
            Assert.AreEqual(Concept.Fluxo, check.Concept);
        }

        [Test]
        public void SkippingAColumn_IsFlowError()
        {
            var c = AddCard("A", Backlog);
            var check = rules.Validate(board, c, Dev);
            Assert.IsFalse(check.Ok);
            Assert.AreEqual(MoveError.SkippedStage, check.Error);
            Assert.AreEqual(Concept.Fluxo, check.Concept);
            StringAssert.Contains("A Fazer", check.Explanation);
        }

        [Test]
        public void MovingBackward_IsWrongColumn()
        {
            var c = AddCard("A", Dev);
            var check = rules.Validate(board, c, Todo);
            Assert.IsFalse(check.Ok);
            Assert.AreEqual(MoveError.Backward, check.Error);
            Assert.AreEqual(Concept.Fluxo, check.Concept);
        }

        [Test]
        public void SameColumn_IsNeutral()
        {
            var c = AddCard("A", Todo);
            var check = rules.Validate(board, c, Todo);
            Assert.IsFalse(check.Ok);
            Assert.IsTrue(check.IsNeutral);
        }

        [Test]
        public void FullDevColumn_RejectsNewCard_WithWipConcept()
        {
            AddCard("A", Dev); AddCard("B", Dev); AddCard("C", Dev);
            var d = AddCard("D", Todo);
            var check = rules.Validate(board, d, Dev);
            Assert.IsFalse(check.Ok);
            Assert.AreEqual(MoveError.WipExceeded, check.Error);
            Assert.AreEqual(Concept.LimiteWip, check.Concept);
            StringAssert.Contains("3/3", check.Explanation);
        }

        [Test]
        public void DevColumnWithSpace_AcceptsCard_CreditingWip()
        {
            AddCard("A", Dev); AddCard("B", Dev);
            var c = AddCard("C", Todo);
            var check = rules.Validate(board, c, Dev);
            Assert.IsTrue(check.Ok);
            Assert.AreEqual(Concept.LimiteWip, check.Concept);
        }

        [Test]
        public void UnfinishedWork_CannotLeaveWorkColumn()
        {
            var c = AddCard("A", Dev, dev: 2);
            var check = rules.Validate(board, c, Test);
            Assert.IsFalse(check.Ok);
            Assert.AreEqual(MoveError.WorkUnfinished, check.Error);
            Assert.AreEqual(Concept.DefinicaoDePronto, check.Concept);
            StringAssert.Contains("2 dias", check.Explanation);
        }

        [Test]
        public void FinishedWork_CanAdvance()
        {
            var c = AddCard("A", Dev, dev: 1);
            c.Remaining[0] = 0;
            Assert.IsTrue(rules.Validate(board, c, Test).Ok);
        }

        [Test]
        public void UnfinishedCheck_ComesBeforeWipCheck()
        {
            AddCard("X", Test); AddCard("Y", Test);
            var c = AddCard("A", Dev, dev: 1);
            Assert.AreEqual(MoveError.WorkUnfinished, rules.Validate(board, c, Test).Error);
            c.Remaining[0] = 0;
            Assert.AreEqual(MoveError.WipExceeded, rules.Validate(board, c, Test).Error);
        }

        [Test]
        public void Stars_FollowThresholds()
        {
            var def = Phase1Content.Create();
            Assert.AreEqual(1, RuleEngine.Stars(def, 0, EndReason.OutOfDays));
            Assert.AreEqual(2, RuleEngine.Stars(def, def.star2Score, EndReason.AllDelivered));
            Assert.AreEqual(3, RuleEngine.Stars(def, def.star3Score, EndReason.AllDelivered));
            Assert.AreEqual(1, RuleEngine.Stars(def, def.star3Score + 500, EndReason.OutOfBudget));
            Assert.AreEqual(2, RuleEngine.Stars(def, def.star3Score + 500, EndReason.OutOfDays), "3 estrelas só entregando tudo.");
        }

        [Test]
        public void PickTarget_PrefersTestingColumn_ThenAnyWorkColumn()
        {
            Assert.IsNull(rules.PickTarget(board, EventTarget.CardInLastWorkColumn));
            var dev = AddCard("A", Dev);
            Assert.AreSame(dev, rules.PickTarget(board, EventTarget.CardInLastWorkColumn));
            var test = AddCard("B", Test);
            Assert.AreSame(test, rules.PickTarget(board, EventTarget.CardInLastWorkColumn));
        }

        [Test]
        public void InjectCard_GoesToTopOfColumn()
        {
            AddCard("A", Todo);
            var ev = new EventDef { id = "e", injectCard = new CardDef("U", "Urgente", "", CardKind.Urgente, 1, 1) };
            var opt = new EventOptionDef { effect = EventEffect.InjectCard, columnId = Phase1Content.Todo };
            rules.ApplyEffect(board, ev, opt, null);
            Assert.AreEqual("U", board.Columns[Todo].Cards[0].Id);
            Assert.AreEqual(2, board.Columns[Todo].Count);
        }

        [Test]
        public void AddWorkToColumn_AffectsEveryCardThere()
        {
            var a = AddCard("A", Dev, dev: 1);
            var b = AddCard("B", Dev, dev: 2);
            var opt = new EventOptionDef { effect = EventEffect.AddWorkToColumn, effectAmount = 1, columnId = Phase1Content.Dev };
            rules.ApplyEffect(board, new EventDef(), opt, null);
            Assert.AreEqual(2, a.Remaining[0]);
            Assert.AreEqual(3, b.Remaining[0]);
        }
    }
}
