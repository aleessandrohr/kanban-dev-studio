using KanbanFactory.Core;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>Opções salvas no aparelho e "apagar meus dados" da política de privacidade (Fase 11).</summary>
    public class OptionsTests
    {
        [TearDown]
        public void Restore()
        {
            OptionsStore.Reset();
            ProgressStore.ResetCache();
            CompanyStore.ResetCache();
        }

        [Test]
        public void Options_SurviveSaveAndLoad()
        {
            var storage = new MemoryStorage();
            var o = new GameOptions { volume = 3, textSpeed = TextSpeed.Instant, reduceMotion = true, skipDaily = true };
            storage.Write(OptionsStore.Key, JsonUtility.ToJson(o));

            var loaded = OptionsStore.Load(storage);

            Assert.AreEqual(3, loaded.volume);
            Assert.AreEqual(TextSpeed.Instant, loaded.textSpeed);
            Assert.IsTrue(loaded.reduceMotion);
            Assert.IsTrue(loaded.skipDaily);
        }

        [Test]
        public void MissingOrBrokenOptions_UseDefaults()
        {
            var storage = new MemoryStorage();
            Assert.AreEqual(7, OptionsStore.Load(storage).volume);

            storage.Write(OptionsStore.Key, "{quebrado");
            Assert.AreEqual(TextSpeed.Normal, OptionsStore.Load(storage).textSpeed);
        }

        [Test]
        public void TextSpeed_InstantShowsEverythingAtOnce()
        {
            Assert.AreEqual(0f, new GameOptions { textSpeed = TextSpeed.Instant }.CharsPerSecond);
            Assert.Greater(new GameOptions { textSpeed = TextSpeed.Normal }.CharsPerSecond, new GameOptions { textSpeed = TextSpeed.Slow }.CharsPerSecond);
            Assert.AreEqual(0.3f, new GameOptions { volume = 3 }.Volume01, 1e-6);
            Assert.AreEqual(1f, new GameOptions { volume = 99 }.Volume01, 1e-6);
        }

        [Test]
        public void EraseAll_RemovesEverythingTheGameSaved()
        {
            var storage = new MemoryStorage();
            storage.Write(ProgressStore.HistoryKey, "h");
            storage.Write(CompanyStore.LegacyKey, "c");
            storage.Write(CompanyStore.SlotKey("e1"), "{}");
            storage.Write(CompanyStore.IndexKey, "e1");
            storage.Write(CompanyStore.LastKey, "e1");
            storage.Write(TutorialStore.Key, "2");
            storage.Write(OptionsStore.Key, "{}");
            SessionArchive.Add(storage, "s1", "{}");
            SessionArchive.Add(storage, "s2", "{}");
            storage.Write("outro-jogo", "fica");

            SavedData.EraseAll(storage);

            foreach (var key in SavedData.Keys) Assert.IsNull(storage.Read(key), key);
            Assert.IsNull(storage.Read(CompanyStore.SlotKey("e1")), "Os saves das empresas também.");
            Assert.IsNull(storage.Read("sessions/s1"));
            Assert.IsNull(storage.Read("sessions/s2"));
            Assert.IsNull(storage.Read(SessionArchive.IndexKey));
            Assert.AreEqual("fica", storage.Read("outro-jogo"), "Só apaga as chaves do jogo.");
        }
    }
}
