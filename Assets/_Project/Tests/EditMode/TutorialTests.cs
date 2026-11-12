using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>Tutorial com mentor (ADR-0028): cada passo só avança depois da ação guiada.</summary>
    public class TutorialTests
    {
        const int Todo = TutorialContent.Todo, Dev = TutorialContent.Dev, Test = TutorialContent.Test, Done = TutorialContent.Done;

        static (GameState state, TutorialRun run) Start(int lesson)
        {
            var l = TutorialContent.Lesson(lesson);
            var s = new GameState(l.create());
            var run = new TutorialRun(l, s);
            s.Begin();
            return (s, run);
        }

        /// <summary>Lê todas as falas seguidas (passos de CONTINUAR).</summary>
        static void ReadAll(TutorialRun run)
        {
            while (run.Continue()) { }
        }

        [Test]
        public void EveryLesson_HasABoardAndEndsWithAMentorLine()
        {
            Assert.AreEqual(3, TutorialContent.Lessons.Length);
            foreach (var l in TutorialContent.Lessons)
            {
                var def = l.create();
                Assert.IsNotNull(def.cards);
                Assert.IsEmpty(def.events, "Lição não tem evento: um conceito por vez.");
                Assert.IsNull(def.risk, "Lição não sorteia atraso nem bug.");
                Assert.AreEqual(TutorialGoal.Continue, l.steps[l.steps.Length - 1].goal, l.id);
                foreach (var step in l.steps) Assert.IsNotEmpty(step.lines, l.id);
            }
        }

        [Test]
        public void Continue_OnlyWorksOnReadingSteps()
        {
            var (_, run) = Start(0);

            Assert.IsTrue(run.Continue());
            Assert.AreEqual(TutorialGoal.CardInColumn, run.Current.goal);
            Assert.IsFalse(run.Continue(), "Passo de ação não avança com CONTINUAR.");
        }

        [Test]
        public void ActionStep_AdvancesOnlyAfterTheRightMove()
        {
            var (s, run) = Start(0);
            ReadAll(run);
            int step = run.Index;

            s.TryMove("T1", Dev);
            Assert.AreEqual(step, run.Index, "Pular coluna é erro: o passo continua.");

            s.TryMove("T1", Todo);
            Assert.AreEqual(step + 1, run.Index);
        }

        [Test]
        public void Lesson1_PlaysToTheEnd()
        {
            var (s, run) = Start(0);
            bool completed = false;
            run.Completed += () => completed = true;

            ReadAll(run);
            s.TryMove("T1", Todo);
            s.TryMove("T1", Dev);
            s.EndDay();
            s.TryMove("T1", Test);
            s.EndDay();
            s.TryMove("T1", Done);
            ReadAll(run);
            for (int c = Todo; c <= Dev; c++) s.TryMove("T2", c);
            s.EndDay();
            s.TryMove("T2", Test);
            s.EndDay();
            s.TryMove("T2", Done);
            ReadAll(run);

            Assert.IsTrue(run.Done);
            Assert.IsTrue(completed);
        }

        [Test]
        public void Lesson2_TheWipErrorIsPartOfTheLesson()
        {
            var (s, run) = Start(1);
            ReadAll(run);
            foreach (var id in new[] { "W1", "W2" })
                for (int c = Todo; c <= Dev; c++) s.TryMove(id, c);
            Assert.AreEqual(TutorialGoal.MoveError, run.Current.goal);

            s.TryMove("W3", Todo);
            s.TryMove("W3", Dev);

            Assert.AreEqual(TutorialGoal.Continue, run.Current.goal, "Tentar furar o WIP cumpre o passo.");
        }

        [Test]
        public void Lesson3_ReassigningToTheBottleneckAdvances()
        {
            var (s, run) = Start(2);
            ReadAll(run);
            foreach (var id in new[] { "E1", "E2" })
                for (int c = Todo; c <= Dev; c++) s.TryMove(id, c);
            s.EndDay();
            s.TryMove("E1", Test);
            s.TryMove("E2", Test);
            Assert.AreEqual(TutorialGoal.AssignOffSkill, run.Current.goal);

            var stuck = s.Board.Columns[Test].Cards.Find(c => s.Team.On(c).Count == 0);
            s.Assign("caio", stuck.Id);

            Assert.AreEqual(TutorialGoal.EndDays, run.Current.goal);
        }
    }
}
