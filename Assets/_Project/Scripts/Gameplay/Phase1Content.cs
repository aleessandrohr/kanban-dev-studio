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
                title = "Fase 1 — Sistema Acadêmico",
                projectName = "Sistema Acadêmico",
                briefing =
                    "A equipe vai entregar o Sistema Acadêmico da faculdade dentro do prazo.\n" +
                    "Arraste cada cartão uma coluna por vez, da esquerda para a direita.\n" +
                    "Desenvolvimento e Testes têm limite de WIP. Ao encerrar o dia, a equipe trabalha nos cartões dessas colunas.\n" +
                    "Errar faz parte: cada erro mostra a regra que foi quebrada. Se travar, use a dica.",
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
                    new ColumnDef(Backlog, "Backlog", "BACKLOG", ColumnKind.Queue),
                    new ColumnDef(Todo, "A Fazer", "A FAZER", ColumnKind.Queue),
                    new ColumnDef(Dev, "Desenvolvimento", "DESENV.", ColumnKind.Work, 3),
                    new ColumnDef(Test, "Testes", "TESTES", ColumnKind.Work, 2),
                    new ColumnDef(Done, "Pronto", "PRONTO", ColumnKind.Done)
                },
                // work = { dias de desenvolvimento, dias de testes }
                cards = new[]
                {
                    new CardDef("KF-01", "Login de alunos e professores", "Autenticação com matrícula e senha", CardKind.Funcionalidade, 2, 1),
                    new CardDef("KF-02", "Matrícula em disciplinas", "Escolha de turmas com checagem de vagas", CardKind.Funcionalidade, 3, 2),
                    new CardDef("KF-03", "Cadastro de cursos", "CRUD de cursos e grade curricular", CardKind.Funcionalidade, 1, 1),
                    new CardDef("KF-04", "Relatório de notas por turma", "Exportar notas e médias da turma", CardKind.Funcionalidade, 2, 2),
                    new CardDef("KF-05", "Estoque da biblioteca", "Entrada, saída e empréstimo de livros", CardKind.Funcionalidade, 3, 1),
                    new CardDef("KF-06", "Recuperação de senha", "Link de redefinição por e-mail", CardKind.Funcionalidade, 1, 1),
                    new CardDef("KF-07", "Corrigir arredondamento de nota", "Média 6,95 aparece como reprovado", CardKind.Defeito, 1, 1),
                    new CardDef("KF-08", "Histórico escolar em PDF", "Gerar documento assinado", CardKind.Funcionalidade, 2, 1),
                    new CardDef("KF-09", "Lançamento de frequência", "Chamada por aula, com faltas no boletim", CardKind.Funcionalidade, 2, 2)
                },
                events = new[]
                {
                    new EventDef
                    {
                        id = "ev-defeito-critico",
                        day = 4,
                        title = "Defeito crítico nos testes",
                        description = "Os testes de \"{card}\" encontraram um defeito que apaga dados do aluno. O que a equipe faz?",
                        concept = Concept.Impedimentos,
                        target = EventTarget.CardInLastWorkColumn,
                        options = new[]
                        {
                            new EventOptionDef
                            {
                                label = "Investigar", outcome = OutcomeKind.Correct, scoreDelta = 80, budgetDelta = -300,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 1,
                                explanation = "Acerto. O impedimento fica visível no quadro e a equipe corrige a causa: +1 dia de trabalho agora evita retrabalho em produção."
                            },
                            new EventOptionDef
                            {
                                label = "Realocar profissional", outcome = OutcomeKind.Partial, scoreDelta = 20, budgetDelta = -1500,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 1,
                                explanation = "Parcial. Trazer alguém de outro projeto resolve, mas custa caro (R$ 1.500) e não ataca a causa do defeito."
                            },
                            new EventOptionDef
                            {
                                label = "Ignorar", outcome = OutcomeKind.Wrong, scoreDelta = -60, budgetDelta = -2500,
                                effect = EventEffect.None,
                                explanation = "Erro. Esconder um impedimento não o elimina: o defeito chega ao cliente e o retrabalho custa R$ 2.500."
                            }
                        }
                    },
                    new EventDef
                    {
                        id = "ev-gerente-wip",
                        day = 7,
                        title = "Pressão para começar mais tarefas",
                        description = "O gerente quer duas tarefas novas em Desenvolvimento hoje, \"para ganhar tempo\".",
                        concept = Concept.LimiteWip,
                        target = EventTarget.None,
                        options = new[]
                        {
                            new EventOptionDef
                            {
                                label = "Mostrar o quadro e negociar", outcome = OutcomeKind.Correct, scoreDelta = 80, budgetDelta = 0,
                                effect = EventEffect.None,
                                explanation = "Acerto. O quadro mostra que Desenvolvimento está no limite. Terminar o que já começou entrega antes do que abrir tarefas novas."
                            },
                            new EventOptionDef
                            {
                                label = "Aceitar e fazer tudo junto", outcome = OutcomeKind.Wrong, scoreDelta = -50, budgetDelta = -500,
                                effect = EventEffect.AddWorkToColumn, effectAmount = 1, columnId = Dev,
                                explanation = "Erro. Trabalhar em tudo ao mesmo tempo gera troca de contexto: cada cartão em Desenvolvimento ganhou +1 dia."
                            },
                            new EventOptionDef
                            {
                                label = "Começar fora do quadro", outcome = OutcomeKind.Wrong, scoreDelta = -60, budgetDelta = -800,
                                effect = EventEffect.None,
                                explanation = "Erro. Trabalho invisível não aparece no WIP, mas consome a equipe. O quadro deixa de mostrar a realidade (R$ 800 perdidos)."
                            }
                        }
                    },
                    new EventDef
                    {
                        id = "ev-pedido-urgente",
                        day = 9,
                        title = "Pedido urgente da reitoria",
                        description = "A reitoria precisa do relatório de alunos ativos até o fim do mês. Onde o pedido entra?",
                        concept = Concept.Priorizacao,
                        target = EventTarget.None,
                        injectCard = new CardDef("KF-10", "Relatório de alunos ativos", "Pedido urgente da reitoria", CardKind.Urgente, 1, 1),
                        options = new[]
                        {
                            new EventOptionDef
                            {
                                label = "Topo do A Fazer", outcome = OutcomeKind.Correct, scoreDelta = 80, budgetDelta = 0,
                                effect = EventEffect.InjectCard, columnId = Todo,
                                explanation = "Acerto. O urgente fica no topo da fila e é puxado assim que abrir vaga, sem furar o limite de WIP."
                            },
                            new EventOptionDef
                            {
                                label = "Fim do Backlog", outcome = OutcomeKind.Partial, scoreDelta = 10, budgetDelta = 0,
                                effect = EventEffect.InjectCard, columnId = Backlog,
                                explanation = "Parcial. O pedido ficou visível, mas sem prioridade: ele espera atrás de tudo e pode não sair a tempo."
                            },
                            new EventOptionDef
                            {
                                label = "Parar uma tarefa em andamento", outcome = OutcomeKind.Wrong, scoreDelta = -50, budgetDelta = -500,
                                effect = EventEffect.InjectCard, columnId = Todo,
                                explanation = "Erro. Interromper trabalho em andamento desperdiça o que já foi feito. Priorizar é ordenar a fila, não furar o fluxo."
                            }
                        }
                    }
                },
                scoring = new ScoringDef()
            };
        }
    }
}
