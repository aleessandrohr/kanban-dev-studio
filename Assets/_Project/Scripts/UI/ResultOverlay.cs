using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Fim da fase: pontuação, estrelas, métricas, resultado por conceito (Q6), dicas usadas (Q7) e "Jogar de novo" (Q4).</summary>
    public class ResultOverlay : Overlay
    {
        Text title, scoreValue, achievementLine, rewardLine, medalsCaption, caption;
        RectTransform details, statement;
        Ui.UiButton download;
        bool officeResult;
        readonly Image[] stars = new Image[5];
        RectTransform stats, concepts, medals, toolsArea;
        Text conceptsTitle;
        Ui.UiButton conceptsTab, toolsTab;
        Action onReplay, onMenu;
        Ui.UiButton replay, menu;

        /// <summary>Contrato do escritório (ADR-0043): não dá para jogar de novo, só voltar ao escritório.</summary>
        public void UseOfficeActions()
        {
            replay.Label.text = GameText.Get("resultado.result_overlay.voltar_ao_escritorio");
            replay.Label.fontSize = 26;
            menu.Label.text = GameText.Get("resultado.result_overlay.menu");
        }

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
            caption = Caption(GameText.Get("resultado.result_overlay.resultado_da_fase"), 40);
            title = Ui.Label("Title", Panel, "", Theme.Display, 72, Theme.Text);
            title.rectTransform.HBand(true, 64, 80, 56, 420);

            for (int i = 0; i < stars.Length; i++)
            {
                var s = Ui.Rect("Star" + i, Panel);
                s.Place(new Vector2(1, 1), new Vector2(-56 - (2 - i) * 112, -56), new Vector2(100, 100));
                var img = s.gameObject.AddComponent<Image>();
                img.sprite = Sprites.Star;
                img.raycastTarget = false;
                stars[i] = img;
            }

            details = Ui.Rect("Details", Panel);
            details.Fill();
            statement = Ui.Rect("Statement", Panel);
            statement.Fill();
            statement.gameObject.SetActive(false);

            var scoreCap = Ui.Label("ScoreCap", details, GameText.Get("resultado.result_overlay.pontuacao"), Theme.Mono, 14, Theme.TextMuted);
            scoreCap.rectTransform.HBand(true, 160, 20, 56, 56);
            scoreValue = Ui.Label("Score", details, "0", Theme.Display, 64, Theme.Safety);
            scoreValue.rectTransform.HBand(true, 178, 70, 56, 56);
            rewardLine = Ui.Label("Rewards", details, "", Theme.Mono, 16, Theme.TextMuted, TextAnchor.MiddleLeft);
            rewardLine.rectTransform.HBand(true, 200, 30, 330, 56);

            stats = Ui.Rect("Stats", Panel);
            stats.HBand(true, 262, 70, 56, 56);
            var rule = Ui.Box("Rule", details, Theme.Rule);
            rule.rectTransform.HBand(true, 344, 1, 56, 56);

            medalsCaption = Ui.Label("MedalsTitle", details, GameText.Get("resultado.result_overlay.medalhas"), Theme.MonoBold, 14, Theme.Safety);
            medalsCaption.rectTransform.HBand(true, 362, 20, 56, 56);
            medals = Ui.Rect("Medals", details);
            medals.HBand(true, 392, 112, 56, 56);
            var rule2 = Ui.Box("Rule2", details, Theme.Rule);
            rule2.rectTransform.HBand(true, 524, 1, 56, 56);

            conceptsTitle = Ui.Label("ConceptsTitle", details, GameText.Get("resultado.result_overlay.resultado_por_conceito"), Theme.MonoBold, 14, Theme.Safety);
            conceptsTitle.rectTransform.HBand(true, 542, 20, 56, 56);
            concepts = Ui.Rect("Concepts", details);
            concepts.HBand(true, 572, 320, 56, 56);
            // Campanha (ADR-0056): a mesma área alterna com o que as ferramentas renderam e o fluxo do projeto.
            toolsArea = Ui.Rect("Tools", details);
            toolsArea.HBand(true, 572, 320, 56, 56);
            toolsArea.gameObject.SetActive(false);
            conceptsTab = Ui.Button("ConceptsTab", details, GameText.Get("resultado.result_overlay.resultado_por_conceito"), Ui.ButtonStyle.Ghost, () => ShowToolsTab(false), 14);
            conceptsTab.Rect.Place(new Vector2(0, 1), new Vector2(48, -536), new Vector2(290, 30));
            toolsTab = Ui.Button("ToolsTab", details, GameText.Get("resultado.result_overlay.ferramentas_e_fluxo"), Ui.ButtonStyle.Ghost, () => ShowToolsTab(true), 14);
            toolsTab.Rect.Place(new Vector2(0, 1), new Vector2(350, -536), new Vector2(260, 30));
            conceptsTab.Rect.gameObject.SetActive(false);
            toolsTab.Rect.gameObject.SetActive(false);

            replay = Ui.Button("Replay", Panel, GameText.Get("resultado.result_overlay.jogar_de_novo"), Ui.ButtonStyle.Primary, () => onReplay?.Invoke(), 32);
            replay.Rect.Place(new Vector2(0, 0), new Vector2(56, 44), new Vector2(330, 68));
            menu = Ui.Button("Menu", Panel, GameText.Get("resultado.result_overlay.menu"), Ui.ButtonStyle.Secondary, () => onMenu?.Invoke(), 28);
            menu.Rect.Place(new Vector2(0, 0), new Vector2(56 + 330 + 16, 44), new Vector2(180, 68));
            achievementLine = Ui.Label("Saved", Panel, "", Theme.Mono, 13, Theme.TextMuted, TextAnchor.MiddleRight, wrap: true);
            achievementLine.rectTransform.HBand(false, 44, 68, 604, 284);
            if (SessionExporter.IsWeb && !(GameSession.OfficeRun && CompanyStore.IsScenario))
            {
                download = Ui.Button("Download", Panel, GameText.Get("resultado.result_overlay.baixar_registro_json"),
                    Ui.ButtonStyle.Ghost, SessionExporter.DownloadLast, 18);
                download.Rect.Place(new Vector2(1, 0), new Vector2(-56, 44), new Vector2(214, 68));
            }
        }

        public void Bind(GameResult r, IReadOnlyList<AchievementDef> unlocked = null,
            ContractSettlement settlement = null, ProjectOffer phaseOffer = null)
        {
            bool partial = phaseOffer != null;
            officeResult = partial || settlement != null;
            caption.text = partial ? GameText.Format("resultado.project.phase", phaseOffer.client)
                : settlement != null ? GameText.Format("resultado.project.final", settlement.client)
                : GameText.Get("resultado.result_overlay.resultado_da_fase_dificuldade") + " " + Difficulties.Name(r.Difficulty).ToUpperInvariant();
            title.text = (partial ? r.MilestoneName : settlement?.projectName ?? r.ReasonText).ToUpperInvariant();
            title.resizeTextForBestFit = true;
            title.resizeTextMinSize = 32;
            title.resizeTextMaxSize = 64;
            title.color = Theme.Text;

            foreach (Transform child in statement) Destroy(child.gameObject);
            details.gameObject.SetActive(!officeResult);
            statement.gameObject.SetActive(officeResult);
            if (download != null) download.Rect.gameObject.SetActive(!partial);
            if (officeResult) BindStatement(r, settlement, phaseOffer);

            foreach (Transform c in stats) Destroy(c.gameObject);
            var cells = new List<(string cap, string val)>
            {
                (GameText.Get("resultado.result_overlay.entregues"), settlement != null
                    ? settlement.delivered + "/" + settlement.total : r.Delivered + "/" + r.TotalCards),
                (GameText.Get(r.Weekly ? "resultado.weeks_used" : "resultado.result_overlay.dias_usados"),
                    officeResult ? r.DaysUsed + "/" + ((phaseOffer?.days ?? settlement.deadline) + r.ExtensionWeeks) : r.DaysUsed.ToString()),
                (GameText.Get(officeResult ? "resultado.project.balance" : "resultado.result_overlay.orcamento"),
                    Theme.Money(settlement?.cashAfter ?? r.BudgetLeft)),
                (GameText.Get(officeResult ? "resultado.project.errors" : "resultado.result_overlay.erros"), r.Errors.ToString()),
                (GameText.Get("resultado.result_overlay.dicas_usadas"), r.HintsUsed.ToString())
            };

            var cellEdges = new[] { 0f, 0.16f, 0.35f, 0.67f, 0.84f, 1f };
            for (int i = 0; i < cells.Count; i++)
            {
                var cell = Ui.Rect("Cell" + i, stats);
                cell.Anchor(cellEdges[i], 0, cellEdges[i + 1], 1);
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

            if (!officeResult) BindMedals(r);

            achievementLine.text = unlocked != null && unlocked.Count > 0
                ? GameText.Get("resultado.result_overlay.color_f2b705_b_conquista_nova") + " " + AchievementNames(unlocked) + "</b></color>"
                : "";

            Show();
            Tween.Count(scoreValue, 0, r.Score, 1.2f, v => Theme.Thousands(v), 0.3f);
            // Campanha (ADR-0106): a nota do cliente vai de 1 a 5 estrelas, menores; o modo avulso continua com 3.
            int maxStars = r.Rating != null ? 5 : 3;
            float size = maxStars == 5 ? 64 : 100, step = maxStars == 5 ? 72 : 112;
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].gameObject.SetActive(!partial && i < maxStars);
                if (partial || i >= maxStars) continue;
                stars[i].rectTransform.anchoredPosition = new Vector2(-56 - (maxStars - 1 - i) * step, -56 - (100 - size) / 2);
                stars[i].rectTransform.sizeDelta = new Vector2(size, size);
                bool on = i < r.Stars;
                stars[i].sprite = on ? Sprites.Star : Sprites.StarOutline;
                stars[i].color = on ? Theme.Safety : Theme.Rule;
                stars[i].rectTransform.localScale = Vector3.zero;
                Tween.Scale(stars[i].rectTransform, 1f, 0.4f, Ease.OutBack, 0.5f + i * 0.25f);
                // ADR-0106, etapa 6: cada estrela cheia solta um pouco de confete ao aparecer.
                if (on)
                {
                    Fx.Confetti(stars[i].rectTransform, 8, 90f, 0.55f + i * 0.25f);
                    Tween.Run(stars[i], 950, 0.01f, Ease.Linear, _ => { }, () => SynthAudioService.Instance.Play(Sfx.Star), 0.55f + i * 0.25f);
                }
            }
        }

        void BindStatement(GameResult r, ContractSettlement s, ProjectOffer phaseOffer)
        {
            bool partial = phaseOffer != null;
            var headline = Ui.Label("Status", statement, GameText.Get(partial ? "resultado.project.accepted"
                : s.deliveredLate ? "resultado.project.completed_late" : s.completed ? "resultado.project.completed" : s.cashAfter < 0 ? "resultado.project.bankrupt" : "resultado.project.incomplete"),
                Theme.Display, 44, partial ? Theme.Ok : s.deliveredLate ? Theme.Partial : s.completed ? Theme.Ok : Theme.Error);
            headline.rectTransform.HBand(true, 153, 58, 56, 56);

            int reputation = partial ? 0 : s.reputationAfter - s.reputationBefore;
            var brief = Ui.Label("Outcome", statement,
                partial ? GameText.Format("resultado.project.phase_score", Theme.Thousands(r.Score))
                    : GameText.Format("resultado.project.reputation", Signed(reputation), Theme.Thousands(s.reputationAfter), s.positionAfter),
                Theme.Body, 24, reputation < 0 ? Theme.Error : Theme.Text).Shrink();
            brief.rectTransform.HBand(true, 216, 40, 56, 56);

            if (!partial)
            {
                BindDelivery(s);
                return;
            }

            // Aceite da fase: a parcela e o que falta; a entrega com nota e retrospectiva fica para o fim do contrato.
            var receipt = Ui.Box("Receipt", statement, Theme.PanelRaised).rectTransform;
            receipt.HBand(true, 335, 151, 56, 56);
            int weeksLeft = phaseOffer.days + r.ExtensionWeeks - r.DaysUsed;
            string nextText = weeksLeft > 0 ? GameText.Format("resultado.project.next_phase", weeksLeft)
                : GameText.Get("resultado.project.next_phase_negotiate");
            var next = Ui.Label("Next", receipt, nextText, Theme.Body, 24, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            next.rectTransform.HBand(true, 100, 47, 30, 30);
            var heading = Ui.Label("ReceiptTitle", receipt, GameText.Get("resultado.project.receipt"), Theme.MonoBold, 18, Theme.Safety);
            heading.rectTransform.HBand(true, 22, 30, 30, 30);
            Ui.Label("Item", receipt, GameText.Get("resultado.project.phase_payment"), Theme.Body, 18, Theme.Text)
                .rectTransform.HBand(true, 47, 24, 30, 290);
            Ui.Label("Amount", receipt, Theme.Money(r.MilestonePaid), Theme.MonoBold, 20, Theme.Ok, TextAnchor.MiddleRight)
                .rectTransform.HBand(true, 47, 24, 880, 30);

            const float feedbackY = 518;
            var feedback = Ui.Rect("ProjectFeedback", statement);
            feedback.HBand(true, feedbackY, 140, 56, 56);
            Ui.Label("FeedbackTitle", feedback, GameText.Get("resultado.result_overlay.resultado_por_conceito"), Theme.MonoBold, 14, Theme.Safety)
                .rectTransform.HBand(true, 0, 22);
            int line = 0;
            foreach (var concept in r.Concepts)
            {
                if (concept.Tally.Total == 0) continue;
                float offset = 24 + 22 * line++;
                bool correct = concept.Tally.Wrong == 0 && concept.Tally.Partial == 0;
                Ui.Label("Concept", feedback, Concepts.Name(concept.Concept), Theme.BodyBold, 16, correct ? Theme.Ok : Theme.Partial)
                    .rectTransform.HBand(true, offset, 22, 0, 910);
                var advice = Ui.Label("Lesson", feedback, Concepts.Lesson(concept.Concept), Theme.Body, 16, Theme.Text);
                advice.resizeTextForBestFit = true;
                advice.resizeTextMinSize = Ui.MinFont - 2;
                advice.resizeTextMaxSize = 16;
                advice.rectTransform.HBand(true, offset, 22, 270, 0);
            }
            feedback.gameObject.SetActive(line > 0);
        }

        // ---- Entrega ao cliente (ADR-0106, etapa 4) ------------------------------------------

        const float DeliveryTop = 350, DeliveryHeight = 470, DeliveryGap = 20;
        static float DeliveryColumn => (1280 - 112 - 2 * DeliveryGap) / 3;

        /// <summary>
        /// Fim do contrato da campanha: o que o cliente disse em cada critério da nota, o acerto e a retrospectiva da
        /// equipe. Sem medalhas e sem pontuação; os marcos da empresa conquistados aparecem embaixo.
        /// </summary>
        void BindDelivery(ContractSettlement s)
        {
            caption.text = GameText.Format("entrega.caption", s.client);
            if (s.completed) Fx.Confetti(Panel, 36, 320f, 1.8f);
            ClientColumn(Column(0, "entrega.section.client"), s);
            ReceiptColumn(Column(1, "entrega.section.receipt"), s);
            RetroColumn(Column(2, "entrega.section.retro"), s);

            if (s.milestones == null || s.milestones.Count == 0) return;
            var names = new List<string>();
            foreach (var id in s.milestones) names.Add(CompanyMilestones.Get(id)?.Name.ToUpperInvariant() ?? id);
            var band = Ui.Box("Milestones", statement, Theme.PanelRaised).rectTransform;
            band.HBand(true, DeliveryTop + DeliveryHeight + 12, 40, 56, 56);
            Ui.Box("Mark", band, Theme.Safety).rectTransform.VBand(true, 0, 6);
            Ui.Label("Text", band, GameText.Format("entrega.milestones", string.Join(" · ", names)), Theme.MonoBold, 18, Theme.Safety)
                .Shrink().rectTransform.HBand(true, 0, 40, 22, 16);
            band.localScale = Vector3.one * 0.9f;
            Tween.Scale(band, 1f, 0.35f, Ease.OutBack, 1.6f);
            Fx.Glow(band, 1.7f);
            Tween.Run(band, 951, 0.01f, Ease.Linear, _ => { }, () => SynthAudioService.Instance.Play(Sfx.Milestone), 1.7f);
        }

        RectTransform Column(int i, string titleKey)
        {
            var col = Ui.Box("Column" + i, statement, Theme.PanelRaised).rectTransform;
            col.Place(new Vector2(0, 1), new Vector2(56 + i * (DeliveryColumn + DeliveryGap), -DeliveryTop), new Vector2(DeliveryColumn, DeliveryHeight));
            Ui.Label("Title", col, GameText.Get(titleKey), Theme.MonoBold, 16, Theme.Safety).rectTransform.HBand(true, 14, 22, 20, 20);
            return col;
        }

        static void ClientColumn(RectTransform col, ContractSettlement s)
        {
            var verdict = Ui.Label("Verdict", col, ContractDelivery.Verdict(s), Theme.BodyBold, 19, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            verdict.rectTransform.HBand(true, 44, 52, 20, 20);
            verdict.Shrink();
            float y = 104;
            foreach (var c in ContractDelivery.Comments(s))
            {
                var color = c.Score >= 4 ? Theme.Ok : c.Score == 3 ? Theme.Partial : Theme.Error;
                Ui.Label("Axis", col, c.Axis, Theme.BodyBold, 17, Theme.Text).rectTransform.HBand(true, y, 24, 20, 120);
                Ui.Label("Score", col, GameText.Format("entrega.score", c.Score), Theme.MonoBold, 17, color, TextAnchor.MiddleRight)
                    .rectTransform.HBand(true, y, 24, DeliveryColumn - 100, 20);
                var text = Ui.Label("Comment", col, c.Text, Theme.Body, 16, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
                text.rectTransform.HBand(true, y + 26, 54, 20, 20);
                text.Shrink();
                y += 88;
            }
        }

        static void ReceiptColumn(RectTransform col, ContractSettlement s)
        {
            var rows = new List<(string key, int amount, Color color, bool total)>
            {
                ("resultado.project.earned", s.earned, Theme.Text, false)
            };
            if (s.scopeAdded > 0) rows.Add(("resultado.project.scope_added", s.scopeAdded, Theme.TextMuted, false));
            if (s.deposit > 0) rows.Add(("resultado.project.deposit", s.deposit, Theme.TextMuted, false));
            if (s.milestonePaid > 0) rows.Add(("resultado.project.phase_already_paid", s.milestonePaid, Theme.TextMuted, false));
            if (s.performanceBonus > 0) rows.Add(("resultado.project.bonus", s.performanceBonus, Theme.Ok, false));
            if (s.fine > 0) rows.Add(("resultado.project.fine", -s.fine, Theme.Error, false));
            rows.Add((s.Payment < 0 ? "resultado.project.charged" : "resultado.project.received", s.Payment, s.Payment < 0 ? Theme.Error : Theme.Ok, false));
            rows.Add(("resultado.project.cost", -s.cost, Theme.Text, false));
            rows.Add(("resultado.project.profit", s.Profit, s.Profit < 0 ? Theme.Error : Theme.Ok, true));

            float y = 50;
            foreach (var row in rows)
            {
                if (row.total)
                {
                    Ui.Box("Rule", col, Theme.Rule).rectTransform.HBand(true, y + 4, 1, 20, 20);
                    y += 12;
                }
                Ui.Label("Item", col, GameText.Get(row.key), row.total ? Theme.BodyBold : Theme.Body, 16, Theme.Text, TextAnchor.UpperLeft, wrap: true)
                    .Shrink().rectTransform.HBand(true, y, 40, 20, 150);
                var amount = Ui.Label("Amount", col, Theme.Money(row.amount), Theme.MonoBold, 18, row.color, TextAnchor.UpperRight).Shrink();
                amount.rectTransform.HBand(true, y, 24, DeliveryColumn - 150, 20);
                // O resultado conta até o valor final, depois das estrelas.
                if (row.total) Tween.Count(amount, 0, row.amount, 1.0f, Theme.Money, 1.2f);
                y += 44;
            }
        }

        static void RetroColumn(RectTransform col, ContractSettlement s)
        {
            var retro = ContractDelivery.Retro(s);
            float y = 48;
            void Caption(string key)
            {
                Ui.Label("Caption", col, GameText.Get(key), Theme.MonoBold, 14, Theme.TextMuted).rectTransform.HBand(true, y, 20, 20, 20);
                y += 22;
            }
            void Line(string text, Color color, float height = 42)
            {
                var t = Ui.Label("Line", col, text, Theme.Body, 15, color, TextAnchor.UpperLeft, wrap: true);
                t.rectTransform.HBand(true, y, height, 20, 20);
                t.Shrink();
                y += height + 2;
            }

            Caption("entrega.retro.went");
            for (int i = 0; i < Mathf.Min(3, retro.Went.Count); i++) Line(retro.Went[i], Theme.Ok);
            y += 6;
            Caption("entrega.retro.improve");
            if (retro.Improve.Count == 0) Line(GameText.Get("entrega.retro.nothing"), Theme.Text);
            for (int i = 0; i < Mathf.Min(2, retro.Improve.Count); i++) Line(retro.Improve[i], Theme.Text, 60);
            y += 6;
            Line(retro.BoardErrors > 0 ? GameText.Plural("entrega.retro.board_errors", retro.BoardErrors) : GameText.Get("entrega.retro.no_board_errors"),
                retro.BoardErrors > 0 ? Theme.Partial : Theme.TextMuted);
            if (retro.Lesson != null) Line(GameText.Format("entrega.retro.lesson", retro.Concept, retro.Lesson), Theme.Text, Mathf.Max(42, DeliveryHeight - y - 12));
        }

        static string Signed(int value) => (value > 0 ? "+" : "") + Theme.Thousands(value);

        static string AchievementNames(IReadOnlyList<AchievementDef> unlocked)
        {
            var names = new List<string>();
            foreach (var a in unlocked) names.Add(a.Name.ToUpperInvariant());
            return string.Join(" · ", names);
        }

        void ShowToolsTab(bool on)
        {
            concepts.gameObject.SetActive(!on);
            toolsArea.gameObject.SetActive(on);
            conceptsTab.Label.color = on ? Theme.TextMuted : Theme.Safety;
            toolsTab.Label.color = on ? Theme.Safety : Theme.TextMuted;
        }

        /// <summary>
        /// Campanha (ADR-0056): o que cada ferramenta rendeu no projeto e, com a ferramenta comprada, o diagrama de
        /// fluxo cumulativo (CFD). Abre na aba de ferramentas quando elas fizeram diferença.
        /// </summary>
        public void ShowTools(GameResult r, bool flowDiagram)
        {
            if (officeResult) return;
            foreach (Transform c in toolsArea) Destroy(c.gameObject);
            conceptsTitle.text = "";
            conceptsTab.Rect.gameObject.SetActive(true);
            toolsTab.Rect.gameObject.SetActive(true);

            var report = Ui.Label("Report", toolsArea, ToolLines(r.Tools), Theme.Body, 19, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            report.lineSpacing = 1.35f;
            report.rectTransform.Place(new Vector2(0, 1), Vector2.zero, new Vector2(flowDiagram ? 470 : 1100, 320));
            if (flowDiagram) FlowChart.Build(toolsArea, r.Flow, r.FlowColumns, new Vector2(500, 0), new Vector2(668, 320));
            ShowToolsTab(false);
        }

        static string ToolLines(ToolReport t)
        {
            if (t.IsEmpty) return GameText.Get("resultado.result_overlay.color_959ca6_nenhuma_ferramenta_fez");

            var lines = new List<string>();
            if (t.BugsPrevented > 0) lines.Add(Line(t.BugsPrevented, t.BugsPrevented == 1 ? GameText.Get("resultado.result_overlay.bug_evitado") : GameText.Get("resultado.result_overlay.bugs_evitados"), GameText.Get("resultado.result_overlay.analise_estatica_pr_testes_e")));
            if (t.ReviewsPrevented > 0) lines.Add(Line(t.ReviewsPrevented, t.ReviewsPrevented == 1 ? GameText.Get("resultado.result_overlay.ajuste_do_cliente_evitado") : GameText.Get("resultado.result_overlay.ajustes_do_cliente_evitados"), GameText.Get("resultado.result_overlay.definicao_de_pronto_e_homologacao")));
            if (t.DelaysPrevented > 0) lines.Add(Line(t.DelaysPrevented, t.DelaysPrevented == 1 ? GameText.Get("resultado.result_overlay.etapa_que_nao_travou") : GameText.Get("resultado.result_overlay.etapas_que_nao_travaram"), GameText.Get("resultado.result_overlay.pipeline_de_ci_cd")));
            if (t.DiagnosedBugs > 0) lines.Add(Line(t.DiagnosedBugs, t.DiagnosedBugs == 1 ? GameText.Get("resultado.result_overlay.bug_ja_diagnosticado") : GameText.Get("resultado.result_overlay.bugs_ja_diagnosticados"), GameText.Get("resultado.result_overlay.monitoramento_o_conserto_pulou_os")));
            if (t.ExtraPoints > 0) lines.Add(Line(t.ExtraPoints, GameText.Get("resultado.result_overlay.pontos_de_trabalho_a_mais"), GameText.Get("resultado.result_overlay.testes_automatizados")));
            if (t.LostPoints > 0) lines.Add("<color=#E0533D><b>−" + t.LostPoints + GameText.Get("resultado.result_overlay.b_color_pontos_de_trabalho"));
            return string.Join("\n", lines);
        }

        static string Line(int n, string what, string source) =>
            "<color=#5FA777><b>" + n + ("</b></color>" + " ") + what + (" " + GameText.Get("resultado.result_overlay.color_959ca6") + " ") + source + "</color>";

        void BindMedals(GameResult r)
        {
            rewardLine.text = GameText.Get("resultado.result_overlay.bonus_color_f2b705_b") + Theme.Thousands(r.MedalBonus) + "</b></color>" +
                              ("  " + GameText.Get("resultado.result_overlay.ritmo_color_e9e6df_b")) + r.BestStreak + "</b></color>" +
                              ("  " + GameText.Get("resultado.result_overlay.organizados_color_e9e6df_b")) + r.OrganizedDays + "/" + r.DaysPlayed + "</b></color>" +
                              (r.Setbacks > 0 ? ("  " + GameText.Get("resultado.result_overlay.contratempos_color_e0533d_b")) + r.Setbacks + "</b></color>" : "") +
                              ("  " + GameText.Get("resultado.result_overlay.atrasos_color_e0533d_b")) + r.Delays + "</b></color>" +
                              ("  " + GameText.Get("resultado.result_overlay.bugs_color_e0533d_b")) + r.NewBugs + "</b></color>";
            medalsCaption.text = r.Reason == EndReason.AllDelivered
                ? (GameText.Get("resultado.result_overlay.medalhas_2") + " ") + r.MedalsEarned + "/" + r.Medals.Count
                : GameText.Get("resultado.result_overlay.medalhas_entregue_todos_os_cartoes");

            foreach (Transform c in medals) Destroy(c.gameObject);
            BuildMedalTiles(r, medals);
        }

        static void BuildMedalTiles(GameResult r, RectTransform area)
        {
            int n = r.Medals.Count;
            if (n == 0) return;
            const float gap = 12;
            float w = (1280 - 112 - gap * (n - 1)) / n;
            for (int i = 0; i < n; i++)
            {
                var m = r.Medals[i];
                var tile = Ui.Box("Medal" + i, area, m.Earned ? Theme.PanelRaised : Theme.Floor).rectTransform;
                tile.Place(new Vector2(0, 1), new Vector2(i * (w + gap), 0), new Vector2(w, 112));
                var band = Ui.Box("Band", tile, m.Earned ? Theme.Safety : Theme.Rule);
                band.rectTransform.HBand(true, 0, 4);
                var name = Ui.Label("Name", tile, m.Name.ToUpperInvariant(), Theme.Display, 20, m.Earned ? Theme.Text : Theme.TextMuted);
                name.rectTransform.HBand(true, 12, 28, 12, 6);
                var req = Ui.Label("Req", tile, m.Requirement, Theme.Body, 14, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
                req.rectTransform.HBand(true, 42, 40, 12, 8);
                req.lineSpacing = 0.95f;
                var bonus = Ui.Label("Bonus", tile, (m.Earned ? "+" : "") + m.Bonus + (" " + GameText.Get("resultado.result_overlay.pts")), Theme.MonoBold, 16, m.Earned ? Theme.Safety : Theme.Rule);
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
            if (t.Total == 0) return GameText.Get("resultado.result_overlay.nao_avaliado");
            var s = t.Correct + (t.Correct == 1 ? (" " + GameText.Get("resultado.result_overlay.acerto")) : (" " + GameText.Get("resultado.result_overlay.acertos")));
            if (t.Partial > 0) s += " · " + t.Partial + (t.Partial == 1 ? (" " + GameText.Get("resultado.result_overlay.parcial")) : (" " + GameText.Get("resultado.result_overlay.parciais")));
            s += " · " + t.Wrong + (t.Wrong == 1 ? (" " + GameText.Get("resultado.result_overlay.erro")) : (" " + GameText.Get("resultado.result_overlay.erros_2")));
            return s;
        }
    }
}
