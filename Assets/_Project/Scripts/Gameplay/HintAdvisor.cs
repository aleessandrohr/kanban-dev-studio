namespace KanbanFactory.Gameplay
{
    /// <summary>Dica contextual: olha o quadro e sugere o próximo passo, explicando o conceito por trás.</summary>
    public static class HintAdvisor
    {
        /// <summary>
        /// Modo com equipe (ADR-0062, ADR-0063): cartão travado por dependência, mais cartão começado do que gente
        /// disponível na área, alguém exausto ou infeliz.
        /// </summary>
        static string TeamHint(GameState state)
        {
            var board = state.Board;
            var team = state.Team;

            for (int i = board.Columns.Count - 1; i >= 0; i--)
            {
                var col = board.Columns[i];
                if (col.Kind != ColumnKind.Work) continue;

                int needing = 0;
                foreach (var c in col.Cards)
                {
                    if (c.IsBlocked)
                        return GameText.Format("quadro.hint_advisor.n_esta_travado_esperando_n", c.Title, c.BlockedBy, c.BlockedBy, c.Title, board.Columns[i - 1].Title);
                    if (c.Remaining[col.WorkStage] > 0) needing++;
                }
                int people = team.AvailableIn(col.Area);
                if (needing > people)
                    return GameText.Plural("quadro.hint_advisor.short_staffed", people, col.Title, needing);
            }

            var tired = team.Members.Find(d => d.IsExhausted && d.WorksToday);
            if (tired != null)
                return GameText.Format(state.Def.restInOffice ? "quadro.hint_advisor.tired_office" : "quadro.hint_advisor.n_esta_exausto_e_rende", tired.Name, tired.Name);
            var unhappy = team.Members.Find(d => d.IsUnhappy && d.WorksToday);
            if (unhappy != null)
                return GameText.Format("quadro.hint_advisor.a_moral_de_n_esta", unhappy.Name);
            return null;
        }

        public static string Next(GameState state)
        {
            var board = state.Board;

            if (state.Phase == GamePhase.Event && state.PendingEvent != null)
            {
                switch (state.PendingEvent.Def.concept)
                {
                    case Concept.Impedimentos: return GameText.Get("quadro.hint_advisor.impedimento_no_kanban_o_problema");
                    case Concept.LimiteWip: return GameText.Get("quadro.hint_advisor.limite_de_wip_comecar_mais");
                    case Concept.Priorizacao: return GameText.Get("quadro.hint_advisor.priorizacao_o_urgente_vai_para");
                    default: return GameText.Get("quadro.hint_advisor.leia_as_opcoes_pensando_em");
                }
            }

            if (state.Def.weeklyFlow && state.WorkWaitingForDependency() is Card blocked)
            {
                var required = board.Find(blocked.Def.dependsOn);
                return GameText.Format("quadro.flow.week_dependency", blocked.Title, required.Title, required.Id);
            }
            var critical = state.Def.weeklyFlow ? board.FindCriticalInQueue(true, card => !state.WaitsForDependency(card)) : board.CriticalInQueue;
            if (critical != null)
            {
                var work = board.FirstWorkColumn;
                return work != null && work.IsFull
                    ? GameText.Format("quadro.hint_advisor.n_e_critico_e_nada", critical.Title, work.Title, work.Title)
                    : GameText.Format("quadro.hint_advisor.n_e_critico_puxe_o", critical.Title);
            }

            var staffing = state.HasTeam ? TeamHint(state) : null;
            if (staffing != null) return staffing;

            // 1) Entregar o que já terminou, da direita para a esquerda (puxar libera espaço).
            for (int i = board.Columns.Count - 2; i >= 0; i--)
            {
                var col = board.Columns[i];
                if (col.Kind != ColumnKind.Work) continue;
                var next = board.Columns[i + 1];
                foreach (var c in col.Cards)
                {
                    if (c.Remaining[col.WorkStage] > 0) continue;
                    if (next.IsFull)
                        return GameText.Format("quadro.hint_advisor.n_terminou_n_mas_n", c.Title, col.Title, next.Title, next.Count, next.WipLimit, next.Title);
                    return GameText.Format("quadro.hint_advisor.puxe_n_de_n_para", c.Title, col.Title, next.Title);
                }
            }

            // 2) Começar trabalho novo só se houver vaga no WIP.
            for (int i = 0; i < board.Columns.Count - 1; i++)
            {
                var col = board.Columns[i];
                var next = board.Columns[i + 1];
                if (col.Kind != ColumnKind.Queue || col.Count == 0 || next.Kind != ColumnKind.Work) continue;
                if (!next.IsFull)
                    return GameText.Format("quadro.hint_advisor.n_tem_vaga_n_n", next.Title, next.Count, next.WipLimit, col.Title);
            }

            // 3) Abastecer a fila de A Fazer a partir do Backlog.
            var first = board.Columns[0];
            if (first.Kind == ColumnKind.Queue && first.Count > 0 && board.Columns.Count > 1 && board.Columns[1].Kind == ColumnKind.Queue && board.Columns[1].Count < 2)
                return GameText.Format("quadro.hint_advisor.a_fila_de_n_esta", board.Columns[1].Title, first.Title);

            // 4) Nada a mover: o tempo precisa passar.
            bool anyWork = false;
            foreach (var col in board.Columns)
                if (col.Kind == ColumnKind.Work && col.Count > 0) anyWork = true;
            if (anyWork)
                return GameText.Get("quadro.hint_advisor.nao_ha_movimento_util_agora");

            if (first.Count > 0)
                return GameText.Format("quadro.hint_advisor.leve_um_cartao_do_n", first.Title, board.Columns[1].Title);

            return GameText.Get("quadro.hint_advisor.acompanhe_o_tempo_de_ciclo");
        }
    }
}
