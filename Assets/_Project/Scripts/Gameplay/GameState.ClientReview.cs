namespace KanbanFactory.Gameplay
{
    // Revisão do cliente no Pronto (ADR-0049): só na campanha, a partir do 2º contrato.
    public partial class GameState
    {
        int clientReviews;

        /// <summary>Quantas vezes o cliente pediu ajuste neste projeto.</summary>
        public int ClientReviews => clientReviews;

        /// <summary>
        /// Sorteia se o cliente, ao revisar o cartão que chegou na coluna de aceite, pede um ajuste. Retrabalho e
        /// defeito não passam de novo pela revisão. Sem a chance definida (modo clássico, tutorial) nada é sorteado,
        /// então o golden master não muda.
        /// </summary>
        bool TryClientReview(Card card, Column dst)
        {
            if (!dst.Def.clientReview || Def.clientReviewChance <= 0 || clientReviews >= Def.maxClientReviews) return false;
            if (card.Def.rework || card.Def.kind == CardKind.Defeito) return false;
            int prevented = ToolStats.ReviewsPrevented;
            bool hit = Hit(rng.NextDouble(), Def.clientReviewChance * card.BugModifier, ActiveTools.clientReviewPercent, ref prevented);
            if (prevented > ToolStats.ReviewsPrevented)
            {
                ToolStats.ReviewsPrevented = prevented;
                ToolLog(card.Id, $"O cliente aprovou {card.Id} de primeira: o critério de aceite estava claro.");
            }
            if (!hit) return false;

            clientReviews++;
            var ev = ClientReviewContent.For(card, clientReviews, Board.WorkStages, Board.Columns[0].Id);
            firedEvents.Add(ev.id);
            PendingEvent = new ActiveEvent { Def = ev, Target = card };
            Phase = GamePhase.Event;
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Event, CardId = card.Id, Title = ev.title, Message = ev.description });
            EventRaised?.Invoke(PendingEvent);
            return true;
        }
    }

    /// <summary>O evento de revisão do cliente: o ajuste entra no quadro, vira trabalho escondido ou é recusado.</summary>
    public static class ClientReviewContent
    {
        public const int RushBudget = -300, RefuseBudget = -600;

        public static EventDef For(Card card, int index, int workStages, string backlogId)
        {
            var work = new int[workStages];
            for (int i = 0; i < work.Length; i++) work[i] = 1;
            string id = "AJ-" + index.ToString("00");
            return new EventDef
            {
                id = "revisao-cliente-" + index,
                title = "Revisão do cliente",
                description = $"O cliente revisou \"{card.Title}\" no Pronto e pediu um ajuste: um detalhe não bate com o critério de aceite combinado.",
                concept = Concept.DefinicaoDePronto,
                target = EventTarget.None,
                injectCard = new CardDef(id, "Ajuste em " + card.Title, "Pedido do cliente na revisão de " + card.Id, CardKind.Funcionalidade, work) { rework = true },
                options = new[]
                {
                    new EventOptionDef
                    {
                        label = "Ajuste no topo do Backlog", outcome = OutcomeKind.Correct, scoreDelta = 20,
                        effect = EventEffect.InjectCard, columnId = backlogId,
                        explanation = "O pedido vira um cartão visível de retrabalho e é puxado quando abrir vaga, sem furar o WIP. O critério de aceite fica claro para a próxima vez."
                    },
                    new EventOptionDef
                    {
                        label = "Corrigir por fora, sem cartão", outcome = OutcomeKind.Wrong, scoreDelta = -25, budgetDelta = RushBudget,
                        explanation = "O conserto saiu em hora extra que não aparece no quadro. O fluxo parece melhor do que é, e o custo escondido sai do caixa."
                    },
                    new EventOptionDef
                    {
                        label = "Recusar o ajuste", outcome = OutcomeKind.Wrong, scoreDelta = -25, budgetDelta = RefuseBudget,
                        explanation = "Entregue não é aceito: o cliente desconta do pagamento o que não cumpre o critério de aceite."
                    }
                }
            };
        }
    }
}
