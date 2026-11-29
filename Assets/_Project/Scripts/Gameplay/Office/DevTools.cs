using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Atalhos do modo desenvolvedor (ADR-0055): levar a empresa a qualquer porte, dar dinheiro, reputação e XP e
    /// jogar contratos inteiros com o robô cuidadoso. Servem para testar o fluxo sem jogar tudo; nada disso aparece
    /// para o jogador sem o atalho de teclado.
    /// </summary>
    public static class DevTools
    {
        /// <summary>
        /// Leva a empresa ao porte pedido com os números que as metas pedem (entregas, reputação, caixa...). Subir
        /// deixa o aviso de porte novo pendente; descer só troca o porte.
        /// </summary>
        public static void JumpToTier(Company c, int tier)
        {
            tier = Math.Max(Tiers.Garage, Math.Min(Tiers.Max, tier));
            var d = c.Data;
            for (int t = 1; t <= tier; t++)
                foreach (var g in Tiers.Get(t).Goals) Meet(c, g);

            bool up = tier > d.tier;
            d.tier = tier;
            d.tierSeen = up ? tier - 1 : tier;
            d.bankrupt = false;
        }

        static void Meet(Company c, GoalDef g)
        {
            var d = c.Data;
            int target = Tiers.TargetOf(g, c.Settings);
            switch (g.Kind)
            {
                case GoalKind.Delivered: d.completed = Math.Max(d.completed, target); break;
                case GoalKind.Reputation: c.SetReputationPoints(Math.Max(c.ReputationPoints, target * CampaignRules.PointsPerReputation)); break;
                case GoalKind.Promotions: d.promotions = Math.Max(d.promotions, target); break;
                case GoalKind.Cash: d.cash = Math.Max(d.cash, target); break;
                case GoalKind.OnTimeStreak: d.onTimeStreak = Math.Max(d.onTimeStreak, target); break;
                case GoalKind.TeamSize:
                    for (int i = 0; d.team.Count < target && i < 2 * CampaignRules.MaxPerArea; i++)
                    {
                        var area = c.AreaCount(Skill.Testing) < c.AreaCount(Skill.Development) ? Skill.Testing : Skill.Development;
                        if (c.AreaFull(area)) area = area == Skill.Testing ? Skill.Development : Skill.Testing;
                        if (c.AreaFull(area)) break;
                        var hire = new DeveloperDef("dev" + d.team.Count + "-" + i, d.team.Count > 0 ? d.team[0].name : "DEV", Seniority.Pleno, area, 10 + d.team.Count);
                        var named = new List<DeveloperDef> { hire };
                        Hiring.AvoidNames(named, d.team);
                        d.team.Add(hire);
                    }
                    break;
                case GoalKind.TechLeads:
                    foreach (var area in new[] { Skill.Development, Skill.Testing })
                    {
                        if (c.HasTechLeadIn(area)) continue;
                        var lead = d.team.Find(m => m.skill == area && m.seniority != Seniority.TechLead);
                        if (lead != null) lead.seniority = Seniority.TechLead;
                    }
                    break;
                case GoalKind.RankingTop:
                    var rivals = c.Ranking.FindAll(entry => !entry.IsPlayer);
                    if (target <= rivals.Count)
                        c.SetReputationPoints(Math.Max(c.ReputationPoints, rivals[target - 1].Reputation));
                    break;
            }
        }

        public const int ScenarioSeed = 6100;
        public const int ScenarioContractLimit = 36;

        static readonly string[] ScenarioUpgrades =
        {
            Tools.Backup, Tools.Erp, Tools.Pantry, Tools.TestKit, Tools.Ergonomics,
            Tools.Lint, Tools.Mentoring, Tools.Pipeline, Tools.StalledUpgrade, Tools.FlowDiagram,
            Tools.ForecastUpgrade, Tools.Dojo, Tools.Staging, Tools.Monitoring, Tools.Platform
        };

        public static Company NewScenario(Difficulty difficulty) => Company.New("Cenário de teste", difficulty);

        public static bool AdvanceScenario(Company company, int targetTier, int seed)
        {
            if (company.IsBankrupt || company.Data.Contracts >= ScenarioContractLimit) return false;

            PrepareScenario(company);
            if (ScenarioReady(company, targetTier)) return false;

            bool chooseSafe = company.Data.completed < 2 || company.Cash < 12 * company.WeeklyOperatingCost
                || company.Tier == Tiers.Giant - 1 && company.Data.onTimeStreak < 3 && company.Data.completed >= 18;
            return PlayContract(company, chooseSafe ? 0 : 1, seed + company.Data.Contracts + 1) != null;
        }

        public static bool ScenarioReady(Company company, int targetTier) =>
            !company.IsBankrupt && company.Tier == targetTier && company.Data.completed > 0;

        public static void PrepareScenario(Company company)
        {
            if (!company.CanChangeTeam || company.Data.Contracts == 0) return;

            int targetPeople = 3 + company.Tier;
            if (company.Data.team.Count < targetPeople)
            {
                // Equipe equilibrada: a área com menos gente contrata primeiro, e nenhuma passa de 4.
                var area = company.AreaCount(Skill.Testing) < company.AreaCount(Skill.Development) ? Skill.Testing : Skill.Development;
                if (company.AreaFull(area)) area = area == Skill.Testing ? Skill.Development : Skill.Testing;
                var candidate = company.Candidates.Find(d => d.skill == area
                    && company.Cash >= company.RecruitCost + Hiring.HireCost(d, company.Settings) + 6 * company.WeeklyOperatingCost);
                if (candidate != null && (company.IsRecruiting || company.OpenVacancy())) company.Hire(candidate.id);
            }

            var promotion = company.Data.team.Find(d => company.CanPromote(d)
                && company.Cash >= Hiring.PromoteCost(d, company.Settings) + 6 * company.WeeklyOperatingCost);
            if (promotion != null) company.Promote(promotion.id);

            foreach (var id in ScenarioUpgrades)
            {
                var tool = Tools.Upgrade(id);
                if (!company.HasUpgrade(id) && company.CanTakeLevel(tool)
                    && company.Cash >= Tools.UpgradePrice(tool, company.Settings) + 6 * company.WeeklyOperatingCost)
                {
                    company.BuyUpgrade(id);
                    break;
                }
            }

            var nextAi = company.Data.aiPlan + 1;
            if (nextAi <= AiPlan.Squad && company.CanBuyAiPlan(nextAi)
                && company.Cash >= Tools.AiPrice(nextAi, company.Settings) + 6 * company.WeeklyOperatingCost)
                company.BuyAiPlan(nextAi);
        }

        public static void AddCash(Company c, int amount) => c.Data.cash += amount;

        public static void AddReputation(Company c, int amount) => c.SetReputationPoints(c.ReputationPoints + amount);

        public static void GiveXp(Company c, int xp)
        {
            foreach (var m in c.Data.team) m.xp += xp;
        }

        /// <summary>
        /// Joga um contrato inteiro com o robô cuidadoso e acerta com o cliente. Sem contrato ativo, aceita a proposta
        /// <paramref name="offerIndex"/> (0 segura, 1 no tamanho, 2 ambiciosa), assinando as licenças liberadas que
        /// faltarem; se ainda faltar alguma, cai para a segura. Devolve o acerto, ou null se não deu para jogar.
        /// </summary>
        public static ContractSettlement PlayContract(Company c, int offerIndex, int seed)
        {
            if (c.IsBankrupt) return null;

            if (!c.HasActive)
            {
                var offers = c.Offers;
                var pick = offers[Math.Max(0, Math.Min(offers.Count - 1, offerIndex))];
                if (!c.Accept(pick.id)) return null;
            }

            var def = c.CreateProject();
            def.seed = seed;
            var s = new GameState(def);
            s.UseCompanyCash();
            var r = AutoPlayer.PlayToEnd(s, true);
            return c.Settle(r);
        }

        /// <summary>Joga vários contratos seguidos; para na falência. Devolve os acertos.</summary>
        public static List<ContractSettlement> PlayContracts(Company c, int count, int offerIndex, int seed)
        {
            var list = new List<ContractSettlement>();
            for (int i = 0; i < count; i++)
            {
                var s = PlayContract(c, offerIndex, seed + i);
                if (s == null) break;
                list.Add(s);
            }
            return list;
        }
    }
}
