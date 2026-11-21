using System.Collections;
using System.IO;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Raiz da cena 02_Game. Cria o GameState a partir do PhaseConfig, monta a UI em código
    /// e liga uma à outra apenas por eventos C# (a UI nunca altera o modelo diretamente).
    /// </summary>
    public class GameScreen : MonoBehaviour
    {
        [Tooltip("Fase usada quando a cena é aberta direto, sem passar pelo menu.")]
        public PhaseConfig defaultPhase;

        GameState state;
        IAudioService audioService;
        Hud hud;
        BoardView board;
        BottomBar bottom;
        BriefingOverlay briefing;
        ProjectMap map;
        DevMenu devMenu;
        EventOverlay eventOverlay;
        DialogueBox dialogue;
        TutorialRun tutorial;
        ResultOverlay result;
        string lastJson;
        System.Collections.Generic.List<AchievementDef> newAchievements;

        void Start()
        {
            audioService = SynthAudioService.Instance;
            Ui.EnsureEventSystem();

            // Campanha: o quadro do contrato volta como estava (ADR-0082), já com o crédito do banco (ADR-0025).
            var resumed = IsOfficeRun ? CompanyStore.Current.ResumeProject() : null;
            var def = resumed != null ? resumed.Def : CreateDefinition();
            state = resumed ?? new GameState(def);
            if (IsOfficeRun && state.Phase == GamePhase.BetweenPhases) state.OpenNextPhase();

            BuildUi();
            Wire();
            board.Bind(state);
            hud.Bind(state);
            briefing.Bind(def, state);
            if (def.progressiveContracts && state.HasMilestones && !def.sequentialDelivery)
                hud.EnableWeeklyMilestone(board.HighlightMilestone);
            else if (def.dependencyMap)
            {
                hud.EnableMap(() => map.Open(state));
                briefing.EnableMap(() => map.Open(state));
            }
            bool continuing = resumed != null && state.Phase != GamePhase.Briefing;
            if (continuing) briefing.Hide();
            else briefing.Show();
            RefreshChrome();
            if (continuing)
            {
                bottom.ShowFeedback(GameText.Get("quadro.game_screen.contrato"), Theme.Rule, GameText.Format("quadro.resume.title", CompanyStore.Current.Active.client),
                    GameText.Format(state.IsWeekly ? "quadro.week.resume" : "quadro.resume.body", Mathf.Min(state.Day, state.Def.totalDays)));
                if (state.PendingEvent != null) OnEventRaised(state.PendingEvent);
                if (state.CanAct) ShowBoardMentor();
                return;
            }
            if (Lesson != null)
            {
                StartTutorial();
                return;
            }
            if (IsOfficeRun)
                bottom.ShowFeedback(GameText.Get("quadro.game_screen.contrato"), Theme.Rule, (GameText.Get("quadro.game_screen.contrato_2") + " ") + CompanyStore.Current.Active.client,
                    GameText.Get("quadro.game_screen.entregue_tudo_no_prazo_para"));
            else if (state.HasTeam)
                bottom.ShowFeedback(GameText.Get("quadro.game_screen.equipe"), Theme.Rule, GameText.Get("quadro.game_screen.como_jogar_com_equipe"), GameText.Get("quadro.game_screen.cada_coluna_cabe_tantos_cartoes"));
            else
                bottom.ShowFeedback(GameText.Get("quadro.game_screen.pronto"), Theme.Rule, GameText.Get("quadro.game_screen.como_jogar"), GameText.Get("quadro.game_screen.arraste_um_cartao_do_backlog"));

            if (GameSession.AutoPlay || GameSession.AutoShotDir != null) StartCoroutine(AutoRun());
        }

        /// <summary>Contrato aceito no escritório (ADR-0043): o fim volta para o escritório com o acerto.</summary>
        static bool IsOfficeRun => GameSession.OfficeRun && CompanyStore.Current.HasActive;

        /// <summary>Lição do Tutorial em jogo (ADR-0028), ou null.</summary>
        static TutorialLesson Lesson => GameSession.OfficeRun ? null : TutorialContent.Lesson(GameSession.TutorialLesson);

        PhaseDefinition CreateDefinition()
        {
            if (IsOfficeRun) return CompanyStore.Current.CreateProject();
            if (Lesson != null) return Lesson.create();

            var phase = GameSession.SelectedPhase != null ? GameSession.SelectedPhase : defaultPhase;
            var baseDef = GameSession.TeamMode ? TeamContent.Create() : phase != null ? phase.CreateDefinition() : Phase1Content.Create();
            var def = Difficulties.Apply(baseDef, GameSession.SelectedDifficulty);
            // Validação em sala: mesma semente, mesma partida (ADR-0028), registrada no JSON da sessão.
            if (GameSession.FixedSeed > 0) def.seed = GameSession.FixedSeed;
            // Partida rápida com equipe: a escala é do jogador (ADR-0068); a automação é melhoria da campanha.
            if (def.team != null) def.team.automaticStaffing = false;
            return def;
        }

        // ---- Tutorial (ADR-0028, ADR-0038) ---------------------------------------------------

        void StartTutorial()
        {
            briefing.Hide();
            tutorial = new TutorialRun(Lesson, state);
            tutorial.StepStarted += ShowMentor;
            tutorial.Completed += OnLessonCompleted;
            state.Begin();
            ShowMentor(tutorial.Current);
        }

        void ShowMentor(TutorialStep step) => dialogue.Mentor(step, () => tutorial.Continue());

        void OnLessonCompleted()
        {
            int index = GameSession.TutorialLesson;
            TutorialStore.MarkDone(index);
            bool hasNext = TutorialContent.Lesson(index + 1) != null;
            string[] lines = hasNext
                ? new[] { GameText.Get("quadro.game_screen.licao_concluida_quando_quiser_seguimos") }
                : new[] { GameText.Get("quadro.game_screen.tutorial_concluido_agora_e_com") };
            dialogue.Say(Speakers.Mentor, Crew.MentorHead(), true, lines, null, () =>
            {
                if (!hasNext)
                {
                    GoToMainMenu();
                    return;
                }
                GameSession.TutorialLesson = index + 1;
                SceneManager.LoadScene(GameSession.GameScene);
            });
        }

        void BuildUi()
        {
            var canvas = Ui.CreateCanvas("GameCanvas");
            var root = (RectTransform)canvas.transform;

            var floor = Ui.Box("Floor", root, Theme.Floor);
            floor.rectTransform.Fill();
            var grid = Ui.Rect("Grid", root).gameObject.AddComponent<RawImage>();
            grid.texture = Sprites.GridTexture;
            grid.uvRect = new Rect(0, 0, Ui.RefWidth / 128f, Ui.RefHeight / 128f);
            grid.raycastTarget = false;
            grid.rectTransform.Fill();

            board = BoardView.Create(root, audioService);
            ((RectTransform)board.transform).Anchor(0, 0, 1, 1, Theme.Gutter, BottomBar.Height + Theme.Gap,
                Theme.Gutter, Hud.TopHeight + Hud.MetricsHeight + Theme.Gap +
                (state.Def.progressiveContracts && state.HasMilestones && !state.Def.sequentialDelivery ? Hud.MilestoneHeight : 0));

            hud = Hud.Create(root, OnHint, GoToMenu, IsOfficeRun ? CompanyStore.Current.Data.name.ToUpperInvariant() : GameText.Get("game.name"),
                GameSession.OfficeRun ? GameText.Get("quadro.game_screen.voltar_ao_escritorio") : GameText.Get("quadro.game_screen.voltar_ao_menu"));
            bottom = BottomBar.Create(root, OnEndDay);

            briefing = BriefingOverlay.Create(root, OnBegin);
            if (state.Def.dependencyMap) map = ProjectMap.Create(root);
            devMenu = DevMenu.Create(root, CloseDevMenu);
            devMenu.CoffeeInOffice = IsOfficeRun;
            devMenu.Hide();
            eventOverlay = EventOverlay.Create(root, OnOption, OnHint);
            eventOverlay.Hide();
            // Sobre a área de retorno da barra inferior: o ENCERRAR DIA continua livre à direita.
            dialogue = DialogueBox.Create(root, BottomBar.EndDayWidth + Theme.Gutter * 2, BottomBar.Height);
            dialogue.Hide();
            if (IsOfficeRun)
            {
                result = ResultOverlay.Create(root, GoToOffice, GoToMainMenu);
                result.UseOfficeActions();
            }
            else
                result = ResultOverlay.Create(root, Replay, GoToMenu);
            result.Hide();
        }

        void Wire()
        {
            bottom.BindStaffPrompt(board.RemoveSelectedAssignee, board.CancelStaffSelection);
            board.StaffPromptChanged += bottom.SetStaffPrompt;
            board.Feedback += (stamp, color, head, body) => bottom.ShowFeedback(stamp, color, head, body);
            board.DeveloperClicked += OpenDevMenu;
            state.Changed += RefreshChrome;
            state.MoveResolved += OnMoveResolved;
            state.WeekDependencyBlocked += OnWeekDependencyBlocked;
            state.EventRaised += OnEventRaised;
            state.EventResolved += OnEventResolved;
            state.DayEnded += OnDayEnded;
            state.ToolHelped += toolNotes.Add;
            state.HintShown += OnHintShown;
            state.Ended += OnEnded;
            state.LoanGranted += OnLoanGranted;
            state.MilestoneClosed += OnMilestoneClosed;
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
            bottom.ShowBatch(new System.Collections.Generic.List<Notice> { new Notice(GameText.Get("quadro.game_screen.marco"), m.Late && !state.Def.progressiveContracts ? Theme.Partial : Theme.Ok, head, body) });
            hud.Refresh();
        }

        void OnLoanGranted(int amount)
        {
            audioService.Play(Sfx.Event);
            bottom.ShowFeedback(GameText.Get("quadro.game_screen.banco"), Theme.Error, GameText.Get("quadro.game_screen.emprestimo_de_emergencia"),
                (GameText.Get("quadro.game_screen.o_caixa_zerou_e_o") + " ") + Theme.Money(amount) + (GameText.Get("quadro.game_screen.a_divida_agora_e") + " ") + Theme.Money(state.Credit.Debt) +
                (" " + GameText.Get("quadro.game_screen.e_cobra") + " ") + Theme.Money(state.Credit.DailyInterest) + (" " + GameText.Get("quadro.game_screen.de_juros_por_dia_ate")));
        }

        void OnDestroy()
        {
            tutorial?.Detach();
            if (state == null) return;
            state.Changed -= RefreshChrome;
            state.MoveResolved -= OnMoveResolved;
            state.WeekDependencyBlocked -= OnWeekDependencyBlocked;
            state.EventRaised -= OnEventRaised;
            state.EventResolved -= OnEventResolved;
            state.DayEnded -= OnDayEnded;
            state.HintShown -= OnHintShown;
            state.Ended -= OnEnded;
            state.LoanGranted -= OnLoanGranted;
        }

        void RefreshChrome()
        {
            if (state.IsWeekly) SaveBoard();
            if (state.Phase == GamePhase.PhaseAccepted && !briefing.gameObject.activeSelf)
                briefing.ShowAcceptedPhase(state);
            UpdateMusic();
            hud.Refresh();
            bottom.SetDayInfo(Mathf.Min(state.Day, state.Def.totalDays), state.DailyCost, state.CanAct, state.IsWeekly, state.IsFinalWeekDelivery);
        }

        // ---- Intenções do jogador ------------------------------------------------------------

        void OnBegin()
        {
            if (state.ConfirmPhaseDelivery())
            {
                GoToOffice();
                return;
            }
            briefing.Hide();
            state.Begin();
            ShowBoardMentor();
        }

        /// <summary>Téo no primeiro quadro da campanha (ADR-0072): explica o Kanban do projeto, uma vez por empresa.</summary>
        void ShowBoardMentor()
        {
            if (!IsOfficeRun || Lesson != null) return;

            var company = CompanyStore.Current;
            var topic = MentorGuide.Next(company, MentorPlace.Board);
            if (topic == null) return;

            // Tour guiado (ADR-0075) sobre o quadro: cada fala destaca a parte que explica.
            MentorTour.Run(board.transform.root, topic, () =>
            {
                company.MarkMentorSeen(topic.Id);
                // PULAR TOUR pula tudo o que estava na fila desta tela, e não só a apresentação aberta.
                if (MentorTour.LastSkipped) MentorGuide.SkipAll(company, MentorPlace.Board);
                CompanyStore.Save();
                if (!MentorTour.LastSkipped) ShowBoardMentor();
            });
        }

        void OnEndDay() => state.EndDay();

        // ---- Perfil da pessoa (ADR-0063) ----------------------------------------------------------

        void OpenDevMenu(Developer dev)
        {
            audioService.Play(Sfx.Pick);
            devMenu.ShowFor(state, dev);
        }

        void CloseDevMenu()
        {
            devMenu.Hide();
            RefreshChrome();
        }

        void OnOption(int index) => state.ChooseOption(index);

        void OnHint()
        {
            if (state.Phase == GamePhase.Playing || state.Phase == GamePhase.Event) state.RequestHint();
        }

        void Replay()
        {
            result.Hide();
            state.Reset();
            board.Bind(state);
            hud.Bind(state);
            briefing.Bind(state.Def);
            briefing.Show();
            bottom.ShowFeedback(GameText.Get("quadro.game_screen.pronto"), Theme.Rule, GameText.Get("quadro.game_screen.nova_tentativa"), GameText.Get("quadro.game_screen.o_mesmo_projeto_do_zero"));
            RefreshChrome();
        }

        /// <summary>Botão MENU do topo: no contrato do escritório volta ao escritório (o contrato continua aberto).</summary>
        void GoToMenu()
        {
            if (GameSession.OfficeRun) GoToOffice();
            else GoToMainMenu();
        }

        void GoToOffice()
        {
            SaveBoard();
            SceneManager.LoadScene(GameSession.OfficeScene);
        }

        /// <summary>Guarda o andamento do contrato (ADR-0082): o diário de jogadas vai para o save da empresa.</summary>
        void SaveBoard()
        {
            if (!IsOfficeRun || state == null) return;
            CompanyStore.Current.SaveBoard(state);
            CompanyStore.Save();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused) SaveBoard();
        }

        void OnApplicationQuit() => SaveBoard();

        void GoToMainMenu()
        {
            GameSession.OfficeRun = false;
            GameSession.TutorialLesson = -1;
            SceneManager.LoadScene(GameSession.MenuScene);
        }

        // ---- Reações ao modelo ----------------------------------------------------------------

        /// <summary>Frases das ferramentas que ajudaram desde o último retorno (ADR-0056), em verde no fim do texto.</summary>
        readonly System.Collections.Generic.List<string> toolNotes = new System.Collections.Generic.List<string>();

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
                bottom.ShowFeedback(GameText.Get("quadro.flow.moved"), Theme.Steel, c.Title, c.Explanation);
                return;
            }
            if (c.Ok)
            {
                string body = c.Explanation;
                if (o.Delivered && o.Card.Def.rework)
                    body += (" " + GameText.Get("quadro.game_screen.consertar_bug_e_retrabalho_e"));
                else if (o.Delivered)
                    body += (" " + GameText.Get("quadro.game_screen.tempo_de_ciclo") + " ") + o.Card.CycleTime + (" " + GameText.Get("quadro.game_screen.dia")) + (o.Card.CycleTime > 1 ? "s" : "") +
                            (o.FastCycle ? (" " + GameText.Get("quadro.game_screen.dentro_da_meta_bonus")) : (" " + GameText.Get("quadro.game_screen.acima_da_meta_de") + " ") + state.Def.targetCycleTime + ").");
                string header = Concepts.Name(c.Concept).ToUpperInvariant() + " · " + c.Title.ToUpperInvariant() + "   +" + o.ScoreDelta;
                if (o.StreakBonus > 0) header += ("   " + GameText.Get("quadro.game_screen.ritmo") + " ") + o.Streak + " (+" + o.StreakBonus + ")";
                var batch = new System.Collections.Generic.List<Notice> { new Notice(GameText.Get("quadro.game_screen.acerto"), Theme.Ok, header, body + ToolNotes()) };
                if (o.Delivered) audioService.Play(Sfx.Deliver);
                if (o.NewBug != null)
                {
                    audioService.Play(Sfx.Bug);
                    batch.Add(new Notice(GameText.Get("quadro.game_screen.bug"), Theme.Error, (GameText.Get("quadro.game_screen.bug_na_entrega") + " ") + o.Card.Id,
                        o.Card.Id + (" " + GameText.Get("quadro.game_screen.foi_entregue_mas_gerou") + " ") + o.NewBug.Id + GameText.Get("quadro.game_screen.o_bug_entrou_no_topo") + WorkersText(o.Card)));
                }
                bottom.ShowBatch(batch);
            }
            else
            {
                bottom.ShowFeedback(GameText.Get("quadro.game_screen.erro"), Theme.Error,
                    Concepts.Name(c.Concept).ToUpperInvariant() + " · " + c.Title.ToUpperInvariant() + "   " + o.ScoreDelta + (" " + GameText.Get("quadro.game_screen.pts") + " ") + Theme.Money(o.BudgetDelta),
                    c.Explanation, shake: true);
            }
        }

        /// <summary>Quem fez o cartão que voltou como bug fica menos feliz (ADR-0063).</summary>
        string WorkersText(Card card)
        {
            if (!state.HasTeam || card.WorkedBy.Count == 0) return "";

            var names = new System.Collections.Generic.List<string>();
            foreach (var id in card.WorkedBy)
            {
                var d = state.Team.Find(id);
                if (d != null) names.Add(d.Name);
            }
            return (" " + GameText.Get("quadro.game_screen.a_moral_de") + " ") + string.Join(" e ", names) + (" " + GameText.Get("quadro.game_screen.caiu") + " ") + -MoraleDeltas.NewBug + ".";
        }

        /// <summary>O evento é a única janela sobre o quadro (ADR-0063).</summary>
        void OnEventRaised(ActiveEvent ev)
        {
            audioService.Play(Sfx.Event);
            eventOverlay.ShowFor(ev, state.Seed, state.Day);
        }

        void OnEventResolved(EventResolution r)
        {
            eventOverlay.Hide();
            var o = r.Option;
            audioService.Play(o.outcome == OutcomeKind.Wrong ? Sfx.Error : Sfx.Drop);
            string delta = (o.scoreDelta >= 0 ? "+" : "") + o.scoreDelta + (" " + GameText.Get("quadro.game_screen.pts_2")) + (o.budgetDelta != 0 ? " · " + Theme.Money(o.budgetDelta) : "");
            bottom.ShowFeedback(Theme.OutcomeLabel(o.outcome), Theme.OutcomeColor(o.outcome),
                Concepts.Name(r.Event.Def.concept).ToUpperInvariant() + " · " + o.label.ToUpperInvariant() + "   " + delta,
                r.Explanation, shake: o.outcome == OutcomeKind.Wrong);
        }

        /// <summary>Fim do dia (ADR-0063): sem janela; o resumo e cada acontecimento viram avisos na barra de baixo.</summary>
        void OnDayEnded(DayReport report)
        {
            SaveBoard();
            audioService.Play(Sfx.Day);
            hud.PulseDay();
            var batch = new System.Collections.Generic.List<Notice> { DayNotice(report) };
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
            if (report.Setbacks.Count > 0 || report.Delayed.Count > 0 || report.Absent.Count > 0) audioService.Play(Sfx.Error);
            bottom.ShowBatch(batch);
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
            lastJson = SessionExporter.Save(state, mode);
            // A demonstração automática não entra no histórico de quem joga.
            bool isDemo = GameSession.AutoPlay || GameSession.AutoShotDir != null;
            if (IsOfficeRun) SettleContract(r);
            newAchievements = isDemo ? null : ProgressStore.RecordMatch(r, mode);
            StartCoroutine(ShowResultSoon(r));
        }

        void SettleContract(GameResult r)
        {
            var company = CompanyStore.Current;
            var s = company.Settle(r, state.Credit);
            CompanyStore.Save();
            string body = (s.completed ? (GameText.Get("quadro.game_screen.entregue_o_cliente_pagou_o") + " ") : (GameText.Get("quadro.game_screen.nao_concluido_a_empresa_recebeu") + " ") + Theme.Money(s.fine) + (GameText.Get("quadro.game_screen.no_caixa_entraram") + " ")) +
                          Theme.Money(s.Payment) + (GameText.Get("quadro.game_screen.receita") + " ") + Theme.Money(s.Net) + (" " + GameText.Get("quadro.game_screen.custo_do_projeto") + " ") + Theme.Money(s.cost) + (" " + GameText.Get("quadro.game_screen.lucro") + " ") + Theme.Money(s.Profit) + "." +
                          (s.repaid > 0 ? (" " + GameText.Get("quadro.game_screen.metade_do_lucro") + " ") + Theme.Money(s.repaid) + GameText.Get("quadro.game_screen.foi_para_a_divida") : "") +
                          (company.IsBankrupt ? (" " + GameText.Get("quadro.game_screen.sem_caixa_e_sem_credito")) : "");
            bottom.ShowFeedback(GameText.Get("quadro.game_screen.contrato"), s.completed ? Theme.Ok : Theme.Error, (GameText.Get("quadro.game_screen.acerto_2") + " ") + s.client, body);
        }

        IEnumerator ShowResultSoon(GameResult r)
        {
            MusicPlayer.Play(Track.None);
            yield return new WaitForSeconds(0.7f);
            audioService.Play(r.Reason == EndReason.AllDelivered ? Sfx.Win : Sfx.Lose);
            result.Bind(r, lastJson, newAchievements);
            result.ShowAiBugs(state.AiBugs);
            if (r.Weekly) result.ShowTools(r, state.Def.flowDiagram);
        }

        // ---- Trilha (ADR-0054) ------------------------------------------------------------------

        /// <summary>Quadro com a trilha de foco; perto do fim do prazo, a de tensão; no resultado, silêncio para o jingle.</summary>
        void UpdateMusic()
        {
            if (state.Phase == GamePhase.Result) MusicPlayer.Play(Track.None);
            else MusicPlayer.Play(IsTense(state.Day, state.Def.totalDays) ? Track.Tension : Track.Board);
        }

        /// <summary>Faltam 3 dias ou menos, ou um quinto do prazo, o que for maior.</summary>
        public static bool IsTense(int day, int totalDays) => totalDays - day < Mathf.Max(3, totalDays / 5);

        // ---- Verificação do build: -autoplay / -autoshot <pasta> ---------------------------

        IEnumerator AutoRun()
        {
            var dir = GameSession.AutoShotDir;
            yield return new WaitForSeconds(0.8f);
            yield return Shot(dir, "02_briefing");
            OnBegin();
            if (GameSession.HasArg("-dragtest")) yield return DragTest();
            bool shotEvent = false, shotError = false, shotBoard = false;
            int steps = 0;
            while (state.Phase != GamePhase.Result && steps < 600)
            {
                if (state.Phase == GamePhase.Event && !shotEvent)
                {
                    yield return new WaitForSeconds(0.6f);
                    yield return Shot(dir, "05_evento");
                    shotEvent = true;
                    state.RequestHint();
                    yield return new WaitForSeconds(0.4f);
                    yield return Shot(dir, "06_dica");
                }
                if (steps == 14 && !shotError)
                {
                    // Erro proposital para registrar o feedback: pular etapa a partir do Backlog.
                    var first = state.Board.Columns[0].Cards.Count > 0 ? state.Board.Columns[0].Cards[0] : null;
                    if (first != null) state.TryMove(first.Id, 2);
                    yield return new WaitForSeconds(0.7f);
                    yield return Shot(dir, "04_erro");
                    shotError = true;
                }
                if (steps == 30 && !shotBoard)
                {
                    yield return new WaitForSeconds(0.5f);
                    yield return Shot(dir, "03_quadro");
                    shotBoard = true;
                }
                AutoPlayer.Step(state);
                steps++;
                yield return new WaitForSeconds(dir != null ? 0.05f : 0.12f);
            }
            yield return new WaitForSeconds(2.6f);
            yield return Shot(dir, "07_resultado");
            if (dir != null)
            {
                Debug.Log("[autoshot] fim: " + state.EndReason + " score=" + state.Score + " json=" + lastJson);
                Application.Quit();
            }
        }

        /// <summary>-dragtest: exercita o arrasto (handlers do cartão e encaixe por coluna) com posições de tela.</summary>
        IEnumerator DragTest()
        {
            var card = state.Board.Columns[0].Cards[0];
            yield return Drag(card.Id, 2);
            Debug.Log("[dragtest] Backlog -> Desenv.: coluna=" + card.ColumnIndex + " erros=" + state.Log.Errors);
            yield return Drag(card.Id, 1);
            Debug.Log("[dragtest] Backlog -> A Fazer: coluna=" + card.ColumnIndex + " erros=" + state.Log.Errors);
            yield return new WaitForSeconds(0.4f);
            yield return Shot(GameSession.AutoShotDir, "08_arrasto");
        }

        IEnumerator Drag(string cardId, int column)
        {
            var view = board.ViewOf(cardId);
            var target = board.ColumnRect(column);
            Vector2 from = RectTransformUtility.WorldToScreenPoint(null, view.Rect.TransformPoint(view.Rect.rect.center));
            Vector2 to = RectTransformUtility.WorldToScreenPoint(null, target.TransformPoint(target.rect.center));
            var e = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) { position = from, pressPosition = from };
            view.OnBeginDrag(e);
            for (int i = 1; i <= 12; i++)
            {
                e.position = Vector2.Lerp(from, to, i / 12f);
                view.OnDrag(e);
                yield return null;
            }
            view.OnEndDrag(e);
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator Shot(string dir, string name)
        {
            if (dir == null) yield break;
            yield return new WaitForEndOfFrame();
            Directory.CreateDirectory(dir);
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, name + ".png"));
            yield return null;
            yield return null;
        }
    }
}
