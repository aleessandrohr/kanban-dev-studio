using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    public class HistoryTests
    {
        static MatchSummary Match(int score, int stars = 1, bool allDelivered = false, int errors = 0, string difficulty = "normal", int hints = 0)
        {
            return new MatchSummary
            {
                mode = "classico",
                difficulty = difficulty,
                score = score,
                stars = stars,
                errors = errors,
                hintsUsed = hints,
                endReason = allDelivered ? EndReason.AllDelivered.ToString() : EndReason.OutOfDays.ToString()
            };
        }

        static MatchSummary PlayedMatch(Difficulty difficulty)
        {
            var def = Difficulties.Apply(Phase1Content.Create(), difficulty);
            def.seed = 7;
            var state = new GameState(def);
            return MatchSummary.From(AutoPlayer.PlayToEnd(state), "classico", "2026-01-01 00:00");
        }

        [Test]
        public void Summary_CopiesTheResultOfARealMatch()
        {
            var def = Difficulties.Apply(Phase1Content.Create(), Difficulty.Normal);
            def.seed = 7;
            var state = new GameState(def);
            var result = AutoPlayer.PlayToEnd(state);

            var s = MatchSummary.From(result, "classico", "2026-01-01 00:00");

            Assert.AreEqual(result.Score, s.score);
            Assert.AreEqual(result.Stars, s.stars);
            Assert.AreEqual("normal", s.difficulty);
            Assert.AreEqual(result.Reason.ToString(), s.endReason);
            Assert.AreEqual(Concepts.All.Length, s.concepts.Count);
        }

        [Test]
        public void Record_KeepsOnlyTheMostRecentMatches()
        {
            var h = new History();

            for (int i = 0; i < History.MaxMatches + 5; i++) h.Record(Match(i));

            Assert.AreEqual(History.MaxMatches, h.Matches.Count);
            Assert.AreEqual(5, h.Matches[0].score, "As mais antigas saem primeiro.");
        }

        [Test]
        public void FirstMatch_UnlocksFirstProject_OnlyOnce()
        {
            var h = new History();

            var first = h.Record(Match(100));
            var second = h.Record(Match(200));

            Assert.IsTrue(first.Any(a => a.Id == "primeira_partida"));
            Assert.IsFalse(second.Any(a => a.Id == "primeira_partida"));
            Assert.IsTrue(h.IsUnlocked("primeira_partida"));
        }

        [Test]
        public void CleanFlow_NeedsEverythingDelivered_AndNoErrors()
        {
            var h = new History();

            Assert.IsFalse(h.Record(Match(100, allDelivered: true, errors: 1)).Any(a => a.Id == "fluxo_limpo"));
            Assert.IsFalse(h.Record(Match(100, allDelivered: false, errors: 0)).Any(a => a.Id == "fluxo_limpo"));
            Assert.IsTrue(h.Record(Match(100, allDelivered: true, errors: 0)).Any(a => a.Id == "fluxo_limpo"));
        }

        [Test]
        public void NoHints_NeedsThreeStars_WithoutAnyHint()
        {
            var h = new History();

            Assert.IsFalse(h.Record(Match(3000, stars: 3, hints: 1)).Any(a => a.Id == "sem_dica"));
            Assert.IsTrue(h.Record(Match(3000, stars: 3, hints: 0)).Any(a => a.Id == "sem_dica"));
        }

        [Test]
        public void StartingOverBetter_ComparesWithThePreviousMatchOfTheSameDifficulty()
        {
            var h = new History();
            h.Record(Match(1000, difficulty: "normal"));
            h.Record(Match(5000, difficulty: "dificil"));

            var worse = h.Record(Match(900, difficulty: "normal"));
            var better = h.Record(Match(1200, difficulty: "normal"));

            Assert.IsFalse(worse.Any(a => a.Id == "recomecar_melhor"));
            Assert.IsTrue(better.Any(a => a.Id == "recomecar_melhor"));
        }

        [Test]
        public void HardThreeStars_CountsOnlyOnHard()
        {
            var h = new History();

            Assert.IsFalse(h.Record(Match(3000, stars: 3, difficulty: "normal")).Any(a => a.Id == "dificil"));
            Assert.IsTrue(h.Record(Match(3000, stars: 3, difficulty: "dificil")).Any(a => a.Id == "dificil"));
        }

        [Test]
        public void Mastery_NeedsEveryConceptWithoutMistakes()
        {
            var h = new History();
            var perfect = PlayedMatch(Difficulty.Normal);
            foreach (var c in perfect.concepts)
            {
                c.correct = 1;
                c.partial = 0;
                c.wrong = 0;
            }
            var almost = PlayedMatch(Difficulty.Normal);
            foreach (var c in almost.concepts) c.correct = 1;
            almost.concepts[0].wrong = 1;

            Assert.IsFalse(h.Record(almost).Any(a => a.Id == "dominio"));
            Assert.IsTrue(h.Record(perfect).Any(a => a.Id == "dominio"));
        }

        [Test]
        public void Persistence_UnlocksOnTheTenthMatch()
        {
            var h = new History();

            for (int i = 0; i < 9; i++) Assert.IsFalse(h.Record(Match(i)).Any(a => a.Id == "persistente"));

            Assert.IsTrue(h.Record(Match(9)).Any(a => a.Id == "persistente"));
        }

        [Test]
        public void ConceptTotals_SumTheLastMatches()
        {
            var h = new History();
            var a = Match(1);
            a.concepts.Add(new ConceptScore { concept = Concepts.Code(Concept.LimiteWip), correct = 2, wrong = 1 });
            var b = Match(2);
            b.concepts.Add(new ConceptScore { concept = Concepts.Code(Concept.LimiteWip), correct = 3 });
            h.Record(a);
            h.Record(b);

            var wip = h.GetConceptTotals(10).Single(t => t.concept == Concepts.Code(Concept.LimiteWip));

            Assert.AreEqual(5, wip.correct);
            Assert.AreEqual(1, wip.wrong);
            Assert.AreEqual(Concepts.All.Length, h.GetConceptTotals(10).Count);
        }

        [Test]
        public void EveryAchievement_HasIdNameAndCriterion()
        {
            Assert.AreEqual(Achievements.All.Length, Achievements.All.Select(a => a.Id).Distinct().Count(), "Ids repetidos.");
            foreach (var a in Achievements.All)
            {
                Assert.IsNotEmpty(a.Name);
                Assert.IsNotEmpty(a.Criterion);
                Assert.AreSame(a, Achievements.Find(a.Id));
            }
        }
    }
}
