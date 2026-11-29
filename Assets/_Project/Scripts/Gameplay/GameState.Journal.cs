using System.Collections.Generic;
using System.Globalization;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Diário de jogadas (ADR-0082): cada ação do jogador sobre o quadro vira uma linha. Como as regras são
    /// determinísticas pela semente, refazer o projeto com a mesma semente e repetir o diário devolve o quadro exato.
    /// É assim que o projeto continua depois de ir ao escritório ou fechar o jogo.
    /// </summary>
    public partial class GameState
    {
        readonly List<string> journal = new List<string>();

        /// <summary>As jogadas desde o começo do projeto, na ordem.</summary>
        public IReadOnlyList<string> Journal => journal;

        void Record(params object[] parts)
        {
            var items = new string[parts.Length];
            for (int i = 0; i < parts.Length; i++) items[i] = System.Convert.ToString(parts[i], CultureInfo.InvariantCulture);
            journal.Add(string.Join("|", items));
        }

        /// <summary>Repete as jogadas de um diário sobre este quadro (recém-criado com a mesma definição e semente).</summary>
        public void Replay(IEnumerable<string> entries)
        {
            if (entries == null) return;
            foreach (var e in entries)
            {
                var p = e.Split('|');
                switch (p[0])
                {
                    case "begin": Begin(); break;
                    case "phase-close": ConfirmPhaseDelivery(); break;
                    case "phase-open": OpenNextPhase(); break;
                    case "move": TryMove(p[1], Int(p[2]), p.Length > 3 ? Int(p[3]) : -1); break;
                    case "end": EndDay(); break;
                    case "deadline": ResolveDeadline(p[1] == "1"); break;
                    case "choose": ChooseOption(Int(p[1])); break;
                    case "hint": RequestHint(true); break;
                    case "assign": Assign(p[1], p[2]); break;
                    case "unassign": Unassign(p[1]); break;
                    case "toggle": ToggleAssignee(p[1], p[2]); break;
                    case "weekly-assignee": SetWeeklyAssignee(p[1], p[2]); break;
                    case "weekly-assignee-clear": ClearWeeklyAssignee(p[1]); break;
                    case "auto": SetAutoStaffing(Int(p[1]), p[2] == "1"); break;
                    case "auto-all": UseAutomaticStaffing(); break;
                    case "rest": SetRest(p[1], p[2] == "1"); break;
                    case "vacation": SetVacation(p[1], p[2] == "1"); break;
                    case "order": Reorder(p[1], Int(p[2])); break;
                }
            }
        }

        /// <summary>
        /// Reordena a fila (ADR-0082): no Backlog e no A Fazer, o cartão vai para a posição <paramref name="index"/>. A ordem
        /// é a prioridade, e o primeiro da fila é o que o quadro sugere puxar. Não custa nada nem passa o dia.
        /// </summary>
        public bool Reorder(string cardId, int index)
        {
            Record("order", cardId, index);
            var card = Board.Find(cardId);
            if (!CanAct || card == null || (Board.Columns[card.ColumnIndex].Kind != ColumnKind.Queue && !(Def.weeklyFlow && Board.Columns[card.ColumnIndex].Kind == ColumnKind.Work))) return false;
            if (!Board.Reorder(card, index)) return false;
            Changed?.Invoke();
            return true;
        }

        static int Int(string s) => int.Parse(s, CultureInfo.InvariantCulture);
    }
}
