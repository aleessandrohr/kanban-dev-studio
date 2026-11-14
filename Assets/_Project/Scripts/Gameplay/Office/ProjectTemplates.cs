namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Os projetos da campanha na curva de conceitos (game-design.md): P1–P4 no Sistema Acadêmico,
    /// P5 com política explícita (coluna Code Review) e P6 com Code Review, Deploy e IA no desenvolvimento.
    /// Mesmo conteúdo em todas as dificuldades (ADR-0022).
    /// </summary>
    public static class ProjectTemplates
    {
        public const int Academic = 0, Portal = 1, App = 2;
        public const string ReviewId = "review", DeployId = "deploy", ReadyId = "pronto";

        /// <summary>Projeto mais avançado liberado depois de <paramref name="contracts"/> contratos.</summary>
        public static int UnlockedFor(int contracts) => contracts >= 4 ? App : contracts >= 2 ? Portal : Academic;

        /// <summary>A IA chega à empresa junto com o primeiro projeto com Code Review (P5 em diante).</summary>
        public static bool AiUnlocked(int contracts) => contracts >= 2;

        public static string NameOf(int template) => template == App ? "App de matrícula" : template == Portal ? "Portal do aluno" : "Sistema acadêmico";

        /// <summary>Etiqueta curta para o mural.</summary>
        public static string TagOf(int template) => template == App ? " · APP" : template == Portal ? " · PORTAL" : "";

        /// <summary>Conceito novo que o projeto cobra, para o mural e o briefing.</summary>
        public static string ConceptOf(int template) =>
            template == App ? "Qualidade com aceleração: IA só com revisão" : template == Portal ? "Critério de aceite: o cliente revisa no Pronto" : "Fluxo, WIP e revisão de código";

        /// <summary>Contratos feitos a partir dos quais o cliente revisa no Pronto (ADR-0049): do 2º projeto em diante.</summary>
        public const int ClientReviewFrom = 1;

        /// <summary>Contratos feitos a partir dos quais o fluxo ganha Deploy depois do Pronto: do 3º projeto em diante.</summary>
        public const int DeployFrom = 2;

        /// <summary>Chance de o cliente pedir ajuste em cada cartão revisado (multiplicada pelo risco de bug de quem fez).</summary>
        public const double ClientReviewChance = 0.25;

        /// <summary>Quadro do projeto no 1º contrato (testes e chamadas antigas).</summary>
        public static PhaseDefinition Create(int template) => Create(template, 0);

        /// <summary>
        /// Quadro do projeto pela curva da campanha (ADR-0049): sempre Desenvolvimento → Code Review → Testes (QA);
        /// do 2º contrato em diante o cliente revisa no Pronto; do 3º em diante o cartão aceito ainda passa por
        /// Deploy antes de ir para Em produção.
        /// </summary>
        public static PhaseDefinition Create(int template, int contracts)
        {
            var def = TeamContent.Create();
            bool deploy = contracts >= DeployFrom;
            bool clientReview = contracts >= ClientReviewFrom;

            if (template != Academic) def.projectName = NameOf(template);
            var baseCards = template == App ? AppCards() : template == Portal ? PortalCards() : def.cards;
            def.cards = WithStages(baseCards, template == Academic, deploy);
            def.columns = Columns(deploy, clientReview);
            // Complexidade pelo trabalho de desenvolver e testar: revisar e publicar não deixam o cartão mais difícil.
            foreach (var c in def.cards) c.complexity = TeamContent.ComplexityOf(new CardDef { work = new[] { c.work[0], c.work[2] } });
            def.clientReviewChance = clientReview ? ClientReviewChance : 0;
            def.briefing = BriefingOf(template, deploy, clientReview) + "\n" + def.briefing;
            return def;
        }

        static string BriefingOf(int template, bool deploy, bool clientReview)
        {
            string flow = deploy
                ? "Fluxo: Desenvolvimento, Code Review, Testes com QA, Pronto (o cliente revisa) e Deploy."
                : clientReview
                    ? "Fluxo: Desenvolvimento, Code Review, Testes com QA e Pronto, onde o cliente revisa cada entrega."
                    : "Fluxo: Desenvolvimento, Code Review e Testes com QA. Todo código passa por outra pessoa antes do teste.";
            return template == App ? flow + " A IA acelera o desenvolvimento, mas código sem revisão volta como bug." : flow;
        }

        static ColumnDef[] Columns(bool deploy, bool clientReview)
        {
            var list = new System.Collections.Generic.List<ColumnDef>
            {
                new ColumnDef(Phase1Content.Backlog, "Backlog", "BACKLOG", ColumnKind.Queue),
                new ColumnDef(Phase1Content.Todo, "A Fazer", "A FAZER", ColumnKind.Queue),
                new ColumnDef(Phase1Content.Dev, "Desenvolvimento", "DESENV.", ColumnKind.Work, 3) { stageTag = "DEV" },
                Review(),
                new ColumnDef(Phase1Content.Test, "Testes", "TESTES", ColumnKind.Work, 2) { area = ColumnArea.Testing, stageTag = "QA" }
            };
            if (deploy)
            {
                list.Add(new ColumnDef(ReadyId, "Pronto", "PRONTO", ColumnKind.Queue) { clientReview = clientReview });
                list.Add(new ColumnDef(DeployId, "Deploy", "DEPLOY", ColumnKind.Work, 1) { area = ColumnArea.Development, stageTag = "DPL" });
                list.Add(new ColumnDef(Phase1Content.Done, "Em produção", "PRODUÇÃO", ColumnKind.Done));
            }
            else list.Add(new ColumnDef(Phase1Content.Done, "Pronto", "PRONTO", ColumnKind.Done) { clientReview = clientReview });
            return list.ToArray();
        }

        /// <summary>Trabalho de cada cartão por etapa: { desenvolvimento, code review, testes, deploy }.</summary>
        static CardDef[] WithStages(CardDef[] cards, bool addReview, bool deploy)
        {
            foreach (var c in cards)
            {
                var w = new System.Collections.Generic.List<int>(c.work);
                if (addReview && w.Count == 2) w.Insert(1, 1);
                if (deploy && w.Count == 3) w.Add(1);
                if (!deploy && w.Count > 3) w.RemoveRange(3, w.Count - 3);
                c.work = w.ToArray();
            }
            return cards;
        }

        /// <summary>Code Review é trabalho de quem desenvolve: outra pessoa lê o código antes do teste.</summary>
        static ColumnDef Review() =>
            new ColumnDef(ReviewId, "Code Review", "REVIEW", ColumnKind.Work, 2) { area = ColumnArea.Development, review = true, stageTag = "REV" };
        // work = { desenvolvimento, code review, testes }
        static CardDef[] PortalCards() => new[]
        {
            Card("PA-01", "Painel do aluno", "Notas, faltas e avisos numa tela", 2, 1, 1),
            Card("PA-02", "Rematrícula online", "Confirmar o próximo semestre", 3, 1, 2),
            Card("PA-03", "Mural de avisos", "Coordenação publica, aluno lê", 1, 1, 1),
            Card("PA-04", "Boleto e mensalidades", "Segunda via e histórico", 2, 1, 1),
            Card("PA-05", "Agenda de provas", "Calendário por turma", 1, 1, 1),
            Card("PA-06", "Requerimentos", "Pedidos à secretaria com protocolo", 2, 1, 2),
            Card("PA-07", "Corrigir login no celular", "Botão some em telas pequenas", 1, 1, 1, CardKind.Defeito),
            Card("PA-08", "Biblioteca digital", "Busca e empréstimo de e-books", 2, 1, 1),
            Card("PA-09", "Avaliação de disciplinas", "Questionário anônimo no fim do semestre", 2, 1, 1)
        };

        // work = { desenvolvimento, code review, testes, deploy }
        static CardDef[] AppCards() => new[]
        {
            Card("AP-01", "Login com matrícula", "Entrar pelo app com a conta da faculdade", 2, 1, 1, 1),
            Card("AP-02", "Grade de horários", "Aulas do dia e da semana", 2, 1, 1, 1),
            Card("AP-03", "Escolha de turmas", "Matrícula com checagem de vagas", 3, 1, 2, 1),
            Card("AP-04", "Notificações", "Aviso de nota lançada e prazo", 1, 1, 1, 1),
            Card("AP-05", "Carteirinha digital", "QR code para entrar no campus", 1, 1, 1, 1),
            Card("AP-06", "Modo sem internet", "Grade e carteirinha salvas no aparelho", 2, 1, 2, 1),
            Card("AP-07", "Corrigir fuso das aulas", "Horário aparece uma hora adiantado", 1, 1, 1, 1, CardKind.Defeito),
            Card("AP-08", "Pagamento por Pix", "Mensalidade direto no app", 2, 1, 1, 1),
            Card("AP-09", "Acessibilidade", "Leitor de tela e fonte maior", 2, 1, 1, 1)
        };

        static CardDef Card(string id, string title, string detail, int dev, int review, int test, CardKind kind = CardKind.Funcionalidade) =>
            new CardDef(id, title, detail, kind, dev, review, test);

        static CardDef Card(string id, string title, string detail, int dev, int review, int test, int deploy, CardKind kind = CardKind.Funcionalidade) =>
            new CardDef(id, title, detail, kind, dev, review, test, deploy);
    }
}
