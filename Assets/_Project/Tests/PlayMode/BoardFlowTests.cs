using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using KanbanFactory.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KanbanFactory.Tests
{
    /// <summary>
    /// Exercita a integração do quadro com as cenas da campanha e verifica as vagas após os fechamentos de semana.
    /// </summary>
    public class BoardFlowTests
    {
        readonly List<string> problems = new List<string>();

        [SetUp]
        public void UseMemoryStorage()
        {
            Storage.Use(new MemoryStorage());
            CompanyStore.ResetCache();
            GameSession.OfficeRun = false;
            GameSession.OpenNewCampaign = false;
            problems.Clear();
        }

        [TearDown]
        public void Clear()
        {
            GameSession.OfficeRun = false;
            CompanyStore.ResetCache();
            ProgressStore.ResetCache();
            OptionsStore.Reset();
            Storage.Use(null);
        }

        static readonly (int tier, int offer, Difficulty difficulty)[] Cases =
        {
            (Tiers.Garage, 1, Difficulty.Normal), (Tiers.Small, 0, Difficulty.Pesadelo), (Tiers.Medium, 2, Difficulty.Dificil), (Tiers.Giant, 1, Difficulty.Normal)
        };

        static IEnumerable<int> CaseIndexes() { for (int i = 0; i < Cases.Length; i++) yield return i; }

        [UnityTest]
        public IEnumerator WholeContract_CardsStayInTheirSlots_AndReachesResult([ValueSource(nameof(CaseIndexes))] int index)
        {
            var (tier, offer, difficulty) = Cases[index];
            var c = CompanyStore.StartNew("QUADRO EM TESTE", difficulty);
            DevTools.JumpToTier(c, tier);
            c.Data.tierSeen = c.Data.tier;
            c.Data.completed = 3 + 3 * tier;
            c.Data.team = Tiers.MarketTeam(tier);
            foreach (var topic in MentorGuide.Topics) c.MarkMentorSeen(topic.Id);
            CompanyStore.Save();

            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return WaitForButton("Mural");
            yield return AcceptAndStart(offer);
            yield return FinishContract(false);
        }

        [UnityTest]
        public IEnumerator FirstContract_OffersMentor_AndPersistsOneSettlement()
        {
            OptionsStore.Reset();
            OptionsStore.Current.textSpeed = TextSpeed.Instant;
            SceneManager.LoadScene(GameSession.MenuScene);
            yield return WaitForButton("Play");
            Click("Play");
            yield return WaitForButton("StartCampaign");
            Object.FindAnyObjectByType<NewCampaignPanel>().SetName("Primeiro contrato");
            Click("StartCampaign");
            yield return WaitForButton("Mural");
            Assert.That(CompanyStore.Current.Data.completed, Is.Zero);
            Assert.That(MentorTour.IsRunning, Is.True, "O escritório deve apresentar o mentor à empresa nova.");
            yield return null;
            yield return null;
            var officeDialogue = MentorTour.Current.GetComponentInChildren<DialogueBox>();
            Assert.That(officeDialogue.transform.Find("Body").GetComponent<Text>().text, Is.EqualTo(GameText.Get("mentor.office.open_offers")));
            Assert.That(ButtonUnder(Find("Mural")), Is.SameAs(Find("Mural")), "O destaque libera o clique no mural.");
            Click("Mural");
            yield return WaitForButton("Accept0");
            yield return null;
            Assert.That(ButtonUnder(Find("Accept0")), Is.Not.SameAs(Find("Accept0")), "A explicação protege o aceite até terminar.");
            ContinueMentor();
            yield return null;
            Assert.That(MentorTour.IsRunning, Is.False);
            Assert.That(CompanyStore.Current.HasSeenMentor(MentorGuide.OfficeIntro), Is.True);
            Assert.That(Find("Accept0"), Is.Not.Null, "A proposta fica disponível ao terminar a explicação.");

            yield return AcceptAndStart(0);
            Assert.That(MentorTour.IsRunning, Is.True, "O mentor deve aparecer no primeiro quadro.");
            var intro = MentorGuide.Next(CompanyStore.Current, MentorPlace.Board);
            for (int i = 0; i < intro.Steps.Length; i++)
            {
                yield return null;
                Assert.That(MentorTour.Current.Step, Is.EqualTo(i));
                ContinueMentor();
            }
            yield return null;
            Assert.That(CompanyStore.Current.HasSeenMentor(MentorGuide.BoardIntro), Is.True);
            // ADR-0106: a dependência está na própria apresentação; depois dela o Téo não volta.
            Assert.That(MentorTour.IsRunning, Is.False);
            yield return ResumeAfterAssignment();
            yield return FinishContract(true);

            CompanyStore.ResetCache();
            var company = CompanyStore.Current;
            Assert.That(company.HasActive, Is.False);
            Assert.That(company.Data.completed, Is.EqualTo(1));
            Assert.That(company.Data.history, Has.Count.EqualTo(1));
            Assert.That(SessionArchive.ReadIndex(Storage.Current), Has.Count.EqualTo(1));
            var cash = company.Cash;
            var reputation = company.ReputationPoints;
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return WaitForButton("Mural");
            SkipMentor();
            Click("LastContract");
            yield return null;
            Assert.That(GameObject.Find("Projects"), Is.Not.Null, "O histórico abre no escritório.");
            Assert.That(CompanyStore.Current.Data.history, Has.Count.EqualTo(1));
            Assert.That(CompanyStore.Current.Cash, Is.EqualTo(cash));
            Assert.That(CompanyStore.Current.ReputationPoints, Is.EqualTo(reputation));
        }

        [UnityTest]
        public IEnumerator EndWeek_WithUnfinishedDependency_BlocksAndChargesPointsOnly()
        {
            CompanyStore.StartNew("Dependência em teste", Difficulty.Normal);
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return WaitForButton("Mural");
            SkipMentor();
            yield return AcceptAndStart(0);
            SkipMentor();

            var state = Object.FindAnyObjectByType<BoardView>().State;
            var card = state.Board.AllCards.First(state.WaitsForDependency);
            // Reproduz um impedimento em cartão que já estava em trabalho. A interface impede o caso no primeiro pull.
            state.Board.Move(card, state.Board.FirstWorkColumn.Index);
            int week = state.Day, played = state.DaysPlayed, cash = state.Budget, score = state.Score;
            Click("EndDay");
            Assert.That(state.Day, Is.EqualTo(week));
            Assert.That(state.DaysPlayed, Is.EqualTo(played));
            Assert.That(state.Budget, Is.EqualTo(cash));
            Assert.That(state.Score, Is.LessThan(score));
            Assert.That(state.Log.Entries.Last(e => e.Kind == LogKind.Error).CardId, Is.EqualTo(card.Id));

            Assert.That(state.TryMove(card.Id, state.Board.FirstWorkColumn.Index - 1).Check.Ok, Is.True);
            Click("EndDay");
            Assert.That(state.DaysPlayed, Is.EqualTo(played + 1));
            Assert.That(state.Budget, Is.EqualTo(cash - state.DailyCost));
        }

        [UnityTest]
        public IEnumerator Deadline_ExtensionSurvivesReopening_AndFineEntersOneSettlement()
        {
            var company = CompanyStore.StartNew("Prorrogação em teste", Difficulty.Normal);
            company.Data.cash = 60000;
            foreach (var topic in MentorGuide.Topics) company.MarkMentorSeen(topic.Id);
            CompanyStore.Save();

            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return WaitForButton("Mural");
            yield return AcceptAndStart(0);
            var state = Object.FindAnyObjectByType<BoardView>().State;
            yield return WaitAtDeadline(state, GamePhase.DeadlineReview);
            int originalDeadline = state.FinalDeadline, fine = state.DeadlineFine, cash = state.Budget;
            Assert.That(fine, Is.GreaterThan(0));

            yield return WaitForButton("ExtendContract");
            Click("ExtendContract");
            int extension = state.ExtensionWeeks;
            Assert.That(extension, Is.GreaterThan(0));
            Assert.That(state.Budget, Is.EqualTo(cash), "A multa fica para o acerto.");

            Click("Menu");
            yield return WaitForScene(GameSession.MenuScene);
            Assert.That(GameObject.Find("OfficeCanvas"), Is.Null);
            CompanyStore.ResetCache();
            yield return WaitForButton("Play");
            Click("Play");
            yield return WaitForScene(GameSession.GameScene);
            state = Object.FindAnyObjectByType<BoardView>().State;
            Assert.That(state.FinalDeadline, Is.EqualTo(originalDeadline + extension));
            Assert.That(state.DeadlineFine, Is.EqualTo(fine));
            Assert.That(state.Budget, Is.EqualTo(cash));

            yield return WaitAtDeadline(state, GamePhase.Result);
            yield return ExitResultToOffice(() =>
                Assert.That(Object.FindObjectsByType<Text>(FindObjectsInactive.Exclude)
                    .Any(label => label.text == GameText.Get("resultado.project.fine")), Is.True, "O acerto deve identificar a multa na tela."));
            CompanyStore.ResetCache();
            company = CompanyStore.Current;
            Assert.That(company.HasActive, Is.False);
            Assert.That(company.Data.history, Has.Count.EqualTo(1));
            Assert.That(company.Data.history[0].fine, Is.EqualTo(fine));
            Assert.That(company.Data.history[0].extensionWeeks, Is.EqualTo(extension));
            Assert.That(Object.FindObjectsByType<Text>(FindObjectsInactive.Exclude).Select(label => label.text),
                Does.Contain(GameText.Format("office.msg.incomplete_fine", Theme.Money(fine))));
        }

        static IEnumerator WaitAtDeadline(GameState state, GamePhase expectedPhase)
        {
            int maxActions = 2 * (state.FinalDeadline - state.Day + 2);
            for (int step = 0; step < maxActions && state.Phase != expectedPhase; step++)
            {
                if (state.Phase == GamePhase.Event) AutoPlayer.Step(state);
                else if (state.CanAct) Click("EndDay");
                else break;
                yield return null;
            }
            Assert.That(state.Phase, Is.EqualTo(expectedPhase), "O fluxo não chegou ao estado esperado na semana " + state.Day + ".");
        }

        static IEnumerator ResumeAfterAssignment()
        {
            var board = Object.FindAnyObjectByType<BoardView>();
            var state = board.State;
            var card = state.Board.Columns[0].Cards.First(c => !state.WaitsForDependency(c));
            Assert.That(state.TryMove(card.Id, 1).Check.Ok, Is.True);
            var view = board.ViewOf(card.Id);
            Assert.That(Tween.IsMoving(view.Rect), Is.True, "O cartão ainda está deslizando para a fila.");
            var pointer = new PointerEventData(EventSystem.current)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, view.Rect.position)
            };
            view.OnBeginDrag(pointer);
            Assert.That(Tween.IsMoving(view.Rect), Is.False, "O deslize anterior não deve disputar a posição do arrasto.");
            pointer.position = new Vector2(-100f, -100f);
            view.OnEndDrag(pointer);
            Assert.That(card.ColumnIndex, Is.EqualTo(1));
            Assert.That(state.TryMove(card.Id, 2).Check.Ok, Is.True);
            var dev = state.Team.Members.First(d => state.WeeklyStaffOption(card, d) == AssignOption.Free);
            Assert.That(state.SetWeeklyAssignee(card.Id, dev.Id), Is.True);
            int week = state.Day, cash = state.Budget;

            Click("Menu");
            yield return WaitForScene(GameSession.MenuScene);
            Assert.That(GameObject.Find("OfficeCanvas"), Is.Null);
            CompanyStore.ResetCache();
            yield return WaitForButton("Play");
            Click("Play");
            yield return WaitForScene(GameSession.GameScene);
            state = Object.FindAnyObjectByType<BoardView>().State;
            Assert.That(state.Day, Is.EqualTo(week));
            Assert.That(state.Budget, Is.EqualTo(cash));
            Assert.That(state.Board.Find(card.Id).ColumnIndex, Is.EqualTo(2));
            Assert.That(state.WeeklyStaffOption(state.Board.Find(card.Id), state.Team.Find(dev.Id)), Is.EqualTo(AssignOption.OnCard));
        }

        static IEnumerator AcceptAndStart(int offer)
        {
            if (Find("Accept" + offer) == null) Click("Mural");
            yield return WaitForButton("Accept" + offer);
            Click("Accept" + offer);
            CompanyStore.Current.Data.boardSeed = 2026;
            yield return WaitForButton("Start");
            SkipMentor();
            Click("Start");
            yield return null;
        }

        int removals;

        /// <summary>Clica no X de um cartão com responsável e confere que o cartão ficou livre e a pessoa também.</summary>
        void RemoveOneAssignee(GameState state)
        {
            foreach (var b in Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude))
            {
                if (b.name != "RemoveAssignee" || !b.interactable) continue;
                var view = b.GetComponentInParent<CardView>();
                if (view == null) continue;
                var owners = state.Team.On(view.Card);
                if (owners.Count == 0) continue;
                var person = owners[0];
                if (state.Def.revisedContractRules && (!state.Team.CanWorkThisTurn(person) ||
                    state.WeeklyStaffOption(view.Card, person) != AssignOption.OnCard)) continue;
                b.onClick.Invoke();
                removals++;
                if (state.Team.On(view.Card).Count > 0 || !person.IsFree)
                    problems.Add("O X do cartão " + view.Card.Id + " não tirou " + person.Name + ".");
                if (state.Def.revisedContractRules)
                    Assert.IsTrue(state.SetWeeklyAssignee(view.Card.Id, person.Id), "O jogador pode reassumir o cartão depois do X.");
                return;
            }
        }

        IEnumerator FinishContract(bool requireDelivery)
        {
            var board = Object.FindAnyObjectByType<BoardView>();
            Assert.That(board, Is.Not.Null);
            var state = board.State;
            int weeksChecked = 0;
            for (int step = 0; step < 600 && state.Phase != GamePhase.Result; step++)
            {
                if (MentorTour.IsRunning) { SkipMentor(); yield return null; continue; }
                if (state.Phase == GamePhase.PhaseAccepted)
                {
                    yield return WaitForButton("Replay");
                    Click("Replay");
                    yield return WaitForScene(GameSession.GameScene);
                    board = Object.FindAnyObjectByType<BoardView>();
                    state = board.State;
                    Assert.That(state.ContractPhaseIndex, Is.EqualTo(2));
                    continue;
                }

                // Exercita o X e a escolha manual ao longo do projeto.
                if (state.Phase == GamePhase.Playing && step % 7 == 3) RemoveOneAssignee(state);

                bool closesWeek = state.Phase == GamePhase.Playing && state.WorkWaitingForDependency() == null && WouldEnd(state);
                int played = state.DaysPlayed;
                if (closesWeek)
                {
                    Click("EndDay");
                    Assert.That(state.DaysPlayed > played || state.Phase != GamePhase.Playing, Is.True,
                        "Encerrar semana não avançou com o quadro válido. Semana " + state.Day);
                }
                else if (!AutoPlayer.Step(state, true) && state.Phase != GamePhase.Result)
                    Assert.Fail("Jogador automático sem ação na semana " + state.Day + ", estado " + state.Phase + ".");

                // Verifica o conflito entre tremida e deslize depois do fechamento, quando ambos já terminaram.
                if (closesWeek || state.DaysPlayed > played)
                {
                    weeksChecked++;
                    yield return new WaitForSecondsRealtime(0.45f);
                    CheckViews(board, state, step);
                }
                else yield return null;
                if (problems.Count > 20) break;
            }

            if (problems.Count > 0) Assert.Fail(problems.Count + " problema(s):\n" + string.Join("\n", problems));
            Assert.That(weeksChecked, Is.GreaterThan(0));
            Assert.That(state.Phase, Is.EqualTo(GamePhase.Result), "Não chegou ao resultado na semana " + state.Day + ".");
            Assert.That(state.Result, Is.Not.Null);
            if (requireDelivery) Assert.That(state.Result.Reason, Is.EqualTo(EndReason.AllDelivered));
            yield return ExitResultToOffice();
        }

        static IEnumerator ExitResultToOffice(System.Action check = null)
        {
            float limit = Time.realtimeSinceStartup + 10f;
            GameObject result;
            while ((result = GameObject.Find("Result")) == null && Time.realtimeSinceStartup < limit) yield return null;
            Assert.That(result, Is.Not.Null);
            Assert.That(result.GetComponentsInChildren<Text>().Single(label => label.name == "Saved").text, Is.Null.Or.Empty);
            check?.Invoke();
            result.GetComponentsInChildren<Button>().Single(button => button.name == "Replay").onClick.Invoke();
            yield return WaitForScene(GameSession.OfficeScene);
            yield return WaitForButton("Mural");
        }

        void CheckViews(BoardView board, GameState state, int step)
        {
            var columns = new Dictionary<int, ColumnView>();
            foreach (var cv in Object.FindObjectsByType<ColumnView>(FindObjectsInactive.Exclude)) columns[cv.Column.Index] = cv;
            foreach (var column in state.Board.Columns)
            {
                if (!columns.TryGetValue(column.Index, out var cv)) { problems.Add("Coluna " + column.Def.id + " sem view."); continue; }
                for (int i = 0; i < column.Cards.Count; i++)
                {
                    var card = column.Cards[i];
                    var view = board.ViewOf(card.Id);
                    string where = "Passo " + step + ", semana " + state.Day + ": " + card.Id + " em " + column.Def.id;
                    if (view == null) { problems.Add(where + " sem view."); continue; }
                    if (!view.gameObject.activeInHierarchy) problems.Add(where + " com a view escondida.");
                    if (view.Dragging) continue;
                    if (view.Rect.parent != cv.CardArea) problems.Add(where + " desenhado em outra coluna.");
                    if (Mathf.Abs(view.Rect.localScale.x - 1f) > 0.02f) problems.Add(where + " com escala " + view.Rect.localScale.x.ToString("0.00") + ".");
                    var slot = cv.SlotPosition(i);
                    if ((view.Rect.anchoredPosition - slot).magnitude > 2f)
                        problems.Add(where + " fora da vaga " + i + ": " + view.Rect.anchoredPosition + " em vez de " + slot + ".");
                }
            }
        }

        /// <summary>O jogador encerraria a semana agora: nenhum cartão pode andar.</summary>
        static bool WouldEnd(GameState s)
        {
            var b = s.Board;
            for (int i = b.Columns.Count - 2; i >= 0; i--)
                foreach (var card in b.Columns[i].Cards)
                    if (s.Preview(card.Id, i + 1).Ok) return false;
            return true;
        }

        static IEnumerator WaitForButton(string name)
        {
            float limit = Time.realtimeSinceStartup + 10f;
            while (Find(name) == null && Time.realtimeSinceStartup < limit) yield return null;
            Assert.That(Find(name), Is.Not.Null, "Botão ausente: " + name);
        }

        static IEnumerator WaitForScene(string name)
        {
            float limit = Time.realtimeSinceStartup + 10f;
            while (SceneManager.GetActiveScene().name != name && Time.realtimeSinceStartup < limit) yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(name));
            yield return null;
        }

        static Button Find(string name)
        {
            foreach (var b in Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude))
                if (b.name == name) return b;
            return null;
        }

        static void Click(string name)
        {
            var b = Find(name);
            Assert.That(b != null && b.interactable, Is.True, "Botão indisponível: " + name);
            b.onClick.Invoke();
        }

        static void SkipMentor()
        {
            if (MentorTour.IsRunning) Click("TourSkip");
        }

        static void ContinueMentor()
        {
            var dialogue = MentorTour.Current.GetComponentInChildren<DialogueBox>();
            dialogue.OnPointerClick(null);
            var next = dialogue.transform.Find("DialogueNext").GetComponent<Button>();
            Assert.That(next.gameObject.activeInHierarchy, Is.True);
            next.onClick.Invoke();
        }

        static Button ButtonUnder(Button button)
        {
            var rect = (RectTransform)button.transform;
            var pointer = new PointerEventData(EventSystem.current)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center))
            };
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer, hits);
            return hits.Count > 0 ? hits[0].gameObject.GetComponentInParent<Button>() : null;
        }
    }
}
