using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    public class DifficultyTests
    {
        static GameState NewGame(Difficulty d)
        {
            var def = Difficulties.Apply(Phase1Content.Create(), d);
            def.seed = 7;
            return new GameState(def);
        }

        /// <summary>Sem sorteios: a mesma sequência de jogadas rende o mesmo em toda dificuldade.</summary>
        static GameState NoLuck(Difficulty d)
        {
            var s = NewGame(d);
            s.Def.risk = null;
            return s;
        }

        [Test]
        public void Normal_KeepsBaseValues()
        {
            var b = Phase1Content.Create();
            var s = NewGame(Difficulty.Normal);
            Assert.AreEqual(b.totalDays, s.Def.totalDays);
            Assert.AreEqual(b.startBudget, s.Budget);
        }

        [Test]
        public void Difficulty_ChangesDaysAndBudget_InOrder()
        {
            var easy = NewGame(Difficulty.Facil);
            var normal = NewGame(Difficulty.Normal);
            var hard = NewGame(Difficulty.Dificil);
            Assert.Greater(easy.Def.totalDays, normal.Def.totalDays);
            Assert.Greater(normal.Def.totalDays, hard.Def.totalDays);
            Assert.Greater(easy.Budget, normal.Budget);
            Assert.Greater(normal.Budget, hard.Budget);
        }

        [Test]
        public void Settings_DoesNotChangeThePhase()
        {
            var def = Phase1Content.Create();
            var s = Difficulties.Settings(def, Difficulty.Dificil);
            Assert.AreEqual(def.hard.totalDays, s.totalDays);
            Assert.AreEqual(Phase1Content.Create().totalDays, def.totalDays);
        }

        [Test]
        public void MissingSettings_FallBackToBase()
        {
            var def = Phase1Content.Create();
            def.hard = new DifficultyDef();
            Assert.AreEqual(def.totalDays, Difficulties.Settings(def, Difficulty.Dificil).totalDays);
        }

        [Test]
        public void EveryDifficulty_CanBeWon_WithAllMedals_AndSameScore()
        {
            int? score = null;
            foreach (var d in new[] { Difficulty.Facil, Difficulty.Normal, Difficulty.Dificil })
            {
                var r = AutoPlayer.PlayToEnd(NoLuck(d));
                Assert.AreEqual(EndReason.AllDelivered, r.Reason, d.ToString());
                Assert.AreEqual(Rewards.All.Length, r.MedalsEarned, d.ToString());
                Assert.AreEqual(3, r.Stars, d.ToString());
                Assert.AreEqual(d, r.Difficulty);
                score = score ?? r.Score;
                Assert.AreEqual(score, r.Score, "A mesma partida vale o mesmo em toda dificuldade.");
            }
        }

        [Test]
        public void Hard_EndsSooner_ThanEasy()
        {
            var hard = NewGame(Difficulty.Dificil);
            hard.Begin();
            for (int i = 0; i < 60 && hard.Phase != GamePhase.Result; i++)
            {
                if (hard.Phase == GamePhase.Event) hard.ChooseOption(0);
                else hard.EndDay();
            }
            Assert.AreEqual(EndReason.OutOfDays, hard.EndReason);
            Assert.AreEqual(hard.Def.totalDays + 1, hard.Day);
        }

        [Test]
        public void Hard_PunishesErrors_WithBudget()
        {
            var s = NewGame(Difficulty.Dificil);
            s.Begin();
            for (int i = 0; i < 2000 && s.Phase != GamePhase.Result; i++)
            {
                if (s.Phase == GamePhase.Event)
                {
                    var opts = s.PendingEvent.Def.options;
                    int wrong = System.Array.FindIndex(opts, o => o.outcome == OutcomeKind.Wrong);
                    s.ChooseOption(wrong < 0 ? 0 : wrong);
                }
                else AutoPlayer.Step(s);
            }
            Assert.AreEqual(EndReason.OutOfBudget, s.EndReason, "No difícil, decisões erradas quebram o projeto.");
        }

        [Test]
        public void EarlyDeliveryMedal_UsesTheSameDay_InEveryDifficulty()
        {
            foreach (var d in Difficulties.All)
            {
                var r = AutoPlayer.PlayToEnd(NewGame(d));
                var m = r.Medals.First(x => x.Medal == Medal.EntregaAntecipada);
                StringAssert.Contains("dia " + Phase1Content.Create().scoring.earlyDeliveryDay, m.Requirement);
            }
        }

        [Test]
        public void Reset_KeepsDifficulty()
        {
            var s = NewGame(Difficulty.Facil);
            int budget = s.Budget;
            s.Reset();
            Assert.AreEqual(budget, s.Budget);
            Assert.AreEqual(Difficulty.Facil, s.Def.difficulty);
        }

        [Test]
        public void Json_RecordsDifficulty()
        {
            var s = NewGame(Difficulty.Dificil);
            var r = AutoPlayer.PlayToEnd(s);
            StringAssert.Contains("\"difficulty\":\"dificil\"", s.Log.ToJson(r, "t", "2026-10-30T00:00:00Z"));
        }
    }
}
