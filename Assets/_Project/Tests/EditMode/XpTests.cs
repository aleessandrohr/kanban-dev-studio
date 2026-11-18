using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0065: XP na hora em que a etapa termina, para Dev e QA, com bônus de cartão grande ou crítico.</summary>
    public class XpTests
    {
        const int Dev = 2, Test = 3;

        static GameState Team(params CardDef[] cards)
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.seed = 7;
            def.totalDays = 40;
            def.cards = cards;
            def.risk = new RiskDef(0, 0, 0);
            def.team.absenceChance = 0;
            def.team.vacationChance = 0;
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        static CardDef Card(string id, int dev, int test, int complexity = 1, CardKind kind = CardKind.Funcionalidade) =>
            new CardDef(id, "Cartão " + id, "", kind, dev, test) { complexity = complexity };

        static void Pull(GameState s, string id, int to)
        {
            for (int c = s.Board.Find(id).ColumnIndex + 1; c <= to; c++) s.TryMove(id, c);
        }

        [Test]
        public void FinishedStage_GivesXpRightAway_ToWhoWorkedOnIt()
        {
            var s = Team(Card("A", 1, 1));
            Pull(s, "A", Dev);

            var report = s.EndDay();

            Assert.IsNotEmpty(report.Xp);
            foreach (var g in report.Xp)
            {
                Assert.AreEqual(Hiring.XpPerStage, g.Amount);
                Assert.AreEqual(Hiring.XpPerStage, g.Developer.XpEarned);
                Assert.AreEqual(Skill.Development, g.Developer.Def.skill);
            }
            Assert.AreEqual(report.Xp.Count, report.Xp.Select(g => g.Developer).Distinct().Count(), "Cada pessoa ganha uma vez por etapa.");
        }

        [Test]
        public void QaGainsXp_WhenTheTestsFinish()
        {
            var s = Team(Card("A", 1, 1));
            Pull(s, "A", Dev);
            s.EndDay();
            Pull(s, "A", Test);

            var report = s.EndDay();

            Assert.IsTrue(report.Xp.Count > 0 && report.Xp.All(g => g.Developer.Def.skill == Skill.Testing));
        }

        [Test]
        public void BigOrCriticalCard_GivesBonusXp()
        {
            var s = Team(Card("A", 1, 1));
            var dev = s.Team.Members[0];

            Assert.AreEqual(Hiring.XpPerStage, s.Team.XpForStage(dev, new Card(Card("N", 1, 1), 2)));
            Assert.AreEqual(Hiring.XpPerStage + Hiring.XpBigCardBonus, s.Team.XpForStage(dev, new Card(Card("G", 1, 1, complexity: 3), 2)));
            Assert.AreEqual(Hiring.XpPerStage + Hiring.XpBigCardBonus, s.Team.XpForStage(dev, new Card(Card("C", 1, 1, kind: CardKind.Critico), 2)));
        }

        [Test]
        public void UnfinishedStage_GivesNoXp()
        {
            var s = Team(Card("A", 5, 1));
            Pull(s, "A", Dev);

            var report = s.EndDay();

            Assert.IsEmpty(report.Xp);
            Assert.IsTrue(s.Team.Members.All(d => d.XpEarned == 0));
        }

        [Test]
        public void ReadyToPromote_CountsTheCareerPlusThisProject()
        {
            var s = Team(Card("A", 1, 1));
            foreach (var d in s.Team.Members) d.Def.xp = Hiring.XpToPromote(d.Def.seniority) - Hiring.XpPerStage;
            Pull(s, "A", Dev);

            var report = s.EndDay();

            Assert.IsNotEmpty(report.ReadyToPromote);
            Assert.IsTrue(report.ReadyToPromote.All(GameState.IsReadyToPromote));
            Assert.IsTrue(report.ReadyToPromote.All(d => report.Xp.Any(g => g.Developer == d)), "Só quem ganhou XP hoje entra no aviso.");
        }

        [Test]
        public void Result_CarriesTheXpEarned_ForTheCompany()
        {
            var s = Team(Card("A", 1, 1));
            Pull(s, "A", Dev);
            var report = s.EndDay();
            var dev = report.Xp[0].Developer;
            Pull(s, "A", Test);
            s.EndDay();
            Pull(s, "A", Test + 1);

            Assert.AreEqual(dev.XpEarned, s.Result.XpByDeveloper[dev.Id]);
        }
    }
}
