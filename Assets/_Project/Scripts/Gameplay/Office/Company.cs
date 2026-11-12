using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Dados salvos da empresa (JsonUtility: só campos públicos, sem nulos em classes).</summary>
    [Serializable]
    public class CompanyData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public string name = "KANBAN FACTORY";
        public int cash = Company.StartCash;
        public int completed;
        public int failed;
        public bool hasActive;
        public ProjectOffer active = new ProjectOffer();
        public bool hasLast;
        public ContractSettlement last = new ContractSettlement();

        public int Contracts => completed + failed;
    }

    /// <summary>
    /// A empresa no escritório (ADR-0043): caixa, contrato em andamento e o acerto do último.
    /// Banco, salários, ranking e contratação entram nas Fases 7 e 8.
    /// </summary>
    public class Company
    {
        public const int StartCash = 5000;

        public CompanyData Data { get; }

        public Company() : this(new CompanyData()) { }

        public Company(CompanyData data)
        {
            Data = data ?? new CompanyData();
        }

        public int Cash => Data.cash;
        public bool HasActive => Data.hasActive;
        public ProjectOffer Active => Data.hasActive ? Data.active : null;
        public ContractSettlement Last => Data.hasLast ? Data.last : null;

        public List<ProjectOffer> Offers => OfficeContent.OffersFor(Data.Contracts);

        /// <summary>Aceita a proposta e recebe o sinal. Falha se já há contrato ou a proposta não está no mural.</summary>
        public bool Accept(string offerId)
        {
            if (HasActive) return false;

            var offer = Offers.Find(o => o.id == offerId);
            if (offer == null) return false;

            Data.active = offer;
            Data.hasActive = true;
            Data.cash += offer.Deposit;
            return true;
        }

        /// <summary>O quadro do contrato em andamento.</summary>
        public PhaseDefinition CreateProject() => HasActive ? OfficeContent.ProjectFor(Data.active) : null;

        /// <summary>Fecha o contrato com o resultado do quadro e lança o acerto no caixa.</summary>
        public ContractSettlement Settle(GameResult result)
        {
            if (!HasActive || result == null) return null;

            var s = Contract.Settle(Data.active, result);
            Data.cash += s.Payment;
            if (s.completed) Data.completed++;
            else Data.failed++;
            Data.hasActive = false;
            Data.active = new ProjectOffer();
            Data.last = s;
            Data.hasLast = true;
            return s;
        }
    }
}
