using System;

namespace KanbanFactory.Gameplay
{
    public enum MoveError
    {
        None,
        SameColumn,
        UnknownCard,
        Backward,
        SkippedStage,
        WorkUnfinished,
        WipExceeded,
        CriticalFirst
    }

    /// <summary>Resultado da validação de um movimento: acerto ou erro, com o conceito e a explicação (Q1, Q3).</summary>
    public class MoveCheck
    {
        public bool Ok;
        public MoveError Error;
        public Concept Concept;
        public string Title;
        public string Explanation;

        /// <summary>Soltar o cartão na mesma coluna não conta como acerto nem como erro.</summary>
        public bool IsNeutral => Error == MoveError.SameColumn || Error == MoveError.UnknownCard;
    }

    /// <summary>Regras do Kanban: ordem das colunas, limite de WIP, definição de pronto e efeitos de eventos.</summary>
    public class RuleEngine
    {
        public MoveCheck Validate(Board board, Card card, int to)
        {
            if (card == null || to < 0 || to >= board.Columns.Count)
                return new MoveCheck { Error = MoveError.UnknownCard };

            int from = card.ColumnIndex;
            var src = board.Columns[from];
            var dst = board.Columns[to];

            if (to == from)
                return new MoveCheck { Error = MoveError.SameColumn };

            // Cartão travado por dependência pode voltar uma coluna, para a fila (ADR-0062): libera a vaga sem perder o feito.
            if (to == from - 1 && card.IsBlocked && src.Kind == ColumnKind.Work && dst.Kind == ColumnKind.Queue)
                return Pass(Concept.Impedimentos, "Impedimento devolvido à fila",
                    $"\"{card.Title}\" voltou para {dst.Title} sem perder o que já foi feito. A vaga em {src.Title} ficou livre para a dependência entrar.");

            if (to < from)
                return Fail(MoveError.Backward, Concept.Fluxo, "Coluna errada",
                    $"\"{card.Title}\" já passou por {dst.Title}. No Kanban o trabalho anda da esquerda para a direita; " +
                    $"voltar o cartão esconde o retrabalho. O próximo passo dele é {board.Columns[from + 1 < board.Columns.Count ? from + 1 : from].Title}.");

            if (to > from + 1)
                return Fail(MoveError.SkippedStage, Concept.Fluxo, "Etapa pulada",
                    $"\"{card.Title}\" está em {src.Title} e só pode ir para {board.Columns[from + 1].Title}. " +
                    $"Cada coluna é uma etapa do processo; pular {SkippedNames(board, from, to)} entrega algo que não passou por ela.");

            if (src.Kind == ColumnKind.Work && card.Remaining[src.WorkStage] > 0)
            {
                int left = card.Remaining[src.WorkStage];
                return Fail(MoveError.WorkUnfinished, Concept.DefinicaoDePronto, "Ainda não está pronto",
                    $"Falta{(left > 1 ? "m" : "")} {left} dia{(left > 1 ? "s" : "")} de trabalho em {src.Title}. " +
                    "A política da coluna diz que só avança o cartão terminado. Encerre o dia para a equipe trabalhar nele.");
            }

            if (dst.IsFull)
                return Fail(MoveError.WipExceeded, Concept.LimiteWip, "Limite de WIP estourado",
                    $"{dst.Title} já tem {dst.Count}/{dst.WipLimit} cartões. Termine e puxe um cartão adiante antes de começar outro: " +
                    "pare de começar, comece a terminar.");

            if (src.Kind == ColumnKind.Queue && dst.Kind == ColumnKind.Work && !card.IsCritical)
            {
                var critical = board.CriticalInQueue;
                if (critical != null)
                    return Fail(MoveError.CriticalFirst, Concept.Priorizacao, "Prioridade ignorada",
                        $"\"{critical.Title}\" é crítico e está na fila. Nada entra em {dst.Title} antes dele: " +
                        "um problema em produção passa na frente de qualquer tarefa planejada.");
            }

            // Movimento válido: credita o conceito mais ligado a ele.
            if (dst.Kind == ColumnKind.Done)
                return Pass(Concept.DefinicaoDePronto, "Entregue", $"\"{card.Title}\" passou por todas as etapas e chegou a {dst.Title}.");
            if (src.Kind == ColumnKind.Work)
                return Pass(Concept.DefinicaoDePronto, "Pronto para a próxima etapa", $"\"{card.Title}\" terminou {src.Title} e foi puxado para {dst.Title}.");
            if (dst.HasLimit)
                return Pass(Concept.LimiteWip, "Dentro do limite", $"{dst.Title} agora tem {dst.Count + 1}/{dst.WipLimit} cartões.");
            return Pass(Concept.Fluxo, "Fila abastecida", $"\"{card.Title}\" entrou em {dst.Title}, pronto para ser puxado.");
        }

        static string SkippedNames(Board board, int from, int to)
        {
            var names = "";
            for (int i = from + 1; i < to; i++)
                names += (names.Length > 0 ? " e " : "") + board.Columns[i].Title;
            return names;
        }

        static MoveCheck Fail(MoveError e, Concept c, string title, string text) =>
            new MoveCheck { Ok = false, Error = e, Concept = c, Title = title, Explanation = text };

        static MoveCheck Pass(Concept c, string title, string text) =>
            new MoveCheck { Ok = true, Error = MoveError.None, Concept = c, Title = title, Explanation = text };

        /// <summary>Escolhe o cartão afetado por um evento. Devolve null se não houver cartão adequado (o evento espera).</summary>
        public Card PickTarget(Board board, EventTarget target)
        {
            if (target == EventTarget.None) return null;
            var preferred = target == EventTarget.CardInLastWorkColumn ? board.LastWorkColumn : board.FirstWorkColumn;
            if (preferred != null && preferred.Count > 0) return preferred.Cards[0];
            foreach (var col in board.Columns)
                if (col.Kind == ColumnKind.Work && col.Count > 0) return col.Cards[0];
            return null;
        }

        /// <summary>Aplica o efeito de uma opção de evento no quadro.</summary>
        public void ApplyEffect(Board board, EventDef ev, EventOptionDef opt, Card target)
        {
            switch (opt.effect)
            {
                case EventEffect.AddWorkToTarget:
                    if (target != null)
                    {
                        var col = board.Columns[target.ColumnIndex];
                        if (col.WorkStage >= 0) target.AddWork(col.WorkStage, opt.effectAmount);
                    }
                    break;
                case EventEffect.AddWorkToColumn:
                {
                    int idx = board.IndexOf(opt.columnId);
                    if (idx < 0) break;
                    var col = board.Columns[idx];
                    if (col.WorkStage < 0) break;
                    foreach (var c in col.Cards) c.AddWork(col.WorkStage, opt.effectAmount);
                    break;
                }
                case EventEffect.AddWorkToAllColumns:
                    foreach (var col in board.Columns)
                    {
                        if (col.Kind != ColumnKind.Work) continue;
                        foreach (var c in col.Cards) c.AddWork(col.WorkStage, opt.effectAmount);
                    }
                    break;
                case EventEffect.ReduceWip:
                {
                    int idx = board.IndexOf(opt.columnId);
                    if (idx < 0 || !board.Columns[idx].HasLimit) break;
                    board.Columns[idx].WipLimit = Math.Max(1, board.Columns[idx].WipLimit - opt.effectAmount);
                    break;
                }
                case EventEffect.InjectCard:
                {
                    if (ev.injectCard == null || !ev.injectCard.IsValid || board.Find(ev.injectCard.id) != null) break;
                    int idx = board.IndexOf(opt.columnId);
                    if (idx < 0) idx = 0;
                    board.Add(ev.injectCard, idx, atTop: true);
                    break;
                }
            }
        }

        /// <summary>Estrelas de 1 a 3 pela pontuação. Orçamento esgotado limita a 1 estrela.</summary>
        public static int Stars(PhaseDefinition def, int score, EndReason reason)
        {
            if (reason == EndReason.OutOfBudget) return 1;
            int stars = 1;
            if (score >= def.star2Score) stars++;
            // A terceira estrela exige entregar tudo: prazo estourado fica com no máximo duas.
            if (score >= def.star3Score && reason == EndReason.AllDelivered) stars++;
            return Math.Min(3, stars);
        }
    }
}
