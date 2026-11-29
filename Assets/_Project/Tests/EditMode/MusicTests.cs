using System.Linq;
using KanbanFactory.Core;
using NUnit.Framework;
using UnityEngine;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0054: trilha gerada por regra, reproduzível, no tom e no tamanho do loop.</summary>
    public class MusicTests
    {
        static readonly Track[] All = { Track.Menu, Track.Office, Track.Board, Track.Tension, Track.Busy, Track.Delivery };

        [Test]
        public void Compose_IsReproducible()
        {
            foreach (var t in All)
            {
                var a = MusicComposer.Compose(MusicComposer.Def(t));
                var b = MusicComposer.Compose(MusicComposer.Def(t));
                CollectionAssert.AreEqual(a.Select(n => n.Midi + "@" + n.Step).ToList(), b.Select(n => n.Midi + "@" + n.Step).ToList(), t.ToString());
            }
        }

        [Test]
        public void Notes_StayInTheKey_AndInsideTheLoop()
        {
            foreach (var t in All)
            {
                var d = MusicComposer.Def(t);
                var scale = MusicComposer.Scale(d);
                foreach (var n in MusicComposer.Compose(d))
                {
                    Assert.That(n.Step, Is.InRange(0, MusicComposer.LoopSteps - 1), t + " " + n.Voice);
                    if (n.Voice == Voice.Kick || n.Voice == Voice.Snare || n.Voice == Voice.Hat) continue;

                    int pitchClass = ((n.Midi - d.Root) % 12 + 12) % 12;
                    CollectionAssert.Contains(scale, pitchClass, t + " " + n.Voice + " " + n.Midi);
                }
            }
        }

        [Test]
        public void Tension_IsFasterAndBusierThanTheMenu()
        {
            var menu = MusicComposer.Def(Track.Menu);
            var tension = MusicComposer.Def(Track.Tension);

            Assert.Greater(tension.Bpm, menu.Bpm);
            Assert.Greater(MusicComposer.Compose(tension).Count, MusicComposer.Compose(menu).Count);
        }

        [Test]
        public void Loop_EndsOnTheTonic()
        {
            foreach (var t in All)
            {
                var d = MusicComposer.Def(t);
                var last = MusicComposer.Compose(d).Where(n => n.Voice == Voice.Lead).OrderBy(n => n.Step).Last();
                Assert.AreEqual(0, ((last.Midi - d.Root) % 12 + 12) % 12, t.ToString());
            }
        }

        [Test]
        public void Render_FillsTheLoop_WithinTheLimits()
        {
            var d = MusicComposer.Def(Track.Board);
            const int rate = 8000;
            var buffer = new float[Mathf.RoundToInt(MusicComposer.LoopSeconds(d) * rate)];
            var noise = new System.Random(1);
            foreach (var n in MusicComposer.Compose(d)) MusicComposer.Render(buffer, n, d, rate, noise);
            MusicComposer.SoftClip(buffer);

            Assert.Greater(buffer.Max(), 0.05f, "Não é silêncio.");
            Assert.LessOrEqual(buffer.Max(x => Mathf.Abs(x)), 1f);
        }

        [Test]
        public void Options_HaveAMusicVolume_ThatSurvivesJson()
        {
            var o = new GameOptions();
            Assert.AreEqual(0.5f, o.Music01, 1e-6);
            o.music = 8;

            var copy = JsonUtility.FromJson<GameOptions>(JsonUtility.ToJson(o));

            Assert.AreEqual(8, copy.music);
            Assert.AreEqual(5, JsonUtility.FromJson<GameOptions>("{\"volume\":7}").music, "Opções antigas ganham o volume padrão da trilha.");
        }
    }
}
