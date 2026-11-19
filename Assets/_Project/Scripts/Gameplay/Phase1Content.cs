namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Conteúdo padrão da Fase 1. O editor copia estes dados para o asset PhaseConfig
    /// (Assets/_Project/Data/Phase01_SistemaAcademico.asset); os testes usam a mesma fonte.
    /// Uma fase nova é um asset novo, não um código novo.
    /// </summary>
    public static class Phase1Content
    {
        public const string Backlog = "backlog";
        public const string Todo = "todo";
        public const string Dev = "dev";
        public const string Test = "test";
        public const string Done = "done";

        public static PhaseDefinition Create()
        {
            return new PhaseDefinition
            {
                id = "fase-01-sistema-academico",
                title = GameText.Get("cartoes.phase1content.fase_1_sistema_academico"),
                projectName = GameText.Get("cartoes.phase1content.sistema_academico"),
                briefing =
                    GameText.Get("cartoes.phase1content.a_equipe_vai_entregar_o") +
                    GameText.Get("cartoes.phase1content.arraste_cada_cartao_uma_coluna") +
                    GameText.Get("cartoes.phase1content.desenvolvimento_e_testes_tem_limite") +
                    GameText.Get("cartoes.phase1content.errar_faz_parte_cada_erro"),
                totalDays = 20,
                startBudget = 13000,
                dailyCost = 500,
                targetCycleTime = 5,
                star2Score = 1900,
                star3Score = 2900,
                easy = new DifficultyDef(26, 17000, new RiskDef(0.10, 0.10, 1)),
                hard = new DifficultyDef(14, 8500, new RiskDef(0.25, 0.25, 3)),
                normalRisk = new RiskDef(0.20, 0.20, 2),
                nightmare = NightmareContent.Create(),
                columns = new[]
                {
                    new ColumnDef(Backlog, "Backlog", GameText.Get("cartoes.phase1content.backlog"), ColumnKind.Queue),
                    new ColumnDef(Todo, GameText.Get("cartoes.phase1content.a_fazer"), GameText.Get("cartoes.phase1content.a_fazer_2"), ColumnKind.Queue),
                    new ColumnDef(Dev, "Desenvolvimento", GameText.Get("cartoes.phase1content.desenv"), ColumnKind.Work, 3),
                    new ColumnDef(Test, "Testes", GameText.Get("cartoes.phase1content.testes"), ColumnKind.Work, 2),
                    new ColumnDef(Done, "Pronto", GameText.Get("cartoes.phase1content.pronto"), ColumnKind.Done)
                },
                // work = { dias de desenvolvimento, dias de testes }
                cards = new[]
                {
                    new CardDef("KF-01", GameText.Get("cartoes.phase1content.login_de_alunos_e_professores"), GameText.Get("cartoes.phase1content.autenticacao_com_matricula_e_senha"), CardKind.Funcionalidade, 2, 1),
                    new CardDef("KF-02", GameText.Get("cartoes.phase1content.matricula_em_disciplinas"), GameText.Get("cartoes.phase1content.escolha_de_turmas_com_checagem"), CardKind.Funcionalidade, 3, 2),
                    new CardDef("KF-03", GameText.Get("cartoes.phase1content.cadastro_de_cursos"), GameText.Get("cartoes.phase1content.crud_de_cursos_e_grade"), CardKind.Funcionalidade, 1, 1),
                    new CardDef("KF-04", GameText.Get("cartoes.phase1content.relatorio_de_notas_por_turma"), GameText.Get("cartoes.phase1content.exportar_notas_e_medias_da"), CardKind.Funcionalidade, 2, 2),
                    new CardDef("KF-05", GameText.Get("cartoes.phase1content.estoque_da_biblioteca"), GameText.Get("cartoes.phase1content.entrada_saida_e_emprestimo_de"), CardKind.Funcionalidade, 3, 1),
                    new CardDef("KF-06", GameText.Get("cartoes.phase1content.recuperacao_de_senha"), GameText.Get("cartoes.phase1content.link_de_redefinicao_por_e"), CardKind.Funcionalidade, 1, 1),
                    new CardDef("KF-07", GameText.Get("cartoes.phase1content.corrigir_arredondamento_de_nota"), GameText.Get("cartoes.phase1content.media_6_95_aparece_como"), CardKind.Defeito, 1, 1),
                    new CardDef("KF-08", GameText.Get("cartoes.phase1content.historico_escolar_em_pdf"), GameText.Get("cartoes.phase1content.gerar_documento_assinado"), CardKind.Funcionalidade, 2, 1),
                    new CardDef("KF-09", GameText.Get("cartoes.phase1content.lancamento_de_frequencia"), GameText.Get("cartoes.phase1content.chamada_por_aula_com_faltas"), CardKind.Funcionalidade, 2, 2)
                },
                events = new[]
                {
                    new EventDef
                    {
                        id = "ev-defeito-critico",
                        day = 4,
                        title = GameText.Get("cartoes.phase1content.defeito_critico_nos_testes"),
                        description = GameText.Get("cartoes.phase1content.os_testes_de_card_encontraram"),
                        concept = Concept.Impedimentos,
                        target = EventTarget.CardInLastWorkColumn,
                        options = new[]
                        {
                            new EventOptionDef
                            {
                                label = "Investigar", outcome = OutcomeKind.Correct, scoreDelta = 80, budgetDelta = -300,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 1,
                                explanation = GameText.Get("cartoes.phase1content.acerto_o_impedimento_fica_visivel")
                            },
                            new EventOptionDef
                            {
                                label = GameText.Get("cartoes.phase1content.realocar_profissional"), outcome = OutcomeKind.Partial, scoreDelta = 20, budgetDelta = -1500,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 1,
                                explanation = GameText.Get("cartoes.phase1content.parcial_trazer_alguem_de_outro")
                            },
                            new EventOptionDef
                            {
                                label = "Ignorar", outcome = OutcomeKind.Wrong, scoreDelta = -60, budgetDelta = -2500,
                                effect = EventEffect.None,
                                explanation = GameText.Get("cartoes.phase1content.erro_esconder_um_impedimento_nao")
                            }
                        }
                    },
                    new EventDef
                    {
                        id = "ev-gerente-wip",
                        day = 7,
                        title = GameText.Get("cartoes.phase1content.pressao_para_comecar_mais_tarefas"),
                        description = GameText.Get("cartoes.phase1content.o_gerente_quer_duas_tarefas"),
                        concept = Concept.LimiteWip,
                        target = EventTarget.None,
                        options = new[]
                        {
                            new EventOptionDef
                            {
                                label = GameText.Get("cartoes.phase1content.mostrar_o_quadro_e_negociar"), outcome = OutcomeKind.Correct, scoreDelta = 80, budgetDelta = 0,
                                effect = EventEffect.None,
                                explanation = GameText.Get("cartoes.phase1content.acerto_o_quadro_mostra_que")
                            },
                            new EventOptionDef
                            {
                                label = GameText.Get("cartoes.phase1content.aceitar_e_fazer_tudo_junto"), outcome = OutcomeKind.Wrong, scoreDelta = -50, budgetDelta = -500,
                                effect = EventEffect.AddWorkToColumn, effectAmount = 1, columnId = Dev,
                                explanation = GameText.Get("cartoes.phase1content.erro_trabalhar_em_tudo_ao")
                            },
                            new EventOptionDef
                            {
                                label = GameText.Get("cartoes.phase1content.comecar_fora_do_quadro"), outcome = OutcomeKind.Wrong, scoreDelta = -60, budgetDelta = -800,
                                effect = EventEffect.None,
                                explanation = GameText.Get("cartoes.phase1content.erro_trabalho_invisivel_nao_aparece")
                            }
                        }
                    },
                    new EventDef
                    {
                        id = "ev-pedido-urgente",
                        day = 9,
                        title = GameText.Get("cartoes.phase1content.pedido_urgente_da_reitoria"),
                        description = GameText.Get("cartoes.phase1content.a_reitoria_precisa_do_relatorio"),
                        concept = Concept.Priorizacao,
                        target = EventTarget.None,
                        injectCard = new CardDef("KF-10", GameText.Get("cartoes.phase1content.relatorio_de_alunos_ativos"), GameText.Get("cartoes.phase1content.pedido_urgente_da_reitoria"), CardKind.Urgente, 1, 1),
                        options = new[]
                        {
                            new EventOptionDef
                            {
                                label = GameText.Get("cartoes.phase1content.topo_do_a_fazer"), outcome = OutcomeKind.Correct, scoreDelta = 80, budgetDelta = 0,
                                effect = EventEffect.InjectCard, columnId = Todo,
                                explanation = GameText.Get("cartoes.phase1content.acerto_o_urgente_fica_no")
                            },
                            new EventOptionDef
                            {
                                label = GameText.Get("cartoes.phase1content.fim_do_backlog"), outcome = OutcomeKind.Partial, scoreDelta = 10, budgetDelta = 0,
                                effect = EventEffect.InjectCard, columnId = Backlog,
                                explanation = GameText.Get("cartoes.phase1content.parcial_o_pedido_ficou_visivel")
                            },
                            new EventOptionDef
                            {
                                label = GameText.Get("cartoes.phase1content.parar_uma_tarefa_em_andamento"), outcome = OutcomeKind.Wrong, scoreDelta = -50, budgetDelta = -500,
                                effect = EventEffect.InjectCard, columnId = Todo,
                                explanation = GameText.Get("cartoes.phase1content.erro_interromper_trabalho_em_andamento")
                            }
                        }
                    }
                },
                scoring = new ScoringDef()
            };
        }
    }
}
