using System.Collections.Generic;
using System.Globalization;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Tabela de textos do jogo (ADR-0029): uma linha por texto, <c>chave&lt;TAB&gt;texto</c>. Linhas vazias e as
    /// que começam com <c>#</c> são ignoradas; <c>\n</c> no texto vira quebra de linha. Chave que falta aparece
    /// como <c>[chave]</c>, para o erro ficar visível na tela e no teste de cobertura.
    /// </summary>
    public sealed class TextTable
    {
        readonly Dictionary<string, string> entries = new Dictionary<string, string>();
        readonly List<string> duplicates = new List<string>();
        readonly List<int> malformed = new List<int>();

        public int Count => entries.Count;
        public IEnumerable<string> Keys => entries.Keys;

        /// <summary>Chaves que apareceram mais de uma vez (vale a última).</summary>
        public IReadOnlyList<string> Duplicates => duplicates;

        /// <summary>Linhas (a partir de 1) sem tabulação entre chave e texto.</summary>
        public IReadOnlyList<int> Malformed => malformed;

        public static TextTable Parse(string text)
        {
            var table = new TextTable();
            if (string.IsNullOrEmpty(text)) return table;

            var lines = text.Replace("\r", "").Split('\n');
            for (int i = 0; i < lines.Length; i++) table.ReadLine(lines[i], i + 1);
            return table;
        }

        public bool Has(string key) => entries.ContainsKey(key);

        public string Get(string key) => entries.TryGetValue(key, out var value) ? value : "[" + key + "]";

        /// <summary>Texto com <c>{0}</c>, <c>{1}</c>… preenchidos (cultura invariante: números como no resto do jogo).</summary>
        public string Format(string key, params object[] args) => string.Format(CultureInfo.InvariantCulture, Get(key), args);

        void ReadLine(string line, int number)
        {
            if (line.Length == 0 || line[0] == '#') return;

            int tab = line.IndexOf('\t');
            if (tab <= 0)
            {
                malformed.Add(number);
                return;
            }

            string key = line.Substring(0, tab).Trim();
            string value = line.Substring(tab + 1).Replace("\\n", "\n");
            if (entries.ContainsKey(key)) duplicates.Add(key);
            entries[key] = value;
        }
    }
}
