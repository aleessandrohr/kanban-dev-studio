using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0049 e ADR-0056: fluxo enxuto da campanha, revisão do cliente no Pronto e Tech Lead.</summary>
    public class CampaignFlowTests
    {
        static GameState Start(PhaseDefinition def, double reviewChance, params CardDef[] cards)
        {
            def.cards = cards;
            def.seed = 3;
            def.risk = new RiskDef(0, 0, 0);
            def.events = new EventDef[0];
            def.clientReviewChance = reviewChance;
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        /// <summary>Cartão sem trabalho: anda uma coluna por vez até ser entregue ou abrir um evento.</summary>
        static void Walk(GameState s, string id)
        {
            for (int guard = 0; guard < 20; guard++)
            {
                var card = s.Board.Find(id);
                if (card.IsDelivered || s.Phase != GamePhase.Playing) return;
                s.TryMove(id, card.ColumnIndex + 1);
            }
        }

        static CardDef Quick(string id) => new CardDef(id, "Cartão " + id, "", CardKind.Funcionalidade, 0, 0);

        [Test]
        public void Campaign_HasALeanFlow_WithoutReviewAndDeployColumns()
        {
            foreach (int template in new[] { ProjectTemplates.Academic, ProjectTemplates.Portal, ProjectTemplates.App })
            {
                var def = ProjectTemplates.Create(template, 5);
                var b = new Board(def.columns);

                Assert.IsFalse(b.HasReview, "Code Review virou a ferramenta de revisão por PR (ADR-0056).");
                Assert.AreEqual(2, b.WorkStages, "Só Desenvolvimento e Testes.");
                Assert.AreEqual(5, b.Columns.Count);
                foreach (var c in def.cards) Assert.AreEqual(2, c.work.Length, c.id);
            }
            Assert.AreEqual(0, ProjectTemplates.Create(ProjectTemplates.Academic, 0).clientReviewChance);
        }

        [Test]
        public void SecondContract_TurnsOnTheClientReviewInPronto()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic, ProjectTemplates.ClientReviewFrom);
            var last = def.columns[def.columns.Length - 1];

            Assert.Greater(def.clientReviewChance, 0);
            Assert.AreEqual(ColumnKind.Done, last.kind);
            Assert.IsTrue(last.clientReview);
        }

        [Test]
        public void ClientReview_OpensAnEvent_AndTheAdjustmentGoesToTheBacklogTop()
        {
            var s = Start(ProjectTemplates.Create(ProjectTemplates.Academic, 1), 1.0, Quick("A"), Quick("B"));

            Walk(s, "A");

            Assert.AreEqual(GamePhase.Event, s.Phase, "O cliente revisou e pediu ajuste.");
            Assert.AreEqual(1, s.ClientReviews);
            s.ChooseOption(0);
            var adjust = s.Board.Find("AJ-01");
            Assert.IsNotNull(adjust);
            Assert.AreEqual(0, adjust.ColumnIndex);
            Assert.IsTrue(adjust.Def.rework, "Ajuste é retrabalho: não vale pontos de entrega.");
            Assert.AreEqual(GamePhase.Playing, s.Phase);
        }

        [Test]
        public void ClientReview_OnTheLastCard_WaitsForTheDecision_AndRefusingCostsMoney()
        {
            var s = Start(ProjectTemplates.Create(ProjectTemplates.Academic, 1), 1.0, Quick("A"));
            int budget = s.Budget;

            Walk(s, "A");
            Assert.AreEqual(GamePhase.Event, s.Phase, "Não fecha a partida antes da decisão.");

            s.ChooseOption(2);
            Assert.AreEqual(GamePhase.Result, s.Phase);
            Assert.AreEqual(budget + ClientReviewContent.RefuseBudget, s.Budget);
        }

        [Test]
        public void ClientReview_IsLimitedPerProject_AndSkipsRework()
        {
            var s = Start(ProjectTemplates.Create(ProjectTemplates.Academic, 1), 1.0, Quick("A"), Quick("B"), Quick("C"), Quick("D"));
            foreach (var id in new[] { "A", "B", "C" })
            {
                Walk(s, id);
                if (s.Phase == GamePhase.Event) s.ChooseOption(0);
            }

            Assert.AreEqual(2, s.ClientReviews, "No máximo 2 pedidos por projeto.");
            Walk(s, "AJ-01");
            Assert.AreEqual(GamePhase.Playing, s.Phase, "O ajuste não passa de novo pela revisão.");
        }

        [Test]
        public void WeeklyDecisions_LeaveAQuietWeekAndKeepTheirSpacingOnReplay()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic);
            def.weekly = true;
            def.totalDays = 8;
            def.seed = 3;
            def.cards = new[] { Quick("A") };
            var option = new EventOptionDef { label = "Resolver" };
            def.events = new[]
            {
                new EventDef { id = "first", day = 2, options = new[] { option } },
                new EventDef { id = "second", day = 2, options = new[] { option } }
            };

            var state = new GameState(def);
            state.Begin();
            state.EndDay();
            Assert.AreEqual("first", state.PendingEvent?.Def.id);
            state.ChooseOption(0);
            Assert.IsNull(state.PendingEvent, "Resolver um evento devolve o controle ao jogador.");

            var resumed = new GameState(def);
            resumed.Replay(state.Journal);
            resumed.EndDay();
            Assert.AreEqual(3, resumed.Day);
            Assert.IsNull(resumed.PendingEvent, "A semana seguinte fica livre de decisões.");

            resumed.EndDay();
            Assert.AreEqual(4, resumed.Day);
            Assert.AreEqual("second", resumed.PendingEvent?.Def.id);
        }

        [Test]
        public void WeeklyClientReviews_ShareTheIntervalWithScheduledEvents()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic, ProjectTemplates.ClientReviewFrom);
            def.weekly = true;
            def.totalDays = 8;
            var state = Start(def, 1, Quick("A"), Quick("B"), Quick("C"), Quick("D"));
            def.events = new[] { new EventDef { id = "scheduled", day = 2, options = new[] { new EventOptionDef() } } };

            Walk(state, "A");
            Assert.AreEqual(1, state.ClientReviews);
            state.ChooseOption(0);
            Walk(state, "B");
            Assert.IsTrue(state.Board.Find("B").IsDelivered);
            Assert.AreEqual(1, state.ClientReviews);

            state.EndDay();
            Walk(state, "C");
            Assert.IsTrue(state.Board.Find("C").IsDelivered);
            Assert.IsNull(state.PendingEvent);

            state.EndDay();
            Assert.AreEqual("scheduled", state.PendingEvent?.Def.id);
            state.ChooseOption(0);
            Walk(state, "D");
            Assert.IsTrue(state.Board.Find("D").IsDelivered);
            Assert.AreEqual(1, state.ClientReviews);
        }

        [Test]
        public void ClassicBoard_NeverHasClientReview()
        {
            var def = TeamContent.Create();
            Assert.AreEqual(0, def.clientReviewChance);
            foreach (var c in def.columns) Assert.IsFalse(c.clientReview, c.id);
        }

        [Test]
        public void Senior_BecomesTechLead_OnlyOnePerArea()
        {
            var c = Company.New(Difficulty.Normal);
            int xp = Hiring.XpToPromote(Seniority.Senior);
            var senior = new DeveloperDef("s", "S", Seniority.Senior, Skill.Development, 8) { xp = xp };
            c.Data.team.Add(senior);
            Assert.IsFalse(c.Promote(senior.id), "Tech Lead só na grande empresa (ADR-0055).");
            c.Data.tier = Tiers.Large;

            Assert.IsTrue(c.Promote(senior.id));
            Assert.AreEqual(Seniority.TechLead, senior.seniority);
            Assert.IsTrue(c.HasTechLead);

            var other = new DeveloperDef("x", "X", Seniority.Senior, Skill.Development, 9) { xp = xp };
            c.Data.team.Add(other);
            Assert.IsFalse(c.Promote("x"), "Só um Tech Lead no Desenvolvimento.");

            var tester = new DeveloperDef("q", "Q", Seniority.Senior, Skill.Testing, 10) { xp = xp };
            c.Data.team.Add(tester);
            Assert.IsTrue(c.Promote("q"), "Testes tem o próprio Tech Lead.");
            Assert.IsTrue(c.HasTechLeadIn(Skill.Testing));
        }

        [Test]
        public void Candidates_NeverRepeatATeamName()
        {
            var c = Company.New(Difficulty.Normal);
            for (int round = 0; round < 12; round++)
            {
                c.Data.completed = round;
                var names = new System.Collections.Generic.HashSet<string>();
                foreach (var m in c.Data.team) names.Add(m.name);
                foreach (var cand in c.Candidates)
                    Assert.IsTrue(names.Add(cand.name), "Rodada " + round + ": " + cand.name + " repete um nome.");
                var next = c.Candidates[0];
                c.Data.team.Add(next);
                c.Data.hired.Add(next.id);
            }
        }

        [Test]
        public void Team_HasAtMostFourPeoplePerArea()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Giant;
            c.Data.cash = 10000000;
            for (int i = 0; c.AreaCount(Skill.Development) < CampaignRules.MaxPerArea; i++)
                c.Data.team.Add(new DeveloperDef("d" + i, "D" + i, Seniority.Junior, Skill.Development, 20 + i));
            Assert.IsTrue(c.OpenVacancy());

            Assert.IsTrue(c.AreaFull(Skill.Development));
            Assert.IsFalse(c.CanHire(new DeveloperDef("nd", "ND", Seniority.Junior, Skill.Development, 30)), "Desenvolvimento já tem 4.");
            Assert.IsTrue(c.CanHire(new DeveloperDef("nq", "NQ", Seniority.Junior, Skill.Testing, 31)), "Testes ainda tem espaço.");
            Assert.LessOrEqual(Tiers.SeatsFor(Tiers.Giant), 2 * CampaignRules.MaxPerArea, "As mesas cabem nas duas áreas.");
        }
    }
}
