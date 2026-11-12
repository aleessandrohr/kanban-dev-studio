using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    public class TeamTests
    {
        const int Backlog = 0, Todo = 1, Dev = 2, Test = 3, Done = 4;

        /// <summary>Fase com equipe, sem eventos nem riscos, só com os cartões pedidos.</summary>
        static GameState Team(params CardDef[] cards)
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.seed = 7;
            if (cards.Length > 0) def.cards = cards;
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        static CardDef Card(string id, int dev, int test, int complexity = 1) =>
            new CardDef(id, "Cartão " + id, "", CardKind.Funcionalidade, dev, test) { complexity = complexity };

        static void Pull(GameState s, string id, int to)
        {
            for (int c = s.Board.Find(id).ColumnIndex + 1; c <= to; c++) s.TryMove(id, c);
        }

        [Test]
        public void ClassicPhase_HasNoTeam()
        {
            Assert.IsFalse(new GameState(Phase1Content.Create()).HasTeam);
            Assert.IsTrue(new GameState(TeamContent.Create()).HasTeam);
        }

        [Test]
        public void PullingIntoWork_AssignsAFreePersonOfThatArea()
        {
            var s = Team(Card("A", 2, 1));

            Pull(s, "A", Dev);

            var devs = s.Team.On(s.Board.Find("A"));
            Assert.AreEqual(1, devs.Count);
            Assert.AreEqual(Skill.Development, devs[0].Def.skill);
        }

        [Test]
        public void CardWithoutPeople_DoesNotMove_AndSpoilsTheDay()
        {
            var s = Team(Card("A", 1, 1), Card("B", 1, 1), Card("C", 1, 1), Card("D", 1, 1));
            foreach (var d in s.Team.Members.Where(m => m.Def.skill == Skill.Development)) d.Def.skill = Skill.Testing;
            Pull(s, "A", Dev);

            var report = s.EndDay();

            Assert.AreEqual(1, s.Board.Find("A").Remaining[0], "Ninguém trabalhou no cartão.");
            Assert.Contains(s.Board.Find("A"), report.Unstaffed);
            Assert.IsFalse(report.Organized, "Cartão começado sem gente não é dia organizado.");
        }

        [Test]
        public void Output_FollowsSeniority()
        {
            var s = Team(Card("A", 3, 1));
            var board = s.Board;
            Pull(s, "A", Dev);
            var card = board.Find("A");

            int junior = s.Team.GetOutput(s.Team.Find("beto"), card, board, false);
            int pleno = s.Team.GetOutput(s.Team.Find("ana"), card, board, false);
            int senior = s.Team.GetOutput(s.Team.Find("caio"), card, board, false);

            Assert.AreEqual(7, junior);
            Assert.AreEqual(10, pleno);
            Assert.AreEqual(13, senior);
        }

        [Test]
        public void OutsideTheSkill_YieldsSixtyPercent()
        {
            var s = Team(Card("A", 3, 1));
            Pull(s, "A", Dev);

            int tester = s.Team.GetOutput(s.Team.Find("duda"), s.Board.Find("A"), s.Board, false);

            Assert.AreEqual(6, tester, "Pleno de Testes em Desenvolvimento: 10 × 60%.");
        }

        [Test]
        public void AboveMaxComplexity_YieldsHalf_AndDoublesTheBugRisk()
        {
            var s = Team(Card("A", 3, 1, complexity: 3));
            Pull(s, "A", Dev);
            var card = s.Board.Find("A");
            var junior = s.Team.Find("beto");

            Assert.AreEqual(3, s.Team.GetOutput(junior, card, s.Board, false), "7 × 50%, arredondado para baixo.");
            Assert.AreEqual(3.0, s.Team.GetBugModifier(new System.Collections.Generic.List<Developer> { junior }, card), 1e-9, "1,5 × 2.");
        }

        [Test]
        public void JuniorPairedWithSenior_HasNoExtraBugRisk()
        {
            var s = Team(Card("A", 2, 1));
            var team = s.Team;
            var devs = new System.Collections.Generic.List<Developer> { team.Find("beto"), team.Find("caio") };

            Assert.AreEqual(1.0, team.GetBugModifier(devs, s.Board.Find("A")), 1e-9);
        }

        [Test]
        public void SecondPersonOnACard_YieldsHalf()
        {
            var s = Team(Card("A", 3, 1));
            Pull(s, "A", Dev);

            Assert.AreEqual(5, s.Team.GetOutput(s.Team.Find("ana"), s.Board.Find("A"), s.Board, true));
        }

        [Test]
        public void ThirdPerson_CannotJoinTheCard()
        {
            var s = Team(Card("A", 3, 1));
            Pull(s, "A", Dev);
            var card = s.Board.Find("A");
            var others = s.Team.Members.Where(m => s.Team.On(card).All(d => d != m)).ToList();

            Assert.AreEqual(AssignResult.Assigned, s.Assign(others[0].Id, "A"));
            Assert.AreEqual(AssignResult.CardFull, s.Assign(others[1].Id, "A"));
        }

        [Test]
        public void PeopleOnlyGoToCardsInWork()
        {
            var s = Team(Card("A", 1, 1));

            Assert.AreEqual(AssignResult.CardNotInWork, s.Assign("ana", "A"));
        }

        [Test]
        public void SwitchingMidStage_CostsHalfADay_Once()
        {
            var s = Team(Card("A", 3, 1), Card("B", 3, 1));
            Pull(s, "A", Dev);
            Pull(s, "B", Dev);
            var onA = s.Team.On(s.Board.Find("A"))[0];

            Assert.AreEqual(AssignResult.Assigned, s.Assign(onA.Id, "B"));
            Assert.IsTrue(onA.SwitchedContext);
            int full = s.Team.LevelOf(onA).output;
            Assert.AreEqual(full / 2, s.Team.GetOutput(onA, s.Board.Find("B"), s.Board, false));

            s.EndDay();

            Assert.IsFalse(onA.SwitchedContext, "A troca custa só o dia seguinte.");
        }

        [Test]
        public void MovingOutOfTheStage_FreesThePeople_AndTestersPickItUp()
        {
            var s = Team(Card("A", 1, 1));
            Pull(s, "A", Dev);
            var developer = s.Team.On(s.Board.Find("A"))[0];
            s.EndDay();

            Pull(s, "A", Test);

            Assert.IsTrue(developer.IsFree);
            Assert.AreEqual(Skill.Testing, s.Team.On(s.Board.Find("A"))[0].Def.skill);
        }

        [Test]
        public void Points_AccumulateAcrossDays()
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.cards = new[] { Card("A", 1, 1) };
            def.team.members = def.team.members.Where(m => m.id == "beto" || m.id == "duda").ToArray();
            var s = new GameState(def);
            s.Begin();
            Pull(s, "A", Dev);
            var card = s.Board.Find("A");

            s.EndDay();

            Assert.AreEqual(1, card.Remaining[0], "Júnior sozinho faz 7 de 10 pontos no primeiro dia.");
            Assert.AreEqual(7, card.Points[0]);

            s.EndDay();

            Assert.AreEqual(0, card.Remaining[0]);
        }

        [Test]
        public void AutoPlayer_DeliversTheTeamPhase_OnNormal()
        {
            var def = Difficulties.Apply(TeamContent.Create(), Difficulty.Normal);
            def.seed = 7;

            var result = AutoPlayer.PlayToEnd(new GameState(def));

            Assert.AreEqual(EndReason.AllDelivered, result.Reason);
        }
    }
}
