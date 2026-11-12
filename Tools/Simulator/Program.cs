using System;
using System.IO;
using KanbanFactory.Tests;

namespace KanbanFactory.Simulator
{
    /// <summary>
    /// Ferramenta de linha de comando para as regras do jogo sem a Unity.
    ///   write  grava os arquivos do golden master
    ///   check  compara as partidas atuais com os arquivos gravados (código de saída 1 se mudou)
    /// </summary>
    public static class Program
    {
        const string DefaultDir = "Assets/_Project/Tests/EditMode/Golden";

        public static int Main(string[] args)
        {
            string command = args.Length > 0 ? args[0] : "check";
            string dir = args.Length > 1 ? args[1] : DefaultDir;

            if (command == "write") return Write(dir);
            if (command == "check") return Check(dir);

            Console.Error.WriteLine("Uso: dotnet run --project Tools/Simulator -- [write|check] [pasta]");
            return 2;
        }

        static int Write(string dir)
        {
            Directory.CreateDirectory(dir);

            int count = 0;
            foreach (var scenario in GoldenScenarios.All())
            {
                File.WriteAllText(Path.Combine(dir, scenario.Name + ".json"), GoldenScenarios.Play(scenario));
                count++;
            }

            Console.WriteLine($"{count} arquivos gravados em {dir}");
            return 0;
        }

        static int Check(string dir)
        {
            int changed = 0, total = 0;
            foreach (var scenario in GoldenScenarios.All())
            {
                total++;
                string path = Path.Combine(dir, scenario.Name + ".json");
                if (File.Exists(path) && File.ReadAllText(path) == GoldenScenarios.Play(scenario)) continue;

                changed++;
                Console.WriteLine("MUDOU: " + scenario.Name);
            }

            Console.WriteLine($"{total - changed}/{total} iguais ao golden master");
            return changed == 0 ? 0 : 1;
        }
    }
}
