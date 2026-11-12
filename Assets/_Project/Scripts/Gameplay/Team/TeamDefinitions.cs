using System;

namespace KanbanFactory.Gameplay
{
    public enum Seniority
    {
        Junior,
        Pleno,
        Senior
    }

    /// <summary>Especialidade da pessoa: rende 100% nela e menos fora dela (ADR-0031).</summary>
    public enum Skill
    {
        Development,
        Testing
    }

    /// <summary>Números de um nível de senioridade (ADR-0032). Valores iniciais, a balancear.</summary>
    [Serializable]
    public class SeniorityDef
    {
        public Seniority seniority;
        /// <summary>Pontos de trabalho por dia (1 dia de cartão = <see cref="TeamDef.pointsPerDay"/> pontos).</summary>
        public int output;
        /// <summary>Maior complexidade de cartão que a pessoa faz sem penalidade.</summary>
        public int maxComplexity;
        /// <summary>Multiplicador da chance de bug na entrega dos cartões que ela desenvolveu.</summary>
        public double bugModifier;
        public int salaryPerDay;

        public SeniorityDef() { }

        public SeniorityDef(Seniority seniority, int output, int maxComplexity, double bugModifier, int salaryPerDay)
        {
            this.seniority = seniority;
            this.output = output;
            this.maxComplexity = maxComplexity;
            this.bugModifier = bugModifier;
            this.salaryPerDay = salaryPerDay;
        }
    }

    [Serializable]
    public class DeveloperDef
    {
        public string id;
        public string name;
        public Seniority seniority;
        public Skill skill;
        /// <summary>Índice do desenho em <c>UI/Crew.cs</c>.</summary>
        public int appearance;

        public DeveloperDef() { }

        public DeveloperDef(string id, string name, Seniority seniority, Skill skill, int appearance)
        {
            this.id = id;
            this.name = name;
            this.seniority = seniority;
            this.skill = skill;
            this.appearance = appearance;
        }
    }

    /// <summary>
    /// Equipe de uma fase (ADR-0030). Fase sem <c>TeamDef</c> usa o modo clássico: todo cartão em coluna
    /// de trabalho avança 1 dia por dia, sem pessoas.
    /// </summary>
    [Serializable]
    public class TeamDef
    {
        public int pointsPerDay = 10;
        /// <summary>Rendimento fora da especialidade, em %.</summary>
        public int offSkillPercent = 60;
        /// <summary>Rendimento da segunda pessoa no mesmo cartão (swarming), em %.</summary>
        public int pairPercent = 50;
        /// <summary>Rendimento acima da complexidade máxima, em %.</summary>
        public int overComplexityPercent = 50;
        /// <summary>Rendimento no dia seguinte a trocar de cartão no meio da etapa, em %.</summary>
        public int contextSwitchPercent = 50;
        public double overComplexityBugModifier = 2.0;
        public DeveloperDef[] members;
        public SeniorityDef[] levels = DefaultLevels();

        public static SeniorityDef[] DefaultLevels() => new[]
        {
            new SeniorityDef(Seniority.Junior, 7, 2, 1.5, 200),
            new SeniorityDef(Seniority.Pleno, 10, 3, 1.0, 300),
            new SeniorityDef(Seniority.Senior, 13, 3, 0.6, 450)
        };

        public SeniorityDef Level(Seniority s)
        {
            foreach (var l in levels)
                if (l.seniority == s) return l;
            throw new InvalidOperationException("Nível sem configuração: " + s);
        }
    }
}
