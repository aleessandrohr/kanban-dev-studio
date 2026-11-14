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

        /// <summary>
        /// Copia os saves de uma pasta antiga (o jogo mudou de nome: ADR-0046) para a nova, só se a nova ainda não
        /// tem nenhum. A pasta antiga fica intacta, como cópia de segurança. Devolve quantos arquivos copiou.
        /// </summary>
        public static int MigrateFrom(string oldRoot, string newRoot)
        {
            if (string.IsNullOrEmpty(oldRoot) || !Directory.Exists(oldRoot)) return 0;
            if (Path.GetFullPath(oldRoot).TrimEnd(Path.DirectorySeparatorChar) == Path.GetFullPath(newRoot).TrimEnd(Path.DirectorySeparatorChar)) return 0;
            if (Directory.Exists(newRoot) && Directory.GetFiles(newRoot, "*.json", SearchOption.AllDirectories).Length > 0) return 0;

            int copied = 0;
            try
            {
                foreach (var file in Directory.GetFiles(oldRoot, "*.json", SearchOption.AllDirectories))
                {
                    string target = Path.Combine(newRoot, file.Substring(oldRoot.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    if (File.Exists(target)) continue;

                    File.Copy(file, target);
                    copied++;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("Não foi possível trazer os saves da pasta antiga: " + e.Message);
            }
            return copied;
        }

        /// <summary>Caminho do arquivo da chave (usado para mostrar onde o registro foi salvo).</summary>
        public string PathOf(string key) => Path.Combine(root, key.Replace('/', Path.DirectorySeparatorChar) + ".json");
    }
}
