using System;
using System.IO;
using KanbanFactory.Gameplay;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace KanbanFactory.Core
{
    /// <summary>
    /// Registro da partida em JSON. No desktop grava em %USERPROFILE%/AppData/LocalLow/&lt;empresa&gt;/&lt;produto&gt;/sessions;
    /// no navegador (WebGL) guarda no localStorage (<see cref="SessionArchive"/>) e oferece o download pelo botão da tela final.
    /// </summary>
    public static class SessionExporter
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void KF_DownloadText(string fileName, string content);
#endif

        public static bool IsWeb => Application.platform == RuntimePlatform.WebGLPlayer;

        /// <summary>Último registro gerado (nome do arquivo e conteúdo).</summary>
        public static string LastFileName { get; private set; }
        public static string LastJson { get; private set; }

        /// <param name="mode">Modo jogado, gravado no JSON (<see cref="ProgressStore.ClassicMode"/> e afins).</param>
        public static string Save(GameState state, string mode = null)
        {
            var now = DateTime.UtcNow;
            var id = now.ToString("yyyyMMdd-HHmmss") + "-" + UnityEngine.Random.Range(1000, 9999);
            var result = state.Result ?? state.BuildResult();
            LastFileName = "kanban-factory_" + id + ".json";
            LastJson = state.Log.ToJson(result, id, now.ToString("yyyy-MM-ddTHH:mm:ssZ"), GameVersion.Current, mode);
            if (IsWeb)
            {
                // No navegador o registro fica no localStorage (os 20 mais recentes) e pode ser baixado.
                SessionArchive.Add(Storage.Current, id, LastJson);
                return null;
            }

            try
            {
                var dir = Path.Combine(Application.persistentDataPath, "sessions");
                Directory.CreateDirectory(dir);
                var path = Path.Combine(dir, LastFileName);
                File.WriteAllText(path, LastJson);
                return path;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Não foi possível salvar o registro da partida: " + e.Message);
                return null;
            }
        }

        /// <summary>Baixa o último registro pelo navegador (WebGL). No desktop não faz nada.</summary>
        public static void DownloadLast()
        {
            if (LastJson == null) return;
#if UNITY_WEBGL && !UNITY_EDITOR
            KF_DownloadText(LastFileName, LastJson);
#endif
        }
    }
}
