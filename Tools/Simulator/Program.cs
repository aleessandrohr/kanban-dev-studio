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
            if (command == "forecast") return PrintForecasts();

            Console.Error.WriteLine("Uso: dotnet run --project Tools/Simulator -- [write|check|forecast] [pasta]");
            return 2;
        }

        /// <summary>Previsão das 3 propostas do mural (ADR-0043), para balancear valores e prazos.</summary>
        static int PrintForecasts()
        {
            foreach (var d in Gameplay.Difficulties.All)
            {
                var company = Gameplay.Company.New(d);
                Console.WriteLine($"-- campanha {d}: caixa {company.Cash}, folha {company.Payroll}/dia, crédito {company.CreditLimit}");
                foreach (var offer in company.Offers)
                {
                    var f = company.ForecastOf(offer, 20);
                    Console.WriteLine($"   {offer.fit,-10} {offer.cards} cartões/{offer.days} dias R$ {offer.value}: {f.OnTime}/{f.Runs} no prazo, " +
                                      $"média {f.AverageDays:0.0} dias, {f.DeliveredRate:P0} entregue, custo {f.AverageCost}, lucro {f.AverageProfit}");
                }
            }
            return 0;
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
