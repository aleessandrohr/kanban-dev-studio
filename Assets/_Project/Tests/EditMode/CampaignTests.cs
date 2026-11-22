using System.Collections.Generic;
using System.Linq;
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

            Assert.AreEqual(0, c.ReputationPoints);
            c.Data.reputation = CampaignRules.StartReputation;
            Assert.AreEqual(before, c.CreditLimit);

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
            def.startBudget = 100;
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

        [TestCase(false, 3)]
        [TestCase(true, 2)]
        public void ProjectStars_RequireAllFourMedalsForThreeStars(bool skipsStage, int stars)
        {
            var company = Company.New(Difficulty.Normal);
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            var def = company.CreateProject();
            def.totalDays = 20;
            def.risk = null;
            def.team.absenceChance = 0;
            def.setbackChance = def.clientReviewChance = 0;
            def.events = System.Array.Empty<EventDef>();
            var board = new GameState(def);
            board.Begin();
            if (skipsStage) board.TryMove(board.Board.Columns[0].Cards[0].Id, 2);

            var result = AutoPlayer.PlayToEnd(board, true);
            Assert.AreEqual(EndReason.AllDelivered, result.Reason);
            Assert.That(result.Score, Is.GreaterThanOrEqualTo(180 * result.ContractCards));
            Assert.AreEqual(4, result.Medals.Count);
            Assert.AreEqual(!skipsStage, result.Medals.Single(m => m.Medal == Medal.FluxoPuxado).Earned);
            Assert.AreEqual(stars, result.Stars);
        }

        [Test]
        public void UnacceptedContractCards_AreDebitedBeforeReputation()
        {
            var company = Company.New(Difficulty.Normal);
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            var board = company.ResumeProject();
            board.Begin();
            int scope = board.Def.cards.Length;
            while (board.Phase != GamePhase.Result)
            {
                if (board.PendingEvent != null) board.ChooseOption(0);
                else if (board.Phase == GamePhase.DeadlineReview) board.ResolveDeadline(false);
                else board.EndDay();
            }

            Assert.AreEqual(0, board.Result.Stars);
            Assert.AreEqual(4, board.Result.Medals.Count);
            Assert.AreEqual(0, board.Result.MedalsEarned);
            Assert.AreEqual(-200 * scope, board.Log.Entries.First(e => e.Kind == LogKind.End).ScoreDelta);
            var settlement = company.Settle(board.Result, board.Credit);
            Assert.AreEqual(board.Result.Score, settlement.reputationAfter - settlement.reputationBefore);
        }

        [Test]
        public void Settle_CompletedRaisesReputation_FailedLowersIt()
        {
            var good = Accepted();
            var delivered = ResultOf(9, 9, EndReason.AllDelivered, good.Data.projectBudget, 3);
            delivered.ContractCards = delivered.ContractDelivered = 9;
            delivered.Score = 1800;
            good.Settle(delivered);
            var bad = Accepted();
            var failed = ResultOf(3, 9, EndReason.OutOfDays, bad.Data.projectBudget);
            failed.Score = -1200;
            var settled = bad.Settle(failed);

            Assert.AreEqual(1800, good.ReputationPoints);
            Assert.AreEqual(1800, good.Ranking.Find(e => e.IsPlayer).Reputation);
            Assert.AreEqual(-1200, bad.ReputationPoints);
            Assert.AreEqual(-1200, settled.reputationAfter - settled.reputationBefore);
            Assert.AreEqual(0, bad.Data.reputation);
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

            // O que 8 de 9 entregues pagam, menos sinal e multa, deixa o caixa em −R$ 1.450.
            var offer = c.Data.active;
            int payment = (int)System.Math.Round((double)offer.value * 8 / 9) - offer.Deposit - offer.Fine;
            c.Settle(ResultOf(8, 9, EndReason.OutOfDays, -payment - 1450));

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
            Assert.AreEqual(0, c.ReputationPoints);
            Ranking.EvolveCampaign(c.Data.competitors, 1, 3);
            Assert.Greater(c.Data.competitors[0].reputation, before);
        }

        [Test]
        public void CampaignRivals_CanBeCaughtWithoutReachingGiantFirst()
        {
            var c = Company.New(Difficulty.Normal);
            var rivals = c.Data.competitors;
            int leaderStart = rivals[0].reputation;
            for (int k = 1; k <= 7; k++)
            {
                Ranking.EvolveCampaign(rivals, k, 8);
                DevTools.AddReputation(c, 2500);
            }

            Assert.Greater(rivals[0].reputation, leaderStart);
            Assert.Greater(rivals[0].reputation, 100);
            Assert.Greater(c.Position, 1, "Uma sequência curta ainda não alcança os líderes.");
            for (int k = 8; k <= 15; k++)
            {
                Ranking.EvolveCampaign(rivals, k, 8);
                DevTools.AddReputation(c, 2500);
            }
            Assert.AreEqual(1, c.Position);
            Assert.Less(c.Tier, Tiers.Giant);
        }

        /// <summary>ADR-0048: valor de mercado = caixa − dívida + R$ 1.250 × reputação (ADR-0079), num ranking à parte.</summary>
        [Test]
        public void MarketValue_IsCashMinusDebtPlusReputation_AndHasItsOwnRanking()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.debt = 2000;

            Assert.AreEqual(c.Cash - 2000 + Ranking.ValuePerReputation * c.Data.reputation, c.MarketValue);
            var byValue = c.RankingBy(RankingKind.MarketValue);
            for (int i = 1; i < byValue.Count; i++) Assert.GreaterOrEqual(byValue[i - 1].Value, byValue[i].Value);

            c.Data.cash = 10_000_000;
            Assert.AreEqual(1, c.ValuePosition, "Caixa grande lidera o valor de mercado.");
            Assert.AreEqual(c.Ranking.Count, c.Position, "A reputação continua sendo outro ranking.");
        }

        [Test]
        public void Evolve_TopCompetitorsGrowSlower_AndValuesGrow()
        {
            var list = new List<Competitor> { new Competitor("A", 80, 100000), new Competitor("B", 20, 100000) };
            int topGain = 0, lowGain = 0;
            for (int k = 1; k <= 10; k++)
            {
                int a = list[0].reputation, b = list[1].reputation;
                Ranking.Evolve(list, k);
                topGain += list[0].reputation - a;
                lowGain += list[1].reputation - b;
            }

            Assert.Less(topGain, lowGain);
            Assert.Greater(list[0].value, 100000);
        }

        [Test]
        public void OldSave_GetsTheNewCompetitors_EvolvedByItsContracts()
        {
            var data = new CompanyData { completed = 2, competitors = new List<Competitor> { new Competitor { name = "FÁBRICA DE BITS", reputation = 50 } } };

            var c = new Company(data);

            Assert.AreEqual(Ranking.Start().Count, c.Data.competitors.Count);
            Assert.IsTrue(c.Data.competitors.TrueForAll(x => x.value > 0));
            Assert.Greater(c.Data.competitors[0].reputation, Ranking.Start()[0].reputation, "Já evoluído pelos 2 contratos.");
            Assert.IsFalse(Ranking.Upgrade(c.Data.competitors, 2), "Não troca de novo.");
        }

        [Test]
        public void Hire_PaysAWeekOfSalary_AndJoinsTheTeam()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.IsTrue(c.HasFreeSeat, "A garagem tem uma mesa livre (ADR-0057).");
            var candidate = c.Candidates[0];
            Assert.IsFalse(c.Hire(candidate.id), "Sem vaga aberta no RH (ADR-0058), não há candidatos.");
            Assert.IsTrue(c.OpenVacancy());
            int cash = c.Cash;

            Assert.IsTrue(c.Hire(candidate.id));

            Assert.AreEqual(cash - Hiring.HireCost(candidate, c.Settings), c.Cash);
            Assert.AreEqual(4, c.Data.team.Count);
            Assert.IsFalse(c.Candidates.Exists(d => d.id == candidate.id), "Contratado sai da lista.");
            Assert.AreEqual(4, c.BuildTeamDef().members.Length, "O próximo quadro já vem com a pessoa nova.");
        }

        [Test]
        public void Fire_KeepsAtLeastOnePerSkill()
        {
            var c = Company.New(Difficulty.Normal);

            Assert.IsTrue(c.Fire("beto"));
            Assert.IsFalse(c.Fire("duda"), "Sobraria ninguém em Testes.");
        }

        [Test]
        public void Promote_NeedsExperience()
        {
            var c = Company.New(Difficulty.Normal);
            var beto = c.Data.team.Find(d => d.id == "beto");

            Assert.IsFalse(c.Promote("beto"));
            beto.xp = Hiring.XpToPromote(Seniority.Junior);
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
            c.OpenVacancy();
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
