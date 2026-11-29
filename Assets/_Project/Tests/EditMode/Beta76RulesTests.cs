using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>Beta.76: risco pelo porte, melhorias que se substituem por nível, férias automáticas e o histórico do projeto.</summary>
    public class Beta76RulesTests
    {
        [Test]
        public void Fine_GrowsWithTheTierAndTheRisk()
        {
            for (int t = Tiers.Garage; t < Tiers.Max; t++)
                Assert.LessOrEqual(OfficeContent.FinePercent(t, OfferFit.Ambiciosa), OfficeContent.FinePercent(t + 1, OfferFit.Ambiciosa));
            for (int t = Tiers.Garage; t <= Tiers.Max; t++)
            {
                Assert.Less(OfficeContent.FinePercent(t, OfferFit.Segura), OfficeContent.FinePercent(t, OfferFit.NoTamanho));
                Assert.Less(OfficeContent.FinePercent(t, OfferFit.NoTamanho), OfficeContent.FinePercent(t, OfferFit.Ambiciosa));
            }
            Assert.AreEqual(10, OfficeContent.FinePercent(Tiers.Garage, OfferFit.Segura));
            Assert.AreEqual(40, OfficeContent.FinePercent(Tiers.Giant, OfferFit.Ambiciosa));
        }

        [Test]
        public void Risk_GrowsWithTheTier()
        {
            Assert.AreEqual(80, OfficeContent.TierRiskPercent(Tiers.Garage));
            Assert.AreEqual(130, OfficeContent.TierRiskPercent(Tiers.Giant));
            Assert.AreEqual(100, OfficeContent.TierRiskPercent(-1), "Fora da campanha o porte não muda o risco.");
        }

        [Test]
        public void Startup_NeverGetsAnAuditOrASecurityHotfix()
        {
            var c = Company.New(Difficulty.Pesadelo);
            foreach (var offer in c.Offers)
            {
                var def = OfficeContent.ProjectFor(offer, 0, Difficulty.Pesadelo, c.BuildTeamDef());
                Assert.IsFalse(def.events.Any(e => e.id == "pes-auditoria" || e.id == "pes-hotfix-seguranca"), offer.client);
            }
            Assert.AreEqual(Tiers.Medium, OfficeContent.EventTier("pes-auditoria"));
            Assert.AreEqual(Tiers.Garage, OfficeContent.EventTier("ev-pedido-urgente"));
        }

        [Test]
        public void UpgradeLevel_ReplacesThePreviousOne_InsteadOfStacking()
        {
            Assert.AreEqual(85, Tools.EffectsOf(new[] { Tools.Backup }).delayPercent);
            Assert.AreEqual(60, Tools.EffectsOf(new[] { Tools.Backup, Tools.Pipeline }).delayPercent, "O nível II vale sozinho: 40% menos, não 15% e mais 40%.");
            var top = Tools.EffectsOf(new[] { Tools.Backup, Tools.Pipeline, Tools.Platform });
            Assert.AreEqual(60, top.delayPercent);
            Assert.AreEqual(90, top.bugPercent, "O nível III traz algo a mais.");
            Assert.AreEqual(75, Tools.EffectsOf(new[] { Tools.PullRequest, Tools.Lint }).bugPercent);
            var bugs = Tools.EffectsOf(new[] { Tools.PullRequest, Tools.Lint, Tools.TestKit }).bugPercent;
            Assert.AreEqual(75 * 90 / 100, bugs, "Linhas diferentes continuam somando.");

            var escala = Tools.FindLine("escala");
            Assert.AreEqual(4, escala.Levels.Length);
            var qa = Tools.EffectsOf(new[] { Tools.AutoDev, Tools.AutoQa });
            Assert.IsTrue(qa.autoDev && qa.autoQa && !qa.autoVacation);
            Assert.IsTrue(Tools.EffectsOf(escala.Levels.Select(l => l.Id)).autoVacation);
        }

        [Test]
        public void AutomaticVacation_SendsTheTiredFreePersonNextWeek()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.upgrades.AddRange(Tools.FindLine("escala").Levels.Select(l => l.Id));
            var tired = c.Data.team.First(d => d.skill == Skill.Testing).id;
            c.Data.wellbeing.Add(new DeveloperWellbeing { id = tired, stamina = 30 });
            Assert.IsTrue(c.Accept(c.Offers[0].id));
            var def = c.CreateProject();
            def.events = System.Array.Empty<EventDef>();
            var board = new GameState(def);
            board.Begin();

            var report = board.EndDay();

            var dev = board.Team.Find(tired);
            Assert.Contains(dev, report.VacationBooked, "Energia abaixo de 40 e sem cartão: férias na semana seguinte.");
            Assert.AreEqual(1, report.VacationBooked.Count, "Uma pessoa por semana.");
            board.EndDay();
            Assert.IsTrue(dev.OnVacation);
        }

        [Test]
        public void WithoutTheUpgrade_NobodyGoesOnVacationAlone()
        {
            var c = Company.New(Difficulty.Normal);
            var tired = c.Data.team.First(d => d.skill == Skill.Testing).id;
            c.Data.wellbeing.Add(new DeveloperWellbeing { id = tired, stamina = 30 });
            Assert.IsTrue(c.Accept(c.Offers[0].id));
            var def = c.CreateProject();
            def.events = System.Array.Empty<EventDef>();
            var board = new GameState(def);
            board.Begin();

            Assert.IsEmpty(board.EndDay().VacationBooked);
        }

        [Test]
        public void Settlement_KeepsMedalsConceptsAndWeeklyProgress()
        {
            var c = Company.New(Difficulty.Normal);
            var s = DevTools.PlayContract(c, 0, 4);

            Assert.IsNotEmpty(s.medals, "As medalhas avaliadas vão para o histórico.");
            Assert.IsTrue(s.medals.All(m => !string.IsNullOrEmpty(m.name) && !string.IsNullOrEmpty(m.requirement)));
            Assert.AreEqual(s.days, s.doneByWeek.Count, "Um ponto por semana jogada.");
            for (int i = 1; i < s.doneByWeek.Count; i++) Assert.GreaterOrEqual(s.doneByWeek[i], s.doneByWeek[i - 1]);
            Assert.AreEqual(c.MarketValue, s.valueAfter);
        }
    }
}
