using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>O que uma meta de porte mede (ADR-0055).</summary>
    public enum GoalKind
    {
        Delivered,
        Reputation,
        Promotions,
        Cash,
        RankingTop,
        ValueTop,
        OnTimeStreak,
        /// <summary>Pessoas na equipe (beta.70).</summary>
        TeamSize,
        /// <summary>Áreas com Tech Lead (beta.70).</summary>
        TechLeads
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
    /// Porte da empresa (ADR-0055), da Startup à Multinacional, como os marcos de cidade dos jogos de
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
                Level = Garage, Name = GameText.Get("escritorio.tiers.startup"), Short = GameText.Get("escritorio.tiers.startup"), Goals = new GoalDef[0],
                Unlocks = new[] { GameText.Get("escritorio.tiers.sistema_academico"), GameText.Get("escritorio.tiers.candidatos_junior_e_pleno"), GameText.Get("escritorio.tiers.n4_estacoes"), GameText.Get("escritorio.tiers.nuvem_wiki_nobreak_e_chat") }
            },
            new TierDef
            {
                Level = Micro, Name = "Microempresa", Short = "Micro", Bonus = 2500,
                Goals = new[] { new GoalDef(GoalKind.Delivered, 2) },
                Unlocks = new[] { GameText.Get("escritorio.tiers.portal_do_aluno"), GameText.Get("escritorio.tiers.n5_estacoes"), GameText.Get("escritorio.tiers.assistente_de_codigo_ia_e"), GameText.Get("escritorio.tiers.copa_revisao_por_pr_definicao") }
            },
            new TierDef
            {
                Level = Small, Name = GameText.Get("escritorio.tiers.pequena_empresa"), Short = "Pequena", Bonus = 5000,
                Goals = new[] { new GoalDef(GoalKind.Delivered, 5), new GoalDef(GoalKind.Reputation, 25), new GoalDef(GoalKind.OnTimeStreak, 2) },
                Unlocks = new[] { GameText.Get("escritorio.tiers.app_de_matricula"), GameText.Get("escritorio.tiers.n6_estacoes"), GameText.Get("escritorio.tiers.testes_automatizados_analise_estatica_e"), GameText.Get("escritorio.tiers.ci_cd_mesas_ergonomicas_retrospectiva") }
            },
            new TierDef
            {
                Level = Medium, Name = GameText.Get("escritorio.tiers.media_empresa"), Short = GameText.Get("escritorio.tiers.media"), Bonus = 7500,
                Goals = new[] { new GoalDef(GoalKind.Delivered, 9), new GoalDef(GoalKind.Promotions, 1), new GoalDef(GoalKind.Cash, 75000) },
                Unlocks = new[] { GameText.Get("escritorio.tiers.projeto_erp"), GameText.Get("escritorio.tiers.candidatos_senior"), GameText.Get("escritorio.tiers.n7_estacoes"), GameText.Get("escritorio.tiers.agente_de_ia_e_ambiente"), GameText.Get("escritorio.tiers.homologacao_sala_de_descanso_previsao") }
            },
            new TierDef
            {
                Level = Large, Name = GameText.Get("escritorio.tiers.grande_empresa"), Short = "Grande", Bonus = 12500,
                Goals = new[] { new GoalDef(GoalKind.Delivered, 14), new GoalDef(GoalKind.Reputation, 65), new GoalDef(GoalKind.RankingTop, 3), new GoalDef(GoalKind.TeamSize, 6) },
                Unlocks = new[] { GameText.Get("escritorio.tiers.projeto_marketplace"), GameText.Get("escritorio.tiers.promocao_a_tech_lead"), GameText.Get("escritorio.tiers.n8_estacoes"), GameText.Get("escritorio.tiers.monitoramento_e_ia_treinada_no"), GameText.Get("escritorio.tiers.deploy_canario_e_dojo_de") }
            },
            new TierDef
            {
                Level = Giant, Name = GameText.Get("escritorio.tiers.multinacional"), Short = GameText.Get("escritorio.tiers.multinacional"), Bonus = 20000,
                Goals = new[] { new GoalDef(GoalKind.Delivered, 20), new GoalDef(GoalKind.RankingTop, 1), new GoalDef(GoalKind.Cash, 250000), new GoalDef(GoalKind.OnTimeStreak, 3), new GoalDef(GoalKind.TechLeads, 2) },
                Unlocks = new[] { GameText.Get("escritorio.tiers.projeto_pagamentos"), GameText.Get("escritorio.tiers.sede_multinacional"), GameText.Get("escritorio.tiers.squad_de_agentes_de_ia"), GameText.Get("escritorio.tiers.escritorio_hibrido_e_kanban_de") }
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

        // ---- Equipe que o mercado espera (beta.70) -------------------------------------------

        /// <summary>
        /// A equipe que o mercado de cada porte espera: o prazo e o valor das propostas saem dela, e não da equipe da
        /// empresa. Quem fica abaixo estoura a reserva; quem cresce (contrata, promove, compra melhorias) entrega antes e
        /// lucra mais. Cabe nas 4 pessoas por área e no Tech Lead por área.
        /// </summary>
        public static List<DeveloperDef> MarketTeam(int level)
        {
            level = Math.Max(Garage, Math.Min(Max, level));
            if (level == Garage) return Hiring.StartingTeam();
            var roster = MarketRoster[level];
            var team = new List<DeveloperDef>(roster.Length);
            for (int i = 0; i < roster.Length; i++)
            {
                var (skill, seniority) = roster[i];
                team.Add(new DeveloperDef("mercado" + i, "M" + i, seniority, skill, i));
            }
            return team;
        }

        const Skill Dev = Skill.Development, Qa = Skill.Testing;
        const Seniority Jr = Seniority.Junior, Pl = Seniority.Pleno, Sr = Seniority.Senior, Tl = Seniority.TechLead;

        static readonly (Skill, Seniority)[][] MarketRoster =
        {
            null,
            new[] { (Dev, Jr), (Dev, Jr), (Qa, Jr), (Qa, Jr) },
            new[] { (Dev, Pl), (Dev, Jr), (Dev, Jr), (Qa, Jr), (Qa, Jr) },
            new[] { (Dev, Sr), (Dev, Pl), (Dev, Jr), (Qa, Pl), (Qa, Jr), (Qa, Jr) },
            new[] { (Dev, Sr), (Dev, Sr), (Dev, Pl), (Dev, Jr), (Qa, Sr), (Qa, Pl), (Qa, Pl) },
            new[] { (Dev, Tl), (Dev, Sr), (Dev, Sr), (Dev, Pl), (Qa, Tl), (Qa, Sr), (Qa, Pl), (Qa, Pl) }
        };

        /// <summary>O plano de IA que o mercado já usa no porte (beta.76): o mais forte liberado até ele.</summary>
        public static AiPlan MarketAi(int level)
        {
            var best = AiPlan.None;
            foreach (var p in Tools.AiPlans)
                if (p.Tier <= level && p.Plan > best) best = p.Plan;
            return best;
        }

        /// <summary>Porte que libera o plano de IA.</summary>
        public static int LevelOf(AiPlan plan) => Tools.Ai(plan).Tier;

        /// <summary>Porte que libera a melhoria, do catálogo de <see cref="Tools"/> (ADR-0056).</summary>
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
                if (g.Kind == GoalKind.Reputation) target *= CampaignRules.PointsPerReputation;
                int current = CurrentOf(g.Kind, c);
                // No ranking, menor é melhor: o atual é a posição e a meta é chegar até ela.
                bool done = g.Kind == GoalKind.RankingTop || g.Kind == GoalKind.ValueTop ? current <= target : current >= target;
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
                case GoalKind.Reputation: return c.ReputationPoints;
                case GoalKind.Promotions: return c.Data.promotions;
                case GoalKind.Cash: return c.Data.cash;
                case GoalKind.RankingTop: return c.Position;
                case GoalKind.ValueTop: return c.ValuePosition;
                case GoalKind.TeamSize: return c.Data.team.Count;
                case GoalKind.TechLeads: return (c.HasTechLeadIn(Skill.Development) ? 1 : 0) + (c.HasTechLeadIn(Skill.Testing) ? 1 : 0);
                default: return c.Data.onTimeStreak;
            }
        }

        /// <summary>Texto curto da meta para o painel.</summary>
        public static string Describe(GoalProgress p)
        {
            switch (p.Goal.Kind)
            {
                case GoalKind.Delivered: return (GameText.Get("escritorio.tiers.entregar") + " ") + p.Target + (" " + GameText.Get("escritorio.tiers.projetos")) + Math.Min(p.Current, p.Target) + "/" + p.Target + ")";
                case GoalKind.Reputation: return (GameText.Get("escritorio.tiers.reputacao") + " ") + p.Target + " (" + p.Current + ")";
                case GoalKind.Promotions: return GameText.Get("escritorio.tiers.promover_alguem") + Math.Min(p.Current, p.Target) + "/" + p.Target + ")";
                case GoalKind.Cash: return "R$ " + Money(p.Target) + (" " + GameText.Get("escritorio.tiers.em_caixa_r") + " ") + Money(p.Current) + ")";
                case GoalKind.RankingTop:
                    return (p.Target == 1 ? GameText.Get("escritorio.tiers.n1_lugar_no_ranking") : (GameText.Get("escritorio.tiers.top") + " ") + p.Target + (" " + GameText.Get("escritorio.tiers.no_ranking"))) + " (" + p.Current + "º)";
                case GoalKind.ValueTop: return GameText.Get("escritorio.tiers.n1_em_valor_de_mercado") + p.Current + "º)";
                case GoalKind.TeamSize: return GameText.Format("escritorio.tiers.team_size", p.Target, Math.Min(p.Current, p.Target));
                case GoalKind.TechLeads: return GameText.Format("escritorio.tiers.tech_leads", Math.Min(p.Current, p.Target), p.Target);
                default: return p.Target + (" " + GameText.Get("escritorio.tiers.contratos_seguidos_no_prazo")) + Math.Min(p.Current, p.Target) + "/" + p.Target + ")";
            }
        }

        static string Money(int v) => v.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
    }
}
