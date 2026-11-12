using System;

namespace KanbanFactory.Gameplay
{
    // Banco na campanha (ADR-0025): juros por dia e empréstimo de emergência quando o caixa zera.
    // Sem linha de crédito (Partida rápida, modo clássico), nada disto acontece e o orçamento esgotado encerra.
    public partial class GameState
    {
        /// <summary>Crédito da empresa no projeto do escritório; null fora da campanha.</summary>
        public CreditLine Credit { get; private set; }

        /// <summary>O banco cobriu o caixa (valor emprestado). A UI avisa o jogador.</summary>
        public event Action<int> LoanGranted;

        /// <summary>Liga o crédito da empresa antes de começar (só na campanha).</summary>
        public void UseCredit(CreditLine credit)
        {
            if (Phase == GamePhase.Briefing) Credit = credit;
        }

        /// <summary>Juros do dia, pagos junto com os salários.</summary>
        void ChargeInterest(DayReport report)
        {
            if (Credit == null || Credit.Debt <= 0) return;

            int interest = Credit.DailyInterest;
            Budget -= interest;
            Credit.InterestPaid += interest;
            report.Interest = interest;
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Day, Title = "Juros", Message = $"Juros do dia sobre a dívida de R$ {Credit.Debt}.", BudgetDelta = -interest });
        }

        /// <summary>
        /// Caixa zerado: com crédito disponível, o banco empresta o que falta mais três dias de custo e a partida
        /// segue. Sem crédito, a partida acaba por orçamento esgotado.
        /// </summary>
        bool IsBroke()
        {
            if (Budget > 0) return false;
            if (Credit == null || Credit.Available <= 0) return true;

            int need = 1 - Budget + DailyCost * 3;
            int lent = Credit.Borrow(need);
            Budget += lent;
            Log.Add(new LogEntry
            {
                Day = Day, Kind = LogKind.Setback, Title = "Empréstimo de emergência", BudgetDelta = lent,
                Message = $"O caixa zerou e o banco emprestou R$ {lent}. A dívida passa a R$ {Credit.Debt} e rende juros todo dia."
            });
            LoanGranted?.Invoke(lent);
            return Budget <= 0;
        }
    }
}
