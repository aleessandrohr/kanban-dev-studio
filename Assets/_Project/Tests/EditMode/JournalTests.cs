using System.Linq;
using System.Text;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    /// <summary>
    /// Diário de jogadas, pausa para o café e ordem da fila (ADR-0082): o quadro do contrato volta igual depois do
    /// escritório, o café vale como folga, e só as filas mudam de ordem.
    /// </summary>
    public class JournalTests
    {
        /// <summary>Retrato do quadro: dia, caixa, pontos, cada cartão (coluna, posição, trabalho) e cada pessoa.</summary>
        static string Snapshot(GameState s)
        {
            var sb = new StringBuilder();
            sb.Append(s.Phase).Append('|').Append(s.Day).Append('|').Append(s.Budget).Append('|').Append(s.Score).Append('\n');
            foreach (var col in s.Board.Columns)
            {
                sb.Append(col.Id).Append(':');
                foreach (var c in col.Cards) sb.Append(c.Id).Append('[').Append(string.Join(",", c.Remaining)).Append(']');
                sb.Append('\n');
            }
            if (s.HasTeam)
                foreach (var d in s.Team.Members)
                    sb.Append(d.Id).Append(' ').Append(d.CardId).Append(' ').Append(d.Stamina).Append(' ').Append(d.Resting).Append('\n');
            sb.Append(s.Log.Entries.Count);
            return sb.ToString();
        }

        static GameState TeamGame(int seed)
        {
            var def = Difficulties.Apply(TeamContent.Create(), Difficulty.Normal);
            def.seed = seed;
            return new GameState(def);
        }

        [Test]
        public void Replay_OfTheJournal_RebuildsTheSameBoard()
        {
            foreach (int seed in new[] { 3, 7, 42 })
            {
                var played = TeamGame(seed);
                played.UseAutomaticStaffing();
                played.Begin();
                for (int i = 0; i < 40 && played.Phase != GamePhase.Result; i++) AutoPlayer.Step(played);

                var again = TeamGame(seed);
                again.UseAutomaticStaffing();
                again.Replay(played.Journal);

                Assert.AreEqual(Snapshot(played), Snapshot(again), "Semente " + seed + ": o quadro refeito pelo diário é o mesmo.");
                CollectionAssert.AreEqual(played.Journal, again.Journal, "Refazer grava o mesmo diário.");
            }
        }

        static Company CompanyWithContract()
        {
            var c = Company.New(Difficulty.Normal);
            Assert.IsTrue(c.Accept(c.Offers[1].id));
            return c;
        }

        [Test]
        public void Contract_ResumesWhereItStopped_AfterTheOffice()
        {
            var c = CompanyWithContract();
            var board = c.ResumeProject();
            board.Begin();
            var dev = board.Team.Members.First(d => d.Def.skill == Skill.Development);
            var card = board.Board.Columns[0].Cards[0];
            board.TryMove(card.Id, 1);
            board.TryMove(card.Id, 2);
            board.ToggleAssignee(dev.Id, card.Id);
            board.EndDay();
            c.SaveBoard(board);

            // Ir ao escritório e voltar: o quadro é montado de novo a partir do save.
            var back = new Company(c.Data).ResumeProject();

            Assert.AreEqual(Snapshot(board), Snapshot(back));
            Assert.AreEqual(2, back.Day, "O dia encerrado continua encerrado.");
            Assert.AreEqual(board.Phase, back.Phase, "O replay preserva até um evento aberto.");
            Assert.AreNotEqual(GamePhase.Briefing, back.Phase, "O briefing não volta.");
        }

        /// <summary>Fechar o jogo no meio do projeto: o save em JSON guarda a semente e o diário, e o quadro volta igual.</summary>
        [Test]
        public void Contract_SurvivesTheSaveFile()
        {
            var storage = new KanbanFactory.Core.MemoryStorage();
            var c = CompanyWithContract();
            var board = c.ResumeProject();
            board.Begin();
            board.TryMove(board.Board.Columns[0].Cards[0].Id, 1);
            board.EndDay();
            c.SaveBoard(board);
            Assert.IsTrue(KanbanFactory.Core.CompanyStore.Save(storage, c));

            var loaded = KanbanFactory.Core.CompanyStore.Load(storage, c.Data.id);

            Assert.AreEqual(c.Data.boardSeed, loaded.Data.boardSeed);
            CollectionAssert.AreEqual(c.Data.boardJournal, loaded.Data.boardJournal);
            Assert.AreEqual(Snapshot(board), Snapshot(loaded.ResumeProject()));
        }

        [Test]
        public void NewContract_StartsWithAnEmptyJournal_AndASeedOfItsOwn()
        {
            var c = CompanyWithContract();
            var board = c.ResumeProject();
            board.Begin();
            board.EndDay();
            c.SaveBoard(board);
            Assert.IsNotEmpty(c.Data.boardJournal);
            Assert.AreNotEqual(0, c.Data.boardSeed);

            c.Settle(AutoPlayer.PlayToEnd(c.ResumeProject()));

            Assert.IsEmpty(c.Data.boardJournal, "Fechar o contrato limpa o diário.");
            Assert.AreEqual(0, c.Data.boardSeed);
        }

        [Test]
        public void WeeklyAbsence_ReducesOnlyThatWeekAndReplaysExactly()
        {
            var company = Company.New(Difficulty.Normal);
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            var def = company.CreateProject();
            def.team.absenceChance = 1;
            def.team.campaignWeeksPlayed = 2;
            var ownerId = company.Data.team.First(d => d.skill == Skill.Development).id;
            def.team.initialWellbeing = company.Data.team.Where(d => d.id != ownerId).Select(d =>
                new DeveloperWellbeing { id = d.id, stamina = 80, vacationWeeksLeft = 1 }).ToArray();
            def.events = System.Array.Empty<EventDef>();
            var board = new GameState(def);
            board.Begin();
            var card = board.Board.Columns[0].Cards.First(c => c.Def.dependsOn == null || c.Def.dependsOn == "");
            var dev = board.Team.Members.First(d => d.Def.skill == Skill.Development);
            board.TryMove(card.Id, 1);
            board.TryMove(card.Id, 2);
            Assert.IsTrue(board.SetWeeklyAssignee(card.Id, dev.Id));
            card.Remaining[0] = 30;
            Assert.IsTrue(dev.HasPartialAbsence, "A falta aparece antes de fechar a semana.");
            var production = board.Team.ProductionThisWeek(dev);
            int planned = board.PreviewWeeklyWork()[card.Id];
            Assert.AreEqual(production.WorkRate * 80 / 100, production.Total);
            Assert.AreEqual(production.Total, planned);
            var report = board.EndDay();

            Assert.Contains(dev, report.Absent);
            Assert.AreEqual(1, report.Absent.Count);
            Assert.IsTrue(dev.AbsentLastWeek);
            Assert.AreEqual(planned, dev.LastPoints);
            Assert.IsTrue(dev.HasCard(card.Id));
            Assert.IsTrue(board.Team.CanWorkThisTurn(dev));

            var replay = new GameState(def);
            replay.Replay(board.Journal.Take(board.Journal.Count - 1));
            replay.Board.Find(card.Id).Remaining[0] = 30;
            replay.EndDay();
            Assert.AreEqual(Snapshot(board), Snapshot(replay));
            Assert.IsTrue(replay.Team.Find(dev.Id).AbsentLastWeek);
            CollectionAssert.AreEqual(board.Team.Members.Select(member => member.HasPartialAbsence),
                replay.Team.Members.Select(member => member.HasPartialAbsence));
        }

        [Test]
        public void WeeklyExhaustion_StopsWorkUntilRecovery()
        {
            var company = Company.New(Difficulty.Normal);
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            var id = company.Data.team.First(d => d.skill == Skill.Development).id;
            company.Data.wellbeing.Add(new DeveloperWellbeing { id = id, stamina = 26 });
            var def = company.CreateProject();
            def.team.absenceChance = 0;
            def.risk = null;
            def.events = System.Array.Empty<EventDef>();
            var board = new GameState(def);
            board.Begin();

            var dev = board.Team.Find(id);
            var card = board.Board.Columns[0].Cards.First(c => string.IsNullOrEmpty(c.Def.dependsOn));
            board.TryMove(card.Id, 1);
            board.TryMove(card.Id, 2);
            card.Remaining[0] = 30;
            Assert.IsTrue(board.SetWeeklyAssignee(card.Id, id));
            var first = board.EndDay();
            int remaining = board.WorkPointsRemaining(card, 0);

            Assert.Contains(dev, first.Exhausted);
            Assert.IsFalse(board.Team.CanWorkThisTurn(dev));
            Assert.IsFalse(board.SetWeeklyAssignee(card.Id, id));
            Assert.IsFalse(board.PreviewWeeklyWork().ContainsKey(card.Id));

            board.EndDay();
            Assert.AreEqual(remaining, board.WorkPointsRemaining(card, 0));
            Assert.IsFalse(board.Team.CanWorkThisTurn(dev));
            while (dev.IsExhausted) board.EndDay();
            Assert.AreEqual(remaining, board.WorkPointsRemaining(card, 0));
            Assert.IsTrue(board.Team.CanWorkThisTurn(dev));
            Assert.IsTrue(board.SetWeeklyAssignee(card.Id, id));
        }

        [Test]
        public void WeeklyDelay_PreservesProgressWithoutOvertimeAndOnlyDefersOnce()
        {
            var company = Company.New(Difficulty.Normal);
            Assert.IsTrue(company.Accept(company.Offers[0].id));
            var def = company.CreateProject();
            def.team.absenceChance = 0;
            def.risk.delayChance = 1;
            def.events = System.Array.Empty<EventDef>();
            var state = new GameState(def);
            state.Begin();
            var card = state.Board.Columns[0].Cards.First(c => string.IsNullOrEmpty(c.Def.dependsOn));
            var dev = state.Team.Members.First(d => d.Def.skill == Skill.Development);
            state.TryMove(card.Id, 1);
            state.TryMove(card.Id, 2);
            Assert.IsTrue(state.SetWeeklyAssignee(card.Id, dev.Id));
            card.Remaining[0] = 1;
            int weeklyCost = state.DailyCost;
            var first = state.EndDay();

            Assert.Contains(card, first.Delayed);
            Assert.AreEqual(1, state.WorkPointsRemaining(card, 0));
            Assert.IsTrue(dev.HasCard(card.Id));
            Assert.IsFalse(dev.Overtime);
            Assert.AreEqual(0, first.Overtime.Count);
            Assert.AreEqual(weeklyCost, state.DailyCost);

            var next = state.EndDay();
            Assert.Contains(card, next.Finished);
            Assert.IsFalse(card.Delayed);
        }

        [Test]
        public void WeeklyVacation_TakesOneWeekAndPreservesTheJournal()
        {
            var c = CompanyWithContract();
            c.Data.wellbeing.Add(new DeveloperWellbeing { id = c.Data.team[0].id, stamina = 30 });
            var board = c.ResumeProject();
            board.Begin();
            c.SaveBoard(board);
            var dev = board.Team.Members[0];
            int budget = board.Budget;

            Assert.IsFalse(board.SetRest(dev.Id, true));
            Assert.IsTrue(board.SetVacation(dev.Id, true));
            Assert.IsFalse(board.SetVacation(dev.Id, true));
            c.SaveBoard(board);

            var back = c.ResumeProject();
            var same = back.Team.Find(dev.Id);
            Assert.AreEqual(1, same.VacationStartsIn);
            Assert.AreEqual(budget, back.Budget);
            Assert.AreEqual(1, back.Day);
            back.EndDay();
            Assert.IsTrue(same.OnVacation);
            Assert.IsFalse(back.Team.CanWorkThisTurn(same));

            int before = back.Budget;
            int cost = back.DailyCost;
            if (back.PendingEvent != null)
            {
                back.ChooseOption(0);
                before = back.Budget;
            }
            back.EndDay();
            Assert.IsFalse(same.OnVacation);
            Assert.GreaterOrEqual(same.Stamina, 80);
            Assert.AreEqual(before - cost, back.Budget);
        }

        [Test]
        public void Reorder_ChangesThePriorityInsideQueues_Only()
        {
            var s = TeamGame(7);
            s.Begin();
            var backlog = s.Board.Columns[0];
            var last = backlog.Cards[backlog.Cards.Count - 1];

            Assert.IsTrue(s.Reorder(last.Id, 0));
            Assert.AreSame(last, backlog.Cards[0], "O último do Backlog foi para o topo.");
            Assert.IsFalse(s.Reorder(last.Id, 0), "Mesma posição: nada muda.");

            var first = backlog.Cards[0];
            s.TryMove(first.Id, 1);
            s.TryMove(first.Id, 2);
            Assert.AreEqual(ColumnKind.Work, s.Board.Columns[first.ColumnIndex].Kind);
            Assert.IsFalse(s.Reorder(first.Id, 0), "Coluna de trabalho não é fila: a ordem não muda.");

            var again = TeamGame(7);
            again.Replay(s.Journal);
            Assert.AreEqual(Snapshot(s), Snapshot(again), "A nova ordem entra no diário.");
        }

        [Test]
        public void Reorder_IsFree_AndDoesNotPassTheDay()
        {
            var s = TeamGame(7);
            s.Begin();
            int budget = s.Budget, score = s.Score, day = s.Day;
            var backlog = s.Board.Columns[0];
            s.Reorder(backlog.Cards[2].Id, 0);
            Assert.AreEqual(budget, s.Budget);
            Assert.AreEqual(score, s.Score);
            Assert.AreEqual(day, s.Day);
        }
    }
}
