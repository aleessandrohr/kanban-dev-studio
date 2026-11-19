using System.Collections.Generic;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>Economia em reais de verdade e traços com vantagem e custo (ADR-0079).</summary>
    public class EconomyTests
    {
        static CampaignSettings Normal => CampaignRules.For(Difficulty.Normal);

        static int MonthlyOf(Seniority s) => Economy.Monthly(Hiring.SalaryOf(s, Normal));

        [Test]
        public void Salaries_AreInTheBrazilianMarketRange_ForEachLevel()
        {
            Assert.That(MonthlyOf(Seniority.Junior), Is.InRange(4000, 5000));
            Assert.That(MonthlyOf(Seniority.Pleno), Is.InRange(7000, 9000));
            Assert.That(MonthlyOf(Seniority.Senior), Is.InRange(11000, 15000));
            Assert.That(MonthlyOf(Seniority.TechLead), Is.InRange(15000, 20000));
        }

        [Test]
        public void MonthlySalary_IsTwentyOneProjectDays()
        {
            foreach (var s in new[] { Seniority.Junior, Seniority.Pleno, Seniority.Senior, Seniority.TechLead })
            {
                Assert.AreEqual(Economy.MonthlySalary(s), Economy.Monthly(Economy.DailySalary(s)), s + ": o mês fecha em 21 diárias.");
                Assert.AreEqual(Economy.DailySalary(s), Hiring.SalaryOf(s, Normal), "No Normal, a diária é a do mercado.");
            }
        }

        [Test]
        public void CampaignTeam_UsesMarketSalaries_AndTheQuickMatchKeepsItsOwn()
        {
            var levels = Hiring.LevelsFor(Normal);
            foreach (var l in levels) Assert.AreEqual(Economy.DailySalary(l.seniority), l.salaryPerDay);
            Assert.AreEqual(80, TeamDef.DefaultLevels()[0].salaryPerDay, "A partida rápida continua com a verba antiga.");
        }

        [Test]
        public void NewCompany_StartsWithTheNewCash_AndIsNotScaledAgain()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.AreEqual(25000, c.Cash);
            Assert.IsTrue(c.Data.economyReady);
        }

        [Test]
        public void OldSave_HasItsMoneyScaledOnce()
        {
            var data = new CompanyData { cash = 4000, debt = 1000, competitors = Ranking.Start(), economyReady = false, cashHistory = new List<int> { 10000, 4000 } };
            data.loans.Add(new Loan { principal = 3000, total = 3180, paidAmount = 1060, installments = 3, paidInstallments = 1 });
            int googly = data.competitors[0].value;

            var c = new Company(data);

            Assert.AreEqual(10000, c.Cash);
            Assert.AreEqual(2500, c.Data.debt);
            CollectionAssert.AreEqual(new[] { 25000, 10000 }, c.Data.cashHistory);
            Assert.AreEqual(7500, c.Data.loans[0].principal);
            Assert.AreEqual(Economy.Scale(googly), c.Data.competitors[0].value);

            var again = new Company(c.Data);
            Assert.AreEqual(10000, again.Cash, "Converter de novo não muda nada.");
        }

        [Test]
        public void OfferValues_FollowThePayroll()
        {
            var c = Company.New(Difficulty.Normal);
            foreach (var o in c.Offers)
                Assert.Greater(o.value, OfficeContent.PayrollCost(o, c.Payroll), o.client + ": a proposta paga mais do que a folha do prazo.");
        }

        [Test]
        public void EveryTrait_HasAnAdvantageAndACost_InNumbersAndInText()
        {
            Assert.That(Traits.All.Length - 1, Is.InRange(8, 12), "De 8 a 12 traços além do neutro.");
            foreach (var t in Traits.All)
            {
                Assert.IsTrue(GameText.Has("pessoas.trait." + t.Key + ".name"), t.Key);
                Assert.IsTrue(GameText.Has("pessoas.trait." + t.Key + ".pro"), t.Key);
                if (t.Trait == Trait.None) continue;
                Assert.IsTrue(GameText.Has("pessoas.trait." + t.Key + ".quote"), t.Key);
                Assert.IsNotEmpty(t.Con, t.Key + ": o custo aparece no texto.");
                Assert.IsTrue(Advantages(t) > 0, t.Key + ": sem vantagem em número.");
                Assert.IsTrue(Costs(t) > 0, t.Key + ": sem custo em número.");
            }
        }

        static int Advantages(TraitDef t) =>
            (t.OutputPercent > 100 ? 1 : 0) + (t.BugModifier < 1 ? 1 : 0) + (t.StaminaPercent < 100 ? 1 : 0) + (t.OverComplexityBonus > 0 ? 1 : 0)
            + (t.SwitchBonus > 0 ? 1 : 0) + (t.TeamXpPercent > 100 ? 1 : 0) + (t.OwnXpPercent > 100 ? 1 : 0) + (t.MoraleLossPercent < 100 ? 1 : 0)
            + (t.PayAskPercent < 100 ? 1 : 0);

        static int Costs(TraitDef t) =>
            (t.OutputPercent < 100 ? 1 : 0) + (t.BugModifier > 1 ? 1 : 0) + (t.StaminaPercent > 100 ? 1 : 0) + (t.SwitchBonus < 0 ? 1 : 0)
            + (t.TeamXpPercent < 100 ? 1 : 0) + (t.OwnXpPercent < 100 ? 1 : 0) + (t.MoraleLossPercent > 100 ? 1 : 0) + (t.PayAskPercent > 100 ? 1 : 0);

        [Test]
        public void MoraleLoss_WeighsByTrait_AndGainsPassWhole()
        {
            Assert.AreEqual(-5, Traits.MoraleDelta(Trait.Calm, -10));
            Assert.AreEqual(-13, Traits.MoraleDelta(Trait.Tireless, -10));
            Assert.AreEqual(-10, Traits.MoraleDelta(Trait.None, -10));
            Assert.AreEqual(10, Traits.MoraleDelta(Trait.Calm, 10));
        }

        [Test]
        public void SalaryAsk_FollowsTheTrait()
        {
            for (int round = 0; round < 12; round++)
                foreach (var d in Hiring.CandidatesFor(round, true))
                {
                    int[] asks = { 90, 100, 115 };
                    int pay = Traits.Get(d.trait).PayAskPercent;
                    bool ok = false;
                    foreach (int a in asks) ok |= d.payPercent == a * pay / 100;
                    Assert.IsTrue(ok, d.name + " pede " + d.payPercent + "% com o traço " + d.trait);
                }
        }

        [Test]
        public void EveryTrait_ShowsUpAmongCandidates()
        {
            var seen = new HashSet<Trait>();
            for (int round = 0; round < 12; round++)
                foreach (var d in Hiring.CandidatesFor(round, true)) seen.Add(d.trait);
            Assert.AreEqual(Traits.All.Length - 1, seen.Count);
        }

        [Test]
        public void Profiles_HaveAManiaWithItsQuote_ForEveryone()
        {
            for (int i = 0; i < 40; i++)
            {
                var p = Profiles.Of(new DeveloperDef("dev" + i, "Pessoa " + i, Seniority.Junior, Skill.Development, 0) { trait = (Trait)(i % Traits.All.Length) });
                foreach (var s in new[] { p.Hometown, p.Likes, p.Favorite, p.Birthday, p.Mania, p.ManiaQuote, p.Quote })
                    StringAssert.DoesNotStartWith("[", s, "Texto do perfil faltando na central.");
            }
        }
    }
}
