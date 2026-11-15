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
            if (command == "tiers") return Tiers();
            if (command == "tools") return ToolsReport(args.Length > 1 ? int.Parse(args[1]) : 40);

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

        /// <summary>
        /// Campanha inteira jogada por um robô cuidadoso (ADR-0055): em que contrato a empresa chega a cada porte,
        /// em cada dificuldade, com 4 sementes. O robô pega a proposta no tamanho, assina o que falta, promove,
        /// contrata com folga de caixa e quita empréstimos.
        /// </summary>
        static int Tiers()
        {
            const int Contracts = 30;
            foreach (var d in Gameplay.Difficulties.All)
            {
                for (int seed = 0; seed < 4; seed++)
                {
                    var c = Gameplay.Company.New(d);
                    var reached = new int[Gameplay.Tiers.All.Length];
                    for (int k = 1; k <= Contracts && !c.IsBankrupt; k++)
                    {
                        Prepare(c);
                        var offers = c.Offers;
                        var pick = c.MissingFor(offers[1]).Count == 0 ? offers[1] : offers[0];
                        if (!c.Accept(pick.id)) break;
                        var def = c.CreateProject();
                        def.seed = 5000 + seed * 100 + k;
                        var s = new Gameplay.GameState(def);
                        s.UseCredit(c.CreateCredit());
                        var r = Gameplay.AutoPlayer.PlayToEnd(s, true);
                        int before = c.Tier;
                        c.Settle(r, s.Credit);
                        for (int t = before + 1; t <= c.Tier; t++) reached[t] = k;
                    }
                    var sb = new System.Text.StringBuilder($"{d,-9} semente {seed}: ");
                    for (int t = 1; t < reached.Length; t++) sb.Append($"{Gameplay.Tiers.All[t].Name}={(reached[t] == 0 ? "-" : reached[t].ToString())}  ");
                    sb.Append($"| {c.Data.completed}/{c.Data.Contracts} entregues, caixa {c.Cash}, dívida {c.TotalDebt}, rep {c.Data.reputation}, {c.Position}º{(c.IsBankrupt ? ", FALIU" : "")}");
                    Console.WriteLine(sb);
                }
            }
            return 0;
        }

        /// <summary>
        /// Quanto cada ferramenta rende (ADR-0056): a proposta no tamanho de uma empresa média com 5 pessoas, simulada
        /// <paramref name="runs"/> vezes só com as licenças obrigatórias, com cada ferramenta sozinha e com todas.
        /// Mostra no prazo, dias, bugs e lucro, e em quantos projetos a compra se paga.
        /// </summary>
        static int ToolsReport(int runs)
        {
            // (dificuldade, porte, equipe de 5 ou a inicial de 3 júniores, plano de IA)
            var scenarios = new[]
            {
                (Gameplay.Difficulty.Normal, Gameplay.Tiers.Micro, false, Gameplay.AiPlan.None),
                (Gameplay.Difficulty.Normal, Gameplay.Tiers.Micro, true, Gameplay.AiPlan.None),
                (Gameplay.Difficulty.Normal, Gameplay.Tiers.Large, true, Gameplay.AiPlan.None),
                (Gameplay.Difficulty.Normal, Gameplay.Tiers.Large, true, Gameplay.AiPlan.Agent),
                (Gameplay.Difficulty.Dificil, Gameplay.Tiers.Large, true, Gameplay.AiPlan.Assistant),
                (Gameplay.Difficulty.Normal, Gameplay.Tiers.BigTech, true, Gameplay.AiPlan.Squad)
            };
            foreach (var (d, tier, bigTeam, ai) in scenarios)
            {
                {
                    var c = Gameplay.Company.New(d);
                    Gameplay.DevTools.JumpToTier(c, tier);
                    if (bigTeam) c.Data.team = new System.Collections.Generic.List<Gameplay.DeveloperDef>(Gameplay.TeamContent.CreateTeam().members);
                    c.Data.aiPlan = ai;
                    var offer = c.Offers[1];
                    var required = Gameplay.Tools.RequiredFor(offer);
                    Console.WriteLine($"-- {d} · {Gameplay.Tiers.Get(tier).Short} · {c.Data.team.Count} pessoas · IA {ai} · {offer.projectName} · {offer.cards} cartões/{offer.days} dias · R$ {offer.value}");

                    var baseline = Run(c, offer, required, new string[0], runs);
                    Print("só obrigatórias", baseline, baseline, 0);
                    foreach (var tool in Gameplay.Tools.All)
                    {
                        if (required.Contains(tool.Id) || tool.Effects == null) continue;
                        var f = Run(c, offer, required, new[] { tool.Id }, runs);
                        Print(tool.Name, f, baseline, Gameplay.Tools.UpgradePrice(tool, c.Settings));
                    }
                    var all = new System.Collections.Generic.List<string>();
                    foreach (var tool in Gameplay.Tools.All) all.Add(tool.Id);
                    Print("TODAS", Run(c, offer, required, all.ToArray(), runs), baseline, 0);
                }
            }
            return 0;
        }

        static Gameplay.OfferForecast Run(Gameplay.Company c, Gameplay.ProjectOffer offer, System.Collections.Generic.List<string> required, string[] extra, int runs)
        {
            c.Data.licenses = new System.Collections.Generic.List<string>(required);
            c.Data.upgrades = new System.Collections.Generic.List<string>();
            foreach (var id in extra)
            {
                var t = Gameplay.Tools.Find(id);
                if (t.IsSubscription) { if (!c.Data.licenses.Contains(id)) c.Data.licenses.Add(id); }
                else c.Data.upgrades.Add(id);
            }
            return c.ForecastOf(offer, runs);
        }

        static void Print(string name, Gameplay.OfferForecast f, Gameplay.OfferForecast baseline, int price)
        {
            int delta = f.AverageProfit - baseline.AverageProfit;
            string payback = price > 0 && delta > 0 ? $" · se paga em {(price + delta - 1) / delta} projeto(s)" : price > 0 ? " · NÃO SE PAGA" : "";
            Console.WriteLine($"   {name,-34} {f.OnTime,3}/{f.Runs} no prazo · {f.AverageDays,5:0.0} dias · {f.DeliveredRate,4:P0} · lucro {f.AverageProfit,7} ({delta:+#;-#;0}){payback}");
        }

        static void Prepare(Gameplay.Company c)
        {
            foreach (var id in new[] { Gameplay.Tools.Cloud, Gameplay.Tools.TestKit }) c.SetLicense(id, true);
            if (c.IsAiUnlocked(Gameplay.AiPlan.Assistant)) c.SetAiPlan(Gameplay.AiPlan.Assistant);
            for (int i = c.Data.loans.Count - 1; i >= 0; i--) c.PayOffLoan(i);
            if (c.Data.debt > 0) c.Repay(c.Data.debt);
            foreach (var m in c.Data.team.ToArray()) c.Promote(m.id);
            int reserve = c.Payroll * 25;
            foreach (var cand in c.Candidates)
            {
                if (c.HasFreeSeat && !c.IsRecruiting && c.Cash > c.RecruitCost + reserve) c.OpenVacancy();
                if (c.HasFreeSeat && c.Cash > Gameplay.Hiring.HireCost(cand, c.Settings) + reserve) c.Hire(cand.id);
            }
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
