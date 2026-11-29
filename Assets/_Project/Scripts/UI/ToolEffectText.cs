using System.Collections.Generic;
using KanbanFactory.Gameplay;

namespace KanbanFactory.UI
{
    /// <summary>Rótulos do catálogo e do perfil derivados dos efeitos ativos da campanha.</summary>
    static class ToolEffectText
    {
        public static readonly ToolEffects Neutral = new ToolEffects();

        public static string Signed(int value) => value.ToString("+0;-0;0");

        public static string ProfileSummary(TeamDef team, Skill skill, bool usingAi, bool hasGain, bool hasProjectEffects)
        {
            var sources = new List<string>();
            bool testing = skill == Skill.Testing;
            if (hasGain)
            {
                foreach (var upgrade in team.activeUpgrades)
                {
                    int percent = testing ? upgrade.Effects.testPercent : upgrade.Effects.devPercent;
                    if (percent != 100)
                        sources.Add(GameText.Format("escritorio.tool_effect.named", upgrade.Name, Signed(percent - 100) + "%"));
                }
                int aiPercent = testing ? team.aiTestPercent : team.aiDevPercent;
                if (usingAi && team.selectedAiPlan != AiPlan.None && aiPercent != 100)
                    sources.Add(GameText.Format("escritorio.tool_effect.named", Tools.Ai(team.selectedAiPlan).Name, Signed(aiPercent - 100) + "%"));
                if (sources.Count == 0) sources.Add(GameText.Get("pessoas.production.tools_detail"));
            }
            if (hasProjectEffects) sources.Add(GameText.Get("pessoas.production.tools_project_detail"));
            return string.Join(" · ", sources);
        }

        public static bool AppliesInBoard(ToolEffects e, Developer dev, GameState state)
        {
            return e.staminaCostPercent != 100 || e.restGainBonus != 0 || e.contextSwitchBonus != 0 ||
                e.xpPercent != 100 || e.autoVacation ||
                (e.bugPercent != 100 || e.smallBugs) && (state.Def.risk?.bugChance ?? 0) > 0 ||
                e.delayPercent != 100 && (state.Def.risk?.delayChance ?? 0) > 0 ||
                e.clientReviewPercent != 100 && state.Def.clientReviewChance > 0 ||
                (e.codeReview || e.aiRiskPercent != 100) && dev.UsingAi ||
                (dev.Def.skill == Skill.Testing ? e.autoQa : e.autoDev ||
                    e.autoReview && state.Board.HasReview);
        }

        public static string AiRisk(double unreviewed, double reviewed) =>
            GameText.Format("tools.ai.effect", Number(unreviewed), Number(reviewed));

        static string Number(double value) => value.ToString("0.0#", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));

        public static string Compare(ToolEffects before, ToolEffects after)
        {
            var lines = new List<string>();
            Add(GameText.Get("escritorio.tool_effect.dev"), before.devPercent - 100, after.devPercent - 100, "%");
            Add(GameText.Get("escritorio.tool_effect.qa"), before.testPercent - 100, after.testPercent - 100, "%");
            Add(GameText.Get("escritorio.tool_effect.bug"), before.bugPercent - 100, after.bugPercent - 100, "%");
            Add(GameText.Get("escritorio.tool_effect.adjustments"), before.clientReviewPercent - 100, after.clientReviewPercent - 100, "%");
            Add(GameText.Get("escritorio.tool_effect.delay"), before.delayPercent - 100, after.delayPercent - 100, "%");
            Add(GameText.Get("escritorio.tool_effect.energy"), before.staminaCostPercent - 100, after.staminaCostPercent - 100, "%");
            Add(GameText.Get("escritorio.tool_effect.rest"), before.restGainBonus, after.restGainBonus,
                " " + GameText.Get("escritorio.tool_effect.points_unit"));
            Add(GameText.Get("escritorio.tool_effect.switch"), before.contextSwitchBonus, after.contextSwitchBonus,
                " " + GameText.Get("escritorio.tool_effect.percentage_points_unit"));
            Add(GameText.Get("escritorio.tool_effect.xp"), before.xpPercent - 100, after.xpPercent - 100, "%");
            Add(GameText.Get("escritorio.tool_effect.ai_risk"), before.aiRiskPercent - 100, after.aiRiskPercent - 100, "%");
            if (after.codeReview && !before.codeReview) lines.Add(GameText.Get("escritorio.tool_effect.code_review"));
            if (after.smallBugs && !before.smallBugs) lines.Add(GameText.Get("escritorio.tool_effect.diagnosed"));
            if (after.autoDev && !before.autoDev) lines.Add(GameText.Get("escritorio.tool_effect.auto_dev"));
            if (after.autoQa && !before.autoQa) lines.Add(GameText.Get("escritorio.tool_effect.auto_qa"));
            if (after.autoReview && !before.autoReview) lines.Add(GameText.Get("escritorio.tool_effect.auto_review"));
            if (after.autoVacation && !before.autoVacation) lines.Add(GameText.Get("escritorio.tool_effect.vacation"));
            return string.Join(" · ", lines);

            void Add(string label, int from, int to, string unit)
            {
                if (from == to) return;
                string value = Signed(to) + unit;
                if (from != 0) value = Signed(from) + unit + " → " + value;
                lines.Add(GameText.Format("escritorio.tool_effect.named", label, value));
            }
        }
    }
}
