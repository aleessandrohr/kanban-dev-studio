using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>
    /// Beta.72: cada pessoa segura um cartão só, em todo nível; o WIP é o número de pessoas da área; trazer alguém de outro
    /// cartão o libera; e quem termina o próprio cartão ajuda o colega com o resto da semana (swarming).
    /// </summary>
    public class OneCardPerPersonTests
    {
        static GameState Board(Company company, params CardDef[] cards)
        {
            var def = OfficeContent.ProjectFor(company.Offers[0], company.Cash, Difficulty.Normal, company.BuildTeamDef());
            def.cards = cards;
            def.events = new EventDef[0];
            def.risk = new RiskDef(0, 0, 0);
            def.setbackChance = 0;
            def.clientReviewChance = 0;
            def.team.absenceChance = def.team.vacationChance = 0;
            var state = new GameState(def);
            state.Begin();
            foreach (var c in cards)
            {
                Assert.IsTrue(state.TryMove(c.id, 1).Check.Ok, c.id);
                state.TryMove(c.id, 2);
            }
            return state;
        }

        [Test]
        public void EveryLevel_HoldsOneCard_AndWipIsTheNumberOfPeople()
        {
            var company = Company.New(Difficulty.Normal);
            company.Data.team[0].seniority = Seniority.TechLead;
            company.Data.team[1].seniority = Seniority.Senior;
            var state = Board(company,
                new CardDef("A", "A", "", CardKind.Funcionalidade, 6, 1),
                new CardDef("B", "B", "", CardKind.Funcionalidade, 6, 1));

            foreach (var d in state.Team.Members) Assert.AreEqual(1, state.Team.AssignmentLimit(d), d.Def.seniority.ToString());
            var dev = state.Board.Columns[2];
            Assert.AreEqual(2, dev.WipLimit, "Duas pessoas de Desenvolvimento, WIP 2, mesmo com Tech Lead e sênior.");
        }

        [Test]
        public void Switching_MovesThePerson_AndFreesTheOldCard()
        {
            var company = Company.New(Difficulty.Normal);
            var state = Board(company,
                new CardDef("A", "A", "", CardKind.Funcionalidade, 6, 1),
                new CardDef("B", "B", "", CardKind.Funcionalidade, 6, 1));
            var ana = state.Team.Members[0];
            var a = state.Board.Find("A");
            var b = state.Board.Find("B");

            Assert.IsTrue(state.SetWeeklyAssignee("A", ana.Id));
            Assert.AreEqual(AssignOption.Switch, state.WeeklyStaffOption(b, ana), "Quem já tem cartão pode ser trazido.");
            Assert.IsTrue(state.SetWeeklyAssignee("B", ana.Id));
            Assert.IsTrue(ana.HasCard("B"));
            Assert.IsEmpty(state.Team.On(a), "O cartão antigo ficou livre para outra pessoa.");

            Assert.IsTrue(state.ClearWeeklyAssignee("B"));
            Assert.IsEmpty(state.Team.On(b), "Tirar a pessoa deixa o cartão sem responsável.");
            Assert.IsTrue(ana.IsFree);
        }

        [Test]
        public void WhoFinishesEarly_HelpsAColleague_WithTheRestOfTheWeek()
        {
            int Remaining(bool help)
            {
                var company = Company.New(Difficulty.Normal);
                var state = Board(company,
                    new CardDef("A", "Pequena", "", CardKind.Funcionalidade, 1, 1),
                    new CardDef("B", "Grande", "", CardKind.Funcionalidade, 12, 1));
                var ana = state.Team.Members[0];
                var beto = state.Team.Members[1];
                Assert.IsTrue(state.SetWeeklyAssignee("B", beto.Id));
                if (help) Assert.IsTrue(state.SetWeeklyAssignee("A", ana.Id));
                var report = state.EndDay();
                if (help)
                {
                    Assert.IsNotNull(report);
                    Assert.IsTrue(report.Helps.Exists(h => h.Helper == ana && h.Card.Id == "B"), "Ana terminou a pequena e ajudou no B.");
                    Assert.AreEqual(0, state.WorkPointsRemaining(state.Board.Find("A"), 0), "O próprio cartão vem antes da ajuda.");
                }
                return state.WorkPointsRemaining(state.Board.Find("B"), 0);
            }

            Assert.Less(Remaining(true), Remaining(false), "A ajuda adianta o cartão do colega.");
        }
    }
}
