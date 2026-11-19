using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>
    /// Ritmo sustentável (ADR-0033 a ADR-0036, ADR-0063): stamina, moral de cada pessoa, rendimento pelos dois,
    /// hora extra automática depois do atraso, folga, faltas, férias e salário.
    /// </summary>
    public class WellbeingTests
    {
        const int Dev = 2, Test = 3, Done = 4;

        static GameState Team(params CardDef[] cards) => Team(null, cards);

        static GameState Team(System.Action<PhaseDefinition> tweak, params CardDef[] cards)
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.seed = 7;
            def.totalDays = 40;
            def.cards = cards;
            def.team.absenceChance = 0;
            def.team.vacationChance = 0;
            tweak?.Invoke(def);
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

        static Developer Ana(GameState s) => s.Team.Find("ana");

        /// <summary>Complexidade 3: a escala dá o cartão à pleno (Ana), a menos sênior que dá conta (ADR-0062).</summary>
        static GameState WithAnaOnBigCard(System.Action<PhaseDefinition> tweak = null)
        {
            var s = Team(tweak, Card("A", 30, 1, complexity: 3));
            Pull(s, "A", Dev);
            return s;
        }

        static void NoDelays(PhaseDefinition def) => def.risk = new RiskDef(0, 0, 0);

        [Test]
        public void DailyCost_IsTheSumOfSalaries()
        {
            var s = Team(Card("A", 1, 1));

            Assert.AreEqual(500, s.DailyCost, "2 JR (80) + 2 PL (100) + 1 SR (140).");
            Assert.AreEqual(500, s.EndDay().Cost);
        }

        [Test]
        public void ClassicMode_KeepsTheFixedDailyCost_AndHasNoPeople()
        {
            var s = new GameState(Phase1Content.Create());
            s.Begin();

            Assert.AreEqual(s.Def.dailyCost, s.DailyCost);
            Assert.IsFalse(s.SetRest("ana", true));
        }

        [Test]
        public void WorkingADay_CostsStamina_BeingFreeRecovers()
        {
            var s = WithAnaOnBigCard(NoDelays);

            s.EndDay();

            Assert.AreEqual("A", Ana(s).CardId);
            Assert.AreEqual(95, Ana(s).Stamina);
            Assert.AreEqual(100, s.Team.Find("duda").Stamina, "Livre recupera, sem passar de 100.");
        }

        [Test]
        public void Performance_ComesFromStaminaAndMorale()
        {
            var s = WithAnaOnBigCard(NoDelays);
            var team = s.Team;
            Assert.AreEqual(90, team.PerformancePercentOf(Ana(s)), "Stamina 100 e moral 80: rende a média, 90%.");
            Assert.AreEqual(14, team.GetOutput(Ana(s), s.Board.Find("A"), s.Board, false), "Pleno: 16 pontos × 90%.");

            for (int i = 0; i < 11; i++) s.EndDay();

            Assert.AreEqual(45, Ana(s).Stamina);
            Assert.AreEqual((Ana(s).Stamina + Ana(s).Morale) / 2, team.PerformancePercentOf(Ana(s)));
            Assert.AreEqual(team.Members.Sum(d => team.PerformancePercentOf(d)) / 5.0, team.PerformancePercent, 0.5, "O rendimento da equipe é a média.");
        }

        [Test]
        public void Delay_PutsThePeopleOfTheCardInOvertimeTheNextDay()
        {
            var s = Team(def => def.risk = new RiskDef(1.0, 0, 0), Card("A", 1, 1, complexity: 3));
            Pull(s, "A", Dev);
            int moraleOfDuda = s.Team.Find("duda").Morale;

            var report = s.EndDay();

            Assert.Contains(s.Board.Find("A"), report.Delayed);
            Assert.Contains(Ana(s), report.Overtime);
            Assert.IsTrue(Ana(s).Overtime, "Quem atrasou entra em hora extra no dia seguinte (ADR-0063).");
            Assert.Less(Ana(s).Morale, s.Team.Find("duda").Morale, "O atraso pesa na moral de quem estava no cartão.");
            Assert.AreEqual(moraleOfDuda + MoraleDeltas.OrganizedDay, s.Team.Find("duda").Morale);
            Assert.AreEqual(150, s.Team.SalaryOf(Ana(s)), "Hora extra paga 50% a mais.");
            int normal = 16 * s.Team.PerformancePercentOf(Ana(s)) / 100;
            Assert.AreEqual(normal * 150 / 100, s.Team.GetOutput(Ana(s), s.Board.Find("A"), s.Board, false), "Hora extra rende 150%.");

            s.EndDay();

            Assert.AreEqual(0, s.Board.Find("A").Remaining[0], "Em hora extra o cartão não atrasa de novo: termina.");
            Assert.AreEqual(75, Ana(s).Stamina, "95 do primeiro dia, −20 do dia de hora extra.");
            Assert.IsFalse(Ana(s).Overtime, "A hora extra vale um dia.");
        }

        [Test]
        public void Overtime_CannotBeChosen()
        {
            var methods = typeof(GameState).GetMethods().Select(m => m.Name);

            Assert.IsFalse(methods.Contains("SetOvertime"), "Hora extra acontece sozinha, depois de um atraso (ADR-0063).");
            Assert.IsFalse(methods.Contains("SetAi"), "A IA é plano da empresa, não escolha por pessoa.");
        }

        [Test]
        public void Rest_RecoversStaminaAndMorale_AndSomeoneElseTakesTheCard()
        {
            var s = WithAnaOnBigCard(NoDelays);
            s.EndDay();
            s.EndDay();
            int morale = Ana(s).Morale;

            Assert.IsTrue(s.SetRest("ana", true));
            var report = s.EndDay();

            Assert.IsEmpty(report.Unstaffed);
            Assert.AreNotEqual("A", Ana(s).LastCardId, "Quem folga sai do cartão; outra pessoa da área assume.");
            Assert.IsNotEmpty(s.Team.On(s.Board.Find("A")));
            Assert.AreEqual(100, Ana(s).Stamina, "90 + 25, limitado a 100.");
            Assert.AreEqual(morale + MoraleDeltas.Rest + MoraleDeltas.OrganizedDay, Ana(s).Morale, "A folga também anima.");
            Assert.IsFalse(Ana(s).Resting, "A folga vale um dia.");
        }

        [Test]
        public void EveryoneOfTheAreaResting_LeavesTheCardUnstaffed()
        {
            var s = WithAnaOnBigCard(NoDelays);
            foreach (var d in s.Team.Members) s.SetRest(d.Id, true);

            var report = s.EndDay();

            Assert.Contains(s.Board.Find("A"), report.Unstaffed);
        }

        [Test]
        public void LongWork_CrossesIntoExhaustion()
        {
            var s = WithAnaOnBigCard(NoDelays);
            DayReport crossed = null;
            for (int i = 0; i < 20 && crossed == null; i++)
            {
                var r = s.EndDay();
                if (r.Exhausted.Contains(Ana(s))) crossed = r;
            }

            Assert.IsNotNull(crossed, "Trabalhando todo dia, Ana chega à exaustão.");
            Assert.IsTrue(Ana(s).IsExhausted);
        }

        [Test]
        public void Morale_IsPerPerson_AndTheTeamShowsTheAverage()
        {
            var s = Team(NoDelays, Card("A", 1, 1));
            const int start = 80;
            Assert.AreEqual(start, s.Team.Morale, "A moral começa em 80.");
            Pull(s, "A", Dev);

            s.EndDay();

            var beto = s.Team.Find("beto");
            Assert.AreEqual("A", beto.LastCardId);
            Assert.AreEqual(start + MoraleDeltas.OrganizedDay + MoraleDeltas.StageDone, beto.Morale, "Terminar a etapa anima quem fez.");
            Assert.AreEqual(start + MoraleDeltas.OrganizedDay, Ana(s).Morale, "Quem não estava no cartão só ganha o dia organizado.");

            s.TryMove("A", Done);
            Assert.AreEqual(start + MoraleDeltas.OrganizedDay + MoraleDeltas.MoveError, Ana(s).Morale, "Erro de movimento pesa em todos.");
        }

        [Test]
        public void BugOnDelivery_LowersTheMoraleOfWhoWorkedOnTheCard()
        {
            // O QA acha parte dos defeitos (ADR-0064): procura a primeira semente em que o bug escapa na entrega.
            GameState s = null;
            MoveOutcome outcome = null;
            int ana = 0, beto = 0;
            for (int seed = 1; seed <= 30 && (outcome == null || outcome.NewBug == null); seed++)
            {
                s = Team(def => { def.risk = new RiskDef(0, 1.0, 5); def.seed = seed; }, Card("A", 1, 1));
                s.Board.Find("A").Rejections = GameState.MaxRejections;
                Pull(s, "A", Dev);
                s.EndDay();
                Pull(s, "A", Test);
                s.EndDay();
                ana = Ana(s).Morale;
                beto = s.Team.Find("beto").Morale;
                outcome = s.TryMove("A", Done);
            }

            Assert.IsNotNull(outcome.NewBug);
            Assert.Contains("beto", s.Board.Find("A").WorkedBy);
            Assert.IsFalse(s.Board.Find("A").WorkedBy.Contains("ana"));
            // A entrega rápida anima todo mundo; o bug tira só de quem trabalhou no cartão.
            Assert.AreEqual(Ana(s).Morale - ana + MoraleDeltas.NewBug, s.Team.Find("beto").Morale - beto);
        }

        [Test]
        public void Vacation_IsAnnounced_ThenTakesThreeDays_AndOnlyOnePersonAtATime()
        {
            var s = Team(def => { NoDelays(def); def.team.vacationChance = 1; }, Card("A", 30, 1));

            var booked = s.EndDay();
            Assert.AreEqual(1, booked.VacationBooked.Count);
            var dev = booked.VacationBooked[0];
            Assert.AreEqual(s.Day + 2, s.VacationStartDay(dev), "Avisa com 2 dias de folga para planejar.");
            Assert.IsTrue(dev.WorksToday);

            s.EndDay();
            var started = s.EndDay();
            Assert.Contains(dev, started.VacationStarts);
            Assert.IsTrue(dev.OnVacation);
            Assert.IsFalse(dev.WorksToday);
            Assert.IsFalse(s.SetRest(dev.Id, true), "Quem está de férias não recebe folga.");
            Assert.AreEqual(1, s.Team.Members.Count(d => d.OnVacation || d.VacationStartsIn > 0), "Uma pessoa por vez.");

            s.EndDay();
            s.EndDay();
            var back = s.EndDay();
            Assert.Contains(dev, back.VacationEnded);
            Assert.IsTrue(dev.WorksToday);
            Assert.AreEqual(500, s.DailyCost, "Férias são pagas: o custo do dia não muda.");
        }

        [Test]
        public void Absence_IsRolledForEachPerson_AndTheyCannotBeRested()
        {
            var s = Team(def => { NoDelays(def); def.team.absenceChance = 1; }, Card("A", 30, 1));

            var report = s.EndDay();

            Assert.AreEqual(5, report.Absent.Count);
            Assert.IsTrue(s.Team.Members.All(d => d.Absent && !d.WorksToday));
            Assert.IsFalse(s.SetRest("ana", true));
        }

        [Test]
        public void LowMorale_MakesThePersonUnhappy_YieldingLessAndErringMore()
        {
            var s = Team(NoDelays, Card("A", 30, 1, complexity: 3));
            var ana = Ana(s);
            var devs = new System.Collections.Generic.List<Developer> { ana };
            double happyBug = s.Team.GetBugModifier(devs, s.Board.Find("A"));

            // Cada erro de movimento tira 2 de todo mundo: 21 erros levam a moral de 80 para 38.
            for (int i = 0; i < 21; i++) s.TryMove("A", Test);

            Assert.IsTrue(ana.IsUnhappy, "Abaixo de 40, a pessoa está infeliz e falta mais.");
            Assert.AreEqual((100 + 38) / 2, s.Team.PerformancePercentOf(ana), "Moral baixa puxa o rendimento para baixo.");
            Assert.Greater(s.Team.GetBugModifier(devs, s.Board.Find("A")), happyBug);
        }

        [Test]
        public void CardWaitingThreeDays_CostsMorale()
        {
            var s = Team(NoDelays, Card("A", 1, 1));
            Pull(s, "A", Dev);
            s.EndDay();
            int morale = s.Team.Morale;

            s.EndDay();
            s.EndDay();
            Assert.AreEqual(morale, s.Team.Morale, "Até 2 dias parado, a moral não cai.");
            s.EndDay();
            Assert.AreEqual(morale - 1, s.Team.Morale, "No 3º dia parado: −1.");
        }
    }
}
