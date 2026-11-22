using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Uma pessoa da equipe em jogo.</summary>
    public class Developer
    {
        public readonly DeveloperDef Def;

        /// <summary>Cartão em que a pessoa está (null = livre). O jogo decide ao começar o dia de trabalho (ADR-0063).</summary>
        internal readonly List<string> Assigned = new List<string>();

        public string CardId
        {
            get => Assigned.Count > 0 ? Assigned[0] : null;
            internal set
            {
                Assigned.Clear();
                if (value != null) Assigned.Add(value);
            }
        }

        public int AssignedCount => Assigned.Count;
        public bool HasCard(string id) => Assigned.Contains(id);

        /// <summary>Trocou de cartão no meio de uma etapa: rende menos no próximo dia de trabalho.</summary>
        public bool SwitchedContext { get; internal set; }

        /// <summary>0 a 100 (ADR-0033). Trabalhar gasta; ficar livre, folgar ou tirar férias recupera.</summary>
        public int Stamina { get; internal set; } = 100;

        /// <summary>Moral da pessoa, 0 a 100: a felicidade dela (ADR-0063). Bug e atraso baixam; etapa terminada e folga sobem.</summary>
        public int Morale { get; internal set; }

        /// <summary>Entrou no cartão para ajudar quem já estava (par); sai no próximo arranjo da equipe.</summary>
        public bool Helping { get; internal set; }

        /// <summary>
        /// Hora extra de hoje (ADR-0063): entra sozinha no dia seguinte a um atraso, para terminar o cartão.
        /// Rende 150%, cansa o quádruplo, custa 150% e baixa a moral. Vale um dia.
        /// </summary>
        public bool Overtime { get; internal set; }

        /// <summary>Atrasou hoje: amanhã entra em hora extra.</summary>
        internal bool OvertimeNext;

        /// <summary>Folga dada pelo jogador: não trabalha hoje, recupera stamina e moral; volta no dia seguinte.</summary>
        public bool Resting { get; internal set; }

        /// <summary>Faltou hoje, sem aviso (ADR-0063): mais provável com a moral baixa.</summary>
        public bool Absent { get; internal set; }
        internal bool PartialAbsence;
        internal int BugCount;
        internal int LastBugMoraleWeek;

        /// <summary>Dias de férias que faltam, contando hoje (0 = trabalhando).</summary>
        public int VacationDaysLeft { get; internal set; }

        /// <summary>Férias marcadas: começam em tantos dias (0 = nenhuma marcada).</summary>
        public int VacationStartsIn { get; internal set; }

        /// <summary>Trabalha com a IA do plano da empresa (ADR-0037, ADR-0063): todos ou ninguém.</summary>
        public bool UsingAi { get; internal set; }

        /// <summary>Etapas de cartão que a pessoa ajudou a terminar nesta partida (XP da campanha, ADR-0051).</summary>
        public int StagesDone { get; internal set; }

        /// <summary>XP ganho nesta partida, etapa a etapa (ADR-0065); entra na carreira no fim do projeto.</summary>
        public int XpEarned { get; internal set; }

        /// <summary>O que fez no último dia de trabalho: cartão e pontos (null = não trabalhou).</summary>
        public string LastCardId { get; internal set; }
        public int LastPoints { get; internal set; }

        public Developer(DeveloperDef def)
        {
            Def = def;
        }

        public string Id => Def.id;
        public string Name => Def.name;
        public bool IsFree => CardId == null;
        public bool OnVacation => VacationDaysLeft > 0;
        public bool WorksToday => !Resting && !Absent && !OnVacation;
        public bool AbsentLastWeek { get; internal set; }
        public bool NeedsVacation => Stamina < TeamState.VacationRecommendedBelow && !OnVacation && VacationStartsIn == 0;
        public bool IsTired => Stamina < TeamState.TiredBelow;
        public bool IsExhausted => Stamina < TeamState.ExhaustedBelow;
        public bool IsUnhappy => Morale < TeamState.LowMoraleBelow;
    }

    /// <summary>Papel na escala (ADR-0068): cada um pode ser manual ou automático.</summary>
    public enum StaffRole
    {
        Dev,
        Review,
        Qa
    }

    /// <summary>Como a pessoa aparece no menu de responsável do cartão (ADR-0074).</summary>
    public enum AssignOption
    {
        /// <summary>Já está no cartão: clicar tira.</summary>
        OnCard,
        /// <summary>Livre, e o cartão está vazio: clicar põe no cartão.</summary>
        Free,
        /// <summary>Livre, e o cartão já tem alguém: clicar põe esta pessoa no lugar (a outra fica livre).</summary>
        Replace,
        /// <summary>Está em outro cartão: clicar traz para cá (pode custar a troca de contexto).</summary>
        Switch,
        /// <summary>De folga, de férias ou faltou: não trabalha hoje.</summary>
        Away,
        Full,
        WrongArea,
        Automatic,
        Unavailable,
    }

    /// <summary>
    /// A equipe e quem está em qual cartão (ADR-0030, ADR-0062, ADR-0063). Não valida o fluxo do quadro: isso é do
    /// <see cref="RuleEngine"/>. Quem pega cada cartão é decidido aqui, em <see cref="Staff"/>, ao começar o dia de
    /// trabalho: o jogador gerencia o fluxo e cuida das pessoas, não da escala.
    /// </summary>
    public class TeamState
    {
        /// <summary>Uma pessoa por cartão (ajustes, parte 6): trabalho em par saiu.</summary>
        public const int MaxPerCard = 1;
        public const int VacationRecommendedBelow = 60, TiredBelow = 50, ExhaustedBelow = 25;
        public const int HighMoraleAbove = 75, LowMoraleBelow = 40, CrisisMoraleBelow = 20;

        public readonly TeamDef Def;
        public readonly List<Developer> Members = new List<Developer>();

        readonly bool weeklyAvailability;

        public TeamState(TeamDef def, bool weeklyAvailability = false)
        {
            Def = def;
            this.weeklyAvailability = weeklyAvailability;
            foreach (var m in def.members)
                Members.Add(new Developer(m) { Morale = Clamp(def.moraleStart + Tools.moraleStartBonus), UsingAi = def.aiAvailable && (!def.weekly || m.skill == Skill.Development) });
            StartStaffing();
        }

        /// <summary>Moral da equipe: a média das pessoas (ADR-0063).</summary>
        public int Morale => Average(d => d.Morale);

        /// <summary>Rendimento da equipe: a média do rendimento das pessoas, em %.</summary>
        public int PerformancePercent => Average(PerformancePercentOf);

        int Average(Func<Developer, int> value)
        {
            if (Members.Count == 0) return 0;

            int total = 0;
            foreach (var d in Members) total += value(d);
            return (int)Math.Round(total / (double)Members.Count, MidpointRounding.AwayFromZero);
        }

        /// <summary>Muda a moral de todo mundo (dia organizado, erro de movimento, prazo crítico).</summary>
        internal void ChangeMorale(int delta)
        {
            foreach (var d in Members) ChangeMorale(d, delta);
        }

        internal static void ChangeMorale(Developer d, int delta) => d.Morale = Clamp(d.Morale + Traits.MoraleDelta(d.Def.trait, delta));

        internal static int Clamp(int value) => value < 0 ? 0 : value > 100 ? 100 : value;

        /// <summary>
        /// Rendimento de hoje, em % (ADR-0063): a média entre a stamina e a moral da pessoa. Stamina 100 e a moral inicial 80
        /// rendem 90%. O perfil (nível, traço, complexidade) vem por cima, em <see cref="GetOutput"/>.
        /// </summary>
        public int PerformancePercentOf(Developer d) => (d.Stamina + d.Morale) / 2;

        public int BasePayroll
        {
            get
            {
                int total = 0;
                foreach (var member in Members) total += Economy.WeeklySalary(member.Def, Def.salaryPercent);
                return total;
            }
        }

        public int SalaryOf(Developer d)
        {
            if (Def.weekly) return Economy.WeeklySalary(d.Def, Def.salaryPercent);
            int salary = LevelOf(d).salaryPerDay * d.Def.PayPercent / 100;
            return d.Overtime ? salary * Def.overtimeSalaryPercent / 100 : salary;
        }

        /// <summary>Custo do dia com equipe (ADR-0035): salários (férias são pagas), o acréscimo da hora extra, o custo fixo e a IA.</summary>
        public int DailyCost()
        {
            if (Def.weekly) return BasePayroll + Def.recurringPerWeek;
            int total = Def.officeCostPerDay;
            foreach (var d in Members) total += SalaryOf(d) + (d.UsingAi ? Def.aiLicensePerDay : 0);
            return total;
        }

        /// <summary>Há Tech Lead na equipe: júnior ganha XP a mais (mentoria, ADR-0051).</summary>
        public bool HasTechLead => Members.Exists(d => d.Def.seniority == Seniority.TechLead);

        /// <summary>
        /// XP de uma etapa concluída (ADR-0065): 10, mais 5 se o cartão é grande (complexidade 3 ou mais) ou crítico.
        /// Júnior com Tech Lead ganha 50% a mais; as ferramentas de treino e quem "ensina bem" somam por cima.
        /// </summary>
        public int XpForStage(Developer d, Card card)
        {
            int xp = Hiring.XpPerStage + (card.IsCritical || card.Def.Complexity >= Hiring.BigCardComplexity ? Hiring.XpBigCardBonus : 0);
            if (d.Def.seniority == Seniority.Junior && HasTechLead) xp = xp * Hiring.MentoredJuniorXpPercent / 100;
            return xp * Tools.xpPercent / 100 * TeamXpPercent(d) / 100 * Traits.Get(d.Def.trait).OwnXpPercent / 100;
        }

        /// <summary>O melhor mentor da equipe (traço "ensina bem", ADR-0058) dá XP a mais aos outros, em %.</summary>
        public int TeamXpPercent(Developer d)
        {
            int percent = 100;
            foreach (var o in Members)
                if (o != d) percent = Math.Max(percent, Traits.Get(o.Def.trait).TeamXpPercent);
            return percent;
        }

        /// <summary>Quem está no cartão e trabalha hoje.</summary>
        public List<Developer> WorkingOn(Card card) => Members.FindAll(d => d.HasCard(card.Id) && CanWorkThisTurn(d));

        public bool CanWorkThisTurn(Developer d) => Def.weekly
            ? !d.Absent && !d.OnVacation && (!weeklyAvailability || !d.IsExhausted)
            : d.WorksToday;

        public int AssignmentLimit(Developer d) => !Def.weekly || d.Def.seniority == Seniority.Junior ? 1
            : d.Def.seniority == Seniority.TechLead ? 3 : 2;

        public Developer Find(string id) => Members.Find(d => d.Id == id);

        public List<Developer> On(Card card) => Members.FindAll(d => d.HasCard(card.Id));

        public SeniorityDef LevelOf(Developer d) => Def.Level(d.Def.seniority);

        /// <summary>Quantas pessoas são da área: é o limite de WIP das colunas de trabalho dela (ADR-0062).</summary>
        public int AreaCount(Skill area)
        {
            int slots = 0;
            foreach (var member in Members)
                if (member.Def.skill == area) slots += AssignmentLimit(member);
            return slots;
        }

        /// <summary>Quantas pessoas da área trabalham hoje (sem folga, falta nem férias).</summary>
        public int AvailableIn(Skill area) => Members.FindAll(d => d.Def.skill == area && (weeklyAvailability ? CanWorkThisTurn(d) : d.WorksToday)).Count;

        /// <summary>
        /// Arranjo da equipe (ADR-0062, ADR-0063), feito ao começar o dia de trabalho:
        /// 1. quem não trabalha hoje, quem ajudava e quem está em cartão travado ou terminado sai;
        /// 2. cada cartão sem ninguém, do mais perto de Pronto para a fila, recebe a pessoa livre da área que
        ///    dá conta da complexidade com a menor senioridade (cartão difícil vai para quem é mais sênior);
        /// 3. quem sobrou fica livre: uma pessoa por cartão (parte 6).
        /// Ninguém trabalha fora da própria área. Quem continua no mesmo cartão não perde rendimento.
        /// </summary>
        internal void Staff(Board board)
        {
            ReleaseIdle(board);
            // Escala manual (ADR-0068): nas colunas do papel manual, quem pega o cartão é o jogador.
            var cards = CardsNeedingWork(board).FindAll(c => IsAuto(board.Columns[c.ColumnIndex]));
            foreach (var card in cards)
                if (On(card).Count == 0) Put(BestFor(card, board), card);
        }

        void ReleaseIdle(Board board)
        {
            foreach (var d in Members)
            {
                if (Def.weekly)
                {
                    d.Assigned.RemoveAll(id =>
                    {
                        var assigned = board.Find(id);
                        return assigned == null || !CanWorkThisTurn(d) || assigned.IsBlocked || IsStageDone(assigned, board);
                    });
                    continue;
                }
                if (d.CardId == null) continue;

                var card = board.Find(d.CardId);
                // O par escolhido pelo jogador fica; o da escala automática se refaz todo dia.
                bool autoPair = d.Helping && card != null && IsAuto(board.Columns[card.ColumnIndex]);
                if (card == null || !d.WorksToday || autoPair || card.IsBlocked || IsStageDone(card, board)) Release(d);
            }
        }

        // ---- Escala manual ou automática (ADR-0068) -------------------------------------------

        readonly bool[] automatic = new bool[3];

        /// <summary>Papel da coluna para a escala: Dev, Code Review ou QA.</summary>
        public static StaffRole RoleOf(Column col) =>
            col.Area == Skill.Testing ? StaffRole.Qa : col.IsReview ? StaffRole.Review : StaffRole.Dev;

        /// <summary>A empresa tem a melhoria que deixa a escala do papel automática.</summary>
        public bool CanAutomate(StaffRole role) =>
            Def.automaticStaffing || (role == StaffRole.Dev ? Tools.autoDev : role == StaffRole.Qa ? Tools.autoQa : Tools.autoReview);

        public bool IsAuto(StaffRole role) => automatic[(int)role];

        public bool IsAuto(Column col) => col.Kind == ColumnKind.Work && IsAuto(RoleOf(col));

        /// <summary>Liga ou desliga a escala automática do papel. Ligar pede a melhoria.</summary>
        internal bool SetAuto(StaffRole role, bool on)
        {
            if (on && !CanAutomate(role)) return false;
            automatic[(int)role] = on;
            return true;
        }

        /// <summary>Tudo automático: jogador automático e simulação jogam como a escala da beta.32.</summary>
        internal void UseAutomaticForAll()
        {
            for (int i = 0; i < automatic.Length; i++) automatic[i] = true;
        }

        /// <summary>Quem já começa automático: tudo, se a fase escala sozinha; senão, os papéis com a melhoria.</summary>
        void StartStaffing()
        {
            foreach (StaffRole r in Enum.GetValues(typeof(StaffRole))) automatic[(int)r] = CanAutomate(r);
        }

        /// <summary>
        /// O jogador põe a pessoa no cartão (ADR-0068): só na coluna manual da área dela, no cartão com trabalho na etapa e
        /// sem trava, até <see cref="MaxPerCard"/> por cartão. Sair de um cartão começado custa a troca de contexto.
        /// </summary>
        internal bool Assign(Developer d, Card card, Board board)
        {
            if (d == null || card == null || !CanWorkOn(d, card, board)) return false;
            if (d.HasCard(card.Id)) return true;
            if (On(card).Count >= MaxPerCard) return false;

            if (Def.weekly)
            {
                if (d.AssignedCount >= AssignmentLimit(d)) return false;
                Put(d, card);
                return true;
            }
            var old = board.Find(d.CardId);
            if (old != null && !IsStageDone(old, board) && IsStarted(old, board.Columns[old.ColumnIndex].WorkStage)) d.SwitchedContext = true;
            bool pair = On(card).Count > 0;
            Put(d, card);
            d.Helping = pair;
            return true;
        }

        internal void ReplaceAssignee(Card card, Developer owner)
        {
            ReleaseAll(card);
            Put(owner, card);
        }

        /// <summary>A pessoa pode trabalhar no cartão na escala manual, deixando de lado o limite por cartão.</summary>
        public bool CanWorkOn(Developer d, Card card, Board board)
        {
            var col = board.Columns[card.ColumnIndex];
            return CanWorkThisTurn(d) && IsHome(d, col) && !IsAuto(col) && !card.IsBlocked && !card.IsDelivered && card.Remaining[col.WorkStage] > 0;
        }

        /// <summary>Cartões das colunas de trabalho com etapa por fazer e sem trava, da direita para a esquerda.</summary>
        static List<Card> CardsNeedingWork(Board board)
        {
            var list = new List<Card>();
            for (int i = board.Columns.Count - 1; i >= 0; i--)
            {
                var col = board.Columns[i];
                if (col.Kind != ColumnKind.Work || col.Stopped) continue;

                foreach (var card in col.Cards)
                    if (!card.IsBlocked && card.Remaining[col.WorkStage] > 0) list.Add(card);
            }
            return list;
        }

        Developer BestFor(Card card, Board board)
        {
            var col = board.Columns[card.ColumnIndex];
            Developer best = null;
            foreach (var d in Members)
            {
                if (d.AssignedCount >= AssignmentLimit(d) || !CanWorkThisTurn(d) || !IsHome(d, col)) continue;
                if (best == null || IsBetterFit(d, best, card)) best = d;
            }
            return best;
        }

        /// <summary>Quem dá conta da complexidade vence; entre esses, o menos sênior (guarda o sênior para o difícil).</summary>
        bool IsBetterFit(Developer candidate, Developer best, Card card)
        {
            bool candidateFits = LevelOf(candidate).maxComplexity >= card.Def.Complexity;
            bool bestFits = LevelOf(best).maxComplexity >= card.Def.Complexity;
            if (candidateFits != bestFits) return candidateFits;
            return candidateFits ? candidate.Def.seniority < best.Def.seniority : candidate.Def.seniority > best.Def.seniority;
        }


        void Put(Developer dev, Card card)
        {
            if (dev == null) return;
            if (Def.weekly) dev.Assigned.Add(card.Id);
            else dev.CardId = card.Id;
            dev.Helping = false;
        }

        internal void Release(Developer dev)
        {
            dev.CardId = null;
            dev.Helping = false;
        }

        /// <summary>Libera todos do cartão (ele saiu da etapa ou foi entregue).</summary>
        internal void ReleaseAll(Card card)
        {
            foreach (var d in Members)
                Release(d, card);
        }

        internal void Release(Developer dev, Card card)
        {
            if (Def.weekly) dev.Assigned.Remove(card.Id);
            else if (dev.HasCard(card.Id)) Release(dev);
        }

        /// <summary>Coluna de trabalho da pessoa (a primeira para Desenvolvimento, a última para Testes).</summary>
        public Column HomeColumn(Developer dev, Board board) =>
            board.FirstColumnOf(dev.Def.skill) ?? (dev.Def.skill == Skill.Testing ? board.LastWorkColumn : board.FirstWorkColumn);

        /// <summary>A coluna é da área da pessoa.</summary>
        public bool IsHome(Developer dev, Column col) => col.Kind == ColumnKind.Work && col.Area == dev.Def.skill;

        // ---- Menu de responsável do cartão (ADR-0074) --------------------------------------------

        /// <summary>
        /// Quem o menu do cartão mostra: as pessoas da área da coluna, com quem já está no cartão primeiro, depois as
        /// livres, as que trocariam de cartão, e no fim quem não pode entrar agora.
        /// </summary>
        public List<Developer> AssigneesFor(Card card, Board board)
        {
            var col = board.Columns[card.ColumnIndex];
            var list = Members.FindAll(d => IsHome(d, col));
            var order = new Dictionary<Developer, int>();
            for (int i = 0; i < list.Count; i++) order[list[i]] = i;
            list.Sort((a, b) =>
            {
                int byOption = OptionFor(a, card, board).CompareTo(OptionFor(b, card, board));
                return byOption != 0 ? byOption : order[a].CompareTo(order[b]);
            });
            return list;
        }

        /// <summary>O que clicar na pessoa faz no menu do cartão.</summary>
        public AssignOption OptionFor(Developer d, Card card, Board board)
        {
            if (d.HasCard(card.Id)) return AssignOption.OnCard;
            if (!CanWorkThisTurn(d)) return AssignOption.Away;
            if (Def.weekly)
            {
                if (d.AssignedCount >= AssignmentLimit(d)) return AssignOption.Full;
                return On(card).Count >= MaxPerCard ? AssignOption.Replace : AssignOption.Free;
            }
            if (!d.IsFree) return AssignOption.Switch;
            return On(card).Count >= MaxPerCard ? AssignOption.Replace : AssignOption.Free;
        }

        /// <summary>
        /// Pontos que a pessoa produz hoje no cartão: base da senioridade × traço × complexidade × troca de contexto
        /// × ferramentas × par × rendimento (stamina e moral) × hora extra × IA. Contas inteiras, para o replay ser determinístico.
        /// </summary>
        public int GetOutput(Developer dev, Card card, Board board, bool isSecondOnCard, bool forecastAfterLeave = false)
        {
            if (!forecastAfterLeave && !CanWorkThisTurn(dev)) return 0;

            var level = LevelOf(dev);
            var trait = Traits.Get(dev.Def.trait);
            int output = level.output;
            if (trait.OutputPercent != 100) output = output * trait.OutputPercent / 100;

            var col = board.Columns[card.ColumnIndex];
            if (card.Def.Complexity > level.maxComplexity) output = output * (Def.overComplexityPercent + trait.OverComplexityBonus) / 100;
            if (dev.SwitchedContext) output = output * Math.Min(100, Def.contextSwitchPercent + Tools.contextSwitchBonus + trait.SwitchBonus) / 100;
            if (col.IsReview && dev.Def.seniority == Seniority.TechLead) output = output * Def.techLeadReviewPercent / 100;
            if (col.Area == Skill.Testing && Def.testToolPercent != 100) output = output * Def.testToolPercent / 100;
            int tool = ToolPercent(col);
            if (tool != 100) output = output * tool / 100;
            if (isSecondOnCard) output = output * Def.pairPercent / 100;
            output = output * PerformancePercentOf(dev) / 100;
            if (dev.Overtime) output = output * Def.overtimePercent / 100;
            if (dev.UsingAi) output = output * (col.Area == Skill.Development ? Def.aiDevPercent : Def.aiTestPercent) / 100;
            return output;
        }

        /// <summary>
        /// Multiplicador de bug que o cartão leva de quem trabalhou nele: o pior entre as pessoas, mas júnior
        /// acompanhado de sênior não piora (ADR-0032). Cartão acima da complexidade de alguém dobra; quem está
        /// exausto ou infeliz erra mais.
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
                if (d.IsUnhappy) m *= Def.lowMoraleBugModifier;
                double traitBug = Traits.Get(d.Def.trait).BugModifier;
                if (traitBug != 1.0) m *= traitBug;
                if (d.UsingAi) m *= AiBugModifier(d, hasSenior, board);
                if (m > worst) worst = m;
            }
            return worst;
        }

        /// <summary>
        /// Risco extra do trabalho com IA (ADR-0037, ADR-0056): ×1,8 sem revisão por Pull Request, ×1,1 com; júnior sem sênior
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

        /// <summary>A etapa já tem trabalho feito: dias concluídos ou pontos do dia.</summary>
        static bool IsStarted(Card card, int stage) => card.WorkDone(stage) > 0 || card.Points[stage] > 0;

        static bool IsStageDone(Card card, Board board)
        {
            var col = board.Columns[card.ColumnIndex];
            return col.Kind != ColumnKind.Work || card.Remaining[col.WorkStage] == 0;
        }
    }
}
