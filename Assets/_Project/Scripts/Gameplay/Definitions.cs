using System;

namespace KanbanFactory.Gameplay
{
    // Dados de uma fase. São classes serializáveis simples para que o PhaseConfig (ScriptableObject)
    // as guarde no Inspector e os testes as criem sem a Unity.

    /// <summary>Conceitos de Kanban avaliados no jogo. A tela final mostra o resultado por conceito (Q6).</summary>
    public enum Concept
    {
        Fluxo,
        LimiteWip,
        DefinicaoDePronto,
        Impedimentos,
        Priorizacao
    }

    public static class Concepts
    {
        public static readonly Concept[] All =
        {
            Concept.Fluxo, Concept.LimiteWip, Concept.DefinicaoDePronto, Concept.Impedimentos, Concept.Priorizacao
        };

        public static string Name(Concept c)
        {
            switch (c)
            {
                case Concept.Fluxo: return "Fluxo puxado";
                case Concept.LimiteWip: return "Limite de WIP";
                case Concept.DefinicaoDePronto: return "Definição de pronto";
                case Concept.Impedimentos: return "Impedimentos";
                case Concept.Priorizacao: return "Priorização";
                default: return c.ToString();
            }
        }

        public static string Code(Concept c)
        {
            switch (c)
            {
                case Concept.Fluxo: return "fluxo";
                case Concept.LimiteWip: return "limite_wip";
                case Concept.DefinicaoDePronto: return "definicao_de_pronto";
                case Concept.Impedimentos: return "impedimentos";
                case Concept.Priorizacao: return "priorizacao";
                default: return c.ToString().ToLowerInvariant();
            }
        }

        /// <summary>Uma frase sobre o conceito, usada na tela final quando houve erro.</summary>
        public static string Lesson(Concept c)
        {
            switch (c)
            {
                case Concept.Fluxo: return "O trabalho anda da esquerda para a direita, uma etapa por vez.";
                case Concept.LimiteWip: return "Termine antes de começar: respeite o máximo de cartões por coluna.";
                case Concept.DefinicaoDePronto: return "Um cartão só sai da coluna quando o trabalho dela terminou.";
                case Concept.Impedimentos: return "Problema visível no quadro é tratado na causa, não escondido.";
                case Concept.Priorizacao: return "O urgente entra no topo da fila, sem furar o limite de WIP.";
                default: return "";
            }
        }
    }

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
        ReduceWip
    }

    public enum EventTarget
    {
        None,
        /// <summary>Um cartão da última coluna de trabalho (Testes); se não houver, de qualquer coluna de trabalho.</summary>
        CardInLastWorkColumn,
        /// <summary>Um cartão da primeira coluna de trabalho (Desenvolvimento); se não houver, de qualquer uma.</summary>
        CardInFirstWorkColumn
    }

    [Serializable]
    public class EventOptionDef
    {
        public string label;
        public OutcomeKind outcome;
        public int scoreDelta;
        public int budgetDelta;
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

    public enum Difficulty
    {
        Facil,
        Normal,
        Dificil,
        Pesadelo
    }

    /// <summary>Prazo, orçamento e riscos de uma dificuldade.</summary>
    [Serializable]
    public class DifficultyDef
    {
        public int totalDays;
        public int startBudget;
        public RiskDef risk;

        public DifficultyDef() { }

        public DifficultyDef(int totalDays, int startBudget, RiskDef risk = null)
        {
            this.totalDays = totalDays;
            this.startBudget = startBudget;
            this.risk = risk;
        }
    }

    public static class Difficulties
    {
        public static readonly Difficulty[] All = { Difficulty.Facil, Difficulty.Normal, Difficulty.Dificil, Difficulty.Pesadelo };

        public static string Name(Difficulty d)
        {
            switch (d)
            {
                case Difficulty.Facil: return "Fácil";
                case Difficulty.Dificil: return "Difícil";
                case Difficulty.Pesadelo: return "Pesadelo";
                default: return "Normal";
            }
        }

        public static string Code(Difficulty d)
        {
            switch (d)
            {
                case Difficulty.Facil: return "facil";
                case Difficulty.Dificil: return "dificil";
                case Difficulty.Pesadelo: return "pesadelo";
                default: return "normal";
            }
        }

        /// <summary>Dias, orçamento e riscos da dificuldade. Normal usa os valores-base da fase.</summary>
        public static DifficultyDef Settings(PhaseDefinition def, Difficulty d)
        {
            if (d == Difficulty.Pesadelo && HasNightmare(def))
                return new DifficultyDef(def.nightmare.totalDays, def.nightmare.startBudget, def.nightmare.risk);
            var custom = d == Difficulty.Facil ? def.easy : d == Difficulty.Dificil ? def.hard : null;
            return custom != null && custom.totalDays > 0 ? custom : new DifficultyDef(def.totalDays, def.startBudget, def.normalRisk);
        }

        /// <summary>Aplica a dificuldade a uma cópia da fase, antes de criar o GameState.</summary>
        public static PhaseDefinition Apply(PhaseDefinition def, Difficulty d)
        {
            var s = Settings(def, d);
            def.totalDays = s.totalDays;
            def.startBudget = s.startBudget;
            def.risk = s.risk;
            def.difficulty = d;
            if (d == Difficulty.Pesadelo && HasNightmare(def))
            {
                var n = def.nightmare;
                def.star2Score = n.star2Score;
                def.star3Score = n.star3Score;
                def.setbackChance = n.setbackChance;
                def.setbackRolls = n.setbackRolls;
                def.setbacks = n.setbacks;
                def.bugCards = n.bugCards;
                var merged = new System.Collections.Generic.List<EventDef>(def.events ?? new EventDef[0]);
                if (n.events != null) merged.AddRange(n.events);
                merged.Sort((a, b) => a.day.CompareTo(b.day));
                def.events = merged.ToArray();
            }
            return def;
        }

        public static bool HasNightmare(PhaseDefinition def) => def.nightmare != null && def.nightmare.totalDays > 0;

        /// <summary>Quantos eventos de decisão a fase tem nesta dificuldade.</summary>
        public static int EventCount(PhaseDefinition def, Difficulty d)
        {
            int n = def.events?.Length ?? 0;
            if (d == Difficulty.Pesadelo && HasNightmare(def)) n += def.nightmare.events?.Length ?? 0;
            return n;
        }
    }

    [Serializable]
    public class PhaseDefinition
    {
        public string id;
        public string title;
        public string projectName;
        public string briefing;
        public int totalDays = 20;
        public int startBudget = 13000;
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
    }
}
