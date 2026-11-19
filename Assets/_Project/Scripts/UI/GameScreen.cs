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

            var def = CreateDefinition();
            state = new GameState(def);
            // Campanha: o banco cobre o caixa e cobra juros por dia (ADR-0025).
            if (IsOfficeRun) state.UseCredit(CompanyStore.Current.CreateCredit());

            BuildUi();
            Wire();
            board.Bind(state);
            hud.Bind(state);
            briefing.Bind(def);
            if (def.dependencyMap)
            {
                hud.EnableMap(() => map.Open(state));
                briefing.EnableMap(() => map.Open(state));
            }
            briefing.Show();
            RefreshChrome();
            if (Lesson != null)
            {
                StartTutorial();
                return;
            }
            if (IsOfficeRun)
                bottom.ShowFeedback("CONTRATO", Theme.Rule, "CONTRATO · " + CompanyStore.Current.Active.client,
                    "Entregue tudo no prazo para receber o valor cheio. A escala é sua: clique no avatar do cartão e escolha quem trabalha nele. Cartão sem ninguém não anda; a escala automática é uma melhoria.");
            else if (state.HasTeam)
                bottom.ShowFeedback("EQUIPE", Theme.Rule, "COMO JOGAR COM EQUIPE", "Cada coluna cabe tantos cartões quanto as pessoas da área. Clique no avatar do cartão para escolher quem trabalha nele; clique numa pessoa para ver stamina e moral e dar folga. Cartão sem ninguém não anda.");
            else
                bottom.ShowFeedback("PRONTO", Theme.Rule, "COMO JOGAR", "Arraste um cartão do Backlog para A Fazer. Depois puxe-o para Desenvolvimento.");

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
                ? new[] { "Lição concluída! Quando quiser, seguimos para a próxima." }
                : new[] { "Tutorial concluído! Agora é com você: a Partida rápida cobra o quadro e a Campanha cobra a empresa inteira." };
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
                Theme.Gutter, Hud.TopHeight + Hud.MetricsHeight + Theme.Gap);

            hud = Hud.Create(root, OnHint, GoToMenu, IsOfficeRun ? CompanyStore.Current.Data.name.ToUpperInvariant() : Texts.Get("game.name"),
                GameSession.OfficeRun ? "VOLTAR AO ESCRITÓRIO" : "VOLTAR AO MENU");
            bottom = BottomBar.Create(root, OnEndDay);

            briefing = BriefingOverlay.Create(root, OnBegin);
            map = ProjectMap.Create(root);
            devMenu = DevMenu.Create(root, CloseDevMenu);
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
            board.Feedback += (stamp, color, head, body) => bottom.ShowFeedback(stamp, color, head, body);
            board.DeveloperClicked += OpenDevMenu;
            state.Changed += RefreshChrome;
            state.MoveResolved += OnMoveResolved;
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
            string head = "MARCO " + m.Def.index + " · " + m.Def.name.ToUpperInvariant() + " ENTREGUE";
            string body = m.Late
                ? "Fechou depois do dia " + m.Def.dueDay.ToString("00") + ": o cliente pagou " + MilestoneRules.LatePercent + "% da parcela, " + Theme.Money(m.Paid) + " no caixa agora."
                : "No prazo: o cliente pagou a parcela, " + Theme.Money(m.Paid) + " no caixa agora (o sinal já cobria o resto).";
            bottom.ShowBatch(new System.Collections.Generic.List<Notice> { new Notice("MARCO", m.Late ? Theme.Partial : Theme.Ok, head, body) });
            hud.Refresh();
        }

        void OnLoanGranted(int amount)
        {
            audioService.Play(Sfx.Event);
            bottom.ShowFeedback("BANCO", Theme.Error, "EMPRÉSTIMO DE EMERGÊNCIA",
                "O caixa zerou e o banco cobriu " + Theme.Money(amount) + ". A dívida agora é " + Theme.Money(state.Credit.Debt) +
                " e cobra " + Theme.Money(state.Credit.DailyInterest) + " de juros por dia até ser paga.");
        }

        void OnDestroy()
        {
            tutorial?.Detach();
            if (state == null) return;
            state.Changed -= RefreshChrome;
            state.MoveResolved -= OnMoveResolved;
            state.EventRaised -= OnEventRaised;
            state.EventResolved -= OnEventResolved;
            state.DayEnded -= OnDayEnded;
            state.HintShown -= OnHintShown;
            state.Ended -= OnEnded;
            state.LoanGranted -= OnLoanGranted;
        }

        void RefreshChrome()
        {
            UpdateMusic();
            hud.Refresh();
            bottom.SetDayInfo(Mathf.Min(state.Day, state.Def.totalDays), state.DailyCost, state.CanAct);
        }

        // ---- Intenções do jogador ------------------------------------------------------------

        void OnBegin()
        {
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
                CompanyStore.Save();
                ShowBoardMentor();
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
            bottom.ShowFeedback("PRONTO", Theme.Rule, "NOVA TENTATIVA", "O mesmo projeto, do zero. Desta vez, tente entregar mais rápido e errar menos.");
            RefreshChrome();
        }

        /// <summary>Botão MENU do topo: no contrato do escritório volta ao escritório (o contrato continua aberto).</summary>
        void GoToMenu()
        {
            if (GameSession.OfficeRun) GoToOffice();
            else GoToMainMenu();
        }

        void GoToOffice() => SceneManager.LoadScene(GameSession.OfficeScene);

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

            string s = " <color=#5FA777><b>" + string.Join(" ", toolNotes) + "</b></color>";
            toolNotes.Clear();
            return s;
        }

        void OnMoveResolved(MoveOutcome o)
        {
            var c = o.Check;
            if (c.Ok)
            {
                string body = c.Explanation;
                if (o.Delivered && o.Card.Def.rework)
                    body += " Consertar bug é retrabalho e não soma pontos de entrega.";
                else if (o.Delivered)
                    body += " Tempo de ciclo: " + o.Card.CycleTime + " dia" + (o.Card.CycleTime > 1 ? "s" : "") +
                            (o.FastCycle ? " (dentro da meta, bônus)." : " (acima da meta de " + state.Def.targetCycleTime + ").");
                string header = Concepts.Name(c.Concept).ToUpperInvariant() + " · " + c.Title.ToUpperInvariant() + "   +" + o.ScoreDelta;
                if (o.StreakBonus > 0) header += "   RITMO " + o.Streak + " (+" + o.StreakBonus + ")";
                var batch = new System.Collections.Generic.List<Notice> { new Notice("ACERTO", Theme.Ok, header, body + ToolNotes()) };
                if (o.Delivered) audioService.Play(Sfx.Deliver);
                if (o.NewBug != null)
                {
                    audioService.Play(Sfx.Bug);
                    batch.Add(new Notice("BUG", Theme.Error, "BUG NA ENTREGA · " + o.Card.Id,
                        o.Card.Id + " foi entregue, mas gerou " + o.NewBug.Id + ". O bug entrou no topo do Backlog e também precisa ser entregue." + WorkersText(o.Card)));
                }
                bottom.ShowBatch(batch);
            }
            else
            {
                bottom.ShowFeedback("ERRO", Theme.Error,
                    Concepts.Name(c.Concept).ToUpperInvariant() + " · " + c.Title.ToUpperInvariant() + "   " + o.ScoreDelta + " PTS · " + Theme.Money(o.BudgetDelta),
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
            return " A moral de " + string.Join(" e ", names) + " caiu " + -MoraleDeltas.NewBug + ".";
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
            string delta = (o.scoreDelta >= 0 ? "+" : "") + o.scoreDelta + " PTS" + (o.budgetDelta != 0 ? " · " + Theme.Money(o.budgetDelta) : "");
            bottom.ShowFeedback(Theme.OutcomeLabel(o.outcome), Theme.OutcomeColor(o.outcome),
                Concepts.Name(r.Event.Def.concept).ToUpperInvariant() + " · " + o.label.ToUpperInvariant() + "   " + delta,
                o.explanation, shake: o.outcome == OutcomeKind.Wrong);
        }

        /// <summary>Fim do dia (ADR-0063): sem janela; o resumo e cada acontecimento viram avisos na barra de baixo.</summary>
        void OnDayEnded(DayReport report)
        {
            audioService.Play(Sfx.Day);
            hud.PulseDay();
            var batch = new System.Collections.Generic.List<Notice> { DayNotice(report) };
            batch.AddRange(DayNotices.Build(state, report));
            if (report.Setbacks.Count > 0 || report.Delayed.Count > 0 || report.Absent.Count > 0) audioService.Play(Sfx.Error);
            bottom.ShowBatch(batch);
        }

        Notice DayNotice(DayReport report)
        {
            string text = report.Progressed + report.Delayed.Count == 0
                ? "Ninguém trabalhou porque não havia cartão em Desenvolvimento nem em Testes, e os salários do dia foram pagos mesmo assim."
                : report.Finished.Count == 0
                    ? report.Delayed.Count > 0 && report.Progressed == 0
                        ? "A equipe trabalhou, mas nenhuma etapa terminou. O cartão precisa de mais um dia."
                        : (report.Progressed == 1 ? "1 dia de trabalho avançou" : report.Progressed + " dias de trabalho avançaram") + " nos cartões em andamento."
                    : (report.Finished.Count == 1 ? "1 cartão terminou a etapa e está pronto" : report.Finished.Count + " cartões terminaram a etapa e estão prontos") + " para puxar (borda verde).";
            string stamp = "DIA " + report.Day.ToString("00");
            if (report.Organized)
                return new Notice(stamp, Theme.Ok, "DIA ORGANIZADO   +" + report.Bonus + " · CUSTO " + Theme.Money(report.Cost), text + " Nenhum erro e nenhum cartão parado hoje." + ToolNotes());

            if (report.Waiting.Count > 0)
                text = report.Waiting[0].Id + " já estava pronto e ficou um dia parado. Puxe os cartões prontos antes de encerrar o dia para ganhar o bônus de dia organizado.";
            else if (report.Errors > 0)
                text += " Como houve erro hoje, o dia não conta como organizado.";
            return new Notice(stamp, Theme.Rule, "DIA ENCERRADO · CUSTO " + Theme.Money(report.Cost), text + ToolNotes());
        }

        void OnHintShown(string hint)
        {
            audioService.Play(Sfx.Hint);
            if (state.Phase == GamePhase.Event && eventOverlay.gameObject.activeSelf)
            {
                eventOverlay.ShowHint(hint);
                return;
            }
            bottom.ShowFeedback("DICA", Theme.Safety, "DICA " + state.HintsUsed + " · O USO É CONTADO NO RESULTADO", hint);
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
            string body = (s.completed ? "Entregue. O cliente pagou o restante, " : "Não concluído. A empresa recebeu pelos cartões entregues e pagou multa de " + Theme.Money(s.fine) + ". No caixa entraram ") +
                          Theme.Money(s.Payment) + ". Receita " + Theme.Money(s.Net) + " − custo do projeto " + Theme.Money(s.cost) + " = lucro " + Theme.Money(s.Profit) + "." +
                          (s.repaid > 0 ? " Metade do lucro, " + Theme.Money(s.repaid) + ", foi para a dívida." : "") +
                          (company.IsBankrupt ? " Sem caixa e sem crédito, a empresa faliu." : "");
            bottom.ShowFeedback("CONTRATO", s.completed ? Theme.Ok : Theme.Error, "ACERTO · " + s.client, body);
        }

        IEnumerator ShowResultSoon(GameResult r)
        {
            MusicPlayer.Play(Track.None);
            yield return new WaitForSeconds(0.7f);
            audioService.Play(r.Reason == EndReason.AllDelivered ? Sfx.Win : Sfx.Lose);
            result.Bind(r, lastJson, newAchievements);
            result.ShowAiBugs(state.AiBugs);
            if (IsOfficeRun) result.ShowTools(r, state.Def.flowDiagram);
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
