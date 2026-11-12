#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace KanbanFactory.Core
{
    /// <summary>
    /// Armazenamento no <c>localStorage</c> do navegador, pela ponte <c>KanbanFactoryWeb.jslib</c>.
    /// As chaves ganham o prefixo <c>kanban-factory/</c>. Fora do build WebGL não guarda nada.
    /// </summary>
    public class WebStorage : IStorage
    {
        const string Prefix = "kanban-factory/";

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern bool KF_StorageAvailable();
        [DllImport("__Internal")] static extern string KF_StorageGet(string key);
        [DllImport("__Internal")] static extern bool KF_StorageSet(string key, string value);
        [DllImport("__Internal")] static extern void KF_StorageRemove(string key);

        public static bool IsAvailable => KF_StorageAvailable();

        public string Read(string key) => KF_StorageGet(Prefix + key);

        public bool Write(string key, string text) => KF_StorageSet(Prefix + key, text);

        public void Delete(string key) => KF_StorageRemove(Prefix + key);
#else
        public static bool IsAvailable => false;

        public string Read(string key) => null;

        public bool Write(string key, string text) => false;

        public void Delete(string key) { }
#endif
    }
}
