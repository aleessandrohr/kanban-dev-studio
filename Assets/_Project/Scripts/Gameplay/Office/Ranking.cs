using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Concorrente do ranking (ADR-0048): estúdio fictício, sem marca, logo nem produto real (os nomes que imitavam
    /// marcas saíram na beta.67). Tem reputação e valor de mercado.
    /// </summary>
    [Serializable]
    public class Competitor
    {
        public string name;
        public int reputation;
        /// <summary>Valor de mercado em R$. Zero nos saves de antes da beta.17.</summary>
        public int value;

        public Competitor() { }

        public Competitor(string name, int reputation, int value)
        {
            this.name = name;
            this.reputation = reputation;
            this.value = value;
        }
    }

    public enum RankingKind
    {
        Reputation,
        MarketValue
    }

    public class RankingEntry
    {
        public string Name;
        public int Reputation;
        public int Value;
        public bool IsPlayer;

        public int Score(RankingKind kind) => kind == RankingKind.Reputation ? Reputation : Value;
    }

    /// <summary>
    /// Dois rankings de mercado (ADR-0048): por reputação e por valor de mercado. Os concorrentes crescem um
    /// pouco a cada projeto, sem sorteio; os do topo crescem mais devagar, para o jogador poder alcançá-los.
    /// </summary>
    public static class Ranking
    {
        public static List<Competitor> Start() => new List<Competitor>
        {
            new Competitor(GameText.Get("escritorio.ranking.rival_1"), 70, 1050000),
            new Competitor(GameText.Get("escritorio.ranking.rival_2"), 62, 900000),
            new Competitor(GameText.Get("escritorio.ranking.rival_3"), 55, 650000),
            new Competitor(GameText.Get("escritorio.ranking.rival_4"), 46, 400000),
            new Competitor(GameText.Get("escritorio.ranking.rival_5"), 36, 225000),
            new Competitor(GameText.Get("escritorio.ranking.rival_6"), 24, 100000)
        };

        /// <summary>
        /// Os rivais ficam no save na ordem da lista inicial: o nome vem sempre da tabela de textos (beta.67). Assim os
        /// saves com os nomes antigos, que imitavam marcas reais, passam aos nomes fictícios, e o nome segue o idioma.
        /// </summary>
        public static void Rename(List<Competitor> list)
        {
            var names = Start();
            if (list.Count != names.Count) return;
            for (int i = 0; i < list.Count; i++) list[i].name = names[i].name;
        }

        public static List<Competitor> StartCampaign()
        {
            var list = Start();
            int[] openingReputation = { 185, 135, 95, 65, 40, 24 };
            for (int i = 0; i < list.Count; i++) list[i].reputation = openingReputation[i];
            return list;
        }

        public static void EvolveCampaign(List<Competitor> competitors, int deliveredContracts, int scope)
        {
            for (int i = 0; i < competitors.Count; i++)
            {
                var rival = competitors[i];
                int strength = competitors.Count - i;
                rival.reputation += 2 + strength / 2 + scope / 3 + (deliveredContracts + i) % 2;
                GrowValue(rival, deliveredContracts, i);
            }
        }

        static void GrowValue(Competitor rival, int contracts, int index)
        {
            int percent = (contracts * 3 + index * 5) % 4 + 2;
            long growth = (long)rival.value * percent / 100;
            rival.value = (int)Math.Min(int.MaxValue, rival.value + growth);
        }

        /// <summary>
        /// Depois do contrato número <paramref name="contracts"/>: reputação sobe de 1 a 5 (metade acima de 60,
        /// até 100) e o valor sobe de 2% a 5%.
        /// </summary>
        public static void Evolve(List<Competitor> list, int contracts)
        {
            for (int i = 0; i < list.Count; i++)
            {
                int step = (contracts * 7 + i * 13) % 5 + 1;
                int gain = list[i].reputation >= 60 ? (step + 1) / 2 : step;
                list[i].reputation = Math.Min(100, list[i].reputation + gain);
                GrowValue(list[i], contracts, i);
            }
        }

        /// <summary>
        /// Saves antigos tinham os concorrentes fictícios da beta.16 e nenhum valor: troca pela lista nova,
        /// já evoluída pelos contratos feitos. Devolve true se trocou.
        /// </summary>
        public static bool Upgrade(List<Competitor> list, int contracts)
        {
            if (list.Count > 0 && list.TrueForAll(c => c.value > 0))
            {
                Rename(list);
                return false;
            }

            list.Clear();
            list.AddRange(Start());
            for (int k = 1; k <= contracts; k++) Evolve(list, k);
            return true;
        }

        /// <summary>Do maior para o menor; no empate, a empresa do jogador fica na frente.</summary>
        public static List<RankingEntry> Of(string playerName, int playerReputation, int playerValue, List<Competitor> competitors, RankingKind kind, int competitorScale = 1)
        {
            var list = new List<RankingEntry> { new RankingEntry { Name = playerName, Reputation = playerReputation, Value = playerValue, IsPlayer = true } };
            foreach (var c in competitors) list.Add(new RankingEntry { Name = c.name, Reputation = c.reputation * competitorScale, Value = c.value });
            list.Sort((a, b) => a.Score(kind) != b.Score(kind) ? b.Score(kind).CompareTo(a.Score(kind)) : b.IsPlayer.CompareTo(a.IsPlayer));
            return list;
        }

        /// <summary>Posição da empresa do jogador, a partir de 1.</summary>
        public static int PositionOf(List<RankingEntry> ranking) => ranking.FindIndex(e => e.IsPlayer) + 1;
    }
}
