using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0106, etapa 2: eventos do catálogo da campanha, limite pelo porte, efeitos no contrato e falas do quadro.</summary>
    public class CampaignEventTests
    {
        static PhaseDefinition WeeklyDef(params EventDef[] events)
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic);
            def.weekly = true;
            def.totalDays = 8;
            def.seed = 3;
            def.contractValue = 40000;
            def.cards = new[] { new CardDef("A", "Cartão A", "", CardKind.Funcionalidade, 0, 0) };
            def.events = events;
            EventTradeOffs.Apply(def);
            return def;
        }

        static GameState AtFirstEvent(PhaseDefinition def)
        {
            var s = new GameState(def);
            s.Begin();
            s.EndDay();
            Assert.AreEqual(GamePhase.Event, s.Phase);
            return s;
        }

        static EventDef OneOption(string id, EventEffect effect, int amount) => new EventDef
        {
            id = id, day = 2, concept = Concept.Impedimentos,
            options = new[] { new EventOptionDef { label = "Escolher", effect = effect, effectAmount = amount, outcome = OutcomeKind.Correct } }
        };

        [Test]
        public void Catalog_GrowsWithTheTier_AndEveryOptionHasText()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic);
            def.contractValue = 40000;
            var startup = CampaignEvents.For(def, Tiers.Garage).Select(e => e.id).ToArray();
            CollectionAssert.AreEquivalent(new[] { CampaignEvents.Approval, CampaignEvents.Priority, CampaignEvents.Addendum }, startup);
            var large = CampaignEvents.For(def, Tiers.Large);
            Assert.AreEqual(8, large.Length);
            foreach (var ev in large)
            {
                Assert.IsTrue(GameText.Has("eventos.campanha." + ev.id.Substring(5) + ".title"), ev.id);
                Assert.GreaterOrEqual(ev.options.Length, 2, ev.id);
                Assert.AreEqual(OutcomeKind.Correct, ev.options[0].outcome, ev.id);
                foreach (var o in ev.options)
                {
                    Assert.IsFalse(string.IsNullOrEmpty(o.explanation) || o.explanation.StartsWith("eventos."), ev.id + ": " + o.label);
                    Assert.IsFalse(string.IsNullOrEmpty(o.detail) || o.detail.StartsWith("eventos."), ev.id + ": " + o.label);
                }
            }
            Assert.IsTrue(large.Single(e => e.id == CampaignEvents.Api).options.Any(o => o.budgetDelta < 0), "O suporte do fornecedor custa dinheiro na escala do contrato.");
        }

        [Test]
        public void ContextualCatalog_HasThreeChoicesAndPreservesLegacyIndexes()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic);
            def.contractValue = 40000;
            var legacy = CampaignEvents.For(def, Tiers.Large);
            var revised = CampaignEvents.For(def, Tiers.Large, contextual: true);
            CollectionAssert.IsSubsetOf(new[] { CampaignEvents.TestingQueue, CampaignEvents.Demo }, revised.Select(e => e.id));
            foreach (var ev in revised)
            {
                Assert.AreEqual(3, ev.options.Length, ev.id);
                Assert.AreEqual(3, ev.options.Select(o => (o.effect, o.effectAmount, o.clientDelta, o.budgetDelta, o.columnId)).Distinct().Count(), ev.id);
                foreach (var option in ev.options)
                {
                    StringAssert.DoesNotStartWith("eventos.", option.detail);
                    StringAssert.DoesNotStartWith("eventos.", option.explanation);
                }
            }
            foreach (var ev in legacy)
            {
                var newer = revised.Single(e => e.id == ev.id);
                for (int i = 0; i < ev.options.Length; i++)
                    Assert.AreEqual(ev.options[i].effect, newer.options[i].effect, ev.id);
            }
        }

        [Test]
        public void TestingQueue_OnlyAppearsWhenThereIsWorkWaitingForFullQa()
        {
            double chance = GameState.CampaignEventChance;
            GameState.CampaignEventChance = 1;
            try
            {
                var def = WeeklyDef();
                def.contextualCampaignEvents = true;
                def.cards = new[]
                {
                    new CardDef("Dev", "Pronto para testar", "", CardKind.Funcionalidade, 0, 2),
                    new CardDef("Qa1", "Teste 1", "", CardKind.Funcionalidade, 0, 4),
                    new CardDef("Qa2", "Teste 2", "", CardKind.Funcionalidade, 0, 4)
                };
                var review = CampaignEvents.For(def, Tiers.Small, contextual: true).Single(e => e.id == CampaignEvents.TestingQueue);
                def.campaignEvents = new[] { review };

                var empty = new GameState(def);
                empty.Begin();
                empty.EndDay();
                Assert.IsNull(empty.PendingEvent);

                var waiting = new GameState(def);
                waiting.Begin();
                var dev = waiting.Board.FirstWorkColumn;
                var qa = waiting.Board.LastWorkColumn;
                dev.WipLimit = 2;
                qa.WipLimit = 2;
                waiting.Board.Move(waiting.Board.Find("Dev"), dev.Index);
                waiting.Board.Move(waiting.Board.Find("Qa1"), qa.Index);
                waiting.Board.Move(waiting.Board.Find("Qa2"), qa.Index);
                waiting.EndDay();
                Assert.AreEqual(CampaignEvents.TestingQueue, waiting.PendingEvent?.Def.id);
                var resolution = waiting.ChooseOption(0);
                Assert.AreEqual(1, dev.WipLimit);
                Assert.AreEqual(review.options[0].explanation, resolution.Explanation);
            }
            finally
            {
                GameState.CampaignEventChance = chance;
            }
        }

        [Test]
        public void CampaignContracts_CarryTheCatalog_ExceptTheFirstSafeOne()
        {
            var c = Company.New(Difficulty.Normal);
            foreach (var offer in c.Offers)
            {
                var def = OfficeContent.ProjectFor(offer, 0, Difficulty.Normal, c.BuildTeamDef());
                if (!def.projectResults) continue;
                bool firstSafe = offer.stage == 0 && offer.fit == OfferFit.Segura;
                Assert.AreEqual(!firstSafe, def.campaignEvents != null && def.campaignEvents.Length > 0, offer.client);
            }
        }

        [Test]
        public void DecisionLimit_GrowsWithTheTier()
        {
            var def = WeeklyDef();
            def.campaignTier = Tiers.Garage;
            def.totalDays = 5;
            Assert.AreEqual(2, new GameState(def).DecisionLimit, "Startup: no máximo 2 decisões por contrato.");
            def.campaignTier = Tiers.Giant;
            def.totalDays = 36;
            Assert.AreEqual(12, new GameState(def).DecisionLimit, "Multinacional: uma a cada 3 semanas.");
            def.tradeOffEvents = false;
            Assert.AreEqual(int.MaxValue, new GameState(def).DecisionLimit, "Fora da campanha não há limite.");
        }

        [Test]
        public void DecisionLimit_StopsScheduledEvents()
        {
            var def = WeeklyDef(OneOption("a", EventEffect.None, 0), OneOption("b", EventEffect.None, 0), OneOption("c", EventEffect.None, 0));
            def.campaignTier = Tiers.Garage;
            def.totalDays = 12;
            var s = AtFirstEvent(def);
            for (int week = 0; week < 10 && s.Phase != GamePhase.Result; week++)
            {
                if (s.Phase == GamePhase.Event) s.ChooseOption(0);
                else s.EndDay();
            }
            Assert.AreEqual(2, s.DecisionsRaised);
        }

        [Test]
        public void ExtendDeadline_MovesTheOriginalDeadline_WithoutTouchingTheDefinition()
        {
            var def = WeeklyDef(OneOption("prazo", EventEffect.ExtendDeadline, 1));
            var s = AtFirstEvent(def);
            int before = s.FinalDeadline;
            s.ChooseOption(0);
            Assert.AreEqual(before + 1, s.FinalDeadline);
            Assert.AreEqual(1, s.DeadlineBonusWeeks);
            Assert.AreEqual(8, def.totalDays, "A definição fica igual: o replay com ela não soma de novo.");

            var resumed = new GameState(def);
            resumed.Replay(s.Journal);
            Assert.AreEqual(before + 1, resumed.FinalDeadline);
        }

        [Test]
        public void BugRisk_ChangesTheChanceForTheRestOfTheContract()
        {
            var s = AtFirstEvent(WeeklyDef(OneOption("risco", EventEffect.BugRisk, 30)));
            s.ChooseOption(0);
            Assert.AreEqual(130, s.BugRiskPercent);
            var lower = AtFirstEvent(WeeklyDef(OneOption("ideia", EventEffect.BugRisk, -25)));
            lower.ChooseOption(0);
            Assert.AreEqual(75, lower.BugRiskPercent);
        }

        [Test]
        public void ChangeContractValue_GoesToTheSettlement()
        {
            var s = AtFirstEvent(WeeklyDef(OneOption("valor", EventEffect.ChangeContractValue, 1500)));
            s.ChooseOption(0);
            Assert.AreEqual(1500, s.ContractValueDelta);
            Assert.AreEqual(s.ScopeAddedValue + 1500, s.BuildResult().ScopeAddedValue);
        }

        [Test]
        public void PrioritizeTarget_PutsTheLastBacklogCardOnTop()
        {
            var def = WeeklyDef(new EventDef
            {
                id = "prioridade", day = 2, target = EventTarget.CardInBacklog,
                options = new[] { new EventOptionDef { label = "Reordenar", effect = EventEffect.PrioritizeTarget, outcome = OutcomeKind.Correct } }
            });
            def.cards = new[]
            {
                new CardDef("A", "A", "", CardKind.Funcionalidade, 1, 1),
                new CardDef("B", "B", "", CardKind.Funcionalidade, 1, 1),
                new CardDef("C", "C", "", CardKind.Funcionalidade, 1, 1)
            };
            var s = AtFirstEvent(def);
            Assert.AreEqual("C", s.PendingEvent.Target.Id);
            s.ChooseOption(0);
            Assert.AreEqual("C", s.Board.Columns[0].Cards[0].Id);
        }

        [Test]
        public void EveryNewEffect_ShowsItsCost()
        {
            foreach (var effect in new[] { EventEffect.ExtendDeadline, EventEffect.ChangeContractValue, EventEffect.BugRisk, EventEffect.PrioritizeTarget })
            {
                string costs = EventDetails.Costs(new EventOptionDef { effect = effect, effectAmount = 10 });
                Assert.AreNotEqual(GameText.Get("eventos.costs.none"), costs, effect.ToString());
                StringAssert.DoesNotStartWith("eventos.", costs, effect.ToString());
            }
        }

        [Test]
        public void Upgrades_LowerTheChanceOfTheirEvents()
        {
            var plain = CountRaised(100);
            var protectedByReview = CountRaised(40);
            Assert.Less(protectedByReview, plain);
        }

        /// <summary>Quantas vezes o evento ligado aos bugs sai em 200 contratos, com a melhoria de bugs dada.</summary>
        static int CountRaised(int bugPercent)
        {
            int raised = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var def = WeeklyDef();
                def.seed = seed;
                def.campaignTier = Tiers.Small;
                def.totalDays = 10;
                def.cards = new[] { new CardDef("A", "A", "", CardKind.Funcionalidade, 9, 9) };
                def.campaignEvents = new[]
                {
                    new EventDef { id = "camp-x", reducedBy = "bug", options = new[] { new EventOptionDef { label = "Ok", outcome = OutcomeKind.Correct } } }
                };
                def.team = TeamContent.Create().team;
                def.team.tools = new ToolEffects { bugPercent = bugPercent };
                var s = new GameState(def);
                s.Begin();
                s.EndDay();
                if (s.Phase == GamePhase.Event) raised++;
            }
            return raised;
        }
    }
}
