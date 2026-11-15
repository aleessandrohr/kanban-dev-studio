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

    /// <summary>Especialidade da pessoa: rende 100% nela e menos fora dela (ADR-0031).</summary>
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
        /// <summary>Pontos percentuais somados ao rendimento fora da especialidade (ADR-0057).</summary>
        public int offSkillBonus;
        /// <summary>Pontos percentuais somados ao rendimento da segunda pessoa no cartão.</summary>
        public int pairBonus;
        /// <summary>Moral a mais no início do projeto.</summary>
        public int moraleStartBonus;
        /// <summary>Stamina a mais por dia sem trabalho (descanso ou folga).</summary>
        public int restGainBonus;
        /// <summary>Quanto sobra do risco extra de bug da IA, em %.</summary>
        public int aiRiskPercent = 100;
        /// <summary>XP ganho no fim do projeto, em %.</summary>
        public int xpPercent = 100;

        public void Add(ToolEffects o)
        {
            if (o == null) return;

            offSkillBonus += o.offSkillBonus;
            pairBonus += o.pairBonus;
            moraleStartBonus += o.moraleStartBonus;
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
        }
    }

    /// <summary>
    /// Equipe de uma fase (ADR-0030). Fase sem <c>TeamDef</c> usa o modo clássico: todo cartão em coluna
    /// de trabalho avança 1 dia por dia, sem pessoas.
    /// </summary>
    [Serializable]
    public class TeamDef
    {
        public int pointsPerDay = 10;
        /// <summary>Rendimento fora da especialidade, em %.</summary>
        public int offSkillPercent = 60;
        /// <summary>Rendimento da segunda pessoa no mesmo cartão (swarming), em %.</summary>
        public int pairPercent = 50;
        /// <summary>Rendimento acima da complexidade máxima, em %.</summary>
        public int overComplexityPercent = 50;
        /// <summary>Rendimento no dia seguinte a trocar de cartão no meio da etapa, em %.</summary>
        public int contextSwitchPercent = 50;
        /// <summary>Rendimento do Tech Lead numa coluna de Code Review, em % (ADR-0049).</summary>
        public int techLeadReviewPercent = 150;
        /// <summary>Rendimento nas colunas de Testes com a licença de testes automatizados, em % (ADR-0053).</summary>
        public int testToolPercent = 100;
        public double overComplexityBugModifier = 2.0;
        public DeveloperDef[] members;
        public SeniorityDef[] levels = DefaultLevels();

        // Ritmo sustentável (ADR-0033): stamina de 0 a 100 por pessoa.
        public int staminaWorkCost = 5;
        public int staminaOvertimeCost = 20;
        public int staminaFreeGain = 15;
        public int staminaRestGain = 25;
        /// <summary>Rendimento abaixo de 50 de stamina (cansado), em %.</summary>
        public int tiredPercent = 80;
        /// <summary>Rendimento abaixo de 25 de stamina (exausto), em %.</summary>
        public int exhaustedPercent = 60;
        public double exhaustedBugModifier = 1.5;
        public int overtimePercent = 150;
        /// <summary>Hora extra paga o dia da pessoa com este acréscimo, em %.</summary>
        public int overtimeSalaryPercent = 150;

        // Moral da equipe (ADR-0034).
        public int moraleStart = 60;
        public int highMoralePercent = 110;
        public int lowMoralePercent = 90;
        public double lowMoraleBugModifier = 1.2;
        /// <summary>Chance, com moral abaixo de 20, de alguém faltar no dia seguinte.</summary>
        public double absenceChance = 0.25;

        // Custo do dia (ADR-0035): salários + custo fixo do escritório + licenças de IA.
        public int officeCostPerDay;

        // IA no desenvolvimento (ADR-0037).
        /// <summary>A licença de IA está disponível neste projeto.</summary>
        public bool aiAvailable;
        public int aiLicensePerDay = 40;
        public int aiDevPercent = 140;
        public int aiTestPercent = 120;
        public double aiUnreviewedBugModifier = 1.8;
        public double aiReviewedBugModifier = 1.1;
        public double aiJuniorBugModifier = 1.5;

        /// <summary>Efeitos das ferramentas da empresa no quadro (ADR-0056). Sem ferramentas, tudo neutro.</summary>
        public ToolEffects tools = new ToolEffects();

        /// <summary>Cópia rasa sem ferramentas nem licenças: a equipe "de mercado", base do prazo e do valor das propostas.</summary>
        public TeamDef WithoutTools()
        {
            var copy = (TeamDef)MemberwiseClone();
            copy.tools = new ToolEffects();
            copy.testToolPercent = 100;
            copy.officeCostPerDay = 0;
            return copy;
        }

        /// <summary>
        /// Salários por dia em R$. A equipe inicial (2 JR, 2 PL, 1 SR) soma R$ 500, o mesmo custo do dia do
        /// modo clássico: o orçamento das dificuldades continua valendo (ADR-0035, valores balanceados na Fase 7).
        /// </summary>
        public static SeniorityDef[] DefaultLevels() => new[]
        {
            new SeniorityDef(Seniority.Junior, 7, 2, 1.5, 80),
            new SeniorityDef(Seniority.Pleno, 10, 3, 1.0, 100),
            new SeniorityDef(Seniority.Senior, 13, 3, 0.6, 140),
            new SeniorityDef(Seniority.TechLead, 13, 3, 0.5, 180)
        };

        public SeniorityDef Level(Seniority s)
        {
            foreach (var l in levels)
                if (l.seniority == s) return l;
            throw new InvalidOperationException("Nível sem configuração: " + s);
        }
    }
}
