using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    public class GameStateTests
    {
        const int Backlog = 0, Todo = 1, Dev = 2, Test = 3, Done = 4;

        static GameState NewGame()
        {
            var s = new GameState(Phase1Content.Create());
            s.Begin();
            return s;
        }

        [Test]
        public void StartsInBriefing_ThenPlaying()
        {
            var s = new GameState(Phase1Content.Create());
            Assert.AreEqual(GamePhase.Briefing, s.Phase);
            Assert.IsFalse(s.CanAct);
            s.Begin();
            Assert.AreEqual(GamePhase.Playing, s.Phase);
            Assert.AreEqual(1, s.Day);
            Assert.AreEqual(s.Def.startBudget, s.Budget);
            Assert.AreEqual(9, s.TotalCards);
        }

        [Test]
        public void ValidMove_AddsScore_AndLogsCorrectConcept()
        {
            var s = NewGame();
            var o = s.TryMove("KF-01", Todo);
            Assert.IsTrue(o.Check.Ok);
            Assert.AreEqual(s.Def.scoring.validMove, s.Score);
            Assert.AreEqual(1, s.Log.Tally(Concept.Fluxo).Correct);
            Assert.AreEqual(Todo, s.Board.Find("KF-01").ColumnIndex);
        }

        [Test]
        public void InvalidMove_KeepsCard_PenalizesAndExplains()
        {
            var s = NewGame();
            MoveOutcome seen = null;
            s.MoveResolved += o => seen = o;
            var o2 = s.TryMove("KF-01", Dev);
            Assert.IsFalse(o2.Check.Ok);
            Assert.AreSame(o2, seen);
            Assert.AreEqual(Backlog, s.Board.Find("KF-01").ColumnIndex);
            Assert.AreEqual(s.Def.scoring.moveError, s.Score);
            Assert.AreEqual(s.Def.startBudget + s.Def.scoring.moveErrorBudget, s.Budget);
            Assert.AreEqual(1, s.Log.Errors);
            Assert.AreEqual(1, s.Log.Tally(Concept.Fluxo).Wrong);
            Assert.IsFalse(string.IsNullOrEmpty(s.Log.Last.Message));
        }

        [Test]
        public void SameColumnDrop_IsIgnored()
        {
            var s = NewGame();
            s.TryMove("KF-01", Backlog);
            Assert.AreEqual(0, s.Score);
            Assert.AreEqual(0, s.Log.Errors);
        }

        [Test]
        public void EndDay_AdvancesWork_PaysCost()
        {
            var s = NewGame();
            s.TryMove("KF-03", Todo);
            s.TryMove("KF-03", Dev);
            var card = s.Board.Find("KF-03");
            Assert.AreEqual(1, card.StartDay);
            var report = s.EndDay();
            Assert.AreEqual(2, s.Day);
            Assert.AreEqual(0, card.Remaining[0]);
            Assert.Contains(card, report.Finished);
            Assert.AreEqual(s.Def.startBudget - s.Def.dailyCost, s.Budget);
        }

        [Test]
        public void Delivery_RecordsCycleTime_AndBonus()
        {
            var s = NewGame();
            s.TryMove("KF-03", Todo);
            s.TryMove("KF-03", Dev);
            s.EndDay();
            s.TryMove("KF-03", Test);
            s.EndDay();
            int before = s.Score;
            var o = s.TryMove("KF-03", Done);
            Assert.IsTrue(o.Delivered);
            Assert.IsTrue(o.FastCycle);
            var card = s.Board.Find("KF-03");
            Assert.AreEqual(2, card.CycleTime);
            Assert.AreEqual(s.Def.scoring.streakBonus, o.StreakBonus, "4º acerto seguido: ritmo nível 1.");
            Assert.AreEqual(before + s.Def.scoring.validMove + s.Def.scoring.cardDelivered + s.Def.scoring.fastCycleBonus + o.StreakBonus, s.Score);
            Assert.AreEqual(1, s.Delivered);
            Assert.AreEqual(2.0, s.AverageCycleTime, 1e-6);
        }

        [Test]
        public void Event_PausesPlay_UntilOptionChosen()
        {
            var s = NewGame();
            ActiveEvent raised = null;
            s.EventRaised += e => raised = e;
            s.TryMove("KF-03", Todo);
            s.TryMove("KF-03", Dev);
            while (s.Day < 4 && s.Phase == GamePhase.Playing) s.EndDay();
            Assert.AreEqual(GamePhase.Event, s.Phase);
            Assert.IsNotNull(raised);
            Assert.AreEqual("ev-defeito-critico", raised.Def.id);
            Assert.IsNull(s.TryMove("KF-01", Todo), "Não se joga com evento aberto.");

            int budget = s.Budget;
            var res = s.ChooseOption(2); // Ignorar
            Assert.AreEqual(OutcomeKind.Wrong, res.Option.outcome);
            Assert.AreEqual(GamePhase.Playing, s.Phase);
            Assert.AreEqual(budget - 2500, s.Budget);
            Assert.AreEqual(1, s.Log.Tally(Concept.Impedimentos).Wrong);
        }

        [Test]
        public void Event_WaitsForATarget()
        {
            var s = NewGame();
            while (s.Day < 6) s.EndDay();
            Assert.AreEqual(GamePhase.Playing, s.Phase, "Sem cartão em trabalho, o defeito crítico não aparece.");
        }

        [Test]
        public void Hint_IsCounted()
        {
            var s = NewGame();
            var h = s.RequestHint();
            Assert.IsFalse(string.IsNullOrEmpty(h));
            s.RequestHint();
            Assert.AreEqual(2, s.HintsUsed);
            Assert.AreEqual(2, s.BuildResult().HintsUsed);
        }

        [Test]
        public void IdlePlayer_RunsOutOfDays()
        {
            var s = NewGame();
            GameResult ended = null;
            s.Ended += r => ended = r;
            for (int i = 0; i < 40 && s.Phase != GamePhase.Result; i++)
            {
                if (s.Phase == GamePhase.Event) s.ChooseOption(0);
                else s.EndDay();
            }
            Assert.AreEqual(GamePhase.Result, s.Phase);
            Assert.AreEqual(EndReason.OutOfDays, s.EndReason);
            Assert.IsNotNull(ended);
            Assert.AreEqual(1, ended.Stars);
            Assert.AreEqual(0, ended.Delivered);
        }

        [Test]
        public void RepeatedErrors_ExhaustBudget()
        {
            var s = NewGame();
            for (int i = 0; i < 200 && s.Phase == GamePhase.Playing; i++) s.TryMove("KF-01", Done);
            Assert.AreEqual(EndReason.OutOfBudget, s.EndReason);
            Assert.AreEqual(1, s.Result.Stars);
        }

        [Test]
        public void GoodPlayer_DeliversEverything_WithThreeStars()
        {
            var s = new GameState(Phase1Content.Create());
            var r = AutoPlayer.PlayToEnd(s);
            Assert.IsNotNull(r);
            Assert.AreEqual(EndReason.AllDelivered, r.Reason, $"Terminou no dia {s.Day}");
            Assert.AreEqual(10, r.TotalCards, "O pedido urgente entrou no quadro.");
            Assert.AreEqual(0, r.Errors);
            Assert.AreEqual(3, r.Stars, $"Pontuação {r.Score}");
            foreach (var c in r.Concepts)
                Assert.AreEqual(0, c.Tally.Wrong, c.Concept.ToString());
        }

        [Test]
        public void Reset_RestoresInitialState()
        {
            var s = new GameState(Phase1Content.Create());
            AutoPlayer.PlayToEnd(s);
            s.Reset();
            Assert.AreEqual(GamePhase.Briefing, s.Phase);
            Assert.AreEqual(1, s.Day);
            Assert.AreEqual(0, s.Score);
            Assert.AreEqual(9, s.TotalCards);
            Assert.AreEqual(0, s.HintsUsed);
            Assert.AreEqual(9, s.Board.Columns[Backlog].Count);
        }
    }
}
