using System;
using System.IO;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>Grava o JSON da partida em %USERPROFILE%/AppData/LocalLow/&lt;empresa&gt;/&lt;produto&gt;/sessions.</summary>
    public static class SessionExporter
    {
        public static string Save(GameState state)
        {
            try
            {
                var dir = Path.Combine(Application.persistentDataPath, "sessions");
                Directory.CreateDirectory(dir);
                var now = DateTime.UtcNow;
                var id = now.ToString("yyyyMMdd-HHmmss") + "-" + UnityEngine.Random.Range(1000, 9999);
                var path = Path.Combine(dir, "kanban-factory_" + id + ".json");
                var result = state.Result ?? state.BuildResult();
                File.WriteAllText(path, state.Log.ToJson(result, id, now.ToString("yyyy-MM-ddTHH:mm:ssZ")));
                return path;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Não foi possível salvar o registro da partida: " + e.Message);
                return null;
            }
        }
    }
}
