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
        public const string ReviewId = "review", DeployId = "deploy";

        /// <summary>Projeto mais avançado liberado depois de <paramref name="contracts"/> contratos.</summary>
        public static int UnlockedFor(int contracts) => contracts >= 4 ? App : contracts >= 2 ? Portal : Academic;

        /// <summary>A IA chega à empresa junto com o primeiro projeto com Code Review (P5 em diante).</summary>
        public static bool AiUnlocked(int contracts) => contracts >= 2;

        public static string NameOf(int template) => template == App ? "App de matrícula" : template == Portal ? "Portal do aluno" : "Sistema acadêmico";

        /// <summary>Etiqueta curta para o mural.</summary>
        public static string TagOf(int template) => template == App ? " · REVIEW + DEPLOY" : template == Portal ? " · CODE REVIEW" : "";

        /// <summary>Conceito novo que o projeto cobra, para o mural e o briefing.</summary>
        public static string ConceptOf(int template) =>
            template == App ? "Qualidade com aceleração: IA só com revisão" : template == Portal ? "Política explícita: todo código passa por Code Review" : "Fluxo, WIP e prioridade";

        public static PhaseDefinition Create(int template)
        {
            var def = TeamContent.Create();
            if (template == Academic) return def;

            def.projectName = NameOf(template);
            def.columns = template == App ? AppColumns() : PortalColumns();
            def.cards = template == App ? AppCards() : PortalCards();
            // Complexidade pelo trabalho de desenvolver e testar: revisar e publicar não deixam o cartão mais difícil.
            foreach (var c in def.cards) c.complexity = TeamContent.ComplexityOf(new CardDef { work = new[] { c.work[0], c.work[2] } });
            def.briefing = template == App
                ? "O app de matrícula passa por Code Review, Testes e Deploy. A IA acelera o desenvolvimento, mas código sem revisão volta como bug.\n" + def.briefing
                : "O portal tem uma política nova: todo código passa por Code Review antes de Testes.\n" + def.briefing;
            return def;
        }

        static ColumnDef[] PortalColumns() => new[]
        {
            new ColumnDef(Phase1Content.Backlog, "Backlog", "BACKLOG", ColumnKind.Queue),
            new ColumnDef(Phase1Content.Todo, "A Fazer", "A FAZER", ColumnKind.Queue),
            new ColumnDef(Phase1Content.Dev, "Desenvolvimento", "DESENV.", ColumnKind.Work, 3) { stageTag = "DEV" },
            Review(),
            new ColumnDef(Phase1Content.Test, "Testes", "TESTES", ColumnKind.Work, 2) { area = ColumnArea.Testing, stageTag = "TST" },
            new ColumnDef(Phase1Content.Done, "Pronto", "PRONTO", ColumnKind.Done)
        };

        static ColumnDef[] AppColumns() => new[]
        {
            new ColumnDef(Phase1Content.Backlog, "Backlog", "BACKLOG", ColumnKind.Queue),
            new ColumnDef(Phase1Content.Todo, "A Fazer", "A FAZER", ColumnKind.Queue),
            new ColumnDef(Phase1Content.Dev, "Desenvolvimento", "DESENV.", ColumnKind.Work, 3) { stageTag = "DEV" },
            Review(),
            new ColumnDef(Phase1Content.Test, "Testes", "TESTES", ColumnKind.Work, 2) { area = ColumnArea.Testing, stageTag = "TST" },
            new ColumnDef(DeployId, "Deploy", "DEPLOY", ColumnKind.Work, 1) { area = ColumnArea.Testing, stageTag = "DPL" },
            new ColumnDef(Phase1Content.Done, "Pronto", "PRONTO", ColumnKind.Done)
        };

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
