using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Uma decisão de evento no projeto (beta.71): a semana, o que aconteceu → a escolha e se foi boa.</summary>
    [Serializable]
    public class ProjectEvent
    {
        public int week;
        public string text;
        /// <summary><see cref="OutcomeKind"/> da escolha, ou -1 quando o evento não tinha certo e errado.</summary>
        public int outcome = -1;
    }

    /// <summary>Uma medalha avaliada no fim do projeto (beta.76): ganha ou perdida, com o critério para o histórico explicar.</summary>
    [Serializable]
    public class ProjectMedal
    {
        public string name;
        public string requirement;
        public bool earned;
    }

    /// <summary>Aproveitamento de um conceito de Kanban no projeto (beta.76): acertos, parciais e erros.</summary>
    [Serializable]
    public class ProjectConcept
    {
        public int concept;
        public int correct;
        public int partial;
        public int wrong;
    }

    /// <summary>Quem trabalhou no projeto e o que ganhou (beta.71).</summary>
    [Serializable]
    public class ProjectPerson
    {
        public string name;
        public Skill skill;
        public Seniority seniority;
        public int stages;
        public int xp;
    }

    /// <summary>
    /// A história de um projeto fechado (beta.71), para o painel de Projetos: o plano contra o real, pontuação, bugs,
    /// revisões do cliente, decisões, o gargalo do fluxo, quem trabalhou e o que fica de lição.
    /// </summary>
    public static class ProjectStory
    {
        /// <summary>Copia do resultado do quadro e da equipe o que o acerto do contrato não guardava.</summary>
        public static void Fill(ContractSettlement s, GameResult r, ProjectOffer offer, IList<DeveloperDef> team)
        {
            s.fit = (int)offer.fit;
            s.plannedWeeks = offer.plannedWeeks;
            s.stars = r.Stars;
            s.rating = r.Rating;
            s.score = r.Score;
            s.bugs = r.NewBugs;
            s.delays = r.Delays;
            s.setbacks = r.Setbacks;
            s.clientReviews = r.ClientReviews;
            s.errors = r.Errors;
            s.organizedWeeks = r.OrganizedDays;
            s.bugsPrevented = r.Tools?.BugsPrevented ?? 0;
            s.reviewsPrevented = r.Tools?.ReviewsPrevented ?? 0;
            s.delaysPrevented = r.Tools?.DelaysPrevented ?? 0;
            s.events = new List<ProjectEvent>(r.Events);
            s.medals = new List<ProjectMedal>();
            foreach (var m in r.Medals) s.medals.Add(new ProjectMedal { name = m.Name, requirement = m.Requirement, earned = m.Earned });
            s.concepts = new List<ProjectConcept>();
            foreach (var c in r.Concepts)
                if (c.Tally.Total > 0)
                    s.concepts.Add(new ProjectConcept { concept = (int)c.Concept, correct = c.Tally.Correct, partial = c.Tally.Partial, wrong = c.Tally.Wrong });
            // Cartões no Pronto (última coluna) no fim de cada semana: a progressão do contrato.
            s.doneByWeek = new List<int>();
            foreach (var week in r.Flow) s.doneByWeek.Add(week.Length == 0 ? 0 : week[week.Length - 1]);
            var bottleneck = Bottleneck(r);
            s.bottleneck = bottleneck.column;
            s.bottleneckTenths = bottleneck.tenths;
            s.people = new List<ProjectPerson>();
            foreach (var m in team)
            {
                r.StagesByDeveloper.TryGetValue(m.id, out int stages);
                r.XpByDeveloper.TryGetValue(m.id, out int xp);
                s.people.Add(new ProjectPerson { name = m.name, skill = m.skill, seniority = m.seniority, stages = stages, xp = xp });
            }
        }

        /// <summary>
        /// Onde o fluxo acumulou: entre a primeira coluna depois do Backlog e a última antes do Pronto, a que teve mais
        /// cartões em média no fim das semanas (diagrama de fluxo cumulativo). Média abaixo de 1 cartão não conta.
        /// </summary>
        public static (string column, int tenths) Bottleneck(GameResult r)
        {
            if (r.Flow.Count == 0 || r.FlowColumns.Count < 3) return (null, 0);
            int best = -1;
            double bestAverage = 0;
            for (int c = 1; c < r.FlowColumns.Count - 1; c++)
            {
                double sum = 0;
                foreach (var week in r.Flow) if (c < week.Length) sum += week[c];
                double average = sum / r.Flow.Count;
                if (average > bestAverage) { bestAverage = average; best = c; }
            }
            if (best < 0 || bestAverage < 1) return (null, 0);
            // Cartões parados numa fila (A Fazer) esperam a etapa seguinte: ela é o gargalo, não a fila.
            int stage = best < r.FlowQueues.Count && r.FlowQueues[best] && best + 1 < r.FlowColumns.Count - 1 ? best + 1 : best;
            return (r.FlowColumns[stage], (int)Math.Round(bestAverage * 10));
        }

        /// <summary>O que o projeto ensina, em até duas frases, da mais importante para a menos.</summary>
        public static List<string> Lessons(ContractSettlement s)
        {
            var list = new List<string>();
            if (!s.completed) list.Add(GameText.Get("projects.lesson.fine"));
            else if (s.deliveredLate) list.Add(GameText.Get("projects.lesson.late"));
            if (!string.IsNullOrEmpty(s.bottleneck)) list.Add(GameText.Format("projects.lesson.bottleneck", s.bottleneck));
            if (s.bugs >= 2) list.Add(GameText.Format("projects.lesson.bugs", s.bugs));
            if (s.clientReviews >= 2) list.Add(GameText.Get("projects.lesson.reviews"));
            if (list.Count == 0) list.Add(GameText.Get("projects.lesson.clean"));
            if (list.Count > 2) list.RemoveRange(2, list.Count - 2);
            return list;
        }
    }
}
