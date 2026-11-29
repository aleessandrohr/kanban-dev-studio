using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0058: traços, recrutamento, entrevista e perfil.</summary>
    public class PeopleTests
    {
        [Test]
        public void Desk_ShowsThreeCandidatesInEachArea_WithoutChargingOrRerolling()
        {
            var company = Company.New(Difficulty.Normal);
            int cash = company.Cash;

            Assert.AreEqual(3, company.CandidatesForArea(Skill.Development).Count);
            Assert.AreEqual(3, company.CandidatesForArea(Skill.Testing).Count);
            Assert.IsTrue(company.CandidatesForArea(Skill.Development).TrueForAll(d => d.skill == Skill.Development));
            Assert.IsTrue(company.CandidatesForArea(Skill.Testing).TrueForAll(d => d.skill == Skill.Testing));
            Assert.IsTrue(company.PrepareRecruitment());
            Assert.AreEqual(23, company.Data.recruitRoster.Count);
            CollectionAssert.AllItemsAreUnique(company.Data.recruitRoster.ConvertAll(d => d.appearance));
            var first = company.Candidates[0];
            company.Data.id = "reopened-save";
            Assert.IsFalse(company.PrepareRecruitment());
            Assert.AreEqual(first.id, company.Candidates[0].id);
            Assert.AreEqual(first.trait, company.Candidates[0].trait);
            Assert.AreEqual(cash, company.Cash);
        }

        [Test]
        public void Recruitment_NeedsAFreeDesk()
        {
            var company = Company.New(Difficulty.Normal);
            company.Data.cash = 100000;
            Assert.IsTrue(company.Hire(company.Candidates[0].id));
            Assert.IsFalse(company.HasFreeSeat);
            Assert.IsFalse(company.PrepareRecruitment());
            Assert.IsFalse(company.Interview(company.Candidates[0].id));
        }

        [Test]
        public void Interview_OnlyRevealsTheChosenCandidate_AndCostsOnce()
        {
            var company = Company.New(Difficulty.Normal);
            var id = company.Candidates[0].id;
            var otherId = company.Candidates[1].id;
            int cash = company.Cash;

            Assert.IsTrue(company.Interview(id));
            Assert.IsTrue(company.IsInterviewed(id));
            Assert.IsFalse(company.IsInterviewed(otherId));
            Assert.AreEqual(cash - company.InterviewCost, company.Cash);
            Assert.IsFalse(company.Interview(id));
            Assert.AreEqual(cash - company.InterviewCost, company.Cash);

            company.Data.completed++;
            Assert.IsFalse(company.IsInterviewed(id));
            Assert.IsFalse(company.Hire(id));
            Assert.AreEqual(6, company.Candidates.Count);
        }

        [Test]
        public void InterviewCost_FollowsTheWeeklyPayroll_AndRequiresEnoughCash()
        {
            var company = Company.New(Difficulty.Normal);
            Assert.AreEqual(950, company.InterviewCost);

            var grown = Company.New(Difficulty.Normal);
            grown.Data.tier = Tiers.Large;
            grown.Data.team = Tiers.MarketTeam(Tiers.Large);
            Assert.Greater(grown.InterviewCost, company.InterviewCost);
            Assert.That(grown.InterviewCost, Is.EqualTo(grown.Payroll / 4.0).Within(25));

            string candidate = company.CandidatesForArea(Skill.Testing)[0].id;
            int cost = company.InterviewCost;
            company.Data.cash = cost - 1;
            Assert.IsFalse(company.Interview(candidate));
            Assert.IsFalse(company.IsInterviewed(candidate));
            Assert.AreEqual(cost - 1, company.Cash);

            company.Data.cash = cost;
            Assert.IsTrue(company.Interview(candidate));
            Assert.AreEqual(0, company.Cash);
        }

        [Test]
        public void BlindHire_WithInsufficientCash_LeavesTheRosterAndCashAlone()
        {
            var company = Company.New(Difficulty.Normal);
            string id = company.Candidates[0].id;
            company.Data.cash = 1;
            Assert.IsFalse(company.Hire(id));
            Assert.IsFalse(company.IsInterviewed(id));
            Assert.AreEqual(1, company.Cash);
            Assert.AreEqual(6, company.Candidates.Count);
        }

        [Test]
        public void Hire_RefillsTheSameArea_WithoutChangingTheOtherCandidates()
        {
            var company = Company.New(Difficulty.Normal);
            company.Data.cash = 100000;
            company.PrepareRecruitment();
            var qa = company.CandidatesForArea(Skill.Testing);
            var dev = company.CandidatesForArea(Skill.Development);

            Assert.IsTrue(company.Interview(qa[1].id));
            Assert.IsTrue(company.Hire(qa[0].id));
            var remaining = company.CandidatesForArea(Skill.Testing);
            Assert.AreEqual(3, remaining.Count);
            Assert.AreEqual(qa[1].id, remaining[0].id);
            Assert.AreEqual(qa[2].id, remaining[1].id);
            Assert.IsTrue(company.IsInterviewed(remaining[0].id));
            Assert.IsFalse(remaining.Exists(d => d.id == qa[0].id));
            CollectionAssert.AreEqual(dev.ConvertAll(d => d.id), company.CandidatesForArea(Skill.Development).ConvertAll(d => d.id));
        }

        [Test]
        public void PreviousRoster_KeepsRevealedProfile_WhenExpandedByArea()
        {
            var company = Company.New(Difficulty.Normal);
            var original = Hiring.CandidatesFor(0);
            company.Data.recruitRoster.AddRange(original);
            company.Data.interviewed.Add(original[1].id);

            var chosen = company.CandidatesForArea(original[1].skill).Find(d => d.id == original[1].id);
            Assert.AreSame(original[1], chosen);
            Assert.IsTrue(company.PrepareRecruitment());
            Assert.IsTrue(company.IsInterviewed(chosen.id));
            Assert.AreEqual(original[1].trait, chosen.trait);
            Assert.Greater(company.Data.recruitRoster.Count, 6);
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
            double plainBug = plain.GetBugModifier(new System.Collections.Generic.List<Developer> { plain.Members[0] });
            var fast = TeamWith(Trait.Fast);
            var careful = TeamWith(Trait.Careful);

            Assert.Greater(fast.GetOutput(fast.Members[0], card, board, false), plainOutput);
            Assert.Less(careful.GetBugModifier(new System.Collections.Generic.List<Developer> { careful.Members[0] }), plainBug);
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
            c.PrepareRecruitment();
            c.Interview(c.Candidates[0].id);

            var copy = new Company(JsonUtility.FromJson<CompanyData>(JsonUtility.ToJson(c.Data)));

            Assert.AreEqual(c.Candidates[0].id, copy.Candidates[0].id);
            Assert.IsTrue(copy.IsInterviewed(c.Candidates[0].id));
            Assert.AreEqual(c.Data.team[0].trait, copy.Data.team[0].trait);
        }
    }
}
