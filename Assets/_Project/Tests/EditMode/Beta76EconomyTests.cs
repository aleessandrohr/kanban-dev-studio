using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>Beta.76: contratos maiores e mais longos com o porte, dinheiro mais apertado.</summary>
    public class Beta76EconomyTests
    {
        static ProjectOffer Offer(int template, int cards, int tier, OfferFit fit) => new ProjectOffer
        {
            id = "teste", client = "CLIENTE", template = template, cards = cards, tier = tier, fit = fit, stage = 5,
            weeklyPlanning = true, weeklyFlow = true, projectResults = true, finePercent = OfficeContent.FinePercent(tier, fit)
        };

        [Test]
        public void BigContracts_ComeInVersions_WithTheirDependenciesInside()
        {
            var def = OfficeContent.ProjectFor(Offer(ProjectCatalog.Payments, 36, Tiers.Giant, OfferFit.Ambiciosa), 0, Difficulty.Normal, new Company().BuildTeamDef());

            Assert.AreEqual(36, def.cards.Length, "A Ambiciosa da Multinacional tem 36 cartões.");
            Assert.AreEqual(def.cards.Length, def.cards.Select(c => c.id).Distinct().Count(), "Sem id repetido.");
            foreach (var c in def.cards.Where(c => !string.IsNullOrEmpty(c.dependsOn)))
                Assert.IsTrue(def.cards.Any(o => o.id == c.dependsOn), c.id + " depende de " + c.dependsOn + ", que não está no contrato.");
            Assert.IsTrue(def.cards.Any(c => c.id.EndsWith("-V4")), "Versões 2 a 4 completam o escopo.");
            Assert.That(def.cards.Max(c => c.complexity), Is.EqualTo(5));
        }

        [Test]
        public void Margin_FollowsTheRisk_AndStaysModest()
        {
            Assert.Less(OfficeContent.WeeklyMarginPercent(OfferFit.Segura), OfficeContent.WeeklyMarginPercent(OfferFit.NoTamanho));
            Assert.Less(OfficeContent.WeeklyMarginPercent(OfferFit.NoTamanho), OfficeContent.WeeklyMarginPercent(OfferFit.Ambiciosa));
            Assert.LessOrEqual(OfficeContent.WeeklyMarginPercent(OfferFit.Ambiciosa), 150, "Beta.76: antes 190%, ficava fácil enriquecer.");
        }

        [Test]
        public void Startup_HasSmallShortContracts()
        {
            var c = Company.New(Difficulty.Normal);
            foreach (var o in c.Offers)
            {
                Assert.That(o.cards, Is.InRange(3, 5), o.client);
                Assert.That(o.plannedWeeks, Is.InRange(2, 6), o.client + ": poucas semanas no começo.");
                Assert.Greater(o.days, o.plannedWeeks, o.client + ": o prazo tem reserva para imprevistos.");
            }
        }

        [Test]
        public void TheMarketExpectsMorePeople_AsTheCompanyGrows()
        {
            for (int t = Tiers.Garage; t < Tiers.Max; t++)
                Assert.LessOrEqual(Tiers.MarketTeam(t).Count, Tiers.MarketTeam(t + 1).Count);
            Assert.Greater(Tiers.MarketTeam(Tiers.Giant).Count, Tiers.MarketTeam(Tiers.Garage).Count);
        }
    }
}
