using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    public class RewardsTests
    {
        const int Backlog = 0, Todo = 1, Dev = 2, Test = 3, Done = 4;

        static GameState NewGame()
        {
            var s = new GameState(Phase1Content.Create());
            s.Begin();
            return s;
        }

        [Test]
        public void Streak_RaisesBonus_InTiers_UpToTheCap()
        {
            var s = NewGame();
            var sc = s.Def.scoring;
            var bonuses = new[] { "KF-01", "KF-02", "KF-03" }
                .Select(id => s.TryMove(id, Todo).StreakBonus).ToList();
            CollectionAssert.AreEqual(new[] { 0, 0, sc.streakBonus }, bonuses);
            Assert.AreEqual(3, s.Streak);
            Assert.AreEqual(1, s.StreakTier);

            s.TryMove("KF-01", Dev);
            s.TryMove("KF-02", Dev);
            var sixth = s.TryMove("KF-03", Dev);
            Assert.AreEqual(2 * sc.streakBonus, sixth.StreakBonus);
            Assert.AreEqual(sc.validMove + 2 * sc.streakBonus, sixth.ScoreDelta);

            s.TryMove("KF-04", Todo);
            s.TryMove("KF-05", Todo);
            var ninth = s.TryMove("KF-06", Todo);
            Assert.AreEqual(sc.streakMaxTier * sc.streakBonus, ninth.StreakBonus, "O ritmo tem teto.");
        }

        [Test]
        public void Error_ResetsStreak_ButKeepsBest()
        {
            var s = NewGame();
            s.TryMove("KF-01", Todo);
            s.TryMove("KF-02", Todo);
            s.TryMove("KF-03", Todo);
            s.TryMove("KF-04", Dev); // pula etapa
            Assert.AreEqual(0, s.Streak);
            Assert.AreEqual(3, s.BestStreak);
            Assert.AreEqual(0, s.TryMove("KF-04", Todo).StreakBonus);
        }

        [Test]
        public void OrganizedDay_GivesBonus()
        {
            var s = NewGame();
            s.TryMove("KF-03", Todo);
            s.TryMove("KF-03", Dev);
            int before = s.Score;
            var r = s.EndDay();
            Assert.IsTrue(r.Organized);
            Assert.AreEqual(s.Def.scoring.organizedDay, r.Bonus);
            Assert.AreEqual(before + s.Def.scoring.organizedDay, s.Score);
            Assert.AreEqual(1, s.OrganizedDays);
            Assert.AreEqual(1, s.DaysPlayed);
        }

        [Test]
        public void DayWithError_IsNotOrganized()
        {
            var s = NewGame();
            s.TryMove("KF-03", Todo);
            s.TryMove("KF-03", Dev);
            s.TryMove("KF-01", Done);
            var r = s.EndDay();
            Assert.IsFalse(r.Organized);
            Assert.AreEqual(1, r.Errors);
            Assert.AreEqual(0, s.OrganizedDays);
        }

        [Test]
        public void IdleDay_IsNotOrganized()
        {
            var s = NewGame();
            var r = s.EndDay();
            Assert.IsFalse(r.Organized, "Equipe parada não é quadro organizado.");
        }

        [Test]
        public void ForgottenReadyCard_BreaksOrganizedDay()
        {
            var s = NewGame();
            s.TryMove("KF-03", Todo);
            s.TryMove("KF-03", Dev);
            s.EndDay(); // KF-03 termina o desenvolvimento
            s.TryMove("KF-01", Todo);
            s.TryMove("KF-01", Dev);
            var r = s.EndDay(); // KF-03 podia ter ido para Testes
            Assert.IsTrue(r.Progressed > 0);
            CollectionAssert.Contains(r.Waiting, s.Board.Find("KF-03"));
            Assert.IsFalse(r.Organized);
        }

        [Test]
        public void ReadyCard_BlockedByFullColumn_DoesNotCountAsForgotten()
        {
            var s = NewGame();
            var test = s.Board.Columns[Test];
            test.WipLimit = 0; // sem limite para montar a cena
            s.TryMove("KF-03", Todo);
            s.TryMove("KF-03", Dev);
            s.EndDay();
            test.WipLimit = 1;
            s.Board.Add(new CardDef("X-1", "Ocupa Testes", "", CardKind.Funcionalidade, 0, 5), Test);
            var r = s.EndDay();
            CollectionAssert.DoesNotContain(r.Waiting, s.Board.Find("KF-03"), "Testes cheio: esperar é respeitar o WIP.");
        }

        [Test]
        public void PerfectPlayer_EarnsAllMedals()
        {
            var s = new GameState(Phase1Content.Create());
            var r = AutoPlayer.PlayToEnd(s);
            Assert.AreEqual(EndReason.AllDelivered, r.Reason);
            Assert.AreEqual(Rewards.All.Length, r.Medals.Count);
            foreach (var m in r.Medals) Assert.IsTrue(m.Earned, m.Medal.ToString());
            Assert.AreEqual(r.Medals.Sum(m => m.Bonus), r.MedalBonus);
            Assert.GreaterOrEqual(r.BestStreak, Rewards.RitmoDeOuroStreak);
            Assert.AreEqual(3, r.Stars);
        }

        [TestCase(4, false)]
        [TestCase(5, true)]
        public void WeeklyEarlyDelivery_RequiresFinishingBeforeTheLastWeek(int deadline, bool earned)
        {
            var company = Company.New(Difficulty.Normal);
            var offer = company.Offers[0];
            offer.days = deadline;
            var def = OfficeContent.ProjectFor(offer, company.Cash, Difficulty.Normal, company.BuildTeamDef());
            def.setbackChance = 0;
            def.risk = new RiskDef();
            def.team.vacationChance = 0;
            var result = AutoPlayer.PlayToEnd(new GameState(def), true);

            Assert.AreEqual(EndReason.AllDelivered, result.Reason);
            Assert.AreEqual(4, result.DaysUsed);
            Assert.AreEqual(earned, result.Medals.First(m => m.Medal == Medal.EntregaAntecipada).Earned);
        }

        [Test]
        public void OneError_LosesFluxoLimpo_Only()
        {
            var s = NewGame();
            s.TryMove("KF-01", Done);
            var r = AutoPlayer.PlayToEnd(s);
            Assert.AreEqual(EndReason.AllDelivered, r.Reason);
            Assert.IsFalse(r.Medals.First(m => m.Medal == Medal.FluxoLimpo).Earned);
            Assert.IsTrue(r.Medals.First(m => m.Medal == Medal.CicloNaMeta).Earned);
            Assert.IsTrue(r.Medals.First(m => m.Medal == Medal.DecisoesCertas).Earned);
        }

        [Test]
        public void WrongEventChoice_LosesDecisoesCertas()
        {
            var s = NewGame();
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
            Assert.IsFalse(s.Result.Medals.First(m => m.Medal == Medal.DecisoesCertas).Earned);
        }

        [Test]
        public void MissedDeadline_GivesNoMedals()
        {
            var s = NewGame();
            for (int i = 0; i < 60 && s.Phase != GamePhase.Result; i++)
            {
                if (s.Phase == GamePhase.Event) s.ChooseOption(0);
                else s.EndDay();
            }
            Assert.AreEqual(EndReason.OutOfDays, s.EndReason);
            Assert.AreEqual(Rewards.All.Length, s.Result.Medals.Count);
            Assert.AreEqual(0, s.Result.MedalsEarned);
            Assert.AreEqual(0, s.Result.MedalBonus);
        }

        [Test]
        public void Json_RecordsRewards()
        {
            var s = new GameState(Phase1Content.Create());
            var r = AutoPlayer.PlayToEnd(s);
            var json = s.Log.ToJson(r, "t", "2026-10-29T00:00:00Z");
            StringAssert.Contains("\"best_streak\":" + r.BestStreak, json);
            StringAssert.Contains("\"organized_days\":" + r.OrganizedDays, json);
            StringAssert.Contains("{\"medal\":\"fluxo_limpo\",\"earned\":1}", json);
            StringAssert.Contains("\"kind\":\"Reward\"", json);
        }

        [Test]
        public void Reset_ClearsRewards()
        {
            var s = new GameState(Phase1Content.Create());
            AutoPlayer.PlayToEnd(s);
            s.Reset();
            Assert.AreEqual(0, s.Streak);
            Assert.AreEqual(0, s.BestStreak);
            Assert.AreEqual(0, s.OrganizedDays);
            Assert.AreEqual(0, s.DaysPlayed);
            Assert.AreEqual(0, s.Medals.Count);
        }
    }
}
