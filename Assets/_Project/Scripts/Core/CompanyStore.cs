using System;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>
    /// Saves da campanha (ADR-0040, ADR-0045): um por empresa, em <c>companies/&lt;id&gt;</c>, com um índice
    /// (<c>companies/index</c>, do mais antigo ao mais recente) e o último aberto (<c>companies/last</c>). JOGAR abre
    /// o último; CARREGAR escolhe outro. O save único das versões anteriores (<c>company</c>) é migrado na primeira leitura.
    /// </summary>
    public static class CompanyStore
    {
        public const string LegacyKey = "company";
        public const string PreviousIndexKey = "companies/index";
        public const string PreviousLastKey = "companies/last";
        public const string IndexKey = "companies/weekly/index";
        public const string LastKey = "companies/weekly/last";
        public static bool HasPreviousCampaign => !string.IsNullOrEmpty(Storage.Current.Read(PreviousIndexKey))
            || !string.IsNullOrEmpty(Storage.Current.Read(LegacyKey));

        static Company cached, scenario;
        /// <summary>Campanha temporária em memória, sem slot no armazenamento.</summary>
        public static bool IsScenario => scenario != null;

        public static void UseScenario(Company company) => scenario = company;
        public static void LeaveScenario() => scenario = null;

        public static string SlotKey(string id) => "companies/weekly/" + id;

        /// <summary>A empresa aberta agora: a última jogada, ou uma empresa nova (ainda sem save) se não houver nenhuma.</summary>
        public static Company Current => scenario ?? cached ?? (cached = Load(Storage.Current));

        /// <summary>Existe pelo menos uma campanha salva.</summary>
        public static bool HasCampaign => IsScenario || LastId(Storage.Current) != null;

        // ---- Leitura ---------------------------------------------------------------------

        /// <summary>A última empresa jogada; sem save válido, empresa nova.</summary>
        public static Company Load(IStorage storage)
        {
            string id = LastId(storage);
            return id != null ? Load(storage, id) ?? new Company() : new Company();
        }

        /// <summary>Lê um save. Ausente, corrompido ou de outra versão: null.</summary>
        public static Company Load(IStorage storage, string id)
        {
            var data = Parse(storage.Read(SlotKey(id)));
            if (data == null) return null;

            data.id = id;
            return new Company(data);
        }

        /// <summary>Id da última empresa aberta; se ela sumiu, a mais recente do índice; sem nenhuma, null.</summary>
        public static string LastId(IStorage storage)
        {
            var ids = Ids(storage);
            if (ids.Count == 0) return null;

            string last = storage.Read(LastKey);
            return !string.IsNullOrEmpty(last) && ids.Contains(last) ? last : ids[ids.Count - 1];
        }

        /// <summary>Todos os saves válidos, do mais recente ao mais antigo.</summary>
        public static List<CompanyData> List(IStorage storage)
        {
            var list = new List<CompanyData>();
            var ids = Ids(storage);
            for (int i = ids.Count - 1; i >= 0; i--)
            {
                var c = Load(storage, ids[i]);
                if (c != null) list.Add(c.Data);
            }
            return list;
        }

        /// <summary>Ids no índice, do mais antigo ao mais recente (migra o save antigo se for preciso).</summary>
        public static List<string> Ids(IStorage storage)
        {
            MigrateLegacy(storage);
            var ids = new List<string>();
            string text = storage.Read(IndexKey);
            if (string.IsNullOrEmpty(text)) return ids;

            foreach (var line in text.Split('\n'))
                if (line.Length > 0 && !ids.Contains(line)) ids.Add(line);
            return ids;
        }

        // ---- Escrita ---------------------------------------------------------------------

        /// <summary>Abre outro save (CARREGAR) e o marca como o último.</summary>
        public static Company Open(string id)
        {
            var c = Load(Storage.Current, id);
            if (c == null) return null;

            LeaveScenario();
            cached = c;
            Storage.Current.Write(LastKey, id);
            return c;
        }

        /// <summary>Funda uma empresa nova, salva e passa a jogar com ela. As outras empresas continuam salvas.</summary>
        public static Company StartNew(string name, Difficulty difficulty)
        {
            LeaveScenario();
            cached = Company.New(name, difficulty);
            Save();
            return cached;
        }

        public static Company StartNew(Difficulty difficulty) => StartNew(Company.DefaultName, difficulty);

        public static bool Save() => IsScenario || Save(Storage.Current, Current);

        /// <summary>Grava a empresa no slot dela (cria o slot na primeira vez) e a marca como a mais recente.</summary>
        public static bool Save(IStorage storage, Company company)
        {
            var data = company.Data;
            var ids = Ids(storage);
            if (string.IsNullOrEmpty(data.id)) data.id = NewId(ids);
            data.savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            if (!storage.Write(SlotKey(data.id), JsonUtility.ToJson(data))) return false;

            ids.Remove(data.id);
            ids.Add(data.id);
            storage.Write(IndexKey, string.Join("\n", ids));
            storage.Write(LastKey, data.id);
            return true;
        }

        /// <summary>Apaga um save. Se era a empresa aberta, a próxima leitura abre a mais recente que sobrou.</summary>
        public static void Delete(IStorage storage, string id)
        {
            var ids = Ids(storage);
            ids.Remove(id);
            storage.Delete(SlotKey(id));
            storage.Write(IndexKey, string.Join("\n", ids));
            if (storage.Read(LastKey) == id) storage.Delete(LastKey);
            if (cached != null && cached.Data.id == id) cached = null;
        }

        /// <summary>Esquece a empresa em memória (testes e "apagar dados").</summary>
        public static void ResetCache()
        {
            cached = null;
            LeaveScenario();
        }

        // ---- Interno ---------------------------------------------------------------------

        static CompanyData Parse(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;

            try
            {
                var data = JsonUtility.FromJson<CompanyData>(json);
                if (data != null && data.version == CompanyData.CurrentVersion) return data;

                Debug.LogWarning("Empresa de outra versão ignorada: " + data?.version);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Empresa corrompida ignorada: " + e.Message);
            }
            return null;
        }

        /// <summary>O save único das versões até a beta.12 vira o primeiro slot.</summary>
        static void MigrateLegacy(IStorage storage)
        {
            string json = storage.Read(LegacyKey);
            if (string.IsNullOrEmpty(json)) return;

            var data = Parse(json);
            if (data == null) return;
            storage.Delete(LegacyKey);

            data.id = "e" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
            storage.Write(SlotKey(data.id), JsonUtility.ToJson(data));
            string index = storage.Read(IndexKey);
            storage.Write(IndexKey, string.IsNullOrEmpty(index) ? data.id : index + "\n" + data.id);
            storage.Write(LastKey, data.id);
        }

        static string NewId(List<string> existing)
        {
            string id = "e" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
            for (int n = 2; existing.Contains(id); n++) id = "e" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff") + "-" + n;
            return id;
        }
    }
}
