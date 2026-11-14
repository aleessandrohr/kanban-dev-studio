using System.IO;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>Escolhe o armazenamento da plataforma: localStorage no navegador, arquivos no resto.</summary>
    public static class Storage
    {
        static IStorage current;

        public static IStorage Current
        {
            get
            {
                if (current != null) return current;

                if (Application.platform == RuntimePlatform.WebGLPlayer)
                    current = WebStorage.IsAvailable ? new WebStorage() : (IStorage)new MemoryStorage();
                else
                {
                    string root = Application.persistentDataPath;
                    FileStorage.MigrateFrom(LegacyRoot(root), root);
                    current = new FileStorage(root);
                }
                return current;
            }
        }

        /// <summary>Empresa e produto usados até a beta.13, quando o jogo se chamava Kanban Factory (ADR-0046).</summary>
        public const string LegacyCompany = "Equipe Kanban Factory", LegacyProduct = "Kanban Factory";

        /// <summary>A pasta de dados com o nome antigo, ao lado da atual (…/LocalLow/&lt;empresa&gt;/&lt;produto&gt;).</summary>
        public static string LegacyRoot(string root)
        {
            var companyDir = Directory.GetParent(root);
            var baseDir = companyDir?.Parent;
            return baseDir == null ? null : Path.Combine(baseDir.FullName, LegacyCompany, LegacyProduct);
        }

        /// <summary>Troca o armazenamento (testes).</summary>
        public static void Use(IStorage storage) => current = storage;
    }
}
