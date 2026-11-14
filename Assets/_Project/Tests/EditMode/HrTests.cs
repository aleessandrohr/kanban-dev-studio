using System.Collections.Generic;
using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0051: equipe inicial pequena, XP por etapa, promoção com bônus, rescisão pela senioridade e propostas pela equipe.</summary>
    public class HrTests
    {
        static GameResult Delivered(Company c, Dictionary<string, int> stages = null)
        {
            var r = new GameResult { Delivered = 4, TotalCards = 4, Reason = EndReason.AllDelivered, BudgetLeft = c.Data.projectBudget, Stars = 2 };
            if (stages != null)
                foreach (var kv in stages) r.StagesByDeveloper[kv.Key] = kv.Value;
            return r;
        }

        [Test]
        public void NewCompany_StartsWithThreeJuniors_TwoDevsAndOneQa()
        {
            var team = Company.New(Difficulty.Normal).Data.team;

            Assert.AreEqual(3, team.Count);
            Assert.IsTrue(team.TrueForAll(m => m.seniority == Seniority.Junior));
            Assert.AreEqual(2, team.FindAll(m => m.skill == Skill.Development).Count);
            Assert.AreEqual(1, team.FindAll(m => m.skill == Skill.Testing).Count);
        }

        [Test]
        public void Settle_GivesXp_ForEachStage_AndForTheProject()
        {
            var c = Company.New(Difficulty.Normal);
            c.Accept(c.Offers[0].id);

            c.Settle(Delivered(c, new Dictionary<string, int> { { "ana", 4 } }));

            var ana = c.Data.team.Find(m => m.id == "ana");
            var beto = c.Data.team.Find(m => m.id == "beto");
            Assert.AreEqual(4 * Hiring.XpPerStage + Hiring.XpProjectDone, ana.xp);
            Assert.AreEqual(Hiring.XpProjectDone, beto.xp, "Quem não terminou etapa ainda aprende com o projeto.");
            Assert.AreEqual(1, ana.projects);
        }

        [Test]
        public void Junior_LearnsFaster_WithATechLead()
        {
            var junior = new DeveloperDef("j", "J", Seniority.Junior, Skill.Development, 0);
            var pleno = new DeveloperDef("p", "P", Seniority.Pleno, Skill.Development, 0);

            Assert.Greater(Hiring.XpFor(junior, 4, true, true), Hiring.XpFor(junior, 4, true, false));
            Assert.AreEqual(Hiring.XpFor(pleno, 4, true, false), Hiring.XpFor(pleno, 4, true, true), "Mentoria é para júnior.");
        }

        [Test]
        public void Promote_PaysTheBonus_RaisesTheSalary_AndSpendsTheXp()
        {
            var c = Company.New(Difficulty.Normal);
            var beto = c.Data.team.Find(m => m.id == "beto");
            beto.xp = Hiring.XpToPromote(Seniority.Junior) + 15;
            int cash = c.Cash, payroll = c.Payroll, bonus = Hiring.PromoteCost(beto, c.Settings);

            Assert.IsTrue(c.Promote("beto"));

            Assert.AreEqual(Seniority.Pleno, beto.seniority);
            Assert.AreEqual(cash - bonus, c.Cash);
            Assert.Greater(c.Payroll, payroll, "Promovido ganha mais.");
            Assert.AreEqual(15, beto.xp, "Sobra o XP além do necessário.");
        }

        [Test]
        public void Promote_FailsWithoutCashForTheBonus()
        {
            var c = Company.New(Difficulty.Normal);
            var beto = c.Data.team.Find(m => m.id == "beto");
            beto.xp = Hiring.XpToPromote(Seniority.Junior);
            c.Data.cash = Hiring.PromoteCost(beto, c.Settings) - 1;

            Assert.IsFalse(c.Promote("beto"));
            Assert.AreEqual(Seniority.Junior, beto.seniority);
        }

        [Test]
        public void FireCost_GrowsWithSeniority()
        {
            var s = CampaignRules.For(Difficulty.Normal);
            int previous = 0;
            foreach (var level in new[] { Seniority.Junior, Seniority.Pleno, Seniority.Senior, Seniority.TechLead })
            {
                var d = new DeveloperDef("x", "X", level, Skill.Development, 0);
                int cost = Hiring.FireCost(d, s);
                Assert.Greater(cost, previous, level.ToString());
                previous = cost;
            }
            Assert.AreEqual(5, Hiring.FireDays(Seniority.Junior));
            Assert.AreEqual(20, Hiring.FireDays(Seniority.TechLead));
        }

        [Test]
        public void Candidates_AskDifferentSalaries_AndSeniorsComeLater()
        {
            var s = CampaignRules.For(Difficulty.Normal);
            var first = Hiring.CandidatesFor(0);
            var later = Hiring.CandidatesFor(3);

            Assert.IsFalse(first.Exists(d => d.seniority == Seniority.Senior), "Sem sênior no começo.");
            Assert.IsTrue(later.Exists(d => d.seniority == Seniority.Senior));
            Assert.AreNotEqual(first[0].PayPercent, first[1].PayPercent);
            Assert.AreEqual(Hiring.SalaryOf(first[0], s) * CampaignRules.HireCostDays, Hiring.HireCost(first[0], s));
        }

        [Test]
        public void GameState_CountsTheStagesOfEachPerson()
        {
            var c = Company.New(Difficulty.Facil);
            c.Accept(c.Offers[0].id);
            var def = c.CreateProject();
            def.seed = 7;

            var r = AutoPlayer.PlayToEnd(new GameState(def), true);

            int total = 0;
            foreach (var m in c.Data.team)
            {
                Assert.IsTrue(r.StagesByDeveloper.ContainsKey(m.id), m.id);
                total += r.StagesByDeveloper[m.id];
            }
            Assert.Greater(total, 0);
        }

        [Test]
        public void Offers_SmallTeam_GetsSmallerScope_AndTheSafeOneIsSimple()
        {
            var c = Company.New(Difficulty.Normal);
            var small = c.Offers;
            var big = OfficeContent.OffersFor(0);

            Assert.Less(small[0].cards, big[0].cards);
            Assert.Less(small[1].cards, big[1].cards);
            foreach (var card in OfficeContent.ProjectFor(small[0], 0, Difficulty.Normal, c.BuildTeamDef()).cards)
                Assert.LessOrEqual(card.Complexity, 2, "Júnior faz os cartões da segura sem penalidade: " + card.id);
        }

        [Test]
        public void Offers_DeadlinesComeFromTheTeam_AndTheBoldIsTighter()
        {
            var offers = Company.New(Difficulty.Normal).Offers;
            var again = Company.New(Difficulty.Normal).Offers;

            Assert.AreEqual(offers[1].days, again[1].days, "Estimativa reproduzível.");
            Assert.Less(offers[2].days, offers[1].days, "A ambiciosa tem menos prazo para o mesmo escopo.");
            Assert.AreEqual(offers[1].cards, offers[2].cards);
        }

        [Test]
        public void OldSaves_TurnProjectsIntoXp()
        {
            var data = Company.New(Difficulty.Normal).Data;
            data.team[0].projects = 2;

            var c = new Company(data);

            Assert.AreEqual(100, c.Data.team[0].xp);
        }

        [Test]
        public void XpAndPay_SurviveJsonRoundTrip()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.team[0].xp = 42;
            c.Data.team[0].payPercent = 115;

            var copy = new Company(JsonUtility.FromJson<CompanyData>(JsonUtility.ToJson(c.Data)));

            Assert.AreEqual(42, copy.Data.team[0].xp);
            Assert.AreEqual(115, copy.Data.team[0].PayPercent);
        }
    }
}
