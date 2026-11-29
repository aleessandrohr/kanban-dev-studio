using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;

namespace KanbanFactory.UI
{
    public partial class GameScreen
    {
        // ---- Reações ao modelo ----------------------------------------------------------------

        /// <summary>Frases das ferramentas que ajudaram desde o último retorno (ADR-0056), em verde no fim do texto.</summary>
        readonly List<string> toolNotes = new List<string>();

        string ToolNotes()
        {
            if (toolNotes.Count == 0) return "";

            string s = (" " + GameText.Get("quadro.game_screen.color_5fa777_b")) + string.Join(" ", toolNotes) + "</b></color>";
            toolNotes.Clear();
            return s;
        }

        void OnWeekDependencyBlocked(Card card, Card prerequisite, int penalty)
        {
            string heading = GameText.Get("quadro.flow.week_blocked") + (penalty == 0 ? "" : GameText.Format("quadro.flow.week_penalty", penalty));
            bottom.ShowFeedback(GameText.Get("quadro.game_screen.erro"), Theme.Error, heading,
                GameText.Format("quadro.flow.week_dependency", card.Title, prerequisite.Title, prerequisite.Id), shake: true);
        }

        void OnMoveResolved(MoveOutcome o)
        {
            var c = o.Check;
            if (c.Ok && state.Def.weeklyFlow && o.ScoreDelta == 0 && !o.Delivered)
            {
                bottom.ShowFeedback(GameText.Get("quadro.flow.moved"), Theme.Steel, c.Title, c.Explanation + LessonOnce(c.Concept));
                return;
            }
            if (c.Ok)
            {
                string body = c.Explanation + LessonOnce(c.Concept);
                if (o.Delivered && o.Card.Def.rework)
                    body += (" " + GameText.Get("quadro.game_screen.consertar_bug_e_retrabalho_e"));
                else if (o.Delivered && !state.Def.projectResults)
                    body += (" " + GameText.Get("quadro.game_screen.tempo_de_ciclo") + " ") + o.Card.CycleTime + (" " + GameText.Get("quadro.game_screen.dia")) + (o.Card.CycleTime > 1 ? "s" : "") +
                            (o.FastCycle ? (" " + GameText.Get("quadro.game_screen.dentro_da_meta_bonus")) : (" " + GameText.Get("quadro.game_screen.acima_da_meta_de") + " ") + state.Def.targetCycleTime + ").");
                // ADR-0106: na campanha a pontuação fica por dentro; a faixa diz o que aconteceu e o princípio.
                bool campaign = state.Def.tradeOffEvents;
                string header = Concepts.Name(c.Concept).ToUpperInvariant() + " · " + c.Title.ToUpperInvariant() + (campaign ? "" : "   +" + o.ScoreDelta);
                if (o.StreakBonus > 0 && !campaign) header += ("   " + GameText.Get("quadro.game_screen.ritmo") + " ") + o.Streak + " (+" + o.StreakBonus + ")";
                string stamp = !campaign ? GameText.Get("quadro.game_screen.acerto") : GameText.Get(o.Delivered ? "quadro.flow.delivered_stamp" : "quadro.flow.moved");
                var batch = new List<Notice> { new Notice(stamp, Theme.Ok, header, body + ToolNotes()) };
                if (o.Delivered) audioService.Play(Sfx.Deliver);
                if (o.NewBug != null)
                {
                    audioService.Play(Sfx.Bug);
                    string details = o.Card.Id + (" " + GameText.Get("quadro.game_screen.foi_entregue_mas_gerou") + " ") +
                        o.NewBug.Id + GameText.Get("quadro.game_screen.o_bug_entrou_no_topo");
                    details += string.IsNullOrEmpty(o.NewBug.BugFeedback) ? WorkersText(o.Card) : " " + o.NewBug.BugFeedback;
                    batch.Add(new Notice(GameText.Get("quadro.game_screen.bug"), Theme.Error, (GameText.Get("quadro.game_screen.bug_na_entrega") + " ") + o.Card.Id,
                        details));
                }
                bottom.ShowBatch(batch);
            }
            else
            {
                bool campaignError = state.Def.tradeOffEvents;
                bottom.ShowFeedback(GameText.Get("quadro.game_screen.erro"), Theme.Error,
                    Concepts.Name(c.Concept).ToUpperInvariant() + " · " + c.Title.ToUpperInvariant()
                        + (campaignError ? "" : "   " + o.ScoreDelta + (" " + GameText.Get("quadro.game_screen.pts") + " ") + Theme.Money(o.BudgetDelta)),
                    c.Explanation, shake: true);
            }
        }

        readonly HashSet<Concept> lessonsShown = new HashSet<Concept>();

        /// <summary>
        /// Campanha (ADR-0106): na primeira jogada de cada conceito no contrato, a faixa termina com o princípio de Kanban
        /// em uma frase. Depois só diz o que aconteceu, para não repetir a lição a cada cartão.
        /// </summary>
        string LessonOnce(Concept concept)
        {
            if (!state.Def.tradeOffEvents || !lessonsShown.Add(concept)) return "";
            return " " + GameText.Format("quadro.lesson.line", Concepts.Lesson(concept));
        }

        /// <summary>Quem fez o cartão que voltou como bug, para o jogador ligar o bug ao nível de cada um.</summary>
        string WorkersText(Card card)
        {
            if (!state.HasTeam || card.WorkedBy.Count == 0) return "";

            var names = new List<string>();
            foreach (var id in card.WorkedBy)
            {
                var d = state.Team.Find(id);
                if (d != null) names.Add(d.Name);
            }
            return " " + GameText.Format("quadro.game_screen.who_did", string.Join(" e ", names));
        }

        /// <summary>O evento é a única janela sobre o quadro (ADR-0063).</summary>
        void OnEventRaised(ActiveEvent ev)
        {
            audioService.Play(Sfx.Event);
            eventOverlay.ShowFor(ev, state.Seed, state.Day, state.IsWeekly, state.Def.tradeOffEvents);
        }

        void OnEventResolved(EventResolution r)
        {
            eventOverlay.Hide();
            var o = r.Option;
            if (state.Def.tradeOffEvents)
            {
                // ADR-0106: na campanha a escolha é uma troca, sem acerto nem erro. A faixa diz o que custou e por quê.
                audioService.Play(Sfx.Drop);
                bottom.ShowFeedback(GameText.Get("eventos.event_overlay.decisao"), Theme.Safety,
                    Concepts.Name(r.Event.Def.concept).ToUpperInvariant() + " · " + o.label.ToUpperInvariant() + "   " + EventDetails.Costs(o), r.Explanation);
                return;
            }
            audioService.Play(o.outcome == OutcomeKind.Wrong ? Sfx.Error : Sfx.Drop);
            string delta = (o.scoreDelta >= 0 ? "+" : "") + o.scoreDelta + (" " + GameText.Get("quadro.game_screen.pts_2")) + (o.budgetDelta != 0 ? " · " + Theme.Money(o.budgetDelta) : "");
            bottom.ShowFeedback(Theme.OutcomeLabel(o.outcome), Theme.OutcomeColor(o.outcome),
                Concepts.Name(r.Event.Def.concept).ToUpperInvariant() + " · " + o.label.ToUpperInvariant() + "   " + delta,
                r.Explanation, shake: o.outcome == OutcomeKind.Wrong);
        }

        /// <summary>Fim do dia (ADR-0063): sem janela; o resumo e cada acontecimento viram avisos na barra de baixo.</summary>
        void OnDayEnded(DayReport report)
        {
            // A campanha semanal grava em Changed após concluir riscos, eventos e avanço do calendário.
            if (!state.IsWeekly) SaveBoard();
            audioService.Play(Sfx.Day);
            hud.PulseDay();
            var batch = new List<Notice> { DayNotice(report) };
            foreach (var card in report.PartialWork)
            {
                var col = state.Board.Columns[card.ColumnIndex];
                if (col.WorkStage < 0) continue;
                int total = state.WorkPointsTotal(card, col.WorkStage);
                int done = total - state.WorkPointsRemaining(card, col.WorkStage);
                batch.Add(new Notice(GameText.Get("quadro.week.progress_stamp"), Theme.Steel, card.Title,
                    GameText.Format("quadro.week.progress_card", col.Title, done, total)));
            }
            batch.AddRange(DayNotices.Build(state, report));
            // ADR-0106: falas da equipe e do cliente que nasceram do quadro, na voz de quem fala.
            foreach (var voice in report.Voices)
                batch.Add(new Notice(voice.Speaker.ToUpperInvariant(), Theme.Partial, voice.Title, voice.Text));
            if (report.Setbacks.Count > 0 || report.Delayed.Count > 0 || report.Absent.Count > 0) audioService.Play(Sfx.Error);
            // Sem banco (beta.76): o caixa pode ficar negativo no projeto, mas fechar o contrato assim é falência.
            if (state.UsesCompanyCash && state.Budget < 0 && !warnedNegativeCash)
            {
                warnedNegativeCash = true;
                audioService.Play(Sfx.Event);
                batch.Add(new Notice(GameText.Get("quadro.cash.negative_stamp"), Theme.Error, GameText.Get("quadro.cash.negative_title"),
                    GameText.Format("quadro.cash.negative_body", Theme.Money(state.Budget))));
            }
            var boardTip = BoardTipNotice();
            if (boardTip != null) batch.Add(boardTip);
            bottom.ShowBatch(batch);
        }

        /// <summary>A próxima dica de mecânica ainda não vista (ADR-0106), já marcada como vista; null se não houver.</summary>
        Notice BoardTipNotice()
        {
            if (!IsOfficeRun || Lesson != null || MentorTour.IsRunning) return null;
            var company = CompanyStore.Current;
            var tip = CampaignTips.Next(company, MentorPlace.Board, state);
            if (tip == null) return null;
            company.MarkMentorSeen(tip.Id);
            CompanyStore.Save();
            return new Notice(GameText.Get("quadro.tip.stamp"), Theme.Steel, tip.Title, tip.Text(company));
        }

        Notice DayNotice(DayReport report)
        {
            if (state.IsWeekly)
                return new Notice(GameText.Format("quadro.week.report_stamp", report.Day),
                    report.Organized ? Theme.Ok : Theme.Rule,
                    GameText.Format("quadro.week.report_cost", Theme.Money(report.Cost)),
                    (state.Def.weeklyPlanning
                        ? GameText.Format("quadro.week.report_plan", report.Finished.Count, report.PartialWork.Count, report.Waiting.Count)
                        : GameText.Format("quadro.week.report_body", report.Progressed, report.Finished.Count, report.Waiting.Count)) + ToolNotes());

            string text = report.Progressed + report.Delayed.Count == 0
                ? GameText.Get("quadro.game_screen.ninguem_trabalhou_porque_nao_havia")
                : report.Finished.Count == 0
                    ? report.Delayed.Count > 0 && report.Progressed == 0
                        ? GameText.Get("quadro.game_screen.a_equipe_trabalhou_mas_nenhuma")
                        : (report.Progressed == 1 ? GameText.Get("quadro.game_screen.n1_dia_de_trabalho_avancou") : report.Progressed + (" " + GameText.Get("quadro.game_screen.dias_de_trabalho_avancaram"))) + (" " + GameText.Get("quadro.game_screen.nos_cartoes_em_andamento"))
                    : (report.Finished.Count == 1 ? GameText.Get("quadro.game_screen.n1_cartao_terminou_a_etapa") : report.Finished.Count + (" " + GameText.Get("quadro.game_screen.cartoes_terminaram_a_etapa_e"))) + (" " + GameText.Get("quadro.game_screen.para_puxar_borda_verde"));
            string stamp = (GameText.Get(state.IsWeekly ? "quadro.week.label" : "quadro.game_screen.dia_2") + " ") + report.Day.ToString("00");
            if (report.Organized)
                return new Notice(stamp, Theme.Ok, GameText.Get("quadro.game_screen.dia_organizado") + report.Bonus + (" " + GameText.Get("quadro.game_screen.custo") + " ") + Theme.Money(report.Cost), text + (" " + GameText.Get("quadro.game_screen.nenhum_erro_e_nenhum_cartao")) + ToolNotes());

            if (report.Waiting.Count > 0)
                text = report.Waiting[0].Id + (" " + GameText.Get("quadro.game_screen.ja_estava_pronto_e_ficou"));
            else if (report.Errors > 0)
                text += (" " + GameText.Get("quadro.game_screen.como_houve_erro_hoje_o"));
            return new Notice(stamp, Theme.Rule, (GameText.Get("quadro.game_screen.dia_encerrado_custo") + " ") + Theme.Money(report.Cost), text + ToolNotes());
        }

        void OnHintShown(string hint)
        {
            audioService.Play(Sfx.Hint);
            if (state.Phase == GamePhase.Event && eventOverlay.gameObject.activeSelf)
            {
                eventOverlay.ShowHint(hint);
                return;
            }
            bottom.ShowFeedback(GameText.Get("quadro.game_screen.dica"), Theme.Safety, (GameText.Get("quadro.game_screen.dica") + " ") + state.HintsUsed + (" " + GameText.Get("quadro.game_screen.o_uso_e_contado_no")), hint);
        }

        void OnEnded(GameResult r)
        {
            // No Tutorial quem fecha a lição é o mentor; a partida guiada não entra no histórico.
            if (Lesson != null) return;

            string mode = IsOfficeRun ? ProgressStore.OfficeMode : state.HasTeam ? ProgressStore.TeamMode : ProgressStore.ClassicMode;
            bool isScenario = IsOfficeRun && CompanyStore.IsScenario;
            lastJson = isScenario ? null : SessionExporter.Save(state, mode);
            // A demonstração automática não entra no histórico de quem joga.
            bool isDemo = GameSession.AutoPlay || GameSession.AutoShotDir != null;
            if (IsOfficeRun)
            {
                settlement = CompanyStore.Current.Settle(r);
                CompanyStore.Save();
            }
            newAchievements = isDemo || isScenario ? null : ProgressStore.RecordMatch(r, mode);
            StartCoroutine(ShowResultSoon(r));
        }

        IEnumerator ShowResultSoon(GameResult r)
        {
            MusicPlayer.Play(Track.None);
            yield return new WaitForSeconds(0.7f);
            audioService.Play(r.Reason == EndReason.AllDelivered ? Sfx.Win : Sfx.Lose);
            result.Bind(r, newAchievements, settlement);
            if (state.Def.flowDiagram || !r.Tools.IsEmpty) result.ShowTools(r, state.Def.flowDiagram);
            // ADR-0106, etapa 7: depois do jingle, a trilha da entrega quando o cliente recebeu tudo.
            if (r.Reason == EndReason.AllDelivered)
            {
                yield return new WaitForSeconds(1.4f);
                MusicPlayer.Play(Track.Delivery);
            }
        }

        /// <summary>Marco fechado (ADR-0076): o aviso diz quanto o cliente pagou e se foi no prazo.</summary>
        void OnMilestoneClosed(MilestoneState m)
        {
            audioService.Play(Sfx.Purchase);
            string head = (GameText.Get("quadro.game_screen.marco") + " ") + m.Def.index + " · " + m.Def.name.ToUpperInvariant() + (" " + GameText.Get("quadro.game_screen.entregue"));
            string body = m.Late
                ? (GameText.Get("quadro.game_screen.fechou_depois_do_dia") + " ") + m.Def.dueDay.ToString("00") + (GameText.Get("quadro.game_screen.o_cliente_pagou") + " ") + MilestoneRules.LatePercent + (GameText.Get("quadro.game_screen.da_parcela") + " ") + Theme.Money(m.Paid) + (" " + GameText.Get("quadro.game_screen.no_caixa_agora"))
                : (GameText.Get("quadro.game_screen.no_prazo_o_cliente_pagou") + " ") + Theme.Money(m.Paid) + (" " + GameText.Get("quadro.game_screen.no_caixa_agora_o_sinal"));
            if (state.Def.progressiveContracts)
            {
                head = m.Def.name;
                body = GameText.Format("quadro.week.milestone_received", m.Def.name, Theme.Money(m.Paid));
            }
            string stamp = GameText.Get(state.Def.sequentialDelivery ? "quadro.phase.caption" : "quadro.game_screen.marco");
            bottom.ShowBatch(new List<Notice> { new Notice(stamp, m.Late && !state.Def.progressiveContracts ? Theme.Partial : Theme.Ok, head, body) });
            Fx.Coins(board.ColumnRect(state.Board.DoneColumn.Index), hud.BudgetRect, 8);
            hud.Refresh();
        }
    }
}
