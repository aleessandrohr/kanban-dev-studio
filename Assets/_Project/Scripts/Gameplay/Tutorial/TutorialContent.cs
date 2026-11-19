namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Lições do Tutorial (ADR-0028): projetos curtos, um conceito por vez, sem riscos nem eventos, guiados pelo
    /// mentor (personagens.md: frases curtas, segunda pessoa, explica o porquê e não dá a resposta antes da tentativa).
    /// Ordem da escada: fluxo → WIP → equipe e realocação.
    /// </summary>
    public static class TutorialContent
    {
        public const int Backlog = 0, Todo = 1, Dev = 2, Test = 3, Done = 4;

        public static readonly TutorialLesson[] Lessons = { Flow(), Wip(), Team() };

        public static TutorialLesson Lesson(int index) => index >= 0 && index < Lessons.Length ? Lessons[index] : null;

        // ---- Lição 1: fluxo puxado ---------------------------------------------------------

        static TutorialLesson Flow() => new TutorialLesson
        {
            id = "tutorial-1-fluxo",
            title = GameText.Get("mentor.tutorial_content.licao_1_fluxo"),
            concept = Concept.Fluxo,
            create = () => Board("tutorial-1-fluxo", GameText.Get("mentor.tutorial_content.licao_1_fluxo"), null,
                Card("T1", GameText.Get("mentor.tutorial_content.tela_de_login"), 1, 1), Card("T2", GameText.Get("mentor.tutorial_content.cadastro_de_aluno"), 1, 1)),
            steps = new[]
            {
                TutorialStep.Say(GameText.Get("mentor.tutorial_content.oi_eu_sou_o_teo"),
                    GameText.Get("mentor.tutorial_content.cada_coluna_e_uma_etapa")),
                Move("T1", Todo, GameText.Get("mentor.tutorial_content.arraste_t1_do_backlog_para"), GameText.Get("mentor.tutorial_content.comece_escolhendo_o_que_vem")),
                Move("T1", Dev, GameText.Get("mentor.tutorial_content.puxe_t1_para_desenvolvimento"), GameText.Get("mentor.tutorial_content.agora_puxe_t1_para_desenvolvimento")),
                Days(1, GameText.Get("mentor.tutorial_content.clique_em_encerrar_dia"), GameText.Get("mentor.tutorial_content.trabalho_leva_tempo_cada_dia")),
                Move("T1", Test, GameText.Get("mentor.tutorial_content.puxe_t1_para_testes"), GameText.Get("mentor.tutorial_content.viu_a_borda_verde_a")),
                Days(1, GameText.Get("mentor.tutorial_content.encerre_mais_um_dia"), GameText.Get("mentor.tutorial_content.testar_tambem_leva_um_dia")),
                Deliver(1, GameText.Get("mentor.tutorial_content.puxe_t1_para_pronto"), GameText.Get("mentor.tutorial_content.testado_puxe_t1_para_pronto")),
                TutorialStep.Say(GameText.Get("mentor.tutorial_content.isso_e_fluxo_voce_so"),
                    GameText.Get("mentor.tutorial_content.agora_leve_o_t2_ate")),
                Deliver(2, GameText.Get("mentor.tutorial_content.leve_t2_ate_pronto"), GameText.Get("mentor.tutorial_content.sua_vez_t2_do_backlog")),
                TutorialStep.Say(GameText.Get("mentor.tutorial_content.muito_bem_o_tempo_de"),
                    GameText.Get("mentor.tutorial_content.proxima_licao_o_limite_de"))
            }
        };

        // ---- Lição 2: limite de WIP -------------------------------------------------------

        static TutorialLesson Wip() => new TutorialLesson
        {
            id = "tutorial-2-wip",
            title = GameText.Get("mentor.tutorial_content.licao_2_limite_de_wip"),
            concept = Concept.LimiteWip,
            create = () => Board("tutorial-2-wip", GameText.Get("mentor.tutorial_content.licao_2_limite_de_wip"), null,
                Card("W1", GameText.Get("mentor.tutorial_content.busca_de_livros"), 2, 1), Card("W2", GameText.Get("mentor.tutorial_content.reserva_de_sala"), 2, 1), Card("W3", GameText.Get("mentor.tutorial_content.agenda_de_provas"), 2, 1)),
            steps = new[]
            {
                TutorialStep.Say(GameText.Get("mentor.tutorial_content.wip_e_o_trabalho_em"),
                    GameText.Get("mentor.tutorial_content.neste_quadro_desenvolvimento_aceita_so")),
                new TutorialStep
                {
                    goal = TutorialGoal.ColumnCount, column = Dev, count = 2, task = GameText.Get("mentor.tutorial_content.leve_w1_e_w2_ate"),
                    lines = new[] { GameText.Get("mentor.tutorial_content.leve_w1_e_w2_ate") }
                },
                new TutorialStep
                {
                    goal = TutorialGoal.MoveError, concept = Concept.LimiteWip, task = GameText.Get("mentor.tutorial_content.ponha_w3_em_a_fazer"),
                    lines = new[] { GameText.Get("mentor.tutorial_content.agora_ponha_w3_em_a") }
                },
                TutorialStep.Say(GameText.Get("mentor.tutorial_content.barrou_ne_coluna_cheia_nao"),
                    GameText.Get("mentor.tutorial_content.comecar_mais_coisa_nao_faz")),
                Deliver(1, GameText.Get("mentor.tutorial_content.encerre_os_dias_e_entregue"), GameText.Get("mentor.tutorial_content.encerre_os_dias_ate_um")),
                TutorialStep.Say(GameText.Get("mentor.tutorial_content.isso_com_wip_baixo_o"),
                    GameText.Get("mentor.tutorial_content.proxima_licao_a_equipe_de"))
            }
        };

        // ---- Lição 3: equipe e realocação --------------------------------------------------

        static TutorialLesson Team() => new TutorialLesson
        {
            id = "tutorial-3-equipe",
            title = GameText.Get("mentor.tutorial_content.licao_3_equipe_e_gargalo"),
            concept = Concept.Fluxo,
            create = () => Board("tutorial-3-equipe", GameText.Get("mentor.tutorial_content.licao_3_equipe_e_gargalo"), TeamOf3(),
                Card("E1", GameText.Get("mentor.tutorial_content.boletim_online"), 1, 2), Card("E2", GameText.Get("mentor.tutorial_content.aviso_de_faltas"), 1, 2)),
            steps = new[]
            {
                TutorialStep.Say(GameText.Get("mentor.tutorial_content.agora_com_equipe_de_verdade"),
                    GameText.Get("mentor.tutorial_content.o_limite_de_cada_coluna")),
                new TutorialStep
                {
                    goal = TutorialGoal.ColumnCount, column = Dev, count = 2, task = GameText.Get("mentor.tutorial_content.leve_e1_e_e2_ate"),
                    lines = new[] { GameText.Get("mentor.tutorial_content.leve_e1_e_e2_ate") }
                },
                Days(1, GameText.Get("mentor.tutorial_content.encerre_o_dia"), GameText.Get("mentor.tutorial_content.encerre_o_dia_os_avisos")),
                Move("E1", Test, GameText.Get("mentor.tutorial_content.puxe_e1_para_testes"), GameText.Get("mentor.tutorial_content.os_dois_terminaram_o_desenvolvimento")),
                new TutorialStep
                {
                    goal = TutorialGoal.GiveRest, task = GameText.Get("mentor.tutorial_content.clique_em_ana_ou_caio"),
                    lines = new[]
                    {
                        GameText.Get("mentor.tutorial_content.repare_ana_e_caio_ficaram"),
                        GameText.Get("mentor.tutorial_content.clique_em_ana_ou_caio_2")
                    }
                },
                Days(1, GameText.Get("mentor.tutorial_content.encerre_o_dia"), GameText.Get("mentor.tutorial_content.a_folga_vale_um_dia")),
                Deliver(2, GameText.Get("mentor.tutorial_content.leve_e1_e_e2_ate_2"), GameText.Get("mentor.tutorial_content.agora_leve_os_dois_ate")),
                TutorialStep.Say(GameText.Get("mentor.tutorial_content.e_isso_voce_gerencia_o"),
                    GameText.Get("mentor.tutorial_content.no_jogo_completo_ainda_tem"))
            }
        };

        // ---- Montagem ---------------------------------------------------------------------

        static PhaseDefinition Board(string id, string name, TeamDef team, params CardDef[] cards)
        {
            var def = Phase1Content.Create();
            def.id = id;
            def.projectName = name;
            def.briefing = GameText.Get("mentor.tutorial_content.licao_guiada_pelo_mentor");
            def.cards = cards;
            def.events = new EventDef[0];
            def.nightmare = null;
            def.risk = null;
            def.totalDays = 15;
            def.startBudget = 20000;
            def.seed = 1;
            if (id == "tutorial-2-wip") def.columns[Dev] = new ColumnDef(Phase1Content.Dev, "Desenvolvimento", GameText.Get("mentor.tutorial_content.desenv"), ColumnKind.Work, 2);
            def.team = team;
            return def;
        }

        /// <summary>Equipe da lição: sem faltas nem férias, para o roteiro do mentor não mudar.</summary>
        static TeamDef TeamOf3() => new TeamDef
        {
            absenceChance = 0,
            vacationChance = 0,
            // Começa feliz (rendimento 100%), para cada cartão fechar o desenvolvimento em um dia.
            moraleStart = 100,
            members = new[]
            {
                new DeveloperDef("ana", GameText.Get("mentor.tutorial_content.ana"), Seniority.Pleno, Skill.Development, 0),
                new DeveloperDef("caio", GameText.Get("mentor.tutorial_content.caio"), Seniority.Senior, Skill.Development, 2),
                new DeveloperDef("duda", GameText.Get("mentor.tutorial_content.duda"), Seniority.Pleno, Skill.Testing, 3)
            }
        };

        static CardDef Card(string id, string title, int dev, int test) => new CardDef(id, title, "", CardKind.Funcionalidade, dev, test);

        static TutorialStep Move(string cardId, int column, string task, string line) =>
            new TutorialStep { goal = TutorialGoal.CardInColumn, cardId = cardId, column = column, task = task, lines = new[] { line } };

        static TutorialStep Days(int n, string task, string line) =>
            new TutorialStep { goal = TutorialGoal.EndDays, count = n, task = task, lines = new[] { line } };

        static TutorialStep Deliver(int n, string task, string line) =>
            new TutorialStep { goal = TutorialGoal.Deliver, count = n, task = task, lines = new[] { line } };
    }
}
