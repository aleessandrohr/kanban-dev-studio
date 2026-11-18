using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0058: traços, vaga paga no RH, entrevista, perfil e investidores por porte.</summary>
    public class PeopleAndInvestorTests
    {
        [Test]
        public void Vacancy_CostsMoney_AndShowsTheCandidates()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.IsFalse(c.IsRecruiting);
            int cash = c.Cash;

            Assert.IsTrue(c.OpenVacancy());
            Assert.AreEqual(cash - c.RecruitCost, c.Cash);
            Assert.IsTrue(c.IsRecruiting);
            Assert.IsFalse(c.OpenVacancy(), "Uma vaga por vez.");

            Assert.IsTrue(c.Hire(c.Candidates[0].id));
            Assert.IsFalse(c.IsRecruiting, "Contratar fecha a vaga.");
        }

        [Test]
        public void Vacancy_NeedsAFreeDesk()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.cash = 100000;
            c.OpenVacancy();
            c.Hire(c.Candidates[0].id);

            Assert.IsFalse(c.HasFreeSeat);
            Assert.IsFalse(c.OpenVacancy(), "Sem mesa livre não há vaga.");
        }

        [Test]
        public void Vacancy_ClosesWhenTheRoundChanges()
        {
            var c = Company.New(Difficulty.Normal);
            c.OpenVacancy();
            c.Data.completed++;

            Assert.IsFalse(c.IsRecruiting, "Os candidatos são da rodada; fechar um contrato fecha a vaga.");
        }

        [Test]
        public void Interview_RevealsTheTrait_AndCostsOnce()
        {
            var c = Company.New(Difficulty.Normal);
            var id = c.Candidates[0].id;
            Assert.IsFalse(c.Interview(id), "Sem vaga, sem entrevista.");
            c.OpenVacancy();
            int cash = c.Cash;

            Assert.IsTrue(c.Interview(id));
            Assert.IsTrue(c.IsInterviewed(id));
            Assert.AreEqual(cash - c.InterviewCost, c.Cash);
            Assert.IsFalse(c.Interview(id), "Já entrevistado.");
        }

        [Test]
        public void Candidates_HaveTraits_AndTheStartingTeamToo()
        {
            foreach (var d in Hiring.CandidatesFor(0)) Assert.AreNotEqual(Trait.None, d.trait, d.name);
            foreach (var d in Hiring.StartingTeam()) Assert.AreNotEqual(Trait.None, d.trait, d.name);
        }

        [Test]
        public void FastTrait_ProducesMore_AndCarefulMakesFewerBugs()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic, 0);
            var board = new Board(def.columns);
            var card = board.Add(new CardDef("T", "T", "", CardKind.Funcionalidade, 1, 9, 2), 0);
            board.Move(card, board.IndexOf(Phase1Content.Dev));

            var plain = TeamWith(Trait.None);
            int plainOutput = plain.GetOutput(plain.Members[0], card, board, false);
            double plainBug = plain.GetBugModifier(new System.Collections.Generic.List<Developer> { plain.Members[0] }, card);
            var fast = TeamWith(Trait.Fast);
            var careful = TeamWith(Trait.Careful);

            Assert.Greater(fast.GetOutput(fast.Members[0], card, board, false), plainOutput);
            Assert.Less(careful.GetBugModifier(new System.Collections.Generic.List<Developer> { careful.Members[0] }, card), plainBug);
        }

        /// <summary>Equipe nova com o traço na primeira pessoa (cada estado com as suas definições).</summary>
        static TeamState TeamWith(Trait trait)
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic, 0);
            def.team.members[0].trait = trait;
            return new TeamState(def.team);
        }

        [Test]
        public void OldSaves_GetTraitsOnce()
        {
            var data = new CompanyData();
            data.team.AddRange(Hiring.StartingTeam());
            foreach (var m in data.team) m.trait = Trait.None;
            data.team.Add(new DeveloperDef("lia-2", "LIA", Seniority.Pleno, Skill.Testing, 6));

            var c = new Company(data);

            Assert.AreEqual(Hiring.StartingTeam()[0].trait, c.Data.team[0].trait, "A equipe inicial ganha o traço de sempre.");
            Assert.AreNotEqual(Trait.None, c.Data.team[3].trait);
            Assert.IsTrue(c.Data.traitsReady);
        }

        [Test]
        public void Profile_IsTheSameForTheSamePerson()
        {
            var d = Hiring.StartingTeam()[0];
            var a = Profiles.Of(d);
            var b = Profiles.Of(Hiring.StartingTeam()[0]);

            Assert.AreEqual(a.Hometown, b.Hometown);
            Assert.AreEqual(a.Likes, b.Likes);
            Assert.IsNotEmpty(a.Quote);
            Assert.IsNotEmpty(a.Birthday);
        }

        [Test]
        public void Investors_OpenByTier_AndArePaidOnce()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.AreEqual(1, c.InvestorOffers.Count, "Na garagem só o investimento-anjo.");
            int cash = c.Cash;

            Assert.IsTrue(c.TakeInvestment("anjo"));
            Assert.AreEqual(cash + Investors.CashOf(Investors.Find("anjo"), c.Settings), c.Cash);
            Assert.AreEqual(90, c.Ownership);
            Assert.IsFalse(c.TakeInvestment("anjo"));
            Assert.IsFalse(c.TakeInvestment("seed"), "A seed abre na pequena empresa.");

            c.Data.tier = Tiers.Giant;
            Assert.AreEqual(4, c.InvestorOffers.Count);
        }

        [Test]
        public void Investors_TakeTheirShareOfTheProfit()
        {
            var plain = Company.New(Difficulty.Normal);
            var funded = Company.New(Difficulty.Normal);
            funded.TakeInvestment("anjo");

            var a = DevTools.PlayContract(plain, 0, 3);
            var b = DevTools.PlayContract(funded, 0, 3);

            Assert.Greater(b.Profit, 0);
            Assert.AreEqual(0, a.investors);
            Assert.AreEqual(b.Profit * 10 / 100, b.investors);
            Assert.AreEqual(b.investors, funded.Data.dividendsPaid);
        }

        [Test]
        public void Runway_IsCashOverPayroll()
        {
            var c = Company.New(Difficulty.Normal);

            Assert.AreEqual(c.Cash / c.Payroll, c.RunwayDays);
            Assert.AreEqual(c.Payroll, c.SalariesPerDay, "ADR-0073: sem assinatura, a despesa é a folha.");
        }

        [Test]
        public void Settlement_RecordsDaysAndDeadline()
        {
            var c = Company.New(Difficulty.Normal);
            var s = DevTools.PlayContract(c, 0, 1);

            Assert.Greater(s.days, 0);
            Assert.Greater(s.deadline, 0);
        }

        [Test]
        public void NewData_SurvivesJsonRoundTrip()
        {
            var c = Company.New(Difficulty.Normal);
            c.OpenVacancy();
            c.Interview(c.Candidates[0].id);
            c.TakeInvestment("anjo");

            var copy = new Company(JsonUtility.FromJson<CompanyData>(JsonUtility.ToJson(c.Data)));

            Assert.IsTrue(copy.IsRecruiting);
            Assert.IsTrue(copy.IsInterviewed(c.Candidates[0].id));
            Assert.AreEqual(10, copy.Data.equity);
            Assert.AreEqual(c.Data.team[0].trait, copy.Data.team[0].trait);
        }
    }
}
