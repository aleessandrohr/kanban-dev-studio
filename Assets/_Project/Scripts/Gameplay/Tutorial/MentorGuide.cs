using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Onde a fala do mentor aparece.</summary>
    public enum MentorPlace
    {
        Office,
        Board
    }

    /// <summary>
    /// Um passo do tour do mentor (ADR-0075). O resto da tela escurece e o <see cref="Target"/> fica aceso. Num passo de clique,
    /// o mentor espera o jogador clicar no destaque; quando o <see cref="Panel"/> abre, ele fica nítido e o mentor dá os
    /// <see cref="Details"/>. O painel fica aberto para a próxima ação do jogador.
    /// </summary>
    public class MentorStep
    {
        /// <summary>A fala do passo.</summary>
        public string Text;

        /// <summary>Caminho do objeto da tela que fica aceso (null: só a tela escurecida). "*" no fim casa o começo do nome.</summary>
        public string Target;

        /// <summary>O que o jogador precisa fazer, na caixa de diálogo; com ele, o passo espera o clique no destaque.</summary>
        public string Task;

        /// <summary>Painel que abre com o clique e fica nítido nos detalhes.</summary>
        public string Panel;

        /// <summary>Falas com o painel aberto, à medida que o mentor mostra a mecânica.</summary>
        public string[] Details = new string[0];

        public bool WaitsForClick => !string.IsNullOrEmpty(Task);
    }

    /// <summary>Uma fala do mentor na campanha (ADR-0072): aparece uma vez por empresa, quando a condição vale.</summary>
    public class MentorTopic
    {
        public string Id;
        public MentorPlace Place;
        public MentorStep[] Steps;
        public Func<Company, bool> When;
        public Func<GameState, bool> OnBoard;

        /// <summary>Todas as falas do tópico, na ordem (passos e detalhes).</summary>
        public string[] Lines
        {
            get
            {
                var list = new List<string>();
                foreach (var s in Steps)
                {
                    list.Add(s.Text);
                    list.AddRange(s.Details);
                }
                return list.ToArray();
            }
        }
    }

    /// <summary>
    /// Téo na campanha (ADR-0072, ADR-0075; personagens.md: frases curtas, segunda pessoa, explica o porquê). Apresenta a
    /// empresa no primeiro escritório num tour guiado e o Kanban no primeiro quadro. Depois disso não volta (ADR-0106):
    /// as mecânicas novas aparecem como dicas em <see cref="CampaignTips"/>.
    /// </summary>
    public static class MentorGuide
    {
        public const string OfficeIntro = "escritorio", BoardIntro = "quadro";

        public static readonly MentorTopic[] Topics =
        {
            Office(OfficeIntro, c => true,
                Click(GameText.Get("mentor.office.open_offers"), "Mural", GameText.Get("mentor.mentor_guide.clique_no_mural"), "Offers/MURAL",
                    GameText.Get("mentor.office.compare_offers"))),

            // ADR-0106, etapa 3: o Téo só apresenta o jogo. O resto (melhorias, porte, ajuda) vira dica sem personagem
            // em <see cref="CampaignTips"/>.
            Board(BoardIntro, c => true,
                Say(GameText.Get("mentor.board.pull"), "Column dev"),
                Say(GameText.Get("mentor.board.assign"), "Column dev"),
                Say(GameText.Get("mentor.one_card.rule"), "Column dev"),
                Say(GameText.Get("mentor.board.week"), "EndDay"),
                Say(GameText.Get("mentor.board.qa"), "Column test"),
                Say(GameText.Get("mentor.dependencies.ready"), "Column backlog"))
        };

        /// <summary>Passo de fala, com destaque opcional.</summary>
        public static MentorStep Say(string text, string target = null) => new MentorStep { Text = text, Target = target };

        /// <summary>Passo que espera o clique no destaque e depois detalha o painel que abriu.</summary>
        public static MentorStep Click(string text, string target, string task, string panel, params string[] details) =>
            new MentorStep { Text = text, Target = target, Task = task, Panel = panel, Details = details };

        static MentorTopic Office(string id, Func<Company, bool> when, params MentorStep[] steps) =>
            new MentorTopic { Id = id, Place = MentorPlace.Office, When = when, Steps = steps };

        static MentorTopic Board(string id, Func<Company, bool> when, params MentorStep[] steps) =>
            new MentorTopic { Id = id, Place = MentorPlace.Board, When = when, Steps = steps };

        /// <summary>A próxima fala ainda não vista neste lugar, ou null.</summary>
        /// <summary>PULAR TOUR (ADR-0080): marca como vistas todas as falas que estão na fila deste lugar agora.</summary>
        public static void SkipAll(Company c, MentorPlace place, GameState state = null)
        {
            for (int i = 0; i < 64; i++)
            {
                var t = Next(c, place, state);
                if (t == null) return;
                c.MarkMentorSeen(t.Id);
            }
        }

        public static MentorTopic Next(Company c, MentorPlace place, GameState state = null)
        {
            if (c == null) return null;

            foreach (var t in Topics)
            {
                if (t.Place != place || c.HasSeenMentor(t.Id) || !t.When(c)) continue;
                if (t.OnBoard == null || (state != null && t.OnBoard(state))) return t;
            }
            return null;
        }
    }
}
