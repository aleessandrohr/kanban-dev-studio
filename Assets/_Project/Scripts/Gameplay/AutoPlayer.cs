namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Jogador automático que segue as boas práticas. Serve aos testes (a fase é vencível com 3 estrelas)
    /// e ao modo de verificação do build (-autoplay).
    /// </summary>
    public static class AutoPlayer
    {
        /// <summary>Stamina abaixo da qual o modo cuidadoso põe a pessoa para descansar no dia.</summary>
        public const int RestBelow = 30;

        /// <summary>Executa uma ação. Devolve false quando a partida terminou.</summary>
        /// <param name="careful">
        /// Modo da campanha (ADR-0051): cada pessoa fica na própria área quando há cartão parado nela e quem está
        /// quase exausto descansa. O modo padrão continua o mesmo do golden master.
        /// </param>
        public static bool Step(GameState s, bool careful = false)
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
            if (s.HasTeam && careful && MoveToOwnArea(s)) return true;
            if (s.HasTeam && StaffOneCard(s)) return true;

            if (s.HasTeam && careful) RestTheExhausted(s);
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

        public static GameResult PlayToEnd(GameState s, int maxSteps = 2000) => PlayToEnd(s, false, maxSteps);

        public static GameResult PlayToEnd(GameState s, bool careful, int maxSteps = 4000)
        {
            for (int i = 0; i < maxSteps && Step(s, careful); i++) { }
            return s.Result;
        }

        /// <summary>Quem está fora da própria área (ou livre) vai para um cartão parado da área, da direita para a esquerda.</summary>
        static bool MoveToOwnArea(GameState s)
        {
            var board = s.Board;
            var team = s.Team;
            foreach (var dev in team.Members)
            {
                if (!dev.IsFree)
                {
                    var current = board.Find(dev.CardId);
                    if (current != null && IsBusyAtHome(team, dev, current, board)) continue;
                }
                for (int i = board.Columns.Count - 1; i >= 0; i--)
                {
                    var col = board.Columns[i];
                    if (!team.IsHome(dev, col)) continue;

                    foreach (var card in col.Cards)
                        if (card.Remaining[col.WorkStage] > 0 && team.On(card).Count == 0 && s.Assign(dev.Id, card.Id) == AssignResult.Assigned) return true;
                }
            }
            return false;
        }

        static bool IsBusyAtHome(TeamState team, Developer dev, Card card, Board board)
        {
            var col = board.Columns[card.ColumnIndex];
            return team.IsHome(dev, col) && card.Remaining[col.WorkStage] > 0;
        }

        static void RestTheExhausted(GameState s)
        {
            foreach (var d in s.Team.Members)
                if (d.Stamina < RestBelow && !d.Resting && !d.Absent) s.SetRest(d.Id, true);
        }
    }
}
