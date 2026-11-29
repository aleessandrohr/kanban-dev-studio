using System.IO;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using KanbanFactory.UI;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KanbanFactory.EditorTools
{
    /// <summary>
    /// Monta o projeto de forma reproduzível: asset da Fase 1, cenas 01_Menu e 02_Game,
    /// Build Settings e Player Settings (WebGL como alvo principal; Windows como alternativa). Também gera os builds.
    /// WebGL:   Unity -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod KanbanFactory.EditorTools.ProjectSetup.SetupAndBuildWebGL
    /// Windows: Unity -batchmode -quit -projectPath . -buildTarget Win64 -executeMethod KanbanFactory.EditorTools.ProjectSetup.SetupAndBuild
    /// </summary>
    public static class ProjectSetup
    {
        const string Root = "Assets/_Project";
        const string PhasePath = Root + "/Data/Phase01_SistemaAcademico.asset";
        const string MenuPath = Root + "/Scenes/" + GameSession.MenuScene + ".unity";
        const string GamePath = Root + "/Scenes/" + GameSession.GameScene + ".unity";
        const string OfficePath = Root + "/Scenes/" + GameSession.OfficeScene + ".unity";
        static readonly string[] Scenes = { MenuPath, GamePath, OfficePath };
        public const string BuildPath = "Builds/Windows/KanbanDevStudio.exe";
        public const string WebGLPath = "Builds/WebGL";

        // Build automático (batchmode ou Unity CLI no Editor aberto): recria a Fase 1 sem perguntar.
        static bool automated;

        [MenuItem("Kanban Dev Studio/Configurar projeto")]
        public static void Setup()
        {
            var phase = CreateOrUpdatePhase();
            CreateGameScene(phase);
            CreateMenuScene(phase);
            CreateOfficeScene();
            EditorBuildSettings.scenes = System.Array.ConvertAll(Scenes, p => new EditorBuildSettingsScene(p, true));
            ConfigurePlayer();
            AssetDatabase.SaveAssets();
            Debug.Log("[KanbanFactory] Projeto configurado.");
        }

        [MenuItem("Kanban Dev Studio/Gerar build Windows")]
        public static void Build()
        {
            BuildTargetPlayer(BuildTarget.StandaloneWindows64, BuildPath);
        }

        public static void SetupAndBuild()
        {
            SetupWithoutAsking();
            Build();
        }

        static void SetupWithoutAsking()
        {
            automated = true;
            try { Setup(); }
            finally { automated = false; }
        }

        [MenuItem("Kanban Dev Studio/Gerar build WebGL (navegador)")]
        public static void BuildWebGL()
        {
            BuildTargetPlayer(BuildTarget.WebGL, WebGLPath);
            SyncWebGLToRoot();
        }

        /// <summary>Mantém uma cópia limpa do build WebGL na raiz do repositório para o GitHub Pages.</summary>
        public static void SyncWebGLToRoot()
        {
            string source = Path.GetFullPath(WebGLPath);
            string root = Path.GetFullPath(".");
            string indexSrc = Path.Combine(source, "index.html");
            if (!File.Exists(indexSrc)) return;

            File.Copy(indexSrc, Path.Combine(root, "index.html"), true);
            CopyDirectoryClean(Path.Combine(source, "Build"), Path.Combine(root, "Build"));
            CopyDirectoryClean(Path.Combine(source, "TemplateData"), Path.Combine(root, "TemplateData"));
            Debug.Log("[KanbanFactory] Build WebGL sincronizado na raiz para GitHub Pages.");
        }

        static void CopyDirectoryClean(string sourceDir, string destDir)
        {
            if (!Directory.Exists(sourceDir)) return;
            if (Directory.Exists(destDir)) Directory.Delete(destDir, true);
            Directory.CreateDirectory(destDir);
            foreach (var file in Directory.GetFiles(sourceDir))
                File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), true);
            foreach (var sub in Directory.GetDirectories(sourceDir))
                CopyDirectoryClean(sub, Path.Combine(destDir, Path.GetFileName(sub)));
        }

        static void BuildTargetPlayer(BuildTarget target, string path)
        {
            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = path,
                target = target,
                options = BuildOptions.None
            };
            string previousVersion = PlayerSettings.bundleVersion;
            try
            {
                PlayerSettings.bundleVersion = GameVersion.Current;
                var summary = BuildPipeline.BuildPlayer(options).summary;
                string result = $"Build {target} {GameVersion.Current} {summary.result}: {summary.totalSize / (1024 * 1024)} MB, {summary.totalErrors} erro(s), {summary.totalTime}";
                if (summary.result != BuildResult.Succeeded) throw new BuildFailedException(result);
                Debug.Log("[KanbanFactory] " + result);
            }
            finally
            {
                PlayerSettings.bundleVersion = previousVersion;
            }
        }

        public static void SetupAndBuildWebGL()
        {
            SetupWithoutAsking();
            BuildWebGL();
        }

        static PhaseConfig CreateOrUpdatePhase()
        {
            Directory.CreateDirectory(Root + "/Data");
            var phase = AssetDatabase.LoadAssetAtPath<PhaseConfig>(PhasePath);
            if (phase == null)
            {
                phase = ScriptableObject.CreateInstance<PhaseConfig>();
                phase.definition = Phase1Content.Create();
                AssetDatabase.CreateAsset(phase, PhasePath);
            }
            else if (Application.isBatchMode || automated || EditorUtility.DisplayDialog("Kanban Dev Studio", "Recriar o asset da Fase 1 a partir de Phase1Content?", "Recriar", "Manter"))
            {
                phase.definition = Phase1Content.Create();
                EditorUtility.SetDirty(phase);
            }
            return phase;
        }

        static Camera AddCamera()
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Theme.Floor;
            go.transform.position = new Vector3(0, 0, -10);
            return cam;
        }

        static void CreateGameScene(PhaseConfig phase)
        {
            Directory.CreateDirectory(Root + "/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddCamera();
            var go = new GameObject("GameScreen");
            go.AddComponent<GameScreen>().defaultPhase = phase;
            EditorSceneManager.SaveScene(scene, GamePath);
        }

        static void CreateMenuScene(PhaseConfig phase)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddCamera();
            var go = new GameObject("MenuScreen");
            go.AddComponent<MenuScreen>().phases = new[] { phase };
            EditorSceneManager.SaveScene(scene, MenuPath);
        }

        static void CreateOfficeScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddCamera();
            new GameObject("OfficeScreen").AddComponent<OfficeScreen>();
            EditorSceneManager.SaveScene(scene, OfficePath);
        }

        static void ConfigurePlayer()
        {
            // Mudar empresa ou produto muda a pasta de dados no Windows; Storage traz os saves da pasta antiga (ADR-0046).
            PlayerSettings.companyName = "aleessandrohr";
            PlayerSettings.productName = "Kanban Dev Studio";
            PlayerSettings.bundleVersion = GameVersion.Current;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultIsNativeResolution = true;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.visibleInBackground = true;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);

            // WebGL: alvo principal. Gzip com descompressão no navegador funciona em qualquer servidor estático
            // (GitHub Pages, itch.io, servidor local) sem configurar cabeçalhos.
            PlayerSettings.WebGL.template = "PROJECT:KanbanFactory";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;
            // Nome pelo conteúdo: navegador com cache nunca junta wasm antigo com dados novos.
            PlayerSettings.WebGL.nameFilesAsHashes = true;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.defaultWebScreenWidth = 1600;
            PlayerSettings.defaultWebScreenHeight = 900;
        }
    }
}
