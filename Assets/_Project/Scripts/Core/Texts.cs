using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>
    /// Textos das telas, lidos de <c>Resources/Text/pt-BR.txt</c> (ADR-0029). Só pt-BR por enquanto; outra
    /// língua é outro arquivo com as mesmas chaves.
    /// </summary>
    public static class Texts
    {
        public const string Language = "pt-BR";
        public const string ResourcePath = "Text/" + Language;

        static TextTable table;

        public static TextTable Table => table ?? (table = Load());

        public static string Get(string key) => Table.Get(key);

        public static string Format(string key, params object[] args) => Table.Format(key, args);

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

        /// <summary>Troca a tabela (testes).</summary>
        public static void Use(TextTable t) => table = t;

        static TextTable Load()
        {
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null) Debug.LogWarning("[KanbanFactory] Tabela de textos não encontrada: " + ResourcePath);
            return TextTable.Parse(asset != null ? asset.text : "");
        }
    }
}
