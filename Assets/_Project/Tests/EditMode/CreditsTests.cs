using System;
using System.Collections.Generic;
using System.IO;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    public class CreditsTests
    {
        static string LicensesPath => Path.Combine(Directory.GetCurrentDirectory(), "docs", "LICENSES.md");

        /// <summary>Nome de cada asset da tabela de LICENSES.md: primeira coluna, até " (" ou " —".</summary>
        static List<string> LicensedAssets()
        {
            var names = new List<string>();
            foreach (var line in File.ReadAllLines(LicensesPath))
            {
                if (!line.StartsWith("| ") || line.StartsWith("| Asset") || line.StartsWith("|---")) continue;

                string cell = line.Split('|')[1].Trim();
                int cut = cell.Length;
                foreach (var stop in new[] { " (", " —" })
                {
                    int i = cell.IndexOf(stop, StringComparison.Ordinal);
                    if (i >= 0 && i < cut) cut = i;
                }
                names.Add(cell.Substring(0, cut));
            }
            return names;
        }

        [Test]
        public void EveryLicensedAsset_AppearsInTheCredits()
        {
            var assets = LicensedAssets();
            string credits = CreditsContent.AllText;

            Assert.IsNotEmpty(assets, "A tabela de LICENSES.md não foi lida.");
            foreach (var asset in assets)
                Assert.IsTrue(credits.IndexOf(asset, StringComparison.OrdinalIgnoreCase) >= 0, "Falta nos créditos: " + asset);
        }

        [Test]
        public void Credits_HighlightTheDeveloper_WithoutAcademicSections()
        {
            StringAssert.Contains(CreditsContent.DevName, CreditsContent.AllText);
            Assert.IsFalse(CreditsContent.AllText.Contains("GameES"));
            Assert.IsFalse(CreditsContent.AllText.Contains("MEEGA+"));
        }
    }
}
