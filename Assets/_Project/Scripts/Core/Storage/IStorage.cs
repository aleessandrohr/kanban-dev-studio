namespace KanbanFactory.Core
{
    /// <summary>
    /// Armazenamento de texto por chave (ADR-0040): localStorage no navegador, arquivos no Windows e no Editor,
    /// memória nos testes. Chaves usam "/" para agrupar (<c>history</c>, <c>sessions/index</c>).
    /// </summary>
    public interface IStorage
    {
        /// <summary>Texto guardado na chave, ou null se não existir ou não puder ser lido.</summary>
        string Read(string key);

        /// <summary>Guarda o texto. Devolve false se não conseguiu (cota cheia, disco, navegador sem storage).</summary>
        bool Write(string key, string text);

        void Delete(string key);
    }
}
