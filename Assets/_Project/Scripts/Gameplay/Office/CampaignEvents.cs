using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Eventos da campanha (ADR-0106, etapa 2): casos comuns em projetos de software e eventos bons, sorteados nas
    /// semanas do contrato pelo porte. Toda opção é uma troca: prazo, dinheiro, trabalho, risco de bug ou relação com
    /// o cliente. A primeira opção de cada evento é a que o robô do simulador escolhe.
    /// </summary>
    public static class CampaignEvents
    {
        public const string Approval = "camp-aprovacao", Priority = "camp-prioridade", Debt = "camp-divida", Api = "camp-api",
            Warranty = "camp-garantia", Legal = "camp-lgpd", Addendum = "camp-aditivo", Idea = "camp-ideia",
            TestingQueue = "camp-fila_qa", Demo = "camp-demo";

        /// <summary>Opção do catálogo: efeito, quanto, relação com o cliente e custo em % do valor médio de um cartão.</summary>
        readonly struct Option
        {
            public readonly EventEffect Effect;
            public readonly int Amount, Client, CostPercent;
            public readonly int Column;

            public Option(EventEffect effect, int amount = 0, int client = 0, int costPercent = 0, int column = 0)
            {
                Effect = effect;
                Amount = amount;
                Client = client;
                CostPercent = costPercent;
                Column = column;
            }
        }

        /// <summary>Os eventos que o porte libera, com os custos na escala do contrato.</summary>
        public static EventDef[] For(PhaseDefinition def, int tier, bool contextual = false)
        {
            if (def?.columns == null || def.columns.Length < 2) return Array.Empty<EventDef>();
            int perCard = def.cards == null || def.cards.Length == 0 ? 0 : def.contractValue / def.cards.Length;
            int stages = 0;
            foreach (var c in def.columns) if (c.kind == ColumnKind.Work) stages++;
            var list = new List<EventDef>
            {
                Make(Approval, 0, Concept.Impedimentos, Speakers.Client, EventTarget.CardInFirstWorkColumn, "review", perCard, def, contextual,
                    new Option(EventEffect.AddWorkToTarget, 1),
                    new Option(EventEffect.ExtendDeadline, 1, client: -1),
                    new Option(EventEffect.BugRisk, 25, client: 1)),
                Make(Priority, 0, Concept.Priorizacao, Speakers.Client, EventTarget.CardInBacklog, null, perCard, def, contextual,
                    new Option(EventEffect.PrioritizeTarget, client: 1),
                    new Option(EventEffect.None, client: -1),
                    new Option(EventEffect.ExtendDeadline, 1)),
                Make(Addendum, 0, Concept.LimiteWip, Speakers.Client, EventTarget.None, null, perCard, def, contextual,
                    new Option(EventEffect.InjectCard, client: 1, column: 0),
                    new Option(EventEffect.None),
                    new Option(EventEffect.ExtendDeadline, 1, client: -1)),
                Make(Debt, 1, Concept.DefinicaoDePronto, Speakers.Team, EventTarget.CardInFirstWorkColumn, "bug", perCard, def, contextual,
                    new Option(EventEffect.AddWorkToTarget, 1),
                    new Option(EventEffect.BugRisk, 20),
                    new Option(EventEffect.BugRisk, -10, costPercent: 30)),
                Make(Api, 1, Concept.DefinicaoDePronto, Speakers.Team, EventTarget.CardInLastWorkColumn, "bug", perCard, def, contextual,
                    new Option(EventEffect.AddWorkToTarget, 2),
                    new Option(EventEffect.AddWorkToTarget, 1, costPercent: 50),
                    new Option(EventEffect.BugRisk, 30)),
                Make(Warranty, 1, Concept.Priorizacao, Speakers.Client, EventTarget.None, "bug", perCard, def, contextual,
                    new Option(EventEffect.InjectCard, client: 1, column: 1),
                    new Option(EventEffect.InjectCard, column: 0),
                    new Option(EventEffect.None, client: -2)),
                Make(Idea, 1, Concept.Fluxo, Speakers.Team, EventTarget.None, null, perCard, def, contextual,
                    new Option(EventEffect.BugRisk, -25, costPercent: 25),
                    new Option(EventEffect.None),
                    new Option(EventEffect.BugRisk, -10, costPercent: 10)),
                Make(Legal, 2, Concept.Priorizacao, Speakers.Client, EventTarget.None, null, perCard, def, contextual,
                    new Option(EventEffect.InjectCard, client: 1, column: 1),
                    new Option(EventEffect.None, client: -1),
                    new Option(EventEffect.ExtendDeadline, 1, client: -1))
            };
            if (contextual)
            {
                list.Add(Make(TestingQueue, 1, Concept.LimiteWip, Speakers.Team, EventTarget.CardInLastWorkColumn, "delay", perCard, def, contextual,
                    new Option(EventEffect.ReduceWip, 1),
                    new Option(EventEffect.BugRisk, -15, costPercent: 35),
                    new Option(EventEffect.None)));
                list.Add(Make(Demo, 0, Concept.Priorizacao, Speakers.Client, EventTarget.CardInFirstWorkColumn, null, perCard, def, contextual,
                    new Option(EventEffect.None, client: 1),
                    new Option(EventEffect.AddWorkToTarget, 1, client: 2),
                    new Option(EventEffect.ExtendDeadline, 1, client: -1)));
            }
            var work = new int[Math.Max(1, stages)];
            for (int i = 0; i < work.Length; i++) work[i] = 1;
            foreach (var ev in list)
            {
                if (ev.id == Warranty) ev.injectCard = Card("GA-01", ev.id, CardKind.Defeito, work, 0, contextual);
                else if (ev.id == Legal) ev.injectCard = Card("LG-01", ev.id, CardKind.Urgente, work, 3, contextual);
                else if (ev.id == Addendum) ev.injectCard = Card("AD-01", ev.id, CardKind.Urgente, work, 0, contextual);
            }
            return list.FindAll(e => e.minTier <= Math.Max(0, tier)).ToArray();
        }

        static CardDef Card(string id, string eventId, CardKind kind, int[] work, int dueWeeks, bool contextual)
        {
            return new CardDef(id, Text(eventId, ".card", contextual), Text(eventId, ".card_detail", contextual),
                kind, (int[])work.Clone()) { dueDays = dueWeeks };
        }

        static EventDef Make(string id, int minTier, Concept concept, string speaker, EventTarget target, string reducedBy, int perCard,
            PhaseDefinition def, bool contextual, params Option[] options)
        {
            int optionCount = !contextual && (id == Priority || id == Addendum || id == Debt || id == Idea || id == Legal)
                ? 2 : options.Length;
            var ev = new EventDef
            {
                id = id, minTier = minTier, concept = concept, speaker = speaker, target = target, reducedBy = reducedBy,
                title = Text(id, ".title", contextual), description = Text(id, ".text", contextual),
                options = new EventOptionDef[optionCount]
            };
            for (int i = 0; i < optionCount; i++)
            {
                var o = options[i];
                string k = "." + i;
                ev.options[i] = new EventOptionDef
                {
                    label = Text(id, k + ".label", contextual), detail = Text(id, k + ".detail", contextual),
                    explanation = Text(id, k + ".result", contextual),
                    outcome = i == 0 ? OutcomeKind.Correct : OutcomeKind.Partial,
                    effect = o.Effect, effectAmount = o.Amount, clientDelta = o.Client,
                    budgetDelta = o.CostPercent == 0 ? 0 : -Round50(perCard * o.CostPercent / 100),
                    columnId = o.Effect == EventEffect.InjectCard ? def.columns[Math.Min(o.Column, def.columns.Length - 1)].id
                        : o.Effect == EventEffect.ReduceWip ? Array.Find(def.columns, c => c.kind == ColumnKind.Work)?.id : null
                };
            }
            return ev;
        }

        static string Text(string id, string suffix, bool contextual)
        {
            string name = id.Substring(5) + suffix;
            string revised = "eventos.contexto." + name;
            return contextual && GameText.Has(revised) ? GameText.Get(revised) : GameText.Get("eventos.campanha." + name);
        }

        static int Round50(int v) => Math.Max(50, (int)Math.Round(v / 50.0) * 50);
    }
}
