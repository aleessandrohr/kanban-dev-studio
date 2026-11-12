using System;
using System.IO;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>Armazenamento em arquivos <c>.json</c> dentro de uma pasta (no jogo, <c>persistentDataPath</c>).</summary>
    public class FileStorage : IStorage
    {
        readonly string root;

        public FileStorage(string root)
        {
            this.root = root;
        }

        public string Read(string key)
        {
            string path = PathOf(key);
            if (!File.Exists(path)) return null;

            try
            {
                return File.ReadAllText(path);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Não foi possível ler " + key + ": " + e.Message);
                return null;
            }
        }

        public bool Write(string key, string text)
        {
            try
            {
                string path = PathOf(key);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, text);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Não foi possível salvar " + key + ": " + e.Message);
                return false;
            }
        }

        public void Delete(string key)
        {
            string path = PathOf(key);
            if (File.Exists(path)) File.Delete(path);
        }

        /// <summary>Caminho do arquivo da chave (usado para mostrar onde o registro foi salvo).</summary>
        public string PathOf(string key) => Path.Combine(root, key.Replace('/', Path.DirectorySeparatorChar) + ".json");
    }
}
