using System;

namespace KanbanFactory.Gameplay
{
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
                case Difficulty.Facil: return GameText.Get("menu.difficulties.facil");
                case Difficulty.Dificil: return GameText.Get("menu.difficulties.dificil");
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
}
