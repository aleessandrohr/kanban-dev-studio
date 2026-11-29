using System;

namespace KanbanFactory.Gameplay
{
    // Dados de uma fase. São classes serializáveis simples para que o PhaseConfig (ScriptableObject)
    // as guarde no Inspector e os testes as criem sem a Unity.

    public enum ColumnKind
    {
        /// <summary>Fila sem trabalho (Backlog, A Fazer).</summary>
        Queue,
        /// <summary>Coluna onde a equipe trabalha a cada dia (Desenvolvimento, Testes).</summary>
        Work,
        /// <summary>Entregue.</summary>
        Done
    }

    [Serializable]
    public class ColumnDef
    {
        public string id;
        public string title;
        /// <summary>Rótulo curto para o cabeçalho (ex.: "DESENV.").</summary>
        public string shortTitle;
        public ColumnKind kind;
        /// <summary>0 = sem limite.</summary>
        public int wipLimit;
        /// <summary>Área de quem trabalha aqui sem perder rendimento. Auto: a 1ª coluna de trabalho é Desenvolvimento, as outras Testes.</summary>
        public ColumnArea area;
        /// <summary>Coluna de revisão de código (Code Review): reduz o risco do trabalho feito com IA (ADR-0037).</summary>
        public bool review;
        /// <summary>Sigla da etapa no cartão (ex.: "REV"); vazio usa DEV para a 1ª e TST para a última.</summary>
        public string stageTag;
        /// <summary>Campanha (ADR-0049): o cliente revisa o cartão que chega aqui e pode pedir um ajuste.</summary>
        public bool clientReview;

        public ColumnDef() { }

        public ColumnDef(string id, string title, string shortTitle, ColumnKind kind, int wipLimit = 0)
        {
            this.id = id;
            this.title = title;
            this.shortTitle = shortTitle;
            this.kind = kind;
            this.wipLimit = wipLimit;
        }
    }

    public enum ColumnArea
    {
        Auto,
        Development,
        Testing
    }

    public enum CardKind
    {
        Funcionalidade,
        Defeito,
        Urgente,
        /// <summary>Prioridade máxima: bloqueia a entrada de outros cartões no trabalho e tem prazo próprio.</summary>
        Critico
    }

    [Serializable]
    public class CardDef
    {
        public string id;
        public string title;
        public string detail;
        public CardKind kind;
        /// <summary>Dias de trabalho em cada coluna do tipo Work, na ordem do quadro.</summary>
        public int[] work;
        /// <summary>Cartão crítico: dias para entregar a partir de quando entra no quadro.</summary>
        public int dueDays;
        /// <summary>Bug gerado por uma entrega: conserto não vale os pontos de entrega.</summary>
        public bool rework;
        /// <summary>Complexidade 1 a 3 (ADR-0032). Só pesa no modo com equipe; 0 conta como 1.</summary>
        public int complexity;
        /// <summary>
        /// Dependência escondida (ADR-0062): o desenvolvimento só termina depois que este cartão terminar o dele.
        /// Não aparece no cartão; o jogador descobre quando trava. Só vale no modo com equipe.
        /// </summary>
        public string dependsOn;
        public string acceptanceFor;

        /// <summary>Marco de entrega e camada do mapa do projeto (ADR-0076): 1 base, 2 funcionalidades, 3 integrações; 0 = sem marco.</summary>
        public int milestone;

        public int Complexity => Math.Max(1, complexity);

        public CardDef() { }

        public CardDef(string id, string title, string detail, CardKind kind, params int[] work)
        {
            this.id = id;
            this.title = title;
            this.detail = detail;
            this.kind = kind;
            this.work = work;
        }

        public bool IsValid => !string.IsNullOrEmpty(id);
    }

    public enum OutcomeKind
    {
        Correct,
        Partial,
        Wrong
    }

    public enum EventEffect
    {
        None,
        /// <summary>Soma dias de trabalho ao cartão-alvo, na coluna em que ele está.</summary>
        AddWorkToTarget,
        /// <summary>Soma dias de trabalho a todos os cartões da coluna <c>columnId</c>.</summary>
        AddWorkToColumn,
        /// <summary>Coloca o cartão do evento no topo da coluna <c>columnId</c>.</summary>
        InjectCard,
        /// <summary>Soma dias de trabalho a todos os cartões das colunas de trabalho.</summary>
        AddWorkToAllColumns,
        /// <summary>Reduz o limite de WIP da coluna <c>columnId</c> (mínimo 1).</summary>
        ReduceWip,
        /// <summary>Campanha (ADR-0106): o cliente aceita <c>effectAmount</c> semanas a mais no prazo original.</summary>
        ExtendDeadline,
        /// <summary>Campanha (ADR-0106): soma <c>effectAmount</c> reais ao valor do contrato (negativo desconta).</summary>
        ChangeContractValue,
        /// <summary>Campanha (ADR-0106): muda a chance de bug no resto do contrato em <c>effectAmount</c>% (negativo reduz).</summary>
        BugRisk,
        /// <summary>Campanha (ADR-0106): o cartão-alvo vai para o topo da sua coluna.</summary>
        PrioritizeTarget
    }

    public enum EventTarget
    {
        None,
        /// <summary>Um cartão da última coluna de trabalho (Testes); se não houver, de qualquer coluna de trabalho.</summary>
        CardInLastWorkColumn,
        /// <summary>Um cartão da primeira coluna de trabalho (Desenvolvimento); se não houver, de qualquer uma.</summary>
        CardInFirstWorkColumn,
        /// <summary>Campanha (ADR-0106): o último cartão do Backlog, quando há pelo menos dois.</summary>
        CardInBacklog
    }

    [Serializable]
    public class EventOptionDef
    {
        public string label;
        /// <summary>O que a opção faz, mostrado antes de escolher (ADR-0063); vazio usa <see cref="EventDetails"/>.</summary>
        public string detail;
        public OutcomeKind outcome;
        public int scoreDelta;
        public int budgetDelta;
        /// <summary>
        /// Campanha (ADR-0106): quanto a escolha melhora (+) ou piora (-) a relação com o cliente, de -2 a +2. Entra na
        /// nota de comunicação da entrega. Zero quando o cliente não percebe a escolha.
        /// </summary>
        public int clientDelta;
        public EventEffect effect;
        public int effectAmount;
        public string columnId;
        public string explanation;
    }

    [Serializable]
    public class EventDef
    {
        public string id;
        /// <summary>Dia a partir do qual o evento pode aparecer.</summary>
        public int day;
        public string title;
        public string description;
        public Concept concept;
        public EventTarget target;
        /// <summary>Cartão que entra no quadro quando uma opção usa InjectCard.</summary>
        public CardDef injectCard;
        /// <summary>Decisão obrigatória: não há saída boa, só escolher o menor dano (ou cumprir a ordem).</summary>
        public bool forced;
        public EventOptionDef[] options;
        /// <summary>Quem traz o problema na caixa de diálogo (ADR-0038). Vazio usa o padrão do conceito.</summary>
        public string speaker;
        /// <summary>
        /// Campanha (ADR-0106): porte mínimo do evento e a melhoria que reduz a chance dele ("bug", "review" ou "delay",
        /// como em <see cref="ToolEffects"/>). Vazio: nenhuma melhoria muda a chance.
        /// </summary>
        public int minTier;
        public string reducedBy;

        public string Speaker => !string.IsNullOrEmpty(speaker) ? speaker : Speakers.For(concept);
    }

    /// <summary>Quem fala nos eventos, por padrão (ADR-0038): o papel que costuma trazer aquele tipo de problema.</summary>
    public static class Speakers
    {
        public static string Mentor => GameText.Get("quadro.speakers.teo");
        public static string Client => GameText.Get("quadro.speakers.cliente");
        public static string Manager => GameText.Get("quadro.speakers.gestao");
        public static string Team => GameText.Get("quadro.speakers.equipe");
        public static string Quality => GameText.Get("quadro.speakers.qualidade");

        public static string For(Concept c)
        {
            switch (c)
            {
                case Concept.Priorizacao: return Client;
                case Concept.Impedimentos: return Team;
                case Concept.DefinicaoDePronto: return Quality;
                default: return Manager;
            }
        }
    }

    [Serializable]
    public class ScoringDef
    {
        public int validMove = 10;
        public int cardDelivered = 100;
        public int fastCycleBonus = 50;
        public int moveError = -25;
        public int moveErrorBudget = -200;
        public int dayLeftBonus = 15;
        /// <summary>Dia de referência do bônus por dia sobrando; fixo para valer igual em toda dificuldade.</summary>
        public int bonusDeadlineDay = 20;

        // Recompensas por organização (ver Rewards).
        /// <summary>A cada <c>streakStep</c> movimentos certos seguidos o ritmo sobe um nível.</summary>
        public int streakStep = 3;
        /// <summary>Pontos extras por movimento, por nível de ritmo.</summary>
        public int streakBonus = 5;
        public int streakMaxTier = 2;
        /// <summary>Dia sem erro, com a equipe trabalhando e sem cartão pronto esquecido na coluna.</summary>
        public int organizedDay = 20;
        public int medalFluxoLimpo = 150;
        public int medalCicloNaMeta = 100;
        public int medalDecisoesCertas = 100;
        public int medalRitmoDeOuro = 75;
        public int medalQuadroOrganizado = 100;
        public int medalEntregaAntecipada = 100;
        /// <summary>Último dia que ainda vale a medalha Entrega antecipada.</summary>
        public int earlyDeliveryDay = 12;
        public int criticalOnTime = 100;
        public int criticalMissed = -200;
        public int criticalMissedBudget = -1500;
    }

    public enum SetbackKind
    {
        /// <summary>Bug em um cartão sorteado das colunas de trabalho: +dias na etapa atual.</summary>
        BugInCard,
        /// <summary>Teste reprovado: +dias em um cartão sorteado de Testes.</summary>
        TestRegression,
        /// <summary>A coluna <c>columnId</c> não trabalha no próximo dia.</summary>
        ColumnStop,
        /// <summary>Gasto imprevisto de <c>amount</c> reais.</summary>
        BudgetHit,
        /// <summary>Um defeito novo entra no Backlog.</summary>
        NewBug
    }

    /// <summary>Contratempo sorteado ao virar o dia. Não pede decisão: acontece.</summary>
    [Serializable]
    public class SetbackDef
    {
        public string title;
        /// <summary>Texto mostrado ao jogador; <c>{card}</c> vira o título do cartão.</summary>
        public string text;
        public SetbackKind kind;
        public int amount;
        public string columnId;
        /// <summary>Peso no sorteio.</summary>
        public int weight = 1;
    }

    /// <summary>Chances de uma dificuldade: a etapa não terminar no dia previsto e a entrega trazer um bug.</summary>
    [Serializable]
    public class RiskDef
    {
        /// <summary>Chance de um cartão no último dia da etapa continuar sem terminar.</summary>
        public double delayChance;
        /// <summary>Chance de uma entrega colocar um bug novo no topo do Backlog.</summary>
        public double bugChance;
        /// <summary>Máximo de bugs novos na partida.</summary>
        public int maxBugs;

        public RiskDef() { }

        public RiskDef(double delayChance, double bugChance, int maxBugs)
        {
            this.delayChance = delayChance;
            this.bugChance = bugChance;
            this.maxBugs = maxBugs;
        }
    }

    /// <summary>Tudo o que o modo Pesadelo acrescenta à fase.</summary>
    [Serializable]
    public class NightmareDef
    {
        public int totalDays;
        public int startBudget;
        public int star2Score;
        public int star3Score;
        /// <summary>Chance de contratempo em cada um dos sorteios do dia.</summary>
        public double setbackChance;
        public int setbackRolls;
        public RiskDef risk;
        public EventDef[] events;
        public SetbackDef[] setbacks;
        /// <summary>Defeitos que os contratempos podem colocar no Backlog, na ordem.</summary>
        public CardDef[] bugCards;
    }

    [Serializable]
    public class PhaseDefinition
    {
        public bool weekly;
        public string id;
        public string title;
        public string projectName;
        public string briefing;
        public int totalDays = 20;
        public int startBudget = 13000;
        /// <summary>Campanha (ADR-0049): chance de o cliente pedir ajuste ao revisar um cartão. 0 desliga.</summary>
        public double clientReviewChance;
        public int maxClientReviews = 2;
        /// <summary>
        /// Campanha (ADR-0106): eventos são trocas, sem resposta certa. A escolha não conta como erro nem entra na nota
        /// por conceito; o cliente avalia o projeto na entrega.
        /// </summary>
        public bool tradeOffEvents;
        /// <summary>Campanha (ADR-0106): eventos que podem ser sorteados nas semanas do contrato, já filtrados pelo porte.</summary>
        public EventDef[] campaignEvents;
        /// <summary>Campanha (ADR-0106): porte da empresa no contrato; -1 fora da campanha.</summary>
        public int campaignTier = -1;
        /// <summary>Melhoria do quadro (ADR-0053): marca o cartão pronto e parado há alguns dias.</summary>
        public bool stalledAlert;
        /// <summary>Ferramenta (ADR-0056): o resultado mostra o diagrama de fluxo cumulativo do projeto.</summary>
        public bool flowDiagram;
        /// <summary>Mapa do projeto (ADR-0076): as dependências aparecem desde o começo, no cartão e no MAPA.</summary>
        public bool dependencyMap;
        public bool progressiveContracts;
        public bool weeklyPlanning;
        public bool weeklyFlow;
        public bool contextualCampaignEvents;
        public bool revisedContractRules;
        public int contractRulesVersion;
        public bool projectResults;
        public int contractValue, contractFinePercent;
        public bool sequentialDelivery;
        public string finalDeliveryName;
        /// <summary>Campanha (ADR-0082): a folga é a pausa para o café no escritório, e os textos do quadro apontam para lá.</summary>
        public bool restInOffice;
        /// <summary>Marcos de entrega (ADR-0076): cada um paga a parcela dele quando todos os cartões chegam em Pronto.</summary>
        public MilestoneDef[] milestones = new MilestoneDef[0];
        public int dailyCost = 500;
        public int targetCycleTime = 5;
        public int star2Score = 1900;
        public int star3Score = 2900;
        /// <summary>Dificuldade aplicada a esta cópia da fase.</summary>
        public Difficulty difficulty = Difficulty.Normal;
        public DifficultyDef easy;
        public DifficultyDef hard;
        public RiskDef normalRisk;
        public NightmareDef nightmare;
        /// <summary>Semente dos sorteios; 0 = uma nova a cada partida.</summary>
        public int seed;

        /// <summary>Riscos da dificuldade escolhida; preenchido por Difficulties.Apply.</summary>
        public RiskDef risk;

        // Preenchidos por Difficulties.Apply no modo Pesadelo; vazios nos demais.
        public double setbackChance;
        public int setbackRolls;
        public SetbackDef[] setbacks;
        public CardDef[] bugCards;
        public ColumnDef[] columns;
        public CardDef[] cards;
        public EventDef[] events;
        public ScoringDef scoring = new ScoringDef();
        /// <summary>Equipe da fase (ADR-0030). Null = modo clássico, sem pessoas.</summary>
        public TeamDef team;

        public bool HasTeam => team != null && team.members != null && team.members.Length > 0;
    }
}
