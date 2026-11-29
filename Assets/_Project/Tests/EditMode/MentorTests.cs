using KanbanFactory.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0072: Téo na campanha, uma fala por vez, uma vez por empresa, e de volta a cada mecânica nova.</summary>
    public class MentorTests
    {
        [Test]
        public void NewCompany_GetsTheOfficeIntro_ThenTheBoardIntro_OnlyOnce()
        {
            var c = Company.New(Difficulty.Normal);

            Assert.AreEqual(MentorGuide.OfficeIntro, MentorGuide.Next(c, MentorPlace.Office).Id);
            Assert.AreEqual(MentorGuide.BoardIntro, MentorGuide.Next(c, MentorPlace.Board).Id);

            c.MarkMentorSeen(MentorGuide.OfficeIntro);
            c.MarkMentorSeen(MentorGuide.BoardIntro);

            Assert.IsNull(MentorGuide.Next(c, MentorPlace.Office), "Sem mecânica nova, o mentor fica quieto.");
            Assert.IsNull(MentorGuide.Next(c, MentorPlace.Board));
        }

        /// <summary>ADR-0080: PULAR TOUR encerra a fila do lugar inteira, sem emendar a fala seguinte, e só daquele lugar.</summary>
        [Test]
        public void SkipAll_ClearsThePlaceQueue_AndLeavesTheOtherPlace()
        {
            var c = Company.New(Difficulty.Normal);
            c.Data.tier = Tiers.Large;   // libera várias falas de porte no escritório de uma vez

            MentorGuide.SkipAll(c, MentorPlace.Office);

            Assert.IsNull(MentorGuide.Next(c, MentorPlace.Office));
            Assert.AreEqual(MentorGuide.BoardIntro, MentorGuide.Next(c, MentorPlace.Board).Id, "O quadro ainda apresenta o Kanban.");
        }

        [Test]
        public void NewMechanic_BecomesATip_NotTheMentor()
        {
            var c = Company.New(Difficulty.Normal);
            c.MarkMentorSeen(MentorGuide.OfficeIntro);
            c.MarkMentorSeen(MentorGuide.BoardIntro);
            c.Data.tier = Tiers.Micro;
            c.Data.cash = 100000;

            Assert.IsNull(MentorGuide.Next(c, MentorPlace.Office), "Depois da apresentação o Téo não volta.");
            var tier = CampaignTips.Next(c, MentorPlace.Office);
            Assert.AreEqual("porte-" + Tiers.Micro, tier.Id, "Porte novo vira dica no escritório.");
            StringAssert.Contains(c.CurrentTier.Name.ToLowerInvariant(), tier.Text(c));
            c.MarkMentorSeen(tier.Id);

            Assert.IsTrue(c.BuyUpgrade(Tools.AutoCards));
            Assert.IsTrue(c.Accept(c.Offers[0].id));
            var state = c.ResumeProject();
            Assert.AreEqual("escala-dev", CampaignTips.Next(c, MentorPlace.Board, state).Id, "A escala automática vira dica na faixa do quadro.");
        }

        [Test]
        public void EveryTip_HasATitleAndAShortText()
        {
            var c = Company.New(Difficulty.Normal);
            var ids = new System.Collections.Generic.HashSet<string>();
            foreach (var t in CampaignTips.All)
            {
                Assert.IsTrue(ids.Add(t.Id), "Dica repetida: " + t.Id);
                Assert.IsFalse(t.Title.StartsWith("quadro.") || t.Title.StartsWith("office."), t.Id);
                Assert.LessOrEqual(t.Text(c).Length, 320, t.Id + ": a dica precisa caber na faixa.");
            }
            foreach (var t in MentorGuide.Topics) Assert.IsFalse(ids.Contains(t.Id), "O Téo e as dicas não dividem ids: " + t.Id);
        }

        [Test]
        public void OldSaveWithContracts_SkipsTheIntros_AndWhatItAlreadyHad()
        {
            var data = Company.New(Difficulty.Normal).Data;
            data.mentorReady = false;
            data.completed = 2;
            data.upgrades.Add(Tools.AutoCards);

            var c = new Company(data);

            Assert.IsTrue(c.HasSeenMentor(MentorGuide.OfficeIntro));
            Assert.IsTrue(c.HasSeenMentor(MentorGuide.BoardIntro));
            Assert.IsTrue(c.HasSeenMentor("escala-dev"), "O que a empresa já tinha não vira fala nova.");
            Assert.IsNull(MentorGuide.Next(c, MentorPlace.Office));
        }

        [Test]
        public void FirstBoardIntro_ExplainsTheDependency_AndTheMentorStaysQuietAfter()
        {
            var company = Company.New(Difficulty.Normal);
            var offer = company.Offers.Find(o => o.fit == OfferFit.NoTamanho);
            Assert.IsTrue(company.Accept(offer.id));
            var state = company.ResumeProject();
            Assert.IsTrue(state.Board.Find("KF-02").DependencyKnown);
            var intro = MentorGuide.Next(company, MentorPlace.Board, state);
            Assert.AreEqual(MentorGuide.BoardIntro, intro.Id);
            CollectionAssert.Contains(intro.Lines, GameText.Get("mentor.dependencies.ready"));
            CollectionAssert.Contains(intro.Lines, GameText.Get("mentor.one_card.rule"));

            company.MarkMentorSeen(MentorGuide.BoardIntro);
            Assert.IsNull(MentorGuide.Next(company, MentorPlace.Board, state));
        }

        [Test]
        public void SeenTopics_SurviveTheSave()
        {
            var c = Company.New(Difficulty.Normal);
            c.MarkMentorSeen(MentorGuide.OfficeIntro);

            var copy = new Company(JsonUtility.FromJson<CompanyData>(JsonUtility.ToJson(c.Data)));

            Assert.IsTrue(copy.HasSeenMentor(MentorGuide.OfficeIntro));
            Assert.IsFalse(copy.HasSeenMentor(MentorGuide.BoardIntro));
        }

        [Test]
        public void EveryTopic_HasAnIdAndShortLines()
        {
            var ids = new System.Collections.Generic.HashSet<string>();
            foreach (var t in MentorGuide.Topics)
            {
                Assert.IsTrue(ids.Add(t.Id), "Fala repetida: " + t.Id);
                Assert.IsNotEmpty(t.Lines, t.Id);
                foreach (var line in t.Lines) Assert.LessOrEqual(line.Length, 220, t.Id + ": a fala precisa caber na caixa de diálogo.");
            }
        }

        [Test]
        public void FirstTours_KeepTheOfficeToOneAction_AndTheBoardToSixLines()
        {
            var company = Company.New(Difficulty.Normal);
            var office = MentorGuide.Next(company, MentorPlace.Office);
            Assert.That(office.Steps, Has.Length.EqualTo(1));
            var mural = office.Steps[0];
            Assert.That(mural.WaitsForClick, Is.True);
            Assert.That(mural.Target, Is.EqualTo("Mural"));
            Assert.That(mural.Panel, Is.EqualTo("Offers/MURAL"));
            Assert.That(mural.Details, Has.Length.EqualTo(1));

            var board = MentorGuide.Next(company, MentorPlace.Board);
            Assert.That(board.Lines, Has.Length.EqualTo(6));
        }
    }
}
