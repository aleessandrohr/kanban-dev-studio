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
        Text title, intro, meta;
        RectTransform rules;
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
            Caption("BRIEFING · ORDEM DE PRODUÇÃO", 44);
            title = Ui.Label("Title", Panel, "", Theme.Display, 76, Theme.Text);
            title.rectTransform.HBand(true, 70, 84, 56, 56);
            intro = Ui.Label("Intro", Panel, "", Theme.Body, 22, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            intro.rectTransform.HBand(true, 166, 64, 56, 56);
            rules = Ui.Rect("Rules", Panel);
            rules.HBand(true, 246, 330, 56, 56);
            meta = Ui.Label("Meta", Panel, "", Theme.Mono, 15, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            meta.rectTransform.HBand(false, 132, 44, 56, 56);
            var start = Ui.Button("Start", Panel, "COMEÇAR O DIA 1", Ui.ButtonStyle.Primary, () => onStart?.Invoke(), 32);
            start.Rect.Place(new Vector2(0, 0), new Vector2(56, 48), new Vector2(340, 68));
            var tip = Ui.Label("Tip", Panel, "Se travar, o botão DICA, no alto, mostra o próximo passo.\nCada dica usada aparece no resultado.",
                Theme.Body, 17, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true);
            tip.rectTransform.HBand(false, 48, 68, 420, 56);
        }

        /// <summary>Botão VER MAPA no canto do briefing, nos projetos com mapa de dependências (ADR-0076).</summary>
        public void EnableMap(Action onMap)
        {
            if (Panel.Find("Map") != null) return;

            var map = Ui.Button("Map", Panel, "VER MAPA", Ui.ButtonStyle.Secondary, onMap, 22);
            map.Rect.Place(new Vector2(1, 1), new Vector2(-56, -36), new Vector2(200, 52));
        }

        public void Bind(PhaseDefinition def)
        {
            title.text = def.projectName.ToUpperInvariant();
            var lines = (def.briefing ?? "").Split('\n');
            intro.text = lines.Length > 0 ? lines[0] : "";

            foreach (Transform c in rules) Destroy(c.gameObject);
            var items = new List<(string tag, string text)>
            {
                ("FLUXO", "Arraste cada cartão uma coluna por vez, da esquerda para a direita."),
                ("WIP", WipText(def)),
                ("PRONTO", "Só avança o cartão que terminou o trabalho da coluna (blocos verdes)."),
                ("DIA", def.HasTeam
                    ? (def.team.automaticStaffing
                        ? "Ao encerrar o dia, a equipe decide quem pega cada cartão, paga os salários (" + Theme.Money(new TeamState(def.team).DailyCost()) + ") e cansa quem trabalhou. Clique numa pessoa para dar folga."
                        : "Clique no avatar do cartão para escolher quem trabalha nele; clique numa pessoa para dar folga. O dia paga os salários (" + Theme.Money(new TeamState(def.team).DailyCost()) + ") e cansa quem trabalhou.")
                    : "Encerrar o dia faz a equipe trabalhar e custa " + Theme.Money(def.dailyCost) + "."),
                ("EVENTO", def.difficulty == Difficulty.Pesadelo
                    ? "Contratempos aparecem sem aviso e algumas decisões não podem ser adiadas. Cartão crítico passa na frente de todos."
                    : "Quando surge um imprevisto, você escolhe o que fazer e o jogo explica a consequência."),
                ("RISCO", Theme.RiskText(def.risk)),
                ("BÔNUS", "Jogadas certas em sequência aumentam o ritmo, e um dia sem erro nem cartão parado vale pontos extras. Entregar tudo rende medalhas.")
            };
            for (int i = 0; i < items.Count; i++)
            {
                var row = Ui.Rect("Rule" + i, rules);
                row.HBand(true, i * 47, 44);
                var tag = Ui.Box("Tag", row, Theme.PanelRaised);
                tag.rectTransform.Place(new Vector2(0, 0.5f), Vector2.zero, new Vector2(120, 40));
                var tagText = Ui.Label("TagText", tag.transform, items[i].tag, Theme.Display, 22, Theme.Safety, TextAnchor.MiddleCenter);
                tagText.rectTransform.Fill();
                var text = Ui.Label("Text", row, items[i].text, Theme.Body, 20, Theme.Text, TextAnchor.MiddleLeft, wrap: true);
                text.lineSpacing = 0.95f;
                text.rectTransform.Anchor(0, 0, 1, 1, 140, 0, 0, 0);
            }
            meta.text = "DIFICULDADE " + Difficulties.Name(def.difficulty).ToUpperInvariant() + " · " + def.totalDays + " DIAS · ORÇAMENTO " + Theme.Money(def.startBudget) + " · " + def.cards.Length +
                        " CARTÕES NO BACKLOG · META DE CICLO " + def.targetCycleTime + " DIAS";
        }

        static string WipText(PhaseDefinition def)
        {
            // Com equipe, o limite das colunas de trabalho é o tamanho da equipe da área (ADR-0062).
            var board = new GameState(def).Board;
            var parts = new List<string>();
            foreach (var c in board.Columns)
                if (c.HasLimit) parts.Add(c.Title + " " + c.WipLimit);
            string why = def.HasTeam ? " Em Desenvolvimento e Testes, o limite é o número de pessoas da área." : "";
            return "Limite de WIP: " + string.Join(", ", parts) + ". Coluna cheia não recebe cartão." + why;
        }
    }
}
