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
            title = "Lição 1 · Fluxo",
            concept = Concept.Fluxo,
            create = () => Board("tutorial-1-fluxo", "Lição 1 · Fluxo", null,
                Card("T1", "Tela de login", 1, 1), Card("T2", "Cadastro de aluno", 1, 1)),
            steps = new[]
            {
                TutorialStep.Say("Oi! Eu sou o Téo, coach de agilidade aqui da fábrica. Vou te mostrar como o trabalho anda num quadro Kanban.",
                    "Cada coluna é uma etapa. O cartão anda da esquerda para a direita, uma coluna por vez, puxado por quem vai trabalhar nele."),
                Move("T1", Todo, "Arraste T1 do Backlog para A Fazer.", "Comece escolhendo o que vem a seguir. Arraste o cartão T1 do Backlog para A Fazer (duplo clique também puxa)."),
                Move("T1", Dev, "Puxe T1 para Desenvolvimento.", "Agora puxe T1 para Desenvolvimento: é aqui que alguém trabalha nele."),
                Days(1, "Clique em ENCERRAR DIA.", "Trabalho leva tempo. Cada dia que você encerra, a equipe trabalha nos cartões em andamento. Encerre o dia."),
                Move("T1", Test, "Puxe T1 para Testes.", "Viu a borda verde? A etapa terminou e o cartão pode ser puxado. Leve T1 para Testes."),
                Days(1, "Encerre mais um dia.", "Testar também leva um dia. Encerre mais um."),
                Deliver(1, "Puxe T1 para Pronto.", "Testado! Puxe T1 para Pronto: entregue ao cliente."),
                TutorialStep.Say("Isso é fluxo: você só puxa o próximo passo quando o anterior terminou. Ninguém empurra trabalho para ninguém.",
                    "Agora leve o T2 até Pronto sozinho. Eu fico olhando."),
                Deliver(2, "Leve T2 até Pronto.", "Sua vez: T2 do Backlog até Pronto."),
                TutorialStep.Say("Muito bem! O tempo de ciclo é quantos dias o cartão levou do começo ao fim. Fluxo bom é ciclo curto e previsível.",
                    "Próxima lição: o limite de WIP.")
            }
        };

        // ---- Lição 2: limite de WIP -------------------------------------------------------

        static TutorialLesson Wip() => new TutorialLesson
        {
            id = "tutorial-2-wip",
            title = "Lição 2 · Limite de WIP",
            concept = Concept.LimiteWip,
            create = () => Board("tutorial-2-wip", "Lição 2 · Limite de WIP", null,
                Card("W1", "Busca de livros", 2, 1), Card("W2", "Reserva de sala", 2, 1), Card("W3", "Agenda de provas", 2, 1)),
            steps = new[]
            {
                TutorialStep.Say("WIP é o trabalho em andamento. O limite de WIP diz quantos cartões cabem numa etapa ao mesmo tempo.",
                    "Neste quadro, Desenvolvimento aceita só 2. Repare no número no alto da coluna."),
                new TutorialStep
                {
                    goal = TutorialGoal.ColumnCount, column = Dev, count = 2, task = "Leve W1 e W2 até Desenvolvimento.",
                    lines = new[] { "Leve W1 e W2 até Desenvolvimento." }
                },
                new TutorialStep
                {
                    goal = TutorialGoal.MoveError, concept = Concept.LimiteWip, task = "Ponha W3 em A Fazer e tente puxar para Desenvolvimento.",
                    lines = new[] { "Agora ponha W3 em A Fazer e tente puxar para Desenvolvimento. Pode tentar: eu explico o que acontece." }
                },
                TutorialStep.Say("Barrou, né? Coluna cheia não recebe cartão. A faixa zebrada avisa que o limite chegou.",
                    "Começar mais coisa não faz nada andar mais rápido: só espalha a atenção da equipe. Pare de começar e comece a terminar."),
                Deliver(1, "Encerre os dias e entregue um cartão.", "Encerre os dias até um cartão sair de Desenvolvimento e entregue ele. Quando abrir vaga, aí sim puxe W3."),
                TutorialStep.Say("Isso! Com WIP baixo, o gargalo aparece e o ciclo fica curto. Na Partida rápida o limite vale para Desenvolvimento e Testes.",
                    "Próxima lição: a equipe de verdade.")
            }
        };

        // ---- Lição 3: equipe e realocação --------------------------------------------------

        static TutorialLesson Team() => new TutorialLesson
        {
            id = "tutorial-3-equipe",
            title = "Lição 3 · Equipe e gargalo",
            concept = Concept.Fluxo,
            create = () => Board("tutorial-3-equipe", "Lição 3 · Equipe e gargalo", TeamOf3(),
                Card("E1", "Boletim online", 1, 2), Card("E2", "Aviso de faltas", 1, 2)),
            steps = new[]
            {
                TutorialStep.Say("Agora com equipe de verdade. Você não escolhe quem pega cada cartão: ao encerrar o dia, a equipe se organiza sozinha, e o cartão mais difícil vai para quem tem mais experiência.",
                    "O limite de cada coluna é o tamanho da equipe daquela área. Ana e Caio desenvolvem: cabem 2 em Desenvolvimento. Só Duda testa: cabe 1 em Testes."),
                new TutorialStep
                {
                    goal = TutorialGoal.ColumnCount, column = Dev, count = 2, task = "Leve E1 e E2 até Desenvolvimento.",
                    lines = new[] { "Leve E1 e E2 até Desenvolvimento." }
                },
                Days(1, "Encerre o dia.", "Encerre o dia. Os avisos do canto de baixo contam quem trabalhou em quê."),
                Move("E1", Test, "Puxe E1 para Testes.", "Os dois terminaram o desenvolvimento, mas Testes só cabe um. Puxe E1 para Testes."),
                new TutorialStep
                {
                    goal = TutorialGoal.GiveRest, task = "Clique em Ana ou Caio e dê folga.",
                    lines = new[]
                    {
                        "Repare: Ana e Caio ficaram sem trabalho, e E2 espera. Testes é o gargalo, porque só Duda testa.",
                        "Clique em Ana ou Caio para ver o perfil: stamina, moral e o rendimento que sai dos dois. Quem está parado pode folgar: recupera energia e fica mais feliz, sem atrasar nada."
                    }
                },
                Days(1, "Encerre o dia.", "A folga vale um dia. Encerre o dia."),
                Deliver(2, "Leve E1 e E2 até Pronto.", "Agora leve os dois até Pronto."),
                TutorialStep.Say("É isso: você gerencia o fluxo e cuida das pessoas, não de quem faz cada tarefa. Se um cartão atrasa, quem está nele faz hora extra para terminar, e isso cansa e baixa a moral.",
                    "No jogo completo ainda tem cartões que dependem de outros, férias, faltas, salário e banco. Você está pronto para a Partida rápida e para a Campanha!")
            }
        };

        // ---- Montagem ---------------------------------------------------------------------

        static PhaseDefinition Board(string id, string name, TeamDef team, params CardDef[] cards)
        {
            var def = Phase1Content.Create();
            def.id = id;
            def.projectName = name;
            def.briefing = "Lição guiada pelo mentor.";
            def.cards = cards;
            def.events = new EventDef[0];
            def.nightmare = null;
            def.risk = null;
            def.totalDays = 15;
            def.startBudget = 20000;
            def.seed = 1;
            if (id == "tutorial-2-wip") def.columns[Dev] = new ColumnDef(Phase1Content.Dev, "Desenvolvimento", "DESENV.", ColumnKind.Work, 2);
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
                new DeveloperDef("ana", "ANA", Seniority.Pleno, Skill.Development, 0),
                new DeveloperDef("caio", "CAIO", Seniority.Senior, Skill.Development, 2),
                new DeveloperDef("duda", "DUDA", Seniority.Pleno, Skill.Testing, 3)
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
