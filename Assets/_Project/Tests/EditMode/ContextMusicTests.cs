using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>ADR-0106, etapa 7: trilha do quadro por contexto (prazo, WIP no limite) e a trilha da entrega.</summary>
    public class ContextMusicTests
    {
        [Test]
        public void BoardTrack_DeadlineWins_ThenWipPressure()
        {
            Assert.AreEqual(Track.Board, MusicComposer.BoardTrack(false, false));
            Assert.AreEqual(Track.Busy, MusicComposer.BoardTrack(false, true));
            Assert.AreEqual(Track.Tension, MusicComposer.BoardTrack(true, false));
            Assert.AreEqual(Track.Tension, MusicComposer.BoardTrack(true, true), "Prazo apertado manda.");
        }

        [Test]
        public void NewTracks_HaveTheirOwnRecipe()
        {
            var busy = MusicComposer.Def(Track.Busy);
            var board = MusicComposer.Def(Track.Board);
            Assert.Greater(busy.Bpm, board.Bpm, "Com o WIP no limite, a trilha anda mais rápido.");
            Assert.Less(busy.Bpm, MusicComposer.Def(Track.Tension).Bpm, "E ainda abaixo da de prazo.");
            Assert.IsFalse(MusicComposer.Def(Track.Delivery).Minor, "A entrega é em tom maior.");
        }

        [Test]
        public void WipPressure_WhenHalfTheLimitedColumnsAreFull()
        {
            var def = ProjectTemplates.Create(ProjectTemplates.Academic);
            def.campaignEvents = null;
            var s = new GameState(def);
            s.Begin();
            Assert.IsFalse(s.WipPressure, "Quadro vazio não pressiona.");

            int limited = 0;
            foreach (var c in s.Board.Columns) if (c.HasLimit) limited++;
            Assume.That(limited, Is.GreaterThan(0));
            int filled = 0;
            foreach (var c in s.Board.Columns)
            {
                if (!c.HasLimit || filled * 2 >= limited) continue;
                var backlog = s.Board.Columns[0];
                while (!c.IsFull && backlog.Count > 0)
                {
                    var card = backlog.Cards[0];
                    backlog.Cards.RemoveAt(0);
                    c.Cards.Add(card);
                }
                if (c.IsFull) filled++;
            }
            Assume.That(filled * 2, Is.GreaterThanOrEqualTo(limited), "O modelo tem cartões para encher metade das colunas.");
            Assert.IsTrue(s.WipPressure);
        }
    }
}
