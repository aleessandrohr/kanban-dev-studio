using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>Campanha (ADR-0022 a ADR-0027): dificuldade, banco, falência, ranking e equipe da empresa.</summary>
    public class CampaignTests
    {
        static GameResult ResultOf(int delivered, int total, EndReason reason, int budgetLeft, int stars = 0) =>
            new GameResult { Delivered = delivered, TotalCards = total, Reason = reason, BudgetLeft = budgetLeft, Stars = stars };

        static Company Accepted(Difficulty d = Difficulty.Normal, int offer = 1)
        {
            var c = Company.New(d);
            c.Accept(c.Offers[offer].id);
            return c;
        }

        [Test]
        public void Difficulty_SetsCashInterestAndSalaries()
        {
            var easy = Company.New(Difficulty.Facil);
            var hard = Company.New(Difficulty.Dificil);

            Assert.Greater(easy.Cash, hard.Cash);
            Assert.Less(easy.Settings.dailyInterestPermille, hard.Settings.dailyInterestPermille);
            Assert.Less(easy.Payroll, hard.Payroll, "Salários mais caros no Difícil.");
            Assert.IsTrue(easy.Settings.forecastVisible);
            Assert.IsFalse(hard.Settings.forecastVisible, "Previsão oculta no Difícil (ADR-0022).");
            Assert.IsFalse(CampaignRules.For(Difficulty.Normal).forecastVisible, "Previsão só no Fácil (ADR-0047).");
        }

        [Test]
        public void CreditLimit_GrowsWithReputation()
        {
            var c = Company.New(Difficulty.Normal);
            int before = c.CreditLimit;

            c.Data.reputation += 20;

            Assert.AreEqual(before + 20 * c.Settings.creditPerReputation, c.CreditLimit);
        }

        [Test]
        public void Borrow_RespectsTheLimit_AndRepayLowersTheDebt()
        {
            var c = Company.New(Difficulty.Normal);
            int cash = c.Cash;

            int lent = c.Borrow(1000000);

            Assert.AreEqual(c.CreditLimit, lent);
            Assert.AreEqual(cash + lent, c.Cash);
            Assert.AreEqual(0, c.CreditAvailable);
            Assert.AreEqual(500, c.Repay(500));
            Assert.AreEqual(lent - 500, c.Data.debt);
        }

        [Test]
        public void Interest_IsChargedEveryDay_InTheBoard()
        {
            var c = Accepted();
            c.Borrow(2000);
            var def = c.CreateProject();
            def.events = new EventDef[0];
            var s = new GameState(def);
            s.UseCredit(c.CreateCredit());
            s.Begin();
            int budget = s.Budget;

            var report = s.EndDay();

            Assert.AreEqual(20, report.Interest, "1% ao dia sobre R$ 2.000 no Normal.");
            Assert.AreEqual(budget - report.Cost - 20, s.Budget);
        }

        [Test]
        public void EmptyCash_InTheBoard_TakesAnEmergencyLoan()
        {
            var c = Accepted();
            var def = c.CreateProject();
            def.events = new EventDef[0];
            def.startBudget = 300;
            var s = new GameState(def);
            var credit = c.CreateCredit();
            s.UseCredit(credit);
            s.Begin();
            int lent = 0;
            s.LoanGranted += a => lent = a;

            s.EndDay();

            Assert.Greater(lent, 0, "O banco cobre o caixa em vez de encerrar.");
            Assert.AreEqual(GamePhase.Playing, s.Phase);
            Assert.Greater(s.Budget, 0);
            Assert.AreEqual(lent, credit.Debt);
        }

        [Test]
        public void WithoutCredit_EmptyCash_StillEndsTheGame()
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.startBudget = 300;
            var s = new GameState(def);
            s.Begin();

            s.EndDay();

            Assert.AreEqual(EndReason.OutOfBudget, s.EndReason, "Partida rápida: orçamento esgotado encerra.");
        }

        [Test]
        public void Settle_UsesHalfTheProfitToRepayTheDebt()
        {
            var c = Accepted();
            var credit = c.CreateCredit();
            credit.Borrow(2000);

            var s = c.Settle(ResultOf(9, 9, EndReason.AllDelivered, c.Data.projectBudget + 2000 - 5000, 2), credit);

            Assert.AreEqual(5000, s.cost, "Gasto conta o que veio do banco.");
            Assert.AreEqual(2000, s.repaid, "Metade do lucro abate a dívida, até zerar.");
            Assert.AreEqual(0, c.Data.debt);
        }

        [Test]
        public void Settle_CompletedRaisesReputation_FailedLowersIt()
        {
            var good = Accepted();
            good.Settle(ResultOf(9, 9, EndReason.AllDelivered, good.Data.projectBudget, 3));
            var bad = Accepted();
            bad.Settle(ResultOf(3, 9, EndReason.OutOfDays, bad.Data.projectBudget));

            Assert.AreEqual(CampaignRules.StartReputation + 5 + 9, good.Data.reputation);
            Assert.AreEqual(CampaignRules.StartReputation - 8, bad.Data.reputation);
        }

        [Test]
        public void Settle_NegativeCashBeyondTheLimit_IsBankruptcy()
        {
            var c = Accepted(Difficulty.Normal, 2);
            var credit = c.CreateCredit();
            credit.Borrow(credit.Limit);

            c.Settle(ResultOf(0, 9, EndReason.OutOfBudget, -5000), credit);

            Assert.IsTrue(c.IsBankrupt, "Caixa negativo com o crédito no limite (ADR-0026).");
            Assert.IsFalse(c.Accept(c.Offers[0].id), "Empresa falida não aceita contrato.");
            Assert.AreEqual(0, c.Borrow(100));
        }

        [Test]
        public void Settle_NegativeCashWithinTheLimit_BorrowsInstead()
        {
            var c = Accepted();

            // 8 de 9 entregues pagam R$ 14.000; menos sinal e multa, o caixa fecha em −R$ 1.450.
            c.Settle(ResultOf(8, 9, EndReason.OutOfDays, -6000));

            Assert.IsFalse(c.IsBankrupt);
            Assert.GreaterOrEqual(c.Cash, 0);
            Assert.Greater(c.Data.debt, 0);
        }

        [Test]
        public void Ranking_IsSortedByReputation_AndCompetitorsEvolve()
        {
            var c = Company.New(Difficulty.Normal);
            var ranking = c.Ranking;

            for (int i = 1; i < ranking.Count; i++) Assert.GreaterOrEqual(ranking[i - 1].Reputation, ranking[i].Reputation);
            Assert.AreEqual(ranking.Count, c.Position, "A empresa nova começa em último.");

            int before = c.Data.competitors[0].reputation;
            Ranking.Evolve(c.Data.competitors, 1);
            Assert.Greater(c.Data.competitors[0].reputation, before);
        }

        [Test]
        public void Hire_PaysAWeekOfSalary_AndJoinsTheTeam()
        {
            var c = Company.New(Difficulty.Normal);
            var candidate = c.Candidates[0];
            int cash = c.Cash;

            Assert.IsTrue(c.Hire(candidate.id));

            Assert.AreEqual(cash - Hiring.HireCost(candidate.seniority, c.Settings), c.Cash);
            Assert.AreEqual(6, c.Data.team.Count);
            Assert.IsFalse(c.Candidates.Exists(d => d.id == candidate.id), "Contratado sai da lista.");
            Assert.AreEqual(6, c.BuildTeamDef().members.Length, "O próximo quadro já vem com a pessoa nova.");
        }

        [Test]
        public void Fire_KeepsAtLeastOnePerSkill()
        {
            var c = Company.New(Difficulty.Normal);

            Assert.IsTrue(c.Fire("eli"));
            Assert.IsFalse(c.Fire("duda"), "Sobraria ninguém em Testes.");
        }

        [Test]
        public void Promote_NeedsExperience()
        {
            var c = Company.New(Difficulty.Normal);
            var beto = c.Data.team.Find(d => d.id == "beto");

            Assert.IsFalse(c.Promote("beto"));
            beto.projects = 2;
            Assert.IsTrue(c.Promote("beto"));
            Assert.AreEqual(Seniority.Pleno, beto.seniority);
        }

        [Test]
        public void TeamChanges_AreBlockedDuringAContract()
        {
            var c = Accepted();

            Assert.IsFalse(c.Hire(c.Candidates[0].id));
            Assert.IsFalse(c.Fire("eli"));
        }

        [Test]
        public void CampaignData_SurvivesJsonRoundTrip()
        {
            var c = Company.New(Difficulty.Dificil);
            c.Hire(c.Candidates[1].id);
            c.Borrow(1000);

            var copy = new Company(JsonUtility.FromJson<CompanyData>(JsonUtility.ToJson(c.Data)));

            Assert.AreEqual(Difficulty.Dificil, copy.Data.difficulty);
            Assert.AreEqual(c.Data.team.Count, copy.Data.team.Count);
            Assert.AreEqual(1000, copy.Data.debt);
            Assert.AreEqual(c.Data.competitors.Count, copy.Data.competitors.Count);
        }
    }
}
