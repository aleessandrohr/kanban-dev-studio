using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>O que uma meta de porte mede (ADR-0055).</summary>
    public enum GoalKind
    {
        Delivered,
        Reputation,
        NoDebt,
        Promotions,
        Cash,
        RankingTop,
        ValueTop,
        OnTimeStreak
    }

    /// <summary>Uma meta: o que mede e o alvo. Caixa é em R$ do Normal; a dificuldade escala como os salários.</summary>
    public class GoalDef
    {
        public GoalKind Kind;
        public int Target;

        public GoalDef(GoalKind kind, int target)
        {
            Kind = kind;
            Target = target;
        }
    }

    /// <summary>Um porte da empresa: as metas para chegar e o que ele libera.</summary>
    public class TierDef
    {
        public int Level;
        public string Name;
        /// <summary>Nome curto para botões e etiquetas.</summary>
        public string Short;
        public GoalDef[] Goals;
        /// <summary>Bônus em R$ do Normal ao chegar.</summary>
        public int Bonus;
        public string[] Unlocks;
    }

    /// <summary>Situação de uma meta agora: valor atual, alvo e se já foi cumprida.</summary>
    public struct GoalProgress
    {
        public GoalDef Goal;
        public int Current;
        public int Target;
        public bool Done;
    }

    /// <summary>
    /// Porte da empresa (ADR-0055), da startup de garagem ao Gigante do software, como os marcos de cidade dos jogos de
    /// construção: cada porte pede metas de entrega e de saúde da empresa e libera projetos, candidatos,
    /// ferramentas e um escritório maior. Subir de porte é para sempre; as metas do próximo valem a partir do estado de agora.
    /// </summary>
    public static class Tiers
    {
        public const int Garage = 0, Micro = 1, Small = 2, Medium = 3, Large = 4, Giant = 5;

        public static readonly TierDef[] All =
        {
            new TierDef
            {
                Level = Garage, Name = "Startup de garagem", Short = "Garagem", Goals = new GoalDef[0],
                Unlocks = new[] { "Sistema acadêmico", "Candidatos júnior e pleno", "4 estações", "Nuvem, wiki, nobreak e chat de IA" }
            },
            new TierDef
            {
                Level = Micro, Name = "Microempresa", Short = "Micro", Bonus = 1000,
                Goals = new[] { new GoalDef(GoalKind.Delivered, 2) },
                Unlocks = new[] { "Portal do aluno", "5 estações", "Assistente de código (IA) e protótipo de telas", "Copa, revisão por PR, Definição de Pronto e alerta de cartão parado" }
            },
            new TierDef
            {
                Level = Small, Name = "Pequena empresa", Short = "Pequena", Bonus = 2000,
                Goals = new[] { new GoalDef(GoalKind.Delivered, 5), new GoalDef(GoalKind.Reputation, 30), new GoalDef(GoalKind.NoDebt, 0) },
                Unlocks = new[] { "App de matrícula", "6 estações", "Testes automatizados, análise estática e revisão por IA", "CI/CD, mesas ergonômicas, retrospectiva e mentoria" }
            },
            new TierDef
            {
                Level = Medium, Name = "Média empresa", Short = "Média", Bonus = 3000,
                Goals = new[] { new GoalDef(GoalKind.Delivered, 9), new GoalDef(GoalKind.Promotions, 1), new GoalDef(GoalKind.Cash, 30000) },
                Unlocks = new[] { "Candidatos sênior", "7 estações", "Agente de IA e ambiente de dev na nuvem", "Homologação, sala de descanso, previsão de entrega (Monte Carlo) e CFD" }
            },
            new TierDef
            {
                Level = Large, Name = "Grande empresa", Short = "Grande", Bonus = 5000,
                Goals = new[] { new GoalDef(GoalKind.Delivered, 14), new GoalDef(GoalKind.Reputation, 70), new GoalDef(GoalKind.RankingTop, 3) },
                Unlocks = new[] { "Promoção a Tech Lead", "8 estações", "Monitoramento e IA treinada no código da empresa", "Deploy canário e programação em par" }
            },
            new TierDef
            {
                Level = Giant, Name = "Gigante do software", Short = "Gigante", Bonus = 8000,
                Goals = new[] { new GoalDef(GoalKind.Delivered, 20), new GoalDef(GoalKind.RankingTop, 1), new GoalDef(GoalKind.Cash, 100000), new GoalDef(GoalKind.OnTimeStreak, 3) },
                Unlocks = new[] { "Sede de gigante do software e o final da campanha", "Squad de agentes de IA e plataforma interna", "Escritório híbrido e Kanban de portfólio" }
            }
        };

        public static int Max => All.Length - 1;

        public static TierDef Get(int level) => All[Math.Max(0, Math.Min(Max, level))];

        // ---- O que cada porte libera ---------------------------------------------------------

        /// <summary>Projeto mais avançado do mural no porte.</summary>
        public static int TemplateFor(int level) => level >= Small ? ProjectTemplates.App : level >= Micro ? ProjectTemplates.Portal : ProjectTemplates.Academic;

        public static bool SeniorsFor(int level) => level >= Medium;

        public static bool TechLeadFor(int level) => level >= Large;

        /// <summary>Estações de trabalho (e teto da equipe) no porte: o escritório cresce sozinho, uma mesa a mais por porte (ADR-0057).</summary>
        public static int SeatsFor(int level) => Math.Min(CampaignRules.MaxTeam, 4 + Math.Max(0, Math.Min(Max, level)));

        /// <summary>Porte que libera o plano de IA.</summary>
        public static int LevelOf(AiPlan plan) => Tools.Ai(plan).Tier;

        /// <summary>Porte que libera a ferramenta (licença ou compra), do catálogo de <see cref="Tools"/> (ADR-0056).</summary>
        public static int LicenseLevel(string id) => Tools.Find(id)?.Tier ?? Garage;

        public static int UpgradeLevel(string id) => Tools.Find(id)?.Tier ?? Garage;

        // ---- Metas -----------------------------------------------------------------------------

        public static int BonusOf(TierDef m, CampaignSettings s) => m.Bonus * s.salaryPercent / 100;

        public static int TargetOf(GoalDef g, CampaignSettings s) => g.Kind == GoalKind.Cash ? g.Target * s.salaryPercent / 100 : g.Target;

        /// <summary>Quanto a empresa tem de cada meta do porte, agora.</summary>
        public static List<GoalProgress> ProgressOf(TierDef m, Company c)
        {
            var list = new List<GoalProgress>();
            foreach (var g in m.Goals)
            {
                int target = TargetOf(g, c.Settings);
                int current = CurrentOf(g.Kind, c);
                // No ranking, menor é melhor: o atual é a posição e a meta é chegar até ela.
                bool done = g.Kind == GoalKind.RankingTop || g.Kind == GoalKind.ValueTop ? current <= target : g.Kind == GoalKind.NoDebt ? current == 0 : current >= target;
                list.Add(new GoalProgress { Goal = g, Current = current, Target = target, Done = done });
            }
            return list;
        }

        public static bool Reached(TierDef m, Company c) => ProgressOf(m, c).TrueForAll(p => p.Done);

        static int CurrentOf(GoalKind kind, Company c)
        {
            switch (kind)
            {
                case GoalKind.Delivered: return c.Data.completed;
                case GoalKind.Reputation: return c.Data.reputation;
                case GoalKind.NoDebt: return c.TotalDebt;
                case GoalKind.Promotions: return c.Data.promotions;
                case GoalKind.Cash: return c.Data.cash;
                case GoalKind.RankingTop: return c.Position;
                case GoalKind.ValueTop: return c.ValuePosition;
                default: return c.Data.onTimeStreak;
            }
        }

        /// <summary>Texto curto da meta para o painel.</summary>
        public static string Describe(GoalProgress p)
        {
            switch (p.Goal.Kind)
            {
                case GoalKind.Delivered: return "Entregar " + p.Target + " projetos (" + Math.Min(p.Current, p.Target) + "/" + p.Target + ")";
                case GoalKind.Reputation: return "Reputação " + p.Target + " (" + p.Current + ")";
                case GoalKind.NoDebt: return p.Done ? "Sem dívidas no banco" : "Sem dívidas no banco (deve R$ " + Money(p.Current) + ")";
                case GoalKind.Promotions: return "Promover alguém (" + Math.Min(p.Current, p.Target) + "/" + p.Target + ")";
                case GoalKind.Cash: return "R$ " + Money(p.Target) + " em caixa (R$ " + Money(p.Current) + ")";
                case GoalKind.RankingTop:
                    return (p.Target == 1 ? "1º lugar no ranking" : "Top " + p.Target + " no ranking") + " (" + p.Current + "º)";
                case GoalKind.ValueTop: return "1º em valor de mercado (" + p.Current + "º)";
                default: return p.Target + " contratos seguidos no prazo (" + Math.Min(p.Current, p.Target) + "/" + p.Target + ")";
            }
        }

        static string Money(int v) => v.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
    }
}
