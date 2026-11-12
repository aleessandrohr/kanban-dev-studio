using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    public class RiskTests
    {
        const int Backlog = 0, Todo = 1, Dev = 2, Test = 3, Done = 4;

        static GameState Risky(double delay, double bug, int maxBugs = 9, params CardDef[] cards)
        {
            var def = Phase1Content.Create();
            def.events = new EventDef[0];
            def.risk = new RiskDef(delay, bug, maxBugs);
            def.seed = 7;
            if (cards.Length > 0) def.cards = cards;
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        static MoveOutcome Deliver(GameState s, string id)
        {
            s.TryMove(id, Todo);
            s.TryMove(id, Dev);
            var card = s.Board.Find(id);
            while (card.Remaining[0] > 0) s.EndDay();
            s.TryMove(id, Test);
            while (card.Remaining[1] > 0) s.EndDay();
            return s.TryMove(id, Done);
        }

        [Test]
        public void Risk_GrowsWithDifficulty()
        {
            var phase = Phase1Content.Create();
            var risks = Difficulties.All.Select(d => Difficulties.Settings(phase, d).risk).ToList();
            for (int i = 1; i < risks.Count; i++)
            {
                Assert.Greater(risks[i].delayChance, risks[i - 1].delayChance);
                Assert.Greater(risks[i].bugChance, risks[i - 1].bugChance);
                Assert.GreaterOrEqual(risks[i].maxBugs, risks[i - 1].maxBugs);
            }
            Assert.Greater(risks[0].delayChance, 0, "Até no Fácil existe risco.");
            Assert.Greater(risks[0].bugChance, 0);
        }

        [Test]
        public void Apply_CopiesRiskOfTheDifficulty()
        {
            var def = Difficulties.Apply(Phase1Content.Create(), Difficulty.Dificil);
            Assert.AreSame(def.hard.risk, def.risk);
            Assert.IsNull(Phase1Content.Create().risk, "Sem dificuldade aplicada não há sorteio.");
        }

        [Test]
        public void Delay_KeepsCardInTheStage_AndDayStaysOrganized()
        {
            var s = Risky(1, 0);
            s.TryMove("KF-03", Todo); // 1 dia de desenvolvimento
            s.TryMove("KF-03", Dev);
            var card = s.Board.Find("KF-03");
            var r = s.EndDay();
            Assert.AreEqual(1, card.Remaining[0]);
            Assert.IsTrue(card.Delayed);
            CollectionAssert.Contains(r.Delayed, card);
            Assert.AreEqual(0, r.Finished.Count);
            Assert.IsTrue(r.Organized, "Azar não é desorganização.");
            Assert.AreEqual(1, s.Log.Delays);
            Assert.AreEqual(1, r.Setbacks.Count(x => x.Title == "ATRASO"));
            s.Def.risk.delayChance = 0;
            s.EndDay();
            Assert.AreEqual(0, card.Remaining[0]);
            Assert.IsFalse(card.Delayed, "A marca some quando a etapa termina.");
        }

        [Test]
        public void Delay_OnlyHitsTheLastDayOfTheStage()
        {
            var s = Risky(1, 0);
            s.TryMove("KF-02", Todo); // 3 dias de desenvolvimento
            s.TryMove("KF-02", Dev);
            var card = s.Board.Find("KF-02");
            s.EndDay();
            s.EndDay();
            Assert.AreEqual(1, card.Remaining[0]);
            Assert.AreEqual(0, s.Log.Delays);
            s.EndDay();
            Assert.AreEqual(1, card.Remaining[0]);
            Assert.AreEqual(1, s.Log.Delays);
        }

        [Test]
        public void Delay_AlsoHappensInTests()
        {
            var s = Risky(0, 0);
            s.TryMove("KF-03", Todo);
            s.TryMove("KF-03", Dev);
            s.EndDay();
            s.TryMove("KF-03", Test);
            s.Def.risk.delayChance = 1;
            s.EndDay();
            Assert.AreEqual(1, s.Board.Find("KF-03").Remaining[1]);
        }

        [Test]
        public void NoRisk_NoDelayAndNoBug()
        {
            var s = Risky(0, 0);
            Assert.IsNull(Deliver(s, "KF-03").NewBug);
            Assert.AreEqual(0, s.Log.Delays);
            Assert.AreEqual(0, s.Log.NewBugs);
        }

        [Test]
        public void Delivery_CanCreateBug_OnTopOfBacklog()
        {
            var s = Risky(0, 1);
            int total = s.TotalCards;
            var o = Deliver(s, "KF-03");
            Assert.IsNotNull(o.NewBug);
            Assert.AreEqual("BG-01", o.NewBug.Id);
            Assert.AreEqual(total + 1, s.TotalCards);
            Assert.AreSame(o.NewBug, s.Board.Columns[Backlog].Cards[0]);
            StringAssert.Contains("Cadastro de cursos", o.NewBug.Title);
            StringAssert.Contains("KF-03", o.NewBug.Def.detail);
            Assert.AreEqual(CardKind.Defeito, o.NewBug.Def.kind);
            Assert.AreEqual(1, s.Log.NewBugs);
        }

        [Test]
        public void BugOnLastCard_KeepsTheGameOpen_UntilItIsDelivered()
        {
            var s = Risky(0, 1, 9, new CardDef("A", "Único", "", CardKind.Funcionalidade, 1, 1));
            var o = Deliver(s, "A");
            Assert.AreEqual(GamePhase.Playing, s.Phase, "Ainda falta o bug.");
            Assert.AreEqual(EndReason.None, s.EndReason);
            Deliver(s, o.NewBug.Id);
            Assert.AreEqual(EndReason.AllDelivered, s.EndReason);
            Assert.AreEqual(2, s.Result.TotalCards);
        }

        [Test]
        public void BugFix_DoesNotCreateAnotherBug_AndGivesNoDeliveryPoints()
        {
            var s = Risky(0, 1);
            var bug = Deliver(s, "KF-03").NewBug;
            var o = Deliver(s, bug.Id);
            Assert.IsNull(o.NewBug);
            Assert.IsFalse(o.FastCycle);
            Assert.AreEqual(s.Def.scoring.validMove + o.StreakBonus, o.ScoreDelta);
        }

        [Test]
        public void ExistingDefect_DoesNotCreateBug()
        {
            var s = Risky(0, 1);
            Assert.IsNull(Deliver(s, "KF-07").NewBug);
        }

        [Test]
        public void Bugs_StopAtTheLimit_AndResetClearsTheCount()
        {
            var s = Risky(0, 1, 1);
            Assert.IsNotNull(Deliver(s, "KF-03").NewBug);
            Assert.IsNull(Deliver(s, "KF-06").NewBug);
            s.Reset();
            s.Begin();
            Assert.AreEqual("BG-01", Deliver(s, "KF-03").NewBug.Id);
        }

        [Test]
        public void SameSeed_SameLuck()
        {
            GameResult Play()
            {
                var def = Difficulties.Apply(Phase1Content.Create(), Difficulty.Normal);
                def.seed = 11;
                return AutoPlayer.PlayToEnd(new GameState(def));
            }
            var a = Play();
            var b = Play();
            Assert.AreEqual(a.Delays, b.Delays);
            Assert.AreEqual(a.NewBugs, b.NewBugs);
            Assert.AreEqual(a.Score, b.Score);
        }

        [Test]
        public void Json_RecordsDelaysAndBugs()
        {
            var s = Risky(0, 1);
            s.TryMove("KF-01", Todo);
            Deliver(s, "KF-03");
            var json = s.Log.ToJson(s.BuildResult(), "t", "2026-10-30T00:00:00Z");
            StringAssert.Contains("\"new_bugs\":1", json);
            StringAssert.Contains("\"delays\":0", json);
            StringAssert.Contains("\"kind\":\"NewBug\"", json);
        }

        [Test]
        public void EveryDifficulty_ThreeStars_StayPossible()
        {
            foreach (var d in Difficulties.All)
            {
                int three = 0;
                for (int seed = 1; seed <= 400; seed++)
                {
                    var def = Difficulties.Apply(Phase1Content.Create(), d);
                    def.seed = seed;
                    if (AutoPlayer.PlayToEnd(new GameState(def), 5000).Stars == 3) three++;
                }
                Assert.Greater(three, 0, d.ToString());
            }
        }
    }
}
