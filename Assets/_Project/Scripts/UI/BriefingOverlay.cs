using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Início da fase: objetivo curto e as regras do quadro, geradas a partir da configuração.</summary>
    public class BriefingOverlay : Overlay
    {
        Text title, intro, meta, caption, tip;
        RectTransform rules;
        Text startLabel;
        Action onStart;

        public static BriefingOverlay Create(Transform parent, Action onStart)
        {
            var go = new GameObject("Briefing", typeof(RectTransform));
            var o = go.AddComponent<BriefingOverlay>();
            o.onStart = onStart;
            o.Build(parent);
            return o;
        }

        void Build(Transform parent)
        {
            BuildFrame(parent, new Vector2(1040, 760));
            caption = Caption(GameText.Get("quadro.briefing_overlay.briefing_ordem_de_producao"), 44);
            title = Ui.Label("Title", Panel, "", Theme.Display, 76, Theme.Text);
            title.rectTransform.HBand(true, 70, 84, 56, 56);
            intro = Ui.Label("Intro", Panel, "", Theme.Body, 22, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            intro.resizeTextForBestFit = true;
            intro.resizeTextMinSize = 17;
            intro.resizeTextMaxSize = 22;
            intro.verticalOverflow = VerticalWrapMode.Truncate;
            intro.rectTransform.HBand(true, 166, 64, 56, 56);
            rules = Ui.Rect("Rules", Panel);
            rules.HBand(true, 246, 330, 56, 56);
            meta = Ui.Label("Meta", Panel, "", Theme.Mono, 15, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            meta.rectTransform.HBand(false, 132, 44, 56, 56);
            var start = Ui.Button("Start", Panel, GameText.Get("quadro.briefing_overlay.comecar_o_dia_1"), Ui.ButtonStyle.Primary, () => onStart?.Invoke(), 32);
            startLabel = start.Label;
            start.Rect.Place(new Vector2(0, 0), new Vector2(56, 48), new Vector2(340, 68));
            tip = Ui.Label("Tip", Panel, GameText.Get("quadro.briefing_overlay.se_travar_o_botao_dica"),
                Theme.Body, 17, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true);
            tip.rectTransform.HBand(false, 48, 68, 420, 56);
        }

        /// <summary>Botão VER MAPA no canto do briefing, nos projetos com mapa de dependências (ADR-0076).</summary>
        public void EnableMap(Action onMap)
        {
            if (Panel.Find("Map") != null) return;

            var map = Ui.Button("Map", Panel, GameText.Get("quadro.briefing_overlay.ver_mapa"), Ui.ButtonStyle.Secondary, onMap, 22);
            map.Rect.Place(new Vector2(1, 1), new Vector2(-56, -36), new Vector2(200, 52));
        }

        public void Bind(PhaseDefinition def, GameState state = null)
        {
            rules.gameObject.SetActive(true);
            tip.text = GameText.Get("quadro.briefing_overlay.se_travar_o_botao_dica");
            caption.text = state != null && def.sequentialDelivery
                ? GameText.Format("quadro.phase.briefing_heading", state.ContractPhaseIndex, def.projectName)
                : GameText.Get("quadro.briefing_overlay.briefing_ordem_de_producao");
            startLabel.text = def.sequentialDelivery && state != null
                ? GameText.Format("quadro.phase.start_week", state.Day)
                : GameText.Get(def.weekly ? "quadro.week.start" : "quadro.briefing_overlay.comecar_o_dia_1");
            title.text = (state?.ContractPhaseName ?? def.projectName).ToUpperInvariant();
            title.resizeTextForBestFit = true;
            title.resizeTextMinSize = 38;
            title.resizeTextMaxSize = 76;
            var lines = (def.briefing ?? "").Split('\n');
            intro.text = lines.Length > 0 ? lines[0] : "";
            if (state != null && def.sequentialDelivery && !def.projectResults)
                intro.text = GameText.Format("quadro.phase.briefing_intro", state.ContractPhaseName, intro.text);

            foreach (Transform c in rules) Destroy(c.gameObject);
            var items = new List<(string tag, string text)>
            {
                (GameText.Get("quadro.briefing_overlay.fluxo"), GameText.Get(def.weeklyFlow ? "quadro.flow.briefing" : "quadro.briefing_overlay.arraste_cada_cartao_uma_coluna")),
                (GameText.Get("quadro.briefing_overlay.wip"), WipText(def)),
                (GameText.Get("quadro.briefing_overlay.pronto"), GameText.Get(def.weeklyPlanning ? "quadro.week.briefing_forecast" : def.progressiveContracts ? "quadro.week.briefing_ready" : "quadro.briefing_overlay.so_avanca_o_cartao_que")),
                (GameText.Get(def.weekly ? "quadro.week.label" : "quadro.briefing_overlay.dia"), def.weekly
                    ? GameText.Format("quadro.week.briefing", Theme.Money(new TeamState(def.team).DailyCost()))
                    : def.HasTeam
                    ? (def.team.automaticStaffing
                        ? GameText.Get("quadro.briefing_overlay.ao_encerrar_o_dia_a") + Theme.Money(new TeamState(def.team).DailyCost()) + GameText.Get("quadro.briefing_overlay.e_cansa_quem_trabalhou_clique")
                        : GameText.Get(def.restInOffice ? "quadro.briefing_overlay.staffing_office" : "quadro.briefing_overlay.clique_no_avatar_do_cartao") + Theme.Money(new TeamState(def.team).DailyCost()) + GameText.Get("quadro.briefing_overlay.e_cansa_quem_trabalhou"))
                    : (GameText.Get("quadro.briefing_overlay.encerrar_o_dia_faz_a") + " ") + Theme.Money(def.dailyCost) + "."),
                (GameText.Get("quadro.briefing_overlay.evento"), def.difficulty == Difficulty.Pesadelo
                    ? GameText.Get("quadro.briefing_overlay.contratempos_aparecem_sem_aviso_e")
                    : GameText.Get("quadro.briefing_overlay.quando_surge_um_imprevisto_voce")),
                (GameText.Get("quadro.briefing_overlay.risco"), Theme.RiskText(def.risk, def.weekly)),
                (GameText.Get("quadro.briefing_overlay.bonus"), GameText.Get(def.weekly ? "quadro.week.briefing_bonus" : "quadro.briefing_overlay.jogadas_certas_em_sequencia_aumentam"))
            };
            if (def.progressiveContracts)
            {
                int count = state == null ? def.cards.Length
                    : def.sequentialDelivery ? state.ContractProgress().PhaseTotal : state.ContractCardCount;
                items = new List<(string, string)>
                {
                    (GameText.Get("quadro.project.scope"), GameText.Format("quadro.project.acceptance", count)),
                    (GameText.Get("quadro.briefing_overlay.fluxo"), GameText.Get("quadro.project.workflow")),
                    (GameText.Get("quadro.briefing_overlay.pronto"), GameText.Get("quadro.project.dependencies")),
                    (GameText.Get("quadro.week.label"), GameText.Format("quadro.week.briefing", Theme.Money(new TeamState(def.team).DailyCost()))),
                    (GameText.Get("quadro.briefing_overlay.wip"), GameText.Get("quadro.week.briefing_wip"))
                };
            }
            for (int i = 0; i < items.Count; i++)
            {
                var row = Ui.Rect("Rule" + i, rules);
                float pitch = Mathf.Min(62f, 330f / items.Count);
                row.HBand(true, i * pitch, pitch - 6);
                var tag = Ui.Box("Tag", row, Theme.PanelRaised);
                tag.rectTransform.Place(new Vector2(0, 0.5f), Vector2.zero, new Vector2(120, 40));
                var tagText = Ui.Label("TagText", tag.transform, items[i].tag, Theme.Display, 22, Theme.Safety, TextAnchor.MiddleCenter);
                tagText.rectTransform.Fill();
                var text = Ui.Label("Text", row, items[i].text, Theme.Body, 20, Theme.Text, TextAnchor.MiddleLeft, wrap: true);
                text.lineSpacing = 0.95f;
                text.rectTransform.Anchor(0, 0, 1, 1, 140, 0, 0, 0);
            }
            meta.text = (GameText.Get("quadro.briefing_overlay.dificuldade") + " ") + Difficulties.Name(def.difficulty).ToUpperInvariant() + " · " + def.totalDays + (" " + GameText.Get(def.weekly ? "quadro.week.budget" : "quadro.briefing_overlay.dias_orcamento") + " ") + Theme.Money(state?.Budget ?? def.startBudget) + " · " + (state?.PhaseCards ?? def.cards.Length) +
                        (" " + GameText.Get("quadro.briefing_overlay.cartoes_no_backlog_meta_de") + " ") + def.targetCycleTime + (" " + GameText.Get(def.weekly ? "quadro.week.unit_plural" : "quadro.briefing_overlay.dias"));
            if (def.progressiveContracts)
            {
                string budget = Theme.Money(state?.Budget ?? def.startBudget);
                meta.text = def.sequentialDelivery
                    ? GameText.Format("quadro.project.briefing_phased_summary", state?.ContractCardCount ?? def.cards.Length, state?.FinalDeadline ?? def.totalDays, budget)
                    : GameText.Format("quadro.project.briefing_summary", state?.FinalDeadline ?? def.totalDays, budget);
            }
        }

        static string WipText(PhaseDefinition def)
        {
            // Com equipe, o limite das colunas de trabalho é o tamanho da equipe da área (ADR-0062).
            var board = new GameState(def).Board;
            var parts = new List<string>();
            foreach (var c in board.Columns)
                if (c.HasLimit) parts.Add(c.Title + " " + c.WipLimit);
            string why = def.HasTeam ? (" " + GameText.Get(def.weekly ? "quadro.week.briefing_wip" : "quadro.briefing_overlay.em_desenvolvimento_e_testes_o")) : "";
            return (GameText.Get("quadro.briefing_overlay.limite_de_wip") + " ") + string.Join(", ", parts) + GameText.Get("quadro.briefing_overlay.coluna_cheia_nao_recebe_cartao") + why;
        }
    }
}
