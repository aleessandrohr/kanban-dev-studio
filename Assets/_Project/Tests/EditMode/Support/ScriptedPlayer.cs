using System;
using KanbanFactory.Gameplay;

namespace KanbanFactory.Tests
{
    /// <summary>
    /// Jogador de teste que mistura boas práticas com erros, escolhas de evento ao acaso e dicas.
    /// É determinístico pela semente, para que o golden master cubra também os caminhos de erro.
    /// </summary>
    public static class ScriptedPlayer
    {
        const double RandomMoveChance = 0.15;
        const double HintChance = 0.05;
        const double ReassignChance = 0.10;

        /// <summary>Joga até o fim e devolve o resultado (ou o parcial, se passar do limite de passos).</summary>
        public static GameResult PlayToEnd(GameState s, int seed, int maxSteps = 3000)
        {
            var rng = new Random(seed * 31 + 7);

            for (int i = 0; i < maxSteps && Step(s, rng); i++) { }

            return s.Result ?? s.BuildResult();
        }

        static bool Step(GameState s, Random rng)
        {
            if (s.Phase == GamePhase.Result) return false;

            if (s.Phase == GamePhase.Event)
            {
                s.ChooseOption(rng.Next(s.PendingEvent.Def.options.Length));
                return true;
            }

            if (s.Phase == GamePhase.Playing)
            {
                double roll = rng.NextDouble();
                if (roll < HintChance)
                {
                    s.RequestHint();
                    return true;
                }

                if (roll < HintChance + RandomMoveChance && TryRandomMove(s, rng)) return true;

                // Só no modo com equipe, para não mudar os sorteios do modo clássico.
                bool reassign = s.HasTeam && roll >= HintChance + RandomMoveChance && roll < HintChance + RandomMoveChance + ReassignChance;
                if (reassign && TryRandomAssign(s, rng)) return true;
            }

            return AutoPlayer.Step(s);
        }

        /// <summary>Realoca uma pessoa ao acaso para um cartão em trabalho (pode ser inválido ou fora da área).</summary>
        static bool TryRandomAssign(GameState s, Random rng)
        {
            var dev = s.Team.Members[rng.Next(s.Team.Members.Count)];
            var work = s.Board.Columns.FindAll(c => c.Kind == ColumnKind.Work && c.Count > 0);
            if (work.Count == 0) return false;

            var col = work[rng.Next(work.Count)];
            s.Assign(dev.Id, col.Cards[rng.Next(col.Count)].Id);
            return true;
        }

        static bool TryRandomMove(GameState s, Random rng)
        {
            var columns = s.Board.Columns;
            var source = columns[rng.Next(columns.Count - 1)];
            if (source.Count == 0) return false;

            var card = source.Cards[rng.Next(source.Count)];
            s.TryMove(card.Id, rng.Next(columns.Count));
            return true;
        }
    }
}
