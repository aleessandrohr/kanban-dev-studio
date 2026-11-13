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
