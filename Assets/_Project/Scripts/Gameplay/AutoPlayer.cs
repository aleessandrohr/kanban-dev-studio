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
            // Escala manual na campanha (ADR-0068): o jogador automático joga com a escala automática.
            s.UseAutomaticStaffing();
            if (s.Phase == GamePhase.Briefing) { s.Begin(); return true; }
            if (s.Phase == GamePhase.Result) return false;
            if (s.Phase == GamePhase.DeadlineReview) return s.ResolveDeadline(false);
            if (s.Phase == GamePhase.PhaseAccepted) return s.ConfirmPhaseDelivery();
            if (s.Phase == GamePhase.BetweenPhases) return s.OpenNextPhase();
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
            if (s.Def.weeklyFlow && s.WorkWaitingForDependency() is Card waiting)
            {
                s.TryMove(waiting.Id, board.FirstWorkColumn.Index - 1);
                return true;
            }
            // Da direita para a esquerda: puxar libera espaço para quem vem atrás.
            for (int i = board.Columns.Count - 2; i >= 0; i--)
            {
                var col = board.Columns[i];
                for (int k = 0; k < col.Cards.Count; k++)
                {
                    var card = col.Cards[k];
                    if (!s.Preview(card.Id, i + 1).Ok) continue;
                    // Travado por dependência só volta ao trabalho depois de destravar.
                    if (card.IsBlocked && board.Columns[i + 1].Kind == ColumnKind.Work) continue;
                    // Não abastecer demais a fila: A Fazer com até 3 cartões.
                    if (col.Kind == ColumnKind.Queue && board.Columns[i + 1].Kind == ColumnKind.Queue && board.Columns[i + 1].Count >= 3
                        && (!s.Def.weeklyFlow || s.WaitsForDependency(card) || HasRunnableQueueCard(s, board.Columns[i + 1]))) continue;
                    s.TryMove(card.Id, i + 1);
                    return true;
                }
            }
            // A equipe se escala sozinha (ADR-0062); o jogador automático só devolve à fila o travado que segura a vaga.
            if (s.HasTeam && ReturnBlocked(s)) return true;

            if (s.HasTeam && careful) RestTheExhausted(s);
            s.EndDay();
            return s.Phase != GamePhase.Result;
        }

        static bool HasRunnableQueueCard(GameState s, Column queue)
        {
            foreach (var card in queue.Cards)
                if (!s.WaitsForDependency(card)) return true;
            return false;
        }

        /// <summary>Coluna de trabalho cheia com cartão travado: ele volta para a fila e libera a vaga para a dependência.</summary>
        static bool ReturnBlocked(GameState s)
        {
            foreach (var col in s.Board.Columns)
            {
                if (col.Kind != ColumnKind.Work || !col.IsFull) continue;

                foreach (var card in col.Cards)
                    if (card.IsBlocked && s.Preview(card.Id, col.Index - 1).Ok)
                    {
                        s.TryMove(card.Id, col.Index - 1);
                        return true;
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

        static void RestTheExhausted(GameState s)
        {
            if (s.UsesWeeklyAvailability)
            {
                if (s.Team.Members.Exists(d => d.OnVacation || d.VacationStartsIn > 0)) return;
                Developer candidate = null;
                foreach (var d in s.Team.Members)
                    if (d.NeedsVacation && d.Stamina < 48 && (candidate == null || d.Stamina < candidate.Stamina))
                        candidate = d;

                if (candidate != null) s.SetVacation(candidate.Id, true);
                return;
            }

            foreach (var d in s.Team.Members)
                if (d.Stamina < RestBelow && d.WorksToday) s.SetRest(d.Id, true);
        }
    }
}
