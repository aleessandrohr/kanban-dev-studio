using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>Textos em tabela (ADR-0029): leitura do arquivo e cobertura das chaves usadas no código.</summary>
    public class TextTableTests
    {
        static string ProjectRoot => Path.Combine(Application.dataPath, "_Project");
        static string TablePath => Path.Combine(ProjectRoot, "Resources", "Text", Texts.Language + ".txt");

        static readonly Regex KeyUse = new Regex("Texts\\.(?:Get|Format)\\(\\s*\"([a-z0-9_.]+)\"");
        static readonly Regex Literal = new Regex("\"([a-z0-9_]+(?:\\.[a-z0-9_]+)+)\"");

        [Test]
        public void Parse_ReadsKeysEscapesAndSkipsComments()
        {
            var t = TextTable.Parse("# comentário\n\nmenu.title\tKANBAN\\nFACTORY\r\nmenu.seed\tSEMENTE {0}\n");

            Assert.AreEqual(2, t.Count);
            Assert.AreEqual("KANBAN\nFACTORY", t.Get("menu.title"));
            Assert.AreEqual("SEMENTE 2026", t.Format("menu.seed", 2026));
        }

        [Test]
        public void MissingKey_ShowsTheKeyInBrackets()
        {
            Assert.AreEqual("[nao.existe]", TextTable.Parse("a\tb").Get("nao.existe"));
        }

        [Test]
        public void DuplicatesAndLinesWithoutTab_AreReported()
        {
            var t = TextTable.Parse("a\tum\na\tdois\nsem tab\n");

            Assert.AreEqual("dois", t.Get("a"), "Vale a última.");
            CollectionAssert.AreEqual(new[] { "a" }, t.Duplicates);
            CollectionAssert.AreEqual(new[] { 3 }, t.Malformed);
        }

        [Test]
        public void GameTable_IsWellFormed()
        {
            var t = TextTable.Parse(File.ReadAllText(TablePath));

            Assert.Greater(t.Count, 50);
            CollectionAssert.IsEmpty(t.Duplicates, "Chave repetida na tabela.");
            CollectionAssert.IsEmpty(t.Malformed, "Linha sem tabulação entre chave e texto.");
        }

        /// <summary>Toda chave pedida no código existe na tabela, e toda chave da tabela é usada em algum lugar.</summary>
        [Test]
        public void EveryKeyUsedInCode_ExistsInTheTable_AndNoneIsUnused()
        {
            var t = TextTable.Parse(File.ReadAllText(TablePath));
            var used = new HashSet<string>();
            var literals = new HashSet<string>();
            foreach (var file in Directory.GetFiles(Path.Combine(ProjectRoot, "Scripts"), "*.cs", SearchOption.AllDirectories))
            {
                string code = File.ReadAllText(file);
                foreach (Match m in KeyUse.Matches(code)) used.Add(m.Groups[1].Value);
                foreach (Match m in Literal.Matches(code)) literals.Add(m.Groups[1].Value);
            }

            var missing = new List<string>();
            foreach (var key in used)
                if (!t.Has(key)) missing.Add(key);
            var unused = new List<string>();
            foreach (var key in t.Keys)
                if (!literals.Contains(key)) unused.Add(key);

            CollectionAssert.IsEmpty(missing, "Chaves usadas no código e ausentes da tabela.");
            CollectionAssert.IsEmpty(unused, "Chaves da tabela que nenhum código usa.");
        }
    }
}
