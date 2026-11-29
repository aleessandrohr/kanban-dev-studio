using System.Collections;
using System.Collections.Generic;
using System.Text;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using KanbanFactory.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KanbanFactory.Tests
{
    /// <summary>
    /// Texto vazando (ADR-0080, 5c): abre as telas e os painéis principais em 1024x768, 1280x720 e 1920x1080 e falha
    /// quando um texto visível não cabe no próprio retângulo, seja vazando para fora, seja cortado no fim.
    /// A resolução é simulada: cada canvas vira um canvas de mundo com o tamanho lógico que o <c>CanvasScaler</c>
    /// daria naquela tela, e as telas se reorganizam como no jogo.
    /// </summary>
    public class LayoutTests
    {
        static readonly Vector2Int[] Resolutions = { new Vector2Int(1024, 768), new Vector2Int(1280, 720), new Vector2Int(1920, 1080) };

        readonly List<string> problems = new List<string>();
        readonly HashSet<string> seen = new HashSet<string>();

        [SetUp]
        public void UseMemoryStorage()
        {
            Storage.Use(new MemoryStorage());
            CompanyStore.ResetCache();
            GameSession.OfficeRun = false;
            problems.Clear();
            seen.Clear();
        }

        [TearDown]
        public void Clear()
        {
            GameSession.OfficeRun = false;
            CompanyStore.ResetCache();
        }

        [UnityTest]
        public IEnumerator Menu_TextFitsEverywhere()
        {
            SceneManager.LoadScene(GameSession.MenuScene);
            yield return Frames(3);
            yield return Check("menu");
            Click("NewCampaign");
            yield return Check("menu/novo jogo");
            Click("Close");
            Click("Options");
            yield return Check("menu/opções");
            Click("Close");
            Click("Credits");
            yield return Check("menu/créditos");
            Report();
        }

        [UnityTest]
        public IEnumerator Menu_WithSavedAndBankruptCompanies_TextFits()
        {
            var c = CompanyStore.StartNew("ESTÚDIO COM NOME COMPRIDO", Difficulty.Pesadelo);
            c.Data.bankrupt = true;
            CompanyStore.Save();
            SceneManager.LoadScene(GameSession.MenuScene);
            yield return Frames(3);
            yield return Check("menu/empresa falida");
            Click("Load");
            yield return Check("menu/carregar");
            Report();
        }

        [UnityTest]
        public IEnumerator Office_TextFitsEverywhere()
        {
            // Um contrato jogado: Projetos tem uma ficha e a visão geral, o último projeto.
            var company = CompanyStore.StartNew("ESTÚDIO COM NOME COMPRIDO", Difficulty.Normal);
            DevTools.PlayContract(company, 1, 5);
            CompanyStore.Save();
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return Frames(3);
            Click("TourSkip");
            yield return Frames(2);
            yield return Check("escritório");
            Click("Mural");
            yield return Check("escritório/mural");
            Click("Close");
            // ADR-0106, etapa 5: ranking em Reputação e Valor; cada card da visão geral abre o detalhe (a Evolução saiu).
            Click("TabValue");
            yield return Check("escritório/ranking de valor");
            Click("Overview0");
            yield return Check("escritório/detalhe do caixa");
            Assert.That(GameObject.Find("Value0").GetComponent<Text>().text, Is.EqualTo(Theme.Money(company.OperatingCash)));
            Click("Close");
            Click("Overview1");
            yield return Check("escritório/detalhe do custo");
            Click("Close");
            Click("Overview3");
            yield return Check("escritório/detalhe das entregas");
            Assert.That(GameObject.Find("Reputation").GetComponent<Text>().text, Is.EqualTo(Theme.Thousands(company.ReputationPoints)));
            Click("Close");
            Click("MilestoneSquare0");
            yield return Check("escritório/marcos da empresa");
            Click("Close");
            Click("LastContract");
            yield return Check("escritório/projetos");
            Click("Close");
            Click("TileUpgrades");
            yield return Check("escritório/melhorias");
            foreach (ToolTab tab in System.Enum.GetValues(typeof(ToolTab)))
            {
                Click("Tab" + tab);
                yield return Check("escritório/melhorias/" + tab);
            }
            Click("Close");
            Click("TileTier");
            yield return Check("escritório/porte");
            Click("Close");
            foreach (var w in Object.FindObjectsByType<WorkerView>(FindObjectsInactive.Exclude)) { w.OnPointerClick(null); break; }
            yield return Check("escritório/perfil do dev");
            Click("Close");
            Click("EmptyDesk0");
            yield return Check("escritório/mesa livre");
            Click("OpenVacancy");
            Click("Interview0");
            Click("Interview1");
            yield return Check("escritório/candidatos");
            Click("Profile0");
            yield return Check("escritório/perfil do candidato");
            Report();
        }

        [UnityTest]
        public IEnumerator GiantOffice_TextFitsWithFullTeamAndSevenDigitPrices()
        {
            // Difícil (salário 120%): a Ambiciosa da Gigante passa de R$ 1 milhão com o catálogo da beta.75.
            var company = CompanyStore.StartNew("Gigante em teste", Difficulty.Dificil);
            DevTools.JumpToTier(company, Tiers.Giant);
            company.Data.tierSeen = company.Tier;
            company.Data.team = Tiers.MarketTeam(Tiers.Giant);
            company.Data.completed = 20;
            foreach (var topic in MentorGuide.Topics) company.MarkMentorSeen(topic.Id);
            CompanyStore.Save();
            Assert.That(company.Offers[2].value, Is.GreaterThanOrEqualTo(1000000));

            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return Frames(3);
            yield return Check("escritório/equipe da Gigante", checkDeskSpacing: true);
            Assert.That(GameObject.Find("RankingRows"), Is.Not.Null);
            Click("TabValue");
            Assert.That(GameObject.Find("RankingRows"), Is.Not.Null, "Valor usa a mesma lista do ranking.");
            yield return Check("escritório/ranking de valor da Gigante");
            Click("Mural");
            Assert.That(GameObject.Find("Offers"), Is.Not.Null);
            yield return Check("escritório/mural da Gigante");
            Click("Close");
            Click("Overview0");
            Assert.That(GameObject.Find("OverviewDetail"), Is.Not.Null);
            yield return Check("escritório/caixa da Gigante");
            Click("Close");
            Click("LastContract");
            Assert.That(GameObject.Find("Projects"), Is.Not.Null);
            yield return Check("escritório/projetos vazios da Gigante");
            Click("Close");
            Click("TileUpgrades");
            Assert.That(GameObject.Find("ToolsPanel"), Is.Not.Null);
            yield return Check("escritório/melhorias da Gigante");
            Click("Close");
            Click("TileTier");
            Assert.That(GameObject.Find("TierPanel"), Is.Not.Null);
            yield return Check("escritório/porte da Gigante");
            Click("Close");
            var crew = GameObject.Find("Crew").GetComponentsInChildren<WorkerView>();
            Assert.That(crew.Length, Is.EqualTo(8));
            crew[0].OnPointerClick(null);
            Assert.That(GameObject.Find("ProfilePanel"), Is.Not.Null);
            yield return Check("escritório/perfil da Gigante");

            company.Data.upgrades.Add(Tools.Erp);
            company.Data.aiPlan = AiPlan.Assistant;
            Assert.That(company.Accept(company.Offers[2].id), Is.True);
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return Frames(3);
            Click("Overview0");
            Assert.That(GameObject.Find("Value0").GetComponent<Text>().text, Is.EqualTo(Theme.Money(company.OperatingCash)));
            Assert.That(GameObject.Find("OfferBudget"), Is.Not.Null, "Com o ERP, o detalhe do caixa traz o planejamento.");
            yield return Check("escritório/caixa com ERP e contrato ativo");
            Click("Close");
            Click("TileUpgrades");
            Assert.That(GameObject.Find("ToolsPanel").transform.Find("Panel/LockBanner").gameObject.activeInHierarchy, Is.True);
            yield return Check("escritório/melhorias com contrato ativo");
            Report();
        }

        [UnityTest]
        public IEnumerator Board_ProfileGroupsUpgradesWithoutPagination()
        {
            var company = CompanyStore.StartNew("ESTÚDIO", Difficulty.Normal);
            company.Data.upgrades.AddRange(new[] { Tools.Backup, Tools.Ergonomics, Tools.Wiki, Tools.Mentoring,
                Tools.PullRequest, Tools.TestKit, Tools.AiReview });
            company.Data.aiPlan = AiPlan.Assistant;
            foreach (var topic in MentorGuide.Topics) company.MarkMentorSeen(topic.Id);
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            GameSession.OfficeRun = true;
            SceneManager.LoadScene(GameSession.GameScene);
            yield return Frames(3);

            Click("Start");
            yield return Frames(3);
            var board = Object.FindAnyObjectByType<BoardView>().State;
            var beto = System.Array.Find(Object.FindObjectsByType<WorkerView>(FindObjectsInactive.Exclude),
                worker => worker.Rect.Find("Name")?.GetComponent<Text>().text.StartsWith(board.Team.Find("beto").Name) == true);
            Assert.That(beto, Is.Not.Null);
            var menu = Object.FindAnyObjectByType<DevMenu>(FindObjectsInactive.Include);
            beto.OnPointerEnter(null);
            var footer = GameObject.Find("BottomBar").transform;
            var preview = footer.Find("WorkerPreviewArea/WorkerTooltip") as RectTransform;
            Assert.That(preview, Is.Not.Null);
            Assert.That(footer.Find("Feedback").gameObject.activeSelf, Is.False);
            Assert.That(preview.GetComponent<Image>().raycastTarget, Is.False);
            var previewCorners = new Vector3[4];
            var buttonCorners = new Vector3[4];
            preview.GetWorldCorners(previewCorners);
            ((RectTransform)footer.Find("EndDay")).GetWorldCorners(buttonCorners);
            Assert.That(previewCorners[2].x, Is.LessThan(buttonCorners[0].x));
            Assert.That(GameObject.Find("WorkerTooltip"), Is.Not.Null);
            Assert.That(GameObject.Find("WorkerMetrics").GetComponent<Text>().text, Does.Contain("Energia"));
            Assert.That(menu.gameObject.activeSelf, Is.False);
            yield return Check("quadro/hover da equipe");
            Assert.That(GameObject.Find("WorkerTooltip"), Is.Not.Null);
            beto.OnPointerExit(null);
            Assert.That(footer.Find("Feedback").gameObject.activeSelf, Is.True);
            Assert.That(GameObject.Find("WorkerTooltip"), Is.Null);
            beto.OnPointerClick(null);
            yield return Frames(4);
            var production = menu.transform.Find("Frame/Panel/Content/WeekSummary/WeeklyProduction");
            Assert.That(production, Is.Not.Null);
            var tools = production.Find("profile-tools");
            Assert.That(tools, Is.Not.Null);
            Assert.That(tools.Find("Value").GetComponent<Text>().text, Is.EqualTo("+22"));
            Assert.That(production.Find("EffectsPage"), Is.Null);
            Assert.IsTrue(production.Find("profile-base").gameObject.activeSelf);
            Assert.IsTrue(production.Find("profile-trait").gameObject.activeSelf);
            tools.GetComponent<Button>().onClick.Invoke();
            Assert.That(production.Find("EffectTooltip/Detail").GetComponent<Text>().text,
                Does.Contain(Tools.Ai(AiPlan.Assistant).Name));
            yield return Check("quadro/perfil com melhorias agrupadas");
            Report();
        }

        [UnityTest]
        public IEnumerator Board_TextFitsEverywhere()
        {
            CompanyStore.StartNew("ESTÚDIO COM NOME COMPRIDO", Difficulty.Normal);
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return Frames(3);
            Click("TourSkip");
            Click("Mural");
            yield return null;
            Click("Accept1");
            for (float t = 0; t < 8 && SceneManager.GetActiveScene().name != GameSession.GameScene; t += Time.unscaledDeltaTime) yield return null;
            yield return Frames(3);
            Click("TourSkip");
            yield return Frames(2);
            yield return Check("quadro/briefing");
            Click("Start");
            yield return Frames(2);
            Click("TourSkip");
            yield return Frames(2);
            yield return Check("quadro");
            Click("Assignee");
            yield return Check("quadro/menu do cartão");

            // Algumas semanas jogadas: cartões em andamento mostram estado, progresso e dependência.
            var state = Object.FindFirstObjectByType<BoardView>().State;
            state.SetAutoStaffing(2, true);
            state.SetAutoStaffing(3, true);
            for (int i = 0; i < 6 && (state.Phase == GamePhase.Playing || state.Phase == GamePhase.Event); i++)
                AutoPlayer.Step(state, true);
            yield return Frames(3);
            yield return Check("quadro/em andamento");
            Report();
        }

        // ---- Verificação ----------------------------------------------------------------------

        IEnumerator Check(string state, bool checkDeskSpacing = false)
        {
            yield return Frames(2);
            foreach (var res in Resolutions)
            {
                Simulate(res);
                yield return Frames(3);
                Canvas.ForceUpdateCanvases();
                if (checkDeskSpacing) CheckDeskSpacing(res);
                int visible = 0;
                foreach (var t in Object.FindObjectsByType<Text>(FindObjectsInactive.Exclude))
                {
                    if (t.enabled && !string.IsNullOrEmpty(t.text)) visible++;
                    string problem = ProblemOf(t);
                    if (problem == null) continue;
                    string key = Path(t.transform) + "|" + problem;
                    if (seen.Add(key + res)) problems.Add(state + " @" + res.x + "x" + res.y + "  " + Path(t.transform) + "  " + problem + "  \"" + Excerpt(t.text) + "\"");
                }
                Debug.Log("[Layout] " + state + " @" + res.x + "x" + res.y + ": " + visible + " textos");
            }
            Restore();
            yield return Frames(2);
        }

        static void CheckDeskSpacing(Vector2Int resolution)
        {
            var desks = GameObject.Find("Crew").GetComponentsInChildren<WorkerView>();
            var corners = new Vector3[4];
            var lastRight = new Dictionary<Skill, float>();
            foreach (var desk in desks)
            {
                if (!desk.Area.HasValue) continue;
                var area = desk.Area.Value;
                ((RectTransform)desk.transform.Find("Name")).GetWorldCorners(corners);
                if (lastRight.TryGetValue(area, out float right))
                    Assert.That(corners[0].x, Is.GreaterThanOrEqualTo(right - 0.1f), "Nomes de mesas em " + resolution);
                lastRight[area] = corners[2].x;
            }
        }

        /// <summary>O que há de errado com o texto, ou null: vaza na largura, vaza na altura ou fica cortado.</summary>
        static string ProblemOf(Text t)
        {
            if (!t.enabled || string.IsNullOrEmpty(t.text) || t.color.a < 0.05f) return null;
            if (!t.gameObject.activeInHierarchy || t.canvasRenderer.GetInheritedAlpha() < 0.05f) return null;
            var size = t.rectTransform.rect.size;
            if (size.x < 2 || size.y < 2) return null;

            // Texto que encolhe é medido no menor tamanho permitido; abaixo de MinFont - 3 ele fica pequeno demais para ler.
            int smallest = t.resizeTextForBestFit ? t.resizeTextMinSize : t.fontSize;
            if (smallest < Ui.MinFont - 3) return "fonte pequena " + smallest;

            // Texto que corta (Truncate) some inteiro quando a linha não cabe: ali não há folga.
            float tol = t.verticalOverflow == VerticalWrapMode.Truncate ? 1f : Mathf.Max(3f, smallest * 0.3f);
            var gen = t.cachedTextGeneratorForLayout;
            var settings = t.GetGenerationSettings(Vector2.zero);
            settings.resizeTextForBestFit = false;
            settings.fontSize = smallest;
            if (t.horizontalOverflow == HorizontalWrapMode.Overflow)
            {
                float w = gen.GetPreferredWidth(t.text, settings) / t.pixelsPerUnit;
                if (w > size.x + tol) return "largura " + Mathf.RoundToInt(w) + " > " + Mathf.RoundToInt(size.x);
                return null;
            }
            settings.generationExtents = new Vector2(size.x, 0);
            float h = gen.GetPreferredHeight(t.text, settings) / t.pixelsPerUnit;
            if (h > size.y + tol)
                return (t.verticalOverflow == VerticalWrapMode.Overflow ? "altura " : "cortado ") + Mathf.RoundToInt(h) + " > " + Mathf.RoundToInt(size.y);
            return null;
        }

        /// <summary>Tamanho lógico do canvas numa tela: o mesmo cálculo do CanvasScaler (largura e altura com peso 0,5).</summary>
        static Vector2 LogicalSize(Vector2Int screen)
        {
            float logW = Mathf.Log(screen.x / (float)Ui.RefWidth, 2), logH = Mathf.Log(screen.y / (float)Ui.RefHeight, 2);
            float scale = Mathf.Pow(2, Mathf.Lerp(logW, logH, 0.5f));
            return new Vector2(screen.x / scale, screen.y / scale);
        }

        readonly List<Canvas> simulated = new List<Canvas>();

        void Simulate(Vector2Int screen)
        {
            var logical = LogicalSize(screen);
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude))
            {
                if (!c.isRootCanvas) continue;
                var scaler = c.GetComponent<CanvasScaler>();
                if (scaler == null) continue;
                if (!simulated.Contains(c)) simulated.Add(c);
                scaler.enabled = false;
                c.renderMode = RenderMode.WorldSpace;
                var rt = (RectTransform)c.transform;
                rt.localScale = Vector3.one;
                rt.sizeDelta = logical;
            }
        }

        void Restore()
        {
            foreach (var c in simulated)
            {
                if (c == null) continue;
                c.renderMode = RenderMode.ScreenSpaceOverlay;
                c.GetComponent<CanvasScaler>().enabled = true;
            }
            simulated.Clear();
        }

        void Report()
        {
            if (problems.Count == 0) return;
            var sb = new StringBuilder();
            sb.AppendLine(problems.Count + " texto(s) sem caber:");
            for (int i = 0; i < problems.Count && i < 80; i++) sb.AppendLine(problems[i]);
            Assert.Fail(sb.ToString());
        }

        static string Path(Transform t)
        {
            var parts = new List<string>();
            for (int i = 0; t != null && i < 4; i++, t = t.parent) parts.Insert(0, t.name);
            return string.Join("/", parts);
        }

        static string Excerpt(string s)
        {
            s = s.Replace('\n', ' ');
            return s.Length > 60 ? s.Substring(0, 60) + "…" : s;
        }

        static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        static void Click(string buttonName)
        {
            foreach (var b in Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude))
            {
                if (b.name != buttonName || !b.interactable) continue;
                b.onClick.Invoke();
                return;
            }
        }
    }
}
