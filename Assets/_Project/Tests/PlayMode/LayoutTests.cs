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
            CompanyStore.StartNew("ESTÚDIO COM NOME COMPRIDO", Difficulty.Normal);
            SceneManager.LoadScene(GameSession.OfficeScene);
            yield return Frames(3);
            Click("TourSkip");
            yield return Frames(2);
            yield return Check("escritório");
            Click("Mural");
            yield return Check("escritório/mural");
            Click("Close");
            Click("OverviewBoard");
            yield return Check("escritório/visão geral");
            Click("Close");
            Click("TileFinance");
            yield return Check("escritório/finanças");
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
            Report();
        }

        // ---- Verificação ----------------------------------------------------------------------

        IEnumerator Check(string state)
        {
            yield return Frames(2);
            foreach (var res in Resolutions)
            {
                Simulate(res);
                yield return Frames(3);
                Canvas.ForceUpdateCanvases();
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

        /// <summary>O que há de errado com o texto, ou null: vaza na largura, vaza na altura ou fica cortado.</summary>
        static string ProblemOf(Text t)
        {
            if (!t.enabled || string.IsNullOrEmpty(t.text) || t.color.a < 0.05f || t.resizeTextForBestFit) return null;
            if (!t.gameObject.activeInHierarchy || t.canvasRenderer.GetInheritedAlpha() < 0.05f) return null;
            var size = t.rectTransform.rect.size;
            if (size.x < 2 || size.y < 2) return null;

            float tol = Mathf.Max(3f, t.fontSize * 0.3f);
            var gen = t.cachedTextGeneratorForLayout;
            if (t.horizontalOverflow == HorizontalWrapMode.Overflow)
            {
                float w = gen.GetPreferredWidth(t.text, t.GetGenerationSettings(Vector2.zero)) / t.pixelsPerUnit;
                if (w > size.x + tol) return "largura " + Mathf.RoundToInt(w) + " > " + Mathf.RoundToInt(size.x);
                return null;
            }
            float h = gen.GetPreferredHeight(t.text, t.GetGenerationSettings(new Vector2(size.x, 0))) / t.pixelsPerUnit;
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
