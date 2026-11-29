using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Cartão em jogo. O modelo é a fonte da verdade; a UI só lê.</summary>
    public class Card
    {
        internal bool ManualStaffing;
        internal int FurthestColumn;
        public readonly CardDef Def;
        /// <summary>Dias de trabalho que faltam em cada coluna de trabalho.</summary>
        public readonly int[] Remaining;
        /// <summary>Dias somados por eventos e contratempos, em cada coluna de trabalho.</summary>
        public readonly int[] ExtraWork;
        public int ColumnIndex;
        /// <summary>Dia em que entrou na primeira coluna de trabalho (-1 = ainda não começou).</summary>
        public int StartDay = -1;
        /// <summary>Dia em que chegou a Pronto (-1 = não entregue).</summary>
        public int DoneDay = -1;
        /// <summary>Último dia para entregar um cartão crítico (-1 = sem prazo).</summary>
        public int DueDay = -1;
        public bool MissedDue;
        /// <summary>A etapa devia ter terminado hoje e não terminou.</summary>
        public bool Delayed;
        /// <summary>Modo com equipe: pontos acumulados rumo ao próximo dia de trabalho de cada etapa.</summary>
        public readonly int[] Points;
        /// <summary>Modo com equipe: multiplicador da chance de bug na entrega, vindo de quem desenvolveu.</summary>
        public double BugModifier = 1.0;
        internal string BugRiskFactors;
        public string BugFeedback { get; internal set; }
        public string DelayFeedback { get; internal set; }
        /// <summary>Modo com equipe: dias seguidos pronto para puxar e parado (o quadro avisa a partir de 3).</summary>
        public int WaitingDays;
        /// <summary>Desenvolvido com IA por alguém (ADR-0037).</summary>
        public bool AiTouched;
        /// <summary>Travado esperando o cartão de que depende (ADR-0062); null = livre.</summary>
        public string BlockedBy;
        /// <summary>A dependência já foi descoberta (o cartão mostra o aviso daí em diante).</summary>
        public bool DependencyKnown;
        /// <summary>Modo com equipe (ADR-0063): quem já trabalhou no cartão.</summary>
        public readonly List<string> WorkedBy = new List<string>();
        /// <summary>Vezes que o QA reprovou o cartão (ADR-0064), no máximo <see cref="GameState.MaxRejections"/>.</summary>
        public int Rejections;
        /// <summary>Reprovado no QA hoje: volta para Desenvolvimento (ou para o topo da fila) depois do dia de trabalho.</summary>
        public bool ReturnPending;
        /// <summary>Aprovado pelo QA: quanto do defeito o QA achava, em % (0 = não passou pelo QA). O resto ainda pode virar bug.</summary>
        public int QaCatchPercent;

        public Card(CardDef def, int workStages)
        {
            Def = def;
            Remaining = new int[workStages];
            ExtraWork = new int[workStages];
            Points = new int[workStages];
            for (int i = 0; i < workStages; i++)
                Remaining[i] = def.work != null && i < def.work.Length ? Math.Max(0, def.work[i]) : 0;
        }

        public string Id => Def.id;
        public string Title => Def.title;
        public bool IsDelivered => DoneDay >= 0;
        public bool IsCritical => Def.kind == CardKind.Critico;
        public bool IsBlocked => BlockedBy != null;

        /// <summary>Tempo de ciclo em dias (do início do desenvolvimento até Pronto), mínimo 1.</summary>
        public int CycleTime => IsDelivered && StartDay >= 0 ? Math.Max(1, DoneDay - StartDay) : -1;

        /// <summary>Trabalho total da etapa, contando o que eventos e contratempos acrescentaram.</summary>
        public int TotalWork(int stage) => (Def.work != null && stage < Def.work.Length ? Def.work[stage] : 0) + ExtraWork[stage];

        public int WorkDone(int stage) => Math.Max(0, TotalWork(stage) - Remaining[stage]);

        public void AddWork(int stage, int days)
        {
            Remaining[stage] += days;
            ExtraWork[stage] += days;
        }
    }

    public class Column
    {
        public readonly ColumnDef Def;
        public readonly int Index;
        /// <summary>Índice entre as colunas de trabalho (-1 se não for coluna de trabalho).</summary>
        public readonly int WorkStage;
        public readonly List<Card> Cards = new List<Card>();
        public int WipLimit;
        /// <summary>A coluna não trabalha no próximo dia.</summary>
        public bool Stopped;

        /// <summary>Especialidade que rende 100% aqui (só colunas de trabalho).</summary>
        public readonly Skill Area;

        public Column(ColumnDef def, int index, int workStage)
        {
            Def = def;
            Index = index;
            WorkStage = workStage;
            WipLimit = def.wipLimit;
            Area = def.area == ColumnArea.Testing || (def.area == ColumnArea.Auto && workStage > 0) ? Skill.Testing : Skill.Development;
        }

        public bool IsReview => Def.review;

        public string Id => Def.id;
        public string Title => Def.title;
        public ColumnKind Kind => Def.kind;
        public bool HasLimit => WipLimit > 0;
        public int Count => Cards.Count;
        public bool IsFull => HasLimit && Cards.Count >= WipLimit;
    }

    /// <summary>Quadro Kanban: colunas ordenadas e cartões. Não valida regras; isso é papel do RuleEngine.</summary>
    public class Board
    {
        public readonly List<Column> Columns = new List<Column>();
        readonly Dictionary<string, Card> cards = new Dictionary<string, Card>();
        public int WorkStages { get; }

        public Board(ColumnDef[] columns)
        {
            if (columns == null || columns.Length < 2) throw new ArgumentException("O quadro precisa de pelo menos 2 colunas.");
            int stage = 0;
            for (int i = 0; i < columns.Length; i++)
            {
                int ws = columns[i].kind == ColumnKind.Work ? stage++ : -1;
                Columns.Add(new Column(columns[i], i, ws));
            }
            WorkStages = stage;
        }

        public IEnumerable<Card> AllCards => cards.Values;
        public int CardCount => cards.Count;
        public Column First => Columns[0];
        public Column DoneColumn => Columns[Columns.Count - 1];

        public Card Find(string id) => id != null && cards.TryGetValue(id, out var c) ? c : null;

        public int IndexOf(string columnId)
        {
            for (int i = 0; i < Columns.Count; i++)
                if (Columns[i].Id == columnId) return i;
            return -1;
        }

        public Column FirstWorkColumn => Columns.Find(c => c.Kind == ColumnKind.Work);
        public Column LastWorkColumn => Columns.FindLast(c => c.Kind == ColumnKind.Work);

        /// <summary>O quadro tem coluna de Code Review (política "IA só com revisão", ADR-0037).</summary>
        public bool HasReview => Columns.Exists(c => c.Kind == ColumnKind.Work && c.IsReview);

        /// <summary>Primeira coluna de trabalho da área: onde a pessoa livre aparece e recebe cartão.</summary>
        public Column FirstColumnOf(Skill area) => Columns.Find(c => c.Kind == ColumnKind.Work && c.Area == area);

        /// <summary>Cartão crítico ainda na fila; enquanto existir, nada mais entra em trabalho.</summary>
        public Card CriticalInQueue => FindCriticalInQueue(false);

        public Card FindCriticalInQueue(bool skipWaitingDependencies, Func<Card, bool> canStart = null)
        {
            foreach (var col in Columns)
            {
                if (col.Kind != ColumnKind.Queue) continue;
                foreach (var c in col.Cards)
                    if (c.IsCritical && (canStart?.Invoke(c) ?? (!skipWaitingDependencies || !(Find(c.Def.dependsOn) is Card dep) || dep.Remaining[0] == 0)))
                        return c;
            }
            return null;
        }

        public Card Add(CardDef def, int columnIndex, bool atTop = false)
        {
            if (cards.ContainsKey(def.id)) throw new InvalidOperationException("Cartão repetido: " + def.id);
            var card = new Card(def, WorkStages) { ColumnIndex = columnIndex };
            cards.Add(def.id, card);
            if (atTop) Columns[columnIndex].Cards.Insert(0, card);
            else Columns[columnIndex].Cards.Add(card);
            return card;
        }

        /// <summary>Move sem validar (o chamador já validou).</summary>
        /// <summary>Muda a posição do cartão dentro da própria coluna (ADR-0082): a ordem da fila é a prioridade.</summary>
        public bool Reorder(Card card, int index)
        {
            if (card == null) return false;
            var list = Columns[card.ColumnIndex].Cards;
            int from = list.IndexOf(card);
            index = Math.Max(0, Math.Min(list.Count - 1, index));
            if (from < 0 || from == index) return false;
            list.RemoveAt(from);
            list.Insert(index, card);
            return true;
        }

        public void Move(Card card, int toColumn, int index = -1)
        {
            Columns[card.ColumnIndex].Cards.Remove(card);
            if (card.ColumnIndex != toColumn) card.ManualStaffing = false;
            card.ColumnIndex = toColumn;
            var target = Columns[toColumn].Cards;
            target.Insert(index < 0 ? target.Count : Math.Min(index, target.Count), card);
        }

        /// <summary>Move para o topo da coluna, sem validar (reprovado no QA voltando à fila).</summary>
        public void MoveToTop(Card card, int toColumn)
        {
            Columns[card.ColumnIndex].Cards.Remove(card);
            if (card.ColumnIndex != toColumn) card.ManualStaffing = false;
            card.ColumnIndex = toColumn;
            Columns[toColumn].Cards.Insert(0, card);
        }

        public int DeliveredCount
        {
            get
            {
                int n = 0;
                foreach (var c in cards.Values) if (c.IsDelivered) n++;
                return n;
            }
        }

        public bool AllDelivered => cards.Count > 0 && DeliveredCount == cards.Count;

        public double AverageCycleTime
        {
            get
            {
                int n = 0, sum = 0;
                foreach (var c in cards.Values)
                    if (c.IsDelivered) { n++; sum += c.CycleTime; }
                return n == 0 ? 0 : (double)sum / n;
            }
        }
    }
}
