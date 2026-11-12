using System.Collections.Generic;

namespace KanbanFactory.Core
{
    /// <summary>
    /// Registros de partida guardados no armazenamento (no navegador, ADR-0040): só os mais recentes,
    /// com um índice em <c>sessions/index</c> (um id por linha, do mais antigo ao mais novo).
    /// </summary>
    public static class SessionArchive
    {
        public const int MaxSessions = 20;
        public const string IndexKey = "sessions/index";

        public static void Add(IStorage storage, string sessionId, string json, int max = MaxSessions)
        {
            if (!storage.Write("sessions/" + sessionId, json)) return;

            var ids = ReadIndex(storage);
            ids.Add(sessionId);
            while (ids.Count > max)
            {
                storage.Delete("sessions/" + ids[0]);
                ids.RemoveAt(0);
            }
            storage.Write(IndexKey, string.Join("\n", ids));
        }

        public static List<string> ReadIndex(IStorage storage)
        {
            var ids = new List<string>();
            string text = storage.Read(IndexKey);
            if (string.IsNullOrEmpty(text)) return ids;

            foreach (var line in text.Split('\n'))
                if (line.Length > 0) ids.Add(line);
            return ids;
        }
    }
}
