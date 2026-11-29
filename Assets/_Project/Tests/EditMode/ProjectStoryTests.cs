using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>Beta.71: cada projeto fechado guarda o que aconteceu, para o painel de Projetos.</summary>
    public class ProjectStoryTests
    {
        [Test]
        public void ClosedProject_KeepsPlanScoreDecisionsAndWhoWorked()
        {
            var c = Company.New(Difficulty.Normal);
            DevTools.JumpToTier(c, Tiers.Micro);
            c.Data.completed = 3;
            var settled = DevTools.PlayContract(c, 1, 41);

            Assert.IsNotNull(settled);
            var s = c.Data.history[c.Data.history.Count - 1];
            Assert.AreSame(settled, s);
            Assert.AreEqual((int)OfferFit.NoTamanho, s.fit);
            Assert.Greater(s.plannedWeeks, 0, "Guarda o plano para comparar com o real.");
            Assert.Greater(s.score, 0);
            Assert.AreEqual(c.Data.team.Count, s.people.Count, "Uma linha por pessoa da equipe.");
            Assert.IsTrue(s.people.Exists(p => p.xp > 0), "Quem trabalhou ganhou XP.");
            Assert.IsNotNull(s.events);
            Assert.IsNotEmpty(ProjectStory.Lessons(s), "Todo projeto tem ao menos uma lição.");
        }

        [Test]
        public void Bottleneck_IsTheMiddleColumnWhereCardsPiledUp()
        {
            var r = new GameResult();
            r.FlowColumns.AddRange(new[] { "BACKLOG", "A FAZER", "DEV", "TESTES", "PRONTO" });
            r.FlowQueues.AddRange(new[] { true, true, false, false, false });
            r.Flow.Add(new[] { 6, 1, 1, 0, 0 });
            r.Flow.Add(new[] { 4, 1, 1, 2, 0 });
            r.Flow.Add(new[] { 2, 1, 1, 3, 1 });

            var b = ProjectStory.Bottleneck(r);
            Assert.AreEqual("TESTES", b.column, "Backlog e Pronto não contam: o acúmulo foi em Testes.");
            Assert.AreEqual(17, b.tenths);

            var calm = new GameResult();
            calm.FlowColumns.AddRange(new[] { "BACKLOG", "A FAZER", "DEV", "PRONTO" });
            calm.Flow.Add(new[] { 3, 0, 1, 0 });
            calm.Flow.Add(new[] { 2, 0, 0, 2 });
            Assert.IsNull(ProjectStory.Bottleneck(calm).column, "Menos de um cartão em média não é gargalo.");

            var queued = new GameResult();
            queued.FlowColumns.AddRange(new[] { "BACKLOG", "A FAZER", "DEV", "TESTES", "PRONTO" });
            queued.FlowQueues.AddRange(new[] { true, true, false, false, false });
            queued.Flow.Add(new[] { 3, 3, 1, 0, 0 });
            queued.Flow.Add(new[] { 1, 3, 1, 1, 1 });
            Assert.AreEqual("DEV", ProjectStory.Bottleneck(queued).column, "Fila cheia em A Fazer: o gargalo é o Desenvolvimento.");
        }

        [Test]
        public void Lessons_PutTheFineFirst_AndKeepTwoAtMost()
        {
            var s = new ContractSettlement { completed = false, bottleneck = "TESTES", bugs = 3, clientReviews = 2 };
            var lessons = ProjectStory.Lessons(s);
            Assert.AreEqual(2, lessons.Count);
            Assert.AreEqual(GameText.Get("projects.lesson.fine"), lessons[0]);
            StringAssert.Contains("TESTES", lessons[1]);

            var clean = ProjectStory.Lessons(new ContractSettlement { completed = true, plannedWeeks = 6, days = 6 });
            Assert.AreEqual(GameText.Get("projects.lesson.clean"), clean[0]);
        }
    }
}
