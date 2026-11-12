using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Concorrente fictício do ranking (ADR-0027): nome inventado, sem marca real.</summary>
    [Serializable]
    public class Competitor
    {
        public string name;
        public int reputation;

        public Competitor() { }

        public Competitor(string name, int reputation)
        {
            this.name = name;
            this.reputation = reputation;
        }
    }

    public class RankingEntry
    {
        public string Name;
        public int Reputation;
        public bool IsPlayer;
    }

    /// <summary>Ranking de mercado por reputação. Os concorrentes sobem um pouco a cada projeto, sem sorteio.</summary>
    public static class Ranking
    {
        public static List<Competitor> Start() => new List<Competitor>
        {
            new Competitor("FÁBRICA DE BITS", 45),
            new Competitor("NUVEM SUL SISTEMAS", 35),
            new Competitor("ROTA DIGITAL", 25),
            new Competitor("PIXEL & CIA", 18),
            new Competitor("SERRA AZUL SOFTWARE", 12)
        };

        /// <summary>Depois do contrato número <paramref name="contracts"/>: cada concorrente ganha de 1 a 5, até 100.</summary>
        public static void Evolve(List<Competitor> list, int contracts)
        {
            for (int i = 0; i < list.Count; i++)
            {
                int gain = (contracts * 7 + i * 13) % 5 + 1;
                list[i].reputation = Math.Min(100, list[i].reputation + gain);
            }
        }

        /// <summary>Do maior para o menor; no empate, a empresa do jogador fica na frente.</summary>
        public static List<RankingEntry> Of(string playerName, int playerReputation, List<Competitor> competitors)
        {
            var list = new List<RankingEntry> { new RankingEntry { Name = playerName, Reputation = playerReputation, IsPlayer = true } };
            foreach (var c in competitors) list.Add(new RankingEntry { Name = c.name, Reputation = c.reputation });
            list.Sort((a, b) => a.Reputation != b.Reputation ? b.Reputation.CompareTo(a.Reputation) : b.IsPlayer.CompareTo(a.IsPlayer));
            return list;
        }

        /// <summary>Posição da empresa do jogador, a partir de 1.</summary>
        public static int PositionOf(List<RankingEntry> ranking) => ranking.FindIndex(e => e.IsPlayer) + 1;
    }
}
