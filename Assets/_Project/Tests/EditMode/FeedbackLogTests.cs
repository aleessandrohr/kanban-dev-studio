using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    public class FeedbackLogTests
    {
        [Test]
        public void Tallies_CountByConceptAndOutcome()
        {
            var log = new FeedbackLog();
            log.Add(new LogEntry { Kind = LogKind.Move, HasConcept = true, Concept = Concept.LimiteWip, Outcome = OutcomeKind.Correct });
            log.Add(new LogEntry { Kind = LogKind.Error, HasConcept = true, Concept = Concept.LimiteWip, Outcome = OutcomeKind.Wrong });
            log.Add(new LogEntry { Kind = LogKind.Event, HasConcept = true, Concept = Concept.Priorizacao, Outcome = OutcomeKind.Partial });
            log.Add(new LogEntry { Kind = LogKind.Hint, Message = "dica" });

            var wip = log.Tally(Concept.LimiteWip);
            Assert.AreEqual(1, wip.Correct);
            Assert.AreEqual(1, wip.Wrong);
            Assert.AreEqual(0.5, wip.Ratio, 1e-6);
            Assert.AreEqual(1, log.Tally(Concept.Priorizacao).Partial);
            Assert.AreEqual(-1, log.Tally(Concept.Impedimentos).Ratio);
            Assert.AreEqual(1, log.HintsUsed);
            Assert.AreEqual(1, log.Errors);
            Assert.AreEqual(1, log.ValidMoves);
        }

        [Test]
        public void Json_ContainsSummaryAndEscapedLog()
        {
            var s = new GameState(Phase1Content.Create());
            s.Begin();
            s.TryMove("KF-01", 2); // erro: pula etapa
            s.RequestHint();
            var json = s.Log.ToJson(s.BuildResult(), "teste", "2026-10-28T20:00:00Z");

            StringAssert.StartsWith("{", json);
            StringAssert.EndsWith("}", json);
            StringAssert.Contains("\"schema\":\"kanban-factory/session-v5\"", json);
            StringAssert.Contains("\"hints_used\":1", json);
            StringAssert.Contains("\"errors\":1", json);
            StringAssert.Contains("\"concept\":\"fluxo\"", json);
            StringAssert.Contains("\\\"Login de alunos e professores\\\"", json, "Aspas do texto escapadas");
        }

        [Test]
        public void Json_RecordsVersionAndMode_OnlyWhenGiven()
        {
            var s = new GameState(Phase1Content.Create());
            s.Begin();

            var plain = s.Log.ToJson(s.BuildResult(), "t", "2026-11-13T00:00:00Z");
            var tagged = s.Log.ToJson(s.BuildResult(), "t", "2026-11-13T00:00:00Z", "2.0.0-beta.12", "equipe");

            StringAssert.DoesNotContain("game_version", plain, "Sem versão o JSON fica igual ao do golden master.");
            StringAssert.DoesNotContain("\"mode\"", plain);
            StringAssert.Contains("\"game_version\":\"2.0.0-beta.12\"", tagged);
            StringAssert.Contains("\"mode\":\"equipe\"", tagged);
        }

        [Test]
        public void JsonWriter_SeparatesFieldsAndArrays()
        {
            var w = new JsonWriter();
            w.Begin();
            w.Field("a", 1);
            w.BeginArray("b");
            w.BeginObject(); w.Field("x", "1"); w.EndObject();
            w.BeginObject(); w.Field("x", "2"); w.Field("y", 2.5); w.EndObject();
            w.EndArray();
            w.Field("c", "fim\nlinha");
            w.End();
            Assert.AreEqual("{\"a\":1,\"b\":[{\"x\":\"1\"},{\"x\":\"2\",\"y\":2.5}],\"c\":\"fim\\nlinha\"}", w.ToString());
        }
    }
}
