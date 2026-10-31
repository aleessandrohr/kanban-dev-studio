using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Base dos painéis sobrepostos: fundo escurecido que bloqueia o quadro e painel central.</summary>
    public abstract class Overlay : MonoBehaviour
    {
        protected RectTransform Panel;
        RectTransform frame;
        Vector2 frameSize;
        CanvasGroup group;

        protected void BuildFrame(Transform parent, Vector2 size)
        {
            var rt = (RectTransform)transform;
            rt.SetParent(parent, false);
            rt.Fill();
            group = gameObject.AddComponent<CanvasGroup>();
            var dim = Ui.Box("Dim", rt, new Color(Theme.Floor.r, Theme.Floor.g, Theme.Floor.b, 0.9f), raycast: true);
            dim.rectTransform.Fill();
            // Sombra e painel dentro de uma moldura que encolhe junto em janelas baixas.
            frameSize = size;
            frame = Ui.Rect("Frame", rt);
            frame.Place(new Vector2(0.5f, 0.5f), Vector2.zero, size);
            var shadow = Ui.Box("Shadow", frame, Theme.Shadow).rectTransform;
            shadow.Fill();
            shadow.offsetMin += new Vector2(10, -10);
            shadow.offsetMax += new Vector2(10, -10);
            Panel = Ui.Box("Panel", frame, Theme.Panel).rectTransform;
            Panel.Fill();
            var hazard = Ui.Hazard("Hazard", Panel);
            hazard.rectTransform.HBand(true, 0, 10);
            Ui.SetHazardTiling(hazard, size.x, 10);
        }

        public void Show()
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            group.alpha = 0;
            Tween.Fade(group, 1, 0.25f);
            var area = ((RectTransform)transform).rect;
            float fit = Mathf.Min(1f, (area.height - 32) / frameSize.y, (area.width - 32) / frameSize.x);
            frame.localScale = Vector3.one * fit * 0.96f;
            Tween.Scale(frame, fit, 0.3f, Ease.OutCubic);
        }

        public void Hide() => gameObject.SetActive(false);

        protected Text Caption(string text, float top, float left = 56)
        {
            var t = Ui.Label("Caption", Panel, text, Theme.MonoBold, 14, Theme.Safety);
            t.rectTransform.HBand(true, top, 20, left, 56);
            return t;
        }
    }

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
            var tip = Ui.Label("Tip", Panel, "Travou? O botão DICA, no alto, mostra o próximo passo.\nCada uso é contado no resultado.",
                Theme.Body, 17, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true);
            tip.rectTransform.HBand(false, 48, 68, 420, 56);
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
                ("DIA", "Encerrar o dia faz a equipe trabalhar e custa " + Theme.Money(def.dailyCost) + "."),
                ("EVENTO", def.difficulty == Difficulty.Pesadelo
                    ? "Contratempos surgem sozinhos. Há decisões obrigatórias, e cartão crítico passa na frente de tudo."
                    : "Imprevistos pedem uma decisão. Cada escolha tem consequência e explicação."),
                ("RISCO", Theme.RiskText(def.risk)),
                ("BÔNUS", "Acertos seguidos dão ritmo. Dia sem erro e sem cartão parado vale extra. Tudo entregue dá medalhas.")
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
            var parts = new List<string>();
            foreach (var c in def.columns)
                if (c.wipLimit > 0) parts.Add(c.title + " " + c.wipLimit);
            return "Limite de WIP: " + string.Join(", ", parts) + ". Coluna cheia não recebe cartão.";
        }
    }

    /// <summary>Fim da fase: pontuação, estrelas, métricas, resultado por conceito (Q6), dicas usadas (Q7) e "Jogar de novo" (Q4).</summary>
    public class ResultOverlay : Overlay
    {
        Text title, scoreValue, savedPath, rewardLine, medalsCaption, caption;
        readonly Image[] stars = new Image[3];
        RectTransform stats, concepts, medals;
        Action onReplay, onMenu;

        public static ResultOverlay Create(Transform parent, Action onReplay, Action onMenu)
        {
            var go = new GameObject("Result", typeof(RectTransform));
            var o = go.AddComponent<ResultOverlay>();
            o.onReplay = onReplay;
            o.onMenu = onMenu;
            o.Build(parent);
            return o;
        }

        void Build(Transform parent)
        {
            BuildFrame(parent, new Vector2(1280, 1010));
            caption = Caption("RESULTADO DA FASE", 40);
            title = Ui.Label("Title", Panel, "", Theme.Display, 72, Theme.Text);
            title.rectTransform.HBand(true, 64, 80, 56, 420);

            for (int i = 0; i < 3; i++)
            {
                var s = Ui.Rect("Star" + i, Panel);
                s.Place(new Vector2(1, 1), new Vector2(-56 - (2 - i) * 112, -56), new Vector2(100, 100));
                var img = s.gameObject.AddComponent<Image>();
                img.sprite = Sprites.Star;
                img.raycastTarget = false;
                stars[i] = img;
            }

            var scoreCap = Ui.Label("ScoreCap", Panel, "PONTUAÇÃO", Theme.Mono, 14, Theme.TextMuted);
            scoreCap.rectTransform.HBand(true, 160, 20, 56, 56);
            scoreValue = Ui.Label("Score", Panel, "0", Theme.Display, 64, Theme.Safety);
            scoreValue.rectTransform.HBand(true, 178, 70, 56, 56);
            rewardLine = Ui.Label("Rewards", Panel, "", Theme.Mono, 16, Theme.TextMuted, TextAnchor.MiddleLeft);
            rewardLine.rectTransform.HBand(true, 200, 30, 330, 56);

            stats = Ui.Rect("Stats", Panel);
            stats.HBand(true, 262, 70, 56, 56);
            var rule = Ui.Box("Rule", Panel, Theme.Rule);
            rule.rectTransform.HBand(true, 344, 1, 56, 56);

            medalsCaption = Ui.Label("MedalsTitle", Panel, "MEDALHAS", Theme.MonoBold, 14, Theme.Safety);
            medalsCaption.rectTransform.HBand(true, 362, 20, 56, 56);
            medals = Ui.Rect("Medals", Panel);
            medals.HBand(true, 392, 112, 56, 56);
            var rule2 = Ui.Box("Rule2", Panel, Theme.Rule);
            rule2.rectTransform.HBand(true, 524, 1, 56, 56);

            var cTitle = Ui.Label("ConceptsTitle", Panel, "RESULTADO POR CONCEITO", Theme.MonoBold, 14, Theme.Safety);
            cTitle.rectTransform.HBand(true, 542, 20, 56, 56);
            concepts = Ui.Rect("Concepts", Panel);
            concepts.HBand(true, 572, 320, 56, 56);

            var replay = Ui.Button("Replay", Panel, "JOGAR DE NOVO", Ui.ButtonStyle.Primary, () => onReplay?.Invoke(), 32);
            replay.Rect.Place(new Vector2(0, 0), new Vector2(56, 44), new Vector2(330, 68));
            var menu = Ui.Button("Menu", Panel, "MENU", Ui.ButtonStyle.Secondary, () => onMenu?.Invoke(), 28);
            menu.Rect.Place(new Vector2(0, 0), new Vector2(56 + 330 + 16, 44), new Vector2(180, 68));
            savedPath = Ui.Label("Saved", Panel, "", Theme.Mono, 13, Theme.TextMuted, TextAnchor.MiddleRight, wrap: true);
            if (SessionExporter.IsWeb)
            {
                var download = Ui.Button("Download", Panel, "BAIXAR REGISTRO (JSON)", Ui.ButtonStyle.Ghost, SessionExporter.DownloadLast, 24);
                download.Rect.Place(new Vector2(1, 0), new Vector2(-56, 44), new Vector2(300, 68));
                savedPath.rectTransform.HBand(false, 44, 68, 640, 372);
            }
            else
            {
                savedPath.rectTransform.HBand(false, 44, 68, 640, 56);
            }
        }

        public void Bind(GameResult r, string jsonPath)
        {
            caption.text = "RESULTADO DA FASE · DIFICULDADE " + Difficulties.Name(r.Difficulty).ToUpperInvariant();
            title.text = r.ReasonText.ToUpperInvariant();
            title.color = r.Reason == EndReason.AllDelivered ? Theme.Text : r.Reason == EndReason.OutOfBudget ? Theme.Error : Theme.Partial;

            foreach (Transform c in stats) Destroy(c.gameObject);
            var cells = new List<(string cap, string val)>
            {
                ("ENTREGUES", r.Delivered + "/" + r.TotalCards),
                ("CICLO MÉDIO", r.Delivered == 0 ? "—" : Theme.Number(r.AverageCycleTime) + " d"),
                ("DIAS USADOS", r.DaysUsed.ToString()),
                ("ORÇAMENTO", Theme.Money(r.BudgetLeft)),
                ("ERROS", r.Errors.ToString()),
                ("DICAS USADAS", r.HintsUsed.ToString())
            };
            float w = (1280 - 112) / (float)cells.Count;
            for (int i = 0; i < cells.Count; i++)
            {
                var cell = Ui.Rect("Cell" + i, stats);
                cell.Anchor(i / (float)cells.Count, 0, (i + 1) / (float)cells.Count, 1);
                var cap = Ui.Label("Cap", cell, cells[i].cap, Theme.Mono, 13, Theme.TextMuted);
                cap.rectTransform.HBand(true, 0, 18);
                var val = Ui.Label("Val", cell, cells[i].val, Theme.MonoBold, 30, Theme.Text);
                val.rectTransform.HBand(true, 22, 44);
            }

            foreach (Transform c in concepts) Destroy(c.gameObject);
            for (int i = 0; i < r.Concepts.Count; i++)
            {
                var cr = r.Concepts[i];
                var row = Ui.Rect("Concept" + i, concepts);
                row.HBand(true, i * 63, 56);
                var name = Ui.Label("Name", row, Concepts.Name(cr.Concept), Theme.BodyBold, 21, Theme.Text);
                name.rectTransform.Place(new Vector2(0, 1), Vector2.zero, new Vector2(290, 28));

                var track = Ui.Box("Track", row, Theme.Rule);
                track.rectTransform.Place(new Vector2(0, 1), new Vector2(310, -10), new Vector2(190, 12));
                var fill = Ui.Box("Fill", track.transform, RatioColor(cr.Tally));
                fill.rectTransform.anchorMin = new Vector2(0, 0);
                fill.rectTransform.anchorMax = new Vector2(0, 1);
                fill.rectTransform.pivot = new Vector2(0, 0.5f);
                fill.rectTransform.sizeDelta = new Vector2(0, 0);
                float ratio = cr.Tally.Total == 0 ? 0 : (float)cr.Tally.Ratio;
                var fr = fill.rectTransform;
                Tween.Run(fr, 7, 0.6f, Ease.OutCubic, k => fr.sizeDelta = new Vector2(190 * ratio * k, 0), null, 0.5f + i * 0.08f);

                var counts = Ui.Label("Counts", row, Counts(cr.Tally), Theme.Mono, 14, Theme.TextMuted);
                counts.rectTransform.Place(new Vector2(0, 1), new Vector2(0, -30), new Vector2(290, 22));
                var pct = Ui.Label("Pct", row, cr.Tally.Total == 0 ? "—" : Mathf.RoundToInt(ratio * 100) + "%", Theme.MonoBold, 15, Theme.Text, TextAnchor.MiddleRight);
                pct.rectTransform.Place(new Vector2(0, 1), new Vector2(500, -2), new Vector2(70, 26));
                var verdict = Ui.Label("Verdict", row, cr.Verdict, Theme.Body, 17, cr.Tally.Total == 0 ? Theme.TextMuted : Theme.Text, TextAnchor.UpperLeft, wrap: true);
                verdict.rectTransform.HBand(true, 2, 54, 600, 0);
                var sep = Ui.Box("Sep", row, Theme.Rule);
                sep.rectTransform.HBand(false, -6, 1);
            }

            BindMedals(r);

            if (SessionExporter.IsWeb)
                savedPath.text = "Vai responder ao formulário?\nBaixe o registro e envie junto.";
            else
                savedPath.text = jsonPath != null ? "Registro da partida salvo em\n" + jsonPath : "Registro da partida não pôde ser salvo.";

            Show();
            Tween.Count(scoreValue, 0, r.Score, 1.2f, v => Theme.Thousands(v), 0.3f);
            for (int i = 0; i < 3; i++)
            {
                bool on = i < r.Stars;
                stars[i].sprite = on ? Sprites.Star : Sprites.StarOutline;
                stars[i].color = on ? Theme.Safety : Theme.Rule;
                stars[i].rectTransform.localScale = Vector3.zero;
                Tween.Scale(stars[i].rectTransform, 1f, 0.4f, Ease.OutBack, 0.5f + i * 0.25f);
            }
        }

        void BindMedals(GameResult r)
        {
            rewardLine.text = "BÔNUS  <color=#F2B705><b>+" + Theme.Thousands(r.MedalBonus) + "</b></color>" +
                              "  ·  RITMO  <color=#E9E6DF><b>" + r.BestStreak + "</b></color>" +
                              "  ·  ORGANIZADOS  <color=#E9E6DF><b>" + r.OrganizedDays + "/" + r.DaysPlayed + "</b></color>" +
                              (r.Setbacks > 0 ? "  ·  CONTRATEMPOS  <color=#E0533D><b>" + r.Setbacks + "</b></color>" : "") +
                              "  ·  ATRASOS  <color=#E0533D><b>" + r.Delays + "</b></color>" +
                              "  ·  BUGS  <color=#E0533D><b>" + r.NewBugs + "</b></color>";
            medalsCaption.text = r.Reason == EndReason.AllDelivered
                ? "MEDALHAS · " + r.MedalsEarned + "/" + r.Medals.Count
                : "MEDALHAS · ENTREGUE TODOS OS CARTÕES PARA GANHAR";

            foreach (Transform c in medals) Destroy(c.gameObject);
            int n = r.Medals.Count;
            const float gap = 12;
            float w = (1280 - 112 - gap * (n - 1)) / n;
            for (int i = 0; i < n; i++)
            {
                var m = r.Medals[i];
                var tile = Ui.Box("Medal" + i, medals, m.Earned ? Theme.PanelRaised : Theme.Floor).rectTransform;
                tile.Place(new Vector2(0, 1), new Vector2(i * (w + gap), 0), new Vector2(w, 112));
                var band = Ui.Box("Band", tile, m.Earned ? Theme.Safety : Theme.Rule);
                band.rectTransform.HBand(true, 0, 4);
                var name = Ui.Label("Name", tile, m.Name.ToUpperInvariant(), Theme.Display, 20, m.Earned ? Theme.Text : Theme.TextMuted);
                name.rectTransform.HBand(true, 12, 28, 12, 6);
                var req = Ui.Label("Req", tile, m.Requirement, Theme.Body, 14, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
                req.rectTransform.HBand(true, 42, 40, 12, 8);
                req.lineSpacing = 0.95f;
                var bonus = Ui.Label("Bonus", tile, (m.Earned ? "+" : "") + m.Bonus + " PTS", Theme.MonoBold, 16, m.Earned ? Theme.Safety : Theme.Rule);
                bonus.rectTransform.HBand(false, 8, 22, 12, 8);
                if (m.Earned)
                {
                    tile.localScale = Vector3.one * 0.85f;
                    Tween.Scale(tile, 1f, 0.35f, Ease.OutBack, 1.3f + i * 0.12f);
                }
            }
        }

        static Color RatioColor(ConceptTally t)
        {
            if (t.Total == 0) return Theme.Rule;
            if (t.Ratio >= 0.999) return Theme.Ok;
            return t.Ratio >= 0.7 ? Theme.Partial : Theme.Error;
        }

        static string Counts(ConceptTally t)
        {
            if (t.Total == 0) return "não avaliado";
            var s = t.Correct + (t.Correct == 1 ? " acerto" : " acertos");
            if (t.Partial > 0) s += " · " + t.Partial + (t.Partial == 1 ? " parcial" : " parciais");
            s += " · " + t.Wrong + (t.Wrong == 1 ? " erro" : " erros");
            return s;
        }
    }
}
