namespace KanbanFactory.Core
{
    /// <summary>
    /// Tudo o que o jogo guarda no aparelho (política de privacidade): histórico, empresas da campanha, tutorial,
    /// opções e os registros de partida. Nada sai do aparelho sem o jogador baixar o arquivo.
    /// </summary>
    public static class SavedData
    {
        /// <summary>Chaves fixas; os saves de cada empresa (<c>companies/&lt;id&gt;</c>) e os registros (<c>sessions/&lt;id&gt;</c>) saem pelos índices.</summary>
        public static readonly string[] Keys =
        {
            ProgressStore.HistoryKey, CompanyStore.LegacyKey, CompanyStore.IndexKey, CompanyStore.LastKey, TutorialStore.Key, OptionsStore.Key
        };

        /// <summary>Apaga tudo o que o jogo salvou e esquece o que estava em memória.</summary>
        public static void EraseAll(IStorage storage)
        {
            foreach (var id in CompanyStore.Ids(storage)) storage.Delete(CompanyStore.SlotKey(id));
            foreach (var id in SessionArchive.ReadIndex(storage)) storage.Delete("sessions/" + id);
            storage.Delete(SessionArchive.IndexKey);
            foreach (var key in Keys) storage.Delete(key);

            ProgressStore.ResetCache();
            CompanyStore.ResetCache();
            OptionsStore.Reset();
        }
    }
}
