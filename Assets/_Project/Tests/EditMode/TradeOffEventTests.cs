using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0106, etapa 1: eventos da campanha como trocas e a nota do cliente na entrega.</summary>
    public class TradeOffEventTests
    {
        static EventDef ThreeWayEvent(string id) => new EventDef
        {
            id = id, day = 2, concept = Concept.LimiteWip,
            options = new[]
            {
                new EventOptionDef { label = "Negociar", outcome = OutcomeKind.Correct },
                new EventOptionDef { label = "Tudo junto", outcome = OutcomeKind.Wrong, budgetDelta = -500 },
                new EventOptionDef { label = "Por fora", outcome = OutcomeKind.Wrong, budgetDelta = -800 }
            }
        };

        static GameState WeeklyWith(EventDef ev, bool tradeOff)
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic);
            def.weekly = true;
            def.totalDays = 8;
            def.seed = 3;
            def.cards = new[] { new CardDef("A", "Cartão A", "", CardKind.Funcionalidade, 0, 0) };
            def.events = new[] { ev };
            if (tradeOff) EventTradeOffs.Apply(def);
            var s = new GameState(def);
            s.Begin();
            s.EndDay();
            return s;
        }

        [Test]
        public void CampaignContracts_HaveTradeOffEvents_WithoutForcedDamage()
        {
            var c = Company.New(Difficulty.Normal);
            foreach (var offer in c.Offers)
            {
                var def = OfficeContent.ProjectFor(offer, 0, Difficulty.Pesadelo, c.BuildTeamDef());
                if (!def.projectResults) continue;
                Assert.IsTrue(def.tradeOffEvents, offer.client);
                Assert.IsFalse(def.events.Any(e => e.forced), "Na campanha não há evento só de dano: " + offer.client);
            }

            var forced = new PhaseDefinition { events = new[] { new EventDef { id = "x", forced = true, options = new EventOptionDef[0] }, ThreeWayEvent("ev-gerente-wip") } };
            EventTradeOffs.Apply(forced);
            Assert.AreEqual(1, forced.events.Length);
            CollectionAssert.AreEqual(new[] { 1, 0, -1 }, forced.events[0].options.Select(o => o.clientDelta).ToArray());
        }

        [Test]
        public void TradeOffChoice_IsNotAnError_AndChangesTheClientRelation()
        {
            var s = WeeklyWith(ThreeWayEvent("ev-gerente-wip"), true);
            Assert.AreEqual(GamePhase.Event, s.Phase);

            s.ChooseOption(2);

            Assert.AreEqual(1, s.ClientEvents);
            Assert.AreEqual(-1, s.ClientRelation);
            var entry = s.Log.Entries.Last(e => e.Kind == LogKind.Event);
            Assert.IsFalse(entry.HasConcept, "A escolha não entra na nota por conceito.");
            Assert.AreEqual(0, s.Log.Errors);
        }

        [Test]
        public void OutsideTheCampaign_TheEventKeepsItsVerdict()
        {
            var s = WeeklyWith(ThreeWayEvent("ev-gerente-wip"), false);
            s.ChooseOption(2);

            var entry = s.Log.Entries.Last(e => e.Kind == LogKind.Event);
            Assert.IsTrue(entry.HasConcept);
            Assert.AreEqual(OutcomeKind.Wrong, entry.Outcome);
            Assert.AreEqual(0, s.ClientEvents, "Fora da campanha não há nota do cliente.");
        }

        [Test]
        public void ClientReview_IsATradeOff_InTheCampaign()
        {
            var ev = ClientReviewContent.For(new Card(new CardDef("A", "Tela", "", CardKind.Funcionalidade, 1, 1), 2), 1, 2, "backlog");
            EventTradeOffs.Apply(ev);
            CollectionAssert.AreEqual(new[] { 1, 0, -2 }, ev.options.Select(o => o.clientDelta).ToArray());
            Assert.IsTrue(EventTradeOffs.InvolvesClient(ev));
        }

        [Test]
        public void EveryOption_ShowsItsCostBeforeTheChoice()
        {
            var opt = new EventOptionDef { budgetDelta = -300, effect = EventEffect.AddWorkToTarget, effectAmount = 1, clientDelta = 1 };
            string costs = EventDetails.Costs(opt);
            StringAssert.Contains("300", costs);
            StringAssert.Contains(GameText.Get("eventos.costs.client_up"), costs);
            Assert.AreEqual(GameText.Get("eventos.costs.none"), EventDetails.Costs(new EventOptionDef()));
        }

        static GameResult Delivered(int cards) => new GameResult
        {
            Reason = EndReason.AllDelivered, ContractCards = cards, ContractDelivered = cards, DeadlineDays = 10, DaysPlayed = 10
        };

        [Test]
        public void ClientRating_ComesFromDeadlineQualityCommunicationAndValue()
        {
            var clean = ClientRating.Of(Delivered(10));
            Assert.AreEqual(5, clean.deadline);
            Assert.AreEqual(5, clean.quality);
            Assert.AreEqual(4, clean.value, "Tudo entregue no prazo vale 4; antes do prazo ou com aditivo vale 5.");
            Assert.IsFalse(clean.HasCommunication, "Sem evento com o cliente, a comunicação não conta.");
            Assert.AreEqual(5, clean.stars);

            var late = Delivered(10);
            late.OriginalDeadlineMissed = true;
            late.ExtensionWeeks = 2;
            late.NewBugs = 3;
            Assert.AreEqual(2, ClientRating.Of(late).deadline);
            Assert.AreEqual(3, ClientRating.Of(late).quality);

            var tense = Delivered(10);
            tense.ClientEvents = 2;
            tense.ClientRelation = -2;
            Assert.AreEqual(1, ClientRating.Of(tense).communication);
            Assert.AreEqual(4, ClientRating.Of(tense).stars, "(5 + 5 + 4 + 1) / 4 arredonda para 4.");
        }

        [Test]
        public void BoardErrors_DoNotChangeTheClientRating()
        {
            var careful = Delivered(8);
            var clumsy = Delivered(8);
            clumsy.Errors = 12;
            Assert.AreEqual(ClientRating.Of(careful).stars, ClientRating.Of(clumsy).stars);
        }

        [Test]
        public void UnfinishedContract_GetsAtMostTwoStars_AndHalfTheReputation()
        {
            var r = new GameResult { Reason = EndReason.OutOfDays, ContractCards = 10, ContractDelivered = 9 };
            var rating = ClientRating.Of(r);
            Assert.LessOrEqual(rating.stars, ClientRating.IncompleteMaxStars);
            r.Stars = rating.stars;
            Assert.AreEqual(9 * ClientRating.ReputationPerCard[rating.stars] / 2 - ClientRating.ReputationPerCard[1] / 2, ClientRating.ReputationPoints(r));

            var nothing = new GameResult { Reason = EndReason.OutOfDays, ContractCards = 10 };
            nothing.Rating = ClientRating.Of(nothing);
            nothing.Stars = nothing.Rating.stars;
            Assert.AreEqual(1, nothing.Stars, "Sem nada entregue, a nota é a mínima.");
            Assert.Less(ClientRating.ReputationPoints(nothing), 0, "Contrato abandonado tira reputação.");

            var done = Delivered(10);
            done.Stars = 5;
            Assert.AreEqual(10 * ClientRating.ReputationPerCard[5], ClientRating.ReputationPoints(done));
        }

        [Test]
        public void CampaignResult_TakesItsStarsFromTheClient_AndTheHistoryKeepsThreeStarScale()
        {
            var r = Delivered(6);
            r.Rating = ClientRating.Of(r);
            r.Stars = r.Rating.stars;
            Assert.AreEqual(3, MatchSummary.ThreeStarScale(r));
            r.Stars = 4;
            Assert.AreEqual(2, MatchSummary.ThreeStarScale(r));
            var classic = new GameResult { Stars = 2 };
            Assert.AreEqual(2, MatchSummary.ThreeStarScale(classic), "O modo avulso já conta de 0 a 3.");
        }
    }
}
