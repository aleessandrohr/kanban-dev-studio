using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>Vários saves, um por empresa (ADR-0045): JOGAR abre o último, CARREGAR escolhe outro.</summary>
    public class SavesTests
    {
        MemoryStorage storage;

        [SetUp]
        public void UseMemoryStorage()
        {
            storage = new MemoryStorage();
            Storage.Use(storage);
            CompanyStore.ResetCache();
        }

        [TearDown]
        public void Forget() => CompanyStore.ResetCache();

        [Test]
        public void CleanName_UppercasesTrimsAndLimits()
        {
            Assert.AreEqual("FLUXO SOFTWARE", Company.CleanName("  fluxo   software "));
            Assert.AreEqual(Company.DefaultName, Company.CleanName("   "));
            Assert.AreEqual(Company.DefaultName, Company.CleanName(null));
            Assert.LessOrEqual(Company.CleanName(new string('a', 40)).Length, Company.MaxNameLength);
        }

        [Test]
        public void NewCampaign_KeepsNameAndDifficulty_AndBecomesTheLastSave()
        {
            var c = CompanyStore.StartNew("pixel e cia", Difficulty.Dificil);

            Assert.AreEqual("PIXEL E CIA", c.Data.name);
            Assert.AreEqual(Difficulty.Dificil, c.Data.difficulty);
            Assert.IsTrue(CompanyStore.HasCampaign);
            Assert.AreEqual(c.Data.id, CompanyStore.LastId(storage));
            Assert.AreEqual("PIXEL E CIA", CompanyStore.Current.Ranking.Find(e => e.IsPlayer).Name, "O nome vai para o ranking.");
        }

        [Test]
        public void SeveralCompanies_AreListedMostRecentFirst_AndOpenSwitchesTheCurrent()
        {
            var a = CompanyStore.StartNew("A", Difficulty.Facil);
            var b = CompanyStore.StartNew("B", Difficulty.Normal);

            var list = CompanyStore.List(storage);
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual("B", list[0].name);

            CompanyStore.Open(a.Data.id);
            Assert.AreEqual("A", CompanyStore.Current.Data.name);
            Assert.AreEqual(a.Data.id, CompanyStore.LastId(storage), "Abrir marca como o último.");

            CompanyStore.Current.Data.cash = 123;
            CompanyStore.Save();
            CompanyStore.ResetCache();
            Assert.AreEqual(123, CompanyStore.Current.Data.cash, "JOGAR depois reabre a mesma empresa.");
            Assert.AreEqual(Difficulty.Normal, CompanyStore.Load(storage, b.Data.id).Data.difficulty, "A outra continua salva.");
        }

        [Test]
        public void Delete_RemovesTheSave_AndFallsBackToTheMostRecent()
        {
            var a = CompanyStore.StartNew("A", Difficulty.Facil);
            var b = CompanyStore.StartNew("B", Difficulty.Normal);

            CompanyStore.Delete(storage, b.Data.id);

            Assert.IsNull(storage.Read(CompanyStore.SlotKey(b.Data.id)));
            Assert.AreEqual(a.Data.id, CompanyStore.LastId(storage));
            Assert.AreEqual("A", CompanyStore.Current.Data.name);

            CompanyStore.Delete(storage, a.Data.id);
            Assert.IsFalse(CompanyStore.HasCampaign);
        }

        [Test]
        public void LegacySingleSave_IsMigratedToTheFirstSlot()
        {
            var old = Company.New(Difficulty.Pesadelo);
            old.Data.cash = 777;
            storage.Write(CompanyStore.LegacyKey, JsonUtility.ToJson(old.Data));

            Assert.IsTrue(CompanyStore.HasCampaign);
            var c = CompanyStore.Current;

            Assert.AreEqual(777, c.Data.cash);
            Assert.AreEqual(Difficulty.Pesadelo, c.Data.difficulty);
            Assert.IsFalse(string.IsNullOrEmpty(c.Data.id));
            Assert.IsNull(storage.Read(CompanyStore.LegacyKey), "O save antigo sai depois de migrar.");
        }

        [Test]
        public void RenamedGame_BringsTheSavesFromTheOldFolder_Once()
        {
            string baseDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "kds-migra-" + System.Guid.NewGuid().ToString("N"));
            string newRoot = System.IO.Path.Combine(baseDir, "aleessandrohr", "Kanban Dev Studio");
            string oldRoot = Storage.LegacyRoot(newRoot);
            try
            {
                var old = new FileStorage(oldRoot);
                old.Write(CompanyStore.IndexKey, "e1");
                old.Write(CompanyStore.SlotKey("e1"), "{}");
                old.Write(ProgressStore.HistoryKey, "h");

                Assert.AreEqual(3, FileStorage.MigrateFrom(oldRoot, newRoot));
                var now = new FileStorage(newRoot);
                Assert.AreEqual("{}", now.Read(CompanyStore.SlotKey("e1")));
                Assert.AreEqual("h", now.Read(ProgressStore.HistoryKey));
                Assert.AreEqual("h", old.Read(ProgressStore.HistoryKey), "A pasta antiga fica como cópia de segurança.");

                now.Write(ProgressStore.HistoryKey, "novo");
                Assert.AreEqual(0, FileStorage.MigrateFrom(oldRoot, newRoot), "Com saves na pasta nova, não copia de novo.");
                Assert.AreEqual("novo", now.Read(ProgressStore.HistoryKey));
            }
            finally
            {
                if (System.IO.Directory.Exists(baseDir)) System.IO.Directory.Delete(baseDir, true);
            }
        }

        [Test]
        public void BrokenSlot_IsSkipped()
        {
            var a = CompanyStore.StartNew("A", Difficulty.Facil);
            storage.Write(CompanyStore.SlotKey(a.Data.id), "{quebrado");

            Assert.AreEqual(0, CompanyStore.List(storage).Count);
        }
    }
}
