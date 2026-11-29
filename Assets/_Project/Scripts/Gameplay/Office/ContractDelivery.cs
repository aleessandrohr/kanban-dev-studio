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
    /// entrega, sem campo novo no save.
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
            int stars = s?.rating?.stars ?? 0;
            if (stars <= 0) return "";
            return GameText.Get("entrega.verdict." + Math.Min(5, Math.Max(1, stars)));
        }

        /// <summary>
        /// A retrospectiva da equipe: o que funcionou, o que melhorar e os erros de jogada no quadro (que não entram na
        /// nota do cliente), com a lição de Kanban do conceito em que mais se errou.
        /// </summary>
        public static Retrospective Retro(ContractSettlement s)
        {
            var retro = new Retrospective();
            if (s == null) return retro;

            if (s.completed && !s.deliveredLate) retro.Went.Add(GameText.Get("entrega.retro.on_time"));
            if (s.completed && s.bugs + s.clientReviews == 0) retro.Went.Add(GameText.Get("entrega.retro.clean"));
            if (string.IsNullOrEmpty(s.bottleneck) && s.delivered > 0) retro.Went.Add(GameText.Get("entrega.retro.flow"));
            int prevented = s.bugsPrevented + s.reviewsPrevented + s.delaysPrevented;
            if (prevented > 0) retro.Went.Add(GameText.Plural("entrega.retro.tools", prevented));
            if (s.scopeAdded > 0) retro.Went.Add(GameText.Get("entrega.retro.addendum"));

            foreach (var lesson in ProjectStory.Lessons(s))
                if (lesson != GameText.Get("projects.lesson.clean")) retro.Improve.Add(lesson);

            retro.BoardErrors = s.errors;
            ProjectConcept worst = null;
            foreach (var c in s.concepts ?? new List<ProjectConcept>())
                if (c.wrong > 0 && (worst == null || c.wrong > worst.wrong)) worst = c;
            if (worst != null)
            {
                retro.Concept = Concepts.Name((Concept)worst.concept);
                retro.Lesson = Concepts.Lesson((Concept)worst.concept);
            }
            if (retro.Went.Count == 0) retro.Went.Add(GameText.Get("entrega.retro.learned"));
            return retro;
        }
    }

    /// <summary>A retrospectiva do contrato: listas curtas e os erros de jogada no quadro.</summary>
    public class Retrospective
    {
        public readonly List<string> Went = new List<string>();
        public readonly List<string> Improve = new List<string>();
        public int BoardErrors;
        /// <summary>Conceito com mais erros de jogada e a lição dele (null sem erro).</summary>
        public string Concept, Lesson;
    }
}
