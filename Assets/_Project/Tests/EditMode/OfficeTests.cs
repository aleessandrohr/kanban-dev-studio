using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>Escritório da campanha (ADR-0043): propostas, contrato com sinal e multa, empresa e previsão.</summary>
    public class OfficeTests
    {
        static readonly int StartCash = CampaignRules.For(Difficulty.Normal).startCash;

        static ProjectOffer OfferOf(int value) => new ProjectOffer { id = "x", client = "C", projectName = "P", value = value };

        static GameResult ResultOf(int delivered, int total, EndReason reason, int budgetLeft = 0) =>
            new GameResult { Delivered = delivered, TotalCards = total, Reason = reason, BudgetLeft = budgetLeft };

        [Test]
        public void Offers_AreSafeFitAndBold_WithGrowingValue()
        {
            var offers = OfficeContent.OffersFor(0);

            Assert.AreEqual(3, offers.Count);
            Assert.AreEqual(OfferFit.Segura, offers[0].fit);
            Assert.AreEqual(OfferFit.NoTamanho, offers[1].fit);
            Assert.AreEqual(OfferFit.Ambiciosa, offers[2].fit);
            Assert.Less(offers[0].value, offers[1].value);
            Assert.Less(offers[1].value, offers[2].value);
        }

        /// <summary>ADR-0047: a segura quase só paga a folha; a margem cresce com o tipo de proposta.</summary>
        [Test]
        public void Offers_MarginOverPayroll_GrowsFromSafeToBold()
        {
            int payroll = new TeamState(TeamContent.CreateTeam()).DailyCost();
            var offers = OfficeContent.OffersFor(0, 0);

            double Margin(ProjectOffer o) => (double)o.value / OfficeContent.PayrollCost(o, payroll);
            Assert.Less(Margin(offers[0]), 1.25, "A segura paga pouco acima dos salários do prazo.");
            Assert.Less(Margin(offers[0]), Margin(offers[1]));
            Assert.Less(Margin(offers[1]), Margin(offers[2]));
        }

        /// <summary>ADR-0051: o valor sai da folha; a mesma equipe ganhando o dobro recebe propostas do dobro, com o mesmo prazo.</summary>
        [Test]
        public void Offers_FollowThePayroll()
        {
            var team = TeamContent.CreateTeam();
            var paid = TeamContent.CreateTeam();
            foreach (var m in paid.members) m.payPercent = 200;

            var a = OfficeContent.OffersFor(0, 0, Difficulty.Normal, team)[1];
            var b = OfficeContent.OffersFor(0, 0, Difficulty.Normal, paid)[1];

            Assert.AreEqual(2 * a.value, b.value, 50);
            Assert.AreEqual(a.days, b.days);
        }

        [Test]
        public void ProjectFor_RiskGrowsFromSafeToBold()
        {
            var offers = OfficeContent.OffersFor(0);
            var safe = OfficeContent.ProjectFor(offers[0]);
            var fit = OfficeContent.ProjectFor(offers[1]);
            var bold = OfficeContent.ProjectFor(offers[2]);
            var plain = Difficulties.Apply(ProjectTemplates.Create(offers[1].template), Difficulty.Normal);

            Assert.Less(safe.risk.bugChance, fit.risk.bugChance);
            Assert.Less(fit.risk.bugChance, bold.risk.bugChance);
            Assert.Less(safe.risk.delayChance, bold.risk.delayChance);
            Assert.AreEqual(plain.risk.bugChance, fit.risk.bugChance, 1e-9, "A no tamanho fica com o risco da dificuldade.");
        }

        [Test]
        public void Offers_ChangeClientsAfterEachContract()
        {
            Assert.AreNotEqual(OfficeContent.OffersFor(0)[1].client, OfficeContent.OffersFor(1)[1].client);
            Assert.AreNotEqual(OfficeContent.OffersFor(0)[1].id, OfficeContent.OffersFor(1)[1].id);
        }

        [Test]
        public void ProjectFor_UsesTheOfferScope_AndTheCampaignDifficulty()
        {
            var bold = OfficeContent.OffersFor(0)[2];
            var safe = OfficeContent.OffersFor(0)[0];

            var def = OfficeContent.ProjectFor(bold, 0, Difficulty.Dificil);
            var small = OfficeContent.ProjectFor(safe);

            Assert.IsTrue(def.HasTeam);
            Assert.AreEqual(Difficulty.Dificil, def.difficulty, "Os riscos vêm da campanha (ADR-0022).");
            Assert.AreEqual(bold.days, def.totalDays, "O prazo vem da proposta.");
            Assert.AreEqual(6, small.cards.Length, "A proposta segura tem escopo menor.");
            StringAssert.Contains("Universidade Atlas", def.briefing);
        }

        [Test]
        public void CatalogProjects_KeepTheirSectorInBriefingsEventsAndNightmareBugs()
        {
            var academicTerms = new[] { "acadêmic", "aluno", "boletim", "turma", "reitoria", "semestre", "faculdade" };
            var team = Company.New(Difficulty.Pesadelo).BuildTeamDef();
            foreach (int template in Enumerable.Range(ProjectCatalog.Site, ProjectCatalog.Payments - ProjectCatalog.Site + 1))
            {
                var offer = new ProjectOffer
                {
                    client = ProjectCatalog.ClientsOf(template)[0], template = template, stage = 2,
                    fit = OfferFit.Ambiciosa, cards = 10, days = 12, tier = Tiers.Medium,
                    rulesVersion = OfficeContent.CurrentContractRules, weeklyPlanning = true,
                    weeklyFlow = true, projectResults = true, contextualCampaignEvents = true
                };
                foreach (var difficulty in Difficulties.All)
                foreach (var campaignTeam in new[] { team, null })
                {
                    var def = OfficeContent.ProjectFor(offer, difficulty: difficulty, team: campaignTeam);
                    Assert.AreEqual(ProjectCatalog.NameOf(template), def.title);
                    var visibleText = new[] { def.title, def.projectName, def.briefing }
                        .Concat((def.events ?? new EventDef[0]).Concat(def.campaignEvents ?? new EventDef[0]).SelectMany(e =>
                            new[] { e.title, e.description, e.injectCard?.title, e.injectCard?.detail }
                                .Concat(e.options.SelectMany(o => new[] { o.label, o.detail, o.explanation }))))
                        .Concat(def.cards.Concat(def.bugCards ?? new CardDef[0]).SelectMany(card => new[] { card.title, card.detail }));
                    foreach (var text in visibleText.Where(s => !string.IsNullOrEmpty(s)))
                    foreach (var term in academicTerms)
                        StringAssert.DoesNotContain(term, text.ToLowerInvariant(), def.projectName + " · " + text);
                }
            }
        }

        [Test]
        public void Offers_PayMoreWithReputation()
        {
            Assert.Greater(OfficeContent.OffersFor(0, 60)[1].value, OfficeContent.OffersFor(0, 10)[1].value);
        }

        [Test]
        public void Settle_Completed_PaysTheRestWithoutFine()
        {
            var s = Contract.Settle(OfferOf(10000), 12, 12, true);

            Assert.AreEqual(3000, s.deposit);
            Assert.AreEqual(0, s.fine);
            Assert.AreEqual(7000, s.Payment);
            Assert.AreEqual(10000, s.Net);
        }

        [Test]
        public void Settle_NotCompleted_PaysProportionalMinusDepositAndFine()
        {
            var s = Contract.Settle(OfferOf(10000), 6, 12, false);

            Assert.AreEqual(5000, s.earned);
            Assert.AreEqual(3000, s.fine);
            Assert.AreEqual(-1000, s.Payment, "Devolve o sinal que passou do entregue e paga a multa.");
            Assert.AreEqual(2000, s.Net);
        }

        [Test]
        public void Settle_NothingDelivered_ReturnsDepositAndPaysFine()
        {
            var s = Contract.Settle(OfferOf(10000), 0, 12, false);

            Assert.AreEqual(-6000, s.Payment);
            Assert.AreEqual(-3000, s.Net);
        }

        [Test]
        public void Accept_AddsTheDepositAndOpensTheContract()
        {
            var c = new Company();
            var offer = c.Offers[1];
            int purchases = 0; // parte 6: nenhum contrato exige compra

            Assert.IsTrue(c.Accept(offer.id));
            Assert.AreEqual(StartCash + offer.Deposit - purchases, c.Cash);
            Assert.IsTrue(c.HasActive);
            Assert.AreEqual(offer.client, c.Active.client);
            Assert.AreEqual(c.Cash, c.CreateProject().startBudget, "O quadro usa o caixa da empresa como verba.");
        }

        [Test]
        public void Accept_WithActiveContractOrUnknownOffer_Fails()
        {
            var c = new Company();

            Assert.IsFalse(c.Accept("nao-existe"));
            Assert.IsTrue(c.Accept(c.Offers[0].id));
            int cash = c.Cash;
            Assert.IsFalse(c.Accept(c.Offers[1].id), "Um contrato por vez.");
            Assert.AreEqual(cash, c.Cash);
        }

        [Test]
        public void Settle_ClosesTheContractAndRefreshesTheMural()
        {
            var c = new Company();
            var offer = c.Offers[1];
            int purchases = 0; // parte 6: nenhum contrato exige compra
            c.Accept(offer.id);

            int budget = c.Cash;
            var s = c.Settle(ResultOf(12, 12, EndReason.AllDelivered, budgetLeft: budget - 8000));

            Assert.IsTrue(s.completed);
            Assert.AreEqual(8000, s.cost, "Gasto = verba inicial − o que sobrou.");
            Assert.AreEqual(offer.value - 8000, s.Profit);
            Assert.AreEqual(StartCash + offer.value - 8000 - purchases, c.Cash);
            Assert.IsFalse(c.HasActive);
            Assert.AreEqual(1, c.Data.completed);
            Assert.AreSame(s, c.Last);
            Assert.AreNotEqual(offer.id, c.Offers[1].id);
        }

        [Test]
        public void Settle_WithoutContract_DoesNothing()
        {
            var c = new Company();

            Assert.IsNull(c.Settle(ResultOf(1, 1, EndReason.AllDelivered)));
            Assert.AreEqual(StartCash, c.Cash);
        }

        [Test]
        public void Forecast_ReportsCostAndProfit()
        {
            var fit = OfficeContent.OffersFor(0)[1];

            var f = Forecast.Of(fit, StartCash + fit.Deposit, 1);

            Assert.Greater(f.AverageCost, 0);
            Assert.Less(f.AverageProfit, fit.value, "O lucro desconta os salários.");
        }

        [Test]
        public void CompanyData_SurvivesJsonRoundTrip()
        {
            var c = new Company();
            c.Accept(c.Offers[2].id);

            var copy = new Company(JsonUtility.FromJson<CompanyData>(JsonUtility.ToJson(c.Data)));

            Assert.AreEqual(c.Cash, copy.Cash);
            Assert.IsTrue(copy.HasActive);
            Assert.AreEqual(OfferFit.Ambiciosa, copy.Active.fit);
            Assert.IsNull(copy.Last);
        }

        [Test]
        public void Forecast_IsDeterministic_AndSafeOfferFinishes()
        {
            var safe = OfficeContent.OffersFor(0)[0];

            var a = Forecast.Of(safe, 0, 2);
            var b = Forecast.Of(safe, 0, 2);

            Assert.AreEqual(a.AverageDays, b.AverageDays);
            Assert.AreEqual(a.OnTime, b.OnTime);
            Assert.Greater(a.DeliveredRate, 0.9, "A proposta segura cabe no fluxo da equipe.");
        }
    }
}
