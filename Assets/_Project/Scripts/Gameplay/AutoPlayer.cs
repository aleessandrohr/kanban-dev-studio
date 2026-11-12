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
            if (s.HasTeam && StaffOneCard(s)) return true;

            s.EndDay();
            return s.Phase != GamePhase.Result;
        }

        /// <summary>
        /// Modo com equipe: põe uma pessoa livre num cartão parado, da direita para a esquerda, preferindo quem é
        /// da área; sem cartão parado, a pessoa livre ajuda (swarming) um cartão da própria área. Devolve se agiu.
        /// </summary>
        static bool StaffOneCard(GameState s)
        {
            var board = s.Board;
            var team = s.Team;
            for (int i = board.Columns.Count - 1; i >= 0; i--)
            {
                var col = board.Columns[i];
                if (col.Kind != ColumnKind.Work) continue;

                foreach (var card in col.Cards)
                {
                    if (card.Remaining[col.WorkStage] == 0 || team.On(card).Count > 0) continue;

                    var dev = team.Members.Find(d => d.IsFree && team.IsHome(d, col)) ?? team.Members.Find(d => d.IsFree);
                    if (dev != null && s.Assign(dev.Id, card.Id) == AssignResult.Assigned) return true;
                }
            }

            foreach (var dev in team.Members)
            {
                if (!dev.IsFree) continue;

                foreach (var col in board.Columns)
                {
                    if (!team.IsHome(dev, col)) continue;

                    foreach (var card in col.Cards)
                        if (team.On(card).Count == 1 && s.Assign(dev.Id, card.Id) == AssignResult.Assigned) return true;
                }
            }
            return false;
        }

        public static GameResult PlayToEnd(GameState s, int maxSteps = 2000)
        {
            for (int i = 0; i < maxSteps && Step(s); i++) { }
            return s.Result;
        }
    }
}
