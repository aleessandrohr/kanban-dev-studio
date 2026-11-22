using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Dados salvos da empresa (JsonUtility: só campos públicos, sem nulos em classes).</summary>
    [Serializable]
    public class CompanyData
    {
        /// <summary>3: campanha com dificuldade, banco, ranking e equipe própria (Fase 8). Saves antigos viram empresa nova.</summary>
        public const int CurrentVersion = 4;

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
        public int debt;
        public int interestPaid;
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
        /// <summary>Empréstimos parcelados em aberto (ADR-0050).</summary>
        public List<Loan> loans = new List<Loan>();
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
        /// <summary>Vaga aberta no RH (ADR-0058) e a rodada em que foi aberta; fechar um contrato troca a rodada e fecha a vaga.</summary>
        public bool recruiting;
        public int recruitRound;
        /// <summary>Candidatos já entrevistados: o traço deles aparece.</summary>
        public List<string> interviewed = new List<string>();
        /// <summary>Rodadas de investimento aceitas (ADR-0058) e a parte da empresa que os investidores têm, em %.</summary>
        public List<string> rounds = new List<string>();
        public int equity;
        /// <summary>Lucro já repassado aos investidores na campanha.</summary>
        public int dividendsPaid;
        /// <summary>Falso em saves de antes dos traços: o construtor dá um traço a cada pessoa uma vez.</summary>
        public bool traitsReady;
        /// <summary>Caixa no fim de cada projeto, o mais recente no fim (ADR-0059); o primeiro ponto é o caixa inicial.</summary>
        public List<int> cashHistory = new List<int>();

        public int Contracts => completed + failed;
    }

    /// <summary>
    /// A empresa da campanha (ADR-0021 a ADR-0027, ADR-0043): caixa, reputação, dívida, equipe, ranking e o
    /// contrato em andamento. O quadro do contrato usa o caixa como verba e o crédito do banco quando o caixa zera.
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
            Gameplay.Ranking.Upgrade(Data.competitors, Data.Contracts);
            UpgradeXp(Data.team);
            UpgradeTools(Data);
            UpgradeToPurchases(Data);
            UpgradeMentor(Data);
            UpgradeTiers(Data);
            UpgradeTraits(Data);
            UpgradeEconomy(Data);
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
        /// <summary>Quantos projetos o banco guarda no histórico.</summary>
        public const int HistorySize = 8;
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
            OfficeContent.OffersFor(Data.Contracts, Data.reputation, Data.difficulty, BuildTeamDef(), Tiers.TemplateFor(Data.tier), Data.tier);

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
        public TeamDef BuildTeamDef()
        {
            var ai = Tools.Ai(Data.aiPlan);
            return new TeamDef
            {
                members = Data.team.ToArray(),
                initialWellbeing = Data.wellbeing.ToArray(),
                campaignWeeksPlayed = Data.campaignWeeksPlayed,
                absenceChance = 0.12,
                weekly = true,
                salaryPercent = Settings.salaryPercent,
                recurringPerWeek = Tools.WeeklyCost(Data.upgrades, Data.aiPlan, Data.team),
                levels = Hiring.LevelsFor(Settings),
                aiAvailable = Data.aiPlan != AiPlan.None,
                // Sem assinatura (ADR-0073): o plano de IA é comprado, e usar não custa por dia.
                aiLicensePerDay = 0,
                aiDevPercent = ai.DevPercent,
                aiTestPercent = ai.TestPercent,
                aiUnreviewedBugModifier = ai.UnreviewedBug,
                aiReviewedBugModifier = ai.ReviewedBug,
                tools = Tools.EffectsOf(Data.upgrades),
                // Na campanha a escala é manual; a melhoria "Automação da escala" libera o automático por papel (ADR-0068).
                automaticStaffing = false
            };
        }

        public int Payroll => new TeamState(BuildTeamDef()).BasePayroll;
        public int WeeklyOperatingCost => Payroll + Tools.WeeklyCost(Data.upgrades, Data.aiPlan, Data.team);

        public List<DeveloperDef> Candidates =>
            Hiring.CandidatesFor(Data.Contracts, Tiers.SeniorsFor(Data.tier)).FindAll(c => !Data.hired.Contains(c.id));

        public bool CanChangeTeam => !HasActive && !IsBankrupt;

        public bool HasTechLead => Data.team.Exists(m => m.seniority == Seniority.TechLead);

        public bool Hire(string candidateId)
        {
            var c = Candidates.Find(d => d.id == candidateId);
            if (c == null || !CanChangeTeam || !HasFreeSeat || !IsRecruiting) return false;

            int cost = Hiring.HireCost(c, Settings);
            if (Data.cash < cost) return false;

            Data.cash -= cost;
            Data.team.Add(c);
            Data.hired.Add(c.id);
            Data.recruiting = false;
            return true;
        }

        // ---- RH: vaga e entrevista (ADR-0058) -----------------------------------------------

        /// <summary>Há vaga aberta nesta rodada: os candidatos aparecem.</summary>
        public bool IsRecruiting => Data.recruiting && Data.recruitRound == Data.Contracts;

        public int RecruitCost => Hiring.RecruitCost(Settings);

        public int InterviewCost => Hiring.InterviewCost(Settings);

        public bool CanOpenVacancy => CanChangeTeam && HasFreeSeat && !IsRecruiting && Data.cash >= RecruitCost;

        /// <summary>Paga o RH para anunciar a vaga e fazer a triagem: os candidatos da rodada aparecem até alguém ser contratado.</summary>
        public bool OpenVacancy()
        {
            if (!CanOpenVacancy) return false;

            Data.cash -= RecruitCost;
            Data.recruiting = true;
            Data.recruitRound = Data.Contracts;
            Data.interviewed.Clear();
            return true;
        }

        public bool IsInterviewed(string candidateId) => Data.interviewed.Contains(candidateId);

        /// <summary>Entrevista técnica: revela o traço do candidato antes da contratação.</summary>
        public bool Interview(string candidateId)
        {
            if (!IsRecruiting || IsInterviewed(candidateId) || Data.cash < InterviewCost || !Candidates.Exists(d => d.id == candidateId)) return false;

            Data.cash -= InterviewCost;
            Data.interviewed.Add(candidateId);
            return true;
        }

        // ---- Investidores (ADR-0058) ---------------------------------------------------------

        /// <summary>Rodadas que o porte já abriu e a empresa ainda não aceitou.</summary>
        public List<InvestorRound> InvestorOffers =>
            new List<InvestorRound>(Array.FindAll(Investors.All, r => r.Tier <= Data.tier && !Data.rounds.Contains(r.Id)));

        public bool HasRound(string id) => Data.rounds.Contains(id);

        /// <summary>Parte da empresa que continua com quem fundou, em %.</summary>
        public int Ownership => 100 - Data.equity;

        /// <summary>Aceita a rodada entre projetos: o dinheiro entra e os investidores ficam com a parte combinada.</summary>
        public bool TakeInvestment(string id)
        {
            var r = Investors.Find(id);
            if (r == null || !CanChangeTeam || HasRound(id) || r.Tier > Data.tier) return false;

            Data.cash += Investors.CashOf(r, Settings);
            Data.equity += r.Percent;
            Data.rounds.Add(id);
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

        /// <summary>Pode promover agora: XP suficiente, entre projetos, caixa para o bônus e no máximo um Tech Lead.</summary>
        public bool CanPromote(DeveloperDef d) =>
            d != null && CanChangeTeam && Hiring.CanPromote(d) && Data.cash >= Hiring.PromoteCost(d, Settings) &&
            !(d.seniority == Seniority.Senior && (HasTechLead || !Tiers.TechLeadFor(Data.tier)));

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

        public bool IsUpgradeUnlocked(string id) => Tiers.UpgradeLevel(id) <= Data.tier;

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
            if (u == null || HasUpgrade(id) || IsBankrupt || HasActive || !CanTakeLevel(u)) return false;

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
        /// empresa sobe na mesma proporção dos valores fixos (caixa, dívida, empréstimos, histórico, contrato em
        /// andamento e o ranking), para a empresa não quebrar com a folha nova.
        /// </summary>
        static void UpgradeEconomy(CompanyData d)
        {
            if (d.economyReady) return;
            d.cash = Economy.Scale(d.cash);
            d.debt = Economy.Scale(d.debt);
            d.projectBudget = Economy.Scale(d.projectBudget);
            if (d.cashHistory != null)
                for (int i = 0; i < d.cashHistory.Count; i++) d.cashHistory[i] = Economy.Scale(d.cashHistory[i]);
            if (d.loans != null)
                foreach (var l in d.loans)
                {
                    l.principal = Economy.Scale(l.principal);
                    l.total = Economy.Scale(l.total);
                    l.paidAmount = Economy.Scale(l.paidAmount);
                }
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
                if (Tools.Upgrade(id) != null && !d.upgrades.Contains(id)) d.upgrades.Add(id);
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
        }

        /// <summary>A fala do mentor já apareceu nesta empresa.</summary>
        public bool HasSeenMentor(string id) => Data.mentorSeen != null && Data.mentorSeen.Contains(id);

        /// <summary>Marca a fala como vista (o escritório salva depois).</summary>
        public void MarkMentorSeen(string id)
        {
            if (Data.mentorSeen == null) Data.mentorSeen = new List<string>();
            if (!Data.mentorSeen.Contains(id)) Data.mentorSeen.Add(id);
        }

        // ---- Banco -------------------------------------------------------------------------

        /// <summary>Limite de crédito pela reputação (ADR-0025).</summary>
        public int CreditLimit => Settings.creditBase + Math.Max(CampaignRules.StartReputation, Data.reputation) * Settings.creditPerReputation;

        /// <summary>O que falta pagar dos empréstimos parcelados.</summary>
        public int LoanBalance => Loans.Balance(Data.loans);

        /// <summary>Tudo o que a empresa deve: dívida de emergência mais os empréstimos.</summary>
        public int TotalDebt => Data.debt + LoanBalance;

        /// <summary>O limite vale para a dívida de emergência e os empréstimos juntos (ADR-0050).</summary>
        public int CreditAvailable => Math.Max(0, CreditLimit - TotalDebt);

        public List<LoanOffer> LoanOffers => Loans.OffersFor(Settings);

        /// <summary>Contrata um empréstimo entre projetos, se couber no limite.</summary>
        public bool TakeLoan(string offerId)
        {
            var o = LoanOffers.Find(x => x.Id == offerId);
            if (o == null || IsBankrupt || HasActive || o.Total > CreditAvailable) return false;

            Data.loans.Add(Loans.From(o));
            Data.cash += o.Principal;
            return true;
        }

        /// <summary>Quita o empréstimo de uma vez, pagando o que falta, se houver caixa.</summary>
        public bool PayOffLoan(int index)
        {
            if (index < 0 || index >= Data.loans.Count) return false;

            var l = Data.loans[index];
            if (Data.cash < l.Remaining) return false;

            Data.cash -= l.Remaining;
            Data.loans.RemoveAt(index);
            CheckTier();
            return true;
        }

        public int DailyInterest => (int)Math.Ceiling(Data.debt * Settings.DailyRate);

        /// <summary>Crédito de emergência do quadro: o limite desconta o que falta pagar dos empréstimos.</summary>
        public CreditLine CreateCredit() => new CreditLine
        {
            Limit = Math.Max(0, CreditLimit - LoanBalance),
            DailyRate = Settings.DailyRate,
            Debt = Data.debt,
            WeeklyInstallments = Loans.Schedule(Data.loans)
        };

        public int Borrow(int amount)
        {
            if (IsBankrupt) return 0;

            int a = Math.Max(0, Math.Min(amount, CreditAvailable));
            Data.debt += a;
            Data.cash += a;
            return a;
        }

        public int Repay(int amount)
        {
            int a = Math.Max(0, Math.Min(amount, Math.Min(Data.debt, Data.cash)));
            Data.debt -= a;
            Data.cash -= a;
            // Entre projetos, quitar pode completar a meta "sem dívidas"; no acerto do contrato, o Settle confere no fim.
            if (!HasActive) CheckTier();
            return a;
        }

        // ---- Ranking -----------------------------------------------------------------------

        /// <summary>Caixa menos dívida, mais a reputação (ADR-0048).</summary>
        public int MarketValue => Gameplay.Ranking.MarketValue(Data.cash, TotalDebt, Data.reputation);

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

            Data.active = offer;
            Data.hasActive = true;
            Data.projectBudget = Data.cash;
            ClearBoard();
            return true;
        }

        /// <summary>
        /// O quadro do contrato como ele está agora (ADR-0082): o projeto montado com a semente do contrato, o crédito
        /// do banco e as jogadas do diário repetidas. Sem contrato aberto, null.
        /// </summary>
        public GameState ResumeProject()
        {
            var def = CreateProject();
            if (def == null) return null;
            var state = new GameState(def);
            state.UseCredit(CreateCredit());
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
            Forecast.Of(offer, Data.cash + offer.Deposit, runs, Data.difficulty, BuildTeamDef(), CreateCredit);

        /// <summary>
        /// Fecha o contrato: caixa = o que sobrou da verba + acerto do cliente; a dívida vem do crédito usado;
        /// metade do lucro abate a dívida; caixa negativo pede ao banco; sem limite, falência (ADR-0026).
        /// </summary>
        public ContractSettlement Settle(GameResult result, CreditLine credit = null)
        {
            if (!HasActive || result == null) return null;

            var s = Contract.Settle(Data.active, result, Data.projectBudget);
            if (credit != null) ApplyCredit(s, credit);
            Data.cash = result.BudgetLeft + s.Payment;
            s.days = result.DaysPlayed;
            s.deadline = Data.active.days;
            PayInvestors(s);
            AutoRepay(s);
            if (result.Weekly && credit != null)
            {
                for (int week = 0; week < result.DaysPlayed; week++) RecordInstallments(s, false);
            }
            else if (!result.Weekly) RecordInstallments(s, true);
            CoverNegativeCash();

            s.reputationBefore = ReputationPoints;
            if (Data.active.projectResults || Data.hasReputationPoints)
            {
                SetReputationPoints(checked(s.reputationBefore + result.Score));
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
            s.positionAfter = Position;
            s.cashAfter = Data.cash;

            Data.hasActive = false;
            ClearBoard();
            Data.active = new ProjectOffer();
            Data.hired.Clear();
            Data.last = s;
            Data.hasLast = true;
            Data.history.Add(s);
            if (Data.history.Count > HistorySize) Data.history.RemoveAt(0);
            Data.bankrupt = Data.cash < 0;
            Data.cashHistory.Add(Data.cash);
            if (Data.cashHistory.Count > CashHistorySize) Data.cashHistory.RemoveAt(0);
            CheckTier();
            return s;
        }

        void ApplyCredit(ContractSettlement s, CreditLine credit)
        {
            s.borrowed = credit.Borrowed;
            s.interest = credit.InterestPaid;
            s.cost += credit.Borrowed - credit.InstallmentsPaid;
            Data.debt = credit.Debt;
            Data.interestPaid += credit.InterestPaid;
        }

        /// <summary>Os investidores levam a parte deles do lucro do projeto (ADR-0058); projeto no prejuízo não paga nada.</summary>
        void PayInvestors(ContractSettlement s)
        {
            if (s.Profit <= 0 || Data.equity <= 0) return;

            s.investors = s.Profit * Data.equity / 100;
            Data.cash -= s.investors;
            Data.dividendsPaid += s.investors;
        }

        void AutoRepay(ContractSettlement s)
        {
            if (s.Profit <= 0 || Data.debt <= 0) return;

            int share = s.Profit * CampaignRules.AutoRepayPercent / 100;
            s.repaid = Repay(share);
        }

        /// <summary>Cobra a parcela de cada empréstimo; se o caixa não cobre, o banco empresta a diferença (emergência).</summary>
        void RecordInstallments(ContractSettlement s, bool deductCash)
        {
            foreach (var l in Data.loans)
            {
                int p = l.NextInstallment;
                l.paidAmount += p;
                l.paidInstallments++;
                if (deductCash) Data.cash -= p;
                s.loanPaid += p;
            }
            Data.loans.RemoveAll(l => l.IsPaid);
        }

        void CoverNegativeCash()
        {
            if (Data.cash < 0) Borrow(-Data.cash);
        }
    }
}
