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
            new AchievementDef("primeira_partida", GameText.Get("resultado.achievements.primeiro_projeto"), GameText.Get("resultado.achievements.termine_uma_partida"),
                (m, h) => true),
            new AchievementDef("tudo_entregue", GameText.Get("resultado.achievements.entrega_completa"), GameText.Get("resultado.achievements.entregue_todos_os_cartoes_de"),
                (m, h) => m.AllDelivered),
            new AchievementDef("fluxo_limpo", GameText.Get("resultado.achievements.sem_tropeco"), GameText.Get("resultado.achievements.entregue_tudo_sem_nenhum_erro"),
                (m, h) => m.AllDelivered && m.errors == 0),
            new AchievementDef("tres_estrelas", GameText.Get("resultado.achievements.tres_estrelas"), GameText.Get("resultado.achievements.faca_3_estrelas_em_qualquer"),
                (m, h) => m.stars >= 3),
            new AchievementDef("sem_dica", GameText.Get("resultado.achievements.por_conta_propria"), GameText.Get("resultado.achievements.faca_3_estrelas_sem_usar"),
                (m, h) => m.stars >= 3 && m.hintsUsed == 0),
            new AchievementDef("todas_medalhas", GameText.Get("resultado.achievements.quadro_exemplar"), GameText.Get("resultado.achievements.ganhe_as_6_medalhas_numa"),
                (m, h) => m.medals >= MedalCount),
            new AchievementDef("dominio", GameText.Get("resultado.achievements.dominio_do_kanban"), GameText.Get("resultado.achievements.termine_uma_partida_com_os"),
                (m, h) => IsEveryConceptMastered(m)),
            new AchievementDef("dificil", GameText.Get("resultado.achievements.prazo_apertado"), GameText.Get("resultado.achievements.faca_3_estrelas_no_dificil"),
                (m, h) => m.stars >= 3 && m.difficulty == Difficulties.Code(Difficulty.Dificil)),
            new AchievementDef("pesadelo", "Sobrevivente", GameText.Get("resultado.achievements.entregue_tudo_no_pesadelo"),
                (m, h) => m.AllDelivered && m.difficulty == Difficulties.Code(Difficulty.Pesadelo)),
            new AchievementDef("recomecar_melhor", GameText.Get("resultado.achievements.recomecar_melhor"), GameText.Get("resultado.achievements.jogue_de_novo_na_mesma"),
                (m, h) => HasImprovedOnPrevious(m, h)),
            new AchievementDef("persistente", GameText.Get("resultado.achievements.persistencia"), GameText.Get("resultado.achievements.jogue_10_partidas"),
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
