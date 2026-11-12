using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Uma conquista: objetivo que dura entre partidas, com o critério sempre visível.</summary>
    public class AchievementDef
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string Criterion;
        readonly Func<MatchSummary, History, bool> check;

        public AchievementDef(string id, string name, string criterion, Func<MatchSummary, History, bool> check)
        {
            Id = id;
            Name = name;
            Criterion = criterion;
            this.check = check;
        }

        /// <summary>A partida recém-registrada (já incluída no histórico) cumpre o critério?</summary>
        public bool IsMetBy(MatchSummary latest, History history) => check(latest, history);
    }

    /// <summary>Conquistas do modo clássico (ADR-0041). As da campanha entram na Fase 8.</summary>
    public static class Achievements
    {
        const int MedalCount = 6;
        const int PersistentMatches = 10;

        public static readonly AchievementDef[] All =
        {
            new AchievementDef("primeira_partida", "Primeiro projeto", "Termine uma partida.",
                (m, h) => true),
            new AchievementDef("tudo_entregue", "Entrega completa", "Entregue todos os cartões de um projeto.",
                (m, h) => m.AllDelivered),
            new AchievementDef("fluxo_limpo", "Sem tropeço", "Entregue tudo sem nenhum erro de movimento.",
                (m, h) => m.AllDelivered && m.errors == 0),
            new AchievementDef("tres_estrelas", "Três estrelas", "Faça 3 estrelas em qualquer dificuldade.",
                (m, h) => m.stars >= 3),
            new AchievementDef("sem_dica", "Por conta própria", "Faça 3 estrelas sem usar dica.",
                (m, h) => m.stars >= 3 && m.hintsUsed == 0),
            new AchievementDef("todas_medalhas", "Quadro exemplar", "Ganhe as 6 medalhas numa partida.",
                (m, h) => m.medals >= MedalCount),
            new AchievementDef("dominio", "Domínio do Kanban", "Termine uma partida com os 5 conceitos dominados.",
                (m, h) => IsEveryConceptMastered(m)),
            new AchievementDef("dificil", "Prazo apertado", "Faça 3 estrelas no Difícil.",
                (m, h) => m.stars >= 3 && m.difficulty == Difficulties.Code(Difficulty.Dificil)),
            new AchievementDef("pesadelo", "Sobrevivente", "Entregue tudo no Pesadelo.",
                (m, h) => m.AllDelivered && m.difficulty == Difficulties.Code(Difficulty.Pesadelo)),
            new AchievementDef("recomecar_melhor", "Recomeçar melhor", "Jogue de novo na mesma dificuldade e faça mais pontos que da última vez.",
                (m, h) => HasImprovedOnPrevious(m, h)),
            new AchievementDef("persistente", "Persistência", "Jogue 10 partidas.",
                (m, h) => h.Matches.Count >= PersistentMatches)
        };

        public static AchievementDef Find(string id)
        {
            foreach (var a in All)
                if (a.Id == id) return a;
            return null;
        }

        static bool IsEveryConceptMastered(MatchSummary m)
        {
            if (m.concepts.Count < Concepts.All.Length) return false;

            foreach (var c in m.concepts)
                if (!c.IsMastered) return false;
            return true;
        }

        static bool HasImprovedOnPrevious(MatchSummary m, History h)
        {
            var previous = h.PreviousOf(m);
            return previous != null && m.score > previous.score;
        }
    }
}
