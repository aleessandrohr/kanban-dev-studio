using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace KanbanFactory.Gameplay
{
    public enum LogKind
    {
        Start,
        Move,
        Error,
        Event,
        Hint,
        Day,
        Delivery,
        End,
        /// <summary>Bônus de organização: dia organizado ou medalha.</summary>
        Reward,
        /// <summary>Contratempo sorteado no modo Pesadelo.</summary>
        Setback,
        /// <summary>Etapa que devia terminar no dia e não terminou.</summary>
        Delay,
        /// <summary>Bug novo gerado por uma entrega.</summary>
        NewBug,
        /// <summary>Pessoa colocada num cartão (modo com equipe).</summary>
        Assign,
        Info
    }

    public class LogEntry
    {
        public int Day;
        public LogKind Kind;
        public bool HasConcept;
        public Concept Concept;
        public OutcomeKind Outcome;
        public string CardId;
        public string Title;
        public string Message;
        public int ScoreDelta;
        public int BudgetDelta;
    }

    public class ConceptTally
    {
        public int Correct;
        public int Partial;
        public int Wrong;
        public int Total => Correct + Partial + Wrong;

        /// <summary>Aproveitamento de 0 a 1 (parcial vale meio). -1 quando o conceito não foi avaliado.</summary>
        public double Ratio => Total == 0 ? -1 : (Correct + 0.5 * Partial) / Total;
    }

    /// <summary>Registro de cada ação. Alimenta o HUD, a tela final e o JSON de evidências para o paper.</summary>
    public class FeedbackLog
    {
        readonly List<LogEntry> entries = new List<LogEntry>();
        readonly Dictionary<Concept, ConceptTally> tallies = new Dictionary<Concept, ConceptTally>();

        public event Action<LogEntry> Added;

        public FeedbackLog()
        {
            foreach (var c in Concepts.All) tallies[c] = new ConceptTally();
        }

        public IReadOnlyList<LogEntry> Entries => entries;
        public int HintsUsed { get; private set; }
        public int Errors { get; private set; }
        public int ValidMoves { get; private set; }
        public int Setbacks { get; private set; }
        public int Delays { get; private set; }
        public int NewBugs { get; private set; }

        public ConceptTally Tally(Concept c) => tallies[c];

        public LogEntry Add(LogEntry e)
        {
            entries.Add(e);
            if (e.Kind == LogKind.Hint) HintsUsed++;
            if (e.Kind == LogKind.Error) Errors++;
            if (e.Kind == LogKind.Setback) Setbacks++;
            if (e.Kind == LogKind.Delay) Delays++;
            if (e.Kind == LogKind.NewBug) NewBugs++;
            if (e.Kind == LogKind.Move || e.Kind == LogKind.Delivery) ValidMoves++;
            if (e.HasConcept && e.Kind != LogKind.Hint)
            {
                var t = tallies[e.Concept];
                if (e.Outcome == OutcomeKind.Correct) t.Correct++;
                else if (e.Outcome == OutcomeKind.Partial) t.Partial++;
                else t.Wrong++;
            }
            Added?.Invoke(e);
            return e;
        }

        public LogEntry Last => entries.Count > 0 ? entries[entries.Count - 1] : null;

        /// <summary>JSON da sessão (sem dados pessoais) para análise da validação.</summary>
        /// <param name="gameVersion">Versão do build (Fase 11), para a validação saber qual versão foi jogada; null omite o campo.</param>
        /// <param name="mode">Modo jogado (tutorial, classico, equipe, escritorio), para a análise da Fase 12; null omite o campo.</param>
        public string ToJson(GameResult result, string sessionId, string timestampIso, string gameVersion = null, string mode = null)
        {
            var w = new JsonWriter();
            w.Begin();
            w.Field("schema", "kanban-factory/session-v5");
            w.Field("session_id", sessionId);
            w.Field("timestamp", timestampIso);
            if (gameVersion != null) w.Field("game_version", gameVersion);
            if (mode != null) w.Field("mode", mode);
            if (result != null)
            {
                w.Field("phase_id", result.PhaseId);
                w.Field("difficulty", Difficulties.Code(result.Difficulty));
                w.Field("seed", result.Seed);
                w.Field("setbacks", result.Setbacks);
                w.Field("delays", result.Delays);
                w.Field("new_bugs", result.NewBugs);
                w.Field("end_reason", result.Reason.ToString());
                w.Field("score", result.Score);
                w.Field("stars", result.Stars);
                w.Field("delivered", result.Delivered);
                w.Field("total_cards", result.TotalCards);
                if (result.Weekly)
                {
                    w.Field("time_unit", "week");
                    w.Field("weeks_used", result.DaysPlayed);
                }
                else w.Field("days_used", result.DaysUsed);
                w.Field("budget_left", result.BudgetLeft);
                w.Field("avg_cycle_time", result.AverageCycleTime);
                w.Field("hints_used", result.HintsUsed);
                w.Field("errors", result.Errors);
                w.Field("valid_moves", result.ValidMoves);
                w.Field("best_streak", result.BestStreak);
                w.Field("organized_days", result.OrganizedDays);
                w.Field("days_played", result.DaysPlayed);
                w.Field("medal_bonus", result.MedalBonus);
                w.BeginArray("medals");
                foreach (var m in result.Medals)
                {
                    w.BeginObject();
                    w.Field("medal", Rewards.Code(m.Medal));
                    w.Field("earned", m.Earned ? 1 : 0);
                    w.EndObject();
                }
                w.EndArray();
            }
            w.BeginArray("concepts");
            foreach (var c in Concepts.All)
            {
                var t = tallies[c];
                w.BeginObject();
                w.Field("concept", Concepts.Code(c));
                w.Field("correct", t.Correct);
                w.Field("partial", t.Partial);
                w.Field("wrong", t.Wrong);
                w.EndObject();
            }
            w.EndArray();
            w.BeginArray("log");
            foreach (var e in entries)
            {
                w.BeginObject();
                w.Field("day", e.Day);
                w.Field("kind", e.Kind.ToString());
                if (e.HasConcept)
                {
                    w.Field("concept", Concepts.Code(e.Concept));
                    w.Field("outcome", e.Outcome.ToString());
                }
                if (e.CardId != null) w.Field("card", e.CardId);
                if (e.Title != null) w.Field("title", e.Title);
                if (e.Message != null) w.Field("message", e.Message);
                if (e.ScoreDelta != 0) w.Field("score_delta", e.ScoreDelta);
                if (e.BudgetDelta != 0) w.Field("budget_delta", e.BudgetDelta);
                w.EndObject();
            }
            w.EndArray();
            w.End();
            return w.ToString();
        }
    }

    /// <summary>Escritor JSON mínimo, para manter o núcleo sem dependências da Unity.</summary>
    public class JsonWriter
    {
        readonly StringBuilder sb = new StringBuilder();
        readonly Stack<bool> first = new Stack<bool>();

        public void Begin() { sb.Append('{'); first.Push(true); }
        public void End() { sb.Append('}'); first.Pop(); }

        public void BeginObject() { Comma(); sb.Append('{'); first.Push(true); }
        public void EndObject() { sb.Append('}'); first.Pop(); }

        public void BeginArray(string name) { Key(name); sb.Append('['); first.Push(true); }
        public void EndArray() { sb.Append(']'); first.Pop(); }

        public void Field(string name, string value) { Key(name); Str(value); }
        public void Field(string name, int value) { Key(name); sb.Append(value.ToString(CultureInfo.InvariantCulture)); }
        public void Field(string name, double value) { Key(name); sb.Append(value.ToString("0.###", CultureInfo.InvariantCulture)); }

        void Key(string name) { Comma(); Str(name); sb.Append(':'); }

        void Comma()
        {
            if (first.Count == 0) return;
            if (first.Peek()) { first.Pop(); first.Push(false); }
            else sb.Append(',');
        }

        void Str(string s)
        {
            if (s == null) { sb.Append("null"); return; }
            sb.Append('"');
            foreach (char ch in s)
            {
                switch (ch)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (ch < 0x20) sb.Append("\\u").Append(((int)ch).ToString("x4"));
                        else sb.Append(ch);
                        break;
                }
            }
            sb.Append('"');
        }

        public override string ToString() => sb.ToString();
    }
}
