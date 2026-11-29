using System.Collections;
using System.Collections.Generic;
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
    public partial class GameScreen : MonoBehaviour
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
        DeadlineOverlay deadlineOverlay;
        DialogueBox dialogue;
        TutorialRun tutorial;
        ResultOverlay result;
        string lastJson;
        ContractSettlement settlement;
        /// <summary>O aviso de caixa negativo aparece uma vez por contrato aberto na tela.</summary>
        bool warnedNegativeCash;
        bool showingPhaseResult;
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
            else if (!IsOfficeRun && def.dependencyMap)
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
                    GameText.Format(state.IsWeekly ? "quadro.week.resume" : "quadro.resume.body", Mathf.Min(state.Day, state.FinalDeadline)));
                if (state.PendingEvent != null) OnEventRaised(state.PendingEvent);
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

            bottom = BottomBar.Create(root, () => state.EndDay());
            board = BoardView.Create(root, audioService, bottom);
            ((RectTransform)board.transform).Anchor(0, 0, 1, 1, Theme.Gutter, BottomBar.Height + Theme.Gap,
                Theme.Gutter, Hud.TopHeight + Hud.MetricsHeight + Theme.Gap +
                (state.Def.progressiveContracts && state.HasMilestones && !state.Def.sequentialDelivery ? Hud.MilestoneHeight : 0));

            hud = Hud.Create(root, OnHint, GoToMenu, IsOfficeRun ? CompanyStore.Current.Data.name.ToUpperInvariant() : GameText.Get("game.name"),
                GameSession.OfficeRun ? GameText.Get("quadro.game_screen.voltar_ao_escritorio") : GameText.Get("quadro.game_screen.voltar_ao_menu"));

            bottom.transform.SetAsLastSibling();

            briefing = BriefingOverlay.Create(root, OnBegin);
            if (!IsOfficeRun && state.Def.dependencyMap) map = ProjectMap.Create(root);
            devMenu = DevMenu.Create(root, state.UsesWeeklyAvailability, CloseDevMenu);
            devMenu.Hide();
            eventOverlay = EventOverlay.Create(root, index => state.ChooseOption(index), OnHint);
            eventOverlay.Hide();
            if (IsOfficeRun) deadlineOverlay = DeadlineOverlay.Create(root, accept => state.ResolveDeadline(accept));
            // Sobre a área de retorno da barra inferior: o ENCERRAR DIA continua livre à direita.
            dialogue = DialogueBox.Create(root, BottomBar.EndDayWidth + Theme.Gutter * 2, BottomBar.Height);
            dialogue.Hide();
            if (IsOfficeRun)
            {
                result = ResultOverlay.Create(root, OnResultContinue, GoToMainMenu);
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
            state.MilestoneClosed += OnMilestoneClosed;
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
        }

        void RefreshChrome()
        {
            if (state.IsWeekly) SaveBoard();
            if (IsOfficeRun && state.Phase == GamePhase.PhaseAccepted && !showingPhaseResult)
            {
                showingPhaseResult = true;
                briefing.Hide();
                var phaseResult = state.BuildPhaseResult();
                result.Bind(phaseResult, phaseOffer: CompanyStore.Current.Active);
                if (state.Def.flowDiagram || !phaseResult.Tools.IsEmpty) result.ShowTools(phaseResult, state.Def.flowDiagram);
            }
            UpdateMusic();
            hud.Refresh();
            if (deadlineOverlay != null)
            {
                if (state.Phase == GamePhase.DeadlineReview && !deadlineOverlay.gameObject.activeSelf)
                    deadlineOverlay.Open(state, CompanyStore.Current.Active.client);
                else if (state.Phase != GamePhase.DeadlineReview)
                    deadlineOverlay.Hide();
            }
            bottom.SetDayInfo(Mathf.Min(state.Day, state.FinalDeadline), state.DailyCost, state.CanAct, state.IsWeekly, state.IsFinalWeekDelivery);
            ShowBoardMentor();
        }

        // ---- Intenções do jogador ------------------------------------------------------------

        void OnResultContinue()
        {
            state.ConfirmPhaseDelivery();
            GoToOffice();
        }

        void OnBegin()
        {
            briefing.Hide();
            state.Begin();
        }

        /// <summary>Téo no primeiro quadro da campanha (ADR-0072): explica o Kanban do projeto, uma vez por empresa.</summary>
        void ShowBoardMentor()
        {
            if (!IsOfficeRun || Lesson != null || !state.CanAct || MentorTour.IsRunning) return;

            var company = CompanyStore.Current;
            var topic = MentorGuide.Next(company, MentorPlace.Board, state);
            if (topic == null)
            {
                // ADR-0106: depois da apresentação, a mecânica nova vira uma dica na faixa, sem o Téo.
                var tip = BoardTipNotice();
                if (tip != null) bottom.ShowBatch(new List<Notice> { tip });
                return;
            }

            // Tour guiado (ADR-0075) sobre o quadro: cada fala destaca a parte que explica.
            MentorTour.Run(board.transform.root, topic, () =>
            {
                company.MarkMentorSeen(topic.Id);
                // PULAR TOUR pula tudo o que estava na fila desta tela, e não só a apresentação aberta.
                if (MentorTour.LastSkipped) MentorGuide.SkipAll(company, MentorPlace.Board, state);
                CompanyStore.Save();
                if (!MentorTour.LastSkipped) ShowBoardMentor();
            });
        }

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

        // ---- Trilha (ADR-0054) ------------------------------------------------------------------

        /// <summary>
        /// Trilha por contexto (ADR-0106, etapa 7): foco no quadro; com o WIP no limite, a mesma com mais pulso; perto do
        /// fim do prazo, a de tensão; no resultado, silêncio para o jingle (a trilha da entrega entra depois dele).
        /// A troca entre foco e pulso espera alguns segundos, para não mudar a cada cartão puxado.
        /// </summary>
        void UpdateMusic()
        {
            if (state.Phase == GamePhase.Result)
            {
                if (MusicPlayer.Current != Track.Delivery) MusicPlayer.Play(Track.None);
                return;
            }
            var wanted = MusicComposer.BoardTrack(IsTense(state.Day, state.FinalDeadline), state.WipPressure);
            bool calmSwap = (wanted == Track.Board || wanted == Track.Busy) && (MusicPlayer.Current == Track.Board || MusicPlayer.Current == Track.Busy);
            if (calmSwap && wanted != MusicPlayer.Current && Time.unscaledTime - lastMusicSwap < MusicHold) return;
            if (wanted != MusicPlayer.Current) lastMusicSwap = Time.unscaledTime;
            MusicPlayer.Play(wanted);
        }

        const float MusicHold = 8f;
        float lastMusicSwap = -99f;



        /// <summary>Faltam 3 dias ou menos, ou um quinto do prazo, o que for maior.</summary>
        public static bool IsTense(int day, int totalDays) => totalDays - day < Mathf.Max(3, totalDays / 5);


    }
}
