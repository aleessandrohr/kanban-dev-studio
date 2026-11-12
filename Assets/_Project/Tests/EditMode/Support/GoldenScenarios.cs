using System.Collections.Generic;
using KanbanFactory.Gameplay;

namespace KanbanFactory.Tests
{
    /// <summary>
    /// Partidas de referência do modo clássico (golden master). Cada cenário joga uma partida inteira
    /// com semente fixa e devolve o JSON do registro. Os arquivos esperados ficam em
    /// <c>Tests/EditMode/Golden/</c> e são gerados por <c>Tools/Simulator</c> (ver docs/standards).
    /// </summary>
    public static class GoldenScenarios
    {
        public const string Timestamp = "2026-01-01T00:00:00Z";

        static readonly int[] Seeds = { 1, 7, 42 };

        public class Scenario
        {
            public string Name;
            public Difficulty? Difficulty;
            public int Seed;
            public bool Scripted;
            /// <summary>Joga a fase com equipe (ADR-0030) em vez do modo clássico.</summary>
            public bool Team;

            public override string ToString() => Name;
        }

        public static IEnumerable<Scenario> All()
        {
            yield return new Scenario { Name = "sem-dificuldade_auto", Seed = 1 };

            foreach (var d in Difficulties.All)
            {
                foreach (int seed in Seeds)
                {
                    string code = Difficulties.Code(d);
                    yield return new Scenario { Name = $"{code}_s{seed}_auto", Difficulty = d, Seed = seed };
                    yield return new Scenario { Name = $"{code}_s{seed}_scripted", Difficulty = d, Seed = seed, Scripted = true };
                }
            }

            foreach (var d in Difficulties.All)
            {
                string code = Difficulties.Code(d);
                yield return new Scenario { Name = $"equipe_{code}_s7_auto", Difficulty = d, Seed = 7, Team = true };
                yield return new Scenario { Name = $"equipe_{code}_s7_scripted", Difficulty = d, Seed = 7, Scripted = true, Team = true };
            }
        }

        /// <summary>Joga o cenário e devolve o JSON completo da partida.</summary>
        public static string Play(Scenario scenario)
        {
            var def = scenario.Team ? TeamContent.Create() : Phase1Content.Create();
            if (scenario.Difficulty.HasValue) def = Difficulties.Apply(def, scenario.Difficulty.Value);
            def.seed = scenario.Seed;

            var state = new GameState(def);
            var result = scenario.Scripted
                ? ScriptedPlayer.PlayToEnd(state, scenario.Seed)
                : AutoPlayer.PlayToEnd(state) ?? state.BuildResult();

            return state.Log.ToJson(result, scenario.Name, Timestamp);
        }
    }
}
