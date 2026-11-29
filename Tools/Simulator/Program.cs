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
            if (Array.IndexOf(args, "sem-catalogo") > 0) Gameplay.GameState.CampaignEventChance = 0;
            string dir = args.Length > 1 ? args[1] : DefaultDir;

            if (command == "write") return Write(dir);
            if (command == "check") return Check(dir);
            if (command == "weekly") return WeeklyBalance(args);
            if (command == "forecast") return PrintForecasts();
            if (command == "diag") return Diagnose(args.Length > 1 ? args[1] : "Pesadelo");
            if (command == "trace") return Trace();
            if (command == "profiles") return Profiles();
            if (command == "scenario") return Scenarios();
            if (command == "tiers") return Tiers(Array.IndexOf(args, "segura-no-inicio") > 0, args.Length > 1 && args[args.Length - 1] != "segura-no-inicio" ? args[args.Length - 1] : "cresce");
            if (command == "probe") return Probe();
            if (command == "rating") return Rating(args.Length > 1 ? args[1] : "cresce");
            if (command == "econ") return Econ(args.Length > 1 ? args[1] : "Normal", args.Length > 2 ? args[2] : "cresce", args.Length > 3 ? int.Parse(args[3]) : 0);
            if (command == "tools") return ToolsReport(args.Length > 1 ? int.Parse(args[1]) : 40);

            Console.Error.WriteLine("Uso: dotnet run --project Tools/Simulator -- [write|check|forecast] [pasta]");
            return 2;
        }

        /// <summary>Compara os três contratos semanais em cada porte e dificuldade.</summary>
        static int WeeklyBalance(string[] args)
        {
            const int runs = 64;
            int seed = args.Length > 1 ? int.Parse(args[1]) : Gameplay.Forecast.SeedBase;
            bool deadlineProbe = args.Length > 2 && args[2] == "gigante";
            foreach (var difficulty in Gameplay.Difficulties.All)
            foreach (var tier in Gameplay.Tiers.All)
            {
                if (deadlineProbe && (difficulty != Gameplay.Difficulty.Pesadelo || tier.Level != Gameplay.Tiers.Giant)) continue;
                var company = Gameplay.Company.New(difficulty);
                company.Data.tier = tier.Level;
                int count = 3 + tier.Level;
                while (company.Data.team.Count < count)
                {
                    int i = company.Data.team.Count;
                    var level = i >= 6 ? Gameplay.Seniority.Senior : Gameplay.Seniority.Pleno;
                    var area = i % 3 == 2 ? Gameplay.Skill.Testing : Gameplay.Skill.Development;
                    company.Data.team.Add(new Gameplay.DeveloperDef("sim" + i, "Pessoa " + i, level, area, 0));
                }
                var team = company.BuildTeamDef().WithoutTools();
                foreach (var offer in Gameplay.OfficeContent.OffersFor(tier.Level * 4, difficulty: difficulty,
                    team: team, maxTemplate: Gameplay.Tiers.TemplateFor(tier.Level), tier: tier.Level))
                {
                    if (deadlineProbe && offer.fit != Gameplay.OfferFit.Ambiciosa) continue;
                    int first = deadlineProbe ? 24 : offer.days;
                    int last = deadlineProbe ? 28 : offer.days;
                    for (int weeks = first; weeks <= last; weeks++)
                    {
                        offer.days = weeks;
                        int cash = company.Cash + offer.Deposit + company.Payroll * tier.Level * 2;
                        var f = Gameplay.Forecast.Of(offer, cash, runs, difficulty, team, true, seed);
                        Console.WriteLine($"{difficulty,-9} porte {tier.Level} {offer.fit,-10}: {offer.days,2} sem. | {f.OnTime,2}/{runs} | lucro {f.AverageProfit,8} | valor {offer.value} | base {offer.plannedWeeks} + reserva {offer.ReserveWeeks}");
                    }
                }
            }
            return 0;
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
            s.UseCompanyCash();
            var r = Gameplay.AutoPlayer.PlayToEnd(s, true);
            Console.WriteLine($"{d}: {r.Reason}, dia {r.DaysUsed}/{def.totalDays}, {r.Delivered}/{r.TotalCards} entregues, caixa {r.BudgetLeft}, bugs {r.NewBugs}, contratempos {r.Setbacks}");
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
            s.UseCompanyCash();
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

        static int Scenarios()
        {
            int failures = 0;
            foreach (var difficulty in Gameplay.Difficulties.All)
            foreach (var target in Gameplay.Tiers.All)
            {
                var company = Gameplay.DevTools.NewScenario(difficulty);
                while (Gameplay.DevTools.AdvanceScenario(company, target.Level, Gameplay.DevTools.ScenarioSeed)) { }
                bool ready = Gameplay.DevTools.ScenarioReady(company, target.Level);
                if (!ready) failures++;
                Console.WriteLine($"{difficulty} | {target.Short} | {ready} | {company.Data.completed}/{company.Data.Contracts} contratos | {company.Data.team.Count} pessoas | {company.Data.promotions} promoções | {company.Data.upgrades.Count} melhorias | {company.Data.aiPlan} | caixa {company.Cash}");
            }
            return failures == 0 ? 0 : 1;
        }

        /// <summary>Registra a aprendizagem inicial e a corrida por reputação em campanhas com ritmos diferentes.</summary>
        static int Profiles()
        {
            var labels = new[] { "iniciante", "regular", "consistente" };
            for (int profile = 0; profile < labels.Length; profile++)
            foreach (var difficulty in Gameplay.Difficulties.All)
            for (int seed = 0; seed < 4; seed++)
            {
                var company = Gameplay.Company.New(difficulty);
                int topThree = 0, topOne = 0, giant = 0, first = 0;
                for (int k = 1; k <= 24 && !company.IsBankrupt; k++)
                {
                    Prepare(company);
                    var offers = company.Offers;
                    int fit = k <= 2 || profile == 0 && company.Tier < Gameplay.Tiers.Small ? 0 : 1;
                    if (profile == 2 && company.Tier >= Gameplay.Tiers.Small && k % 2 == 0) fit = 2;
                    if (!company.Accept(offers[fit].id)) break;
                    var def = company.CreateProject();
                    def.seed = 6100 + seed * 100 + k;
                    var state = new Gameplay.GameState(def);
                    state.UseCompanyCash();

                    if (profile == 0 && (k == 1 || k % 3 == 0))
                    {
                        state.Begin();
                        for (int week = 0; week < (k == 1 ? 2 : 1) && state.CanAct; week++)
                            state.EndDay();
                    }

                    var result = Gameplay.AutoPlayer.PlayToEnd(state, profile != 0);
                    if (result == null) throw new InvalidOperationException("Campanha não terminou.");
                    var settlement = company.Settle(result);
                    if (k == 1 && settlement.completed) first = result.DaysUsed;
                    if (topThree == 0 && company.Position <= 3) topThree = k;
                    if (topOne == 0 && company.Position == 1) topOne = k;
                    if (giant == 0 && company.Tier >= Gameplay.Tiers.Giant) giant = k;
                }
                Console.WriteLine($"{labels[profile]} | {difficulty} | semente {seed} | primeiro {first} | top3 {topThree} | top1 {topOne} | gigante {giant} | {company.Data.completed}/{company.Data.Contracts} | rep {company.ReputationPoints} | caixa {company.Cash} | falida {company.IsBankrupt}");
            }
            return 0;
        }

        /// <summary>
        /// Campanha inteira jogada por um robô cuidadoso (ADR-0055): em que contrato a empresa chega a cada porte,
        /// em cada dificuldade, com 4 sementes. O robô pega a proposta no tamanho, assina o que falta, promove,
        /// contrata com folga de caixa e quita empréstimos.
        /// </summary>
        /// <param name="strategy">cresce (contrata, promove e compra), so-contrata (sem promover) ou parada (nunca mexe na equipe).</param>
        static int Tiers(bool safeStart, string strategy)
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
                        Prepare(c, strategy);
                        var offers = c.Offers;
                        var pick = offers[safeStart && c.Tier == Gameplay.Tiers.Garage ? 0 : 1];
                        if (!c.Accept(pick.id)) break;
                        var def = c.CreateProject();
                        def.seed = 5000 + seed * 100 + k;
                        var s = new Gameplay.GameState(def);
                        s.UseCompanyCash();
                        var r = Gameplay.AutoPlayer.PlayToEnd(s, true);
                        int before = c.Tier;
                        c.Settle(r);
                        for (int t = before + 1; t <= c.Tier; t++) reached[t] = k;
                    }
                    var sb = new System.Text.StringBuilder($"{strategy} {d,-9} semente {seed}: ");
                    for (int t = 1; t < reached.Length; t++) sb.Append($"{Gameplay.Tiers.All[t].Name}={(reached[t] == 0 ? "-" : reached[t].ToString())}  ");
                    sb.Append($"| {c.Data.team.Count}p | {c.Data.completed}/{c.Data.Contracts} entregues, {c.Data.campaignWeeksPlayed} sem., último {c.Last?.total} cartões em {c.Last?.days}/{c.Last?.deadline} sem., caixa {c.Cash}, rep {c.Data.reputation}, {c.Position}º{(c.IsBankrupt ? ", FALIU" : "")}");
                    Console.WriteLine(sb);
                }
            }
            return 0;
        }

        /// <summary>ADR-0106: nota do cliente contra a pontuação antiga, contrato a contrato, para calibrar a reputação.</summary>
        static int Rating(string strategy)
        {
            var starsCount = new int[6];
            long oldSum = 0, newSum = 0;
            int contracts = 0;
            for (int seed = 0; seed < 4; seed++)
            {
                var c = Gameplay.Company.New(Gameplay.Difficulty.Normal);
                for (int k = 1; k <= 25 && !c.IsBankrupt; k++)
                {
                    Prepare(c, strategy);
                    var pick = c.Offers[1];
                    if (!c.Accept(pick.id)) break;
                    var def = c.CreateProject();
                    def.seed = 5000 + seed * 100 + k;
                    var s = new Gameplay.GameState(def);
                    s.UseCompanyCash();
                    var r = Gameplay.AutoPlayer.PlayToEnd(s, true);
                    int tier = c.Tier;
                    var st = c.Settle(r);
                    var g = r.Rating;
                    int gain = st.reputationAfter - st.reputationBefore;
                    oldSum += r.Score; newSum += gain; contracts++;
                    if (g != null) starsCount[g.stars]++;
                    if (seed == 0) Console.WriteLine($"{k,2} {Gameplay.Tiers.Get(tier).Short,-13} {st.total,2} cartões {st.days,2}/{st.deadline,2} sem. bugs {r.NewBugs,2} ajustes {r.ClientReviews} eventos {r.ClientEvents}({r.ClientRelation:+0;-0;0}) | prazo {g?.deadline} qual {g?.quality} com {g?.communication} valor {g?.value} = {g?.stars}★ | antiga {r.Score,6} ({r.Score / System.Math.Max(1, st.total),4}/cartão) nova {gain,6} | decisões {s.DecisionsRaised}/{s.DecisionLimit} falas {s.VoicesHeard} risco {s.BugRiskPercent}% prazo+{s.DeadlineBonusWeeks}| {c.Position}º");
                }
                Console.WriteLine($"semente {seed}: {Gameplay.Tiers.Get(c.Tier).Short}, {c.Data.completed}/{c.Data.Contracts} entregues, {c.Position}º, reputação {c.ReputationPoints}");
            }
            Console.WriteLine($"estrelas 1..5: {starsCount[1]} {starsCount[2]} {starsCount[3]} {starsCount[4]} {starsCount[5]} | média antiga {oldSum / System.Math.Max(1, contracts)} nova {newSum / System.Math.Max(1, contracts)}");
            return 0;
        }

        /// <summary>Beta.76: uma campanha contrato a contrato, para calibrar prazo, valor e lucro por porte.</summary>
        static int Econ(string difficulty, string strategy, int seed)
        {
            var d = (Gameplay.Difficulty)Enum.Parse(typeof(Gameplay.Difficulty), difficulty);
            var c = Gameplay.Company.New(d);
            long value = 0, profit = 0;
            for (int k = 1; k <= 30 && !c.IsBankrupt; k++)
            {
                Prepare(c, strategy);
                var pick = c.Offers[1];
                if (!c.Accept(pick.id)) break;
                var def = c.CreateProject();
                def.seed = 5000 + seed * 100 + k;
                var s = new Gameplay.GameState(def);
                s.UseCompanyCash();
                var r = Gameplay.AutoPlayer.PlayToEnd(s, true);
                int tier = c.Tier;
                var st = c.Settle(r);
                value += st.value;
                profit += st.Profit;
                Console.WriteLine($"{k,2} {Gameplay.Tiers.Get(tier).Short,-13} {c.Data.team.Count}p {st.total,2} cartões plano {pick.plannedWeeks,2} usou {st.days,2}/{st.deadline,2} sem. valor {st.value,9} custo {st.cost,9} lucro {st.Profit,9} ({(st.value == 0 ? 0 : 100 * st.Profit / st.value),3}%) multa {st.fine,7} caixa {c.Cash,10}");
            }
            Console.WriteLine($"lucro/valor da campanha: {(value == 0 ? 0 : 100 * profit / value)}%");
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
                (Gameplay.Difficulty.Normal, Gameplay.Tiers.Giant, true, Gameplay.AiPlan.Squad)
            };
            foreach (var (d, tier, bigTeam, ai) in scenarios)
            {
                {
                    var c = Gameplay.Company.New(d);
                    Gameplay.DevTools.JumpToTier(c, tier);
                    if (bigTeam) c.Data.team = new System.Collections.Generic.List<Gameplay.DeveloperDef>(Gameplay.TeamContent.CreateTeam().members);
                    c.Data.aiPlan = ai;
                    var offer = c.Offers[1];
                    var required = new System.Collections.Generic.List<string>();
                    Console.WriteLine($"-- {d} · {Gameplay.Tiers.Get(tier).Short} · {c.Data.team.Count} pessoas · IA {ai} · {offer.projectName} · {offer.cards} cartões/{offer.days} dias · R$ {offer.value}");

                    var baseline = Run(c, offer, required, new string[0], runs);
                    Print("sem melhorias", baseline, baseline, 0);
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
            c.Data.upgrades = new System.Collections.Generic.List<string>(required);
            foreach (var id in extra)
            {
                if (!c.Data.upgrades.Contains(id)) c.Data.upgrades.Add(id);
            }
            return c.ForecastOf(offer, runs);
        }

        static void Print(string name, Gameplay.OfferForecast f, Gameplay.OfferForecast baseline, int price)
        {
            int delta = f.AverageProfit - baseline.AverageProfit;
            string payback = price > 0 && delta > 0 ? $" · se paga em {(price + delta - 1) / delta} projeto(s)" : price > 0 ? " · NÃO SE PAGA" : "";
            Console.WriteLine($"   {name,-34} {f.OnTime,3}/{f.Runs} no prazo · {f.AverageDays,5:0.0} dias · {f.DeliveredRate,4:P0} · lucro {f.AverageProfit,7} ({delta:+#;-#;0}){payback}");
        }

        /// <summary>
        /// Procura semanas que não andam (beta.71): joga contratos de todos os portes e mostra cada vez que um cartão numa
        /// coluna de trabalho espera dependência (a semana fica bloqueada) ou que encerrar a semana não muda nada.
        /// </summary>
        static int Probe()
        {
            int contracts = 0, blocked = 0, stuck = 0;
            var seen = new System.Collections.Generic.HashSet<string>();
            foreach (var d in Gameplay.Difficulties.All)
            for (int tier = 0; tier <= Gameplay.Tiers.Max; tier++)
            for (int pick = 0; pick < 3; pick++)
            for (int seed = 0; seed < 6; seed++)
            {
                var c = Gameplay.Company.New(d);
                Gameplay.DevTools.JumpToTier(c, tier);
                c.Data.completed = 3 + tier * 3;
                c.Data.team = Gameplay.Tiers.MarketTeam(tier);
                if (!c.Accept(c.Offers[pick].id)) continue;
                var def = c.CreateProject();
                def.seed = 800 + seed;
                var s = new Gameplay.GameState(def);
                s.UseCompanyCash();
                contracts++;
                for (int guard = 0; guard < 4000; guard++)
                {
                    if (s.Phase == Gameplay.GamePhase.Playing && s.Def.weeklyFlow && s.WorkWaitingForDependency() is Gameplay.Card w)
                    {
                        blocked++;
                        var dep = s.Board.Find(w.Def.dependsOn);
                        string key = d + "/" + tier + "/" + pick + "/" + seed + "/" + w.Id;
                        if (seen.Add(key) && seen.Count <= 25)
                        {
                            var adj = new System.Collections.Generic.List<string>();
                            foreach (var a in s.Board.AllCards) if (a.Def.acceptanceFor == dep.Id) adj.Add(a.Id + (a.IsDelivered ? "(ok)" : "@" + s.Board.Columns[a.ColumnIndex].Def.id));
                            Console.WriteLine($"BLOQUEIO {key} sem {s.Day}: {w.Id} em {s.Board.Columns[w.ColumnIndex].Def.id} espera {dep.Id} em {s.Board.Columns[dep.ColumnIndex].Def.id} entregue={dep.IsDelivered} ajustes=[{string.Join(",", adj)}] fase={s.ContractPhaseIndex}");
                        }
                    }
                    if (s.Phase == Gameplay.GamePhase.Playing)
                    {
                        int day = s.Day, played = s.DaysPlayed;
                        var phase = s.Phase;
                        // Mesmo caminho do jogador: as jogadas do robô e, no fim, Encerrar semana.
                        bool wantsEnd = WouldEnd(s);
                        if (wantsEnd)
                        {
                            var r = s.EndDay();
                            if (r == null && s.Phase == phase && s.Day == day && s.DaysPlayed == played)
                            {
                                stuck++;
                                if (stuck <= 10) Console.WriteLine($"PAROU {d}/{tier}/{pick}/{seed} sem {s.Day}: Encerrar semana não mudou nada");
                                if (!Gameplay.AutoPlayer.Step(s, true)) break;
                            }
                            continue;
                        }
                    }
                    if (!Gameplay.AutoPlayer.Step(s, true)) break;
                }
            }
            Console.WriteLine($"{contracts} contratos, {blocked} semanas com cartão esperando dependência no trabalho, {stuck} cliques sem efeito");
            return 0;
        }

        /// <summary>O robô encerraria a semana agora (não há jogada a fazer antes)?</summary>
        static bool WouldEnd(Gameplay.GameState s)
        {
            var b = s.Board;
            for (int i = b.Columns.Count - 2; i >= 0; i--)
                foreach (var card in b.Columns[i].Cards)
                    if (s.Preview(card.Id, i + 1).Ok) return false;
            return true;
        }

        static void Prepare(Gameplay.Company c, string strategy = "cresce")
        {
            if (strategy == "parada") return;
            c.BuyUpgrade(Gameplay.Tools.TestKit);
            c.BuyAiPlan(Gameplay.AiPlan.Assistant);
            foreach (var m in c.Data.team.ToArray()) if (strategy == "cresce") c.Promote(m.id);
            // Menos gente que a equipe de mercado do porte: contratar vira urgente e guarda menos caixa antes de abrir a vaga.
            int reserve = c.Payroll * (c.Data.team.Count < Gameplay.Tiers.MarketTeam(c.Tier).Count ? 6 : 25);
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
                    Console.WriteLine($"-- campanha {d}, contrato {contracts}: caixa {company.Cash}, folha {company.Payroll}/dia");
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
            return total > 0 && changed == 0 ? 0 : 1;
        }
    }
}
