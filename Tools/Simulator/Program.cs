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
            if (command == "diag") return Diagnose(args.Length > 1 ? args[1] : "Pesadelo");
            if (command == "trace") return Trace();

            Console.Error.WriteLine("Uso: dotnet run --project Tools/Simulator -- [write|check|forecast] [pasta]");
            return 2;
        }

        /// <summary>Uma partida da proposta segura na dificuldade pedida, com o motivo do fim e o que mais pesou no log.</summary>
        static int Diagnose(string difficulty)
        {
            var d = (Gameplay.Difficulty)Enum.Parse(typeof(Gameplay.Difficulty), difficulty);
            var company = Gameplay.Company.New(d);
            var offer = company.Offers[0];
            company.Accept(offer.id);
            var def = company.CreateProject();
            def.seed = 7100;
            var s = new Gameplay.GameState(def);
            s.UseCredit(company.CreateCredit());
            var r = Gameplay.AutoPlayer.PlayToEnd(s, true);
            Console.WriteLine($"{d}: {r.Reason}, dia {r.DaysUsed}/{def.totalDays}, {r.Delivered}/{r.TotalCards} entregues, caixa {r.BudgetLeft}, dívida {s.Credit.Debt}, bugs {r.NewBugs}, contratempos {r.Setbacks}");
            var kinds = new System.Collections.Generic.Dictionary<string, int>();
            foreach (var e in s.Log.Entries)
            {
                if (e.Kind != Gameplay.LogKind.Setback && e.Kind != Gameplay.LogKind.Event && e.Kind != Gameplay.LogKind.Error) continue;
                string key = e.Kind + ": " + e.Title;
                kinds[key] = kinds.TryGetValue(key, out int n) ? n + 1 : 1;
            }
            foreach (var kv in kinds) Console.WriteLine($"   {kv.Value}x {kv.Key}");
            return 0;
        }

        /// <summary>Dia a dia da proposta segura no Normal com a equipe inicial: onde cada pessoa está e a stamina.</summary>
        static int Trace()
        {
            var company = Gameplay.Company.New(Gameplay.Difficulty.Normal);
            company.Accept(company.Offers[0].id);
            var def = company.CreateProject();
            def.seed = 7100;
            var s = new Gameplay.GameState(def);
            s.UseCredit(company.CreateCredit());
            int day = -1;
            for (int i = 0; i < 2000 && Gameplay.AutoPlayer.Step(s, true); i++)
            {
                if (s.Day == day) continue;
                day = s.Day;
                var sb = new System.Text.StringBuilder($"d{s.Day} ");
                foreach (var col in s.Board.Columns)
                {
                    sb.Append(col.Def.shortTitle).Append('[');
                    foreach (var c in col.Cards) sb.Append(c.Id).Append(col.Kind == Gameplay.ColumnKind.Work ? ":" + c.Remaining[col.WorkStage] : "").Append(' ');
                    sb.Append("] ");
                }
                foreach (var d in s.Team.Members) sb.Append($"{d.Name}@{d.CardId}/{d.Stamina} ");
                Console.WriteLine(sb);
            }
            return 0;
        }

        /// <summary>Previsão das 3 propostas do mural (ADR-0043), para balancear valores e prazos.</summary>
        static int PrintForecasts()
        {
            foreach (var d in Gameplay.Difficulties.All)
            {
                foreach (int contracts in new[] { 0, 2, 4 })
                {
                    var company = Gameplay.Company.New(d);
                    company.Data.completed = contracts;
                    // Do 2º contrato em diante, a equipe de 5 da Partida rápida simula uma empresa que já contratou.
                    if (contracts > 0) company.Data.team = new System.Collections.Generic.List<Gameplay.DeveloperDef>(Gameplay.TeamContent.CreateTeam().members);
                    Console.WriteLine($"-- campanha {d}, contrato {contracts}: caixa {company.Cash}, folha {company.Payroll}/dia, crédito {company.CreditLimit}");
                    foreach (var offer in company.Offers)
                    {
                        var f = company.ForecastOf(offer, 20);
                        Console.WriteLine($"   {offer.fit,-10} {offer.projectName,-18} {offer.cards} cartões/{offer.days} dias R$ {offer.value}: {f.OnTime}/{f.Runs} no prazo, " +
                                          $"média {f.AverageDays:0.0} dias, {f.DeliveredRate:P0} entregue, lucro {f.AverageProfit}");
                    }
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
