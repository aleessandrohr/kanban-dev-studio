using System;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>
    /// Carrega a central de textos (ADR-0029, ADR-0078): os arquivos de <c>Resources/Text/&lt;língua&gt;/</c>, um por
    /// área, viram a tabela de <see cref="GameText"/>. A tabela é instalada antes da primeira cena, para nenhum texto
    /// de conteúdo ser lido vazio. Trocar de língua instala outra tabela; as telas abertas depois já mostram a nova.
    /// </summary>
    public static class Texts
    {
        /// <summary>Línguas com tabela. Uma língua nova é uma pasta nova com as mesmas chaves.</summary>
        public static readonly string[] Languages = { GameText.DefaultLanguage };

        public static string Language => GameText.Language;

        public static TextTable Table => GameText.Table;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Install() => Use(GameText.DefaultLanguage);

        /// <summary>Instala a tabela da língua; uma língua sem tabela cai no pt-BR.</summary>
        public static void Use(string language)
        {
            if (string.IsNullOrEmpty(language) || Array.IndexOf(Languages, language) < 0) language = GameText.DefaultLanguage;
            GameText.Use(Load(language), language);
        }

        /// <summary>Nome da língua, como a própria tabela dela escreve (chave <c>comum.language.name</c>).</summary>
        public static string NameOf(string language) => language == GameText.Language ? GameText.Get("comum.language.name") : Load(language).Get("comum.language.name");

        static TextTable Load(string language)
        {
            var assets = Resources.LoadAll<TextAsset>("Text/" + language);
            if (assets.Length == 0) Debug.LogWarning("[KanbanFactory] Tabela de textos não encontrada: Text/" + language);
            Array.Sort(assets, (a, b) => string.CompareOrdinal(a.name, b.name));
            var texts = new List<string>();
            foreach (var a in assets) texts.Add(a.text);
            return GameText.Merge(texts);
        }
    }
}
