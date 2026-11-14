using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0050: empréstimos parcelados, histórico de projetos e o limite de crédito somado.</summary>
    public class BankTests
    {
        static GameResult Delivered(int budgetLeft) =>
            new GameResult { Delivered = 6, TotalCards = 6, Reason = EndReason.AllDelivered, BudgetLeft = budgetLeft, Stars = 2 };

        [Test]
        public void LoanOffers_CostMoreForBiggerLoans_AndFollowTheDifficulty()
        {
            var normal = Loans.OffersFor(CampaignRules.For(Difficulty.Normal));
            var easy = Loans.OffersFor(CampaignRules.For(Difficulty.Facil));

            Assert.AreEqual(3, normal.Count);
            Assert.Less(normal[0].FeePercent, normal[2].FeePercent);
            Assert.Less(easy[1].FeePercent, normal[1].FeePercent, "Juros menores no Fácil.");
            Assert.AreEqual(normal[0].Principal * (100 + normal[0].FeePercent) / 100, normal[0].Total);
        }

        [Test]
        public void TakeLoan_AddsCash_AndUsesTheCreditLimit()
        {
            var c = Company.New(Difficulty.Normal);
            int cash = c.Cash, available = c.CreditAvailable;
            var o = c.LoanOffers[0];

            Assert.IsTrue(c.TakeLoan(o.Id));
            Assert.AreEqual(cash + o.Principal, c.Cash);
            Assert.AreEqual(o.Total, c.LoanBalance);
            Assert.AreEqual(available - o.Total, c.CreditAvailable);
            Assert.AreEqual(c.Data.debt + o.Total, c.TotalDebt);
        }

        [Test]
        public void TakeLoan_FailsAboveTheLimit_OrDuringAProject()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.IsFalse(c.TakeLoan(c.LoanOffers[2].Id), "R$ 15 mil passa do limite inicial.");

            c.Accept(c.Offers[0].id);
            Assert.IsFalse(c.TakeLoan(c.LoanOffers[0].Id), "Só entre projetos.");
        }

        [Test]
        public void Settle_ChargesTheInstallment_AndKeepsTheHistory()
        {
            var c = Company.New(Difficulty.Normal);
            var o = c.LoanOffers[0];
            c.TakeLoan(o.Id);
            c.Accept(c.Offers[0].id);

            var s = c.Settle(Delivered(c.Data.projectBudget - 5000));

            Assert.AreEqual(o.Total / o.Installments, s.loanPaid);
            Assert.AreEqual(1, c.Data.loans[0].paidInstallments);
            Assert.AreEqual(o.Total - s.loanPaid, c.LoanBalance);
            Assert.AreEqual(1, c.Data.history.Count);
            Assert.AreSame(s, c.Data.history[0]);
        }

        [Test]
        public void Loan_IsGoneAfterTheLastInstallment_PayingExactlyTheTotal()
        {
            var c = Company.New(Difficulty.Normal);
            c.SetLicense(Tools.Cloud, true);
            var o = c.LoanOffers[0];
            c.TakeLoan(o.Id);
            int paid = 0;
            for (int k = 0; k < o.Installments; k++)
            {
                c.Accept(c.Offers[0].id);
                paid += c.Settle(Delivered(c.Data.projectBudget)).loanPaid;
            }

            Assert.AreEqual(o.Total, paid);
            Assert.AreEqual(0, c.Data.loans.Count);
        }

        [Test]
        public void PayOffLoan_PaysWhatIsLeft()
        {
            var c = Company.New(Difficulty.Normal);
            c.TakeLoan(c.LoanOffers[0].Id);
            int cash = c.Cash, left = c.LoanBalance;

            Assert.IsTrue(c.PayOffLoan(0));
            Assert.AreEqual(cash - left, c.Cash);
            Assert.AreEqual(0, c.LoanBalance);
        }

        [Test]
        public void History_KeepsOnlyTheLastProjects()
        {
            var c = Company.New(Difficulty.Facil);
            c.SetLicense(Tools.Cloud, true);
            for (int k = 0; k < Company.HistorySize + 2; k++)
            {
                c.Accept(c.Offers[0].id);
                c.Settle(Delivered(c.Data.projectBudget));
            }

            Assert.AreEqual(Company.HistorySize, c.Data.history.Count);
        }

        [Test]
        public void Loans_SurviveJsonRoundTrip()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.IsTrue(c.TakeLoan(c.LoanOffers[0].Id));

            var copy = new Company(JsonUtility.FromJson<CompanyData>(JsonUtility.ToJson(c.Data)));

            Assert.AreEqual(c.LoanBalance, copy.LoanBalance);
            Assert.AreEqual(c.Data.loans[0].installments, copy.Data.loans[0].installments);
        }

        [Test]
        public void MarketValue_CountsTheLoans()
        {
            var c = Company.New(Difficulty.Normal);
            int before = c.MarketValue;
            var o = c.LoanOffers[0];

            c.TakeLoan(o.Id);

            Assert.AreEqual(before + o.Principal - o.Total, c.MarketValue, "Pegar empréstimo não aumenta o valor: os juros pesam.");
        }
    }
}
