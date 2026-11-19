using System;
using System.Collections.Generic;
using System.IO;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Central de textos (ADR-0078): todo texto que aparece na tela sai daqui, pela chave <c>area.item</c>. A tabela
    /// vem dos arquivos de <c>Resources/Text/&lt;língua&gt;/</c>, um por área do jogo. No jogo, o <c>Core</c> instala
    /// a tabela antes da primeira cena (<see cref="Use"/>); fora da Unity (testes, simulador), a tabela é lida do
    /// disco na primeira chamada.
    /// </summary>
    public static class GameText
    {
        public const string DefaultLanguage = "pt-BR";

        /// <summary>Pasta das tabelas, a partir da raiz do projeto Unity.</summary>
        public const string FolderInProject = "Assets/_Project/Resources/Text";

        static TextTable table;

        /// <summary>Língua da tabela em uso.</summary>
        public static string Language { get; private set; } = DefaultLanguage;

        public static TextTable Table => table ?? (table = LoadFromDisk(DefaultLanguage));

        public static string Get(string key) => Table.Get(key);

        public static string Format(string key, params object[] args) => Table.Format(key, args);

        public static bool Has(string key) => Table.Has(key);

        /// <summary>
        /// Texto com contagem: usa <c>key.one</c> quando <paramref name="n"/> é 1 e <c>key</c> nos outros casos,
        /// para não escrever "empresa(s)". {0} é a contagem; {1}, {2}… são os demais argumentos.
        /// </summary>
        public static string Plural(string key, int n, params object[] rest)
        {
            var args = new object[rest.Length + 1];
            args[0] = n;
            rest.CopyTo(args, 1);
            string chosen = n == 1 && Table.Has(key + ".one") ? key + ".one" : key;
            return Table.Format(chosen, args);
        }

        /// <summary>Instala uma tabela (o jogo ao iniciar, a troca de língua e os testes).</summary>
        public static void Use(TextTable t, string language = DefaultLanguage)
        {
            table = t;
            Language = language;
        }

        /// <summary>Junta os arquivos de uma língua numa tabela só. Chave repetida entre arquivos é erro (Duplicates).</summary>
        public static TextTable Merge(IEnumerable<string> texts)
        {
            var all = new System.Text.StringBuilder();
            foreach (var t in texts) all.Append(t).Append('\n');
            return TextTable.Parse(all.ToString());
        }

        /// <summary>Lê as tabelas da língua no disco, procurando a pasta do projeto a partir da pasta atual.</summary>
        public static TextTable LoadFromDisk(string language)
        {
            string dir = FindFolder(language);
            if (dir == null) return TextTable.Parse("");
            var files = Directory.GetFiles(dir, "*.txt");
            Array.Sort(files, StringComparer.Ordinal);
            var texts = new List<string>();
            foreach (var f in files) texts.Add(File.ReadAllText(f));
            return Merge(texts);
        }

        /// <summary>Pasta <c>Resources/Text/&lt;língua&gt;</c> do projeto, ou null fora dele (no jogo instalado).</summary>
        public static string FindFolder(string language)
        {
            try
            {
                var dir = new DirectoryInfo(Environment.CurrentDirectory);
                for (int i = 0; dir != null && i < 6; i++, dir = dir.Parent)
                {
                    string candidate = Path.Combine(dir.FullName, FolderInProject, language);
                    if (Directory.Exists(candidate)) return candidate;
                }
            }
            catch (Exception) { }
            return null;
        }
    }
}
