using System;
using System.Collections.Generic;
using System.Linq;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Contratação, demissão, XP e promoção no escritório (ADR-0021, ADR-0032, ADR-0035, ADR-0051). Os candidatos
    /// mudam a cada contrato fechado, com um sorteio reproduzível por empresa e rodada.
    /// </summary>
    public static class Hiring
    {
        static readonly string[] SpareNames = Enumerable.Range(0, 14).Select(i => GameText.Get("escritorio.hiring.spare." + i)).ToArray();

        /// <summary>
        /// Ninguém na equipe repete nome: o candidato com nome de alguém da equipe (ou de outro candidato) ganha o primeiro
        /// nome livre. O id não muda, então a contratação e o save continuam iguais.
        /// </summary>
        public static void AvoidNames(List<DeveloperDef> candidates, List<DeveloperDef> team)
        {
            var taken = new HashSet<string>();
            foreach (var m in team) taken.Add(m.name);
            foreach (var c in candidates)
            {
                if (taken.Contains(c.name))
                    for (int i = 0; i < AvailableNames.Length; i++)
                    {
                        if (taken.Contains(AvailableNames[i])) continue;
                        c.name = AvailableNames[i];
                        c.appearance = FirstHireAppearance + i;
                        break;
                    }
                taken.Add(c.name);
            }
        }

        static readonly string[] Names = { GameText.Get("escritorio.hiring.fia"), GameText.Get("escritorio.hiring.gui"), GameText.Get("escritorio.hiring.hana"), GameText.Get("escritorio.hiring.igor"), GameText.Get("escritorio.hiring.ju"), GameText.Get("escritorio.hiring.kai"), GameText.Get("escritorio.hiring.lia"), GameText.Get("escritorio.hiring.max"), GameText.Get("escritorio.hiring.nina") };
        static readonly string[] AvailableNames = Names.Concat(SpareNames).ToArray();

        /// <summary>Primeiro desenho de <c>UI/Crew.cs</c> usado pelos contratados (0 a 4 são a equipe inicial).</summary>
        public const int FirstHireAppearance = 5;

        /// <summary>XP por etapa de cartão que a pessoa ajudou a terminar (ADR-0065: entra na hora, no quadro).</summary>
        public const int XpPerStage = 10;
        /// <summary>XP a mais na etapa de cartão grande (complexidade a partir de <see cref="BigCardComplexity"/>) ou crítico.</summary>
        public const int XpBigCardBonus = 5, BigCardComplexity = 3;
        /// <summary>XP de fechar o projeto: entregue ou não, a equipe aprende.</summary>
        public const int XpProjectDone = 20, XpProjectFailed = 10;
        /// <summary>Com Tech Lead na equipe, júnior ganha XP a mais, em % (mentoria).</summary>
        public const int MentoredJuniorXpPercent = 150;
        /// <summary>Promover paga um bônus único de dias do novo salário.</summary>
        public const int PromoteBonusDays = 5;

        /// <summary>Equipe inicial da campanha: 2 devs e 1 QA, todos júniores (ADR-0051).</summary>
        public static List<DeveloperDef> StartingTeam() => new List<DeveloperDef>
        {
            new DeveloperDef("ana", GameText.Get("escritorio.hiring.ana"), Seniority.Junior, Skill.Development, 0) { trait = Trait.Careful },
            new DeveloperDef("beto", GameText.Get("escritorio.hiring.beto"), Seniority.Junior, Skill.Development, 1) { trait = Trait.Fast },
            new DeveloperDef("duda", GameText.Get("escritorio.hiring.duda"), Seniority.Junior, Skill.Testing, 3) { trait = Trait.Tireless }
        };

        /// <summary>Uma entrevista custa um quarto da folha semanal, arredondado ao múltiplo de R$ 50 mais próximo.</summary>
        public static int InterviewCost(int weeklyPayroll)
        {
            const int roundTo = 50;
            return Math.Max(roundTo, (int)Math.Round(weeklyPayroll / (4.0 * roundTo), MidpointRounding.AwayFromZero) * roundTo);
        }

        /// <summary>
        /// Gera a lista original para preservar o recrutamento dos saves anteriores.
        /// </summary>
        public static List<DeveloperDef> CandidatesFor(int round) => CandidatesFor(round, round >= 3);

        /// <summary>Candidatos da rodada; sênior só quando o porte da empresa libera (ADR-0055).</summary>
        public static List<DeveloperDef> CandidatesFor(int round, bool seniors)
        {
            var list = new List<DeveloperDef>();
            var levels = LevelsOfRound(round, seniors);
            int[] asks = { 90, 100, 115 };
            for (int i = 0; i < levels.Length; i++)
            {
                int n = (round * levels.Length + i) % Names.Length;
                var skill = (round + i) % 2 == 0 ? Skill.Development : Skill.Testing;
                var d = new DeveloperDef(Names[n].ToLowerInvariant() + "-" + round, Names[n], levels[i], skill, FirstHireAppearance + n);
                d.trait = Traits.ForCandidate(round, i);
                // O traço mexe no pedido (ADR-0079): quem tem ambição pede mais, quem acabou de se formar, menos.
                d.payPercent = asks[(round + i) % asks.Length] * Traits.Get(d.trait).PayAskPercent / 100;
                list.Add(d);
            }
            return list;
        }

        static void Shuffle<T>(T[] values, Random rng)
        {
            for (int i = values.Length - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (values[i], values[j]) = (values[j], values[i]);
            }
        }

        /// <summary>Ordena o catálogo da rodada e distribui perfis entre as áreas, preservando fichas já salvas.</summary>
        public static void ExpandRoster(List<DeveloperDef> roster, List<DeveloperDef> team, int round, bool seniors, string companyId)
        {
            int seed = round;
            foreach (char c in companyId ?? "") seed = unchecked(seed * 31 + c);
            var rng = new Random(seed);
            var people = Enumerable.Range(0, AvailableNames.Length).ToArray();
            Shuffle(people, rng);

            var occupied = team.Concat(roster).ToArray();
            var names = new HashSet<string>(occupied.Select(d => d.name));
            var portraits = new HashSet<int>(occupied.Select(d => d.appearance));
            var devLevels = LevelsOfRound(round, seniors);
            var qaLevels = LevelsOfRound(round, seniors);
            Shuffle(devLevels, rng);
            Shuffle(qaLevels, rng);
            int[] asks = { 90, 100, 115 };
            Shuffle(asks, rng);
            var traits = Enumerable.Range(1, Traits.All.Length - 1).ToArray();
            Shuffle(traits, rng);
            int devCount = roster.Count(d => d.skill == Skill.Development);
            int qaCount = roster.Count - devCount;
            foreach (int index in people)
            {
                string name = AvailableNames[index];
                int appearance = FirstHireAppearance + index;
                if (names.Contains(name) || portraits.Contains(appearance)) continue;

                bool development = devCount <= qaCount;
                int position = development ? devCount++ : qaCount++;
                var levels = development ? devLevels : qaLevels;
                var skill = development ? Skill.Development : Skill.Testing;
                var trait = (Trait)traits[(position + (development ? 0 : 3)) % traits.Length];
                roster.Add(new DeveloperDef("recruit-" + round + "-" + appearance, name, levels[position % levels.Length], skill, appearance)
                {
                    trait = trait,
                    payPercent = asks[position % asks.Length] * Traits.Get(trait).PayAskPercent / 100
                });
                names.Add(name);
                portraits.Add(appearance);
            }
        }

        static Seniority[] LevelsOfRound(int round, bool seniors)
        {
            if (round == 0) return new[] { Seniority.Junior, Seniority.Junior, Seniority.Pleno };
            if (!seniors) return new[] { Seniority.Junior, Seniority.Pleno, Seniority.Pleno };
            return new[] { Seniority.Junior, Seniority.Pleno, Seniority.Senior };
        }

        /// <summary>Salário padrão do nível na dificuldade da campanha (ADR-0079: faixa de mercado, mês de 21 dias úteis).</summary>
        public static int SalaryOf(Seniority s, CampaignSettings c)
        {
            return Economy.DailySalary(s) * c.salaryPercent / 100;
        }

        /// <summary>Salário da pessoa: o do nível vezes o que ela pediu.</summary>
        public static int SalaryOf(DeveloperDef d, CampaignSettings c) => SalaryOf(d.seniority, c) * d.PayPercent / 100;

        /// <summary>Contratar custa uma semana do salário pedido.</summary>
        public static int HireCost(DeveloperDef d, CampaignSettings c) => Economy.WeeklySalary(d, c.salaryPercent);

        /// <summary>Dias de salário pagos ao demitir: júnior 5, pleno 10, sênior 15, Tech Lead 20.</summary>
        public static int FireDays(Seniority s) =>
            s == Seniority.Junior ? 5 : s == Seniority.Pleno ? 10 : s == Seniority.Senior ? 15 : 20;

        public static int FireCost(DeveloperDef d, CampaignSettings c) => Economy.WeeklySalary(d, c.salaryPercent) * (FireDays(d.seniority) / 5);

        /// <summary>XP para subir de nível: júnior 100, pleno 220, sênior 400 (vira Tech Lead); Tech Lead é o topo.</summary>
        public static int XpToPromote(Seniority s) =>
            s == Seniority.Junior ? 100 : s == Seniority.Pleno ? 220 : s == Seniority.Senior ? 400 : int.MaxValue;

        public static bool CanPromote(DeveloperDef d) => d.seniority != Seniority.TechLead && d.xp >= XpToPromote(d.seniority);

        /// <summary>Bônus único da promoção: dias do salário padrão do novo nível.</summary>
        public static int PromoteCost(DeveloperDef d, CampaignSettings c) =>
            d.seniority == Seniority.TechLead ? 0 : Economy.WeeklySalary(Next(d.seniority), d.skill, c.salaryPercent) * PromoteBonusDays / 5;

        public static Seniority Next(Seniority s) =>
            s == Seniority.Junior ? Seniority.Pleno : s == Seniority.Pleno ? Seniority.Senior : Seniority.TechLead;

        /// <summary>XP do projeto para uma pessoa: etapas terminadas mais o fechamento; júnior com Tech Lead ganha mais.</summary>
        public static int XpFor(DeveloperDef d, int stages, bool completed, bool hasTechLead)
        {
            int xp = stages * XpPerStage + (completed ? XpProjectDone : XpProjectFailed);
            return d.seniority == Seniority.Junior && hasTechLead ? xp * MentoredJuniorXpPercent / 100 : xp;
        }

        /// <summary>XP só do fechamento do projeto, com a mentoria do Tech Lead para júnior.</summary>
        public static int ProjectXpFor(DeveloperDef d, bool completed, bool hasTechLead) => XpFor(d, 0, completed, hasTechLead);

        /// <summary>Nível salarial e de saída da campanha: salários escalados pela dificuldade (ADR-0022).</summary>
        public static SeniorityDef[] LevelsFor(CampaignSettings c, bool revised = false)
        {
            // Escada da campanha (beta.72): com um cartão por pessoa, subir de nível é render mais, aguentar cartões mais
            // complexos e errar e atrasar menos. O modo clássico e o golden master seguem com TeamDef.DefaultLevels.
            var levels = new[]
            {
                new SeniorityDef(Seniority.Junior, revised ? 7 : 12, 2, 1.5, 0) { delayModifier = 1.3 },
                new SeniorityDef(Seniority.Pleno, revised ? 11 : 16, 3, 1.0, 0),
                new SeniorityDef(Seniority.Senior, revised ? 15 : 20, 4, 0.6, 0) { delayModifier = 0.7 },
                new SeniorityDef(Seniority.TechLead, revised ? 19 : 24, 5, 0.4, 0) { delayModifier = 0.5 }
            };
            foreach (var l in levels) l.salaryPerDay = SalaryOf(l.seniority, c);
            return levels;
        }
    }
}
