using System.Collections.Generic;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>Economia em reais de verdade e traços com vantagem e custo (ADR-0079).</summary>
    public class EconomyTests
    {
        static CampaignSettings Normal => CampaignRules.For(Difficulty.Normal);

        [Test]
        public void WeeklyCompany_ChargesPayrollOnceAndReplaysTheBalance()
        {
            var company = Company.New(Difficulty.Normal);
            Assert.AreEqual(3750, company.Payroll);
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            var board = company.ResumeProject();
            Assert.IsTrue(board.IsWeekly);
            board.Begin();
            int before = board.Budget;
            var week = board.EndDay();
            Assert.AreEqual(3750, week.Cost);
            Assert.AreEqual(before - week.Cost, board.Budget);
            company.SaveBoard(board);
            var restored = company.ResumeProject();
            Assert.AreEqual(board.Budget, restored.Budget);
            Assert.AreEqual(board.Budget, company.OperatingCash);
            Assert.AreEqual(1, restored.DaysPlayed);
        }

        [Test]
        public void WeeklyAssignments_ShareCapacityAndReleaseOnlyTheSelectedCard()
        {
            var company = Company.New(Difficulty.Normal);
            company.Data.team[0].seniority = Seniority.Pleno;
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            var board = company.ResumeProject();
            board.Begin();
            Assert.AreEqual(3, board.Board.Columns[2].WipLimit);
            var dev = board.Team.Members[0];
            var backlog = board.Board.Columns[0];
            var first = backlog.Cards[0];
            var second = backlog.Cards[1];
            foreach (var card in new[] { first, second })
            {
                Assert.IsTrue(board.TryMove(card.Id, 1).Check.Ok);
                Assert.IsTrue(board.TryMove(card.Id, 2).Check.Ok);
                Assert.IsTrue(board.ToggleAssignee(dev.Id, card.Id));
            }
            Assert.AreEqual(2, dev.AssignedCount);
            var planned = board.PreviewWeeklyWork();
            Assert.Greater(planned[first.Id], 0);
            int total = planned[first.Id] + (planned.TryGetValue(second.Id, out int points) ? points : 0);
            Assert.LessOrEqual(total, System.Math.Max(board.Team.GetOutput(dev, first, board.Board, false),
                board.Team.GetOutput(dev, second, board.Board, false)) * 5);
            Assert.IsTrue(board.ToggleAssignee(dev.Id, first.Id));
            Assert.AreEqual(1, dev.AssignedCount);
            Assert.IsTrue(dev.HasCard(second.Id));
        }

        [Test]
        public void WeeklyForecast_FollowsTheSameAllocationAsTheTurn()
        {
            var company = Company.New(Difficulty.Normal);
            company.Data.team[0].seniority = Seniority.Pleno;
            var def = OfficeContent.ProjectFor(company.Offers[0], company.Cash, Difficulty.Normal, company.BuildTeamDef());
            def.cards = new[]
            {
                new CardDef("A", "Primeira tarefa", "", CardKind.Funcionalidade, 8, 1),
                new CardDef("B", "Segunda tarefa", "", CardKind.Funcionalidade, 2, 1)
            };
            def.risk = new RiskDef(0, 0, 0);
            def.setbackChance = 0;
            var state = new GameState(def);
            state.Begin();
            foreach (var id in new[] { "A", "B" })
            {
                state.TryMove(id, 1);
                state.TryMove(id, 2);
            }
            var owner = state.Team.Members[0];
            Assert.IsEmpty(state.ForecastWeeks());
            Assert.IsTrue(state.ToggleAssignee(owner.Id, "B"));
            Assert.AreEqual(1, state.ForecastWeeks()["B"]);
            Assert.IsTrue(state.ToggleAssignee(owner.Id, "A"));
            Assert.Greater(state.ForecastWeeks()["B"], 1);
            int mayDo = state.PreviewWeeklyWork()["A"];
            state.EndDay();
            Assert.AreEqual(80 - mayDo, state.WorkPointsRemaining(state.Board.Find("A"), 0));
        }

        [Test]
        public void WeeklyStaffing_ReplacesAndClearsOneCardWithoutDiscardingProgress()
        {
            var company = Company.New(Difficulty.Normal);
            company.Data.team[0].seniority = Seniority.Pleno;
            var def = OfficeContent.ProjectFor(company.Offers[0], company.Cash, Difficulty.Normal, company.BuildTeamDef());
            def.cards = new[]
            {
                new CardDef("A", "Tarefa grande", "", CardKind.Funcionalidade, 14, 1),
                new CardDef("B", "Outra tarefa", "", CardKind.Funcionalidade, 14, 1)
            };
            def.risk = new RiskDef(0, 0, 0);
            def.setbackChance = 0;
            def.team.absenceChance = def.team.vacationChance = 0;
            var state = new GameState(def);
            state.Begin();
            foreach (var id in new[] { "A", "B" })
            {
                Assert.IsTrue(state.TryMove(id, 1).Check.Ok);
                Assert.IsTrue(state.TryMove(id, 2).Check.Ok);
            }
            var first = state.Team.Members[0];
            var second = state.Team.Members[1];
            var qa = state.Team.Members[2];
            var a = state.Board.Find("A");
            Assert.IsTrue(state.SetWeeklyAssignee("A", first.Id));
            Assert.IsTrue(state.SetWeeklyAssignee("B", first.Id));
            Assert.IsTrue(state.SetWeeklyAssignee("A", first.Id));
            Assert.IsFalse(state.SetWeeklyAssignee("A", qa.Id));
            state.EndDay();
            int remaining = state.WorkPointsRemaining(a, 0);
            Assert.That(remaining, Is.InRange(1, state.WorkPointsTotal(a, 0) - 1));
            Assert.IsTrue(state.SetWeeklyAssignee("A", second.Id));
            Assert.IsFalse(state.SetWeeklyAssignee("B", second.Id));
            Assert.AreEqual(remaining, state.WorkPointsRemaining(a, 0));
            Assert.IsTrue(second.HasCard("A"));
            Assert.IsTrue(first.HasCard("B"));
            Assert.IsFalse(first.HasCard("A"));
            Assert.IsTrue(state.ClearWeeklyAssignee("A"));

            var restored = new GameState(def);
            restored.Replay(state.Journal);
            Assert.AreEqual(remaining, restored.WorkPointsRemaining(restored.Board.Find("A"), 0));
            Assert.IsEmpty(restored.Team.On(restored.Board.Find("A")));
            Assert.IsTrue(restored.Team.Find(first.Id).HasCard("B"));
            Assert.AreEqual(state.Budget, restored.Budget);
        }

        [Test]
        public void WeeklyContract_FinesOnlyTheUndeliveredValue()
        {
            var offer = new ProjectOffer { value = 20000 };
            var result = new GameResult { Weekly = true, Delivered = 3, TotalCards = 4, Reason = EndReason.OutOfDays };

            var settlement = Contract.Settle(offer, result, 0);

            Assert.AreEqual(15000, settlement.earned);
            Assert.AreEqual(1500, settlement.fine);
        }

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
