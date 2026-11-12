namespace KanbanFactory.Core
{
    /// <summary>Quantas lições do Tutorial o jogador já concluiu (ADR-0028: no primeiro acesso o menu sugere o Tutorial).</summary>
    public static class TutorialStore
    {
        public const string Key = "tutorial";

        public static int Completed
        {
            get
            {
                string value = Storage.Current.Read(Key);
                return int.TryParse(value, out int n) && n > 0 ? n : 0;
            }
        }

        /// <summary>Marca a lição (índice a partir de 0) como concluída; nunca diminui o progresso.</summary>
        public static void MarkDone(int lesson)
        {
            if (lesson + 1 > Completed) Storage.Current.Write(Key, (lesson + 1).ToString());
        }
    }
}
