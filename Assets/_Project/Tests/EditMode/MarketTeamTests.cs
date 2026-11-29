using System;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>Beta.70: o porte da empresa pede uma equipe à altura. O mural usa a equipe de mercado, não a da empresa.</summary>
    public class MarketTeamTests
    {
        [Test]
        public void MarketTeam_GrowsWithTheTier_WithinTheAreaLimits()
        {
            int previous = 0;
            for (int t = Tiers.Garage; t <= Tiers.Max; t++)
            {
                var team = Tiers.MarketTeam(t);
                Assert.Greater(team.Count, previous, "Cada porte espera mais gente.");
                previous = team.Count;
                foreach (var area in new[] { Skill.Development, Skill.Testing })
                {
                    var people = team.FindAll(m => m.skill == area);
                    Assert.LessOrEqual(people.Count, CampaignRules.MaxPerArea, Tiers.Get(t).Short);
                    Assert.LessOrEqual(people.FindAll(m => m.seniority == Seniority.TechLead).Count, 1, "Um Tech Lead por área.");
                }
                Assert.LessOrEqual(team.Count, Tiers.SeatsFor(t), "A equipe de mercado cabe nas mesas do porte.");
            }
            Assert.AreEqual(Hiring.StartingTeam().Count, Tiers.MarketTeam(Tiers.Garage).Count, "Na garagem o mercado espera a equipe inicial.");
        }

        [Test]
        public void Offers_TakeTheDeadlineFromTheTier_NotFromThePlayersTeam()
        {
            var small = Company.New(Difficulty.Normal);
            var big = Company.New(Difficulty.Normal);
            foreach (var c in new[] { small, big })
            {
                c.Data.tier = Tiers.Micro;
                c.Data.completed = 2;
            }
            big.Data.team.Add(new DeveloperDef("x", "X", Seniority.Pleno, Skill.Testing, 9));
            big.Data.team[0].seniority = Seniority.Pleno;

            var a = small.Offers;
            var b = big.Offers;
            for (int i = 0; i < a.Count; i++)
            {
                Assert.AreEqual(a[i].days, b[i].days, "Mesmo porte, mesmo prazo.");
                Assert.AreEqual(a[i].plannedWeeks, b[i].plannedWeeks);
                Assert.GreaterOrEqual(b[i].value, a[i].value, "O cliente nunca paga menos que a folha da empresa.");
            }
        }

        [Test]
        public void AreaPoints_RiseWhenHiringPromotingAndBuyingUpgrades()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Micro;
            c.Data.cash = 10000000;

            int before = c.AreaPointsPerWeek(Skill.Testing);
            var qa = new DeveloperDef("q2", "Q2", Seniority.Junior, Skill.Testing, 9);
            c.Data.team.Add(qa);
            Assert.AreEqual(before + c.PointsPerWeek(qa), c.AreaPointsPerWeek(Skill.Testing), "Contratar soma os pontos da pessoa na área.");

            var dev = c.Data.team.Find(m => m.skill == Skill.Development);
            int points = c.PointsPerWeek(dev);
            int gain = c.PromotionGain(dev);
            Assert.Greater(gain, 0);
            dev.seniority = Seniority.Pleno;
            Assert.AreEqual(points + gain, c.PointsPerWeek(dev), "A promoção soma o que o perfil prometeu.");

            var tool = Array.Find(Tools.All, t => t.Effects != null && t.Effects.testPercent > 100);
            Assert.IsNotNull(tool, "Alguma melhoria acelera os Testes.");
            int testing = c.AreaPointsPerWeek(Skill.Testing);
            c.Data.upgrades.Add(tool.Id);
            Assert.Greater(c.AreaPointsPerWeek(Skill.Testing), testing, "A melhoria entra nos pontos da área.");
        }

        [Test]
        public void TierGoals_AskForTheTeamSizeAndATechLeadInEachArea()
        {
            var c = Company.New(Difficulty.Normal);
            var large = Tiers.Get(Tiers.Large);
            var giant = Tiers.Get(Tiers.Giant);
            Assert.IsTrue(Array.Exists(large.Goals, g => g.Kind == GoalKind.TeamSize && g.Target == 6));
            Assert.IsTrue(Array.Exists(giant.Goals, g => g.Kind == GoalKind.TechLeads && g.Target == 2));

            GoalProgress Of(TierDef t, GoalKind kind) => Tiers.ProgressOf(t, c).Find(p => p.Goal.Kind == kind);
            Assert.IsFalse(Of(large, GoalKind.TeamSize).Done);
            for (int i = 0; c.Data.team.Count < 6; i++)
                c.Data.team.Add(new DeveloperDef("p" + i, "P" + i, Seniority.Pleno, i % 2 == 0 ? Skill.Testing : Skill.Development, 10 + i));
            Assert.IsTrue(Of(large, GoalKind.TeamSize).Done);

            Assert.AreEqual(0, Of(giant, GoalKind.TechLeads).Current);
            c.Data.team.Find(m => m.skill == Skill.Development).seniority = Seniority.TechLead;
            Assert.AreEqual(1, Of(giant, GoalKind.TechLeads).Current);
            Assert.IsFalse(Of(giant, GoalKind.TechLeads).Done);
            c.Data.team.Find(m => m.skill == Skill.Testing).seniority = Seniority.TechLead;
            Assert.IsTrue(Of(giant, GoalKind.TechLeads).Done);
            StringAssert.DoesNotContain("[", Tiers.Describe(Of(giant, GoalKind.TechLeads)), "O texto da meta existe.");
            StringAssert.DoesNotContain("[", Tiers.Describe(Of(large, GoalKind.TeamSize)));
        }
    }
}
