namespace KanbanFactory.Core
{
    /// <summary>
    /// Versão do jogo (versionamento semântico). A P2/T3 saiu como 1.0.0; a reformulação é a 2.0.0, em beta até a
    /// validação da Fase 12. O número da pré-versão acompanha a fase do plano. O build copia para o Player Settings.
    /// </summary>
    public static class GameVersion
    {
        public const string Current = "2.0.0-beta.36";

        public static string Label => "v" + Current;
    }
}
