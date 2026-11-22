using System;
using System.Collections.Generic;
using System.Linq;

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
    /// <see cref="Details"/>. No fim, o painel fecha pelo botão <see cref="Close"/>.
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

        /// <summary>Botão do painel que o mentor usa para fechá-lo no fim do passo.</summary>
        public string Close;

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
    /// empresa no primeiro escritório num tour guiado, o Kanban no primeiro quadro, e volta cada vez que uma melhoria ou o
    /// porte libera uma mecânica nova.
    /// </summary>
    public static class MentorGuide
    {
        public const string OfficeIntro = "escritorio", BoardIntro = "quadro";

        public static readonly MentorTopic[] Topics =
        {
            Office(OfficeIntro, c => true,
                Say(GameText.Get("mentor.mentor_guide.oi_eu_sou_o_teo")),
                Click(GameText.Get("mentor.mentor_guide.o_mural_na_parede_tem"), "Mural", GameText.Get("mentor.mentor_guide.clique_no_mural"), "Offers/MURAL", "Offers/MURAL/Close",
                    GameText.Get("mentor.mentor_guide.sao_tres_por_vez_a"),
                    GameText.Get("mentor.mentor_guide.aceitar_paga_um_sinal_de"),
                    GameText.Get("mentor.mentor_guide.vamos_ver_o_resto_da")),
                Click(GameText.Get("mentor.mentor_guide.o_caixa_paga_a_folha"), "TileFinance", GameText.Get("mentor.mentor_guide.clique_em_financas"), "Bank/Panel", "Bank/Panel/Close",
                    GameText.Get("mentor.mentor_guide.aqui_voce_ve_quantos_dias"),
                    GameText.Get("mentor.mentor_guide.sem_caixa_e_sem_credito")),
                Say(GameText.Get("mentor.mentor_guide.esta_e_a_equipe_dois"), "Worker *"),
                Click(GameText.Get("mentor.mentor_guide.melhorias_deixam_o_trabalho_mais"), "TileUpgrades", GameText.Get("mentor.mentor_guide.clique_em_melhorias"), "ToolsPanel/Panel", "ToolsPanel/Panel/Close",
                    GameText.Get("mentor.mentor_guide.cada_cartao_e_uma_linha"),
                    GameText.Get("mentor.mentor_guide.tudo_e_compra_unica_paga")),
                Say(GameText.Get("mentor.mentor_guide.o_porte_sobe_cumprindo_as"), "TileTier"),
                Say(GameText.Get("mentor.mentor_guide.durante_o_contrato_melhorias_e"), "Door")),

            Board(BoardIntro, c => true,
                Say(GameText.Get("mentor.mentor_guide.este_e_o_quadro_do"), "Board"),
                Say(GameText.Get("mentor.mentor_guide.arraste_o_cartao_uma_coluna"), "Column dev"),
                Say(GameText.Get("mentor.mentor_guide.a_escala_e_sua_no"), "Column dev"),
                Say(GameText.Get("mentor.mentor_guide.o_qa_pode_reprovar_o"), "Column test"),
                Say(GameText.Get("mentor.mentor_guide.encerrar_dia_faz_a_equipe"), "EndDay")),

            new MentorTopic
            {
                Id = "dependencias",
                Place = MentorPlace.Board,
                When = c => true,
                OnBoard = state => state.Board.AllCards.Any(card => card.DependencyKnown && state.WaitsForDependency(card)),
                Steps = new[] { Say(GameText.Get("mentor.dependencies.ready"), "Column backlog") }
            },

            Office("escala-dev", c => c.HasUpgrade(Tools.AutoDev),
                Say(GameText.Get("mentor.mentor_guide.agora_a_escala_de_dev")),
                Say(GameText.Get("mentor.mentor_guide.automatico_poupa_cliques_mas_voce"))),
            Office("escala-qa", c => c.HasUpgrade(Tools.AutoQa),
                Say(GameText.Get("mentor.mentor_guide.a_escala_dos_testes_tambem"))),
            Office("parados", c => c.HasUpgrade(Tools.StalledUpgrade),
                Say(GameText.Get("mentor.mentor_guide.com_o_alerta_de_cartao"))),
            Office("cfd", c => c.HasUpgrade(Tools.FlowDiagram),
                Say(GameText.Get("mentor.mentor_guide.no_fim_de_cada_projeto"))),
            Office("previsao", c => c.HasUpgrade(Tools.ForecastUpgrade),
                Say(GameText.Get("mentor.mentor_guide.o_mural_agora_mostra_a"), "Mural"),
                Say(GameText.Get("mentor.mentor_guide.previsao_boa_vem_do_historico"), "Mural")),
            Office("pr", c => c.HasUpgrade(Tools.PullRequest),
                Say(GameText.Get("mentor.mentor_guide.com_a_revisao_por_pull"))),
            Office("ia", c => c.Data.aiPlan != AiPlan.None,
                Say(GameText.Get("mentor.mentor_guide.plano_de_ia_ligado_toda"), "Worker *"),
                Say(GameText.Get("mentor.mentor_guide.junte_a_ia_com_a"), "TileUpgrades")),
            Office("erp", c => c.HasUpgrade(Tools.Erp),
                Say(GameText.Get("mentor.mentor_guide.com_a_gestao_financeira_financas"), "TileFinance")),
            TierTopic(Tiers.Micro), TierTopic(Tiers.Small), TierTopic(Tiers.Medium), TierTopic(Tiers.Large), TierTopic(Tiers.Giant)
        };

        /// <summary>Passo de fala, com destaque opcional.</summary>
        public static MentorStep Say(string text, string target = null) => new MentorStep { Text = text, Target = target };

        /// <summary>Passo que espera o clique no destaque e depois detalha o painel que abriu.</summary>
        public static MentorStep Click(string text, string target, string task, string panel, string close, params string[] details) =>
            new MentorStep { Text = text, Target = target, Task = task, Panel = panel, Close = close, Details = details };

        static MentorTopic Office(string id, Func<Company, bool> when, params MentorStep[] steps) =>
            new MentorTopic { Id = id, Place = MentorPlace.Office, When = when, Steps = steps };

        static MentorTopic Board(string id, Func<Company, bool> when, params MentorStep[] steps) =>
            new MentorTopic { Id = id, Place = MentorPlace.Board, When = when, Steps = steps };

        static MentorTopic TierTopic(int tier) => Office("porte-" + tier, c => c.Tier >= tier,
            Say(GameText.Format("mentor.guide.tier_up", Tiers.Get(tier).Name.ToLowerInvariant()), "TileTier"),
            Say(GameText.Get("mentor.mentor_guide.em_melhorias_as_abas_com"), "TileUpgrades"));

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
