using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    public class NightmareTests
    {
        const int Todo = 1, Dev = 2, Test = 3;

        static GameState NewGame(int seed = 7)
        {
            var def = Difficulties.Apply(Phase1Content.Create(), Difficulty.Pesadelo);
            def.seed = seed;
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        /// <summary>Fase sem eventos nem sorteios, para testar uma regra isolada.</summary>
        static GameState Quiet()
        {
            var def = Phase1Content.Create();
            def.events = new EventDef[0];
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        static GameState PlayFlawless(int seed)
        {
            var s = NewGame(seed);
            AutoPlayer.PlayToEnd(s, 5000);
            return s;
        }

        [Test]
        public void Nightmare_AddsEvents_AndForcedDecisions()
        {
            var s = NewGame();
            Assert.GreaterOrEqual(s.Def.events.Length, 10);
            Assert.GreaterOrEqual(s.Def.events.Count(e => e.forced), 3);
            CollectionAssert.AreEqual(s.Def.events.OrderBy(e => e.day).Select(e => e.id).ToList(), s.Def.events.Select(e => e.id).ToList());
            Assert.AreEqual(Difficulties.EventCount(Phase1Content.Create(), Difficulty.Pesadelo), s.Def.events.Length);
        }

        [Test]
        public void OtherDifficulties_HaveNoSetbacks()
        {
            var def = Difficulties.Apply(Phase1Content.Create(), Difficulty.Dificil);
            Assert.IsTrue(def.setbacks == null || def.setbacks.Length == 0);
            Assert.AreEqual(3, def.events.Length);
            var r = AutoPlayer.PlayToEnd(new GameState(def));
            Assert.AreEqual(0, r.Setbacks);
        }

        [Test]
        public void SameSeed_SameGame()
        {
            var a = PlayFlawless(42).Result;
            var b = PlayFlawless(42).Result;
            Assert.AreEqual(a.Score, b.Score);
            Assert.AreEqual(a.Setbacks, b.Setbacks);
            Assert.AreEqual(42, a.Seed);
        }

        [Test]
        public void Setbacks_HappenAndAreLogged()
        {
            var s = PlayFlawless(3);
            Assert.Greater(s.Result.Setbacks, 0);
            Assert.AreEqual(s.Result.Setbacks, s.Log.Entries.Count(e => e.Kind == LogKind.Setback));
        }

        [Test]
        public void ThreeStars_ArePossible_ButRare()
        {
            int three = 0;
            const int runs = 400;
            for (int seed = 1; seed <= runs; seed++)
                if (PlayFlawless(seed).Result.Stars == 3) three++;
            Assert.Greater(three, 0, "Tem que ser possível.");
            Assert.Less(three, runs / 5, "Mesmo sem nenhum erro, 3 estrelas é exceção.");
        }

        [Test]
        public void CriticalCard_BlocksOthersFromWork()
        {
            var s = Quiet();
            s.TryMove("KF-01", Todo);
            s.Board.Add(new CardDef("HF", "Crítico", "", CardKind.Critico, 1, 1), Todo);
            var blocked = s.TryMove("KF-01", Dev);
            Assert.IsFalse(blocked.Check.Ok);
            Assert.AreEqual(MoveError.CriticalFirst, blocked.Check.Error);
            Assert.AreEqual(Concept.Priorizacao, blocked.Check.Concept);
            Assert.IsTrue(s.TryMove("HF", Dev).Check.Ok);
            Assert.IsTrue(s.TryMove("KF-01", Dev).Check.Ok, "Depois de puxar o crítico, a fila volta a andar.");
        }

        [Test]
        public void CriticalCard_InjectedByEvent_GetsDeadline()
        {
            var s = NewGame();
            var ev = s.Def.events.First(e => e.id == "pes-hotfix-seguranca");
            Assert.IsTrue(ev.forced);
            Assert.AreEqual(1, ev.options.Length, "Ordem: só há uma saída.");
            Assert.AreEqual(4, ev.injectCard.dueDays);
        }

        [Test]
        public void MissedCriticalDeadline_ChargesOnce()
        {
            var s = Quiet();
            var card = s.Board.Add(new CardDef("HF", "Crítico", "", CardKind.Critico, 1, 1), Todo);
            card.DueDay = 1;
            int score = s.Score, budget = s.Budget;
            var report = s.EndDay();
            var sc = s.Def.scoring;
            Assert.IsTrue(card.MissedDue);
            Assert.AreEqual(score + sc.criticalMissed, s.Score);
            Assert.AreEqual(budget + sc.criticalMissedBudget - s.Def.dailyCost, s.Budget);
            Assert.AreEqual(1, report.Setbacks.Count);
            int after = s.Score;
            s.EndDay();
            Assert.AreEqual(after, s.Score, "A multa é uma vez só.");
        }

        [Test]
        public void CriticalOnTime_GivesBonus()
        {
            var s = Quiet();
            var card = s.Board.Add(new CardDef("HF", "Crítico", "", CardKind.Critico, 1, 1), Todo);
            card.DueDay = 9;
            s.TryMove("HF", Dev);
            s.EndDay();
            s.TryMove("HF", Test);
            s.EndDay();
            int before = s.Score;
            var o = s.TryMove("HF", s.Board.Columns.Count - 1);
            var sc = s.Def.scoring;
            Assert.AreEqual(before + sc.validMove + sc.cardDelivered + sc.fastCycleBonus + sc.criticalOnTime + o.StreakBonus, s.Score);
        }

        [Test]
        public void ExtraWork_KeepsCardCountsRight()
        {
            var s = Quiet();
            s.TryMove("KF-03", Todo); // 1 dia de desenvolvimento
            s.TryMove("KF-03", Dev);
            var card = s.Board.Find("KF-03");
            card.AddWork(0, 2);
            Assert.AreEqual(3, card.TotalWork(0));
            Assert.AreEqual(0, card.WorkDone(0));
            s.EndDay();
            Assert.AreEqual(3, card.TotalWork(0), "O total não encolhe conforme o trabalho anda.");
            Assert.AreEqual(1, card.WorkDone(0));
            Assert.AreEqual(2, card.Remaining[0]);
        }

        [Test]
        public void StoppedColumn_SkipsOneDay()
        {
            var s = Quiet();
            s.TryMove("KF-01", Todo);
            s.TryMove("KF-01", Dev);
            var card = s.Board.Find("KF-01");
            s.Board.Columns[Dev].Stopped = true;
            var r = s.EndDay();
            Assert.AreEqual(2, card.Remaining[0]);
            Assert.AreEqual(0, r.Progressed);
            s.EndDay();
            Assert.AreEqual(1, card.Remaining[0], "A parada dura só um dia.");
        }

        [Test]
        public void ReduceWip_LowersLimit_AndResetRestoresIt()
        {
            var s = Quiet();
            var opt = new EventOptionDef { effect = EventEffect.ReduceWip, effectAmount = 1, columnId = Phase1Content.Dev };
            s.Rules.ApplyEffect(s.Board, new EventDef(), opt, null);
            Assert.AreEqual(2, s.Board.Columns[Dev].WipLimit);
            s.Reset();
            Assert.AreEqual(3, s.Board.Columns[Dev].WipLimit);
        }

        [Test]
        public void Hint_PointsToCriticalCard()
        {
            var s = Quiet();
            s.Board.Add(new CardDef("HF", "Crítico", "", CardKind.Critico, 1, 1), Todo);
            StringAssert.Contains("Crítico", s.RequestHint());
        }

        [Test]
        public void Json_RecordsSeedAndSetbacks()
        {
            var s = PlayFlawless(5);
            var json = s.Log.ToJson(s.Result, "t", "2026-10-30T00:00:00Z");
            StringAssert.Contains("\"difficulty\":\"pesadelo\"", json);
            StringAssert.Contains("\"seed\":5", json);
            StringAssert.Contains("\"kind\":\"Setback\"", json);
        }
    }
}
