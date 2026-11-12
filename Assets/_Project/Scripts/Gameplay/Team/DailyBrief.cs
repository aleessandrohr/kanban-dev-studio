using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    public enum DailyItemKind
    {
        /// <summary>Terminou a etapa: puxar primeiro.</summary>
        ReadyToPull,
        /// <summary>Devia ter terminado ontem e não terminou.</summary>
        Blocked,
        /// <summary>Em trabalho sem ninguém trabalhando hoje.</summary>
        Unstaffed,
        InProgress,
        /// <summary>Fila antes do trabalho (A Fazer): esperando capacidade.</summary>
        Queue
    }

    public class DailyItem
    {
        public DailyItemKind Kind;
        public Card Card;
        public Column Column;
        public string Text;
    }

    public class DailyPerson
    {
        public Developer Developer;
        public Card Card;
        public int StaminaPercent;
        public string Alert;
        public bool IsWarning;
    }

    /// <summary>
    /// A daily no formato Kanban (ADR-0036): percorre o quadro da direita para a esquerda, do que está mais
    /// perto de Pronto até a fila, e mostra quem está livre, cansado ou fora da especialidade.
    /// </summary>
    public class DailyBrief
    {
        public int Day;
        public int Morale;
        public int Cost;
        public readonly List<DailyItem> Items = new List<DailyItem>();
        public readonly List<DailyPerson> People = new List<DailyPerson>();

        public static DailyBrief From(GameState s)
        {
            var brief = new DailyBrief { Day = s.Day, Morale = s.Team.Morale, Cost = s.DailyCost };
            var board = s.Board;
            for (int i = board.Columns.Count - 1; i >= 0; i--)
            {
                var col = board.Columns[i];
                if (col.Kind == ColumnKind.Work) AddWorkItems(brief, s.Team, col);
                else if (IsQueueBeforeWork(board, col) && col.Count > 0) brief.Items.Add(QueueItem(col));
            }
            foreach (var d in s.Team.Members) brief.People.Add(PersonOf(s, d));
            return brief;
        }

        static void AddWorkItems(DailyBrief brief, TeamState team, Column col)
        {
            // Dentro da coluna, também do mais adiantado (pronto) para o que acabou de entrar.
            var ordered = new List<Card>(col.Cards);
            ordered.Sort((a, b) => Rank(a, col).CompareTo(Rank(b, col)));
            foreach (var card in ordered) brief.Items.Add(ItemOf(team, card, col));
        }

        static int Rank(Card card, Column col) => card.Remaining[col.WorkStage] == 0 ? 0 : card.Delayed ? 1 : 2;

        static DailyItem ItemOf(TeamState team, Card card, Column col)
        {
            var item = new DailyItem { Card = card, Column = col };
            int left = card.Remaining[col.WorkStage];
            var working = team.WorkingOn(card);
            if (left == 0)
            {
                item.Kind = DailyItemKind.ReadyToPull;
                item.Text = card.Id + " terminou " + col.Title + ": puxe para a próxima coluna." +
                            (card.WaitingDays > 0 ? " Parado há " + Days(card.WaitingDays) + "." : "");
            }
            else if (working.Count == 0)
            {
                item.Kind = DailyItemKind.Unstaffed;
                item.Text = card.Id + " está em " + col.Title + " sem ninguém hoje: não anda.";
            }
            else if (card.Delayed)
            {
                item.Kind = DailyItemKind.Blocked;
                item.Text = card.Id + " travou ontem em " + col.Title + ": " + Names(working) + " seguem, falta " + Days(left) + ".";
            }
            else
            {
                item.Kind = DailyItemKind.InProgress;
                item.Text = card.Id + " em " + col.Title + " com " + Names(working) + ": falta " + Days(left) + ".";
            }
            return item;
        }

        static DailyItem QueueItem(Column col) => new DailyItem
        {
            Kind = DailyItemKind.Queue,
            Column = col,
            Text = col.Count + " cartão(ões) em " + col.Title + " esperando capacidade."
        };

        static bool IsQueueBeforeWork(Board board, Column col) =>
            col.Index + 1 < board.Columns.Count && board.Columns[col.Index + 1].Kind == ColumnKind.Work && col.Index > 0;

        static DailyPerson PersonOf(GameState s, Developer d)
        {
            var card = d.IsFree ? null : s.Board.Find(d.CardId);
            var p = new DailyPerson { Developer = d, Card = card, StaminaPercent = s.Team.StaminaPercent(d) };
            bool offSkill = card != null && s.Board.Columns[card.ColumnIndex] != s.Team.HomeColumn(d, s.Board);
            if (d.Absent) Set(p, "FALTOU HOJE", true);
            else if (d.Resting) Set(p, "DESCANSANDO", false);
            else if (d.IsExhausted) Set(p, "EXAUSTO · RENDE " + p.StaminaPercent + "%", true);
            else if (d.IsTired) Set(p, "CANSADO · RENDE " + p.StaminaPercent + "%", true);
            else if (card == null) Set(p, "LIVRE", false);
            else if (offSkill) Set(p, "FORA DA ÁREA · 60%", true);
            else Set(p, "", false);
            return p;
        }

        static void Set(DailyPerson p, string alert, bool warning)
        {
            p.Alert = alert;
            p.IsWarning = warning;
        }

        static string Names(List<Developer> devs)
        {
            var names = new List<string>();
            foreach (var d in devs) names.Add(d.Name);
            return string.Join(" e ", names);
        }

        static string Days(int n) => n + (n == 1 ? " dia" : " dias");
    }
}
