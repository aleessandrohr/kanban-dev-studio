using System.Collections.Generic;
using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>Campanha (ADR-0022 a ADR-0027): dificuldade, caixa, falência, ranking e equipe da empresa (sem banco desde a beta.76).</summary>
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
        public void Difficulty_SetsCashAndSalaries()
        {
            var easy = Company.New(Difficulty.Facil);
            var hard = Company.New(Difficulty.Dificil);

            Assert.Greater(easy.Cash, hard.Cash);
            Assert.Less(easy.Payroll, hard.Payroll, "Salários mais caros no Difícil.");
            Assert.IsTrue(easy.Settings.forecastVisible);
            Assert.IsFalse(hard.Settings.forecastVisible, "Previsão oculta no Difícil (ADR-0022).");
            Assert.IsFalse(CampaignRules.For(Difficulty.Normal).forecastVisible, "Previsão só no Fácil (ADR-0047).");
        }

        /// <summary>Beta.76: na campanha o caixa pode ficar negativo no quadro; o acerto do contrato decide a falência.</summary>
        [Test]
        public void CompanyCash_InTheBoard_CanGoNegative_WithoutEnding()
        {
            var c = Accepted();
            var def = c.CreateProject();
            def.events = new EventDef[0];
            def.campaignEvents = null;
            def.startBudget = 100;
            var s = new GameState(def);
            s.UseCompanyCash();
            s.Begin();

            s.EndDay();

            Assert.AreEqual(GamePhase.Playing, s.Phase, "Sem banco, o caixa negativo não encerra o contrato.");
            Assert.Less(s.Budget, 0);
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

        [TestCase(false)]
        [TestCase(true)]
        public void ProjectStars_ComeFromTheClient_NotFromTheMedals(bool skipsStage)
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
            Assert.AreEqual(4, result.Medals.Count);
            Assert.AreEqual(!skipsStage, result.Medals.Single(m => m.Medal == Medal.FluxoPuxado).Earned);
            // ADR-0106: a nota é do cliente. Pular etapa custa a medalha e aparece na retrospectiva, mas não muda a nota.
            Assert.IsNotNull(result.Rating);
            Assert.AreEqual(result.Rating.stars, result.Stars);
            Assert.GreaterOrEqual(result.Stars, 4);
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

            Assert.AreEqual(1, board.Result.Stars, "Nada entregue: a nota do cliente é a mínima.");
            Assert.AreEqual(4, board.Result.Medals.Count);
            Assert.AreEqual(0, board.Result.MedalsEarned);
            Assert.AreEqual(-200 * scope, board.Log.Entries.First(e => e.Kind == LogKind.End).ScoreDelta);
            var settlement = company.Settle(board.Result);
            Assert.AreEqual(ClientRating.ReputationPoints(board.Result), settlement.reputationAfter - settlement.reputationBefore);
            Assert.Less(settlement.reputationAfter, settlement.reputationBefore, "Contrato sem entrega tira reputação.");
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
        public void Settle_NegativeCash_IsBankruptcy()
        {
            var c = Accepted(Difficulty.Normal, 2);

            c.Settle(ResultOf(0, 9, EndReason.OutOfBudget, -5000));

            Assert.IsTrue(c.IsBankrupt, "Caixa negativo no acerto do contrato é falência (beta.76).");
            Assert.IsFalse(c.Accept(c.Offers[0].id), "Empresa falida não aceita contrato.");
        }

        [Test]
        public void Settle_CashBackAboveZero_IsNotBankruptcy()
        {
            var c = Accepted();

            // O quadro terminou no negativo, mas o que o cliente paga por 8 de 9 entregues deixa o caixa em R$ 1.450.
            var offer = c.Data.active;
            int payment = (int)System.Math.Round((double)offer.value * 8 / 9) - offer.Deposit - offer.Fine;
            c.Settle(ResultOf(8, 9, EndReason.OutOfDays, -payment + 1450));

            Assert.IsFalse(c.IsBankrupt);
            Assert.AreEqual(1450, c.Cash);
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

        /// <summary>ADR-0106, etapa 5: o valor da empresa no ranking é o caixa de hoje, num ranking à parte da reputação.</summary>
        [Test]
        public void MarketValue_IsTodaysCash_AndHasItsOwnRanking()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.reputation = 20;

            Assert.AreEqual(c.Cash, c.MarketValue, "A reputação não entra no valor.");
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
            c.Data.cash = 12345;

            var copy = new Company(JsonUtility.FromJson<CompanyData>(JsonUtility.ToJson(c.Data)));

            Assert.AreEqual(Difficulty.Dificil, copy.Data.difficulty);
            Assert.AreEqual(c.Data.team.Count, copy.Data.team.Count);
            Assert.AreEqual(12345, copy.Data.cash);
            Assert.AreEqual(c.Data.competitors.Count, copy.Data.competitors.Count);
        }
    }
}
