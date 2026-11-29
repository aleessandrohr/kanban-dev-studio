using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Um critério da nota do cliente com o comentário dele (ADR-0106, etapa 4).</summary>
    public class ClientComment
    {
        public string Axis;
        public int Score;
        public string Text;
    }

    /// <summary>
    /// O fim do contrato como entrega ao cliente (ADR-0106, etapa 4): o que o cliente comenta em cada critério da nota e
    /// a retrospectiva da equipe. Tudo sai do acerto guardado, então o painel de Projetos mostra o mesmo que a tela de
    /// entrega, com compatibilidade para acertos antigos.
    /// </summary>
    public static class ContractDelivery
    {
        public const string Deadline = "deadline", Quality = "quality", Communication = "communication", Value = "value";

        /// <summary>Comentários do cliente, um por critério avaliado (a comunicação só quando houve evento com o cliente).</summary>
        public static List<ClientComment> Comments(ContractSettlement s)
        {
            var list = new List<ClientComment>();
            var r = s?.rating;
            if (r == null || r.stars <= 0) return list;
            list.Add(Comment(Deadline, r.deadline, s));
            list.Add(Comment(Quality, r.quality, s));
            if (r.HasCommunication) list.Add(Comment(Communication, r.communication, s));
            list.Add(Comment(Value, r.value, s));
            return list;
        }

        static ClientComment Comment(string axis, int score, ContractSettlement s)
        {
            string level = score >= 5 ? "5" : score == 4 ? "4" : score == 3 ? "3" : "low";
            string key = "entrega.comment." + axis + "." + level;
            string text = axis == Quality ? GameText.Format(key, s.bugs + s.clientReviews)
                : axis == Deadline && level == "3" ? GameText.Format(key, Math.Max(1, s.extensionWeeks))
                : GameText.Get(key);
            return new ClientComment { Axis = GameText.Get("entrega.axis." + axis), Score = score, Text = text };
        }

        /// <summary>Uma frase do cliente para a entrega toda, pelas estrelas.</summary>
        public static string Verdict(ContractSettlement s)
        {
            if (!string.IsNullOrEmpty(s?.clientVerdict)) return s.clientVerdict;
            int stars = s?.rating?.stars ?? 0;
            if (stars <= 0) return "";
            return GameText.Get("entrega.verdict." + Math.Min(5, Math.Max(1, stars)));
        }

        /// <summary>Métricas do quadro calculadas a partir do acerto salvo.</summary>
        public static List<KanbanMetric> KanbanMetrics(ContractSettlement s)
        {
            string empty = GameText.Get("entrega.kanban.unavailable");
            var wip = s.concepts?.Find(c => c.concept == (int)Concept.LimiteWip);
            bool wipRecorded = s.flowReviewRecorded || wip != null;
            int overLimit = wip?.wrong ?? 0;
            return new List<KanbanMetric>
            {
                new KanbanMetric("throughput", s.days > 0 ? Number((double)s.delivered / s.days) : empty,
                    GameText.Get("entrega.kanban.throughput_detail")),
                new KanbanMetric("cycle", s.cycleTimeTenths > 0 ? Weeks(Number(s.cycleTimeTenths / 10.0)) : empty,
                    GameText.Get("entrega.kanban.cycle_detail")),
                new KanbanMetric("wip", wipRecorded ? overLimit.ToString() : empty,
                    s.flowReviewRecorded && s.bottleneckWeeks >= 2
                        ? GameText.Format("entrega.kanban.queue_detail", s.bottleneck, s.bottleneckWeeks)
                        : GameText.Get("entrega.kanban.wip_detail"), overLimit > 0),
                new KanbanMetric("dependencies", s.flowReviewRecorded ? Weeks(s.dependencyBlockedWeeks) : empty,
                    GameText.Get("entrega.kanban.dependencies_detail"), s.dependencyBlockedWeeks > 0)
            };
        }

        static string Number(double value) => value.ToString("0.#", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
        static string Weeks(object count) => GameText.Format("entrega.kanban.weeks", count);
    }

    public readonly struct KanbanMetric
    {
        public readonly string Label, Value, Detail;
        public readonly bool Attention;

        public KanbanMetric(string key, string value, string detail, bool attention = false)
        {
            Label = GameText.Get("entrega.kanban." + key);
            Value = value;
            Detail = detail;
            Attention = attention;
        }
    }
}
