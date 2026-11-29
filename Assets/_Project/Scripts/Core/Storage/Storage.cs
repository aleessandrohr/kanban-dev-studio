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
                    current = new FileStorage(Application.persistentDataPath);
                return current;
            }
        }

        /// <summary>Troca o armazenamento (testes).</summary>
        public static void Use(IStorage storage) => current = storage;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => current = null;
    }
}
