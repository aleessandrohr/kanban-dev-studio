using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Eventos da campanha como trocas (ADR-0106): cada opção custa algo diferente (prazo, dinheiro, cliente, trabalho)
    /// e nenhuma é "a errada". A explicação depois da escolha descreve a consequência e o princípio de Kanban, sem
    /// nota. O modo Avulso e o tutorial continuam com acerto, parcial e erro.
    /// </summary>
    public static class EventTradeOffs
    {
        /// <summary>Relação com o cliente por opção, na ordem das opções de cada evento.</summary>
        static readonly Dictionary<string, int[]> ClientByEvent = new Dictionary<string, int[]>
        {
            ["ev-defeito-critico"] = new[] { 1, 0, -1 },
            ["ev-gerente-wip"] = new[] { 1, 0, -1 },
            ["ev-pedido-urgente"] = new[] { 1, -1, 1 },
            [ClientReviewPrefix] = new[] { 1, 0, -2 }
        };

        public const string ClientReviewPrefix = "revisao-cliente";

        /// <summary>Converte os eventos do contrato: tira os de dano obrigatório e aplica as trocas.</summary>
        public static void Apply(PhaseDefinition def)
        {
            def.tradeOffEvents = true;
            if (def.events == null) return;
            var kept = new List<EventDef>();
            foreach (var ev in def.events)
            {
                if (ev == null || ev.forced) continue;
                Apply(ev);
                if (def.contextualCampaignEvents) ApplyContext(ev);
                kept.Add(ev);
            }
            def.events = kept.ToArray();
        }

        static void ApplyContext(EventDef ev)
        {
            if (ev.options == null) return;
            string key = "eventos.contexto." + (ev.id ?? "").Replace('-', '_');
            for (int i = 0; i < ev.options.Length; i++)
            {
                string result = key + "." + i + ".result";
                if (GameText.Has(result)) ev.options[i].explanation = GameText.Get(result);
            }
            if (ev.options.Length != 2 || (ev.id != "pes-fornecedor" && ev.id != "pes-escopo")) return;

            bool supplier = ev.id == "pes-fornecedor";
            Array.Resize(ref ev.options, 3);
            ev.options[2] = new EventOptionDef
            {
                label = GameText.Get(key + ".2.label"),
                detail = GameText.Get(key + ".2.detail"),
                explanation = GameText.Get(key + ".2.result"),
                effect = supplier ? EventEffect.BugRisk : EventEffect.ExtendDeadline,
                effectAmount = supplier ? 15 : 1,
                outcome = OutcomeKind.Partial
            };
        }

        /// <summary>Aplica a troca a um evento: relação com o cliente e explicação sem nota em cada opção.</summary>
        public static void Apply(EventDef ev)
        {
            if (ev?.options == null) return;
            string id = Key(ev.id);
            ClientByEvent.TryGetValue(id, out var client);
            for (int i = 0; i < ev.options.Length; i++)
            {
                var opt = ev.options[i];
                if (client != null && i < client.Length) opt.clientDelta = client[i];
                string key = "eventos.trocas." + id.Replace('-', '_') + "." + i;
                if (GameText.Has(key)) opt.explanation = GameText.Get(key);
                if (GameText.Has(key + ".label")) opt.label = GameText.Get(key + ".label");
            }
        }

        /// <summary>O evento envolve o cliente quando alguma opção mexe na relação com ele.</summary>
        public static bool InvolvesClient(EventDef ev)
        {
            if (ev?.options == null) return false;
            foreach (var opt in ev.options)
                if (opt.clientDelta != 0) return true;
            return false;
        }

        static string Key(string id) =>
            id != null && id.StartsWith(ClientReviewPrefix, StringComparison.Ordinal) ? ClientReviewPrefix : id ?? "";
    }
}
