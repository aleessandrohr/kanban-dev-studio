using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Atalhos do modo desenvolvedor (ADR-0055): levar a empresa a qualquer porte, dar dinheiro, reputação e XP e
    /// jogar contratos inteiros com o robô cuidadoso. Servem para testar o fluxo sem jogar tudo; nada disso aparece
    /// para o jogador sem o atalho de teclado.
    /// </summary>
    public static class DevTools
    {
        /// <summary>
        /// Leva a empresa ao porte pedido com os números que as metas pedem (entregas, reputação, caixa...). Subir
        /// deixa o aviso de porte novo pendente; descer só troca o porte.
        /// </summary>
        public static void JumpToTier(Company c, int tier)
        {
            tier = Math.Max(Tiers.Garage, Math.Min(Tiers.Max, tier));
            var d = c.Data;
            for (int t = 1; t <= tier; t++)
                foreach (var g in Tiers.Get(t).Goals) Meet(c, g);

            bool up = tier > d.tier;
            d.tier = tier;
            d.tierSeen = up ? tier - 1 : tier;
            d.bankrupt = false;
        }

        static void Meet(Company c, GoalDef g)
        {
            var d = c.Data;
            int target = Tiers.TargetOf(g, c.Settings);
            switch (g.Kind)
            {
                case GoalKind.Delivered: d.completed = Math.Max(d.completed, target); break;
                case GoalKind.Reputation: d.reputation = Math.Max(d.reputation, target); break;
                case GoalKind.NoDebt: ClearDebt(c); break;
                case GoalKind.Promotions: d.promotions = Math.Max(d.promotions, target); break;
                case GoalKind.Cash: d.cash = Math.Max(d.cash, target); break;
                case GoalKind.OnTimeStreak: d.onTimeStreak = Math.Max(d.onTimeStreak, target); break;
                // No empate, a empresa do jogador fica na frente: reputação 100 garante o topo dos dois rankings de reputação.
                default: d.reputation = 100; break;
            }
        }

        public static void AddCash(Company c, int amount) => c.Data.cash += amount;

        public static void AddReputation(Company c, int amount) => c.Data.reputation = Math.Max(0, Math.Min(100, c.Data.reputation + amount));

        public static void GiveXp(Company c, int xp)
        {
            foreach (var m in c.Data.team) m.xp += xp;
        }

        public static void ClearDebt(Company c)
        {
            c.Data.debt = 0;
            c.Data.loans.Clear();
        }

        /// <summary>
        /// Joga um contrato inteiro com o robô cuidadoso e acerta com o cliente. Sem contrato ativo, aceita a proposta
        /// <paramref name="offerIndex"/> (0 segura, 1 no tamanho, 2 ambiciosa), assinando as licenças liberadas que
        /// faltarem; se ainda faltar alguma, cai para a segura. Devolve o acerto, ou null se não deu para jogar.
        /// </summary>
        public static ContractSettlement PlayContract(Company c, int offerIndex, int seed)
        {
            if (c.IsBankrupt) return null;

            if (!c.HasActive)
            {
                var offers = c.Offers;
                var pick = offers[Math.Max(0, Math.Min(offers.Count - 1, offerIndex))];
                foreach (var id in c.MissingFor(pick)) c.SetLicense(id, true);
                if (c.MissingFor(pick).Count > 0) pick = offers[0];
                foreach (var id in c.MissingFor(pick)) c.SetLicense(id, true);
                if (!c.Accept(pick.id)) return null;
            }

            var def = c.CreateProject();
            def.seed = seed;
            var s = new GameState(def);
            s.UseCredit(c.CreateCredit());
            var r = AutoPlayer.PlayToEnd(s, true);
            return c.Settle(r, s.Credit);
        }

        /// <summary>Joga vários contratos seguidos; para na falência. Devolve os acertos.</summary>
        public static List<ContractSettlement> PlayContracts(Company c, int count, int offerIndex, int seed)
        {
            var list = new List<ContractSettlement>();
            for (int i = 0; i < count; i++)
            {
                var s = PlayContract(c, offerIndex, seed + i);
                if (s == null) break;
                list.Add(s);
            }
            return list;
        }
    }
}
