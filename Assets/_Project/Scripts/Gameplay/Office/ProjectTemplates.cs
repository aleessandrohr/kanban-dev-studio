namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Os projetos da campanha na curva de conceitos (game-design.md). Fluxo enxuto (ADR-0056): Desenvolvimento →
    /// Testes → Pronto, sem colunas de Code Review e Deploy; revisão de código e entrega contínua viram ferramentas
    /// da empresa. Mesmo conteúdo em todas as dificuldades (ADR-0022).
    /// </summary>
    public static class ProjectTemplates
    {
        public const int Academic = 0, Portal = 1, App = 2;

        /// <summary>Projeto mais avançado liberado depois de <paramref name="contracts"/> contratos (curva antiga, sem porte).</summary>
        public static int UnlockedFor(int contracts) => contracts >= 4 ? App : contracts >= 2 ? Portal : Academic;

        public static string NameOf(int template) => ProjectCatalog.Has(template) ? ProjectCatalog.NameOf(template) : template == App ? GameText.Get("cartoes.project_templates.app_de_matricula") : template == Portal ? GameText.Get("cartoes.project_templates.portal_do_aluno") : GameText.Get("cartoes.project_templates.sistema_academico");

        /// <summary>Etiqueta curta para o mural.</summary>

        /// <summary>Conceito novo que o projeto cobra, para o mural e o briefing.</summary>
        public static string ConceptOf(int template) =>
            template == App ? GameText.Get("cartoes.project_templates.qualidade_com_aceleracao_ia_so") : template == Portal ? GameText.Get("cartoes.project_templates.criterio_de_aceite_o_cliente") : GameText.Get("cartoes.project_templates.fluxo_wip_e_qualidade");

        /// <summary>Contratos feitos a partir dos quais o cliente revisa no Pronto (ADR-0049): do 2º projeto em diante.</summary>
        public const int ClientReviewFrom = 1;

        /// <summary>Chance de o cliente pedir ajuste em cada cartão revisado (multiplicada pelo risco de bug de quem fez).</summary>
        public const double ClientReviewChance = 0.25;

        /// <summary>Quadro do projeto no 1º contrato (testes e chamadas antigas).</summary>
        public static PhaseDefinition Create(int template) => Create(template, 0);

        /// <summary>
        /// Quadro do projeto pela curva da campanha: Desenvolvimento → Testes (QA) → Pronto; do 2º contrato em
        /// diante o cliente revisa cada entrega no Pronto.
        /// </summary>
        public static PhaseDefinition Create(int template, int contracts)
        {
            var def = TeamContent.Create();
            bool clientReview = contracts >= ClientReviewFrom;

            if (template != Academic) def.title = def.projectName = NameOf(template);
            bool catalog = ProjectCatalog.Has(template);
            def.cards = catalog ? ProjectCatalog.Cards(template) : template == App ? AppCards() : template == Portal ? PortalCards() : def.cards;
            def.columns = Columns(clientReview);
            // Beta.72: os projetos do catálogo trazem complexidade (1 a 5), camada e dependência prontas.
            if (!catalog)
            {
                foreach (var c in def.cards) c.complexity = TeamContent.ComplexityOf(c);
                AddDependencies(template, def.cards);
            }
            def.dependencyMap = template != Academic;
            def.clientReviewChance = clientReview ? ClientReviewChance : 0;
            string flowBriefing = BriefingOf(template, clientReview);
            def.briefing = template == Academic ? flowBriefing + "\n" + def.briefing : flowBriefing;
            return def;
        }

        public static CardDef[] WeeklyScope(ProjectOffer offer, CardDef[] catalog)
        {
            var cards = new System.Collections.Generic.List<CardDef>(catalog);
            bool app = offer.template == App;
            bool detailed = offer.tier >= Tiers.Medium && offer.fit != OfferFit.Segura;
            if (detailed && app)
            {
                cards[2].title = GameText.Get("cartoes.week.turmas_listar");
                cards[2].detail = GameText.Get("cartoes.week.turmas_listar_detail");
                cards.Insert(3, Card("AP-10", GameText.Get("cartoes.week.turmas_conflitos"), GameText.Get("cartoes.week.turmas_conflitos_detail"), 4, 2));
                cards.Insert(4, Card("AP-11", GameText.Get("cartoes.week.turmas_confirmar"), GameText.Get("cartoes.week.turmas_confirmar_detail"), 5, 2));
                cards[3].dependsOn = "AP-03";
                cards[4].dependsOn = "AP-10";
            }
            else if (detailed && offer.template == Portal)
            {
                cards[1].title = GameText.Get("cartoes.week.portal_solicitar");
                cards[1].detail = GameText.Get("cartoes.week.portal_solicitar_detail");
                cards.Insert(3, Card("PA-10", GameText.Get("cartoes.week.portal_validar"), GameText.Get("cartoes.week.portal_validar_detail"), 4, 2));
                cards.Insert(4, Card("PA-11", GameText.Get("cartoes.week.portal_confirmar"), GameText.Get("cartoes.week.portal_confirmar_detail"), 5, 2));
                cards[3].dependsOn = "PA-02";
                cards[4].dependsOn = "PA-10";
            }
            bool fromCatalog = ProjectCatalog.Has(offer.template);
            if (fromCatalog && offer.cards > cards.Count) ProjectCatalog.AddReleases(cards, offer.cards);
            var scope = cards.GetRange(0, System.Math.Min(offer.cards, cards.Count)).ToArray();
            foreach (var card in scope)
            {
                // A primeira entrega dos projetos do catálogo é a camada de base.
                card.milestone = fromCatalog && card.milestone == 1 ? 1 : 0;
                int depth = offer.tier / 2 + (int)offer.fit + System.Math.Max(0, offer.tier - Tiers.Small) * (1 + (int)offer.fit / 2);
                card.work[0] += depth;
                if (offer.tier <= Tiers.Small) card.work[1] = System.Math.Max(1, card.work[1] - 1);
                else card.work[1] += (depth + 1) / 2;
                if (!fromCatalog) card.complexity = TeamContent.ComplexityOf(card);
            }
            if (app) Layer(scope, 1, "AP-01", "AP-02", "AP-03");
            else if (offer.template == Portal) Layer(scope, 1, "PA-01", "PA-03", "PA-05");
            if (scope.Length >= 8) BalanceFirstPhase(scope);
            return scope;
        }

        internal static void BalanceWeeklyWork(CardDef[] cards, int tier)
        {
            foreach (var card in cards)
            {
                if (card.kind != CardKind.Funcionalidade) continue;
                for (int stage = 0; stage < card.work.Length; stage++)
                {
                    int original = card.work[stage];
                    if (original <= 0) continue;
                    if (tier == Tiers.Garage)
                        card.work[stage] = System.Math.Max(3, System.Math.Min(4, original));
                    else
                    {
                        int complexity = card.Complexity - 1;
                        int target = 3 + (complexity + 1) / 2 + tier / 2 + (stage == 0 ? tier : (tier + 1) / 2);
                        card.work[stage] = System.Math.Max(3, (original + target + 1) / 2);
                    }
                }
            }
        }

        static void BalanceFirstPhase(CardDef[] scope)
        {
            int target = (scope.Length + 1) / 2;
            int firstPhase = System.Array.FindAll(scope, card => card.milestone == 1).Length;
            while (firstPhase < target)
            {
                // Prefira o que a equipe pode começar em paralelo. Se não houver, puxe
                // apenas o que já tem seu pré-requisito na mesma entrega.
                var next = System.Array.Find(scope, c => c.milestone == 0 && string.IsNullOrEmpty(c.dependsOn))
                    ?? System.Array.Find(scope, c => c.milestone == 0 &&
                        System.Array.Exists(scope, prerequisite => prerequisite.id == c.dependsOn && prerequisite.milestone == 1));
                if (next == null) break;
                next.milestone = 1;
                firstPhase++;
            }
        }

        static string BriefingOf(int template, bool clientReview)
        {
            string flow = clientReview
                ? GameText.Get("cartoes.project_templates.fluxo_desenvolvimento_testes_com_qa")
                : GameText.Get("cartoes.project_templates.fluxo_desenvolvimento_testes_com_qa_2");
            return template == App ? flow + (" " + GameText.Get("cartoes.project_templates.a_ia_acelera_o_desenvolvimento")) : flow;
        }

        static ColumnDef[] Columns(bool clientReview) => new[]
        {
            new ColumnDef(Phase1Content.Backlog, "Backlog", GameText.Get("cartoes.project_templates.backlog"), ColumnKind.Queue),
            new ColumnDef(Phase1Content.Todo, GameText.Get("cartoes.project_templates.a_fazer"), GameText.Get("cartoes.project_templates.a_fazer_2"), ColumnKind.Queue),
            new ColumnDef(Phase1Content.Dev, "Desenvolvimento", GameText.Get("cartoes.project_templates.desenv"), ColumnKind.Work, 3) { stageTag = GameText.Get("cartoes.project_templates.dev") },
            new ColumnDef(Phase1Content.Test, "Testes", GameText.Get("cartoes.project_templates.testes"), ColumnKind.Work, 2) { area = ColumnArea.Testing, stageTag = GameText.Get("cartoes.project_templates.qa") },
            new ColumnDef(Phase1Content.Done, "Pronto", GameText.Get("cartoes.project_templates.pronto"), ColumnKind.Done) { clientReview = clientReview }
        };

        // work = { desenvolvimento, testes }
        static CardDef[] PortalCards() => new[]
        {
            Card("PA-01", GameText.Get("cartoes.project_templates.painel_do_aluno"), GameText.Get("cartoes.project_templates.notas_faltas_e_avisos_numa"), 2, 1),
            Card("PA-02", GameText.Get("cartoes.project_templates.rematricula_online"), GameText.Get("cartoes.project_templates.confirmar_o_proximo_semestre"), 3, 2),
            Card("PA-03", GameText.Get("cartoes.project_templates.mural_de_avisos"), GameText.Get("cartoes.project_templates.coordenacao_publica_aluno_le"), 1, 1),
            Card("PA-04", GameText.Get("cartoes.project_templates.boleto_e_mensalidades"), GameText.Get("cartoes.project_templates.segunda_via_e_historico"), 2, 1),
            Card("PA-05", GameText.Get("cartoes.project_templates.agenda_de_provas"), GameText.Get("cartoes.project_templates.calendario_por_turma"), 1, 1),
            Card("PA-06", "Requerimentos", GameText.Get("cartoes.project_templates.pedidos_a_secretaria_com_protocolo"), 2, 2),
            Card("PA-07", GameText.Get("cartoes.project_templates.corrigir_login_no_celular"), GameText.Get("cartoes.project_templates.botao_some_em_telas_pequenas"), 1, 1, CardKind.Defeito),
            Card("PA-08", GameText.Get("cartoes.project_templates.biblioteca_digital"), GameText.Get("cartoes.project_templates.busca_e_emprestimo_de_e"), 2, 1),
            Card("PA-09", GameText.Get("cartoes.project_templates.avaliacao_de_disciplinas"), GameText.Get("cartoes.project_templates.questionario_anonimo_no_fim_do"), 2, 1)
        };

        // work = { desenvolvimento, testes }: o app é maior que o portal no desenvolvimento.
        static CardDef[] AppCards() => new[]
        {
            Card("AP-01", GameText.Get("cartoes.project_templates.login_com_matricula"), GameText.Get("cartoes.project_templates.entrar_pelo_app_com_a"), 3, 1),
            Card("AP-02", GameText.Get("cartoes.project_templates.grade_de_horarios"), GameText.Get("cartoes.project_templates.aulas_do_dia_e_da"), 2, 1),
            Card("AP-03", GameText.Get("cartoes.project_templates.escolha_de_turmas"), GameText.Get("cartoes.project_templates.matricula_com_checagem_de_vagas"), 3, 2),
            Card("AP-04", GameText.Get("cartoes.project_templates.notificacoes"), GameText.Get("cartoes.project_templates.aviso_de_nota_lancada_e"), 2, 1),
            Card("AP-05", GameText.Get("cartoes.project_templates.carteirinha_digital"), GameText.Get("cartoes.project_templates.qr_code_para_entrar_no"), 1, 1),
            Card("AP-06", GameText.Get("cartoes.project_templates.modo_sem_internet"), GameText.Get("cartoes.project_templates.grade_e_carteirinha_salvas_no"), 3, 2),
            Card("AP-07", GameText.Get("cartoes.project_templates.corrigir_fuso_das_aulas"), GameText.Get("cartoes.project_templates.horario_aparece_uma_hora_adiantado"), 1, 1, CardKind.Defeito),
            Card("AP-08", GameText.Get("cartoes.project_templates.pagamento_por_pix"), GameText.Get("cartoes.project_templates.mensalidade_direto_no_app"), 2, 2),
            Card("AP-09", "Acessibilidade", GameText.Get("cartoes.project_templates.leitor_de_tela_e_fonte"), 2, 1)
        };

        /// <summary>
        /// Dependências e camadas. No sistema acadêmico elas ficam escondidas (ADR-0062): quem puxa fora de ordem descobre
        /// quando o desenvolvimento trava. Do portal em diante, o mapa do projeto (ADR-0076) mostra tudo desde o começo, em
        /// três camadas como um diagrama de classes: base (1), funcionalidades (2) e integrações (3). No máximo uma
        /// dependência por cartão, sempre numa camada de baixo.
        /// </summary>
        static void AddDependencies(int template, CardDef[] cards)
        {
            if (template == Portal)
            {
                Layer(cards, 1, "PA-01", "PA-03", "PA-07");
                Layer(cards, 2, "PA-02", "PA-04", "PA-05", "PA-08");
                Layer(cards, 3, "PA-06", "PA-09");
                TeamContent.Depend(cards, "PA-02", "PA-01");
                TeamContent.Depend(cards, "PA-04", "PA-01");
                TeamContent.Depend(cards, "PA-05", "PA-03");
                TeamContent.Depend(cards, "PA-08", "PA-01");
                TeamContent.Depend(cards, "PA-06", "PA-02");
                TeamContent.Depend(cards, "PA-09", "PA-05");
            }
            else if (template == App)
            {
                Layer(cards, 1, "AP-01", "AP-02", "AP-05", "AP-07");
                Layer(cards, 2, "AP-03", "AP-06", "AP-08", "AP-09");
                Layer(cards, 3, "AP-04");
                TeamContent.Depend(cards, "AP-03", "AP-02");
                TeamContent.Depend(cards, "AP-08", "AP-01");
                TeamContent.Depend(cards, "AP-06", "AP-05");
                TeamContent.Depend(cards, "AP-09", "AP-02");
                TeamContent.Depend(cards, "AP-04", "AP-03");
            }
        }

        static void Layer(CardDef[] cards, int milestone, params string[] ids)
        {
            foreach (var c in cards)
                if (System.Array.IndexOf(ids, c.id) >= 0) c.milestone = milestone;
        }

        static CardDef Card(string id, string title, string detail, int dev, int test, CardKind kind = CardKind.Funcionalidade) =>
            new CardDef(id, title, detail, kind, dev, test);
    }
}
