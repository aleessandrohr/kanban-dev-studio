using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Medalhas da tela final. Cada uma premia uma prática de quadro bem organizado.</summary>
    public enum Medal
    {
        FluxoLimpo,
        CicloNaMeta,
        DecisoesCertas,
        RitmoDeOuro,
        QuadroOrganizado,
        EntregaAntecipada
    }

    public class MedalResult
    {
        public Medal Medal;
        public bool Earned;
        public int Bonus;

        public string Name => Rewards.Name(Medal);
        public string Requirement;
    }

    /// <summary>
    /// Regras das recompensas por organização: ritmo (acertos seguidos), dia organizado e medalhas.
    /// Os valores ficam em <see cref="ScoringDef"/>; os critérios, aqui.
    /// </summary>
    public static class Rewards
    {
        public static readonly Medal[] All =
        {
            Medal.FluxoLimpo, Medal.CicloNaMeta, Medal.DecisoesCertas,
            Medal.RitmoDeOuro, Medal.QuadroOrganizado, Medal.EntregaAntecipada
        };

        public static string Name(Medal m)
        {
            switch (m)
            {
                case Medal.FluxoLimpo: return GameText.Get("resultado.rewards.fluxo_limpo");
                case Medal.CicloNaMeta: return GameText.Get("resultado.rewards.ciclo_na_meta");
                case Medal.DecisoesCertas: return GameText.Get("resultado.rewards.decisoes_certas");
                case Medal.RitmoDeOuro: return GameText.Get("resultado.rewards.ritmo_de_ouro");
                case Medal.QuadroOrganizado: return GameText.Get("resultado.rewards.quadro_organizado");
                case Medal.EntregaAntecipada: return GameText.Get("resultado.rewards.entrega_antecipada");
                default: return m.ToString();
            }
        }

        public static string Code(Medal m)
        {
            switch (m)
            {
                case Medal.FluxoLimpo: return "fluxo_limpo";
                case Medal.CicloNaMeta: return "ciclo_na_meta";
                case Medal.DecisoesCertas: return "decisoes_certas";
                case Medal.RitmoDeOuro: return "ritmo_de_ouro";
                case Medal.QuadroOrganizado: return "quadro_organizado";
                case Medal.EntregaAntecipada: return "entrega_antecipada";
                default: return m.ToString().ToLowerInvariant();
            }
        }

        public static string Requirement(ScoringDef s, Medal m, bool weekly = false)
        {
            switch (m)
            {
                case Medal.FluxoLimpo: return GameText.Get("resultado.rewards.nenhum_erro_de_movimento");
                case Medal.CicloNaMeta: return GameText.Get("resultado.rewards.todas_as_entregas_na_meta");
                case Medal.DecisoesCertas: return GameText.Get("resultado.rewards.eventos_resolvidos_com_acerto");
                case Medal.RitmoDeOuro: return RitmoDeOuroStreak + (" " + GameText.Get("resultado.rewards.acertos_seguidos"));
                case Medal.QuadroOrganizado: return GameText.Get(weekly ? "resultado.weeks_organized" : "resultado.rewards.n4_de_cada_5_dias");
                case Medal.EntregaAntecipada:
                    return weekly ? GameText.Get("resultado.week_early_delivery")
                        : GameText.Get("resultado.rewards.tudo_entregue_ate_o_dia") + " " + s.earlyDeliveryDay + ".";
                default: return "";
            }
        }

        public const int RitmoDeOuroStreak = 12;

        /// <summary>Nível do ritmo: 0 até <c>streakStep - 1</c> acertos seguidos, depois sobe a cada <c>streakStep</c>.</summary>
        public static int StreakTier(ScoringDef s, int streak)
        {
            if (s.streakStep <= 0 || streak < s.streakStep) return 0;
            return Math.Min(s.streakMaxTier, streak / s.streakStep);
        }

        public static int StreakBonus(ScoringDef s, int streak) => StreakTier(s, streak) * s.streakBonus;

        public static int Bonus(ScoringDef s, Medal m)
        {
            switch (m)
            {
                case Medal.FluxoLimpo: return s.medalFluxoLimpo;
                case Medal.CicloNaMeta: return s.medalCicloNaMeta;
                case Medal.DecisoesCertas: return s.medalDecisoesCertas;
                case Medal.RitmoDeOuro: return s.medalRitmoDeOuro;
                case Medal.QuadroOrganizado: return s.medalQuadroOrganizado;
                case Medal.EntregaAntecipada: return s.medalEntregaAntecipada;
                default: return 0;
            }
        }

        /// <summary>Avalia as medalhas. Só quem entrega tudo ganha medalha; as outras aparecem bloqueadas.</summary>
        public static List<MedalResult> Evaluate(GameState s)
        {
            var list = new List<MedalResult>();
            bool allDelivered = s.EndReason == EndReason.AllDelivered;
            foreach (var m in All)
            {
                if (s.Def.projectResults && m == Medal.CicloNaMeta) continue;
                bool earned = allDelivered && Check(s, m);
                list.Add(new MedalResult { Medal = m, Earned = earned, Bonus = Bonus(s.Def.scoring, m), Requirement = Requirement(s.Def.scoring, m, s.IsWeekly) });
            }
            return list;
        }

        static bool Check(GameState s, Medal m)
        {
            switch (m)
            {
                case Medal.FluxoLimpo:
                    return s.Log.Errors == 0;
                case Medal.CicloNaMeta:
                    foreach (var c in s.Board.AllCards)
                        if (!c.IsDelivered || c.CycleTime > s.Def.targetCycleTime) return false;
                    return true;
                case Medal.DecisoesCertas:
                    int events = 0;
                    foreach (var e in s.Log.Entries)
                    {
                        if (e.Kind != LogKind.Event) continue;
                        events++;
                        if (e.Outcome != OutcomeKind.Correct) return false;
                    }
                    return events > 0;
                case Medal.RitmoDeOuro:
                    return s.BestStreak >= RitmoDeOuroStreak;
                case Medal.QuadroOrganizado:
                    return s.DaysPlayed > 0 && s.OrganizedDays * 5 >= s.DaysPlayed * 4;
                case Medal.EntregaAntecipada:
                    return s.IsWeekly ? s.DaysPlayed < s.Def.totalDays : s.Day <= s.Def.scoring.earlyDeliveryDay;
                default:
                    return false;
            }
        }
    }
}
