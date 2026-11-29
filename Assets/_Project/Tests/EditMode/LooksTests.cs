using System;
using System.Collections.Generic;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>Visual das pessoas em pixel art (ADR-0080): variedade, sem sorteio e dentro da paleta.</summary>
    public class LooksTests
    {
        static IEnumerable<Look> Hires(int count)
        {
            for (int i = 0; i < count; i++) yield return Looks.Of(Hiring.FirstHireAppearance + i);
        }

        [Test]
        public void SameAppearance_AlwaysGivesTheSameLook()
        {
            for (int i = 0; i < 50; i++) Assert.AreEqual(Looks.Of(i), Looks.Of(i));
        }

        [Test]
        public void Hires_LookDifferentFromEachOther()
        {
            var faces = new HashSet<string>();
            int count = 0;
            foreach (var l in Hires(40))
            {
                faces.Add(l.Skin + "/" + l.HairColor + "/" + l.Hair + "/" + l.Beard + "/" + l.Glasses + "/" + l.Accessory);
                count++;
            }
            Assert.GreaterOrEqual(faces.Count, 36, "Quase todo contratado tem um rosto próprio, sem clones da equipe inicial.");
        }

        [Test]
        public void EveryHairStyle_SkinAndExtra_ShowsUp()
        {
            var hair = new HashSet<HairStyle>();
            var skins = new HashSet<int>();
            var beards = new HashSet<Beard>();
            var gear = new HashSet<Accessory>();
            var props = new HashSet<DeskProp>();
            int glasses = 0;
            foreach (var l in Hires(200))
            {
                hair.Add(l.Hair);
                skins.Add(l.Skin);
                beards.Add(l.Beard);
                gear.Add(l.Accessory);
                props.Add(l.Prop);
                if (l.Glasses) glasses++;
            }
            Assert.AreEqual(Enum.GetValues(typeof(HairStyle)).Length, hair.Count, "Todos os cortes de cabelo aparecem.");
            Assert.AreEqual(Looks.Skins, skins.Count);
            Assert.AreEqual(Enum.GetValues(typeof(Beard)).Length, beards.Count);
            Assert.AreEqual(Enum.GetValues(typeof(Accessory)).Length, gear.Count);
            Assert.AreEqual(Enum.GetValues(typeof(DeskProp)).Length, props.Count);
            Assert.That(glasses, Is.InRange(30, 90), "Óculos em cerca de 30% das pessoas.");
        }

        [Test]
        public void Looks_StayInsideThePalette_AndHatsOnlyWithHairThatFits()
        {
            foreach (var l in Hires(200))
            {
                Assert.That(l.Skin, Is.InRange(0, Looks.Skins - 1));
                Assert.That(l.HairColor, Is.InRange(0, Looks.HairColors - 1));
                Assert.That(l.Shirt, Is.InRange(0, Looks.Shirts - 1));
                if (l.Accessory == Accessory.Beanie || l.Accessory == Accessory.Cap)
                    Assert.That(l.Hair == HairStyle.Short || l.Hair == HairStyle.Long, "Gorro e boné só com cabelo curto ou comprido.");
            }
        }

        [Test]
        public void StartingTeam_AndMentor_HaveFixedLooks()
        {
            Assert.AreEqual(HairStyle.Long, Looks.Of(0).Hair, "Ana");
            Assert.AreEqual(Beard.Full, Looks.Of(2).Beard, "Caio");
            var teo = Looks.Of(Looks.Mentor);
            Assert.AreEqual(HairStyle.Curly, teo.Hair);
            Assert.IsTrue(teo.Glasses);
        }

        [Test]
        public void ReplacementNameGetsItsOwnModel()
        {
            var candidates = Hiring.CandidatesFor(0);
            var original = candidates[0];
            string id = original.id;
            var team = Hiring.StartingTeam();
            team.Add(Hiring.CandidatesFor(0)[0]);
            Hiring.AvoidNames(candidates, team);

            Assert.AreEqual(id, original.id);
            Assert.That(original.appearance, Is.Not.EqualTo(Hiring.FirstHireAppearance));
            Assert.AreNotEqual(Looks.Of(Hiring.FirstHireAppearance), Looks.Of(original.appearance));
        }
    }
}
