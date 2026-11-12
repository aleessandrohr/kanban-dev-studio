using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Uma pessoa da equipe em jogo.</summary>
    public class Developer
    {
        public readonly DeveloperDef Def;

        /// <summary>Cartão em que a pessoa está (null = livre).</summary>
        public string CardId { get; internal set; }

        /// <summary>Trocou de cartão no meio de uma etapa: rende menos no próximo dia de trabalho.</summary>
        public bool SwitchedContext { get; internal set; }

        public Developer(DeveloperDef def)
        {
            Def = def;
        }

        public string Id => Def.id;
        public string Name => Def.name;
        public bool IsFree => CardId == null;
    }

    public enum AssignResult
    {
        Assigned,
        AlreadyThere,
        UnknownDeveloper,
        CardNotInWork,
        CardFull,
        StageDone
    }

    /// <summary>
    /// A equipe e quem está em qual cartão (ADR-0030, ADR-0031). Não valida o fluxo do quadro: isso é do
    /// <see cref="RuleEngine"/>. Aqui só cabe "uma pessoa, um cartão" e "até duas pessoas por cartão".
    /// </summary>
    public class TeamState
    {
        public const int MaxPerCard = 2;

        public readonly TeamDef Def;
        public readonly List<Developer> Members = new List<Developer>();

        public TeamState(TeamDef def)
        {
            Def = def;
            foreach (var m in def.members) Members.Add(new Developer(m));
        }

        public Developer Find(string id) => Members.Find(d => d.Id == id);

        public List<Developer> On(Card card) => Members.FindAll(d => d.CardId == card.Id);

        public SeniorityDef LevelOf(Developer d) => Def.Level(d.Def.seniority);

        /// <summary>Verifica se a pessoa pode ir para o cartão, sem aplicar.</summary>
        public AssignResult Check(Developer dev, Card card, Board board)
        {
            if (dev == null) return AssignResult.UnknownDeveloper;
            if (dev.CardId == card.Id) return AssignResult.AlreadyThere;

            var col = board.Columns[card.ColumnIndex];
            if (col.Kind != ColumnKind.Work) return AssignResult.CardNotInWork;
            if (card.Remaining[col.WorkStage] == 0) return AssignResult.StageDone;
            if (On(card).Count >= MaxPerCard) return AssignResult.CardFull;
            return AssignResult.Assigned;
        }

        /// <summary>Põe a pessoa no cartão. Sair de um cartão com a etapa por terminar custa troca de contexto.</summary>
        internal void Assign(Developer dev, Card card, Board board)
        {
            var previous = dev.CardId != null ? board.Find(dev.CardId) : null;
            if (previous != null && !IsStageDone(previous, board)) dev.SwitchedContext = true;
            dev.CardId = card.Id;
        }

        internal void Release(Developer dev) => dev.CardId = null;

        /// <summary>Libera todos do cartão (ele saiu da etapa ou foi entregue).</summary>
        internal void ReleaseAll(Card card)
        {
            foreach (var d in Members)
                if (d.CardId == card.Id) d.CardId = null;
        }

        /// <summary>Coluna de trabalho onde a pessoa rende 100% (a primeira para Desenvolvimento, a última para Testes).</summary>
        public Column HomeColumn(Developer dev, Board board) =>
            dev.Def.skill == Skill.Testing ? board.LastWorkColumn : board.FirstWorkColumn;

        /// <summary>
        /// Pontos que a pessoa produz hoje no cartão: base da senioridade × especialidade × complexidade
        /// × troca de contexto × par. Contas inteiras, para o replay ser determinístico.
        /// </summary>
        public int GetOutput(Developer dev, Card card, Board board, bool isSecondOnCard)
        {
            var level = LevelOf(dev);
            int output = level.output;

            var col = board.Columns[card.ColumnIndex];
            if (col != HomeColumn(dev, board)) output = output * Def.offSkillPercent / 100;
            if (card.Def.Complexity > level.maxComplexity) output = output * Def.overComplexityPercent / 100;
            if (dev.SwitchedContext) output = output * Def.contextSwitchPercent / 100;
            if (isSecondOnCard) output = output * Def.pairPercent / 100;
            return output;
        }

        /// <summary>
        /// Multiplicador de bug que o cartão leva de quem trabalhou nele: o pior entre as pessoas, mas júnior
        /// acompanhado de sênior não piora (ADR-0032). Cartão acima da complexidade de alguém dobra.
        /// </summary>
        public double GetBugModifier(List<Developer> devs, Card card)
        {
            if (devs.Count == 0) return 1.0;

            bool hasSenior = devs.Exists(d => d.Def.seniority == Seniority.Senior);
            double worst = 0;
            foreach (var d in devs)
            {
                var level = LevelOf(d);
                double m = d.Def.seniority == Seniority.Junior && hasSenior ? 1.0 : level.bugModifier;
                if (card.Def.Complexity > level.maxComplexity) m *= Def.overComplexityBugModifier;
                if (m > worst) worst = m;
            }
            return worst;
        }

        static bool IsStageDone(Card card, Board board)
        {
            var col = board.Columns[card.ColumnIndex];
            return col.Kind != ColumnKind.Work || card.Remaining[col.WorkStage] == 0;
        }
    }
}
