using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>
    /// Beta.67: o preço das propostas paga o escopo, não a folga; o pedido urgente fora do escopo aumenta o contrato,
    /// e o imprevisto (correção crítica) não; os rivais do ranking têm nomes fictícios.
    /// </summary>
    public class ScopeAndOffersTests
    {
        static readonly Difficulty[] All = { Difficulty.Facil, Difficulty.Normal, Difficulty.Dificil, Difficulty.Pesadelo };

        [Test]
        public void Offers_PlanProfit_GrowsWithRisk_ButTheBoldOneDoesNotRunAway()
        {
            foreach (var difficulty in All)
            {
                var c = Company.New(difficulty);
                int weekly = c.WeeklyOperatingCost;
                var profit = c.Offers.Select(o => o.value - weekly * o.plannedWeeks).ToArray();

                // Beta.76: o lucro no plano é modesto em todas; a diferença entre elas vem da margem e da multa.
                foreach (int p in profit) Assert.Greater(p, 0, difficulty + ": entregar no plano dá lucro.");
                Assert.Less(profit[2], profit[0] * 4, difficulty + ": a Ambiciosa não vale várias Seguras só por ter mais folga.");
            }
        }

        [Test]
        public void Offers_PayThePlannedWeeks_AndTheReserveCostsProfit()
        {
            foreach (var difficulty in All)
            {
                var c = Company.New(difficulty);
                foreach (var o in c.Offers)
                {
                    Assert.GreaterOrEqual(o.value, c.WeeklyOperatingCost * o.plannedWeeks,
                        difficulty + " " + o.fit + ": entregar nas semanas planejadas paga a folha.");
                    Assert.Less(o.value * 100 / (c.WeeklyOperatingCost * o.days), 160,
                        difficulty + " " + o.fit + ": beta.76, a reserva não vira lucro grande.");
                }
            }
        }

        [Test]
        public void Offers_SameScope_MoreReserve_DoesNotPayTheFullMargin()
        {
            var c = Company.New(Difficulty.Pesadelo);
            var bold = c.Offers[2];
            int weekly = c.WeeklyOperatingCost;
            int reserve = bold.days - bold.plannedWeeks;
            Assert.Greater(reserve, 0);
            int fullMargin = weekly * bold.days * OfficeContent.WeeklyMarginPercent(bold.fit) / 100;
            Assert.Less(bold.value, fullMargin, "A reserva cobra metade da folha, não a margem inteira.");
        }

        /// <summary>Contrato da campanha com um evento no dia 1 que põe um cartão do tipo pedido em A Fazer.</summary>
        static (Company company, GameState board) ContractWithInjected(CardKind kind)
        {
            var c = Company.New(Difficulty.Normal);
            Assert.IsTrue(c.Accept(c.Offers[1].id));
            var def = c.CreateProject();
            def.campaignEvents = null; // só o evento do teste
            def.events = new[]
            {
                new EventDef
                {
                    id = "ev-teste", day = 1, title = "Teste", description = "Teste", target = EventTarget.None,
                    injectCard = new CardDef("KF-99", "Pedido", "Pedido", kind, 1, 1),
                    options = new[] { new EventOptionDef { label = "Entra", outcome = OutcomeKind.Correct, effect = EventEffect.InjectCard, columnId = Phase1Content.Todo } }
                }
            };
            var board = new GameState(def);
            board.UseCompanyCash();
            board.Begin();
            Assert.AreEqual(GamePhase.Event, board.Phase, "O evento abre na semana 1.");
            board.ChooseOption(0);
            Assert.IsNotNull(board.Board.Find("KF-99"));
            return (c, board);
        }

        [Test]
        public void UrgentRequest_OutsideTheScope_IncreasesTheContract()
        {
            var (c, board) = ContractWithInjected(CardKind.Urgente);
            int original = board.Def.contractValue;

            Assert.AreEqual(1, board.ScopeAdditions.Count);
            Assert.Greater(board.ScopeCardValue, 0);
            Assert.AreEqual(original + board.ScopeCardValue, board.ContractValueWithScope);

            var result = AutoPlayer.PlayToEnd(board);
            Assert.AreEqual(board.Def.cards.Length + 1, result.ContractCards, "O pedido conta como entrega do contrato.");
            Assert.AreEqual(board.ScopeCardValue, result.ScopeAddedValue);

            var s = c.Settle(result);
            Assert.AreEqual(original + board.ScopeCardValue, s.value, "O acerto usa o valor com o aditivo.");
            Assert.AreEqual(board.ScopeCardValue, s.scopeAdded);
            if (s.completed) Assert.AreEqual(s.value, s.earned, "Entregue tudo, o cliente paga o contrato com o aditivo.");
        }

        [Test]
        public void CriticalFix_IsASetback_AndDoesNotChangeTheContract()
        {
            var (_, board) = ContractWithInjected(CardKind.Critico);

            Assert.AreEqual(0, board.ScopeAdditions.Count);
            Assert.AreEqual(board.Def.contractValue, board.ContractValueWithScope);
            var result = AutoPlayer.PlayToEnd(board);
            Assert.AreEqual(board.Def.cards.Length, result.ContractCards, "A correção não é entrega contratada.");
            Assert.AreEqual(0, result.ScopeAddedValue);
        }

        [Test]
        public void ScopeAddition_IsRebuiltByTheJournal()
        {
            var (_, board) = ContractWithInjected(CardKind.Urgente);
            var again = new GameState(board.Def);
            again.Replay(board.Journal);
            Assert.AreEqual(board.ScopeAddedValue, again.ScopeAddedValue);
        }

        [Test]
        public void ScopeAddition_BelongsToThePhaseItWasRequestedIn()
        {
            var def = TeamContent.Create();
            def.seed = 3;
            def.totalDays = 18;
            def.startBudget = 100000;
            def.cards = new[]
            {
                new CardDef("A", "Cartão A", "", CardKind.Funcionalidade, 1, 1) { milestone = 1 },
                new CardDef("B", "Cartão B", "", CardKind.Funcionalidade, 1, 1) { milestone = 0 }
            };
            def.risk = new RiskDef(0, 0, 0);
            def.setbackChance = 0;
            def.clientReviewChance = 0;
            def.team.absenceChance = 0;
            def.team.vacationChance = 0;
            def.weekly = def.weeklyPlanning = def.progressiveContracts = def.projectResults = def.sequentialDelivery = def.team.weekly = true;
            def.contractValue = 10000;
            def.contractFinePercent = 20;
            MilestoneRules.Build(def, def.contractValue, weeklyMilestone: true);
            def.events = new[]
            {
                new EventDef
                {
                    id = "ev-teste", day = 1, title = "Teste", description = "Teste", target = EventTarget.None,
                    injectCard = new CardDef("KF-99", "Pedido", "Pedido", CardKind.Urgente, 1, 1),
                    options = new[] { new EventOptionDef { label = "Entra", outcome = OutcomeKind.Correct, effect = EventEffect.InjectCard, columnId = Phase1Content.Todo } }
                }
            };
            var state = new GameState(def);
            state.UseAutomaticStaffing();
            state.Begin();
            Assert.AreEqual(GamePhase.Event, state.Phase);
            state.ChooseOption(0);
            Assert.AreEqual(1, state.ScopeAdditions.Count);
            Assert.AreEqual((0, 2, 0), state.ContractProgress(), "O pedido entra na fase em que foi pedido.");
            Assert.AreEqual(3, state.ContractCardCount);

            for (int i = 0; i < 80 && state.Phase != GamePhase.PhaseAccepted; i++) AutoPlayer.Step(state, true);
            Assert.AreEqual(GamePhase.PhaseAccepted, state.Phase);
            var partial = state.BuildPhaseResult();
            Assert.AreEqual(2, partial.Delivered, "O aceite parcial inclui o pedido entregue.");
            Assert.AreEqual(2, partial.TotalCards, "O aditivo integra o escopo da primeira fase.");
            Assert.AreEqual(1, partial.MilestoneCards, "A contagem para o valor da parcela continua usando o escopo original.");
            Assert.IsTrue(state.ConfirmPhaseDelivery());
            Assert.IsTrue(state.OpenNextPhase());

            Assert.AreEqual(1, state.Board.DoneColumn.Count, "O aditivo entregue continua em Pronto para valer no acerto.");
            Assert.AreEqual(1, state.PhaseCards, "A fase II mostra só o cartão dela.");
            Assert.AreEqual((0, 1, 2), state.ContractProgress(), "O aditivo conta no projeto, não na fase II.");
        }

        [Test]
        public void Rivals_HaveFictionalNames_AndOldSavesAreRenamed()
        {
            var fresh = Ranking.StartCampaign();
            var saved = Ranking.StartCampaign();
            foreach (var rival in saved) rival.name = "NOME ANTIGO";

            Ranking.Upgrade(saved, 3);

            CollectionAssert.AreEqual(fresh.Select(r => r.name), saved.Select(r => r.name), "O save antigo ganha os nomes novos.");
            CollectionAssert.AllItemsAreUnique(fresh.Select(r => r.name));
            Assert.AreEqual(fresh[0].reputation, saved[0].reputation, "Trocar o nome não mexe nos pontos.");
        }
    }
}
