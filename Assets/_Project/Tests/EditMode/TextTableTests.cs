using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>
    /// Central de textos (ADR-0029, ADR-0078): leitura dos arquivos por área, cobertura das chaves usadas no código e
    /// o teste que barra texto de tela escrito direto no código.
    /// </summary>
    public class TextTableTests
    {
        static string ProjectRoot => Path.Combine(Application.dataPath, "_Project");
        static string ScriptsRoot => Path.Combine(ProjectRoot, "Scripts");
        static string LanguageDir => Path.Combine(ProjectRoot, "Resources", "Text", GameText.DefaultLanguage);

        /// <summary>As áreas da central; cada uma é um arquivo.</summary>
        static readonly string[] Areas = { "comum", "menu", "escritorio", "pessoas", "mentor", "quadro", "eventos", "cartoes", "resultado" };

        static readonly Regex KeyUse = new Regex("GameText\\.(?:Get|Format|Plural|Has)\\(\\s*\"([a-z0-9_.]+)\"");
        static readonly Regex Literal = new Regex("\"([a-z0-9_]+(?:\\.[a-z0-9_]+)+)\"");
        /// <summary>Prefixo de chave montada no código, como <c>"pessoas.trait." + Key</c>: as chaves que começam por ele contam como usadas.</summary>
        static readonly Regex DynamicPrefix = new Regex("\"([a-z0-9_]+(?:\\.[a-z0-9_]+)*\\.)\"\\s*\\+");

        static TextTable LoadAll() => GameText.LoadFromDisk(GameText.DefaultLanguage);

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
        public void Merge_JoinsFilesAndReportsKeysRepeatedAcrossThem()
        {
            var t = GameText.Merge(new[] { "a\tum", "b\tdois\na\ttrês" });

            Assert.AreEqual(2, t.Count);
            CollectionAssert.AreEqual(new[] { "a" }, t.Duplicates);
        }

        /// <summary>Uma pasta por língua, um arquivo por área, sem linha quebrada nem chave repetida (nem entre arquivos).</summary>
        [Test]
        public void EveryArea_HasItsFile_AndTheTableIsWellFormed()
        {
            foreach (var area in Areas)
            {
                string file = Path.Combine(LanguageDir, area + ".txt");
                Assert.IsTrue(File.Exists(file), "Falta o arquivo da área " + area);
                var t = TextTable.Parse(File.ReadAllText(file));
                CollectionAssert.IsEmpty(t.Malformed, area + ".txt: linha sem tabulação entre chave e texto.");
            }
            CollectionAssert.AreEquivalent(Areas, Directory.GetFiles(LanguageDir, "*.txt").Select(Path.GetFileNameWithoutExtension),
                "Arquivo de área a mais ou a menos na pasta da língua.");

            var all = LoadAll();
            Assert.Greater(all.Count, 1000);
            CollectionAssert.IsEmpty(all.Duplicates, "Chave repetida na central de textos.");
        }

        /// <summary>Toda chave pedida no código existe na tabela, e toda chave da tabela é usada em algum lugar.</summary>
        [Test]
        public void EveryKeyUsedInCode_ExistsInTheTable_AndNoneIsUnused()
        {
            var t = LoadAll();
            var used = new HashSet<string>();
            var literals = new HashSet<string>();
            var prefixes = new List<string>();
            foreach (var file in Directory.GetFiles(ScriptsRoot, "*.cs", SearchOption.AllDirectories))
            {
                string code = File.ReadAllText(file);
                foreach (Match m in KeyUse.Matches(code)) if (!m.Groups[1].Value.EndsWith(".")) used.Add(m.Groups[1].Value);
                foreach (Match m in Literal.Matches(code)) literals.Add(m.Groups[1].Value);
                foreach (Match m in DynamicPrefix.Matches(code)) prefixes.Add(m.Groups[1].Value);
            }

            var missing = used.Where(k => !t.Has(k)).OrderBy(k => k).ToList();
            var unused = t.Keys.Where(k => !literals.Contains(k) && !IsSingularOfUsedKey(k, literals) && !prefixes.Any(p => k.StartsWith(p))).OrderBy(k => k).ToList();

            CollectionAssert.IsEmpty(missing, "Chaves usadas no código e ausentes da tabela.");
            CollectionAssert.IsEmpty(unused, "Chaves da tabela que nenhum código usa.");
        }

        /// <summary>Cada chave mora no arquivo da área que o prefixo dela diz (as chaves antigas do ADR-0029 têm o próprio prefixo).</summary>
        [Test]
        public void NewKeys_LiveInTheFileOfTheirArea()
        {
            var wrong = new List<string>();
            foreach (var area in Areas)
                foreach (var key in TextTable.Parse(File.ReadAllText(Path.Combine(LanguageDir, area + ".txt"))).Keys)
                {
                    string prefix = key.Substring(0, key.IndexOf('.'));
                    if (Areas.Contains(prefix) && prefix != area) wrong.Add(area + ".txt: " + key);
                }
            CollectionAssert.IsEmpty(wrong);
        }

        [Test]
        public void Plural_UsesTheOneKeyOnlyForOne()
        {
            var previous = GameText.Table;
            string language = GameText.Language;
            GameText.Use(TextTable.Parse("x\t{0} EMPRESAS · {1}\nx.one\t{0} EMPRESA · {1}\ny\t{0} DIAS\n"));
            try
            {
                Assert.AreEqual("1 EMPRESA · A", GameText.Plural("x", 1, "A"));
                Assert.AreEqual("3 EMPRESAS · B", GameText.Plural("x", 3, "B"));
                Assert.AreEqual("0 EMPRESAS · C", GameText.Plural("x", 0, "C"));
                Assert.AreEqual("1 DIAS", GameText.Plural("y", 1), "Sem a chave .one, fica a forma única.");
            }
            finally { GameText.Use(previous, language); }
        }

        [Test]
        public void UnknownLanguage_FallsBackToPortuguese()
        {
            var previous = GameText.Table;
            try
            {
                Texts.Use("xx-YY");
                Assert.AreEqual(GameText.DefaultLanguage, GameText.Language);
                Assert.AreEqual("FECHAR", GameText.Get("common.close"));
            }
            finally { GameText.Use(previous); }
        }

        /// <summary>
        /// Texto de tela novo vai para a central (ADR-0078). O teste lê o código da UI e das regras e falha num literal
        /// com cara de texto (tem espaço, acento ou começa em maiúsculas). Ficam de fora os nomes de objeto da cena
        /// (primeiro argumento de <c>Ui.*</c> e afins), ids, comparações, mensagens de log e as ferramentas de
        /// desenvolvimento.
        /// </summary>
        [Test]
        public void ScreenText_IsNotWrittenInTheCode()
        {
            var found = new List<string>();
            foreach (var file in Directory.GetFiles(ScriptsRoot, "*.cs", SearchOption.AllDirectories))
            {
                string rel = file.Substring(ScriptsRoot.Length + 1).Replace('\\', '/');
                if (ExemptFiles.Contains(rel) || rel.StartsWith("Editor/") || rel.StartsWith("Core/")) continue;
                foreach (var hit in ScreenLiterals(File.ReadAllText(file)))
                    if (!Allowed.Contains(hit.text)) found.Add(rel + ":" + hit.line + "  \"" + hit.text + "\"");
            }
            CollectionAssert.IsEmpty(found, "Texto de tela escrito no código; mova para Resources/Text/" + GameText.DefaultLanguage + "/<área>.txt e use GameText.Get.");
        }

        /// <summary>Ferramentas de desenvolvimento (F2, simulação): não aparecem para o jogador.</summary>
        static readonly HashSet<string> ExemptFiles = new HashSet<string>
        {
            "UI/DevPanel.cs", "Gameplay/Office/DevTools.cs", "Gameplay/Text/GameText.cs", "Gameplay/Text/TextTable.cs"
        };

        /// <summary>Literais que parecem texto mas não são: ids de cartão, fontes, marcação e nomes de objeto.</summary>
        static readonly HashSet<string> Allowed = new HashSet<string>
        {
            "IBMPlexMono-Regular", "IBMPlexMono-Bold", "Label ", "Hint ", "Toggle ", "Decor ", "Zone ", "Person ", "MURAL", "ToolIcon",
            "<color=", "</b></color>", "<size=12>"
        };

        static readonly Regex NameCall = new Regex(
            "(?:\\bUi\\.\\w+|\\b(?:CreateCanvas|Box|MiniBar|Input|Hazard|Prop|Rect|Row|Find\\w*|Card|Load|Board|Office|Line|Purchase|Upgrade|Offer|UpgradeLevel|GameObject|Child|Has|HasTopic|Owns\\w*|Track|Play|Sfx|Sprite|GetSprite|Icon|Aim|Target|Spot))\\(\\s*$");

        static readonly Regex DevLine = new Regex("Debug\\.Log|LogWarning|LogError|throw new|Exception\\(|PlayerPrefs|Resources\\.Load|Shader\\.Find|^\\s*\\[|Obsolete|nameof");

        /// <summary>Literais com cara de texto de tela, com a linha, fora de comentários e dos contextos de nome e log.</summary>
        static IEnumerable<(string text, int line)> ScreenLiterals(string src)
        {
            var code = new StringBuilder();
            int i = 0, line = 1;
            while (i < src.Length)
            {
                char c = src[i];
                char n = i + 1 < src.Length ? src[i + 1] : '\0';
                if (c == '\n') line++;
                if (c == '/' && n == '/')
                {
                    while (i < src.Length && src[i] != '\n') i++;
                    continue;
                }
                if (c == '/' && n == '*')
                {
                    int e = src.IndexOf("*/", i + 2, System.StringComparison.Ordinal);
                    e = e < 0 ? src.Length : e + 2;
                    for (int k = i; k < e; k++) if (src[k] == '\n') line++;
                    i = e;
                    continue;
                }
                if (c == '\'')
                {
                    int e = src.IndexOf('\'', i + (n == '\\' ? 3 : 2));
                    i = e < 0 ? src.Length : e + 1;
                    continue;
                }
                bool verbatim = c == '@' && n == '"' || (c == '$' || c == '@') && (n == '@' || n == '$') && i + 2 < src.Length && src[i + 2] == '"';
                bool interp = c == '$' && n == '"';
                if (c == '"' || interp || verbatim)
                {
                    int start = i + (verbatim ? (c == '@' && n == '"' ? 2 : 3) : interp ? 2 : 1);
                    int j = start, depth = 0;
                    var text = new StringBuilder();
                    while (j < src.Length)
                    {
                        char d = src[j];
                        if (!verbatim && d == '\\') { text.Append(d).Append(src[j + 1]); j += 2; continue; }
                        if (verbatim && d == '"' && j + 1 < src.Length && src[j + 1] == '"') { j += 2; continue; }
                        if ((interp || verbatim && c != '@') && d == '{') { depth++; j++; continue; }
                        if ((interp || verbatim && c != '@') && d == '}') { if (depth > 0) depth--; j++; continue; }
                        if (d == '"' && depth == 0) break;
                        if (d == '"' && depth > 0) { int k = src.IndexOf('"', j + 1); j = k < 0 ? src.Length : k + 1; continue; }
                        if (depth == 0) text.Append(d);
                        j++;
                    }
                    string before = code.ToString();
                    int lineStart = before.LastIndexOf('\n') + 1;
                    string thisLine = before.Substring(lineStart);
                    string tail = before.Length > 160 ? before.Substring(before.Length - 160) : before;
                    string after = j + 1 < src.Length ? src.Substring(j + 1, System.Math.Min(40, src.Length - j - 1)) : "";
                    string s = text.ToString();
                    bool skip = !LooksLikeText(s) || DevLine.IsMatch(thisLine) || NameCall.IsMatch(tail)
                        || Regex.IsMatch(tail, "(?:\\bcase|==|!=)\\s*$") || Regex.IsMatch(after, "^\\s*(?:==|!=)");
                    if (!skip) yield return (s, line);
                    code.Append("\"\"");
                    for (int k = i; k <= j && k < src.Length; k++) if (src[k] == '\n') line++;
                    i = j + 1;
                    continue;
                }
                code.Append(c);
                i++;
            }
        }

        static readonly Regex ObjectName = new Regex("^(Column|Worker|Card|Offers|Bank|ToolsPanel|Layer|Tile|Seat|Desk|Row|Btn|Tab|Line|Dev|Slot|Col|Lane|Step|Cell|Item|Hole|Frame|Avatar|Face|Bar|Mark|Name|Prop|Icon)\\b[ /]");

        /// <summary>Mesmo critério da migração: duas letras seguidas e espaço, acento ou maiúsculas no começo.</summary>
        static bool LooksLikeText(string s)
        {
            if (!Regex.IsMatch(s, "\\p{L}{2}")) return false;
            if (Regex.IsMatch(s, "^[a-z0-9_.\\-/:]+$")) return false;
            if (Regex.IsMatch(s, "^[A-Z][A-Za-z0-9]*$") && !Regex.IsMatch(s, "^[A-ZÀ-Ý]{2,}$")) return false;
            if (Regex.IsMatch(s, "^[A-Z]{2,3}-\\d*$")) return false;
            if (ObjectName.IsMatch(s) || Regex.IsMatch(s, "^[A-Za-z]+(/[A-Za-z* ]+)+$")) return false;
            return Regex.IsMatch(s, "[ À-ÿ]") || Regex.IsMatch(s, "^[A-ZÀ-Ý]{2,}");
        }

        /// <summary><c>key.one</c> é lida por <see cref="GameText.Plural"/> a partir de <c>key</c>.</summary>
        static bool IsSingularOfUsedKey(string key, HashSet<string> literals) =>
            key.EndsWith(".one") && literals.Contains(key.Substring(0, key.Length - 4));
    }
}
