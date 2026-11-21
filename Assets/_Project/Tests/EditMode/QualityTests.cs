using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>
    /// Qualidade na fonte (ADR-0064): o QA reprova o cartão com defeito, ele volta para Desenvolvimento com retrabalho
    /// (ou para o topo da fila, com o WIP cheio) e, mesmo aprovado, o defeito que o QA não achou ainda pode virar bug.
    /// </summary>
    public class QualityTests
    {
        const int Todo = 1, Dev = 2, Test = 3, Done = 4;

        static GameState Team(double bugChance, params CardDef[] cards)
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.seed = 7;
            def.totalDays = 40;
            def.cards = cards;
            def.risk = new RiskDef(0, bugChance, 5);
            def.team.absenceChance = 0;
            def.team.vacationChance = 0;
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        static CardDef Card(string id, int dev, int test) => new CardDef(id, "Cartão " + id, "", CardKind.Funcionalidade, dev, test);

        static void Pull(GameState s, string id, int to)
        {
            for (int c = s.Board.Find(id).ColumnIndex + 1; c <= to; c++) s.TryMove(id, c);
        }

        static Developer Qa(Seniority level) => new Developer(new DeveloperDef("qa", "QA", level, Skill.Testing, 0));

        /// <summary>Desenvolve o cartão e encerra o dia dos testes: devolve o relatório desse dia.</summary>
        static DayReport TestOnce(GameState s, string id)
        {
            Pull(s, id, Dev);
            s.EndDay();
            Pull(s, id, Test);
            return s.EndDay();
        }

        [Test]
        public void QaRejection_SendsTheCardBackToDevelopment_WithRework()
        {
            var s = Team(50, Card("A", 3, 2));
            Pull(s, "A", Dev);
            for (int day = 0; day < 3; day++) s.EndDay();
            Pull(s, "A", Test);

            DayReport report = null;
            for (int day = 0; day < 3 && s.Board.Find("A").Rejections == 0; day++) report = s.EndDay();

            var a = s.Board.Find("A");
            Assert.AreEqual(1, a.Rejections);
            Assert.Contains(a, report.Rejected);
            Assert.Contains(a, report.Returned);
            Assert.AreEqual(Dev, a.ColumnIndex, "Com vaga no WIP, volta direto para Desenvolvimento.");
            Assert.AreEqual(1, a.Remaining[0], "Retrabalho de 30% de 3 dias, arredondado para cima.");
            Assert.AreEqual(1, a.Remaining[1], "Testa de novo: 30% de 2 dias, no mínimo 1.");
            Assert.IsTrue(s.Team.Members.Where(d => d.Def.skill == Skill.Testing).All(d => d.CardId != "A"), "Quem testava fica livre.");
            Assert.IsTrue(report.Setbacks.Any(x => x.Title == "REPROVADO NO QA"), "Aparece nos avisos do dia.");
        }

        [Test]
        public void WeeklyQaRejection_ReturnsToTodoAndRestartsBothStages()
        {
            var def = Team(50, Card("A", 3, 2)).Def;
            def.weekly = def.progressiveContracts = def.team.weekly = true;
            def.startBudget = 100000;
            var state = new GameState(def);
            state.Begin();
            state.UseAutomaticStaffing();
            Pull(state, "A", Dev);
            state.EndDay();
            Pull(state, "A", Test);
            state.EndDay();

            var card = state.Board.Find("A");
            Assert.AreEqual(Todo, card.ColumnIndex);
            CollectionAssert.AreEqual(new[] { 3, 2 }, card.Remaining);
            Assert.IsEmpty(state.Team.On(card));
            Assert.AreEqual(0, state.Log.Errors);
        }

        [Test]
        public void QaRejection_WithDevelopmentFull_GoesToTheTopOfTheQueue()
        {
            var s = Team(50, Card("A", 1, 1), Card("B", 20, 1), Card("C", 20, 1), Card("D", 20, 1), Card("E", 1, 1));
            Pull(s, "A", Dev);
            s.EndDay();
            Pull(s, "A", Test);
            foreach (var id in new[] { "B", "C", "D" }) Pull(s, id, Dev);
            Pull(s, "E", Todo);
            Assert.IsTrue(s.Board.Columns[Dev].IsFull, "Os 3 devs ocupam o WIP de Desenvolvimento.");

            for (int day = 0; day < 3 && s.Board.Find("A").Rejections == 0; day++) s.EndDay();

            var a = s.Board.Find("A");
            Assert.AreEqual(Todo, a.ColumnIndex, "Sem vaga, espera na fila e não prende a vaga de Testes.");
            Assert.AreSame(a, s.Board.Columns[Todo].Cards[0], "No topo da fila, antes de quem ainda não começou.");
            Assert.AreEqual(0, s.Board.Columns[Test].Count);
        }

        [Test]
        public void RejectChance_GrowsWithTheQaSeniority_AndStopsAtTheLimit()
        {
            var s = Team(0.2, Card("A", 1, 1));
            var a = s.Board.Find("A");

            double junior = s.RejectChance(a, new[] { Qa(Seniority.Junior) }.ToList());
            double senior = s.RejectChance(a, new[] { Qa(Seniority.Senior) }.ToList());
            Assert.AreEqual(0.2 * GameState.QaCatchJunior / 100.0, junior, 1e-9);
            Assert.Greater(senior, junior, "QA sênior acha mais defeitos.");

            a.Rejections = GameState.MaxRejections;
            Assert.AreEqual(0, s.RejectChance(a, new[] { Qa(Seniority.Senior) }.ToList()), "Depois do limite, o quadro fecha.");
        }

        [Test]
        public void BugFix_IsNeverRejected()
        {
            var s = Team(50, new CardDef("BG", "Bug", "", CardKind.Defeito, 1, 1));

            Assert.AreEqual(0, s.RejectChance(s.Board.Find("BG"), new[] { Qa(Seniority.Senior) }.ToList()));
        }

        [Test]
        public void ApprovedCard_RemembersWhatTheQaCatches()
        {
            var s = Team(0, Card("A", 1, 1));

            var report = TestOnce(s, "A");

            var a = s.Board.Find("A");
            Assert.Contains(a, report.Finished);
            Assert.AreEqual(GameState.QaCatchJunior, a.QaCatchPercent, "Uma pessoa por cartão: Eli (júnior) testou; a plena fica para o difícil.");
        }

        [Test]
        public void ApprovedCard_CanStillShipABug()
        {
            var s = Team(50, Card("A", 1, 1));
            s.Board.Find("A").Rejections = GameState.MaxRejections;

            TestOnce(s, "A");
            var outcome = s.TryMove("A", Done);

            Assert.IsNotNull(outcome.NewBug, "O QA não acha tudo: o defeito que escapou vira bug depois da entrega.");
        }
    }
}
