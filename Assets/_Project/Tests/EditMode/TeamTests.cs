using System.Linq;
using KanbanFactory.Gameplay;
using NUnit.Framework;

namespace KanbanFactory.Tests
{
    public class TeamTests
    {
        const int Backlog = 0, Todo = 1, Dev = 2, Test = 3, Done = 4;

        /// <summary>Fase com equipe, sem eventos, faltas nem férias, só com os cartões pedidos.</summary>
        static GameState Team(params CardDef[] cards)
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.seed = 7;
            def.team.absenceChance = 0;
            def.team.vacationChance = 0;
            if (cards.Length > 0) def.cards = cards;
            var s = new GameState(def);
            s.Begin();
            return s;
        }

        static CardDef Card(string id, int dev, int test, int complexity = 1) =>
            new CardDef(id, "Cartão " + id, "", CardKind.Funcionalidade, dev, test) { complexity = complexity };

        static void Pull(GameState s, string id, int to)
        {
            for (int c = s.Board.Find(id).ColumnIndex + 1; c <= to; c++) s.TryMove(id, c);
        }

        [Test]
        public void ClassicPhase_HasNoTeam()
        {
            Assert.IsFalse(new GameState(Phase1Content.Create()).HasTeam);
            Assert.IsTrue(new GameState(TeamContent.Create()).HasTeam);
        }

        [Test]
        public void Pulling_StaffsTheCardRightAway_AndAnIdlePersonOfTheAreaPairs()
        {
            var s = Team(Card("A", 3, 1));
            Pull(s, "A", Dev);

            // ADR-0069: a escala automática põe gente no cartão assim que ele chega à coluna.
            var devs = s.Team.On(s.Board.Find("A"));
            Assert.AreEqual(TeamState.MaxPerCard, devs.Count, "Quem sobra ajuda em par, até duas pessoas por cartão.");
            Assert.IsTrue(devs.All(d => d.Def.skill == Skill.Development));
            Assert.AreEqual(1, devs.Count(d => d.Helping));

            s.EndDay();

            Assert.IsTrue(s.Team.Members.Where(d => d.LastCardId == "A").All(d => d.LastPoints > 0), "O perfil guarda o que cada um fez no dia.");
            Assert.AreEqual(2, s.Team.Members.Count(d => d.LastCardId == "A"));
        }

        [Test]
        public void WipLimit_IsTheHeadcountOfTheArea()
        {
            var s = Team(Card("A", 1, 1));

            Assert.AreEqual(3, s.Board.Columns[Dev].WipLimit, "Ana, Beto e Caio desenvolvem.");
            Assert.AreEqual(2, s.Board.Columns[Test].WipLimit, "Duda e Eli testam.");
        }

        [Test]
        public void SimpleCard_GoesToTheLeastSeniorWhoCanDoIt()
        {
            var s = Team(Card("A", 3, 1, complexity: 1));

            Pull(s, "A", Dev);
            s.EndDay();

            Assert.AreEqual("A", s.Team.Find("beto").CardId);
            Assert.IsFalse(s.Team.Find("beto").Helping);
        }

        [Test]
        public void ComplexCard_SkipsTheJunior_AndTheSeniorPairs()
        {
            var s = Team(Card("A", 3, 1, complexity: 3));

            Pull(s, "A", Dev);
            s.EndDay();

            var ana = s.Team.Find("ana");
            Assert.AreEqual("A", ana.CardId, "Júnior vai até complexidade 2: a pleno assume.");
            Assert.IsFalse(ana.Helping);
            Assert.IsTrue(s.Team.Find("caio").Helping, "Quem sobra e é mais sênior ajuda em par.");
            Assert.IsNull(s.Team.Find("beto").CardId);
        }

        [Test]
        public void CardsInTheQueue_HaveNobody()
        {
            var s = Team(Card("A", 1, 1));
            s.TryMove("A", Todo);

            Assert.IsEmpty(s.Team.On(s.Board.Find("A")));
        }

        [Test]
        public void CardWithoutPeople_DoesNotMove_AndSpoilsTheDay()
        {
            var s = Team(Card("A", 1, 1));
            Pull(s, "A", Dev);
            foreach (var d in s.Team.Members) s.SetRest(d.Id, true);

            var report = s.EndDay();

            Assert.AreEqual(1, s.Board.Find("A").Remaining[0], "Ninguém trabalhou no cartão.");
            Assert.Contains(s.Board.Find("A"), report.Unstaffed);
            Assert.IsFalse(report.Organized, "Cartão começado sem gente não é dia organizado.");
        }

        [Test]
        public void Output_FollowsSeniority()
        {
            var s = Team(Card("A", 3, 1));
            var board = s.Board;
            Pull(s, "A", Dev);
            var card = board.Find("A");

            int junior = s.Team.GetOutput(s.Team.Find("beto"), card, board, false);
            int pleno = s.Team.GetOutput(s.Team.Find("ana"), card, board, false);
            int senior = s.Team.GetOutput(s.Team.Find("caio"), card, board, false);

            Assert.AreEqual(6, junior, "7 × rendimento 90% (stamina 100, moral 80).");
            Assert.AreEqual(9, pleno);
            Assert.AreEqual(11, senior);
        }

        [Test]
        public void NobodyWorksOutsideTheirArea()
        {
            var s = Team(Card("A", 3, 1));
            Pull(s, "A", Dev);
            foreach (var id in new[] { "ana", "beto", "caio" }) s.SetRest(id, true);

            var report = s.EndDay();

            Assert.Contains(s.Board.Find("A"), report.Unstaffed, "Quem testa não entra em Desenvolvimento (ADR-0063).");
            Assert.IsNull(s.Team.Find("duda").CardId);
            Assert.IsNull(s.Team.Find("eli").CardId);
        }

        [Test]
        public void AboveMaxComplexity_YieldsHalf_AndDoublesTheBugRisk()
        {
            var s = Team(Card("A", 3, 1, complexity: 3));
            Pull(s, "A", Dev);
            var card = s.Board.Find("A");
            var junior = s.Team.Find("beto");

            Assert.AreEqual(2, s.Team.GetOutput(junior, card, s.Board, false), "7 × 50% × 90%, arredondado para baixo.");
            Assert.AreEqual(3.0, s.Team.GetBugModifier(new System.Collections.Generic.List<Developer> { junior }, card), 1e-9, "1,5 × 2.");
        }

        [Test]
        public void JuniorPairedWithSenior_HasNoExtraBugRisk()
        {
            var s = Team(Card("A", 2, 1));
            var team = s.Team;
            var devs = new System.Collections.Generic.List<Developer> { team.Find("beto"), team.Find("caio") };

            Assert.AreEqual(1.0, team.GetBugModifier(devs, s.Board.Find("A")), 1e-9);
        }

        [Test]
        public void SecondPersonOnACard_YieldsHalf()
        {
            var s = Team(Card("A", 3, 1));
            Pull(s, "A", Dev);

            Assert.AreEqual(4, s.Team.GetOutput(s.Team.Find("ana"), s.Board.Find("A"), s.Board, true), "10 × 50% × 90%.");
        }

        [Test]
        public void NewCard_TakesTheHelper_NotSomeoneMidStage()
        {
            var s = Team(Card("A", 3, 1), Card("B", 3, 1));
            Pull(s, "A", Dev);
            s.EndDay();
            var owner = s.Team.On(s.Board.Find("A")).First(d => !d.Helping);

            Pull(s, "B", Dev);
            s.EndDay();

            Assert.AreEqual("A", owner.CardId, "Quem responde pelo cartão não é tirado no meio da etapa.");
            Assert.IsNotEmpty(s.Team.On(s.Board.Find("B")));
            Assert.IsFalse(s.Team.Members.Exists(d => d.SwitchedContext), "A escala automática não cobra troca de contexto.");
        }

        // ---- Dependência escondida (ADR-0062) ------------------------------------------------

        static GameState WithDependency()
        {
            var a = Card("A", 2, 1);
            var b = Card("B", 1, 1);
            b.dependsOn = "A";
            return Team(a, b);
        }

        [Test]
        public void CardWithUnfinishedDependency_LocksAtTheEndOfDevelopment()
        {
            var s = WithDependency();
            Pull(s, "B", Dev);
            var b = s.Board.Find("B");

            var report = s.EndDay();

            Assert.IsTrue(b.IsBlocked);
            Assert.AreEqual("A", b.BlockedBy);
            Assert.AreEqual(1, b.Remaining[0], "Não conclui: fica a um ponto do fim.");
            Assert.Contains(b, report.Blocked);
            Assert.IsEmpty(s.Team.On(b), "A equipe sai do cartão travado.");
            Assert.IsTrue(report.Setbacks.Exists(x => x.Title == "DEPENDÊNCIA" && x.Text.Contains("\"Cartão A\"")), "O aviso diz do que dependia.");
        }

        [Test]
        public void LockedCard_StillCountsInTheWip()
        {
            var s = WithDependency();
            Pull(s, "B", Dev);
            s.EndDay();

            Assert.AreEqual(1, s.Board.Columns[Dev].Count, "O cartão travado ocupa a vaga.");
        }

        [Test]
        public void LockedCard_CanGoBackToTheQueue_WithoutLosingWork()
        {
            var s = WithDependency();
            Pull(s, "B", Dev);
            s.EndDay();
            int errors = s.Log.Errors;

            var outcome = s.TryMove("B", Todo);

            Assert.IsTrue(outcome.Check.Ok, "Devolver o impedimento à fila não é erro.");
            Assert.AreEqual(errors, s.Log.Errors);
            Assert.AreEqual(1, s.Board.Find("B").Remaining[0]);
            Pull(s, "A", Dev);
            Assert.AreEqual(MoveError.Backward, s.TryMove("A", Todo).Check.Error, "Só o cartão travado pode voltar.");
        }

        [Test]
        public void FinishingTheDependency_UnlocksTheCard()
        {
            var s = WithDependency();
            Pull(s, "B", Dev);
            s.EndDay();
            Pull(s, "A", Dev);

            DayReport unlocked = null;
            for (int i = 0; i < 4 && unlocked == null; i++)
            {
                var r = s.EndDay();
                if (r.Unblocked.Count > 0) unlocked = r;
            }

            Assert.IsNotNull(unlocked);
            Assert.IsFalse(s.Board.Find("B").IsBlocked);
            s.EndDay();
            Assert.AreEqual(0, s.Board.Find("B").Remaining[0], "Destravado, termina no dia seguinte.");
        }

        [Test]
        public void DependencyAlreadyDone_DoesNotLock()
        {
            var s = WithDependency();
            Pull(s, "A", Dev);
            s.EndDay();
            s.EndDay();
            Pull(s, "B", Dev);

            var report = s.EndDay();

            Assert.IsEmpty(report.Blocked);
            Assert.AreEqual(0, s.Board.Find("B").Remaining[0]);
        }

        [Test]
        public void TeamContent_HasHiddenDependencies_AndClassicHasNone()
        {
            Assert.IsTrue(TeamContent.Create().cards.Any(c => !string.IsNullOrEmpty(c.dependsOn)));
            Assert.IsTrue(Phase1Content.Create().cards.All(c => string.IsNullOrEmpty(c.dependsOn)));
        }

        [Test]
        public void MovingOutOfTheStage_FreesThePeople_AndTestersPickItUp()
        {
            var s = Team(Card("A", 1, 2));
            Pull(s, "A", Dev);
            var developer = s.Team.On(s.Board.Find("A"))[0];
            s.EndDay();
            Assert.IsTrue(developer.IsFree, "Etapa terminada: quem estava nela fica livre.");

            Pull(s, "A", Test);

            Assert.IsTrue(developer.IsFree);
            Assert.AreEqual(Skill.Testing, s.Team.On(s.Board.Find("A"))[0].Def.skill, "QA entra na hora (ADR-0069).");
        }

        [Test]
        public void Points_AccumulateAcrossDays()
        {
            var def = TeamContent.Create();
            def.events = new EventDef[0];
            def.cards = new[] { Card("A", 1, 1) };
            def.team.members = def.team.members.Where(m => m.id == "beto" || m.id == "duda").ToArray();
            var s = new GameState(def);
            s.Begin();
            Pull(s, "A", Dev);
            var card = s.Board.Find("A");

            s.EndDay();

            Assert.AreEqual(1, card.Remaining[0], "Júnior sozinho faz 6 de 10 pontos no primeiro dia (7 × 90%).");
            Assert.AreEqual(6, card.Points[0]);

            s.EndDay();

            Assert.AreEqual(0, card.Remaining[0]);
        }

        [Test]
        public void AutoPlayer_DeliversTheTeamPhase_OnEasy_AndMostOfIt_OnNormal()
        {
            var easy = Difficulties.Apply(TeamContent.Create(), Difficulty.Facil);
            easy.seed = 7;
            Assert.AreEqual(EndReason.AllDelivered, AutoPlayer.PlayToEnd(new GameState(easy)).Reason);

            // Com a reprovação no QA (ADR-0064), o Normal ficou apertado para o jogador automático simples: ele não
            // espera nem prioriza o retrabalho, e fecha 4 de 20 sementes com tudo entregue (eram 6). Entrega a maior parte.
            var normal = Difficulties.Apply(TeamContent.Create(), Difficulty.Normal);
            normal.seed = 7;
            var s = new GameState(normal);
            AutoPlayer.PlayToEnd(s);
            Assert.GreaterOrEqual(s.Delivered * 100 / s.TotalCards, 75);
        }
    }
}
