namespace KanbanFactory.Core
{
    /// <summary>
    /// Tudo o que o jogo guarda no aparelho (política de privacidade): histórico, campanha, tutorial, opções e os
    /// registros de partida. Nada sai do aparelho sem o jogador baixar o arquivo.
    /// </summary>
    public static class SavedData
    {
        public static readonly string[] Keys =
        {
            ProgressStore.HistoryKey, CompanyStore.CompanyKey, TutorialStore.Key, OptionsStore.Key
        };

        /// <summary>Apaga tudo o que o jogo salvou e esquece o que estava em memória.</summary>
        public static void EraseAll(IStorage storage)
        {
            foreach (var id in SessionArchive.ReadIndex(storage)) storage.Delete("sessions/" + id);
            storage.Delete(SessionArchive.IndexKey);
            foreach (var key in Keys) storage.Delete(key);

            ProgressStore.ResetCache();
            CompanyStore.ResetCache();
            OptionsStore.Reset();
        }
    }
}
