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

        public static string NameOf(int template) => template == App ? "App de matrícula" : template == Portal ? "Portal do aluno" : "Sistema acadêmico";

        /// <summary>Etiqueta curta para o mural.</summary>
        public static string TagOf(int template) => template == App ? " · APP" : template == Portal ? " · PORTAL" : "";

        /// <summary>Conceito novo que o projeto cobra, para o mural e o briefing.</summary>
        public static string ConceptOf(int template) =>
            template == App ? "Qualidade com aceleração: IA só com revisão por PR" : template == Portal ? "Critério de aceite: o cliente revisa no Pronto" : "Fluxo, WIP e qualidade";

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

            if (template != Academic) def.projectName = NameOf(template);
            def.cards = template == App ? AppCards() : template == Portal ? PortalCards() : def.cards;
            def.columns = Columns(clientReview);
            foreach (var c in def.cards) c.complexity = TeamContent.ComplexityOf(c);
            AddDependencies(template, def.cards);
            def.dependencyMap = template != Academic;
            def.clientReviewChance = clientReview ? ClientReviewChance : 0;
            def.briefing = BriefingOf(template, clientReview) + "\n" + def.briefing;
            return def;
        }

        static string BriefingOf(int template, bool clientReview)
        {
            string flow = clientReview
                ? "Fluxo: Desenvolvimento, Testes com QA e Pronto, onde o cliente revisa cada entrega."
                : "Fluxo: Desenvolvimento, Testes com QA e Pronto.";
            return template == App ? flow + " A IA acelera o desenvolvimento, mas sem revisão por Pull Request o código volta como bug." : flow;
        }

        static ColumnDef[] Columns(bool clientReview) => new[]
        {
            new ColumnDef(Phase1Content.Backlog, "Backlog", "BACKLOG", ColumnKind.Queue),
            new ColumnDef(Phase1Content.Todo, "A Fazer", "A FAZER", ColumnKind.Queue),
            new ColumnDef(Phase1Content.Dev, "Desenvolvimento", "DESENV.", ColumnKind.Work, 3) { stageTag = "DEV" },
            new ColumnDef(Phase1Content.Test, "Testes", "TESTES", ColumnKind.Work, 2) { area = ColumnArea.Testing, stageTag = "QA" },
            new ColumnDef(Phase1Content.Done, "Pronto", "PRONTO", ColumnKind.Done) { clientReview = clientReview }
        };

        // work = { desenvolvimento, testes }
        static CardDef[] PortalCards() => new[]
        {
            Card("PA-01", "Painel do aluno", "Notas, faltas e avisos numa tela", 2, 1),
            Card("PA-02", "Rematrícula online", "Confirmar o próximo semestre", 3, 2),
            Card("PA-03", "Mural de avisos", "Coordenação publica, aluno lê", 1, 1),
            Card("PA-04", "Boleto e mensalidades", "Segunda via e histórico", 2, 1),
            Card("PA-05", "Agenda de provas", "Calendário por turma", 1, 1),
            Card("PA-06", "Requerimentos", "Pedidos à secretaria com protocolo", 2, 2),
            Card("PA-07", "Corrigir login no celular", "Botão some em telas pequenas", 1, 1, CardKind.Defeito),
            Card("PA-08", "Biblioteca digital", "Busca e empréstimo de e-books", 2, 1),
            Card("PA-09", "Avaliação de disciplinas", "Questionário anônimo no fim do semestre", 2, 1)
        };

        // work = { desenvolvimento, testes }: o app é maior que o portal no desenvolvimento.
        static CardDef[] AppCards() => new[]
        {
            Card("AP-01", "Login com matrícula", "Entrar pelo app com a conta da faculdade", 3, 1),
            Card("AP-02", "Grade de horários", "Aulas do dia e da semana", 2, 1),
            Card("AP-03", "Escolha de turmas", "Matrícula com checagem de vagas", 3, 2),
            Card("AP-04", "Notificações", "Aviso de nota lançada e prazo", 2, 1),
            Card("AP-05", "Carteirinha digital", "QR code para entrar no campus", 1, 1),
            Card("AP-06", "Modo sem internet", "Grade e carteirinha salvas no aparelho", 3, 2),
            Card("AP-07", "Corrigir fuso das aulas", "Horário aparece uma hora adiantado", 1, 1, CardKind.Defeito),
            Card("AP-08", "Pagamento por Pix", "Mensalidade direto no app", 2, 2),
            Card("AP-09", "Acessibilidade", "Leitor de tela e fonte maior", 2, 1)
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
