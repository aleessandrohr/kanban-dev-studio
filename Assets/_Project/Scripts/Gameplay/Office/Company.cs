using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Dados salvos da empresa (JsonUtility: só campos públicos, sem nulos em classes).</summary>
    [Serializable]
    public class CompanyData
    {
        /// <summary>3: campanha com dificuldade, banco, ranking e equipe própria (Fase 8). Saves antigos viram empresa nova.</summary>
        public const int CurrentVersion = 3;

        public int version = CurrentVersion;
        /// <summary>Id do save (vários saves, um por empresa); vazio até o primeiro salvamento.</summary>
        public string id = "";
        /// <summary>Data e hora local do último salvamento, para o menu mostrar o save mais recente.</summary>
        public string savedAt = "";
        public string name = Company.DefaultName;
        public Difficulty difficulty = Difficulty.Normal;
        public int cash;
        public int reputation = CampaignRules.StartReputation;
        public int debt;
        public int interestPaid;
        public bool bankrupt;
        public int completed;
        public int failed;
        public bool hasActive;
        public ProjectOffer active = new ProjectOffer();
        /// <summary>Caixa com que o quadro do contrato começa (caixa + sinal).</summary>
        public int projectBudget;
        public bool hasLast;
        public ContractSettlement last = new ContractSettlement();
        public List<DeveloperDef> team = new List<DeveloperDef>();
        public List<Competitor> competitors = new List<Competitor>();
        /// <summary>Candidatos da rodada atual já contratados (somem da lista).</summary>
        public List<string> hired = new List<string>();
        /// <summary>Empréstimos parcelados em aberto (ADR-0050).</summary>
        public List<Loan> loans = new List<Loan>();
        /// <summary>Acerto dos últimos projetos, o mais recente no fim (no máximo <see cref="Company.HistorySize"/>).</summary>
        public List<ContractSettlement> history = new List<ContractSettlement>();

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
            Gameplay.Ranking.Upgrade(Data.competitors, Data.Contracts);
            UpgradeXp(Data.team);
        }

        public const string DefaultName = "MINHA EMPRESA";
        public const int MaxNameLength = 22;
        /// <summary>Quantos projetos o banco guarda no histórico.</summary>
        public const int HistorySize = 8;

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
            competitors = Gameplay.Ranking.Start()
        };

        public CampaignSettings Settings => CampaignRules.For(Data.difficulty);
        public int Cash => Data.cash;
        public bool HasActive => Data.hasActive;
        public bool IsBankrupt => Data.bankrupt;
        public ProjectOffer Active => Data.hasActive ? Data.active : null;
        public ContractSettlement Last => Data.hasLast ? Data.last : null;

        public List<ProjectOffer> Offers => OfficeContent.OffersFor(Data.Contracts, Data.reputation, Data.difficulty, BuildTeamDef());

        // ---- Equipe ------------------------------------------------------------------------

        /// <summary>A equipe da empresa com os salários da dificuldade da campanha.</summary>
        public TeamDef BuildTeamDef() => new TeamDef
        {
            members = Data.team.ToArray(),
            levels = Hiring.LevelsFor(Settings),
            aiAvailable = ProjectTemplates.AiUnlocked(Data.Contracts)
        };

        public int Payroll => new TeamState(BuildTeamDef()).DailyCost();

        public List<DeveloperDef> Candidates => Hiring.CandidatesFor(Data.Contracts).FindAll(c => !Data.hired.Contains(c.id));

        public bool CanChangeTeam => !HasActive && !IsBankrupt;

        public bool HasTechLead => Data.team.Exists(m => m.seniority == Seniority.TechLead);

        public bool Hire(string candidateId)
        {
            var c = Candidates.Find(d => d.id == candidateId);
            if (c == null || !CanChangeTeam || Data.team.Count >= CampaignRules.MaxTeam) return false;

            int cost = Hiring.HireCost(c, Settings);
            if (Data.cash < cost) return false;

            Data.cash -= cost;
            Data.team.Add(c);
            Data.hired.Add(c.id);
            return true;
        }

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
            return true;
        }

        /// <summary>Pode promover agora: XP suficiente, entre projetos, caixa para o bônus e no máximo um Tech Lead.</summary>
        public bool CanPromote(DeveloperDef d) =>
            d != null && CanChangeTeam && Hiring.CanPromote(d) && Data.cash >= Hiring.PromoteCost(d, Settings) &&
            !(d.seniority == Seniority.Senior && HasTechLead);

        /// <summary>Promove: paga o bônus, sobe o nível e o salário passa a ser o padrão do novo nível.</summary>
        public bool Promote(string id)
        {
            var d = Data.team.Find(m => m.id == id);
            if (!CanPromote(d)) return false;

            Data.cash -= Hiring.PromoteCost(d, Settings);
            d.xp -= Hiring.XpToPromote(d.seniority);
            d.seniority = Hiring.Next(d.seniority);
            d.payPercent = 100;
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
            foreach (var d in Data.team)
            {
                result.StagesByDeveloper.TryGetValue(d.id, out int stages);
                d.xp += Hiring.XpFor(d, stages, completed, mentor);
                d.projects++;
            }
        }

        // ---- Banco -------------------------------------------------------------------------

        /// <summary>Limite de crédito pela reputação (ADR-0025).</summary>
        public int CreditLimit => Settings.creditBase + Data.reputation * Settings.creditPerReputation;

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
            return true;
        }

        public int DailyInterest => (int)Math.Ceiling(Data.debt * Settings.DailyRate);

        /// <summary>Crédito de emergência do quadro: o limite desconta o que falta pagar dos empréstimos.</summary>
        public CreditLine CreateCredit() => new CreditLine { Limit = Math.Max(0, CreditLimit - LoanBalance), DailyRate = Settings.DailyRate, Debt = Data.debt };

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
            return a;
        }

        // ---- Ranking -----------------------------------------------------------------------

        /// <summary>Caixa menos dívida, mais a reputação (ADR-0048).</summary>
        public int MarketValue => Gameplay.Ranking.MarketValue(Data.cash, TotalDebt, Data.reputation);

        /// <summary>Ranking por reputação (o principal, como antes).</summary>
        public List<RankingEntry> Ranking => RankingBy(RankingKind.Reputation);

        public List<RankingEntry> RankingBy(RankingKind kind) =>
            Gameplay.Ranking.Of(Data.name, Data.reputation, MarketValue, Data.competitors, kind);

        public int Position => Gameplay.Ranking.PositionOf(Ranking);

        public int ValuePosition => Gameplay.Ranking.PositionOf(RankingBy(RankingKind.MarketValue));

        // ---- Contrato ----------------------------------------------------------------------

        /// <summary>Aceita a proposta e recebe o sinal. Falha se já há contrato, se faliu ou se a proposta não está no mural.</summary>
        public bool Accept(string offerId)
        {
            if (HasActive || IsBankrupt) return false;

            var offer = Offers.Find(o => o.id == offerId);
            if (offer == null) return false;

            Data.active = offer;
            Data.hasActive = true;
            Data.cash += offer.Deposit;
            Data.projectBudget = Data.cash;
            return true;
        }

        /// <summary>O quadro do contrato: escopo da proposta, riscos da campanha, equipe da empresa, caixa como verba.</summary>
        public PhaseDefinition CreateProject() =>
            HasActive ? OfficeContent.ProjectFor(Data.active, Data.projectBudget, Data.difficulty, BuildTeamDef()) : null;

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
            AutoRepay(s);
            PayInstallments(s);
            CoverNegativeCash();

            s.reputationBefore = Data.reputation;
            Data.reputation = CampaignRules.ReputationAfter(Data.reputation, s.completed, result.Stars);
            s.reputationAfter = Data.reputation;
            if (s.completed) Data.completed++;
            else Data.failed++;
            GrantXp(result, s.completed);
            Gameplay.Ranking.Evolve(Data.competitors, Data.Contracts);

            Data.hasActive = false;
            Data.active = new ProjectOffer();
            Data.hired.Clear();
            Data.last = s;
            Data.hasLast = true;
            Data.history.Add(s);
            if (Data.history.Count > HistorySize) Data.history.RemoveAt(0);
            Data.bankrupt = Data.cash < 0;
            return s;
        }

        void ApplyCredit(ContractSettlement s, CreditLine credit)
        {
            s.borrowed = credit.Borrowed;
            s.interest = credit.InterestPaid;
            s.cost += credit.Borrowed;
            Data.debt = credit.Debt;
            Data.interestPaid += credit.InterestPaid;
        }

        void AutoRepay(ContractSettlement s)
        {
            if (s.Profit <= 0 || Data.debt <= 0) return;

            int share = s.Profit * CampaignRules.AutoRepayPercent / 100;
            s.repaid = Repay(share);
        }

        /// <summary>Cobra a parcela de cada empréstimo; se o caixa não cobre, o banco empresta a diferença (emergência).</summary>
        void PayInstallments(ContractSettlement s)
        {
            foreach (var l in Data.loans)
            {
                int p = l.NextInstallment;
                l.paidAmount += p;
                l.paidInstallments++;
                Data.cash -= p;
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
