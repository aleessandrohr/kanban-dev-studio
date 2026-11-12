using System.Collections.Generic;

namespace KanbanFactory.Core
{
    /// <summary>Armazenamento em memória, para testes e para quando o navegador não oferece storage.</summary>
    public class MemoryStorage : IStorage
    {
        readonly Dictionary<string, string> items = new Dictionary<string, string>();

        public int Count => items.Count;

        public string Read(string key) => items.TryGetValue(key, out var text) ? text : null;

        public bool Write(string key, string text)
        {
            items[key] = text;
            return true;
        }

        public void Delete(string key) => items.Remove(key);
    }
}
