namespace KanbanFactory.Core
{
    /// <summary>
    /// Versão do jogo, exibida no menu e usada pelo build e pelos registros de partida.
    /// </summary>
    public static class GameVersion
    {
        public const string Current = "1.0.1";

        public static string Label => "v" + Current;
    }
}
