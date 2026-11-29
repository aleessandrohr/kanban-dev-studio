namespace KanbanFactory.Gameplay
{
    // Eventos de decisão: disparo pelo dia e escolha de uma opção.
    public partial class GameState
    {
        const int DecisionEventIntervalWeeks = 2;
        int nextDecisionEventWeek;

        /// <summary>Campanha (ADR-0106): eventos que envolveram o cliente e a soma da relação nas escolhas.</summary>
        public int ClientEvents { get; private set; }
        public int ClientRelation { get; private set; }

        bool CanRaiseDecisionEvent => (!IsWeekly || Day >= nextDecisionEventWeek) && choiceEventsRaised < DecisionLimit;

        void RaiseDecisionEvent(EventDef ev, Card target)
        {
            if (IsWeekly) nextDecisionEventWeek = Day + DecisionEventIntervalWeeks;
            if (Def.tradeOffEvents) choiceEventsRaised++;
            firedEvents.Add(ev.id);
            PendingEvent = new ActiveEvent { Def = ev, Target = target, ProjectName = Def.projectName };
            Phase = GamePhase.Event;
            EventRaised?.Invoke(PendingEvent);
        }

        public EventResolution ChooseOption(int index)
        {
            Record("choose", index);
            if (Phase != GamePhase.Event || PendingEvent == null) return null;

            var ev = PendingEvent;
            if (index < 0 || index >= ev.Def.options.Length) return null;

            // Efeito
            var opt = ev.Def.options[index];
            bool atCapacity = opt.effect == EventEffect.InjectCard && !CanAddContractCard;
            if (!atCapacity)
            {
                Rules.ApplyEffect(Board, ev.Def, opt, ev.Target);
                ApplyContractEffect(opt);
                SetInjectedCardDeadline(ev.Def, opt);
                RecordScopeAddition(ev.Def, opt);
            }
            Score += opt.scoreDelta;
            Budget += opt.budgetDelta;
            // ADR-0106: na campanha a escolha é uma troca. Não conta como erro nem entra na nota por conceito; a relação
            // com o cliente vai para a nota de comunicação da entrega.
            bool tradeOff = Def.tradeOffEvents;
            if (!tradeOff && opt.outcome == OutcomeKind.Wrong) errorsToday++;
            if (tradeOff && EventTradeOffs.InvolvesClient(ev.Def))
            {
                ClientEvents++;
                ClientRelation += opt.clientDelta;
            }
            Log.Add(new LogEntry
            {
                Day = Day, Kind = LogKind.Event, HasConcept = !tradeOff, Concept = ev.Def.concept, Outcome = opt.outcome,
                CardId = ev.Target?.Id, Title = ev.Def.title + " → " + opt.label, Message = atCapacity ? GameText.Get("quadro.week.scope_at_capacity") : opt.explanation,
                ScoreDelta = opt.scoreDelta, BudgetDelta = opt.budgetDelta
            });

            // Volta ao jogo
            PendingEvent = null;
            Phase = GamePhase.Playing;
            var res = new EventResolution { Event = ev, Option = opt, Notice = atCapacity ? GameText.Get("quadro.week.scope_at_capacity") : null };
            if (!Def.progressiveContracts) CheckMilestones();

            // Avisos
            EventResolved?.Invoke(res);
            if (Def.progressiveContracts) CheckMilestones();
            if (IsBroke()) Finish(EndReason.OutOfBudget);
            // Revisão do cliente recusada no último cartão: agora sim a partida fecha (ADR-0049).
            else
            {
                CheckContractCompletion();
                if (!IsWeekly && CanAct) CheckEvents();
            }
            Changed?.Invoke();
            return res;
        }

        void SetInjectedCardDeadline(EventDef ev, EventOptionDef opt)
        {
            if (opt.effect != EventEffect.InjectCard || ev.injectCard == null || ev.injectCard.dueDays <= 0) return;

            var injected = Board.Find(ev.injectCard.id);
            if (injected != null) injected.DueDay = Day + ev.injectCard.dueDays;
        }

        void CheckEvents()
        {
            if (Def.events == null || Phase != GamePhase.Playing || !CanRaiseDecisionEvent) return;

            foreach (var ev in Def.events)
            {
                if (ev == null || string.IsNullOrEmpty(ev.id) || firedEvents.Contains(ev.id) || ev.day > Day) continue;

                if (!CanAddContractCard && ev.injectCard != null) continue;

                var target = Rules.PickTarget(Board, ev.target);
                if (IsWeekly && ev.target == EventTarget.CardInLastWorkColumn
                    && (target == null || Board.Columns[target.ColumnIndex] != Board.LastWorkColumn)) continue;
                if (ev.target != EventTarget.None && target == null) continue; // espera haver um cartão afetado
                if (Def.contextualCampaignEvents && !FitsCurrentContract(ev, target)) continue;

                RaiseDecisionEvent(ev, target);
                return;
            }
            // ADR-0106: sem evento marcado para a semana, a campanha pode sortear um do catálogo.
            if (Def.tradeOffEvents) CheckCampaignEvents();
        }
    }
}
