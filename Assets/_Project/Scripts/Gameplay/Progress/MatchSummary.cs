using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Acertos, parciais e erros de um conceito numa partida.</summary>
    [Serializable]
    public class ConceptScore
    {
        public string concept;
        public int correct;
        public int partial;
        public int wrong;

        public int Total => correct + partial + wrong;
        public bool IsMastered => Total > 0 && partial == 0 && wrong == 0;
    }

    /// <summary>
    /// Resumo de uma partida terminada, guardado no histórico (ADR-0041). Campos públicos simples para
    /// serializar com o JsonUtility da Unity e ler nos testes sem ela.
    /// </summary>
    [Serializable]
    public class MatchSummary
    {
        public string date;
        public string mode;
        public string phaseId;
        public string difficulty;
        public string endReason;
        public int stars;
        public int score;
        public int delivered;
        public int totalCards;
        public int errors;
        public int hintsUsed;
        public int medals;
        public double averageCycleTime;
        public List<ConceptScore> concepts = new List<ConceptScore>();

        public bool AllDelivered => endReason == EndReason.AllDelivered.ToString();

        public static MatchSummary From(GameResult r, string mode, string date)
        {
            var s = new MatchSummary
            {
                date = date,
                mode = mode,
                phaseId = r.PhaseId,
                difficulty = Difficulties.Code(r.Difficulty),
                endReason = r.Reason.ToString(),
                stars = ThreeStarScale(r),
                score = r.Score,
                delivered = r.Delivered,
                totalCards = r.TotalCards,
                errors = r.Errors,
                hintsUsed = r.HintsUsed,
                medals = r.MedalsEarned,
                averageCycleTime = r.AverageCycleTime
            };

            foreach (var c in r.Concepts)
                s.concepts.Add(new ConceptScore { concept = Concepts.Code(c.Concept), correct = c.Tally.Correct, partial = c.Tally.Partial, wrong = c.Tally.Wrong });

            return s;
        }

        /// <summary>
        /// O histórico e as conquistas contam de 0 a 3. A nota do cliente da campanha (ADR-0106) vai de 1 a 5: só a nota
        /// máxima vale 3 estrelas aqui.
        /// </summary>
        public static int ThreeStarScale(GameResult r) =>
            r.Rating == null ? r.Stars : r.Stars >= 5 ? 3 : r.Stars == 4 ? 2 : r.Stars >= 2 ? 1 : 0;
    }
}
