using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Um marco da empresa: conquista da campanha que fica no escritório (ADR-0106, etapa 4).</summary>
    public class CompanyMilestone
    {
        public string Id;
        public Func<Company, bool> Reached;
        public string Name => GameText.Get("marcos." + Id + ".name");
        public string Text => GameText.Get("marcos." + Id + ".text");
    }

    /// <summary>
    /// Marcos da empresa no lugar das medalhas por contrato (ADR-0106): conquistados ao longo da campanha, contados
    /// pelos totais da empresa (o histórico de projetos guarda só os últimos). Não dão dinheiro nem reputação: marcam o
    /// caminho. A tela de entrega avisa os que o contrato acabou de conquistar.
    /// </summary>
    public static class CompanyMilestones
    {
        public static readonly CompanyMilestone[] All =
        {
            M("primeira-entrega", c => c.Data.completed >= 1),
            M("no-prazo-5", c => c.Data.onTimeDeliveries >= 5),
            M("sequencia-3", c => c.Data.onTimeStreak >= 3),
            M("sem-bug", c => c.Data.cleanDeliveries >= 1),
            M("cinco-estrelas", c => c.Data.fiveStarDeliveries >= 1),
            M("fluxo-limpo", c => c.Data.smoothFlowDeliveries >= 1),
            M("aditivo", c => c.Data.addendumDeliveries >= 1),
            M("entregas-10", c => c.Data.completed >= 10),
            M("cliente-fiel", c => c.Data.fiveStarDeliveries >= 5),
            M("equipe-6", c => c.Data.team.Count >= 6),
            M("porte-media", c => c.Tier >= Tiers.Medium),
            M("multinacional", c => c.Tier >= Tiers.Giant)
        };

        public static CompanyMilestone Get(string id) => Array.Find(All, m => m.Id == id);

        /// <summary>Conta o contrato fechado nos totais dos marcos.</summary>
        public static void Count(CompanyData d, ContractSettlement s)
        {
            if (!s.completed) return;
            if (!s.deliveredLate) d.onTimeDeliveries++;
            if (s.bugs + s.clientReviews == 0) d.cleanDeliveries++;
            if (s.rating != null && s.rating.stars >= 5) d.fiveStarDeliveries++;
            if (string.IsNullOrEmpty(s.bottleneck)) d.smoothFlowDeliveries++;
            if (s.scopeAdded > 0) d.addendumDeliveries++;
        }

        /// <summary>Marca os marcos alcançados e devolve os ids dos que são novos.</summary>
        public static List<string> Check(Company c)
        {
            var earned = new List<string>();
            c.Data.milestones ??= new List<string>();
            foreach (var m in All)
            {
                if (c.Data.milestones.Contains(m.Id) || !m.Reached(c)) continue;
                c.Data.milestones.Add(m.Id);
                earned.Add(m.Id);
            }
            return earned;
        }

        /// <summary>Saves de antes dos marcos: os totais saem do histórico guardado e os marcos já alcançados ficam marcados, sem aviso.</summary>
        public static void Upgrade(Company c)
        {
            var d = c.Data;
            d.milestones ??= new List<string>();
            if (d.milestonesReady) return;
            d.milestonesReady = true;
            foreach (var s in d.history) Count(d, s);
            Check(c);
        }

        static CompanyMilestone M(string id, Func<Company, bool> reached) => new CompanyMilestone { Id = id, Reached = reached };
    }
}
