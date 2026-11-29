using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0059: histórico de caixa, projeção e orçamento liberados pela gestão financeira (ERP).</summary>
    public class CashPlanningTests
    {
        [Test]
        public void CashHistory_StartsWithTheStartingCash_AndGrowsPerProject()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.AreEqual(1, c.Data.cashHistory.Count);
            Assert.AreEqual(c.Cash, c.Data.cashHistory[0]);

            DevTools.PlayContract(c, 0, 2);

            Assert.AreEqual(2, c.Data.cashHistory.Count);
            Assert.AreEqual(c.Cash, c.Data.cashHistory[1]);
        }

        [Test]
        public void Planning_NeedsTheErpLicense()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.IsFalse(c.HasCashPlanning);
            c.Data.cash = 100000;
            Assert.IsFalse(c.BuyUpgrade(Tools.Erp), "O ERP abre na microempresa.");

            c.Data.tier = Tiers.Micro;
            Assert.IsTrue(c.BuyUpgrade(Tools.Erp), "ADR-0071: a gestão financeira é compra.");
            Assert.IsTrue(c.HasCashPlanning);
        }

        [Test]
        public void Projection_AddsTheAverageProfit()
        {
            var c = Company.New(Difficulty.Normal);
            DevTools.PlayContract(c, 0, 2);
            int profit = CashPlanning.AverageProfit(c.Data);

            var p = CashPlanning.Projection(c, 5);

            Assert.AreEqual(6, p.Count);
            Assert.AreEqual(c.Cash, p[0]);
            Assert.AreEqual(c.Cash + profit, p[1]);
            Assert.AreEqual(p[4] + profit, p[5]);
        }

        [Test]
        public void Budget_IncludesWeeklyServicesThroughTheDeadline()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.aiPlan = AiPlan.Assistant;
            var offer = c.Offers[0];

            var b = CashPlanning.BudgetOf(c, offer);

            Assert.That(c.WeeklyOperatingCost, Is.GreaterThan(c.Payroll));
            Assert.AreEqual(c.WeeklyOperatingCost * offer.days, b.Cost);
            Assert.AreEqual(offer.value - b.Cost, b.Margin);
        }
    }
}
