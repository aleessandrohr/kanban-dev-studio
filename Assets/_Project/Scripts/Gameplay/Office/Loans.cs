using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Empréstimo parcelado do banco (ADR-0050): valor, total a pagar e parcelas cobradas no fim de cada projeto.</summary>
    [Serializable]
    public class Loan
    {
        public string name;
        public int principal;
        /// <summary>Total a pagar: valor mais os juros do contrato.</summary>
        public int total;
        public int installments;
        public int paidAmount;
        public int paidInstallments;

        public int Remaining => Math.Max(0, total - paidAmount);
        public bool IsPaid => Remaining == 0;

        /// <summary>Parcela do próximo fim de projeto; a última leva o arredondamento.</summary>
        public int NextInstallment => paidInstallments >= installments - 1 ? Remaining : Math.Min(Remaining, total / installments);
    }

    /// <summary>Uma linha de crédito oferecida pelo banco.</summary>
    public class LoanOffer
    {
        public string Id;
        public string Name;
        public int Principal;
        public int Installments;
        /// <summary>Juros do contrato inteiro, em % do valor, já com a dificuldade.</summary>
        public int FeePercent;

        public int Total => Principal + Principal * FeePercent / 100;
        public int Installment => Total / Installments;
    }

    /// <summary>
    /// Empréstimos parcelados (ADR-0050). Juros fixos combinados na hora, parcela no fim de cada projeto, e a soma
    /// do que falta pagar conta no limite de crédito, junto com a dívida de emergência.
    /// </summary>
    public static class Loans
    {
        /// <summary>Juros de referência no Normal (1% ao dia na dívida de emergência = 10 milésimos).</summary>
        const int NormalPermille = 10;

        public static List<LoanOffer> OffersFor(CampaignSettings s) => new List<LoanOffer>
        {
            Offer("giro", GameText.Get("escritorio.loans.capital_de_giro"), 7500, 3, 6, s),
            Offer("expansao", GameText.Get("escritorio.loans.expansao"), 20000, 5, 12, s),
            Offer("investimento", "Investimento", 40000, 8, 20, s)
        };

        /// <summary>Os juros do contrato acompanham os da dificuldade: metade no Fácil, o dobro no Pesadelo.</summary>
        static LoanOffer Offer(string id, string name, int principal, int installments, int feeNormal, CampaignSettings s) => new LoanOffer
        {
            Id = id,
            Name = name,
            Principal = principal,
            Installments = installments,
            FeePercent = feeNormal * s.dailyInterestPermille / NormalPermille
        };

        public static Loan From(LoanOffer o) => new Loan { name = o.Name, principal = o.Principal, total = o.Total, installments = o.Installments };

        public static int[] Schedule(List<Loan> loans)
        {
            int length = 0;
            foreach (var loan in loans) length = Math.Max(length, loan.installments - loan.paidInstallments);
            var schedule = new int[length];
            foreach (var loan in loans)
            {
                int remaining = loan.Remaining;
                for (int week = 0; week + loan.paidInstallments < loan.installments; week++)
                {
                    int amount = week + loan.paidInstallments == loan.installments - 1
                        ? remaining : Math.Min(remaining, loan.total / loan.installments);
                    schedule[week] += amount;
                    remaining -= amount;
                }
            }
            return schedule;
        }

        public static int Balance(List<Loan> loans)
        {
            int sum = 0;
            foreach (var l in loans) sum += l.Remaining;
            return sum;
        }
    }
}
