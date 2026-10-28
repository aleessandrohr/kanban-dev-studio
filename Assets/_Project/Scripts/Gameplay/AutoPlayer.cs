namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Jogador automático que segue as boas práticas. Serve aos testes (a fase é vencível com 3 estrelas)
    /// e ao modo de verificação do build (-autoplay).
    /// </summary>
    public static class AutoPlayer
    {
        /// <summary>Executa uma ação. Devolve false quando a partida terminou.</summary>
        public static bool Step(GameState s)
        {
            if (s.Phase == GamePhase.Briefing) { s.Begin(); return true; }
            if (s.Phase == GamePhase.Result) return false;
            if (s.Phase == GamePhase.Event)
            {
                var opts = s.PendingEvent.Def.options;
                int pick = 0;
                for (int i = 0; i < opts.Length; i++)
                    if (opts[i].outcome == OutcomeKind.Correct) { pick = i; break; }
                s.ChooseOption(pick);
                return true;
            }

            var board = s.Board;
            // Da direita para a esquerda: puxar libera espaço para quem vem atrás.
            for (int i = board.Columns.Count - 2; i >= 0; i--)
            {
                var col = board.Columns[i];
                for (int k = 0; k < col.Cards.Count; k++)
                {
                    var card = col.Cards[k];
                    if (!s.Preview(card.Id, i + 1).Ok) continue;
                    // Não abastecer demais a fila: A Fazer com até 3 cartões.
                    if (col.Kind == ColumnKind.Queue && board.Columns[i + 1].Kind == ColumnKind.Queue && board.Columns[i + 1].Count >= 3) continue;
                    s.TryMove(card.Id, i + 1);
                    return true;
                }
            }
            s.EndDay();
            return s.Phase != GamePhase.Result;
        }

        public static GameResult PlayToEnd(GameState s, int maxSteps = 2000)
        {
            for (int i = 0; i < maxSteps && Step(s); i++) { }
            return s.Result;
        }
    }
}
