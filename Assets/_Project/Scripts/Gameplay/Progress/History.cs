using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Dados salvos do histórico: partidas e conquistas desbloqueadas (ADR-0040 e ADR-0041).</summary>
    [Serializable]
    public class HistoryData
    {
        public const string CurrentVersion = "kanban-factory/history-v1";

        public string version = CurrentVersion;
        public List<MatchSummary> matches = new List<MatchSummary>();
        public List<string> achievements = new List<string>();
    }

    /// <summary>
    /// Histórico de partidas e conquistas. Guarda as partidas mais recentes e desbloqueia cada conquista
    /// uma vez só. Não sabe onde os dados ficam: quem salva é o <c>ProgressStore</c> do Core.
    /// </summary>
    public class History
    {
        public const int MaxMatches = 50;

        readonly HistoryData data;

        public History() : this(new HistoryData()) { }

        public History(HistoryData data)
        {
            this.data = data ?? new HistoryData();
        }

        public HistoryData Data => data;
        public IReadOnlyList<MatchSummary> Matches => data.matches;
        public bool IsUnlocked(string achievementId) => data.achievements.Contains(achievementId);
        public int UnlockedCount => data.achievements.Count;

        /// <summary>Registra a partida e devolve as conquistas desbloqueadas agora.</summary>
        public List<AchievementDef> Record(MatchSummary match, bool awardAchievements = true)
        {
            if (match == null) throw new ArgumentNullException(nameof(match));

            data.matches.Add(match);
            if (data.matches.Count > MaxMatches) data.matches.RemoveRange(0, data.matches.Count - MaxMatches);

            var unlocked = new List<AchievementDef>();
            if (!awardAchievements) return unlocked;
            foreach (var a in Achievements.All)
            {
                if (IsUnlocked(a.Id) || !a.IsMetBy(match, this)) continue;

                data.achievements.Add(a.Id);
                unlocked.Add(a);
            }
            return unlocked;
        }

        /// <summary>Partida anterior a <paramref name="match"/> no mesmo modo e dificuldade (null se não houver).</summary>
        public MatchSummary PreviousOf(MatchSummary match)
        {
            int index = data.matches.LastIndexOf(match);
            for (int i = index - 1; i >= 0; i--)
            {
                var m = data.matches[i];
                if (m.mode == match.mode && m.difficulty == match.difficulty) return m;
            }
            return null;
        }

        /// <summary>Soma de acertos, parciais e erros de cada conceito nas últimas <paramref name="count"/> partidas.</summary>
        public List<ConceptScore> GetConceptTotals(int count)
        {
            var totals = new List<ConceptScore>();
            foreach (var c in Concepts.All) totals.Add(new ConceptScore { concept = Concepts.Code(c) });

            int start = Math.Max(0, data.matches.Count - count);
            for (int i = start; i < data.matches.Count; i++)
            {
                foreach (var score in data.matches[i].concepts)
                {
                    var t = totals.Find(x => x.concept == score.concept);
                    if (t == null) continue;

                    t.correct += score.correct;
                    t.partial += score.partial;
                    t.wrong += score.wrong;
                }
            }
            return totals;
        }
    }
}
