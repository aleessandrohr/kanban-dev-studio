using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Orçamento de uma proposta (ADR-0059): custo de operação até o prazo e margem prevista.</summary>
    public struct ProjectBudget
    {
        public int Days;
        public int Value;
        /// <summary>Salários e serviços ativos por semana, multiplicados pelo prazo.</summary>
        public int Cost;
        public int Margin => Value - Cost;
    }

    /// <summary>
    /// Planejamento financeiro (ADR-0059), liberado pela licença de gestão financeira (ERP): projeção do caixa nos
    /// próximos projetos e orçamento de cada proposta. Contas simples e determinísticas, para ler, não para acertar.
    /// </summary>
    public static class CashPlanning
    {
        /// <summary>Quantos projetos recentes entram na média da projeção.</summary>
        public const int AverageOf = 4;

        /// <summary>Lucro médio dos últimos projetos.</summary>
        public static int AverageProfit(CompanyData d)
        {
            int n = Math.Min(AverageOf, d.history.Count), sum = 0;
            if (n == 0) return 0;
            for (int i = d.history.Count - n; i < d.history.Count; i++) sum += d.history[i].Profit;
            return sum / n;
        }

        /// <summary>Caixa agora e depois de cada um dos próximos <paramref name="projects"/> projetos, se renderem como a média.</summary>
        public static List<int> Projection(Company c, int projects)
        {
            int profit = AverageProfit(c.Data), cash = c.Data.cash;
            var points = new List<int> { cash };
            for (int k = 0; k < projects; k++)
            {
                cash += profit;
                points.Add(cash);
            }
            return points;
        }

        public static ProjectBudget BudgetOf(Company c, ProjectOffer o)
        {
            return new ProjectBudget { Days = o.days, Value = o.value, Cost = c.WeeklyOperatingCost * o.days };
        }
    }
}
