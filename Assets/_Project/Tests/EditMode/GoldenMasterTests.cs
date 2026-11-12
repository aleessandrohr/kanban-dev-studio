using System.IO;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>
    /// O modo clássico tem que continuar jogando igual: cada cenário de <see cref="GoldenScenarios"/>
    /// precisa gerar exatamente o JSON gravado. Mudança de regra intencional regrava os arquivos com
    /// <c>dotnet run --project Tools/Simulator -- write</c> e explica o motivo no commit.
    /// </summary>
    public class GoldenMasterTests
    {
        static string GoldenDir => Path.Combine(Directory.GetCurrentDirectory(), "Assets", "_Project", "Tests", "EditMode", "Golden");

        static GoldenScenarios.Scenario[] Cases => new System.Collections.Generic.List<GoldenScenarios.Scenario>(GoldenScenarios.All()).ToArray();

        [TestCaseSource(nameof(Cases))]
        public void ClassicMode_PlaysExactlyLikeTheGoldenMaster(GoldenScenarios.Scenario scenario)
        {
            string path = Path.Combine(GoldenDir, scenario.Name + ".json");
            Assert.IsTrue(File.Exists(path), "Arquivo de referência ausente: " + path);

            string expected = File.ReadAllText(path);
            string actual = GoldenScenarios.Play(scenario);

            Assert.AreEqual(expected, actual, "A partida " + scenario.Name + " mudou.");
        }

        [Test]
        public void SameSeed_PlaysTheSameGameTwice()
        {
            var scenario = new GoldenScenarios.Scenario { Name = "repeat", Difficulty = Difficulty.Pesadelo, Seed = 99, Scripted = true };

            Assert.AreEqual(GoldenScenarios.Play(scenario), GoldenScenarios.Play(scenario));
        }
    }
}
