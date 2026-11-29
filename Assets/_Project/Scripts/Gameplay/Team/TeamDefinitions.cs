using System;

namespace KanbanFactory.Gameplay
{
    public enum Seniority
    {
        Junior,
        Pleno,
        Senior,
        /// <summary>Cargo acima de sênior (ADR-0049): revisa código mais rápido. Um por empresa.</summary>
        TechLead
    }

    /// <summary>Área da pessoa (ADR-0031): ela só trabalha nas colunas da própria área (ADR-0063).</summary>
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
        /// <summary>Multiplicador da chance de a etapa atrasar no último dia (beta.72, campanha); 1 no modo clássico.</summary>
        public double delayModifier = 1.0;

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
        /// <summary>Campanha: projetos feitos na empresa.</summary>
        public int projects;
        /// <summary>Campanha: experiência acumulada no nível atual (ADR-0051); promover zera.</summary>
        public int xp;
        /// <summary>Salário em % do salário do nível (o que a pessoa pediu ao ser contratada); 0 vale 100.</summary>
        public int payPercent;
        /// <summary>Traço de personalidade (ADR-0058); sem traço, neutro.</summary>
        public Trait trait;
        /// <summary>Campanha: etapas de cartão que a pessoa ajudou a terminar na empresa (para o perfil).</summary>
        public int stagesDone;

        public int PayPercent => payPercent > 0 ? payPercent : 100;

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
    /// Efeito somado das ferramentas da empresa (ADR-0056). Percentuais multiplicam (100 = neutro); o bônus de
    /// troca de contexto soma pontos ao rendimento de quem trocou de cartão.
    /// </summary>
    [Serializable]
    public class ToolEffects
    {
        /// <summary>Rendimento nas colunas de Desenvolvimento, em %.</summary>
        public int devPercent = 100;
        /// <summary>Rendimento nas colunas de Testes, em %.</summary>
        public int testPercent = 100;
        /// <summary>Chance de a entrega gerar bug, em %.</summary>
        public int bugPercent = 100;
        /// <summary>Chance de o cliente pedir ajuste no Pronto, em %.</summary>
        public int clientReviewPercent = 100;
        /// <summary>Chance de a etapa atrasar no último dia, em %.</summary>
        public int delayPercent = 100;
        /// <summary>Gasto de stamina por dia de trabalho, em %.</summary>
        public int staminaCostPercent = 100;
        /// <summary>Pontos percentuais somados ao rendimento depois de trocar de cartão.</summary>
        public int contextSwitchBonus;
        /// <summary>Todo código passa por revisão (Pull Request): a IA corre o risco menor, como com Code Review.</summary>
        public bool codeReview;
        /// <summary>Bug que escapa chega diagnosticado: o conserto não passa por Testes.</summary>
        public bool smallBugs;
        /// <summary>Stamina a mais por dia sem trabalho (descanso ou folga).</summary>
        public int restGainBonus;
        /// <summary>Quanto sobra do risco extra de bug da IA, em %.</summary>
        public int aiRiskPercent = 100;
        /// <summary>XP ganho no fim do projeto, em %.</summary>
        public int xpPercent = 100;
        /// <summary>Automação da escala (ADR-0068): a escala de Dev, de QA e de Code Review pode ficar automática.</summary>
        public bool autoDev, autoQa, autoReview;
        /// <summary>Férias automáticas (beta.76): quem está sem energia e sem cartão sai de férias na semana seguinte.</summary>
        public bool autoVacation;

        public void Add(ToolEffects o)
        {
            if (o == null) return;
            restGainBonus += o.restGainBonus;
            aiRiskPercent = aiRiskPercent * o.aiRiskPercent / 100;
            xpPercent = xpPercent * o.xpPercent / 100;

            devPercent = devPercent * o.devPercent / 100;
            testPercent = testPercent * o.testPercent / 100;
            bugPercent = bugPercent * o.bugPercent / 100;
            clientReviewPercent = clientReviewPercent * o.clientReviewPercent / 100;
            delayPercent = delayPercent * o.delayPercent / 100;
            staminaCostPercent = staminaCostPercent * o.staminaCostPercent / 100;
            contextSwitchBonus += o.contextSwitchBonus;
            codeReview |= o.codeReview;
            smallBugs |= o.smallBugs;
            autoDev |= o.autoDev;
            autoQa |= o.autoQa;
            autoReview |= o.autoReview;
            autoVacation |= o.autoVacation;
        }
    }

    /// <summary>
    /// Equipe de uma fase (ADR-0030). Fase sem <c>TeamDef</c> usa o modo clássico: todo cartão em coluna
    /// de trabalho avança 1 dia por dia, sem pessoas.
    /// </summary>
    [Serializable]
    public class TeamDef
    {
        /// <summary>
        /// A escala começa automática (ADR-0068). Na campanha é manual, e cada papel fica automático só com a melhoria
        /// "Automação da escala"; o tutorial, a simulação e os testes escalam sozinhos.
        /// </summary>
        public bool automaticStaffing = true;
        public bool weekly;
        public int salaryPercent = 100;
        public int recurringPerWeek;

        public int pointsPerDay = 10;
        /// <summary>Rendimento da segunda pessoa no mesmo cartão (swarming), em %.</summary>
        public int pairPercent = 50;
        /// <summary>Rendimento no dia seguinte a trocar de cartão no meio da etapa, em %.</summary>
        public int contextSwitchPercent = 50;
        /// <summary>Rendimento do Tech Lead numa coluna de Code Review, em % (ADR-0049).</summary>
        public int techLeadReviewPercent = 150;
        /// <summary>Rendimento nas colunas de Testes com a licença de testes automatizados, em % (ADR-0053).</summary>
        public int testToolPercent = 100;
        public DeveloperDef[] members;
        public SeniorityDef[] levels = DefaultLevels();

        // Ritmo sustentável (ADR-0033): stamina de 0 a 100 por pessoa.
        public int staminaWorkCost = 5;
        public int staminaOvertimeCost = 20;
        public int staminaFreeGain = 15;
        public int staminaRestGain = 25;
        public double exhaustedBugModifier = 1.5;
        /// <summary>Hora extra automática depois de um atraso (ADR-0063): rende este tanto, em %.</summary>
        public int overtimePercent = 150;
        /// <summary>Hora extra paga o dia da pessoa com este acréscimo, em %.</summary>
        public int overtimeSalaryPercent = 150;

        /// <summary>
        /// Foco da equipe, em % (beta.76, no lugar da moral): o rendimento do dia é a média entre a energia e o foco.
        /// Energia 100 com foco 80 rende 90%.
        /// </summary>
        public int focusPercent = 80;
        /// <summary>Chance de cada pessoa faltar amanhã, por dia.</summary>
        public double absenceChance = 0.01;
        /// <summary>Chance, por dia sem férias marcadas, de alguém marcar férias (com aviso de <see cref="vacationNotice"/> dias).</summary>
        public double vacationChance = 0.04;
        public int campaignWeeksPlayed;
        public DeveloperWellbeing[] initialWellbeing = Array.Empty<DeveloperWellbeing>();
        public int vacationDays = 3;
        public int vacationNotice = 2;

        // Custo do dia (ADR-0035): salários + custo fixo do escritório + licenças de IA.
        public int officeCostPerDay;

        // IA no desenvolvimento (ADR-0037, ADR-0063).
        /// <summary>A empresa assinou um plano de IA: todo mundo trabalha com ela neste projeto.</summary>
        public bool aiAvailable;
        [NonSerialized] public AiPlan selectedAiPlan;
        public int aiLicensePerDay = 40;
        public int aiDevPercent = 140;
        public int aiTestPercent = 120;
        public double aiUnreviewedBugModifier = 1.8;
        public double aiReviewedBugModifier = 1.1;
        public double aiJuniorBugModifier = 1.5;

        /// <summary>Efeitos das ferramentas da empresa no quadro (ADR-0056). Sem ferramentas, tudo neutro.</summary>
        public ToolEffects tools = new ToolEffects();
        [NonSerialized] public ToolDef[] activeUpgrades = Array.Empty<ToolDef>();

        /// <summary>Cópia rasa sem ferramentas nem licenças: a equipe "de mercado", base do prazo e do valor das propostas.</summary>
        public TeamDef WithoutTools()
        {
            var copy = (TeamDef)MemberwiseClone();
            copy.tools = new ToolEffects();
            copy.activeUpgrades = Array.Empty<ToolDef>();
            copy.testToolPercent = 100;
            copy.officeCostPerDay = 0;
            if (weekly)
            {
                copy.recurringPerWeek = 0;
                copy.aiAvailable = false;
                copy.selectedAiPlan = AiPlan.None;
            }
            return copy;
        }

        /// <summary>
        /// Salários por dia em R$. A equipe inicial (2 JR, 2 PL, 1 SR) soma R$ 500, o mesmo custo do dia do
        /// modo clássico: o orçamento das dificuldades continua valendo (ADR-0035, valores balanceados na Fase 7).
        /// </summary>
        public static SeniorityDef[] DefaultLevels() => new[]
        {
            // Parte 6, uma pessoa por cartão: 1 dia de cartão é 1 dia de um júnior em ritmo normal (12 × 90% = 10 pontos).
            new SeniorityDef(Seniority.Junior, 12, 2, 1.5, 80),
            new SeniorityDef(Seniority.Pleno, 16, 3, 1.0, 100),
            new SeniorityDef(Seniority.Senior, 20, 3, 0.6, 140),
            new SeniorityDef(Seniority.TechLead, 20, 3, 0.5, 180)
        };

        public SeniorityDef Level(Seniority s)
        {
            foreach (var l in levels)
                if (l.seniority == s) return l;
            throw new InvalidOperationException("Nível sem configuração: " + s);
        }
    }
}
