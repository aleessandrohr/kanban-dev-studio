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
        public void NewMechanic_BringsTheMentorBack()
        {
            var c = Company.New(Difficulty.Normal);
            c.MarkMentorSeen(MentorGuide.OfficeIntro);
            c.Data.tier = Tiers.Micro;
            c.Data.cash = 100000;

            Assert.AreEqual("porte-" + Tiers.Micro, MentorGuide.Next(c, MentorPlace.Office).Id, "Porte novo.");
            c.MarkMentorSeen("porte-" + Tiers.Micro);
            Assert.IsTrue(c.BuyUpgrade(Tools.AutoDev));

            Assert.AreEqual("escala-dev", MentorGuide.Next(c, MentorPlace.Office).Id, "A escala automática pede explicação.");
        }

        [Test]
        public void OldSaveWithContracts_SkipsTheIntros_AndWhatItAlreadyHad()
        {
            var data = Company.New(Difficulty.Normal).Data;
            data.mentorReady = false;
            data.completed = 2;
            data.upgrades.Add(Tools.StalledUpgrade);

            var c = new Company(data);

            Assert.IsTrue(c.HasSeenMentor(MentorGuide.OfficeIntro));
            Assert.IsTrue(c.HasSeenMentor(MentorGuide.BoardIntro));
            Assert.IsTrue(c.HasSeenMentor("parados"), "O que a empresa já tinha não vira fala nova.");
            Assert.IsNull(MentorGuide.Next(c, MentorPlace.Office));
        }

        [Test]
        public void FirstAcademicContract_ExplainsTheVisibleDependencyOnce()
        {
            var company = Company.New(Difficulty.Normal);
            var offer = company.Offers.Find(o => o.fit == OfferFit.NoTamanho);
            Assert.AreEqual(ProjectTemplates.Academic, offer.template);
            Assert.AreEqual(0, offer.stage);
            Assert.IsTrue(company.Accept(offer.id));
            var state = company.ResumeProject();
            Assert.IsTrue(state.Board.Find("KF-02").DependencyKnown);
            Assert.AreEqual(MentorGuide.BoardIntro, MentorGuide.Next(company, MentorPlace.Board, state).Id);

            company.MarkMentorSeen(MentorGuide.BoardIntro);
            state.Board.Find("KF-02").DependencyKnown = false;
            Assert.IsNull(MentorGuide.Next(company, MentorPlace.Board, state), "O cartão ainda não mostra a dependência.");

            state.Board.Find("KF-02").DependencyKnown = true;
            Assert.AreEqual("dependencias", MentorGuide.Next(company, MentorPlace.Board, state).Id);

            MentorGuide.SkipAll(company, MentorPlace.Board, state);
            Assert.IsTrue(company.HasSeenMentor("dependencias"));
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
        public void ClickSteps_SayWhatToClick_WhichPanelOpens_AndHowItCloses()
        {
            int clicks = 0;
            foreach (var t in MentorGuide.Topics)
                foreach (var s in t.Steps)
                {
                    if (!s.WaitsForClick) continue;
                    clicks++;
                    Assert.IsNotEmpty(s.Target, t.Id + ": ADR-0075, o passo de clique destaca onde clicar.");
                    Assert.IsNotEmpty(s.Panel, t.Id);
                    Assert.IsTrue(s.Close.StartsWith(s.Panel), t.Id + ": o botão de fechar fica no painel.");
                    Assert.IsNotEmpty(s.Details, t.Id + ": com o painel aberto, o Téo detalha.");
                }
            Assert.GreaterOrEqual(clicks, 3, "O tour do escritório passa pelo mural, finanças e melhorias.");
        }
    }
}
