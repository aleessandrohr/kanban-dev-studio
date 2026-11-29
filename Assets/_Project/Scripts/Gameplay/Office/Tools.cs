using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Plano de IA da empresa (ADR-0053, ADR-0057): sem IA, assistente de código, agente ou squad de agentes.</summary>
    public enum AiPlan
    {
        None,
        Assistant,
        Agent,
        Squad
    }

    /// <summary>Tipo de melhoria: a aba onde a linha aparece (ADR-0067).</summary>
    public enum ToolTab
    {
        Team,
        Quality,
        Flow,
        Infrastructure,
        Ai
    }

    /// <summary>
    /// Um nível de uma linha de melhoria (ADR-0056, ADR-0067, ADR-0073): compra única
    /// (prática, equipamento, ambiente ou ferramenta). O efeito vale em todo projeto depois da compra. Desde a beta.76
    /// o efeito de cada nível já é o total da linha: o nível II substitui o I, com números maiores ou algo a mais.
    /// </summary>
    public class ToolDef
    {
        public string Id;
        public string Name;
        /// <summary>O que muda no quadro, numa frase (a vantagem).</summary>
        public string Detail;
        /// <summary>O preço que não está no custo: limite, troca ou quando não rende (a desvantagem).</summary>
        public string Downside;
        /// <summary>Conceito de Kanban ou de Engenharia de Software que o item representa.</summary>
        public string Concept;
        public ToolTab Tab;
        /// <summary>Preço da compra única, em R$ do Normal (ADR-0073: não há mais assinatura).</summary>
        public int Price;
        /// <summary>Porte da empresa que libera este nível (ADR-0055).</summary>
        public int Tier;
        /// <summary>Linha de melhoria a que pertence e o nível dentro dela (1 = I).</summary>
        public string Line;
        public int Level;
        public ToolEffects Effects = new ToolEffects();

    }

    /// <summary>
    /// Linha de melhoria (ADR-0067): um cartão na tela, com níveis que se compram em ordem. A linha aparece no porte
    /// do nível I; cada nível seguinte tem o próprio porte mínimo.
    /// </summary>
    public class ToolLine
    {
        public string Id;
        public string Name;
        /// <summary>O problema que a linha resolve, numa frase.</summary>
        public string Summary;
        public ToolTab Tab;
        public ToolDef[] Levels;

        /// <summary>Porte em que a linha aparece para compra.</summary>
        public int Tier => Levels[0].Tier;
    }

    /// <summary>Números de um plano de IA. O efeito no quadro é o de ADR-0037, com a força do plano.</summary>
    public class AiPlanDef
    {
        public AiPlan Plan;
        public string Name;
        public string Detail;
        /// <summary>Porte que libera o plano (ADR-0055).</summary>
        public int Tier;
        /// <summary>Preço da compra do plano, em R$ do Normal (ADR-0073); escolher entre planos comprados não custa.</summary>
        public int Price;
        public int DevPercent;
        public int TestPercent;
        /// <summary>Risco de bug sem revisão de código (sem Pull Request).</summary>
        public double UnreviewedBug;
        /// <summary>Risco de bug com revisão por Pull Request.</summary>
        public double ReviewedBug;
    }

    /// <summary>
    /// Melhorias da empresa (ADR-0053, ADR-0056, ADR-0067): linhas por tipo (equipe, qualidade, fluxo, infraestrutura e
    /// IA), cada uma com níveis que o porte libera. A empresa começa sem nenhuma. Preços em R$ do Normal; a dificuldade
    /// escala como os salários.
    /// </summary>
    public static class Tools
    {
        // Infraestrutura
        /// <summary>Repositório e nuvem saíram (parte 6): nenhum contrato exige compra. Os ids ficam para a migração dos saves.</summary>
        public const string RetiredRepo = "repo", RetiredCloud = "nuvem";
        /// <summary>Quanto custavam (beta.42 a .45), devolvido a quem comprou.</summary>
        public const int RetiredRepoPrice = 600, RetiredCloudPrice = 1500;

        public const string Erp = "erp", Backup = "backup", Pipeline = "cicd", Platform = "plataforma";
        // Equipe
        public const string Pantry = "copa", Ergonomics = "ergo", RestRoom = "descanso", Hybrid = "hibrido";
        public const string Chat = "chat", Wiki = "wiki", DevEnv = "devenv", Retro = "retro", Mentoring = "mentoria", Dojo = "dojo";
        /// <summary>Programação em par, que saiu com o trabalho em par (parte 6); saves trocam pelo dojo.</summary>
        public const string RetiredPairing = "par";
        // Qualidade
        public const string PullRequest = "pr", Lint = "lint", TestKit = "testes", Staging = "homolog", Canary = "canario", Monitoring = "monitor";
        public const string DefinitionOfDone = "dod", Prototype = "prototipo", Portfolio = "portfolio";
        // Fluxo e métricas
        public const string StalledUpgrade = "parados", FlowDiagram = "cfd", ForecastUpgrade = "previsao";
        public const string AutoDev = "escaladev", AutoQa = "escalaqa", AutoReview = "escalarevisao", AutoVacation = "feriasauto";
        // IA: o que reduz o risco do plano de IA (o plano se escolhe à parte)
        public const string AiReview = "iarevisao", AiCodebase = "iabase";

        /// <summary>Testes automatizados: rendimento nas colunas de Testes, em %.</summary>
        public const int TestKitPercent = 115;

        public static int AiSeatCost(AiPlan plan) =>
            plan == AiPlan.Assistant ? 26 : plan == AiPlan.Agent ? 52 : plan == AiPlan.Squad ? 104 : 0;

        public static int WeeklyCost(System.Collections.Generic.List<string> owned, AiPlan plan,
            System.Collections.Generic.List<DeveloperDef> team)
        {
            int seats = team.Count;
            int developers = team.FindAll(person => person.skill == Skill.Development).Count;
            int ai = AiSeatCost(plan);
            int cost = ai * developers;
            if (owned.Contains(PullRequest) || owned.Contains(Pipeline)) cost += 6 * seats;
            if (owned.Contains(Staging) || owned.Contains(Platform)) cost += 28;
            if (owned.Contains(Prototype)) cost += 22;
            return cost;
        }
        /// <summary>Alerta de cartão parado: dias pronto sem ninguém puxar.</summary>
        public const int StalledDays = 2;

        public static readonly ToolDef[] All =
        {
            // ---- Infraestrutura: tudo compra única por nível (ADR-0073: não há mais assinatura) ----
            Purchase(Erp, GameText.Get("escritorio.tools.gestao_financeira_erp"), GameText.Get("escritorio.tools.em_financas_a_projecao_do"),
                GameText.Get("escritorio.tools.nao_acelera_o_quadro_so"), GameText.Get("escritorio.tools.planejamento_financeiro"), Tiers.Micro, 2000, null),
            Purchase(Backup, GameText.Get("escritorio.tools.nobreak_e_backup"), GameText.Get("escritorio.tools.queda_de_energia_nao_derruba"),
                GameText.Get("escritorio.tools.so_protege_contra_a_queda"), "Continuidade", Tiers.Garage, 500, new ToolEffects { delayPercent = 85 }),
            Purchase(Pipeline, GameText.Get("escritorio.tools.pipeline_de_ci_cd"), GameText.Get("escritorio.tools.build_testes_e_publicacao_automaticos"),
                GameText.Get("escritorio.tools.caro_so_se_paga_quando"), GameText.Get("escritorio.tools.entrega_continua"), Tiers.Small, 8750, new ToolEffects { delayPercent = 60 }),
            Purchase(Platform, GameText.Get("escritorio.tools.plataforma_interna_de_engenharia"), GameText.Get("escritorio.tools.deploy_banco_e_logs_em"),
                GameText.Get("escritorio.tools.o_nivel_mais_caro_da"), GameText.Get("escritorio.tools.engenharia_de_plataforma"), Tiers.Giant, 15000, new ToolEffects { delayPercent = 60, bugPercent = 90 }),

            // ---- Equipe ----
            Purchase(Pantry, GameText.Get("escritorio.tools.copa_com_cafe_e_lanche"), GameText.Get("escritorio.tools.a_equipe_comeca_cada_projeto"),
                GameText.Get("escritorio.tools.vale_so_no_comeco_bug"), GameText.Get("escritorio.tools.clima_da_equipe"), Tiers.Micro, 3750, new ToolEffects { staminaCostPercent = 90 }),
            Purchase(Ergonomics, GameText.Get("escritorio.tools.mesas_ergonomicas"), GameText.Get("escritorio.tools.cadeira_boa_e_monitor_extra"),
                GameText.Get("escritorio.tools.nao_recupera_stamina_quem_esta"), GameText.Get("escritorio.tools.ritmo_sustentavel"), Tiers.Small, 5000, new ToolEffects { staminaCostPercent = 80 }),
            Purchase(RestRoom, GameText.Get("escritorio.tools.sala_de_descanso"), GameText.Get("escritorio.tools.quem_descansa_ou_fica_livre"),
                GameText.Get("escritorio.tools.so_ajuda_quem_esta_livre"), GameText.Get("escritorio.tools.ritmo_sustentavel"), Tiers.Medium, 7500, new ToolEffects { staminaCostPercent = 80, restGainBonus = 10 }),
            Purchase(Hybrid, GameText.Get("escritorio.tools.escritorio_hibrido"), GameText.Get("escritorio.tools.casa_e_escritorio_10_de"),
                GameText.Get("escritorio.tools.o_nivel_mais_caro_da_2"), GameText.Get("escritorio.tools.pessoas_no_centro"), Tiers.Giant, 22500,
                new ToolEffects { staminaCostPercent = 70, restGainBonus = 10 }),
            Purchase(Chat, GameText.Get("escritorio.tools.chat_da_equipe"), GameText.Get("escritorio.tools.duvida_resolvida_na_hora_trocar"),
                GameText.Get("escritorio.tools.so_ajuda_quando_alguem_troca"), GameText.Get("escritorio.tools.comunicacao"), Tiers.Garage, 2000, new ToolEffects { contextSwitchBonus = 12 }),
            Purchase(Wiki, GameText.Get("escritorio.tools.wiki_da_equipe"), GameText.Get("escritorio.tools.contexto_escrito_trocar_de_cartao"),
                GameText.Get("escritorio.tools.so_ajuda_na_troca_de"), GameText.Get("escritorio.tools.conhecimento_compartilhado"), Tiers.Garage, 2000,
                new ToolEffects { contextSwitchBonus = 25 }),
            Purchase(DevEnv, GameText.Get("escritorio.tools.ambiente_de_dev_na_nuvem"), GameText.Get("escritorio.tools.o_ambiente_sobe_pronto_trocar"),
                GameText.Get("escritorio.tools.o_mesmo_tipo_de_ganho"), GameText.Get("escritorio.tools.onboarding_rapido"), Tiers.Medium, 3000, new ToolEffects { contextSwitchBonus = 38 }),
            Purchase(Retro, "Retrospectiva", GameText.Get("escritorio.tools.a_equipe_ajusta_o_processo"),
                GameText.Get("escritorio.tools.efeito_pequeno_vale_pelo_habito"), GameText.Get("escritorio.tools.melhoria_continua"), Tiers.Small, 3750, new ToolEffects { delayPercent = 90 }),
            Purchase(Mentoring, GameText.Get("escritorio.tools.programa_de_mentoria"), GameText.Get("escritorio.tools.quem_e_mais_experiente_ensina"),
                GameText.Get("escritorio.tools.xp_nao_entrega_projeto_o"), GameText.Get("escritorio.tools.crescimento_da_equipe"), Tiers.Small, 5000, new ToolEffects { delayPercent = 90, xpPercent = 125 }),
            Purchase(Dojo, GameText.Get("escritorio.tools.dojo_de_codigo"), GameText.Get("escritorio.tools.a_equipe_treina_junto_toda"),
                GameText.Get("escritorio.tools.uma_tarde_parada_por_semana"), GameText.Get("escritorio.tools.aprendizado_continuo"), Tiers.Large, 10000, new ToolEffects { delayPercent = 90, bugPercent = 90, xpPercent = 135 }),

            // ---- Qualidade ----
            Purchase(PullRequest, GameText.Get("escritorio.tools.revisao_por_pull_request"), GameText.Get("escritorio.tools.outra_pessoa_revisa_cada_mudanca"),
                GameText.Get("escritorio.tools.nao_acelera_o_ganho_e"), GameText.Get("escritorio.tools.code_review"), Tiers.Micro, 5000,
                new ToolEffects { bugPercent = 90, codeReview = true }),
            Purchase(Lint, GameText.Get("escritorio.tools.analise_estatica_de_codigo"), GameText.Get("escritorio.tools.aponta_erro_comum_antes_do"),
                GameText.Get("escritorio.tools.nao_acelera_o_quadro_so_2"), GameText.Get("escritorio.tools.qualidade_na_origem"), Tiers.Small, 2000, new ToolEffects { bugPercent = 75, codeReview = true }),
            Purchase(TestKit, GameText.Get("escritorio.tools.testes_automatizados"), GameText.Get("escritorio.tools.qa_rende_15_a_mais"),
                GameText.Get("escritorio.tools.so_ajuda_nas_colunas_de"), GameText.Get("escritorio.tools.testes_de_regressao"), Tiers.Small, 6250,
                new ToolEffects { testPercent = TestKitPercent, bugPercent = 90 }),
            Purchase(Staging, GameText.Get("escritorio.tools.ambiente_de_homologacao"), GameText.Get("escritorio.tools.o_cliente_testa_antes_40"),
                GameText.Get("escritorio.tools.nao_acelera_o_quadro_so_3"), GameText.Get("escritorio.tools.validacao_antes_da_producao"), Tiers.Medium, 6250,
                new ToolEffects { testPercent = TestKitPercent, bugPercent = 90, clientReviewPercent = 85 }),
            Purchase(Canary, GameText.Get("escritorio.tools.deploy_canario_e_feature_flags"), GameText.Get("escritorio.tools.a_mudanca_vai_para_poucos"),
                GameText.Get("escritorio.tools.caro_para_o_efeito_vale"), GameText.Get("escritorio.tools.entrega_segura"), Tiers.Large, 8750,
                new ToolEffects { testPercent = 125, bugPercent = 80, clientReviewPercent = 70 }),
            Purchase(Monitoring, GameText.Get("escritorio.tools.monitoramento_e_alertas"), GameText.Get("escritorio.tools.bug_em_producao_chega_diagnosticado"),
                GameText.Get("escritorio.tools.nao_evita_o_bug_so"), "Observabilidade", Tiers.Large, 10000, new ToolEffects { testPercent = 125, bugPercent = 80, clientReviewPercent = 70, smallBugs = true }),
            Purchase(DefinitionOfDone, GameText.Get("escritorio.tools.definicao_de_pronto"), GameText.Get("escritorio.tools.criterio_de_aceite_combinado_o"),
                GameText.Get("escritorio.tools.nao_muda_bug_nem_prazo"), GameText.Get("escritorio.tools.criterio_de_aceite"), Tiers.Micro, 3000, new ToolEffects { clientReviewPercent = 80 }),
            Purchase(Prototype, GameText.Get("escritorio.tools.prototipo_de_telas"), GameText.Get("escritorio.tools.o_cliente_aprova_o_desenho"),
                GameText.Get("escritorio.tools.so_ajuda_nos_ajustes_do"), GameText.Get("escritorio.tools.validar_cedo"), Tiers.Micro, 5000, new ToolEffects { clientReviewPercent = 60 }),
            Purchase(Portfolio, GameText.Get("escritorio.tools.kanban_de_portfolio"), GameText.Get("escritorio.tools.o_cliente_prioriza_com_voce"),
                GameText.Get("escritorio.tools.o_nivel_mais_caro_da_3"), GameText.Get("escritorio.tools.kanban_upstream"), Tiers.Giant, 17500,
                new ToolEffects { clientReviewPercent = 60, delayPercent = 90 }),

            // ---- Fluxo e métricas ----
            Purchase(StalledUpgrade, GameText.Get("escritorio.tools.alerta_de_cartao_parado"), GameText.Get("escritorio.tools.marca_no_quadro_o_cartao"),
                GameText.Get("escritorio.tools.so_avisa_puxar_o_cartao"), GameText.Get("escritorio.tools.fluxo_e_gargalo"), Tiers.Micro, 2500, null),
            Purchase(FlowDiagram, GameText.Get("escritorio.tools.diagrama_de_fluxo_cfd"), GameText.Get("escritorio.tools.o_resultado_do_projeto_mostra"),
                GameText.Get("escritorio.tools.so_aparece_no_resultado_depois"), GameText.Get("escritorio.tools.metricas_de_fluxo"), Tiers.Medium, 3750, null),
            Purchase(ForecastUpgrade, GameText.Get("escritorio.tools.previsao_de_entrega_monte_carlo"), GameText.Get("escritorio.tools.o_mural_mostra_em_quantas"),
                GameText.Get("escritorio.tools.so_informa_o_mural_nao"), GameText.Get("escritorio.tools.previsao_probabilistica"), Tiers.Medium, 7500, null),
            Purchase(AutoDev, GameText.Get("escritorio.tools.escala_automatica_de_dev"), GameText.Get("escritorio.tools.o_botao_da_coluna_deixa"),
                GameText.Get("escritorio.tools.voce_deixa_de_escolher_quem"), GameText.Get("escritorio.tools.automacao_do_processo"), Tiers.Micro, 3750, new ToolEffects { autoDev = true }),
            Purchase(AutoQa, GameText.Get("escritorio.tools.escala_automatica_de_qa"), GameText.Get("escritorio.tools.a_escala_dos_testes_tambem"),
                GameText.Get("escritorio.tools.voce_deixa_de_escolher_quem_2"), GameText.Get("escritorio.tools.automacao_do_processo"), Tiers.Small, 6250, new ToolEffects { autoDev = true, autoQa = true }),
            Purchase(AutoReview, GameText.Get("escritorio.tools.escala_automatica_de_code_review"), GameText.Get("escritorio.tools.nos_projetos_com_coluna_de"),
                GameText.Get("escritorio.tools.voce_deixa_de_escolher_quem_3"), GameText.Get("escritorio.tools.automacao_do_processo"), Tiers.Medium, 5000, new ToolEffects { autoDev = true, autoQa = true, autoReview = true }),
            Purchase(AutoVacation, GameText.Get("escritorio.tools.auto_vacation"), GameText.Get("escritorio.tools.auto_vacation.detail"),
                GameText.Get("escritorio.tools.auto_vacation.downside"), GameText.Get("escritorio.tools.ritmo_sustentavel"), Tiers.Large, 6250,
                new ToolEffects { autoDev = true, autoQa = true, autoReview = true, autoVacation = true }),

            // ---- IA: o plano se escolhe no cartão "Plano de IA"; aqui, o que reduz o risco dele ----
            Purchase(AiReview, GameText.Get("escritorio.tools.revisao_de_codigo_por_ia"), GameText.Get("escritorio.tools.uma_ia_revisa_cada_mudanca"),
                GameText.Get("escritorio.tools.sem_plano_de_ia_nao"), GameText.Get("escritorio.tools.code_review"), Tiers.Small, 5000, new ToolEffects { aiRiskPercent = 70 }),
            Purchase(AiCodebase, GameText.Get("escritorio.tools.ia_treinada_no_codigo_da"), GameText.Get("escritorio.tools.conhece_a_base_inteira_o"),
                GameText.Get("escritorio.tools.caro_so_vale_com_plano"), GameText.Get("escritorio.tools.conhecimento_do_sistema"), Tiers.Large, 12500,
                new ToolEffects { aiRiskPercent = 60 })
        };

        /// <summary>As linhas de melhoria, na ordem da tela (ADR-0067, ADR-0071). Toda linha é compra; o nível mais alto vale (beta.76).</summary>
        public static readonly ToolLine[] Lines =
        {
            Line("entrega", ToolTab.Infrastructure, GameText.Get("escritorio.tools.entrega_continua"), GameText.Get("escritorio.tools.menos_etapa_travada_no_ultimo"), Backup, Pipeline, Platform),
            Line("financas", ToolTab.Infrastructure, GameText.Get("escritorio.tools.gestao_financeira"), GameText.Get("escritorio.tools.ver_o_caixa_antes_de"), Erp),
            Line("bemestar", ToolTab.Team, GameText.Get("escritorio.tools.energy_line"), GameText.Get("escritorio.tools.energy_line.summary"), Pantry, Ergonomics, RestRoom, Hybrid),
            Line("comunicacao", ToolTab.Team, GameText.Get("escritorio.tools.comunicacao"), GameText.Get("escritorio.tools.trocar_de_cartao_custa_menos"), Chat, Wiki, DevEnv),
            Line("crescimento", ToolTab.Team, GameText.Get("escritorio.tools.crescimento_da_equipe"), GameText.Get("escritorio.tools.a_equipe_aprende_e_se"), Retro, Mentoring, Dojo),
            Line("revisao", ToolTab.Quality, GameText.Get("escritorio.tools.revisao_de_codigo"), GameText.Get("escritorio.tools.o_defeito_e_achado_antes"), PullRequest, Lint),
            Line("testes", ToolTab.Quality, GameText.Get("escritorio.tools.testes_e_producao"), GameText.Get("escritorio.tools.menos_bug_chega_ao_cliente"), TestKit, Staging, Canary, Monitoring),
            Line("cliente", ToolTab.Quality, GameText.Get("escritorio.tools.validacao_com_o_cliente"), GameText.Get("escritorio.tools.menos_ajuste_pedido_no_pronto"), DefinitionOfDone, Prototype, Portfolio),
            Line("visao", ToolTab.Flow, GameText.Get("escritorio.tools.visao_do_fluxo"), GameText.Get("escritorio.tools.ver_o_gargalo_e_prever"), StalledUpgrade, FlowDiagram, ForecastUpgrade),
            Line("escala", ToolTab.Flow, GameText.Get("escritorio.tools.automacao_da_escala"), GameText.Get("escritorio.tools.quem_pega_cada_cartao_sem"), AutoDev, AutoQa, AutoReview, AutoVacation),
            Line("ia", ToolTab.Ai, GameText.Get("escritorio.tools.seguranca_da_ia"), GameText.Get("escritorio.tools.o_codigo_feito_com_ia"), AiReview, AiCodebase)
        };

        /// <summary>O que já foi licença e saiu (ADR-0071): o chat de IA repetia o efeito do chat da equipe.</summary>
        public const string RetiredAiChat = "iachat";

        public static readonly ToolDef[] Upgrades = All;

        public static readonly AiPlanDef[] AiPlans =
        {
            new AiPlanDef { Plan = AiPlan.None, Name = GameText.Get("escritorio.tools.sem_ia"), Detail = GameText.Get("escritorio.tools.ninguem_usa_ia_sem_custo"), Tier = Tiers.Garage, DevPercent = 100, TestPercent = 100, UnreviewedBug = 1, ReviewedBug = 1 },
            new AiPlanDef
            {
                Plan = AiPlan.Assistant, Name = GameText.Get("escritorio.tools.assistente_de_codigo"), Detail = GameText.Get("escritorio.tools.sugere_codigo_enquanto_a_pessoa"), Tier = Tiers.Micro,
                Price = 3750, DevPercent = 130, TestPercent = 110, UnreviewedBug = 1.5, ReviewedBug = 1.05
            },
            new AiPlanDef
            {
                Plan = AiPlan.Agent, Name = GameText.Get("escritorio.tools.agente_de_ia"), Detail = GameText.Get("escritorio.tools.faz_tarefas_inteiras_sozinho_sem"), Tier = Tiers.Medium,
                Price = 8750, DevPercent = 170, TestPercent = 130, UnreviewedBug = 2.2, ReviewedBug = 1.2
            },
            new AiPlanDef
            {
                Plan = AiPlan.Squad, Name = GameText.Get("escritorio.tools.squad_de_agentes"), Detail = GameText.Get("escritorio.tools.varios_agentes_dividem_a_tarefa"), Tier = Tiers.Giant,
                Price = 17500, DevPercent = 200, TestPercent = 160, UnreviewedBug = 2.6, ReviewedBug = 1.2
            }
        };

        static ToolDef Purchase(string id, string name, string detail, string downside, string concept, int tier, int price, ToolEffects effects) =>
            new ToolDef { Id = id, Name = name, Detail = detail, Downside = downside, Concept = concept, Tier = tier, Price = price, Effects = effects ?? new ToolEffects() };

        /// <summary>Monta a linha e marca em cada item a linha, o nível e a aba.</summary>
        static ToolLine Line(string id, ToolTab tab, string name, string summary, params string[] levels)
        {
            var defs = Array.ConvertAll(levels, Find);
            for (int i = 0; i < defs.Length; i++)
            {
                defs[i].Line = id;
                defs[i].Level = i + 1;
                defs[i].Tab = tab;
            }
            return new ToolLine { Id = id, Tab = tab, Name = name, Summary = summary, Levels = defs };
        }

        public static ToolDef Find(string id) => Array.Find(All, t => t.Id == id);

        public static ToolDef Upgrade(string id) => Array.Find(Upgrades, u => u.Id == id);

        public static ToolLine LineOf(ToolDef t) => t == null ? null : Array.Find(Lines, l => l.Id == t.Line);

        public static ToolLine FindLine(string id) => Array.Find(Lines, l => l.Id == id);

        /// <summary>Nível anterior na linha (null no nível I).</summary>
        public static ToolDef Previous(ToolDef t)
        {
            var line = LineOf(t);
            return line == null || t.Level <= 1 ? null : line.Levels[t.Level - 2];
        }

        /// <summary>Níveis romanos da tela.</summary>
        public static string Roman(int level) => level == 1 ? "I" : level == 2 ? GameText.Get("escritorio.tools.ii") : level == 3 ? GameText.Get("escritorio.tools.iii") : level == 4 ? GameText.Get("escritorio.tools.iv") : level.ToString();

        public static AiPlanDef Ai(AiPlan plan) => Array.Find(AiPlans, p => p.Plan == plan) ?? AiPlans[0];

        /// <summary>
        /// Efeito das compras feitas, para o quadro (beta.76): de cada linha vale só o nível mais alto, porque o efeito de
        /// cada nível já é o total da linha; linhas diferentes se somam.
        /// </summary>
        public static ToolEffects EffectsOf(IEnumerable<string> upgrades) => Combine(ActiveLevels(upgrades));

        public static ToolEffects Combine(IEnumerable<ToolDef> upgrades)
        {
            var total = new ToolEffects();
            foreach (var upgrade in upgrades) total.Add(upgrade.Effects);
            return total;
        }

        public static IEnumerable<ToolDef> ActiveLevels(IEnumerable<string> upgrades)
        {
            var owned = new HashSet<string>(upgrades);
            foreach (var line in Lines)
            {
                ToolDef top = null;
                foreach (var level in line.Levels)
                    if (owned.Contains(level.Id)) top = level;
                if (top != null) yield return top;
            }
            foreach (var id in owned)
            {
                var t = Find(id);
                if (t != null && LineOf(t) == null) yield return t;
            }
        }

        public static int UpgradePrice(ToolDef u, CampaignSettings s)
        {
            if (u.Id == Backup) return 500;
            if (u.Id == Pantry || u.Id == Ergonomics || u.Id == RestRoom || u.Id == Hybrid) return Scaled(u.Price, s);
            var area = u.Id == TestKit || u.Id == Staging ? Skill.Testing : Skill.Development;
            int quarters = u.Price <= 3000 ? 1 : u.Price <= 6250 ? 2 : 4;
            int effort = Economy.WeeklySalary(Seniority.Pleno, area, s.salaryPercent) * quarters / 4;
            return (effort + 25) / 50 * 50;
        }

        public static int ServicePrice(string id, int seats) =>
            id == PullRequest || id == Pipeline ? 6 * seats
            : id == Staging || id == Platform ? 28
            : id == Prototype ? 22 : 0;

        /// <summary>Preço do plano de IA, na dificuldade (ADR-0073).</summary>
        public static int AiPrice(AiPlan plan, CampaignSettings s) => 0;



        static int Scaled(int value, CampaignSettings s) => value * s.salaryPercent / 100;
    }
}
