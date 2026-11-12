using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>Ritmo sustentável (ADR-0033 a ADR-0036): stamina, hora extra, descanso, moral, salário e daily.</summary>
    public class WellbeingTests
    {
        const int Dev = 2, Test = 3;

        static GameState Team(params CardDef[] cards)
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.seed = 7;
            def.totalDays = 40;
            def.cards = cards;
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        static CardDef Card(string id, int dev, int test) => new CardDef(id, "Cartão " + id, "", CardKind.Funcionalidade, dev, test);

        static void Pull(GameState s, string id, int to)
        {
            for (int c = s.Board.Find(id).ColumnIndex + 1; c <= to; c++) s.TryMove(id, c);
        }

        static Developer Ana(GameState s) => s.Team.Find("ana");

        static GameState WithAnaOnBigCard()
        {
            var s = Team(Card("A", 30, 1));
            Pull(s, "A", Dev);
            Assume.That(Ana(s).CardId, Is.EqualTo("A"));
            return s;
        }

        [Test]
        public void DailyCost_IsTheSumOfSalaries()
        {
            var s = Team(Card("A", 1, 1));

            Assert.AreEqual(500, s.DailyCost, "2 JR (80) + 2 PL (100) + 1 SR (140).");
            Assert.AreEqual(500, s.EndDay().Cost);
        }

        [Test]
        public void ClassicMode_KeepsTheFixedDailyCost_AndIgnoresTheDaily()
        {
            var s = new GameState(Phase1Content.Create());
            s.Begin();

            Assert.AreEqual(s.Def.dailyCost, s.DailyCost);
            Assert.IsFalse(s.SetOvertime("ana", true));
            Assert.IsNull(s.BuildDaily());
        }

        [Test]
        public void WorkingADay_CostsStamina_BeingFreeRecovers()
        {
            var s = WithAnaOnBigCard();

            s.EndDay();

            Assert.AreEqual(95, Ana(s).Stamina);
            Assert.AreEqual(100, s.Team.Find("duda").Stamina, "Livre recupera, sem passar de 100.");
        }

        [Test]
        public void Overtime_YieldsMore_CostsMore_AndTiresMore()
        {
            var s = WithAnaOnBigCard();
            var card = s.Board.Find("A");

            Assert.IsTrue(s.SetOvertime("ana", true));
            Assert.AreEqual(15, s.Team.GetOutput(Ana(s), card, s.Board, false), "Pleno rende 150%.");
            Assert.AreEqual(550, s.DailyCost, "Hora extra paga 50% a mais do salário.");

            var report = s.EndDay();

            Assert.AreEqual(550, report.Cost);
            Assert.AreEqual(80, Ana(s).Stamina);
            Assert.AreEqual(60, s.Team.Morale, "Dia organizado (+2) menos a hora extra (−2).");
            Assert.IsFalse(Ana(s).Overtime, "A escolha vale só para o dia.");
        }

        [Test]
        public void Rest_StopsTheCard_AndRecoversStamina()
        {
            var s = WithAnaOnBigCard();
            s.EndDay();
            s.EndDay();
            int remaining = s.Board.Find("A").Remaining[0];

            s.SetRest("ana", true);
            var report = s.EndDay();

            Assert.AreEqual(remaining, s.Board.Find("A").Remaining[0], "Ninguém trabalhou no cartão.");
            Assert.Contains(s.Board.Find("A"), report.Unstaffed);
            Assert.AreEqual(100, Ana(s).Stamina, "90 + 25, limitado a 100.");
        }

        [Test]
        public void RestAndOvertime_AreExclusive()
        {
            var s = WithAnaOnBigCard();

            s.SetOvertime("ana", true);
            s.SetRest("ana", true);

            Assert.IsTrue(Ana(s).Resting);
            Assert.IsFalse(Ana(s).Overtime);
        }

        [Test]
        public void Tired_YieldsLess()
        {
            var s = WithAnaOnBigCard();
            for (int i = 0; i < 11; i++) s.EndDay();

            Assert.AreEqual(45, Ana(s).Stamina);
            Assert.IsTrue(Ana(s).IsTired);
            Assert.AreEqual(8, s.Team.GetOutput(Ana(s), s.Board.Find("A"), s.Board, false), "Cansado rende 80%.");
        }

        [Test]
        public void Morale_StartsAt60_FallsWithErrors_RisesWithOrganizedDays()
        {
            var s = WithAnaOnBigCard();
            Assert.AreEqual(60, s.Team.Morale);

            s.EndDay();
            Assert.AreEqual(62, s.Team.Morale, "Dia organizado: +2.");

            s.TryMove("A", Test);
            Assert.AreEqual(60, s.Team.Morale, "Erro de movimento: −2.");
        }

        [Test]
        public void CardWaitingThreeDays_CostsMorale()
        {
            var s = Team(Card("A", 1, 1));
            Pull(s, "A", Dev);
            s.EndDay();
            int morale = s.Team.Morale;

            s.EndDay();
            s.EndDay();
            Assert.AreEqual(morale, s.Team.Morale, "Até 2 dias parado, a moral não cai.");
            s.EndDay();
            Assert.AreEqual(morale - 1, s.Team.Morale, "No 3º dia parado: −1.");
        }

        [Test]
        public void Daily_GoesFromRightToLeft_ReadyFirst()
        {
            var s = Team(Card("A", 1, 2), Card("B", 3, 1), Card("C", 1, 1));
            Pull(s, "A", Dev);
            s.EndDay();
            Pull(s, "A", Test);
            Pull(s, "C", Dev); // ANA (pleno) termina C em 1 dia
            Pull(s, "B", Dev);
            s.EndDay();

            var daily = s.BuildDaily();

            Assert.AreEqual(Test, daily.Items[0].Column.Index, "Começa pela coluna mais perto de Pronto.");
            var devItems = daily.Items.FindAll(i => i.Column.Index == Dev);
            Assert.AreEqual(DailyItemKind.ReadyToPull, devItems[0].Kind, "Na coluna, o pronto para puxar vem primeiro.");
            Assert.AreEqual("C", devItems[0].Card.Id);
        }

        [Test]
        public void Daily_FlagsFreeAndTiredPeople()
        {
            var s = WithAnaOnBigCard();
            for (int i = 0; i < 11; i++) s.EndDay();

            var daily = s.BuildDaily();
            var ana = daily.People.Find(p => p.Developer.Id == "ana");
            var duda = daily.People.Find(p => p.Developer.Id == "duda");

            StringAssert.StartsWith("CANSADO", ana.Alert);
            Assert.IsTrue(ana.IsWarning);
            Assert.AreEqual("LIVRE", duda.Alert);
            Assert.AreEqual(s.DailyCost, daily.Cost);
        }
    }
}
