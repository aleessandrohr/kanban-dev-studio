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
    /// Build Settings e Player Settings (Windows, paisagem). Também gera o build.
    /// Linha de comando: Unity -batchmode -quit -projectPath . -buildTarget Win64 -executeMethod KanbanFactory.EditorTools.ProjectSetup.SetupAndBuild
    /// </summary>
    public static class ProjectSetup
    {
        const string Root = "Assets/_Project";
        const string PhasePath = Root + "/Data/Phase01_SistemaAcademico.asset";
        const string MenuPath = Root + "/Scenes/" + GameSession.MenuScene + ".unity";
        const string GamePath = Root + "/Scenes/" + GameSession.GameScene + ".unity";
        public const string BuildPath = "Builds/Windows/KanbanFactory.exe";

        [MenuItem("Kanban Factory/Configurar projeto")]
        public static void Setup()
        {
            var phase = CreateOrUpdatePhase();
            CreateGameScene(phase);
            CreateMenuScene(phase);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MenuPath, true),
                new EditorBuildSettingsScene(GamePath, true)
            };
            ConfigurePlayer();
            AssetDatabase.SaveAssets();
            Debug.Log("[KanbanFactory] Projeto configurado.");
        }

        [MenuItem("Kanban Factory/Gerar build Windows")]
        public static void Build()
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { MenuPath, GamePath },
                locationPathName = BuildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            var s = report.summary;
            Debug.Log($"[KanbanFactory] Build {s.result}: {s.totalSize / (1024 * 1024)} MB, {s.totalErrors} erro(s), {s.totalTime}");
            if (s.result != BuildResult.Succeeded && Application.isBatchMode) EditorApplication.Exit(1);
        }

        public static void SetupAndBuild()
        {
            Setup();
            Build();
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
            else if (Application.isBatchMode || EditorUtility.DisplayDialog("Kanban Factory", "Recriar o asset da Fase 1 a partir de Phase1Content?", "Recriar", "Manter"))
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

        static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "Equipe Kanban Factory";
            PlayerSettings.productName = "Kanban Factory";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultIsNativeResolution = true;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.visibleInBackground = true;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        }
    }
}
