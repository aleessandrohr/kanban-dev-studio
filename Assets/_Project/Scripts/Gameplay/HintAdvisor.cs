namespace KanbanFactory.Gameplay
{
    /// <summary>Dica contextual: olha o quadro e sugere o próximo passo, explicando o conceito por trás.</summary>
    public static class HintAdvisor
    {
        /// <summary>Modo com equipe: cartão em trabalho sem ninguém, ou gargalo em Testes com gente livre (ADR-0031).</summary>
        static string TeamHint(GameState state)
        {
            var board = state.Board;
            var team = state.Team;
            var free = team.Members.Find(d => d.IsFree);

            for (int i = board.Columns.Count - 1; i >= 0; i--)
            {
                var col = board.Columns[i];
                if (col.Kind != ColumnKind.Work) continue;

                foreach (var c in col.Cards)
                {
                    if (c.Remaining[col.WorkStage] == 0 || team.On(c).Count > 0) continue;

                    return free != null
                        ? $"\"{c.Title}\" está em {col.Title} sem ninguém. Clique em {free.Name} e depois no cartão: trabalho começado sem gente só vira fila."
                        : $"\"{c.Title}\" está em {col.Title} sem ninguém e a equipe toda está ocupada. Não comece mais do que a equipe consegue fazer.";
                }
            }

            var test = board.LastWorkColumn;
            if (free != null && test != null && test.IsFull && team.HomeColumn(free, board) != test)
                return $"{test.Title} está cheio e {free.Name} está livre. Em vez de começar outro cartão, ajude a terminar o que já está em {test.Title}.";
            return null;
        }

        public static string Next(GameState state)
        {
            var board = state.Board;

            if (state.Phase == GamePhase.Event && state.PendingEvent != null)
            {
                switch (state.PendingEvent.Def.concept)
                {
                    case Concept.Impedimentos: return "Impedimento: no Kanban o problema fica visível e a equipe trata a causa. Esconder custa mais depois.";
                    case Concept.LimiteWip: return "Limite de WIP: começar mais tarefas não acelera a entrega. Use o quadro para negociar prioridades.";
                    case Concept.Priorizacao: return "Priorização: o urgente vai para o topo da fila e é puxado quando abrir vaga, sem furar o WIP.";
                    default: return "Leia as opções pensando em fluxo contínuo e trabalho visível.";
                }
            }

            var critical = board.CriticalInQueue;
            if (critical != null)
            {
                var work = board.FirstWorkColumn;
                return work != null && work.IsFull
                    ? $"\"{critical.Title}\" é crítico e nada entra em {work.Title} antes dele. Libere uma vaga em {work.Title} ainda hoje."
                    : $"\"{critical.Title}\" é crítico: puxe-o para o trabalho antes de qualquer outro cartão.";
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
                        return $"\"{c.Title}\" terminou {col.Title}, mas {next.Title} está no limite ({next.Count}/{next.WipLimit}). Libere {next.Title} primeiro.";
                    return $"Puxe \"{c.Title}\" de {col.Title} para {next.Title}: o trabalho dele nesta etapa acabou.";
                }
            }

            // 2) Começar trabalho novo só se houver vaga no WIP.
            for (int i = 0; i < board.Columns.Count - 1; i++)
            {
                var col = board.Columns[i];
                var next = board.Columns[i + 1];
                if (col.Kind != ColumnKind.Queue || col.Count == 0 || next.Kind != ColumnKind.Work) continue;
                if (!next.IsFull)
                    return $"{next.Title} tem vaga ({next.Count}/{next.WipLimit}). Puxe o primeiro cartão de {col.Title}.";
            }

            // 3) Abastecer a fila de A Fazer a partir do Backlog.
            var first = board.Columns[0];
            if (first.Kind == ColumnKind.Queue && first.Count > 0 && board.Columns.Count > 1 && board.Columns[1].Kind == ColumnKind.Queue && board.Columns[1].Count < 2)
                return $"A fila de {board.Columns[1].Title} está curta. Leve um cartão do {first.Title} para lá; ele não pode pular direto para o trabalho.";

            // 4) Nada a mover: o tempo precisa passar.
            bool anyWork = false;
            foreach (var col in board.Columns)
                if (col.Kind == ColumnKind.Work && col.Count > 0) anyWork = true;
            if (anyWork)
                return "Não há movimento útil agora. Encerre o dia para a equipe avançar nos cartões em andamento.";

            if (first.Count > 0)
                return $"Leve um cartão do {first.Title} para {board.Columns[1].Title} e depois para o trabalho, uma coluna por vez.";

            return "Acompanhe o tempo de ciclo no painel: quanto menos cartões parados, mais rápido cada um é entregue.";
        }
    }
}
