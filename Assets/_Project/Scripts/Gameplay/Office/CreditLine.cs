using System;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Linha de crédito do banco durante um projeto (ADR-0025): limite pela reputação, juros por dia sobre a
    /// dívida. O <see cref="GameState"/> cobra os juros no fim do dia e pede empréstimo quando o caixa zera.
    /// </summary>
    public class CreditLine
    {
        public int Limit;
        public double DailyRate;
        public int Debt;
        /// <summary>Emprestado durante este projeto.</summary>
        public int Borrowed;
        /// <summary>Juros pagos durante este projeto.</summary>
        public int InterestPaid;

        public int[] WeeklyInstallments = Array.Empty<int>();
        public int InstallmentsPaid;
        public int InstallmentAt(int completedWeeks) => completedWeeks < WeeklyInstallments.Length
            ? WeeklyInstallments[completedWeeks] : 0;

        public int PayWeeklyInstallment(int completedWeeks)
        {
            int amount = InstallmentAt(completedWeeks);
            InstallmentsPaid += amount;
            Limit += amount;
            return amount;
        }

        public int Available => Math.Max(0, Limit - Debt);

        public int DailyInterest => (int)Math.Ceiling(Debt * DailyRate);

        /// <summary>Empresta até o disponível e devolve quanto entrou.</summary>
        public int Borrow(int amount)
        {
            int a = Math.Max(0, Math.Min(amount, Available));
            Debt += a;
            Borrowed += a;
            return a;
        }
    }
}
