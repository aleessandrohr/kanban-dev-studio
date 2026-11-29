namespace KanbanFactory.Gameplay
{
    public partial class GameState
    {
        /// <summary>
        /// Metade ou mais das colunas com limite de WIP estão cheias (ADR-0106, etapa 7). A trilha do quadro ganha mais
        /// pulso; o sinal é o mesmo que o cabeçalho aquecido mostra em cada coluna.
        /// </summary>
        public bool WipPressure
        {
            get
            {
                int limited = 0, full = 0;
                foreach (var c in Board.Columns)
                {
                    if (!c.HasLimit) continue;
                    limited++;
                    if (c.IsFull) full++;
                }
                return limited > 0 && full * 2 >= limited;
            }
        }
    }
}
