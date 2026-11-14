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

        static readonly Regex KeyUse = new Regex("Texts\\.(?:Get|Format|Plural)\\(\\s*\"([a-z0-9_.]+)\"");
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
                if (!literals.Contains(key) && !IsSingularOfUsedKey(key, literals)) unused.Add(key);

            CollectionAssert.IsEmpty(missing, "Chaves usadas no código e ausentes da tabela.");
            CollectionAssert.IsEmpty(unused, "Chaves da tabela que nenhum código usa.");
        }

        [Test]
        public void Plural_UsesTheOneKeyOnlyForOne()
        {
            var previous = Texts.Table;
            Texts.Use(TextTable.Parse("x\t{0} EMPRESAS · {1}\nx.one\t{0} EMPRESA · {1}\ny\t{0} DIAS\n"));
            try
            {
                Assert.AreEqual("1 EMPRESA · A", Texts.Plural("x", 1, "A"));
                Assert.AreEqual("3 EMPRESAS · B", Texts.Plural("x", 3, "B"));
                Assert.AreEqual("0 EMPRESAS · C", Texts.Plural("x", 0, "C"));
                Assert.AreEqual("1 DIAS", Texts.Plural("y", 1), "Sem a chave .one, fica a forma única.");
            }
            finally { Texts.Use(previous); }
        }

        /// <summary><c>key.one</c> é lida por <see cref="Texts.Plural"/> a partir de <c>key</c>.</summary>
        static bool IsSingularOfUsedKey(string key, HashSet<string> literals) =>
            key.EndsWith(".one") && literals.Contains(key.Substring(0, key.Length - 4));
    }
}
