using System;
using System.Collections.Generic;
using System.Linq;

namespace KanbanFactory.Gameplay
{
    /// <summary>Dados salvos da empresa (JsonUtility: só campos públicos, sem nulos em classes).</summary>
    [Serializable]
    public class CompanyData
    {
        /// <summary>5: campanha sem banco e sem moral (beta.76). Saves de versão anterior viram empresa nova.</summary>
        public const int CurrentVersion = 5;

        public int version = CurrentVersion;
        /// <summary>Id do save (vários saves, um por empresa); vazio até o primeiro salvamento.</summary>
        public string id = "";
        /// <summary>Data e hora local do último salvamento, para o menu mostrar o save mais recente.</summary>
        public string savedAt = "";
        public string name = Company.DefaultName;
        public Difficulty difficulty = Difficulty.Normal;
        public int cash;
        public int reputation = CampaignRules.StartReputation;
        public int reputationPoints;
        public bool hasReputationPoints;
        public bool bankrupt;
        public int completed;
        public int campaignWeeksPlayed;
        public int failed;
        public bool hasActive;
        public ProjectOffer active = new ProjectOffer();
        /// <summary>Caixa com que o quadro do contrato começa (caixa + sinal).</summary>
        public int projectBudget;
        /// <summary>Semente do quadro do contrato aberto (ADR-0082): 0 até o quadro abrir pela primeira vez.</summary>
        public int boardSeed;
        /// <summary>As jogadas do contrato aberto (ADR-0082): repetidas sobre o quadro novo, devolvem o andamento.</summary>
        public List<string> boardJournal = new List<string>();
        public bool hasLast;
        public ContractSettlement last = new ContractSettlement();
        public List<DeveloperWellbeing> wellbeing = new List<DeveloperWellbeing>();
        public List<DeveloperDef> team = new List<DeveloperDef>();
        public List<Competitor> competitors = new List<Competitor>();
        /// <summary>Candidatos da rodada atual já contratados (somem da lista).</summary>
        public List<string> hired = new List<string>();
        /// <summary>Acerto dos últimos projetos, o mais recente no fim (no máximo <see cref="Company.HistorySize"/>).</summary>
        public List<ContractSettlement> history = new List<ContractSettlement>();
        /// <summary>Licenças de antes da beta.42 (ADR-0073): o load converte em compras e esvazia a lista.</summary>
        public List<string> licenses = new List<string>();
        public AiPlan aiPlan;
        /// <summary>Planos de IA comprados (ADR-0073); trocar entre eles não custa.</summary>
        public List<AiPlan> aiPlansOwned = new List<AiPlan>();
        public List<string> upgrades = new List<string>();
        /// <summary>Falso em saves de antes das ferramentas: o construtor completa os dados uma vez.</summary>
        public bool toolsReady;
        /// <summary>Falso em saves de antes da beta.40 (ADR-0071): as licenças que viraram compra passam para as compras.</summary>
        public bool purchasesReady;
        /// <summary>Falso em saves de antes da beta.48 (ADR-0079): o dinheiro da empresa passa para a economia em reais de verdade.</summary>
        public bool economyReady;
        /// <summary>Falas do mentor já vistas nesta empresa (ADR-0072).</summary>
        public List<string> mentorSeen = new List<string>();
        /// <summary>Falso em saves de antes da beta.41: empresa que já tinha contrato pula as apresentações.</summary>
        public bool mentorReady;
        /// <summary>Porte da empresa (ADR-0055) e o último porte que o escritório já anunciou.</summary>
        public int tier;
        public int tierSeen;
        public int promotions;
        /// <summary>Contratos concluídos seguidos; zera quando um não fecha.</summary>
        public int onTimeStreak;
        /// <summary>Falso em saves de antes do porte: o construtor calcula o porte uma vez.</summary>
        public bool tiersReady;
        // Saves anteriores preservam o catálogo atual até fechar o próximo contrato.
        public bool variedCandidates;
        public int recruitRound;
        public List<DeveloperDef> recruitRoster = new List<DeveloperDef>();
        /// <summary>Candidatos já entrevistados: as fichas já foram reveladas.</summary>
        public List<string> interviewed = new List<string>();
        /// <summary>Falso em saves de antes dos traços: o construtor dá um traço a cada pessoa uma vez.</summary>
        public bool traitsReady;
        /// <summary>Caixa no fim de cada projeto, o mais recente no fim (ADR-0059); o primeiro ponto é o caixa inicial.</summary>
        public List<int> cashHistory = new List<int>();
        /// <summary>Marcos da empresa já conquistados (ADR-0106) e os totais que eles contam.</summary>
        public List<string> milestones = new List<string>();
        public int onTimeDeliveries, cleanDeliveries, fiveStarDeliveries, smoothFlowDeliveries, addendumDeliveries;
        /// <summary>Falso em saves de antes dos marcos: o construtor conta o histórico uma vez.</summary>
        public bool milestonesReady;

        public int Contracts => completed + failed;
    }

    /// <summary>
    /// A empresa da campanha (ADR-0021 a ADR-0027, ADR-0043): caixa, reputação, equipe, ranking e o contrato em
    /// andamento. O quadro do contrato usa o caixa como verba, que pode ficar negativo até o acerto (beta.76).
    /// </summary>
    public class Company
    {
        public CompanyData Data { get; }

        /// <summary>Empresa nova na dificuldade Normal (testes e primeira abertura).</summary>
        public Company() : this(NewData(Difficulty.Normal)) { }

        public Company(CompanyData data)
        {
            Data = data ?? NewData(Difficulty.Normal);
            Data.wellbeing ??= new List<DeveloperWellbeing>();
            Data.recruitRoster ??= new List<DeveloperDef>();
            Gameplay.Ranking.Upgrade(Data.competitors, Data.Contracts);
            UpgradeXp(Data.team);
            UpgradeTools(Data);
            UpgradeToPurchases(Data);
            if (!HasActive) UpgradeStaffing();
            UpgradeMentor(Data);
            UpgradeTiers(Data);
            UpgradeTraits(Data);
            UpgradeEconomy(Data);
            CompanyMilestones.Upgrade(this);
            if (Data.cashHistory.Count == 0) Data.cashHistory.Add(Data.cash);
        }

        /// <summary>Saves de antes dos traços (ADR-0058): a equipe inicial ganha os traços de sempre; quem foi contratado, um traço pelo id.</summary>
        static void UpgradeTraits(CompanyData d)
        {
            if (d.traitsReady) return;

            var starters = Hiring.StartingTeam();
            foreach (var m in d.team)
            {
                if (m.trait != Trait.None) continue;
                var s = starters.Find(x => x.id == m.id);
                int h = 0;
                foreach (char c in m.id ?? "") h = (h * 31 + c) & 0xFFFF;
                m.trait = s != null ? s.trait : (Trait)(1 + h % (Traits.All.Length - 1));
            }
            d.traitsReady = true;
        }

        public static string DefaultName => GameText.Get("escritorio.company.minha_empresa");
        public const int MaxNameLength = 22;
        /// <summary>Quantos projetos o histórico guarda.</summary>
        public const int HistorySize = 20;
        /// <summary>Quantos pontos de caixa o gráfico de fluxo guarda.</summary>
        public const int CashHistorySize = 12;

        /// <summary>Nova campanha: a dificuldade fica fixa até a falência ou um recomeço.</summary>
        public static Company New(Difficulty difficulty) => new Company(NewData(difficulty));

        /// <summary>Nova campanha com o nome que o jogador escolheu (ajustado por <see cref="CleanName"/>).</summary>
        public static Company New(string name, Difficulty difficulty)
        {
            var c = New(difficulty);
            c.Data.name = CleanName(name);
            return c;
        }

        /// <summary>Nome da empresa em caixa alta, sem espaços repetidos e com até <see cref="MaxNameLength"/> letras; vazio vira o padrão.</summary>
        public static string CleanName(string name)
        {
            var parts = (name ?? "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            string clean = string.Join(" ", parts).ToUpperInvariant();
            if (clean.Length > MaxNameLength) clean = clean.Substring(0, MaxNameLength).TrimEnd();
            return clean.Length == 0 ? DefaultName : clean;
        }

        static CompanyData NewData(Difficulty difficulty) => new CompanyData
        {
            difficulty = difficulty,
            cash = CampaignRules.For(difficulty).startCash,
            team = Hiring.StartingTeam(),
            // Sem melhoria nenhuma (ADR-0067): o repositório é assinado ao aceitar o primeiro contrato.
            licenses = new List<string>(),
            toolsReady = true,
            purchasesReady = true,
            economyReady = true,
            mentorReady = true,
            tiersReady = true,
            traitsReady = true,
            variedCandidates = true,
            cashHistory = new List<int> { CampaignRules.For(difficulty).startCash },
            reputation = 0,
            competitors = Gameplay.Ranking.StartCampaign()
        };

        public CampaignSettings Settings => CampaignRules.For(Data.difficulty);
        public int Cash => Data.cash;
        public int OperatingCash => Active?.Progressive == true ? ResumeProject()?.Budget ?? Cash : Cash;
        public bool HasActive => Data.hasActive;
        public bool IsBankrupt => Data.bankrupt;
        public ProjectOffer Active => Data.hasActive ? Data.active : null;
        public ContractSettlement Last => Data.hasLast ? Data.last : null;

        public List<ProjectOffer> Offers =>
            OfficeContent.OffersFor(Data.Contracts, Data.reputation, Data.difficulty, MarketTeamDef(), Tiers.TemplateFor(Data.tier), Data.tier,
                Payroll, OfficeContent.CurrentContractRules, WeeklyOperatingCost);

        // ---- Porte da empresa (ADR-0055) ---------------------------------------------------------

        public int Tier => Data.tier;

        public TierDef CurrentTier => Tiers.Get(Data.tier);

        /// <summary>O próximo porte, ou null no Gigante do software.</summary>
        public TierDef NextTier => Data.tier >= Tiers.Max ? null : Tiers.Get(Data.tier + 1);

        public List<GoalProgress> NextTierProgress => NextTier == null ? new List<GoalProgress>() : Tiers.ProgressOf(NextTier, this);

        /// <summary>Há porte novo que o escritório ainda não anunciou.</summary>
        public bool HasNewTier => Data.tierSeen < Data.tier;

        public void MarkTierSeen() => Data.tierSeen = Data.tier;

        /// <summary>Sobe de porte enquanto as metas do próximo estiverem cumpridas, pagando o bônus de cada um.</summary>
        public bool CheckTier()
        {
            if (IsBankrupt) return false;

            bool up = false;
            while (NextTier != null && Tiers.Reached(NextTier, this))
            {
                Data.tier++;
                Data.cash += Tiers.BonusOf(CurrentTier, Settings);
                up = true;
            }
            return up;
        }

        /// <summary>Saves de antes do porte: o porte que libera o que a curva por contratos já tinha liberado.</summary>
        static void UpgradeTiers(CompanyData d)
        {
            if (d.tiersReady) return;

            d.tier = d.Contracts >= 4 ? Tiers.Small : d.Contracts >= 2 ? Tiers.Micro : Tiers.Garage;
            d.tierSeen = d.tier;
            d.tiersReady = true;
        }

        // ---- Equipe ------------------------------------------------------------------------

        /// <summary>A equipe da empresa com os salários da dificuldade da campanha.</summary>
        void UpgradeStaffing()
        {
            if ((Data.upgrades.Exists(Tools.IsLegacyStaffing) || HasUpgrade(Tools.AutoVacation)) && !HasUpgrade(Tools.AutoCards))
                Data.upgrades.Add(Tools.AutoCards);
        }

        public TeamDef BuildTeamDef() => BuildTeamDef(Active?.rulesVersion ?? OfficeContent.CurrentContractRules);

        TeamDef BuildTeamDef(int rulesVersion)
        {
            var ai = Tools.Ai(Data.aiPlan);
            var activeUpgrades = new List<ToolDef>(Tools.ActiveLevels(Data.upgrades)).ToArray();
            return new TeamDef
            {
                members = Data.team.ToArray(),
                initialWellbeing = Data.wellbeing.ToArray(),
                campaignWeeksPlayed = Data.campaignWeeksPlayed,
                absenceChance = 0.12,
                weekly = true,
                salaryPercent = Settings.salaryPercent,
                recurringPerWeek = Tools.WeeklyCost(Data.upgrades, Data.aiPlan, Data.team),
                levels = Hiring.LevelsFor(Settings, rulesVersion >= OfficeContent.RevisedProductionRules),
                aiAvailable = Data.aiPlan != AiPlan.None,
                selectedAiPlan = ai.Plan,
                // Sem assinatura (ADR-0073): o plano de IA é comprado, e usar não custa por dia.
                aiLicensePerDay = 0,
                aiDevPercent = ai.DevPercent,
                aiTestPercent = ai.TestPercent,
                aiUnreviewedBugModifier = ai.UnreviewedBug,
                aiReviewedBugModifier = ai.ReviewedBug,
                activeUpgrades = activeUpgrades,
                tools = Tools.Combine(activeUpgrades),
                // Na campanha a escala é manual; a melhoria "Automação da escala" libera o automático por papel (ADR-0068).
                automaticStaffing = false
            };
        }

        public int Payroll => new TeamState(BuildTeamDef()).BasePayroll;
        public int WeeklyOperatingCost => Payroll + Tools.WeeklyCost(Data.upgrades, Data.aiPlan, Data.team);

        // ---- Equipe de mercado e pontos por semana -------------------------------------------

        /// <summary>
        /// A equipe que o mercado espera no porte, com os salários e o tempo de casa desta campanha: o prazo e o valor
        /// das propostas saem dela (ver <see cref="Tiers.MarketTeam"/>).
        /// </summary>
        public TeamDef MarketTeamDef()
        {
            var t = BuildTeamDef(OfficeContent.CurrentContractRules).WithoutTools();
            t.members = Tiers.MarketTeam(Data.tier).ToArray();
            t.initialWellbeing = System.Array.Empty<DeveloperWellbeing>();
            // Beta.76: o mercado usa a IA que o porte já libera; o prazo do mural sai dessa equipe, sem as outras melhorias.
            var ai = Tools.Ai(Tiers.MarketAi(Data.tier));
            t.aiAvailable = ai.Plan != AiPlan.None;
            t.selectedAiPlan = ai.Plan;
            t.aiDevPercent = ai.DevPercent;
            t.aiTestPercent = ai.TestPercent;
            t.aiUnreviewedBugModifier = ai.UnreviewedBug;
            t.aiReviewedBugModifier = ai.ReviewedBug;
            return t;
        }

        public WeeklyProduction ProductionOf(DeveloperDef person, int stamina = 100, bool onVacation = false)
        {
            var definition = BuildTeamDef();
            definition.members = new[] { person };
            var team = new TeamState(definition, weeklyAvailability: true);
            var dev = team.Members[0];
            dev.Stamina = stamina;
            dev.VacationDaysLeft = onVacation ? 1 : 0;
            return team.ProductionThisWeek(dev);
        }

        /// <summary>Pontos por semana que a pessoa rende hoje, com as melhorias da área.</summary>
        public int PointsPerWeek(DeveloperDef d) => ProductionOf(d).WithTools;

        /// <summary>Pontos por semana da área inteira, com as melhorias (beta.76: no lugar da capacidade em % do mercado).</summary>
        public int AreaPointsPerWeek(Skill area)
        {
            var team = new TeamState(BuildTeamDef(), weeklyAvailability: true);
            int points = 0;
            foreach (var member in team.Members)
                if (member.Def.skill == area) points += team.ProductionThisWeek(member).WithTools;
            return points;
        }

        /// <summary>Pontos por semana a mais depois da promoção (0 se não há próximo nível).</summary>
        public int PromotionGain(DeveloperDef d)
        {
            if (d.seniority == Seniority.TechLead) return 0;
            var next = new DeveloperDef(d.id, d.name, d.seniority + 1, d.skill, d.appearance) { trait = d.trait };
            return PointsPerWeek(next) - PointsPerWeek(d);
        }

        const int CandidatesPerArea = 3;

        public List<DeveloperDef> Candidates
        {
            get
            {
                var roster = RecruitmentPool();
                return AvailableCandidates(roster, Skill.Development).Concat(AvailableCandidates(roster, Skill.Testing)).ToList();
            }
        }

        public List<DeveloperDef> CandidatesForArea(Skill area) => AvailableCandidates(RecruitmentPool(), area).ToList();

        IEnumerable<DeveloperDef> AvailableCandidates(List<DeveloperDef> roster, Skill area) =>
            roster.Where(c => c.skill == area && !Data.hired.Contains(c.id)).Take(CandidatesPerArea);

        bool HasFullRecruitmentPool => Data.recruitRound == Data.Contracts && Data.recruitRoster.Count >= 2 * CandidatesPerArea;

        List<DeveloperDef> RecruitmentPool()
        {
            if (HasFullRecruitmentPool) return Data.recruitRoster;

            var roster = Data.recruitRound == Data.Contracts
                ? new List<DeveloperDef>(Data.recruitRoster)
                : new List<DeveloperDef>();
            bool seniors = Tiers.SeniorsFor(Data.tier);
            if (roster.Count == 0 && !Data.variedCandidates)
            {
                roster = Hiring.CandidatesFor(Data.Contracts, seniors);
                roster.RemoveAll(c => Data.hired.Contains(c.id));
                Hiring.AvoidNames(roster, Data.team);
            }
            Hiring.ExpandRoster(roster, Data.team, Data.Contracts, seniors, Data.id);
            return roster;
        }

        public bool CanChangeTeam => !HasActive && !IsBankrupt;

        public bool HasTechLead => Data.team.Exists(m => m.seniority == Seniority.TechLead);

        /// <summary>Já há Tech Lead nesta área: cada área (Desenvolvimento e Testes) tem no máximo um.</summary>
        public bool HasTechLeadIn(Skill area) => Data.team.Exists(m => m.skill == area && m.seniority == Seniority.TechLead);

        /// <summary>Quantas pessoas a área tem.</summary>
        public int AreaCount(Skill area) => Data.team.FindAll(m => m.skill == area).Count;

        /// <summary>A área chegou a <see cref="CampaignRules.MaxPerArea"/> pessoas: contratar nela não é possível.</summary>
        public bool AreaFull(Skill area) => AreaCount(area) >= CampaignRules.MaxPerArea;

        public bool CanConsider(DeveloperDef c) =>
            c != null && CanChangeTeam && HasFreeSeat && !AreaFull(c.skill);

        public bool CanHire(DeveloperDef c) =>
            CanConsider(c) && Data.cash >= Hiring.HireCost(c, Settings);

        public bool Hire(string candidateId)
        {
            var c = Candidates.Find(d => d.id == candidateId);
            if (!CanHire(c)) return false;

            PrepareRecruitment();
            int cost = Hiring.HireCost(c, Settings);
            Data.cash -= cost;
            Data.team.Add(c);
            Data.hired.Add(c.id);
            return true;
        }

        // ---- Entrevista de candidatos ------------------------------------------------------

        public int InterviewCost => Hiring.InterviewCost(Payroll);

        /// <summary>Guarda a lista da rodada, sem custo, para reabrir as mesmas fichas.</summary>
        public bool PrepareRecruitment()
        {
            if (!CanChangeTeam || !HasFreeSeat || HasFullRecruitmentPool) return false;
            var roster = RecruitmentPool();
            if (roster.Count == 0) return false;
            if (Data.recruitRound != Data.Contracts) Data.interviewed.Clear();
            Data.recruitRound = Data.Contracts;
            Data.recruitRoster = roster;
            return true;
        }

        public bool IsInterviewed(string candidateId) =>
            Data.recruitRound == Data.Contracts && Data.interviewed.Contains(candidateId);

        public bool Interview(string candidateId)
        {
            var candidate = Candidates.Find(d => d.id == candidateId);
            if (!CanConsider(candidate) || IsInterviewed(candidateId)) return false;
            int cost = InterviewCost;
            if (Data.cash < cost) return false;

            PrepareRecruitment();
            Data.cash -= cost;
            Data.interviewed.Add(candidateId);
            return true;
        }

        // ---- Fôlego e despesas ---------------------------------------------------------------

        /// <summary>Quantos dias de projeto o caixa paga com a folha de agora (runway).</summary>
        public int RunwayDays => WeeklyOperatingCost > 0 ? Math.Max(0, Data.cash) / WeeklyOperatingCost : 999;

        /// <summary>Só os salários, por dia de projeto.</summary>
        public int SalariesPerDay => Payroll;

        /// <summary>
        /// Demite pagando dias de salário pela senioridade (ADR-0051). Precisa sobrar ao menos uma pessoa de cada
        /// especialidade e haver caixa para a rescisão.
        /// </summary>
        public bool Fire(string id)
        {
            var d = Data.team.Find(m => m.id == id);
            if (d == null || !CanChangeTeam || Data.team.FindAll(m => m.skill == d.skill).Count <= 1) return false;

            int cost = Hiring.FireCost(d, Settings);
            if (Data.cash < cost) return false;

            Data.cash -= cost;
            Data.team.Remove(d);
            Data.wellbeing.RemoveAll(saved => saved.id == d.id);
            return true;
        }

        /// <summary>Pode promover agora: XP suficiente, entre projetos, caixa para o bônus e no máximo um Tech Lead por área.</summary>
        public bool CanPromote(DeveloperDef d) =>
            d != null && CanChangeTeam && Hiring.CanPromote(d) && Data.cash >= Hiring.PromoteCost(d, Settings) &&
            !(d.seniority == Seniority.Senior && (HasTechLeadIn(d.skill) || !Tiers.TechLeadFor(Data.tier)));

        /// <summary>Promove: paga o bônus, sobe o nível e o salário passa a ser o padrão do novo nível.</summary>
        public bool Promote(string id)
        {
            var d = Data.team.Find(m => m.id == id);
            if (!CanPromote(d)) return false;

            Data.cash -= Hiring.PromoteCost(d, Settings);
            d.xp -= Hiring.XpToPromote(d.seniority);
            d.seniority = Hiring.Next(d.seniority);
            d.payPercent = 100;
            Data.promotions++;
            CheckTier();
            return true;
        }

        /// <summary>Saves de antes do XP (ADR-0051): cada projeto feito vale 50 de XP.</summary>
        static void UpgradeXp(List<DeveloperDef> team)
        {
            foreach (var d in team)
                if (d.xp == 0 && d.projects > 0) d.xp = d.projects * 50;
        }

        void GrantXp(GameResult result, bool completed)
        {
            bool mentor = HasTechLead;
            int percent = Tools.EffectsOf(Data.upgrades).xpPercent;
            foreach (var d in Data.team)
            {
                result.StagesByDeveloper.TryGetValue(d.id, out int stages);
                // Quem "ensina bem" (ADR-0058) dá XP a mais aos outros; o melhor mentor da equipe vale.
                int teamPercent = 100;
                foreach (var o in Data.team)
                    if (o != d) teamPercent = Math.Max(teamPercent, Traits.Get(o.trait).TeamXpPercent);
                d.stagesDone += stages;
                // O XP das etapas já veio contado no quadro (ADR-0065); aqui entra só o do fechamento do projeto.
                if (result.XpByDeveloper.TryGetValue(d.id, out int earned))
                    d.xp += earned + Hiring.ProjectXpFor(d, completed, mentor) * percent / 100 * teamPercent / 100 * Traits.Get(d.trait).OwnXpPercent / 100;
                else
                    d.xp += Hiring.XpFor(d, stages, completed, mentor) * percent / 100 * teamPercent / 100 * Traits.Get(d.trait).OwnXpPercent / 100;
                d.projects++;
            }
        }

        // ---- Ferramentas (ADR-0053) ---------------------------------------------------------

        /// <summary>
        /// Estações de trabalho: o escritório cresce com o porte (ADR-0057). Save antigo com mais gente que o porte
        /// mantém uma mesa por pessoa.
        /// </summary>
        public int Seats => Math.Max(Tiers.SeatsFor(Data.tier), Data.team.Count);

        /// <summary>Contratar exige estação livre.</summary>
        public bool HasFreeSeat => Data.team.Count < Seats;

        public bool IsAiUnlocked(AiPlan plan) => Tiers.LevelOf(plan) <= Data.tier;

        public bool IsUpgradeUnlocked(string id)
        {
            var upgrade = Tools.Upgrade(id);
            return upgrade != null && !Tools.IsLegacyStaffing(id) && upgrade.Tier <= Data.tier;
        }

        // ---- Plano de IA: comprado por estágio, escolhido entre os comprados (ADR-0073) ---------

        /// <summary>A empresa já comprou o plano (Sem IA é sempre dela).</summary>
        public bool OwnsAiPlan(AiPlan plan) => plan == AiPlan.None || Data.aiPlansOwned.Contains(plan);

        /// <summary>O plano pode ser comprado agora: porte, o estágio anterior já comprado, caixa e sem contrato.</summary>
        public bool CanBuyAiPlan(AiPlan plan) =>
            plan != AiPlan.None && !OwnsAiPlan(plan) && CanChangeTeam && IsAiUnlocked(plan) && OwnsAiPlan(plan - 1) &&
            Data.cash >= Tools.AiPrice(plan, Settings);

        /// <summary>Compra o plano e já passa a usá-lo.</summary>
        public bool BuyAiPlan(AiPlan plan)
        {
            if (!CanBuyAiPlan(plan)) return false;

            Data.cash -= Tools.AiPrice(plan, Settings);
            Data.aiPlansOwned.Add(plan);
            Data.aiPlan = plan;
            return true;
        }

        /// <summary>Troca o plano em uso entre os comprados, sem custo; sem contrato ativo.</summary>
        public bool SetAiPlan(AiPlan plan)
        {
            if (!CanChangeTeam || Data.aiPlan == plan || !OwnsAiPlan(plan)) return false;

            Data.aiPlan = plan;
            return true;
        }

        /// <summary>Planejamento financeiro em Finanças (ADR-0059): projeção de caixa e orçamento das propostas.</summary>
        public bool HasCashPlanning => HasUpgrade(Tools.Erp);

        public bool HasUpgrade(string id) => Data.upgrades.Contains(id);

        public bool BuyUpgrade(string id)
        {
            var u = Tools.Upgrade(id);
            if (u == null || Tools.IsLegacyStaffing(id) || HasUpgrade(id) || IsBankrupt || HasActive || !CanTakeLevel(u)) return false;

            int price = Tools.UpgradePrice(u, Settings);
            if (Data.cash < price) return false;

            Data.cash -= price;
            Data.upgrades.Add(id);
            return true;
        }

        // ---- Linhas de melhoria (ADR-0067) --------------------------------------------------

        /// <summary>A empresa tem o item: licença assinada ou compra feita.</summary>
        public bool Owns(ToolDef t) => t != null && HasUpgrade(t.Id);

        /// <summary>Nível da linha: o mais alto que a empresa tem (0 = nenhum). Save antigo com um nível sem os de baixo fica no mais alto.</summary>
        public int LevelOf(ToolLine line)
        {
            int level = 0;
            foreach (var t in line.Levels)
                if (Owns(t)) level = t.Level;
            return level;
        }

        /// <summary>Próximo nível da linha, ou null quando a linha está completa.</summary>
        public ToolDef NextLevel(ToolLine line)
        {
            int level = LevelOf(line);
            return level < line.Levels.Length ? line.Levels[level] : null;
        }

        /// <summary>A linha aparece para compra: o porte libera o nível I.</summary>
        public bool IsLineUnlocked(ToolLine line) => line.Tier <= Data.tier;

        /// <summary>O nível pode entrar agora: o porte libera, e o nível anterior da linha já está na empresa.</summary>
        public bool CanTakeLevel(ToolDef t)
        {
            if (t == null || t.Tier > Data.tier) return false;
            var line = Tools.LineOf(t);
            return line == null || LevelOf(line) >= t.Level - 1;
        }

        /// <summary>Compra ou assina o próximo nível da linha.</summary>
        public bool TakeNextLevel(string lineId)
        {
            var line = Tools.FindLine(lineId);
            var next = line == null ? null : NextLevel(line);
            if (next == null) return false;
            return BuyUpgrade(next.Id);
        }

        /// <summary>Níveis de melhoria que a empresa tem, somando todas as linhas.</summary>
        public int LevelsOwned
        {
            get
            {
                int n = 0;
                foreach (var line in Tools.Lines) n += LevelOf(line);
                return n;
            }
        }

        /// <summary>Linhas com o próximo nível já liberado para comprar ou assinar.</summary>
        public int LevelsAvailable
        {
            get
            {
                int n = 0;
                foreach (var line in Tools.Lines)
                    if (CanTakeLevel(NextLevel(line))) n++;
                return n;
            }
        }

        /// <summary>Previsão por simulação no mural: no Fácil sempre; nas outras, com a melhoria comprada.</summary>
        public bool ForecastVisible => Settings.forecastVisible || HasUpgrade(Tools.ForecastUpgrade);

        /// <summary>Saves de antes das ferramentas: uma estação por pessoa, repositório assinado e, depois do 2º contrato, o assistente de IA (como a IA de antes).</summary>
        static void UpgradeTools(CompanyData d)
        {
            if (d.toolsReady) return;

            if (d.licenses == null) d.licenses = new List<string>();
            if (d.upgrades == null) d.upgrades = new List<string>();

            if (d.Contracts >= 2) d.aiPlan = AiPlan.Assistant;
            d.toolsReady = true;
        }

        /// <summary>
        /// Saves com assinaturas (ADR-0071, ADR-0073): toda licença assinada vira compra feita, sem cobrar, e o chat de IA,
        /// que saiu, some. O plano de IA em uso conta como comprado, com os estágios abaixo dele. Roda em todo load: não há
        /// mais assinatura, então a lista de licenças fica vazia.
        /// </summary>
        /// <summary>
        /// Saves de antes da beta.48 (ADR-0079): os salários passaram para a faixa de mercado, e todo o dinheiro da
        /// empresa sobe na mesma proporção dos valores fixos (caixa, histórico, contrato em
        /// andamento e o ranking), para a empresa não quebrar com a folha nova.
        /// </summary>
        static void UpgradeEconomy(CompanyData d)
        {
            if (d.economyReady) return;
            d.cash = Economy.Scale(d.cash);
            d.projectBudget = Economy.Scale(d.projectBudget);
            if (d.cashHistory != null)
                for (int i = 0; i < d.cashHistory.Count; i++) d.cashHistory[i] = Economy.Scale(d.cashHistory[i]);
            if (d.hasActive && d.active != null) d.active.value = Economy.Scale(d.active.value);
            if (d.competitors != null)
                foreach (var c in d.competitors) c.value = Economy.Scale(c.value);
            d.economyReady = true;
        }

        static void UpgradeToPurchases(CompanyData d)
        {
            // Save que já tinha passado por aqui (beta.42 em diante) pagou o repositório e a nuvem que tem.
            bool paid = d.purchasesReady;
            if (d.licenses == null) d.licenses = new List<string>();
            if (d.aiPlansOwned == null) d.aiPlansOwned = new List<AiPlan>();
            foreach (var id in d.licenses)
                if ((Tools.Upgrade(id) != null || Tools.IsRetiredAnalysis(id)) && !d.upgrades.Contains(id)) d.upgrades.Add(id);
            d.licenses.Clear();
            // Parte 6: a programação em par saiu com o trabalho em par; quem tinha fica com o dojo de código.
            if (d.upgrades.Remove(Tools.RetiredPairing) && !d.upgrades.Contains(Tools.Dojo)) d.upgrades.Add(Tools.Dojo);
            // Parte 6: repositório e nuvem saíram; quem comprou recebe o valor de volta, e a licença antiga sai sem devolução.
            if (d.upgrades.Remove(Tools.RetiredRepo) && paid) d.cash += Tools.RetiredRepoPrice;
            if (d.upgrades.Remove(Tools.RetiredCloud) && paid) d.cash += Tools.RetiredCloudPrice;
            for (var p = AiPlan.Assistant; p <= d.aiPlan; p++)
                if (!d.aiPlansOwned.Contains(p)) d.aiPlansOwned.Add(p);
            d.purchasesReady = true;
        }

        /// <summary>
        /// Saves de antes da beta.41 (ADR-0072): quem já fechou contrato pula as apresentações do escritório e do quadro,
        /// e as falas das mecânicas que a empresa já tinha. Só o que for novo daqui em diante aparece.
        /// </summary>
        static void UpgradeMentor(CompanyData d)
        {
            if (d.mentorSeen == null) d.mentorSeen = new List<string>();
            if (d.mentorReady) return;

            d.mentorReady = true;
            if (d.Contracts == 0 && !d.hasActive) return;

            var c = new Company(d);
            foreach (var t in MentorGuide.Topics)
                if (t.OnBoard == null && t.When(c) && !d.mentorSeen.Contains(t.Id)) d.mentorSeen.Add(t.Id);
            foreach (var t in CampaignTips.All)
                if (t.When(c) && !d.mentorSeen.Contains(t.Id)) d.mentorSeen.Add(t.Id);
        }

        /// <summary>A fala do mentor já apareceu nesta empresa.</summary>
        public bool HasSeenMentor(string id) => Data.mentorSeen != null && Data.mentorSeen.Contains(id);

        /// <summary>Marca a fala como vista (o escritório salva depois).</summary>
        public void MarkMentorSeen(string id)
        {
            if (Data.mentorSeen == null) Data.mentorSeen = new List<string>();
            if (!Data.mentorSeen.Contains(id)) Data.mentorSeen.Add(id);
        }

        // ---- Ranking -----------------------------------------------------------------------

        /// <summary>Valor da empresa no ranking: o caixa de hoje (ADR-0106, etapa 5). A reputação tem o ranking dela.</summary>
        public int MarketValue => Data.cash;

        /// <summary>Ranking por reputação (o principal, como antes).</summary>
        public List<RankingEntry> Ranking => RankingBy(RankingKind.Reputation);

        public List<RankingEntry> RankingBy(RankingKind kind) =>
            Gameplay.Ranking.Of(Data.name, ReputationPoints, MarketValue, Data.competitors, kind, CampaignRules.PointsPerReputation);

        public int ReputationPoints => Data.hasReputationPoints ? Data.reputationPoints : Data.reputation * CampaignRules.PointsPerReputation;

        internal void SetReputationPoints(int points)
        {
            Data.reputationPoints = points;
            Data.hasReputationPoints = true;
            Data.reputation = Math.Max(0, Math.Min(100, points / CampaignRules.PointsPerReputation));
        }

        public int Position => Gameplay.Ranking.PositionOf(Ranking);

        public int ValuePosition => Gameplay.Ranking.PositionOf(RankingBy(RankingKind.MarketValue));

        // ---- Contrato ----------------------------------------------------------------------

        /// <summary>Aceita a proposta e recebe o sinal. Falha se já há contrato, se faliu ou se a proposta não está no mural.</summary>
        public bool Accept(string offerId)
        {
            if (HasActive || IsBankrupt) return false;

            var offer = Offers.Find(o => o.id == offerId);
            if (offer == null) return false;

            // Nenhum contrato exige compra (parte 6): aceitar só recebe o sinal.
            Data.cash += offer.Deposit;

            offer.contextualCampaignEvents = offer.projectResults;
            UpgradeStaffing();
            Data.active = offer;
            Data.hasActive = true;
            Data.projectBudget = Data.cash;
            ClearBoard();
            return true;
        }

        /// <summary>
        /// O quadro do contrato como ele está agora (ADR-0082): o projeto montado com a semente do contrato, o caixa
        /// da empresa e as jogadas do diário repetidas. Sem contrato aberto, null.
        /// </summary>
        public GameState ResumeProject()
        {
            var def = CreateProject();
            if (def == null) return null;
            var state = new GameState(def);
            state.UseCompanyCash();
            state.Replay(Data.boardJournal);
            return state;
        }

        /// <summary>Guarda as jogadas do quadro aberto (o jogo salva a empresa logo depois).</summary>
        public void SaveBoard(GameState state)
        {
            if (!HasActive || state == null) return;
            Data.boardJournal = new List<string>(state.Journal);
        }

        void ClearBoard()
        {
            Data.boardSeed = 0;
            Data.boardJournal = new List<string>();
        }

        /// <summary>O quadro do contrato: escopo da proposta, riscos da campanha, equipe da empresa, caixa como verba.</summary>
        public PhaseDefinition CreateProject()
        {
            if (!HasActive) return null;

            var def = OfficeContent.ProjectFor(Data.active, Data.projectBudget, Data.difficulty, BuildTeamDef());
            // A semente fica com o contrato (ADR-0082): o quadro refeito com ela e com o diário volta igual.
            if (Data.boardSeed == 0) Data.boardSeed = 1 + (Environment.TickCount & 0x3FFFFFFF);
            def.seed = Data.boardSeed;
            def.restInOffice = true;
            def.stalledAlert = HasUpgrade(Tools.StalledUpgrade);
            def.flowDiagram = HasUpgrade(Tools.FlowDiagram);
            return def;
        }

        /// <summary>Previsão de uma proposta com o caixa, a equipe e a dificuldade de agora.</summary>
        public OfferForecast ForecastOf(ProjectOffer offer, int runs = Forecast.DefaultRuns) =>
            Forecast.Of(offer, Data.cash + offer.Deposit, runs, Data.difficulty, BuildTeamDef(offer.rulesVersion), true);

        /// <summary>
        /// Fecha o contrato: caixa = o que sobrou da verba + acerto do cliente. Sem banco (beta.76), caixa negativo no
        /// acerto é falência.
        /// </summary>
        public ContractSettlement Settle(GameResult result)
        {
            if (!HasActive || result == null) return null;

            var s = Contract.Settle(Data.active, result, Data.projectBudget);
            Data.cash = result.BudgetLeft + s.Payment;
            s.days = result.DaysPlayed;
            s.deadline = Data.active.days;

            s.reputationBefore = ReputationPoints;
            if (Data.active.projectResults || Data.hasReputationPoints)
            {
                // ADR-0106: na campanha a reputação vem da nota do cliente, não da pontuação do quadro.
                int gain = result.Rating != null ? ClientRating.ReputationPoints(result) : result.Score;
                SetReputationPoints(checked(s.reputationBefore + gain));
            }
            else Data.reputation = CampaignRules.ReputationAfter(Data.reputation, s.completed, result.Stars);
            s.reputationAfter = ReputationPoints;
            if (s.completed) Data.completed++;
            else Data.failed++;
            Data.onTimeStreak = s.completed && !s.deliveredLate ? Data.onTimeStreak + 1 : 0;
            GrantXp(result, s.completed);
            if (Data.active.projectResults && result.Wellbeing.Count > 0)
                Data.wellbeing = new List<DeveloperWellbeing>(result.Wellbeing);
            if (Data.active.projectResults)
            {
                Data.campaignWeeksPlayed += result.DaysPlayed;
                int scope = result.ContractCards > 0 ? result.ContractCards : result.TotalCards;
                if (s.completed) Gameplay.Ranking.EvolveCampaign(Data.competitors, Data.completed, scope);
            }
            else Gameplay.Ranking.Evolve(Data.competitors, Data.Contracts);
            ProjectStory.Fill(s, result, Data.active, Data.team);
            s.positionAfter = Position;
            s.cashAfter = Data.cash;
            s.valueAfter = MarketValue;
            s.valuePositionAfter = ValuePosition;

            Data.hasActive = false;
            UpgradeStaffing();
            ClearBoard();
            Data.active = new ProjectOffer();
            Data.hired.Clear();
            Data.recruitRoster.Clear();
            Data.interviewed.Clear();
            Data.recruitRound = Data.Contracts;
            Data.variedCandidates = true;
            Data.last = s;
            Data.hasLast = true;
            Data.history.Add(s);
            if (Data.history.Count > HistorySize) Data.history.RemoveAt(0);
            Data.bankrupt = Data.cash < 0;
            Data.cashHistory.Add(Data.cash);
            if (Data.cashHistory.Count > CashHistorySize) Data.cashHistory.RemoveAt(0);
            CheckTier();
            CompanyMilestones.Count(Data, s);
            s.milestones = CompanyMilestones.Check(this);
            return s;
        }

    }
}
