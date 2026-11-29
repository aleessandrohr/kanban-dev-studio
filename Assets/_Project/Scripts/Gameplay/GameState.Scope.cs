using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Aditivo de escopo (beta.67): na campanha semanal, um pedido urgente que entra por evento estava fora do contrato.
    /// O cliente passa a pagar por ele, no valor médio de um cartão do contrato, e ele conta como entrega contratada.
    /// Bug, correção crítica e ajuste de aceite são imprevistos: entram no quadro, mas não mudam o contrato.
    /// </summary>
    public partial class GameState
    {
        readonly List<CardDef> scopeAdditions = new List<CardDef>();
        readonly Dictionary<string, int> scopeAdditionPhase = new Dictionary<string, int>();

        /// <summary>Cartões que o cliente acrescentou ao contrato durante o projeto.</summary>
        public IReadOnlyList<CardDef> ScopeAdditions => scopeAdditions;

        /// <summary>Quanto os aditivos somaram ao valor do contrato.</summary>
        public int ScopeAddedValue => scopeAdditions.Count * ScopeCardValue;

        /// <summary>Valor do contrato com os aditivos.</summary>
        public int ContractValueWithScope => Def.contractValue + ScopeAddedValue;

        /// <summary>Preço de um cartão acrescentado: o valor médio de um cartão do contrato, arredondado para R$ 50.</summary>
        public int ScopeCardValue => Def.cards.Length == 0 ? 0 : (int)Math.Round(Def.contractValue / (double)Def.cards.Length / 50) * 50;

        /// <summary>Quantos cartões o contrato tem agora: os originais e os aditivos.</summary>
        public int ContractCardCount => Def.cards.Length + scopeAdditions.Count;

        /// <summary>Fase do contrato a que o cartão pertence. O aditivo pertence à fase em que o cliente o pediu.</summary>
        int ContractPhaseOf(CardDef card) =>
            scopeAdditionPhase.TryGetValue(card.id, out int phase) ? phase : card.milestone == 1 ? 1 : 2;

        /// <summary>Aditivos da fase I que continuam em Pronto durante a fase II.</summary>
        int CarriedAdditions => ContractPhaseIndex != 2 ? 0
            : scopeAdditions.FindAll(c => ContractPhaseOf(c) == 1 && Board.Find(c.id) != null).Count;

        void ClearScopeAdditions()
        {
            scopeAdditions.Clear();
            scopeAdditionPhase.Clear();
        }

        /// <summary>Os cartões do contrato: os originais e os aditivos.</summary>
        IEnumerable<CardDef> ContractCardDefs
        {
            get
            {
                foreach (var c in Def.cards) yield return c;
                foreach (var c in scopeAdditions) yield return c;
            }
        }

        /// <summary>Um pedido urgente fora do escopo vira aditivo; bug, correção crítica e ajuste de aceite não.</summary>
        static bool IsScopeAddition(CardDef card) =>
            card != null && card.kind == CardKind.Urgente && string.IsNullOrEmpty(card.acceptanceFor);

        void RecordScopeAddition(EventDef ev, EventOptionDef opt)
        {
            if (!IsWeekly || !Def.projectResults || Def.contractValue <= 0) return;
            if (opt.effect != EventEffect.InjectCard || !IsScopeAddition(ev.injectCard)) return;
            if (Board.Find(ev.injectCard.id) == null || scopeAdditions.Exists(c => c.id == ev.injectCard.id)) return;

            scopeAdditions.Add(ev.injectCard);
            scopeAdditionPhase[ev.injectCard.id] = ContractPhaseIndex == 1 ? 1 : 2;
            Log.Add(new LogEntry
            {
                Day = Day, Kind = LogKind.Info, CardId = ev.injectCard.id,
                Message = GameText.Format("quadro.scope.added", ev.injectCard.title, ScopeCardValue.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("pt-BR")))
            });
        }
    }
}
