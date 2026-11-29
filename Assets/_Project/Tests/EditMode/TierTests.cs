using System;
using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0055: porte da empresa, da Startup à Multinacional (beta.76), o que cada porte libera e o modo desenvolvedor.</summary>
    public class TierTests
    {
        [Test]
        public void Tiers_GoFromStartupToMultinational()
        {
            CollectionAssert.AreEqual(
                new[] { "Startup", "Microempresa", "Pequena Empresa", "Média Empresa", "Grande Empresa", "Multinacional" },
                Array.ConvertAll(Tiers.All, t => t.Name), "Beta.76: nomes dos portes pedidos pelo usuário.");
            Assert.AreEqual(Tiers.Giant, Tiers.Get(Tiers.Max).Level);
            StringAssert.Contains("MULTINACIONAL", KanbanFactory.Gameplay.GameText.Get("tier.ladder"));
        }

        [Test]
        public void NewCompany_StartsInTheGarage_WithOnlyTheBasics()
        {
            var c = Company.New(Difficulty.Normal);

            Assert.AreEqual(Tiers.Garage, c.Tier);
            Assert.IsFalse(c.HasNewTier);
            // Beta.75: a Garagem tem o sistema acadêmico e o site institucional; a Segura é sempre o acadêmico.
            Assert.IsTrue(c.Offers.TrueForAll(o => System.Array.IndexOf(ProjectCatalog.ForTier(Tiers.Garage), o.template) >= 0));
            Assert.AreEqual(ProjectTemplates.Academic, c.Offers[0].template);
            Assert.IsFalse(c.IsAiUnlocked(AiPlan.Assistant));
            Assert.IsFalse(c.IsUpgradeUnlocked(Tools.StalledUpgrade));
            Assert.AreEqual(Tiers.Micro, c.NextTier.Level);
        }

        [Test]
        public void TwoDeliveries_MakeAMicroCompany_AndPayTheBonus()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.completed = 2;
            int cash = c.Cash;

            Assert.IsTrue(c.CheckTier());

            Assert.AreEqual(Tiers.Micro, c.Tier);
            Assert.AreEqual(cash + Tiers.BonusOf(Tiers.Get(Tiers.Micro), c.Settings), c.Cash);
            Assert.IsTrue(c.HasNewTier, "O escritório anuncia o porte novo.");
            c.MarkTierSeen();
            Assert.IsFalse(c.HasNewTier);
            Assert.AreEqual(ProjectTemplates.Portal, c.Offers[1].template);
            c.Data.cash = 100000;
            Assert.IsTrue(c.BuyAiPlan(AiPlan.Assistant));
            Assert.IsFalse(c.BuyAiPlan(AiPlan.Agent), "O agente vem depois.");
        }

        [Test]
        public void SmallCompany_NeedsTwoContractsInARowOnTime()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Micro;
            c.Data.completed = 5;
            c.Data.reputation = 30;
            c.Data.onTimeStreak = 1;

            Assert.IsFalse(c.CheckTier(), "Sem banco (beta.76), a Pequena pede 2 contratos seguidos no prazo.");
            c.Data.onTimeStreak = 2;

            Assert.IsTrue(c.CheckTier());
            Assert.AreEqual(Tiers.Small, c.Tier);
        }

        [Test]
        public void Goals_ShowProgress_AndTheCashGoalScalesWithDifficulty()
        {
            var normal = Company.New(Difficulty.Normal);
            normal.Data.tier = Tiers.Small;
            normal.Data.completed = 4;
            var goals = normal.NextTierProgress;

            Assert.AreEqual(3, goals.Count);
            Assert.IsFalse(goals[0].Done);
            Assert.AreEqual(4, goals[0].Current);
            StringAssert.Contains("4/9", Tiers.Describe(goals[0]));

            var cashGoal = Array.Find(Tiers.Get(Tiers.Medium).Goals, g => g.Kind == GoalKind.Cash);
            Assert.Greater(Tiers.TargetOf(cashGoal, CampaignRules.For(Difficulty.Dificil)), Tiers.TargetOf(cashGoal, CampaignRules.For(Difficulty.Normal)));
        }

        [Test]
        public void Seats_Seniors_AndTechLead_GrowWithTheTier()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.AreEqual(4, c.Seats, "A garagem cabe 4.");

            c.Data.completed = 5;
            c.Data.tier = Tiers.Small;
            Assert.IsFalse(c.Candidates.Exists(d => d.seniority == Seniority.Senior), "Sênior só na média empresa.");
            c.Data.tier = Tiers.Medium;
            Assert.IsTrue(c.Candidates.Exists(d => d.seniority == Seniority.Senior));

            Assert.AreEqual(7, c.Seats, "A média empresa cabe 7, sem comprar nada.");
            Assert.IsFalse(Tiers.TechLeadFor(Tiers.Medium));
            Assert.IsTrue(Tiers.TechLeadFor(Tiers.Large));
        }

        [Test]
        public void Locks_FollowTheTier()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.cash = 100000;

            Assert.IsFalse(c.BuyUpgrade(Tools.TestKit), "Testes automatizados chegam na pequena empresa.");
            Assert.IsFalse(c.BuyUpgrade(Tools.ForecastUpgrade));
            Assert.IsTrue(c.BuyUpgrade(Tools.Chat), "O chat da equipe é liberado desde a garagem.");

            c.Data.tier = Tiers.Medium;
            Assert.IsTrue(c.BuyUpgrade(Tools.TestKit));
            Assert.IsTrue(c.BuyUpgrade(Tools.StalledUpgrade) && c.BuyUpgrade(Tools.FlowDiagram), "Os níveis de baixo da previsão (ADR-0067).");
            Assert.IsTrue(c.BuyUpgrade(Tools.ForecastUpgrade));
            Assert.IsTrue(c.BuyAiPlan(AiPlan.Assistant) && c.BuyAiPlan(AiPlan.Agent));
        }

        [Test]
        public void Settle_CountsTheStreak_AndChecksTheTier()
        {
            var c = Company.New(Difficulty.Facil);
            c.Data.completed = 1;

            var s = DevTools.PlayContract(c, 0, 7);

            Assert.IsNotNull(s);
            Assert.AreEqual(s.completed ? 1 : 0, c.Data.onTimeStreak);
            Assert.AreEqual(s.completed ? Tiers.Micro : Tiers.Garage, c.Tier);
        }

        [Test]
        public void OldSaves_GetTheTierOfWhatTheyHadUnlocked()
        {
            var data = new CompanyData { completed = 3, failed = 1 };
            data.team.AddRange(Hiring.StartingTeam());

            var c = new Company(data);

            Assert.AreEqual(Tiers.Small, c.Tier, "4 contratos já tinham liberado o app.");
            Assert.IsFalse(c.HasNewTier, "Sem aviso de porte para o que já existia.");
        }

        [Test]
        public void Tier_SurvivesJsonRoundTrip()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.completed = 2;
            c.CheckTier();
            c.Data.promotions = 1;
            c.Data.onTimeStreak = 2;

            var copy = new Company(JsonUtility.FromJson<CompanyData>(JsonUtility.ToJson(c.Data)));

            Assert.AreEqual(Tiers.Micro, copy.Tier);
            Assert.IsTrue(copy.HasNewTier);
            Assert.AreEqual(1, copy.Data.promotions);
            Assert.AreEqual(2, copy.Data.onTimeStreak);
        }

        [Test]
        public void Every_Goal_HasAText()
        {
            var c = Company.New(Difficulty.Normal);
            foreach (var t in Tiers.All)
                foreach (var p in Tiers.ProgressOf(t, c))
                    Assert.IsNotEmpty(Tiers.Describe(p), t.Name);
        }

        [Test]
        public void DevTools_JumpToAnyTier_MeetingItsGoals()
        {
            for (int t = 0; t <= Tiers.Max; t++)
            {
                var c = Company.New(Difficulty.Normal);

                DevTools.JumpToTier(c, t);

                Assert.AreEqual(t, c.Tier);
                Assert.IsTrue(Tiers.Reached(Tiers.Get(t), c), Tiers.Get(t).Name);
                Assert.AreEqual(t > 0, c.HasNewTier);
                Assert.IsFalse(c.CheckTier(), "As metas de um porte não completam as do próximo.");
            }
        }

        [Test]
        public void DevTools_PlayContracts_AdvanceTheCampaign()
        {
            var c = Company.New(Difficulty.Facil);

            var list = DevTools.PlayContracts(c, 3, 0, 40);

            Assert.AreEqual(3, list.Count);
            Assert.AreEqual(3, c.Data.Contracts);
            Assert.IsFalse(c.HasActive);
        }
    }
}
