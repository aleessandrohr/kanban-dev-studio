using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;

namespace KanbanFactory.UI
{
    public partial class OfficeScreen
    {
        void BuildMural()
        {
            var mural = Ui.Button("Mural", root, "", Ui.ButtonStyle.Secondary, ShowOffers);
            mural.Rect.Place(new Vector2(0, 1), new Vector2(Margin, -(TopHeight + 36)), new Vector2(560, 300));
            var cork = Ui.Box("Cork", mural.Rect, Theme.SafetyDark).rectTransform;
            cork.Anchor(0, 0, 1, 1, 14, 14, 14, 52);
            Ui.Label("Heading", mural.Rect, GameText.Get("office.mural"), Theme.Display, 26, Theme.Text).rectTransform.HBand(true, 10, 34, 18, 18);
            muralHint = Ui.Label("Hint", mural.Rect, GameText.Get("office.mural.hint"), Theme.MonoBold, 12, Theme.Safety, TextAnchor.MiddleRight);
            muralHint.rectTransform.HBand(true, 18, 20, 18, 18);
            muralButton = mural.Button;
            muralNotes = Ui.Rect("Notes", cork);
            muralNotes.Fill();
            muralRect = mural.Rect;
            SceneObject.Attach(mural.Rect, GameText.Get("office.hint.mural"));
        }

        /// <summary>
        /// Sala do projeto no centro do chão, entre Dev e QA (ADR-0061): uma porta grande com o cliente do contrato e o
        /// botão de entrar. A equipe entra por ela ao começar e sai por ela ao voltar.
        /// </summary>
        void BuildCenter()
        {
            var frame = Ui.Box("Door", root, Theme.Rule).rectTransform;
            frame.Place(new Vector2(0.5f, 1), new Vector2(0, -DoorTop), new Vector2(HubWidth, DoorHeight));
            doorFrame = frame;
            var door = frame.gameObject.AddComponent<Button>();
            door.transition = Selectable.Transition.None;
            door.onClick.AddListener(OpenProjectDoor);
            doorButton = door;
            SceneObject.Attach(frame, GameText.Get("office.hint.door"));
            Ui.Label("Sign", frame, GameText.Get("office.door"), Theme.MonoBold, 16, Theme.Text, TextAnchor.MiddleCenter).rectTransform.HBand(true, 10, 24, 16, 16);
            var leaf = Ui.Box("Leaf", frame, Theme.CrewChairDark).rectTransform;
            leaf.Anchor(0, 0, 1, 1, 14, 0, 14, 42);
            doorLeaf = leaf.GetComponent<Image>();
            Ui.Box("Glass", leaf, Theme.Panel).rectTransform.HBand(true, 18, 70, 40, 40);
            Ui.Box("Knob", leaf, Theme.Safety).rectTransform.Place(new Vector2(1, 0.5f), new Vector2(-18, -20), new Vector2(12, 12));
            doorClient = Ui.Label("Client", leaf, "", Theme.Display, 26, Theme.Safety, TextAnchor.MiddleCenter, wrap: true);
            doorClient.rectTransform.HBand(true, 22, 62, 48, 48);
            doorClient.raycastTarget = false;
            var enter = Ui.Button("Enter", leaf, GameText.Get("office.door.enter"), Ui.ButtonStyle.Primary, OpenProjectDoor, 22);
            enter.Rect.HBand(false, 24, 56, 50, 50);
            doorAction = enter.Rect;
            doorActionLabel = enter.Label;
            noProject = Ui.Label("NoProject", leaf, GameText.Get("office.door.none"), Theme.MonoBold, 14, Theme.TextMuted, TextAnchor.MiddleCenter, wrap: true).rectTransform;
            noProject.HBand(false, 30, 60, 30, 30);
            noProject.GetComponent<Text>().raycastTarget = false;
        }

        void RefreshProjectDoor(GameState contract)
        {
            doorAction.gameObject.SetActive(!company.IsBankrupt);
            doorButton.interactable = !company.IsBankrupt;
            noProject.gameObject.SetActive(company.IsBankrupt);
            bool nextPhase = contract?.Phase == GamePhase.BetweenPhases;
            doorClient.text = nextPhase ? contract.Def.finalDeliveryName : company.HasActive ? company.Active.client : "";
            doorActionLabel.text = !company.HasActive ? GameText.Get("office.door.pick")
                : contract?.Def.sequentialDelivery == true
                ? GameText.Get(nextPhase || contract.ContractPhaseIndex == 2 ? "escritorio.phase.enter_ii" : "escritorio.phase.enter_i")
                : GameText.Get("office.door.enter");
        }

        IEnumerator FoundCompanyNextFrame()
        {
            yield return null;
            NewCompany();
        }

        // ---- Equipe entrando e saindo pela porta (ADR-0061) ------------------------------------

        /// <summary>Entrar no projeto: cada pessoa levanta da mesa e anda até a porta; quando a última entra, o quadro abre.</summary>
        IEnumerator WalkIntoProject()
        {
            parading = true;
            var blocker = Ui.Box("ParadeBlocker", root, Color.clear, raycast: true);
            blocker.rectTransform.Fill();
            blocker.transform.SetAsLastSibling();
            blocker.gameObject.AddComponent<Button>().onClick.AddListener(OpenProjectNow);
            StopErrand();
            doorLeaf.color = Theme.Ink;
            SynthAudioService.Instance.Play(Sfx.Whoosh);
            var door = DoorPoint();
            int running = 0;
            for (int i = 0; i < workers.Count; i++)
            {
                var desk = workers[i];
                var from = LocalOf(desk.Rect, new Vector2(0.5f, 0));
                desk.Set(Pose.Absent, "", Theme.TextMuted);
                running++;
                StartCoroutine(Parade(workerDefs[i].appearance, from, door, () => running--));
                yield return new WaitForSeconds(ParadeStagger);
            }
            while (running > 0) yield return null;
            yield return new WaitForSeconds(0.15f);

            OpenProjectNow();
        }

        /// <summary>Abre o quadro do contrato já, sem esperar a equipe terminar de andar (beta.67).</summary>
        void OpenProjectNow()
        {
            if (openingProject) return;
            openingProject = true;
            GameSession.OfficeRun = true;
            SceneManager.LoadScene(GameSession.GameScene);
        }

        /// <summary>De volta do projeto: a equipe sai pela porta e cada um volta para a sua mesa.</summary>
        IEnumerator WalkOutOfProject()
        {
            parading = true;
            yield return null; // espera o layout para as posições valerem
            doorLeaf.color = Theme.Ink;
            var door = DoorPoint();
            foreach (var w in workers) w.Set(Pose.Absent, "", Theme.TextMuted);
            int running = 0;
            for (int i = 0; i < workers.Count; i++)
            {
                var desk = workers[i];
                var member = workerDefs[i];
                var to = LocalOf(desk.Rect, new Vector2(0.5f, 0));
                running++;
                StartCoroutine(Parade(member.appearance, door, to, () =>
                {
                    running--;
                    if (desk != null) ShowState(desk, member);
                }));
                yield return new WaitForSeconds(ParadeStagger);
            }
            while (running > 0) yield return null;
            doorLeaf.color = Theme.CrewChairDark;
            parading = false;
            RefreshCrew();
        }

        IEnumerator Parade(int appearance, Vector2 from, Vector2 to, System.Action done)
        {
            var w = WorkerView.Create(crew, appearance, WalkerScale, false);
            w.Rect.anchorMin = w.Rect.anchorMax = new Vector2(0.5f, 0.5f);
            w.Rect.pivot = new Vector2(0.5f, 0);
            w.Rect.anchoredPosition = from;
            w.Set(Pose.Walk, "", Theme.Text);
            float duration = Mathf.Max(0.3f, Vector2.Distance(from, to) / ParadeSpeed);
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                if (w == null) break;
                w.Rect.anchoredPosition = Vector2.Lerp(from, to, t / duration);
                yield return null;
            }
            if (w != null) Destroy(w.gameObject);
            done();
        }

        /// <summary>O pé da porta, no espaço da camada da equipe.</summary>
        Vector2 DoorPoint() => LocalOf(doorFrame, new Vector2(0.5f, 0)) + new Vector2(0, 6);

        // ---- Intenções do jogador ---------------------------------------------------------

        void OpenProjectDoor()
        {
            if (company.HasActive) EnterProject();
            else ShowOffers();
        }

        void ShowOffers()
        {
            if (company.HasActive || company.IsBankrupt) return;

            offers.Show();
        }

        void Accept(ProjectOffer offer)
        {
            if (!company.Accept(offer.id)) return;

            SynthAudioService.Instance.Play(Sfx.Coin);

            CompanyStore.Save();
            offers.Hide();
            Refresh();
            EnterProject();
        }

        /// <summary>A equipe entra pela porta (ADR-0061) e o quadro do contrato abre.</summary>
        void EnterProject()
        {
            if (!company.HasActive) return;
            // A equipe andando não segura o clique (beta.67): durante a caminhada, entrar pula a animação.
            if (parading) { OpenProjectNow(); return; }

            StartCoroutine(WalkIntoProject());
        }

        /// <summary>Depois da falência: o menu abre direto na fundação de outra empresa (a falida continua nos saves).</summary>
        void NewCompany()
        {
            GameSession.OpenNewCampaign = true;
            GoToMenu();
        }

        void GoToMenu()
        {
            GameSession.OfficeRun = false;
            SceneManager.LoadScene(GameSession.MenuScene);
        }
    }
}
