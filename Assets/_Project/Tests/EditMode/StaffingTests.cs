using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0068: escala manual por padrão na campanha, atribuição pelo jogador e automação por papel como melhoria.</summary>
    public class StaffingTests
    {
        const int Dev = 2, Test = 3;

        static GameState Manual(System.Action<TeamDef> tweak, params CardDef[] cards)
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.seed = 7;
            def.totalDays = 40;
            def.cards = cards;
            def.risk = new RiskDef(0, 0, 0);
            def.team.absenceChance = 0;
            def.team.vacationChance = 0;
            def.team.automaticStaffing = false;
            tweak?.Invoke(def.team);
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        static GameState Manual(params CardDef[] cards) => Manual(null, cards);

        static CardDef Card(string id, int dev, int test) => new CardDef(id, "Cartão " + id, "", CardKind.Funcionalidade, dev, test);

        static void Pull(GameState s, string id, int to)
        {
            for (int c = s.Board.Find(id).ColumnIndex + 1; c <= to; c++) s.TryMove(id, c);
        }

        [Test]
        public void Campaign_StartsWithManualStaffing()
        {
            var c = Company.New(Difficulty.Normal);
            var team = new TeamState(c.BuildTeamDef());

            Assert.IsFalse(team.IsAuto(StaffRole.Dev));
            Assert.IsFalse(team.IsAuto(StaffRole.Qa));
            Assert.IsFalse(team.CanAutomate(StaffRole.Dev), "Sem a melhoria, não há escala automática.");
        }

        [Test]
        public void CardWithoutAnyone_DoesNotMove()
        {
            var s = Manual(Card("A", 2, 1));
            Pull(s, "A", Dev);

            var report = s.EndDay();

            Assert.AreEqual(2, s.Board.Find("A").Remaining[0]);
            Assert.Contains(s.Board.Find("A"), report.Unstaffed);
            Assert.IsTrue(s.Team.Members.All(d => d.IsFree), "Ninguém foi posto no cartão sozinho.");
        }

        [Test]
        public void AssignedPerson_WorksOnTheCard()
        {
            var s = Manual(Card("A", 1, 1));
            Pull(s, "A", Dev);

            Assert.IsTrue(s.Assign("caio", "A"));
            s.EndDay();

            Assert.AreEqual(0, s.Board.Find("A").Remaining[0]);
            Assert.AreEqual("A", s.Team.Find("caio").LastCardId);
        }

        [Test]
        public void Assign_RespectsTheAreaAndOnePersonPerCard()
        {
            var s = Manual(Card("A", 5, 1));
            Pull(s, "A", Dev);

            Assert.IsFalse(s.Assign("duda", "A"), "QA não trabalha em Desenvolvimento.");
            Assert.IsTrue(s.Assign("ana", "A"));
            Assert.IsFalse(s.Assign("beto", "A"), "Parte 6: uma pessoa por cartão.");
        }

        [Test]
        public void ChosenPerson_StaysAfterTheDay()
        {
            var s = Manual(Card("A", 5, 1));
            Pull(s, "A", Dev);
            s.Assign("beto", "A");

            s.EndDay();

            Assert.AreEqual("A", s.Team.Find("beto").CardId, "Na escala manual, quem o jogador escolheu continua no cartão.");
        }

        [Test]
        public void LeavingAStartedCard_CostsTheContextSwitch()
        {
            var s = Manual(Card("A", 5, 1), Card("B", 5, 1));
            Pull(s, "A", Dev);
            Pull(s, "B", Dev);
            s.Assign("ana", "A");
            s.EndDay();

            Assert.IsTrue(s.Assign("ana", "B"));

            Assert.IsTrue(s.Team.Find("ana").SwitchedContext);
        }

        [Test]
        public void Automatic_NeedsTheUpgrade_AndKeepsTheAssignmentsWhenTurnedOff()
        {
            var locked = Manual(Card("A", 5, 1));
            Assert.IsFalse(locked.SetAutoStaffing(Dev, true), "Sem a melhoria, a escala fica manual.");

            var s = Manual(t => t.tools = new ToolEffects { autoDev = true }, Card("A", 5, 1), Card("B", 5, 1));
            Assert.IsTrue(s.Team.IsAuto(StaffRole.Dev), "Com a melhoria, Dev começa automático.");
            Assert.IsFalse(s.Team.IsAuto(StaffRole.Qa), "QA é outro nível da melhoria.");
            Pull(s, "A", Dev);
            Pull(s, "B", Dev);
            s.EndDay();
            var staffed = s.Team.Members.Where(d => d.CardId != null).Select(d => d.Id + d.CardId).ToList();
            Assert.IsNotEmpty(staffed, "A escala automática pôs gente nos cartões.");

            Assert.IsTrue(s.SetAutoStaffing(Dev, false));
            CollectionAssert.AreEquivalent(staffed, s.Team.Members.Where(d => d.CardId != null).Select(d => d.Id + d.CardId).ToList(),
                "Trocar para manual mantém quem está em cada cartão.");
            Assert.IsFalse(s.Assign("duda", "A"));
        }

        [Test]
        public void QaColumn_IsManualUntilTheSecondLevel()
        {
            var s = Manual(t => t.tools = new ToolEffects { autoDev = true }, Card("A", 1, 1));

            Assert.IsFalse(s.SetAutoStaffing(Test, true));
        }

        [Test]
        public void AutomationLine_HasCardsThenVacation()
        {
            var line = Tools.FindLine("escala");

            Assert.AreEqual(ToolTab.Flow, line.Tab);
            Assert.AreEqual(new[] { Tools.AutoCards, Tools.AutoVacation }, line.Levels.Select(l => l.Id).ToArray());
            Assert.IsTrue(line.Levels[0].Effects.autoDev && line.Levels[0].Effects.autoQa && line.Levels[0].Effects.autoReview);
            Assert.IsTrue(line.Levels[1].Effects.autoVacation);
        }

        [Test]
        public void ManualRelease_IsPreservedAfterAnotherMove_AndOnReplay()
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.cards = new[] { Card("A", 30, 1), Card("B", 30, 1) };
            def.weekly = def.team.weekly = def.weeklyPlanning = def.projectResults = def.revisedContractRules = true;
            def.team.tools.autoDev = true;
            var s = new GameState(def);
            s.Begin();
            Pull(s, "A", Dev);
            Assert.That(s.Team.On(s.Board.Find("A")).Count, Is.EqualTo(1));
            Assert.IsTrue(s.ClearWeeklyAssignee("A"));
            Pull(s, "B", Dev);
            Assert.That(s.Team.On(s.Board.Find("A")).Count, Is.Zero);
            Assert.That(s.Team.On(s.Board.Find("B")).Count, Is.EqualTo(1));
            Assert.IsFalse(s.SetAutoStaffing(Dev, false));

            var reloaded = new GameState(def);
            reloaded.Replay(s.Journal);
            Assert.That(reloaded.Team.On(reloaded.Board.Find("A")).Count, Is.Zero);
            Assert.That(reloaded.Team.On(reloaded.Board.Find("B")).Count, Is.EqualTo(1));
        }

        [Test]
        public void AutoPlayer_PlaysWithAutomaticStaffing()
        {
            var def = Difficulties.Apply(TeamContent.Create(), Difficulty.Facil);
            def.seed = 7;
            def.team.automaticStaffing = false;
            var s = new GameState(def);

            AutoPlayer.PlayToEnd(s);

            Assert.IsTrue(s.Team.IsAuto(StaffRole.Dev) && s.Team.IsAuto(StaffRole.Qa));
            Assert.AreEqual(EndReason.AllDelivered, s.Result.Reason, "A campanha simulada continua jogável.");
        }
    }
}
