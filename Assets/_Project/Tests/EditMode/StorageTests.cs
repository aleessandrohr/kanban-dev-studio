using System.IO;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace KanbanFactory.Tests
{
    public class StorageTests
    {
        static MatchSummary Match(int score) => new MatchSummary { mode = "classico", difficulty = "normal", score = score, endReason = "AllDelivered" };

        [Test]
        public void History_SurvivesSaveAndLoad()
        {
            var storage = new MemoryStorage();
            var history = new History();
            history.Record(Match(1234));

            ProgressStore.Save(storage, history);
            var loaded = ProgressStore.Load(storage);

            Assert.AreEqual(1, loaded.Matches.Count);
            Assert.AreEqual(1234, loaded.Matches[0].score);
            Assert.IsTrue(loaded.IsUnlocked("primeira_partida"));
        }

        [Test]
        public void MissingHistory_LoadsEmpty()
        {
            var loaded = ProgressStore.Load(new MemoryStorage());

            Assert.AreEqual(0, loaded.Matches.Count);
            Assert.AreEqual(0, loaded.UnlockedCount);
        }

        [Test]
        public void HistoryOfAnotherVersion_IsIgnored()
        {
            var storage = new MemoryStorage();
            storage.Write(ProgressStore.HistoryKey, "{\"version\":\"kanban-factory/history-v0\",\"matches\":[{\"score\":5}]}");

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("outra versão"));
            var loaded = ProgressStore.Load(storage);

            Assert.AreEqual(0, loaded.Matches.Count);
        }

        [Test]
        public void CorruptHistory_IsIgnored()
        {
            var storage = new MemoryStorage();
            storage.Write(ProgressStore.HistoryKey, "{ isto não é json");

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("corrompido"));
            var loaded = ProgressStore.Load(storage);

            Assert.AreEqual(0, loaded.Matches.Count);
        }

        [Test]
        public void SessionArchive_KeepsOnlyTheMostRecent()
        {
            var storage = new MemoryStorage();

            for (int i = 0; i < 25; i++) SessionArchive.Add(storage, "s" + i, "{}");

            var ids = SessionArchive.ReadIndex(storage);
            Assert.AreEqual(SessionArchive.MaxSessions, ids.Count);
            Assert.AreEqual("s5", ids[0]);
            Assert.IsNull(storage.Read("sessions/s4"), "O registro mais antigo é apagado.");
            Assert.IsNotNull(storage.Read("sessions/s24"));
        }

        [Test]
        public void FileStorage_WritesReadsAndDeletes()
        {
            string root = Path.Combine(Path.GetTempPath(), "kanban-factory-tests-" + System.Guid.NewGuid().ToString("N"));
            var storage = new FileStorage(root);

            try
            {
                Assert.IsTrue(storage.Write("sessions/abc", "{\"ok\":1}"));
                Assert.AreEqual("{\"ok\":1}", storage.Read("sessions/abc"));
                storage.Delete("sessions/abc");
                Assert.IsNull(storage.Read("sessions/abc"));
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
