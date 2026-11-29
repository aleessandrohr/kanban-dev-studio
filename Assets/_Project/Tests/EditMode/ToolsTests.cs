using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0053, ADR-0056 e ADR-0067: estações, linhas de melhoria com níveis, licenças, plano de IA e efeitos no quadro.</summary>
    public class ToolsTests
    {
        [Test]
        public void NewCompany_StartsWithoutAnyImprovement()
        {
            var c = Company.New(Difficulty.Normal);

            Assert.AreEqual(Tiers.SeatsFor(Tiers.Garage), c.Seats);
            Assert.IsTrue(c.HasFreeSeat, "A garagem tem uma mesa a mais para a primeira contratação.");
            Assert.IsEmpty(c.Data.licenses, "ADR-0067: nada vem assinado.");
            Assert.IsEmpty(c.Data.upgrades, "Nada vem comprado.");
            Assert.AreEqual(0, c.LevelsOwned);
            Assert.AreEqual(AiPlan.None, c.Data.aiPlan);
        }

        [Test]
        public void Accept_NeedsNoPurchase_AndOnlyTakesTheDeposit()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.cash = 0;
            var offer = c.Offers[0];

            Assert.IsTrue(c.Accept(offer.id), "Parte 6: nenhum contrato exige compra, nem com caixa zero.");
            Assert.AreEqual(offer.Deposit, c.Cash);
            Assert.IsEmpty(c.Data.upgrades);
        }

        [Test]
        public void EveryLine_HasLevelsInOrder_AndEveryTierUnlocksSomething()
        {
            foreach (var line in Tools.Lines)
                for (int i = 0; i < line.Levels.Length; i++)
                {
                    Assert.AreEqual(i + 1, line.Levels[i].Level, line.Id);
                    Assert.AreEqual(line.Tab, line.Levels[i].Tab, line.Id);
                    Assert.IsFalse(string.IsNullOrEmpty(line.Levels[i].Downside), line.Levels[i].Id + " sem desvantagem.");
                    if (i > 0) Assert.GreaterOrEqual(line.Levels[i].Tier, line.Levels[i - 1].Tier, line.Id + ": o nível de cima não libera antes do de baixo.");
                }
            foreach (var t in Tools.All)
                Assert.IsNotNull(Tools.LineOf(t), t.Id + " fora de uma linha.");
            for (int tier = Tiers.Micro; tier <= Tiers.Max; tier++)
                Assert.IsTrue(System.Array.Exists(Tools.All, t => t.Tier == tier), "Nada novo no porte " + Tiers.Get(tier).Name);
        }

        [Test]
        public void Level_NeedsThePreviousOne_AndTheTier()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.cash = 1000000;
            c.Data.tier = Tiers.Small;

            Assert.IsFalse(c.BuyUpgrade(Tools.Pipeline), "CI/CD é o nível II: pede o nível I (nobreak).");
            Assert.IsTrue(c.TakeNextLevel("entrega"));
            Assert.IsTrue(c.HasUpgrade(Tools.Backup));
            Assert.IsTrue(c.TakeNextLevel("entrega"));
            Assert.IsTrue(c.HasUpgrade(Tools.Pipeline));
            Assert.AreEqual(2, c.LevelOf(Tools.FindLine("entrega")));
            Assert.IsFalse(c.TakeNextLevel("entrega"), "O nível III libera só no Gigante do software.");

            c.Data.tier = Tiers.Giant;
            Assert.IsTrue(c.TakeNextLevel("entrega"));
            Assert.IsTrue(c.HasUpgrade(Tools.Platform));
            Assert.IsNull(c.NextLevel(Tools.FindLine("entrega")), "Linha completa.");
        }

        [Test]
        public void LockedLine_AppearsOnlyAtItsTier()
        {
            var c = Company.New(Difficulty.Normal);
            var team = Tools.FindLine("bemestar");

            Assert.IsFalse(c.IsLineUnlocked(team), "Bem-estar começa na microempresa.");
            Assert.IsFalse(c.CanTakeLevel(c.NextLevel(team)));
            c.Data.tier = Tiers.Micro;
            Assert.IsTrue(c.IsLineUnlocked(team));
            Assert.IsTrue(c.CanTakeLevel(c.NextLevel(team)));
        }

        [Test]
        public void Everything_IsAOneTimePurchase_InALine()
        {
            Assert.AreSame(Tools.All, Tools.Upgrades, "ADR-0073: não há assinatura, todo item é compra.");
            Assert.IsNull(Tools.Upgrade(Tools.RetiredRepo), "Parte 6: o repositório saiu.");
            Assert.IsNull(Tools.Upgrade(Tools.RetiredCloud), "Parte 6: a nuvem saiu.");
            foreach (var t in Tools.All) Assert.Greater(t.Price, 0, t.Id);
        }

        [Test]
        public void OldSave_Subscriptions_BecomePurchases_WithoutCharging()
        {
            var data = Company.New(Difficulty.Normal).Data;
            data.purchasesReady = false;
            data.licenses.AddRange(new[] { Tools.RetiredRepo, Tools.RetiredCloud, Tools.Chat, Tools.Lint, Tools.RetiredAiChat });
            data.aiPlan = AiPlan.Agent;
            int cash = data.cash;

            var c = new Company(data);

            Assert.IsEmpty(c.Data.licenses, "ADR-0073: nada continua assinado.");
            Assert.IsFalse(c.HasUpgrade(Tools.RetiredRepo) || c.HasUpgrade(Tools.RetiredCloud), "Parte 6: repositório e nuvem saíram, sem devolução para quem só assinava.");
            Assert.IsTrue(c.HasUpgrade(Tools.Chat) && c.HasUpgrade(Tools.Lint));
            Assert.IsFalse(c.Data.upgrades.Contains(Tools.RetiredAiChat), "O chat de IA saiu.");
            Assert.IsTrue(c.OwnsAiPlan(AiPlan.Assistant) && c.OwnsAiPlan(AiPlan.Agent), "O plano em uso e os de baixo contam como comprados.");
            Assert.IsFalse(c.OwnsAiPlan(AiPlan.Squad));
            Assert.AreEqual(cash, c.Cash);
        }

        [Test]
        public void AiPlans_AreBoughtInOrder_ThenSwitchedFreely()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Medium;
            c.Data.cash = 100000;

            Assert.IsFalse(c.BuyAiPlan(AiPlan.Agent), "Primeiro o assistente.");
            Assert.IsTrue(c.BuyAiPlan(AiPlan.Assistant));
            Assert.AreEqual(100000 - Tools.AiPrice(AiPlan.Assistant, c.Settings), c.Cash);
            Assert.IsTrue(c.BuyAiPlan(AiPlan.Agent));
            Assert.AreEqual(AiPlan.Agent, c.Data.aiPlan, "Comprar já passa a usar.");
            int cash = c.Cash;

            Assert.IsTrue(c.SetAiPlan(AiPlan.Assistant));
            Assert.IsTrue(c.SetAiPlan(AiPlan.None));
            Assert.AreEqual(cash, c.Cash, "Trocar entre os comprados não custa.");
            Assert.IsFalse(c.SetAiPlan(AiPlan.Squad), "Não comprado.");
            Assert.IsFalse(c.BuyAiPlan(AiPlan.Assistant), "Já comprado.");
        }

        [Test]
        public void OldSave_WithAHighLevelOnly_KeepsThatLevel()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.upgrades.Add(Tools.Pipeline);

            Assert.AreEqual(2, c.LevelOf(Tools.FindLine("entrega")), "Quem tinha o CI/CD fica no nível II.");
            Assert.AreEqual(Tools.Platform, c.NextLevel(Tools.FindLine("entrega")).Id);
        }
        [Test]
        public void Seats_GrowWithTheTier_UpToTheMaximumTeam()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.cash = 1000000;
            Assert.IsTrue(c.OpenVacancy());
            Assert.IsTrue(c.Hire(c.Candidates[0].id));
            Assert.IsFalse(c.HasFreeSeat);
            Assert.IsFalse(c.Hire(c.Candidates[0].id), "Sem estação livre.");

            c.Data.tier = Tiers.Micro;
            Assert.IsTrue(c.HasFreeSeat, "O porte novo traz uma estação a mais.");
            for (int t = 1; t <= Tiers.Max; t++) Assert.GreaterOrEqual(Tiers.SeatsFor(t), Tiers.SeatsFor(t - 1));
            Assert.AreEqual(CampaignRules.MaxTeam, Tiers.SeatsFor(Tiers.Max));
        }

        [Test]
        public void SquadOfAgents_ArrivesAtTheSoftwareGiant()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Large;
            c.Data.cash = 100000;
            c.Data.aiPlansOwned.AddRange(new[] { AiPlan.Assistant, AiPlan.Agent });
            Assert.IsFalse(c.BuyAiPlan(AiPlan.Squad));
            c.Data.tier = Tiers.Giant;
            Assert.IsTrue(c.BuyAiPlan(AiPlan.Squad));
            Assert.Greater(c.BuildTeamDef().aiDevPercent, Tools.Ai(AiPlan.Agent).DevPercent);
        }

        [Test]
        public void Dojo_CutsBugsAndRaisesXp()
        {
            var dojo = Tools.Find(Tools.Dojo).Effects;

            Assert.Less(dojo.bugPercent, 100);
            Assert.Greater(dojo.xpPercent, 100);
        }

        [Test]
        public void OldSave_WithPairProgramming_GetsTheDojo()
        {
            var data = Company.New(Difficulty.Normal).Data;
            data.upgrades.Add(Tools.RetiredPairing);

            var c = new Company(data);

            Assert.IsTrue(c.HasUpgrade(Tools.Dojo));
            Assert.IsFalse(c.Data.upgrades.Contains(Tools.RetiredPairing));
        }

        [Test]
        public void AiReview_CutsOnlyTheExtraRiskOfTheAi()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Portal, 3);
            var plain = new TeamState(def.team);
            var withReview = ProjectTemplates.Create(ProjectTemplates.Portal, 3);
            withReview.team.tools = Tools.Find(Tools.AiReview).Effects;
            var reviewed = new TeamState(withReview.team);
            var board = new Board(def.columns);

            double before = plain.AiBugModifier(plain.Members[0], true, board);
            double after = reviewed.AiBugModifier(reviewed.Members[0], true, board);

            Assert.AreEqual(1 + (before - 1) * 0.7, after, 1e-9);
        }

        [Test]
        public void Mentoring_GivesMoreXp()
        {
            var plain = Company.New(Difficulty.Normal);
            plain.Data.tier = Tiers.Small;
            var mentored = Company.New(Difficulty.Normal);
            mentored.Data.tier = Tiers.Small;
            mentored.Data.cash = 100000;
            // A mentoria é o nível II de Crescimento (ADR-0067): as duas empresas têm a retrospectiva (nível I).
            plain.Data.cash = 100000;
            Assert.IsTrue(plain.BuyUpgrade(Tools.Retro));
            Assert.IsTrue(mentored.BuyUpgrade(Tools.Retro));
            Assert.IsTrue(mentored.BuyUpgrade(Tools.Mentoring));

            DevTools.PlayContract(plain, 0, 3);
            DevTools.PlayContract(mentored, 0, 3);

            Assert.Greater(mentored.Data.team[0].xp, plain.Data.team[0].xp);
        }

        [Test]
        public void Purchases_DoNotAddToTheDailyExpense()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Micro;
            c.Data.cash = 100000;
            int payroll = c.Payroll;

            Assert.IsTrue(c.BuyUpgrade(Tools.Chat));
            Assert.IsTrue(c.BuyAiPlan(AiPlan.Assistant));

            Assert.AreEqual(payroll, c.Payroll, "ADR-0073: a despesa do dia é só a folha.");
            Assert.AreEqual(0, c.BuildTeamDef().officeCostPerDay);
            Assert.AreEqual(0, c.BuildTeamDef().aiLicensePerDay);
        }

        [Test]
        public void OldSave_WithBoughtRepositoryAndCloud_GetsTheMoneyBack()
        {
            var data = Company.New(Difficulty.Normal).Data;
            data.upgrades.AddRange(new[] { Tools.RetiredRepo, Tools.RetiredCloud });
            int cash = data.cash;

            var c = new Company(data);

            Assert.IsEmpty(c.Data.upgrades);
            Assert.AreEqual(cash + Tools.RetiredRepoPrice + Tools.RetiredCloudPrice, c.Cash, "Quem comprou na beta.42 a .45 recebe de volta.");
        }

        [Test]
        public void TestAutomation_SpeedsUpQa_WithoutBeingRequired()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.completed = 4;
            c.Data.tier = Tiers.Small;
            var app = c.Offers[1];
            Assert.AreEqual(ProjectTemplates.App, app.template);
            c.Data.cash = 100000;

            Assert.AreEqual(100, c.BuildTeamDef().tools.testPercent);
            c.BuyUpgrade(Tools.TestKit);
            Assert.AreEqual(Tools.TestKitPercent, c.BuildTeamDef().tools.testPercent);
        }

        [Test]
        public void TestKit_RaisesOutputOnlyInTesting()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic, 0);
            def.team.testToolPercent = Tools.TestKitPercent;
            def.team.focusPercent = 100; // rendimento 100%: o arredondamento não esconde o ganho
            var team = new TeamState(def.team);
            var board = new Board(def.columns);
            var card = board.Add(new CardDef("T", "T", "", CardKind.Funcionalidade, 1, 1, 2), 0);
            var qa = team.Members.Find(m => m.Def.skill == Skill.Testing);
            int dev = team.GetOutput(qa, card, board, false);
            board.Move(card, board.IndexOf(Phase1Content.Test));

            int test = team.GetOutput(qa, card, board, false);

            Assert.AreEqual(team.LevelOf(qa).output * Tools.TestKitPercent / 100, test, 1);
            Assert.Less(dev, test);
        }

        [Test]
        public void AiPlan_SetsTheStrengthOfTheAi()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.completed = 2;
            c.Data.tier = Tiers.Medium;
            Assert.IsFalse(c.BuildTeamDef().aiAvailable, "Sem plano, sem IA.");

            c.Data.cash = 100000;
            c.BuyAiPlan(AiPlan.Assistant);
            c.BuyAiPlan(AiPlan.Agent);
            var agent = c.BuildTeamDef();
            c.SetAiPlan(AiPlan.Assistant);
            var assistant = c.BuildTeamDef();

            Assert.IsTrue(agent.aiAvailable);
            Assert.Greater(agent.aiDevPercent, assistant.aiDevPercent);
            Assert.Greater(agent.aiUnreviewedBugModifier, assistant.aiUnreviewedBugModifier, "Mais ganho, mais risco sem revisão.");
        }

        [Test]
        public void Upgrades_AreBoughtOnce_AndTurnOnTheirInformation()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.IsFalse(c.ForecastVisible, "Normal não mostra a simulação.");
            c.Data.tier = Tiers.Medium;
            c.Data.cash = 100000;
            // A previsão é o nível III de Visão do fluxo (ADR-0067): alerta e CFD antes.
            Assert.IsTrue(c.BuyUpgrade(Tools.StalledUpgrade));
            Assert.IsTrue(c.BuyUpgrade(Tools.FlowDiagram));
            int cash = c.Cash;

            Assert.IsTrue(c.BuyUpgrade(Tools.ForecastUpgrade));
            Assert.IsFalse(c.BuyUpgrade(Tools.ForecastUpgrade), "Só uma vez.");
            Assert.IsTrue(c.ForecastVisible);
            Assert.AreEqual(cash - Tools.UpgradePrice(Tools.Upgrade(Tools.ForecastUpgrade), c.Settings), c.Cash);

            Assert.IsFalse(c.BuyUpgrade(Tools.StalledUpgrade), "Já comprado.");
            c.Accept(c.Offers[0].id);
            Assert.IsTrue(c.CreateProject().stalledAlert);
        }

        [Test]
        public void ToolChanges_AreBlockedDuringAContract()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.cash = 100000;
            c.Accept(c.Offers[0].id);

            Assert.IsFalse(c.BuyUpgrade(Tools.Chat));
            Assert.IsFalse(c.BuyAiPlan(AiPlan.Assistant));
            Assert.IsFalse(c.BuyUpgrade(Tools.StalledUpgrade));
        }

        // ---- ADR-0056: ferramentas que mudam o quadro ------------------------------------------

        [Test]
        public void Catalog_EveryToolHasAnEffectTextConceptAndTier()
        {
            Assert.GreaterOrEqual(Tools.All.Length, 14);
            foreach (var t in Tools.All)
            {
                Assert.IsNotEmpty(t.Name, t.Id);
                Assert.IsNotEmpty(t.Detail, t.Id);
                Assert.IsNotEmpty(t.Concept, t.Id);
                Assert.That(t.Tier, Is.InRange(Tiers.Garage, Tiers.Max), t.Id);
            }
            Assert.AreEqual("Previsão de entrega (Monte Carlo)", Tools.Upgrade(Tools.ForecastUpgrade).Name);
        }

        [Test]
        public void Effects_TopLevelOfEachLineReachesTheTeam()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Medium;
            c.Data.cash = 100000;
            c.BuyUpgrade(Tools.PullRequest);
            c.BuyUpgrade(Tools.Lint);
            c.BuyUpgrade(Tools.Backup);
            c.BuyUpgrade(Tools.Pipeline);

            var team = c.BuildTeamDef();
            var t = team.tools;

            Assert.AreEqual(75, t.bugPercent, "O nível II da revisão (PR e análise estática) já traz o total: 25% menos bugs.");
            Assert.AreEqual(60, t.delayPercent, "O CI/CD (nível II) substitui o nobreak (nível I): 40% menos atrasos.");
            Assert.IsTrue(t.codeReview);
            CollectionAssert.AreEquivalent(new[] { Tools.Lint, Tools.Pipeline }, System.Array.ConvertAll(team.activeUpgrades, u => u.Id));
            Assert.IsEmpty(team.WithoutTools().activeUpgrades);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void WeeklyDelayNotice_UsesTheSameRollToIdentifyDecisiveImprovements(bool combined)
        {
            var company = Company.New(Difficulty.Normal);
            company.Data.upgrades.Add(Tools.Backup);
            if (combined) company.Data.upgrades.Add(Tools.Retro);
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            var def = company.CreateProject();
            def.cards = new[] { new CardDef("A", "Primeira entrega", "", CardKind.Funcionalidade, 1, 1) };
            def.events = System.Array.Empty<EventDef>();
            def.risk = new RiskDef(0.6, 0, 0);
            var notices = new System.Collections.Generic.HashSet<string>();
            for (int seed = 1; seed <= 128; seed++)
            {
                def.seed = seed;
                var board = new GameState(def);
                board.ToolHelped += text => notices.Add(text);
                board.Begin();
                Assert.IsTrue(board.TryMove("A", 1).Check.Ok);
                Assert.IsTrue(board.TryMove("A", 2).Check.Ok);
                Assert.IsTrue(board.SetWeeklyAssignee("A", board.Team.Members[0].Id));
                board.EndDay();
            }
            string backup = Tools.Find(Tools.Backup).Name;
            CollectionAssert.Contains(notices, GameText.Format("quadro.tool_help.delay", backup, "A"));
            if (combined)
            {
                CollectionAssert.Contains(notices, GameText.Format("quadro.tool_help.delay",
                    backup + " + " + Tools.Find(Tools.Retro).Name, "A"));
                CollectionAssert.Contains(notices, GameText.Format("quadro.tool_help.delay", GameText.Get("quadro.tool_help.active"), "A"));
            }
            else Assert.AreEqual(1, notices.Count);
        }

        [Test]
        public void PullRequest_MakesTheAiSafer()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Portal, 3);
            var plain = new TeamState(def.team);
            var withPr = ProjectTemplates.Create(ProjectTemplates.Portal, 3);
            withPr.team.tools = Tools.Find(Tools.PullRequest).Effects;
            var reviewed = new TeamState(withPr.team);
            var board = new Board(def.columns);

            Assert.Greater(plain.AiBugModifier(plain.Members[0], true, board), reviewed.AiBugModifier(reviewed.Members[0], true, board));
        }

        [Test]
        public void QualityTools_PreventBugs_AndTheResultCountsThem()
        {
            var with = PlayWithBugs(new ToolEffects { bugPercent = 0 });
            var without = PlayWithBugs(new ToolEffects());

            Assert.Greater(without.NewBugs, 0, "Sem ferramenta, a chance de 100% gera bug.");
            Assert.AreEqual(0, without.Tools.BugsPrevented);
            Assert.AreEqual(0, with.NewBugs);
            Assert.Greater(with.Tools.BugsPrevented, 0, "O sorteio que daria bug virou bug evitado.");
        }

        [Test]
        public void Monitoring_BugsSkipTheTests()
        {
            var def = TeamContent.Create();
            def.team.tools = Tools.Find(Tools.Monitoring).Effects;
            def.risk = new RiskDef(0, 1.0, 1);
            def.events = new EventDef[0];
            // Primeira semente em que um bug escapa do QA (depende de quem testa e do sorteio).
            GameState s = null;
            GameResult r = null;
            Card bug = null;
            for (int seed = 1; seed <= 30 && bug == null; seed++)
            {
                def.seed = seed;
                s = new GameState(def);
                r = AutoPlayer.PlayToEnd(s, true);
                bug = s.Board.Find("BG-01");
            }
            Assert.IsNotNull(bug);
            Assert.AreEqual(0, bug.Def.work[1], "Bug diagnosticado não passa por Testes.");
            Assert.AreEqual(1, r.Tools.DiagnosedBugs);
        }

        [Test]
        public void Offers_DoNotShrinkWithTheCompanyTools()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Large;
            c.Data.completed = 3;
            var before = c.Offers[1];
            c.Data.cash = 100000;
            c.BuyUpgrade(Tools.Pipeline);
            c.BuyUpgrade(Tools.Ergonomics);
            c.BuyUpgrade(Tools.Lint);

            var after = c.Offers[1];

            Assert.AreEqual(before.days, after.days, "O prazo é de mercado: a ferramenta vira lucro, não prazo menor.");
            Assert.AreEqual(before.value, after.value);
        }

        [Test]
        public void Result_HasTheFlowOfEveryDay()
        {
            var def = TeamContent.Create();
            def.seed = 5;
            def.risk = new RiskDef(0, 0, 0);
            def.events = new EventDef[0];
            var s = new GameState(def);
            var r = AutoPlayer.PlayToEnd(s, true);

            Assert.AreEqual(r.DaysPlayed, r.Flow.Count);
            Assert.AreEqual(def.columns.Length, r.FlowColumns.Count);
            int last = 0;
            foreach (int n in r.Flow[r.Flow.Count - 1]) last += n;
            Assert.AreEqual(r.TotalCards, last, "O CFD conta todos os cartões do quadro a cada dia.");
        }

        static GameResult PlayWithBugs(ToolEffects tools)
        {
            var def = TeamContent.Create();
            def.team.tools = tools;
            def.risk = new RiskDef(0, 1.0, 3);
            def.events = new EventDef[0];
            def.seed = 9;
            var s = new GameState(def);
            return AutoPlayer.PlayToEnd(s, true);
        }

        [Test]
        public void OldSaves_GetSeatsAndTheOldAi()
        {
            var data = new CompanyData { completed = 3 };
            data.team.AddRange(TeamContent.CreateTeam().members);

            var c = new Company(data);

            Assert.AreEqual(5, c.Seats);
            Assert.AreEqual(AiPlan.Assistant, c.Data.aiPlan);
        }

        [Test]
        public void Tools_SurviveJsonRoundTrip()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Medium;
            c.BuyUpgrade(Tools.TestKit);
            c.Data.cash = 100000;
            c.BuyAiPlan(AiPlan.Assistant);
            c.BuyAiPlan(AiPlan.Agent);
            c.BuyUpgrade(Tools.StalledUpgrade);

            var copy = new Company(JsonUtility.FromJson<CompanyData>(JsonUtility.ToJson(c.Data)));

            Assert.IsTrue(copy.HasUpgrade(Tools.TestKit));
            Assert.AreEqual(AiPlan.Agent, copy.Data.aiPlan);
            Assert.IsTrue(copy.HasUpgrade(Tools.StalledUpgrade));
        }
    }
}
