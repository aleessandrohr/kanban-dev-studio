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
        public void Forget()
        {
            CompanyStore.ResetCache();
            Storage.Use(null);
        }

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
        public void LegacySingleSave_IsPreservedWithoutMigration()
        {
            const string key = "company";
            string previous = JsonUtility.ToJson(Company.New(Difficulty.Pesadelo).Data);
            storage.Write(key, previous);

            Assert.IsFalse(CompanyStore.HasCampaign);
            Assert.IsTrue(CompanyStore.HasPreviousCampaign);
            Assert.IsEmpty(CompanyStore.Ids(storage));
            Assert.AreEqual(previous, storage.Read(key));
        }

        [Test]
        public void IncompatibleSlot_FallsBackToTheLatestValidCompany()
        {
            var valid = CompanyStore.StartNew("Válida", Difficulty.Normal);
            var old = CompanyStore.StartNew("Antiga", Difficulty.Normal);
            old.Data.version = CompanyData.CurrentVersion - 1;
            CompanyStore.Save();
            CompanyStore.ResetCache();

            Assert.AreEqual(valid.Data.id, CompanyStore.LastId(storage));
            Assert.AreEqual(valid.Data.id, CompanyStore.Current.Data.id);
            Assert.IsNotNull(storage.Read(CompanyStore.SlotKey(old.Data.id)));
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
