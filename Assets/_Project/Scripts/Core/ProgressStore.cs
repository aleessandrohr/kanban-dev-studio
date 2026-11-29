using System;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>Carrega e salva o histórico de partidas e as conquistas (ADR-0040 e ADR-0041).</summary>
    public static class ProgressStore
    {
        public const string HistoryKey = "history";
        public const string ClassicMode = "classico";
        public const string TeamMode = "equipe";
        public const string OfficeMode = "escritorio";

        static History cached;

        /// <summary>Histórico atual, carregado na primeira vez do armazenamento da plataforma.</summary>
        public static History Current => cached ?? (cached = Load(Storage.Current));

        /// <summary>Lê o histórico. Dado ausente, corrompido ou de outra versão vira histórico vazio.</summary>
        public static History Load(IStorage storage)
        {
            string json = storage.Read(HistoryKey);
            if (string.IsNullOrEmpty(json)) return new History();

            try
            {
                var data = JsonUtility.FromJson<HistoryData>(json);
                if (data != null && data.version == HistoryData.CurrentVersion) return new History(data);

                Debug.LogWarning("Histórico de outra versão ignorado: " + data?.version);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Histórico corrompido ignorado: " + e.Message);
            }
            return new History();
        }

        public static bool Save(IStorage storage, History history) => storage.Write(HistoryKey, JsonUtility.ToJson(history.Data));

        /// <summary>Registra a partida terminada no histórico atual, salva e devolve as conquistas novas.</summary>
        public static List<AchievementDef> RecordMatch(GameResult result, string mode = ClassicMode)
        {
            var history = Current;
            var unlocked = history.Record(MatchSummary.From(result, mode, DateTime.Now.ToString("yyyy-MM-dd HH:mm")), awardAchievements: mode != OfficeMode);
            Save(Storage.Current, history);
            return unlocked;
        }

        /// <summary>Esquece o histórico em memória (testes).</summary>
        public static void ResetCache() => cached = null;
    }
}
