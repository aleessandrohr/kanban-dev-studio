namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Modo Pesadelo da Fase 1: projeto de verdade. Requisito muda, gente sai de férias, bug aparece todo dia
    /// e produção cai na pior hora. Alguns eventos são obrigatórios: não há saída boa, só o menor dano.
    /// Valores balanceados por simulação (DECISIONS KF-015 e KF-018).
    /// </summary>
    public static class NightmareContent
    {
        const string Dev = Phase1Content.Dev;
        const string Test = Phase1Content.Test;
        const string Todo = Phase1Content.Todo;
        const string Backlog = Phase1Content.Backlog;

        public static NightmareDef Create()
        {
            return new NightmareDef
            {
                totalDays = 22,
                startBudget = 16000,
                star2Score = 2600,
                star3Score = 3800,
                setbackChance = 0.35,
                setbackRolls = 2,
                risk = new RiskDef(0.35, 0.40, 4),
                bugCards = new[]
                {
                    new CardDef("BUG-01", GameText.Get("eventos.nightmare_content.boletim_soma_faltas_em_dobro"), GameText.Get("eventos.nightmare_content.encontrado_por_um_aluno"), CardKind.Defeito, 1, 1),
                    new CardDef("BUG-02", GameText.Get("eventos.nightmare_content.tela_de_turma_trava_no"), GameText.Get("eventos.nightmare_content.relatado_pela_secretaria"), CardKind.Defeito, 2, 1),
                    new CardDef("BUG-03", GameText.Get("eventos.nightmare_content.e_mail_de_senha_cai"), GameText.Get("eventos.nightmare_content.relatado_pelo_suporte"), CardKind.Defeito, 1, 1)
                },
                setbacks = new[]
                {
                    new SetbackDef { title = GameText.Get("eventos.nightmare_content.bug_novo"), kind = SetbackKind.BugInCard, amount = 1, weight = 5,
                        text = GameText.Get("eventos.nightmare_content.apareceu_um_bug_em_card") },
                    new SetbackDef { title = GameText.Get("eventos.nightmare_content.teste_reprovado"), kind = SetbackKind.TestRegression, amount = 1, weight = 3,
                        text = GameText.Get("eventos.nightmare_content.card_reprovou_nos_testes_de") },
                    new SetbackDef { title = GameText.Get("eventos.nightmare_content.desenvolvedor_doente"), kind = SetbackKind.ColumnStop, columnId = Dev, weight = 2,
                        text = GameText.Get("eventos.nightmare_content.a_equipe_de_desenvolvimento_faltou") },
                    new SetbackDef { title = GameText.Get("eventos.nightmare_content.ambiente_fora_do_ar"), kind = SetbackKind.ColumnStop, columnId = Test, weight = 2,
                        text = GameText.Get("eventos.nightmare_content.o_ambiente_de_testes_caiu") },
                    new SetbackDef { title = GameText.Get("eventos.nightmare_content.gasto_imprevisto"), kind = SetbackKind.BudgetHit, amount = 300, weight = 2,
                        text = GameText.Get("eventos.nightmare_content.a_licenca_de_uma_ferramenta") },
                    new SetbackDef { title = GameText.Get("eventos.nightmare_content.defeito_no_backlog"), kind = SetbackKind.NewBug, weight = 2,
                        text = GameText.Get("eventos.nightmare_content.um_defeito_novo_entrou_no") }
                },
                events = new[]
                {
                    new EventDef
                    {
                        id = "pes-requisito", day = 2, title = GameText.Get("eventos.nightmare_content.o_cliente_mudou_o_requisito"),
                        description = GameText.Get("eventos.nightmare_content.a_regra_de_card_mudou"),
                        concept = Concept.Priorizacao, target = EventTarget.CardInFirstWorkColumn,
                        options = new[]
                        {
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.renegociar_o_escopo"), outcome = OutcomeKind.Correct, scoreDelta = 60,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 1,
                                explanation = GameText.Get("eventos.nightmare_content.acerto_mudanca_entra_no_quadro") },
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.aceitar_tudo"), outcome = OutcomeKind.Wrong, scoreDelta = -50, budgetDelta = -300,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 2,
                                explanation = GameText.Get("eventos.nightmare_content.erro_aceitar_sem_renegociar_esconde") },
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.ignorar_a_mudanca"), outcome = OutcomeKind.Wrong, scoreDelta = -80, budgetDelta = -1200,
                                explanation = GameText.Get("eventos.nightmare_content.erro_entregar_o_que_o") }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-homologacao", day = 3, forced = true, title = GameText.Get("eventos.nightmare_content.homologacao_caiu"),
                        description = GameText.Get("eventos.nightmare_content.o_servidor_de_homologacao_parou"),
                        concept = Concept.Impedimentos,
                        options = new[]
                        {
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.pagar_o_conserto"), outcome = OutcomeKind.Correct, scoreDelta = 0, budgetDelta = -700,
                                explanation = GameText.Get("eventos.nightmare_content.menor_dano_custou_r_700") },
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.esperar_o_suporte"), outcome = OutcomeKind.Partial, scoreDelta = -40,
                                effect = EventEffect.AddWorkToColumn, effectAmount = 1, columnId = Test,
                                explanation = GameText.Get("eventos.nightmare_content.parcial_economizou_mas_cada_cartao") }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-hotfix-seguranca", day = 5, forced = true, title = GameText.Get("eventos.nightmare_content.falha_de_seguranca_em_producao"),
                        description = GameText.Get("eventos.nightmare_content.sessoes_de_alunos_estao_vazando"),
                        concept = Concept.Priorizacao,
                        injectCard = new CardDef("HF-01", GameText.Get("eventos.nightmare_content.corrigir_vazamento_de_sessoes"), GameText.Get("eventos.nightmare_content.critico_bloqueia_a_entrada_de"), CardKind.Critico, 1, 1) { dueDays = 4 },
                        options = new[]
                        {
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.colocar_no_topo_do_a"), outcome = OutcomeKind.Correct, scoreDelta = 0,
                                effect = EventEffect.InjectCard, columnId = Todo,
                                explanation = GameText.Get("eventos.nightmare_content.ordem_cumprida_nada_entra_em") }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-ferias", day = 6, title = GameText.Get("eventos.nightmare_content.desenvolvedor_saiu_de_ferias"),
                        description = GameText.Get("eventos.nightmare_content.sobraram_menos_pessoas_para_o"),
                        concept = Concept.LimiteWip,
                        options = new[]
                        {
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.reduzir_o_wip_para_2"), outcome = OutcomeKind.Correct, scoreDelta = 60,
                                effect = EventEffect.ReduceWip, effectAmount = 1, columnId = Dev,
                                explanation = GameText.Get("eventos.nightmare_content.acerto_o_limite_acompanha_a") },
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.contratar_temporario"), outcome = OutcomeKind.Partial, scoreDelta = 0, budgetDelta = -1500,
                                explanation = GameText.Get("eventos.nightmare_content.parcial_mantem_o_ritmo_mas") },
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.fingir_que_nada_mudou"), outcome = OutcomeKind.Wrong, scoreDelta = -60,
                                effect = EventEffect.AddWorkToColumn, effectAmount = 1, columnId = Dev,
                                explanation = GameText.Get("eventos.nightmare_content.erro_o_quadro_mente_sobre") }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-demo", day = 8, title = GameText.Get("eventos.nightmare_content.diretoria_quer_uma_demo_amanha"),
                        description = GameText.Get("eventos.nightmare_content.a_demo_nao_estava_no"),
                        concept = Concept.Fluxo,
                        options = new[]
                        {
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.mostrar_o_que_esta_pronto"), outcome = OutcomeKind.Correct, scoreDelta = 60,
                                explanation = GameText.Get("eventos.nightmare_content.acerto_quem_esta_no_fluxo") },
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.parar_para_preparar"), outcome = OutcomeKind.Partial, scoreDelta = -20,
                                effect = EventEffect.AddWorkToColumn, effectAmount = 1, columnId = Dev,
                                explanation = GameText.Get("eventos.nightmare_content.parcial_a_demo_ficou_bonita") },
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.fazer_tela_falsa"), outcome = OutcomeKind.Wrong, scoreDelta = -80, budgetDelta = -600,
                                explanation = GameText.Get("eventos.nightmare_content.erro_vendeu_o_que_nao") }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-auditoria", day = 10, forced = true, title = GameText.Get("eventos.nightmare_content.auditoria_da_reitoria"),
                        description = GameText.Get("eventos.nightmare_content.a_auditoria_e_obrigatoria_e"),
                        concept = Concept.Impedimentos,
                        options = new[]
                        {
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.contratar_consultoria"), outcome = OutcomeKind.Correct, scoreDelta = 0, budgetDelta = -800,
                                explanation = GameText.Get("eventos.nightmare_content.menor_dano_r_800_para") },
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.equipe_atende"), outcome = OutcomeKind.Partial, scoreDelta = -30,
                                effect = EventEffect.AddWorkToAllColumns, effectAmount = 1,
                                explanation = GameText.Get("eventos.nightmare_content.parcial_sem_custo_direto_mas") }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-hotfix-notas", day = 11, forced = true, title = GameText.Get("eventos.nightmare_content.notas_erradas_em_producao"),
                        description = GameText.Get("eventos.nightmare_content.o_fechamento_do_semestre_publicou"),
                        concept = Concept.Priorizacao,
                        injectCard = new CardDef("HF-02", GameText.Get("eventos.nightmare_content.republicar_notas_do_semestre"), GameText.Get("eventos.nightmare_content.critico_bloqueia_a_entrada_de"), CardKind.Critico, 1, 1) { dueDays = 3 },
                        options = new[]
                        {
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.colocar_no_topo_do_a"), outcome = OutcomeKind.Correct, scoreDelta = 0,
                                effect = EventEffect.InjectCard, columnId = Todo,
                                explanation = GameText.Get("eventos.nightmare_content.ordem_cumprida_hf_02_passa") }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-fornecedor", day = 12, title = GameText.Get("eventos.nightmare_content.fornecedor_atrasou_a_api"),
                        description = GameText.Get("eventos.nightmare_content.card_depende_de_uma_api"),
                        concept = Concept.Impedimentos, target = EventTarget.CardInFirstWorkColumn,
                        options = new[]
                        {
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.escalar_o_impedimento"), outcome = OutcomeKind.Correct, scoreDelta = 60, budgetDelta = -300,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 1,
                                explanation = GameText.Get("eventos.nightmare_content.acerto_impedimento_visivel_e_cobrado") },
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.esperar_calado"), outcome = OutcomeKind.Wrong, scoreDelta = -60,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 3,
                                explanation = GameText.Get("eventos.nightmare_content.erro_ninguem_sabia_do_bloqueio") }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-escopo", day = 13, title = GameText.Get("eventos.nightmare_content.reitoria_pediu_mais_uma_tela"),
                        description = GameText.Get("eventos.nightmare_content.faltando_poucos_dias_pediram_um"),
                        concept = Concept.Priorizacao,
                        injectCard = new CardDef("CR-01", GameText.Get("eventos.nightmare_content.painel_da_reitoria"), GameText.Get("eventos.nightmare_content.pedido_fora_do_escopo"), CardKind.Urgente, 2, 1),
                        options = new[]
                        {
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.negociar_para_depois"), outcome = OutcomeKind.Correct, scoreDelta = 60,
                                explanation = GameText.Get("eventos.nightmare_content.acerto_o_quadro_mostra_que") },
                            new EventOptionDef { label = GameText.Get("eventos.nightmare_content.aceitar_no_backlog"), outcome = OutcomeKind.Wrong, scoreDelta = -40,
                                effect = EventEffect.InjectCard, columnId = Backlog,
                                explanation = GameText.Get("eventos.nightmare_content.erro_mais_um_cartao_para") }
                        }
                    }
                }
            };
        }
    }
}
