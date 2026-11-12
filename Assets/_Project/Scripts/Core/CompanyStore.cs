using System;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>Save automático da empresa do escritório (ADR-0040 e ADR-0043).</summary>
    public static class CompanyStore
    {
        public const string CompanyKey = "company";

        static Company cached;

        public static Company Current => cached ?? (cached = Load(Storage.Current));

        /// <summary>Lê a empresa. Dado ausente, corrompido ou de outra versão vira empresa nova.</summary>
        public static Company Load(IStorage storage)
        {
            string json = storage.Read(CompanyKey);
            if (string.IsNullOrEmpty(json)) return new Company();

            try
            {
                var data = JsonUtility.FromJson<CompanyData>(json);
                if (data != null && data.version == CompanyData.CurrentVersion) return new Company(data);

                Debug.LogWarning("Empresa de outra versão ignorada: " + data?.version);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Empresa corrompida ignorada: " + e.Message);
            }
            return new Company();
        }

        public static bool Save() => Save(Storage.Current, Current);

        public static bool Save(IStorage storage, Company company) => storage.Write(CompanyKey, JsonUtility.ToJson(company.Data));

        /// <summary>Esquece a empresa em memória (testes).</summary>
        public static void ResetCache() => cached = null;
    }
}
