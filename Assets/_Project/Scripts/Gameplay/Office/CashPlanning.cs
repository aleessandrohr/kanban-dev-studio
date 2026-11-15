using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Orçamento de uma proposta (ADR-0059): o que a folha de hoje custa no prazo e o que sobra do valor.</summary>
    public struct ProjectBudget
    {
        public int Days;
        public int Value;
        /// <summary>Folha (salários e licenças) vezes o prazo; a IA fica de fora, porque depende de quem liga no menu da pessoa.</summary>
        public int Cost;
        public int Margin => Value - Cost;
        /// <summary>Até quantos dias de trabalho o valor do contrato paga a folha.</summary>
        public int BreakEvenDays;
    }

    /// <summary>
    /// Planejamento financeiro (ADR-0059), liberado pela licença de gestão financeira (ERP): projeção do caixa nos
    /// próximos projetos e orçamento de cada proposta. Contas simples e determinísticas, para ler, não para acertar.
    /// </summary>
    public static class CashPlanning
    {
        /// <summary>Quantos projetos recentes entram na média da projeção.</summary>
        public const int AverageOf = 4;

        /// <summary>Lucro médio dos últimos projetos, já sem a parte dos investidores.</summary>
        public static int AverageProfit(CompanyData d)
        {
            int n = Math.Min(AverageOf, d.history.Count), sum = 0;
            if (n == 0) return 0;
            for (int i = d.history.Count - n; i < d.history.Count; i++) sum += d.history[i].Profit - d.history[i].investors;
            return sum / n;
        }

        /// <summary>
        /// Caixa agora e depois de cada um dos próximos <paramref name="projects"/> projetos, se renderem como a média:
        /// entra o lucro médio, saem as parcelas dos empréstimos e metade do lucro abate a dívida de emergência.
        /// </summary>
        public static List<int> Projection(Company c, int projects)
        {
            var d = c.Data;
            int profit = AverageProfit(d), cash = d.cash, debt = d.debt;
            var paid = new List<int>();
            foreach (var l in d.loans) paid.Add(l.paidInstallments);

            var points = new List<int> { cash };
            for (int k = 0; k < projects; k++)
            {
                cash += profit;
                if (profit > 0 && debt > 0)
                {
                    int repay = Math.Min(debt, Math.Min(cash, profit * CampaignRules.AutoRepayPercent / 100));
                    cash -= repay;
                    debt -= repay;
                }
                for (int i = 0; i < d.loans.Count; i++)
                {
                    var l = d.loans[i];
                    if (paid[i] >= l.installments) continue;
                    cash -= paid[i] >= l.installments - 1 ? l.total - l.total / l.installments * (l.installments - 1) : l.total / l.installments;
                    paid[i]++;
                }
                points.Add(cash);
            }
            return points;
        }

        /// <summary>Em que projeto da projeção o último empréstimo termina (0 se não há empréstimo).</summary>
        public static int LoansEndAfter(CompanyData d)
        {
            int most = 0;
            foreach (var l in d.loans) most = Math.Max(most, l.installments - l.paidInstallments);
            return most;
        }

        public static ProjectBudget BudgetOf(Company c, ProjectOffer o)
        {
            int payroll = Math.Max(1, c.Payroll);
            return new ProjectBudget { Days = o.days, Value = o.value, Cost = payroll * o.days, BreakEvenDays = o.value / payroll };
        }
    }
}
