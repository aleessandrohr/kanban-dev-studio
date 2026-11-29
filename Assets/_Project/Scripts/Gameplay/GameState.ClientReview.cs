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
            if (!dst.Def.clientReview || Def.clientReviewChance <= 0 || clientReviews >= Def.maxClientReviews || !CanRaiseDecisionEvent) return false;
            if (card.Def.rework || card.Def.kind == CardKind.Defeito) return false;
            int prevented = ToolStats.ReviewsPrevented;
            double roll = rng.NextDouble();
            double chance = Def.clientReviewChance * card.BugModifier;
            bool hit = Hit(roll, chance, ActiveTools.clientReviewPercent, ref prevented);
            if (prevented > ToolStats.ReviewsPrevented)
            {
                ToolStats.ReviewsPrevented = prevented;
                ToolLog(card.Id, UsesWeeklyAvailability
                    ? GameText.Format("quadro.tool_help.review", PreventingTools(roll, chance, e => e.clientReviewPercent), card.Id)
                    : GameText.Format("quadro.game_state_client_review.o_cliente_aprovou_n_de", card.Id));
            }
            if (!hit) return false;

            clientReviews++;
            var ev = ClientReviewContent.For(card, clientReviews, Board.WorkStages, Board.Columns[0].Id);
            if (Def.tradeOffEvents) EventTradeOffs.Apply(ev);
            if (Def.progressiveContracts)
            {
                ev.injectCard.acceptanceFor = card.Id;
                ev.injectCard.milestone = card.Def.milestone;
            }
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Event, CardId = card.Id, Title = ev.title, Message = ev.description });
            RaiseDecisionEvent(ev, card);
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
                title = GameText.Get("quadro.game_state_client_review.revisao_do_cliente"),
                description = GameText.Format("quadro.game_state_client_review.o_cliente_revisou_n_no", card.Title),
                concept = Concept.DefinicaoDePronto,
                target = EventTarget.None,
                injectCard = new CardDef(id, (GameText.Get("quadro.game_state_client_review.ajuste_em") + " ") + card.Title, (GameText.Get("quadro.game_state_client_review.pedido_do_cliente_na_revisao") + " ") + card.Id, CardKind.Funcionalidade, work) { rework = true },
                options = new[]
                {
                    new EventOptionDef
                    {
                        label = GameText.Get("quadro.game_state_client_review.ajuste_no_topo_do_backlog"), outcome = OutcomeKind.Correct, scoreDelta = 20,
                        effect = EventEffect.InjectCard, columnId = backlogId,
                        explanation = GameText.Get("quadro.game_state_client_review.o_pedido_vira_um_cartao")
                    },
                    new EventOptionDef
                    {
                        label = GameText.Get("quadro.game_state_client_review.corrigir_por_fora_sem_cartao"), outcome = OutcomeKind.Wrong, scoreDelta = -25, budgetDelta = RushBudget,
                        explanation = GameText.Get("quadro.game_state_client_review.o_conserto_saiu_em_hora")
                    },
                    new EventOptionDef
                    {
                        label = GameText.Get("quadro.game_state_client_review.recusar_o_ajuste"), outcome = OutcomeKind.Wrong, scoreDelta = -25, budgetDelta = RefuseBudget,
                        explanation = GameText.Get("quadro.game_state_client_review.entregue_nao_e_aceito_o")
                    }
                }
            };
        }
    }
}
