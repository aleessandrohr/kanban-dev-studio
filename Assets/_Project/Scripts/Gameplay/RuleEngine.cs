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
        CriticalFirst,
        DependencyPending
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
        public MoveCheck Validate(Board board, Card card, int to, bool checkDependencies = false, Func<Card, bool> canStart = null)
        {
            if (card == null || to < 0 || to >= board.Columns.Count)
                return new MoveCheck { Error = MoveError.UnknownCard };

            int from = card.ColumnIndex;
            var src = board.Columns[from];
            var dst = board.Columns[to];

            if (to == from)
                return new MoveCheck { Error = MoveError.SameColumn };

            if (to < from && canStart != null && !card.IsDelivered && src.Kind != ColumnKind.Done
                && (to == from - 1 || (src.Kind == ColumnKind.Work && dst.Kind == ColumnKind.Queue && to == board.FirstWorkColumn.Index - 1 && !canStart(card))))
            {
                if (dst.IsFull) return WipFailure(dst);
                return Pass(Concept.Fluxo, GameText.Get("quadro.flow.returned"), GameText.Format("quadro.flow.returned_to", card.Title, dst.Title));
            }

            // Cartão travado por dependência pode voltar uma coluna, para a fila (ADR-0062): libera a vaga sem perder o feito.
            if (to == from - 1 && card.IsBlocked && src.Kind == ColumnKind.Work && dst.Kind == ColumnKind.Queue)
                return Pass(Concept.Impedimentos, GameText.Get("quadro.rule_engine.impedimento_devolvido_a_fila"),
                    GameText.Format("quadro.rule_engine.n_voltou_para_n_sem", card.Title, dst.Title, src.Title));

            if (to < from)
                return Fail(MoveError.Backward, Concept.Fluxo, GameText.Get("quadro.rule_engine.coluna_errada"),
                    (GameText.Format("quadro.rule_engine.n_ja_passou_por_n", card.Title, dst.Title) + " ") +
                    GameText.Format("quadro.rule_engine.voltar_o_cartao_esconde_o", board.Columns[from + 1 < board.Columns.Count ? from + 1 : from].Title));

            if (to > from + 1)
                return Fail(MoveError.SkippedStage, Concept.Fluxo, GameText.Get("quadro.rule_engine.etapa_pulada"),
                    (GameText.Format("quadro.rule_engine.n_esta_em_n_e", card.Title, src.Title, board.Columns[from + 1].Title) + " ") +
                    GameText.Format("quadro.rule_engine.cada_coluna_e_uma_etapa", SkippedNames(board, from, to)));

            if (src.Kind == ColumnKind.Work && card.Remaining[src.WorkStage] > 0)
            {
                int left = card.Remaining[src.WorkStage];
                return Fail(MoveError.WorkUnfinished, Concept.DefinicaoDePronto, GameText.Get("quadro.rule_engine.ainda_nao_esta_pronto"),
                    GameText.Plural("quadro.rule_engine.faltam_dias", left, src.Title) + " " +
                    GameText.Get("quadro.rule_engine.a_politica_da_coluna_diz"));
            }

            if (checkDependencies && src.Kind == ColumnKind.Queue && dst == board.FirstWorkColumn
                && board.Find(card.Def.dependsOn) is Card prerequisite && !(canStart?.Invoke(card) ?? prerequisite.Remaining[0] == 0))
                return Fail(MoveError.DependencyPending, Concept.Impedimentos, GameText.Get("quadro.week.dependency_title"),
                    GameText.Format(canStart != null ? "quadro.flow.dependency_error" : "quadro.week.dependency_error", card.Title, prerequisite.Title, prerequisite.Id));

            if (dst.IsFull)
                return WipFailure(dst);

            if (src.Kind == ColumnKind.Queue && dst.Kind == ColumnKind.Work && !card.IsCritical)
            {
                var critical = board.FindCriticalInQueue(checkDependencies, canStart);
                if (critical != null)
                    return Fail(MoveError.CriticalFirst, Concept.Priorizacao, GameText.Get("quadro.rule_engine.prioridade_ignorada"),
                        (GameText.Format("quadro.rule_engine.n_e_critico_e_esta", critical.Title, dst.Title) + " ") +
                        GameText.Get("quadro.rule_engine.um_problema_em_producao_passa"));
            }

            // Movimento válido: credita o conceito mais ligado a ele.
            if (dst.Kind == ColumnKind.Done)
                return Pass(Concept.DefinicaoDePronto, "Entregue", GameText.Format("quadro.rule_engine.n_passou_por_todas_as", card.Title, dst.Title));
            if (src.Kind == ColumnKind.Work)
                return Pass(Concept.DefinicaoDePronto, GameText.Get("quadro.rule_engine.pronto_para_a_proxima_etapa"), GameText.Format("quadro.rule_engine.n_terminou_n_e_foi", card.Title, src.Title, dst.Title));
            if (dst.HasLimit)
                return Pass(Concept.LimiteWip, GameText.Get("quadro.rule_engine.dentro_do_limite"), GameText.Format("quadro.rule_engine.n_agora_tem_n_n", dst.Title, dst.Count + 1, dst.WipLimit));
            return Pass(Concept.Fluxo, GameText.Get("quadro.rule_engine.fila_abastecida"), GameText.Format("quadro.rule_engine.n_entrou_em_n_pronto", card.Title, dst.Title));
        }

        static MoveCheck WipFailure(Column dst) => Fail(MoveError.WipExceeded, Concept.LimiteWip,
            GameText.Get("quadro.rule_engine.limite_de_wip_estourado"),
            GameText.Format("quadro.rule_engine.n_ja_tem_n_n", dst.Title, dst.Count, dst.WipLimit) + " " +
            GameText.Get("quadro.rule_engine.pare_de_comecar_comece_a"));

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
            if (target == EventTarget.CardInBacklog)
            {
                var backlog = board.Columns[0];
                return backlog.Count >= 2 ? backlog.Cards[backlog.Count - 1] : null;
            }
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
                case EventEffect.PrioritizeTarget:
                    if (target != null) board.Reorder(target, 0);
                    break;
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
