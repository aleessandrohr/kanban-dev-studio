using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Encaixe da proposta na capacidade da equipe (ADR-0023).</summary>
    public enum OfferFit
    {
        Segura,
        NoTamanho,
        Ambiciosa
    }

    /// <summary>Proposta de um cliente no mural do escritório.</summary>
    [Serializable]
    public class ProjectOffer
    {
        public string id;
        public string client;
        public string projectName;
        public OfferFit fit;
        /// <summary>Projeto da curva (ver <see cref="ProjectTemplates"/>).</summary>
        public int template;
        /// <summary>Escopo: quantos cartões do backlog e em quantos dias.</summary>
        public int cards;
        public int days;
        public int value;
        public int tier;
        public int finePercent;
        public bool weeklyPlanning;
        public bool weeklyFlow;
        public bool projectResults;
        // Fica no contrato aceito para a retomada sortear o mesmo catálogo e reproduzir as escolhas pelo índice.
        public bool contextualCampaignEvents;
        public int rulesVersion;
        public int plannedWeeks;
        public int ReserveWeeks => System.Math.Max(0, days - plannedWeeks);
        public bool sequentialDelivery;
        public bool Progressive => finePercent > 0;
        /// <summary>Contratos já feitos quando a proposta apareceu: decide as colunas do quadro (ADR-0049).</summary>
        public int stage;

        public int Deposit => Contract.DepositOf(value);
        public int Fine => FineOn(value);
        public int FineOn(int amount) => Progressive ? (int)Math.Round(amount * finePercent / 100.0) : Contract.FineOf(amount);
    }

    /// <summary>Acerto de um contrato no fim do projeto.</summary>
    [Serializable]
    public class ContractSettlement
    {
        public string client;
        public string projectName;
        public bool completed;
        public bool deliveredLate;
        public int extensionWeeks;
        public int delivered;
        public int total;
        public int value;
        public int earned;
        public int deposit;
        public int fine;
        /// <summary>Gasto do projeto pago pelo caixa: salários, multas e imprevistos do quadro (ADR-0035).</summary>
        public int cost;
        /// <summary>Marcos (ADR-0076): o que já entrou no caixa durante o projeto, parcela a parcela.</summary>
        public int milestonePaid;
        public int milestonePaidWeek;
        public string milestoneName;
        public bool phased;
        /// <summary>Dias usados e prazo do contrato, para o histórico mostrar o atraso.</summary>
        public int days;
        public int deadline;
        public int reputationBefore;
        public int reputationAfter;
        public int performanceBonus;
        /// <summary>Quanto os aditivos de escopo somaram ao valor do contrato (beta.67).</summary>
        public int scopeAdded;
        public int cashAfter;
        public int positionAfter;
        /// <summary>Valor da empresa e posição no ranking de valor depois do acerto (beta.76), para o Financeiro.</summary>
        public int valueAfter;
        public int valuePositionAfter;

        // ---- O que aconteceu no projeto (beta.71), para o painel de Projetos ----
        /// <summary><see cref="OfferFit"/> da proposta aceita.</summary>
        public int fit;
        public int plannedWeeks;
        public int stars;
        /// <summary>Nota do cliente por critério (ADR-0106). Em saves antigos vem zerada.</summary>
        public ClientRating rating;
        public int score;
        public int bugs;
        public int delays;
        public int setbacks;
        public int clientReviews;
        public int errors;
        public int organizedWeeks;
        public int bugsPrevented, reviewsPrevented, delaysPrevented;
        /// <summary>Coluna onde o fluxo acumulou e a média de cartões nela, em décimos (sem gargalo: null).</summary>
        public string clientVerdict;
        public int cycleTimeTenths;
        public bool flowReviewRecorded;
        public int weeksWithoutBoardErrors, dependencyBlockedWeeks, bottleneckWeeks;
        public string bottleneck;
        public int bottleneckTenths;
        public List<ProjectEvent> events = new List<ProjectEvent>();
        public List<ProjectPerson> people = new List<ProjectPerson>();
        /// <summary>Beta.76: medalhas avaliadas, aproveitamento por conceito e cartões prontos semana a semana.</summary>
        public List<ProjectMedal> medals = new List<ProjectMedal>();
        public List<ProjectConcept> concepts = new List<ProjectConcept>();
        public List<int> doneByWeek = new List<int>();
        /// <summary>Marcos da empresa que este contrato conquistou (ADR-0106, etapa 4).</summary>
        public List<string> milestones = new List<string>();

        /// <summary>O que entra (ou sai) do caixa agora: o sinal já tinha entrado ao aceitar. Com marcos, as parcelas também.</summary>
        public int Payment => Net - deposit - milestonePaid;

        /// <summary>Receita do contrato inteiro, somando o sinal e tirando a multa.</summary>
        public int Net => earned + performanceBonus - fine;

        /// <summary>Lucro do projeto: receita menos o que o projeto gastou.</summary>
        public int Profit => Net - cost;
    }

    /// <summary>Regras do contrato (ADR-0024 e ADR-0043): sinal de 30%, pagamento proporcional e multa de 30% se não concluir.</summary>
    public static class Contract
    {
        public const double DepositRate = 0.3;
        public const double FineRate = 0.3;

        public static int DepositOf(int value) => (int)Math.Round(value * DepositRate);

        public static int FineOf(int value) => (int)Math.Round(value * FineRate);

        public static ContractSettlement Settle(ProjectOffer offer, int delivered, int total, bool completed)
        {
            int safeTotal = Math.Max(1, total);
            int done = Math.Max(0, Math.Min(delivered, safeTotal));
            return new ContractSettlement
            {
                client = offer.client,
                projectName = offer.projectName,
                completed = completed,
                delivered = done,
                total = total,
                value = offer.value,
                earned = completed ? offer.value : (int)Math.Round((double)offer.value * done / safeTotal),
                deposit = offer.Deposit,
                fine = completed ? 0 : offer.Fine
            };
        }

        /// <param name="budget">Verba com que o quadro começou; o que faltar no fim foi gasto pelo projeto.</param>
        public static ContractSettlement Settle(ProjectOffer offer, GameResult r, int budget)
        {
            var s = Settle(offer, r.Delivered, r.TotalCards, r.Reason == EndReason.AllDelivered);
            if (r.HasMilestones && !offer.Progressive)
            {
                // Marcos (ADR-0076): rende só o marco fechado; as parcelas já entraram no caixa do projeto.
                s.earned = r.MilestoneEarned;
                s.milestonePaid = r.MilestonePaid;
            }
            // Aditivos de escopo (beta.67): o pedido urgente acrescentado durante o projeto aumenta o contrato.
            int value = offer.value + (offer.Progressive ? r.ScopeAddedValue : 0);
            if (value != offer.value)
            {
                s.value = value;
                s.scopeAdded = r.ScopeAddedValue;
                if (s.completed) s.earned = value;
            }
            if (offer.Progressive)
            {
                s.milestonePaid = r.MilestonePaid;
                s.milestonePaidWeek = r.MilestonePaidWeek;
                s.milestoneName = r.MilestoneName;
                s.phased = offer.sequentialDelivery && r.HasMilestones;
                if (r.ContractCards > 0 && !s.completed)
                {
                    int milestoneValue = r.HasMilestones ? MilestoneRules.WeeklyEntitlement(offer.value) : 0;
                    int remainingCards = r.ContractCards - r.MilestoneCards;
                    int delivered = r.ContractDelivered - r.MilestoneDelivered;
                    s.earned = r.MilestoneEarned + (remainingCards > 0
                        ? (int)Math.Round((double)(value - milestoneValue) * delivered / remainingCards) : 0);
                }
            }
            if (r.Weekly && !s.completed)
                s.fine = offer.FineOn(Math.Max(0, value - s.earned));

            if (r.OriginalDeadlineMissed)
            {
                s.earned = r.AcceptedContractValue;
                s.fine = r.DeadlineFine;
                s.deliveredLate = s.completed;
                s.extensionWeeks = r.ExtensionWeeks;
            }

            if (offer.projectResults)
            {
                s.delivered = r.ContractDelivered;
                s.total = r.ContractCards;
                if (s.completed && !s.deliveredLate)
                {
                    int percent = r.Stars >= 5 ? 5 : r.Stars == 4 ? 2 : 0;
                    s.performanceBonus = (int)Math.Round(value * percent / 100.0);
                }
            }

            // O caixa do fim inclui as parcelas: o gasto do projeto não conta com elas.
            s.cost = budget - (r.BudgetLeft - s.milestonePaid);
            return s;
        }
    }
}
