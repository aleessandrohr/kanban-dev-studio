using System;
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

        /// <summary>0 a 100 (ADR-0033). Trabalhar gasta; ficar livre ou descansar recupera.</summary>
        public int Stamina { get; internal set; } = 100;

        /// <summary>Escolhido na daily: rende 150% hoje, cansa mais e custa mais.</summary>
        public bool Overtime { get; internal set; }

        /// <summary>Escolhido na daily: não trabalha hoje e recupera stamina; o cartão fica parado.</summary>
        public bool Resting { get; internal set; }

        /// <summary>Faltou hoje (moral muito baixa, ADR-0034).</summary>
        public bool Absent { get; internal set; }

        /// <summary>Trabalha com IA (ADR-0037): ligado na daily e mantido até desligar; paga licença por dia.</summary>
        public bool UsingAi { get; internal set; }

        /// <summary>Etapas de cartão que a pessoa ajudou a terminar nesta partida (XP da campanha, ADR-0051).</summary>
        public int StagesDone { get; internal set; }

        public Developer(DeveloperDef def)
        {
            Def = def;
        }

        public string Id => Def.id;
        public string Name => Def.name;
        public bool IsFree => CardId == null;
        public bool WorksToday => !Resting && !Absent;
        public bool IsTired => Stamina < TeamState.TiredBelow;
        public bool IsExhausted => Stamina < TeamState.ExhaustedBelow;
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
        public const int TiredBelow = 50, ExhaustedBelow = 25;
        public const int HighMoraleAbove = 75, LowMoraleBelow = 40, CrisisMoraleBelow = 20;

        public readonly TeamDef Def;
        public readonly List<Developer> Members = new List<Developer>();

        /// <summary>Moral da equipe, 0 a 100 (ADR-0034).</summary>
        public int Morale { get; private set; }

        public TeamState(TeamDef def)
        {
            Def = def;
            Morale = Clamp(def.moraleStart + Tools.moraleStartBonus);
            foreach (var m in def.members) Members.Add(new Developer(m));
        }

        internal void ChangeMorale(int delta) => Morale = Clamp(Morale + delta);

        internal static int Clamp(int value) => value < 0 ? 0 : value > 100 ? 100 : value;

        /// <summary>Rendimento pela stamina, em %.</summary>
        public int StaminaPercent(Developer d) => d.IsExhausted ? Def.exhaustedPercent : d.IsTired ? Def.tiredPercent : 100;

        /// <summary>Rendimento pela moral da equipe, em %.</summary>
        public int MoralePercent => Morale > HighMoraleAbove ? Def.highMoralePercent : Morale < LowMoraleBelow ? Def.lowMoralePercent : 100;

        public int SalaryOf(Developer d)
        {
            int salary = LevelOf(d).salaryPerDay * d.Def.PayPercent / 100;
            return d.Overtime ? salary * Def.overtimeSalaryPercent / 100 : salary;
        }

        /// <summary>Custo do dia com equipe (ADR-0035): salários, com o acréscimo da hora extra, e o custo fixo.</summary>
        public int DailyCost()
        {
            int total = Def.officeCostPerDay;
            foreach (var d in Members) total += SalaryOf(d) + (d.UsingAi ? Def.aiLicensePerDay : 0);
            return total;
        }

        /// <summary>Quem está no cartão e trabalha hoje (sem quem descansa ou faltou).</summary>
        public List<Developer> WorkingOn(Card card) => Members.FindAll(d => d.CardId == card.Id && d.WorksToday);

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
            board.FirstColumnOf(dev.Def.skill) ?? (dev.Def.skill == Skill.Testing ? board.LastWorkColumn : board.FirstWorkColumn);

        /// <summary>A coluna é da área da pessoa (Code Review é de Desenvolvimento; Deploy, de Testes).</summary>
        public bool IsHome(Developer dev, Column col) => col.Kind == ColumnKind.Work && col.Area == dev.Def.skill;

        /// <summary>
        /// Pontos que a pessoa produz hoje no cartão: base da senioridade × especialidade × complexidade
        /// × troca de contexto × par × stamina × moral × hora extra. Contas inteiras, para o replay ser determinístico.
        /// </summary>
        public int GetOutput(Developer dev, Card card, Board board, bool isSecondOnCard)
        {
            if (!dev.WorksToday) return 0;

            var level = LevelOf(dev);
            var trait = Traits.Get(dev.Def.trait);
            int output = level.output;
            if (trait.OutputPercent != 100) output = output * trait.OutputPercent / 100;

            var col = board.Columns[card.ColumnIndex];
            if (!IsHome(dev, col)) output = output * (Def.offSkillPercent + Tools.offSkillBonus + trait.OffSkillBonus) / 100;
            if (card.Def.Complexity > level.maxComplexity) output = output * Def.overComplexityPercent / 100;
            if (dev.SwitchedContext) output = output * Math.Min(100, Def.contextSwitchPercent + Tools.contextSwitchBonus + trait.SwitchBonus) / 100;
            if (col.IsReview && dev.Def.seniority == Seniority.TechLead) output = output * Def.techLeadReviewPercent / 100;
            if (col.Area == Skill.Testing && Def.testToolPercent != 100) output = output * Def.testToolPercent / 100;
            int tool = ToolPercent(col);
            if (tool != 100) output = output * tool / 100;
            if (isSecondOnCard) output = output * (Def.pairPercent + Tools.pairBonus) / 100;
            output = output * StaminaPercent(dev) / 100;
            output = output * MoralePercent / 100;
            if (dev.Overtime) output = output * Def.overtimePercent / 100;
            if (dev.UsingAi) output = output * (col.Area == Skill.Development ? Def.aiDevPercent : Def.aiTestPercent) / 100;
            return output;
        }

        /// <summary>
        /// Multiplicador de bug que o cartão leva de quem trabalhou nele: o pior entre as pessoas, mas júnior
        /// acompanhado de sênior não piora (ADR-0032). Cartão acima da complexidade de alguém dobra.
        /// </summary>
        public double GetBugModifier(List<Developer> devs, Card card, Board board = null)
        {
            if (devs.Count == 0) return 1.0;

            bool hasSenior = devs.Exists(d => d.Def.seniority == Seniority.Senior);
            double worst = 0;
            foreach (var d in devs)
            {
                var level = LevelOf(d);
                double m = d.Def.seniority == Seniority.Junior && hasSenior ? 1.0 : level.bugModifier;
                if (card.Def.Complexity > level.maxComplexity) m *= Def.overComplexityBugModifier;
                if (d.IsExhausted) m *= Def.exhaustedBugModifier;
                double traitBug = Traits.Get(d.Def.trait).BugModifier;
                if (traitBug != 1.0) m *= traitBug;
                if (d.UsingAi) m *= AiBugModifier(d, hasSenior, board);
                if (m > worst) worst = m;
            }
            return Morale < LowMoraleBelow ? worst * Def.lowMoraleBugModifier : worst;
        }

        /// <summary>
        /// Risco extra do trabalho com IA (ADR-0037, ADR-0056): ×1,8 sem revisão (coluna de Code Review ou Pull Request), ×1,1 com; júnior sem sênior
        /// no cartão leva ×1,5 a mais; sênior não leva extra.
        /// </summary>
        public double AiBugModifier(Developer d, bool pairedWithSenior, Board board)
        {
            bool reviewed = (board != null && board.HasReview) || Tools.codeReview;
            double m = reviewed ? Def.aiReviewedBugModifier : Def.aiUnreviewedBugModifier;
            if (d.Def.seniority == Seniority.Junior && !pairedWithSenior) m *= Def.aiJuniorBugModifier;
            // Revisão por IA e IA treinada na base (ADR-0057): só a parte extra do risco diminui.
            if (Tools.aiRiskPercent != 100 && m > 1) m = 1 + (m - 1) * Tools.aiRiskPercent / 100.0;
            return m;
        }

        static readonly ToolEffects NoTools = new ToolEffects();

        /// <summary>Ferramentas da empresa neste projeto (ADR-0056); no modo clássico e nas fases sem empresa, neutras.</summary>
        public ToolEffects Tools => Def.tools ?? NoTools;

        /// <summary>Quanto as ferramentas mudam o rendimento na coluna, em %.</summary>
        public int ToolPercent(Column col) =>
            col.Kind != ColumnKind.Work ? 100 : col.Area == Skill.Testing ? Tools.testPercent : Tools.devPercent;

        static bool IsStageDone(Card card, Board board)
        {
            var col = board.Columns[card.ColumnIndex];
            return col.Kind != ColumnKind.Work || card.Remaining[col.WorkStage] == 0;
        }
    }
}
