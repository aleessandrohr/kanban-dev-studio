using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Contratação, demissão e promoção no escritório (ADR-0021, ADR-0032, ADR-0035). Os candidatos mudam a
    /// cada contrato fechado; ninguém é sorteado, para a campanha ser reproduzível.
    /// </summary>
    public static class Hiring
    {
        static readonly string[] Names = { "FIA", "GUI", "HANA", "IGOR", "JU", "KAI", "LIA", "MAX", "NINA" };

        /// <summary>Primeiro desenho de <c>UI/Crew.cs</c> usado pelos contratados (0 a 4 são a equipe inicial).</summary>
        public const int FirstHireAppearance = 5;

        /// <summary>Três candidatos: júnior, pleno e sênior, alternando a especialidade a cada rodada.</summary>
        public static List<DeveloperDef> CandidatesFor(int round)
        {
            var list = new List<DeveloperDef>();
            Seniority[] levels = { Seniority.Junior, Seniority.Pleno, Seniority.Senior };
            for (int i = 0; i < levels.Length; i++)
            {
                int n = (round * levels.Length + i) % Names.Length;
                var skill = (round + i) % 2 == 0 ? Skill.Development : Skill.Testing;
                list.Add(new DeveloperDef(Names[n].ToLowerInvariant() + "-" + round, Names[n], levels[i], skill, FirstHireAppearance + n));
            }
            return list;
        }

        public static int SalaryOf(Seniority s, CampaignSettings c)
        {
            foreach (var l in TeamDef.DefaultLevels())
                if (l.seniority == s) return l.salaryPerDay * c.salaryPercent / 100;
            return 0;
        }

        public static int HireCost(Seniority s, CampaignSettings c) => SalaryOf(s, c) * CampaignRules.HireCostDays;

        public static int FireCost(Seniority s, CampaignSettings c) => SalaryOf(s, c) * CampaignRules.FireCostDays;

        /// <summary>Projetos feitos para subir de nível: júnior 2, pleno 3, sênior 4 (vira Tech Lead); Tech Lead é o topo.</summary>
        public static int ProjectsToPromote(Seniority s) =>
            s == Seniority.Junior ? 2 : s == Seniority.Pleno ? 3 : s == Seniority.Senior ? 4 : int.MaxValue;

        public static bool CanPromote(DeveloperDef d) => d.seniority != Seniority.TechLead && d.projects >= ProjectsToPromote(d.seniority);

        public static Seniority Next(Seniority s) =>
            s == Seniority.Junior ? Seniority.Pleno : s == Seniority.Pleno ? Seniority.Senior : Seniority.TechLead;

        /// <summary>Nível salarial e de saída da campanha: salários escalados pela dificuldade (ADR-0022).</summary>
        public static SeniorityDef[] LevelsFor(CampaignSettings c)
        {
            var levels = TeamDef.DefaultLevels();
            foreach (var l in levels) l.salaryPerDay = l.salaryPerDay * c.salaryPercent / 100;
            return levels;
        }
    }
}
