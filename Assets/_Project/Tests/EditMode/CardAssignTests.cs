using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0074: atribuir pelo próprio cartão, com o menu das pessoas da área.</summary>
    public class CardAssignTests
    {
        const int Dev = 2;

        static GameState Manual(params CardDef[] cards)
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
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        static CardDef Card(string id) => new CardDef(id, "Cartão " + id, "", CardKind.Funcionalidade, 5, 1);

        static void Pull(GameState s, string id, int to)
        {
            for (int c = s.Board.Find(id).ColumnIndex + 1; c <= to; c++) s.TryMove(id, c);
        }

        [Test]
        public void OnlyCardsInAManualWorkColumn_TakeAnAssignee()
        {
            var s = Manual(Card("A"), Card("B"));
            Pull(s, "A", Dev);

            Assert.IsTrue(s.CanStaffCard(s.Board.Find("A")));
            Assert.IsFalse(s.CanStaffCard(s.Board.Find("B")), "Na fila, ninguém trabalha no cartão.");
            s.UseAutomaticStaffing();
            Assert.IsFalse(s.CanStaffCard(s.Board.Find("A")), "No automático, a escala decide.");
        }

        [Test]
        public void Menu_ListsTheArea_WithWhoIsOnTheCardFirst()
        {
            var s = Manual(Card("A"));
            Pull(s, "A", Dev);
            var card = s.Board.Find("A");
            s.Assign("beto", "A");

            var people = s.Team.AssigneesFor(card, s.Board);

            Assert.AreEqual("beto", people[0].Id);
            Assert.IsTrue(people.All(d => d.Def.skill == Skill.Development), "Só quem é da área da coluna.");
            Assert.AreEqual(AssignOption.OnCard, s.Team.OptionFor(people[0], card, s.Board));
            Assert.AreEqual(AssignOption.Replace, s.Team.OptionFor(people[1], card, s.Board), "Uma pessoa por cartão: o outro entra no lugar.");
        }

        [Test]
        public void Toggle_PutsReplacesAndRemoves_OnePersonPerCard()
        {
            var s = Manual(Card("A"), Card("B"));
            Pull(s, "A", Dev);
            Pull(s, "B", Dev);
            var a = s.Board.Find("A");

            Assert.IsTrue(s.ToggleAssignee("ana", "A"));
            Assert.AreEqual(AssignOption.Replace, s.Team.OptionFor(s.Team.Find("beto"), a, s.Board), "Já tem gente: o outro entra no lugar.");
            Assert.IsTrue(s.ToggleAssignee("beto", "A"));
            Assert.AreEqual("A", s.Team.Find("beto").CardId);
            Assert.IsTrue(s.Team.Find("ana").IsFree, "Quem estava fica livre.");
            Assert.AreEqual(1, s.Team.On(a).Count);

            Assert.IsTrue(s.ToggleAssignee("beto", "A"), "Clicar em quem está tira.");
            Assert.IsTrue(s.Team.Find("beto").IsFree);
            Assert.IsTrue(s.ToggleAssignee("caio", "B"));
            Assert.AreEqual(AssignOption.Switch, s.Team.OptionFor(s.Team.Find("caio"), a, s.Board), "Está em outro cartão: clicar traz.");
        }

        [Test]
        public void PersonAway_ShowsButCannotBePicked()
        {
            var s = Manual(Card("A"));
            Pull(s, "A", Dev);
            var ana = s.Team.Find("ana");
            Assert.IsTrue(s.SetRest("ana", true));

            Assert.AreEqual(AssignOption.Away, s.Team.OptionFor(ana, s.Board.Find("A"), s.Board));
            Assert.IsFalse(s.ToggleAssignee("ana", "A"));
        }
    }
}
