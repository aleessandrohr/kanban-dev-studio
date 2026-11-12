using System;

namespace KanbanFactory.Gameplay
{
    /// <summary>O que o passo do tutorial espera do jogador para avançar (ADR-0028: só avança depois da ação guiada).</summary>
    public enum TutorialGoal
    {
        /// <summary>Só ler e clicar em CONTINUAR.</summary>
        Continue,
        /// <summary>O cartão <c>cardId</c> chegou à coluna <c>column</c> (ou além).</summary>
        CardInColumn,
        /// <summary>A coluna <c>column</c> tem pelo menos <c>count</c> cartões.</summary>
        ColumnCount,
        /// <summary>Encerrou <c>count</c> dia(s) desde o começo do passo.</summary>
        EndDays,
        /// <summary>Pelo menos <c>count</c> cartões entregues no total.</summary>
        Deliver,
        /// <summary>Tentou um movimento errado do conceito <c>concept</c> (o erro também ensina).</summary>
        MoveError,
        /// <summary>Alguém trabalha num cartão fora da especialidade (realocação).</summary>
        AssignOffSkill
    }

    [Serializable]
    public class TutorialStep
    {
        /// <summary>Falas do mentor, mostradas em sequência na caixa de diálogo.</summary>
        public string[] lines;
        public TutorialGoal goal;
        public string cardId;
        public int column;
        public int count = 1;
        public Concept concept;
        /// <summary>A ação pedida, curta, mostrada enquanto o passo espera.</summary>
        public string task;

        public static TutorialStep Say(params string[] lines) => new TutorialStep { lines = lines, goal = TutorialGoal.Continue };

        public static TutorialStep Do(TutorialGoal goal, string task, params string[] lines) => new TutorialStep { lines = lines, goal = goal, task = task };
    }

    /// <summary>Uma lição: um conceito, um quadro pequeno e o roteiro do mentor.</summary>
    public class TutorialLesson
    {
        public string id;
        public string title;
        public Concept concept;
        public Func<PhaseDefinition> create;
        public TutorialStep[] steps;
    }

    /// <summary>
    /// Acompanha uma lição sobre um <see cref="GameState"/>: confere o objetivo do passo a cada mudança do
    /// modelo e avança sozinho quando ele é cumprido. Não altera o jogo; só observa.
    /// </summary>
    public class TutorialRun
    {
        public readonly TutorialLesson Lesson;
        readonly GameState state;
        int daysAtStart, errorsAtStart;
        bool sawError;

        public int Index { get; private set; }
        public bool Done => Index >= Lesson.steps.Length;
        public TutorialStep Current => Done ? null : Lesson.steps[Index];

        /// <summary>Um passo novo começou (a UI mostra as falas).</summary>
        public event Action<TutorialStep> StepStarted;
        public event Action Completed;

        public TutorialRun(TutorialLesson lesson, GameState state)
        {
            Lesson = lesson;
            this.state = state;
            state.Changed += Check;
            state.MoveResolved += OnMove;
            Mark();
        }

        /// <summary>Para de observar (a cena vai fechar).</summary>
        public void Detach()
        {
            state.Changed -= Check;
            state.MoveResolved -= OnMove;
        }

        /// <summary>CONTINUAR: só vale nos passos de leitura.</summary>
        public bool Continue()
        {
            if (Done || Current.goal != TutorialGoal.Continue) return false;

            Advance();
            return true;
        }

        public bool IsSatisfied(TutorialStep step)
        {
            var board = state.Board;
            switch (step.goal)
            {
                case TutorialGoal.CardInColumn:
                    var card = board.Find(step.cardId);
                    return card != null && card.ColumnIndex >= step.column;
                case TutorialGoal.ColumnCount:
                    return step.column < board.Columns.Count && board.Columns[step.column].Count >= step.count;
                case TutorialGoal.EndDays:
                    return state.DaysPlayed - daysAtStart >= step.count;
                case TutorialGoal.Deliver:
                    return state.Delivered >= step.count;
                case TutorialGoal.MoveError:
                    return sawError;
                case TutorialGoal.AssignOffSkill:
                    return HasOffSkillWork();
                default:
                    return false;
            }
        }

        void OnMove(MoveOutcome o)
        {
            if (Done || Current.goal != TutorialGoal.MoveError || o.Check.Ok) return;
            if (o.Check.Concept == Current.concept && state.Log.Errors > errorsAtStart) sawError = true;
        }

        void Check()
        {
            while (!Done && Current.goal != TutorialGoal.Continue && IsSatisfied(Current)) Advance();
        }

        void Advance()
        {
            Index++;
            Mark();
            if (Done)
            {
                Completed?.Invoke();
                return;
            }
            StepStarted?.Invoke(Current);
            Check();
        }

        void Mark()
        {
            daysAtStart = state.DaysPlayed;
            errorsAtStart = state.Log.Errors;
            sawError = false;
        }

        bool HasOffSkillWork()
        {
            if (!state.HasTeam) return false;

            foreach (var d in state.Team.Members)
            {
                if (d.IsFree) continue;

                var card = state.Board.Find(d.CardId);
                if (card != null && state.Board.Columns[card.ColumnIndex] != state.Team.HomeColumn(d, state.Board)) return true;
            }
            return false;
        }
    }
}
