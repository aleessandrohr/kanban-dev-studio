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
                    new CardDef("BUG-01", "Boletim soma faltas em dobro", "Encontrado por um aluno", CardKind.Defeito, 1, 1),
                    new CardDef("BUG-02", "Tela de turma trava no celular", "Relatado pela secretaria", CardKind.Defeito, 2, 1),
                    new CardDef("BUG-03", "E-mail de senha cai no spam", "Relatado pelo suporte", CardKind.Defeito, 1, 1)
                },
                setbacks = new[]
                {
                    new SetbackDef { title = "BUG NOVO", kind = SetbackKind.BugInCard, amount = 1, weight = 5,
                        text = "Apareceu um bug em \"{card}\": +1 dia na etapa atual." },
                    new SetbackDef { title = "TESTE REPROVADO", kind = SetbackKind.TestRegression, amount = 1, weight = 3,
                        text = "\"{card}\" reprovou nos testes de regressão: +1 dia em Testes." },
                    new SetbackDef { title = "DESENVOLVEDOR DOENTE", kind = SetbackKind.ColumnStop, columnId = Dev, weight = 2,
                        text = "A equipe de desenvolvimento faltou: Desenvolvimento não trabalha no próximo dia." },
                    new SetbackDef { title = "AMBIENTE FORA DO AR", kind = SetbackKind.ColumnStop, columnId = Test, weight = 2,
                        text = "O ambiente de testes caiu: Testes não trabalha no próximo dia." },
                    new SetbackDef { title = "GASTO IMPREVISTO", kind = SetbackKind.BudgetHit, amount = 300, weight = 2,
                        text = "A licença de uma ferramenta venceu: R$ 300 a menos no orçamento." },
                    new SetbackDef { title = "DEFEITO NO BACKLOG", kind = SetbackKind.NewBug, weight = 2,
                        text = "Um defeito novo entrou no Backlog: \"{card}\"." }
                },
                events = new[]
                {
                    new EventDef
                    {
                        id = "pes-requisito", day = 2, title = "O cliente mudou o requisito",
                        description = "A regra de \"{card}\" mudou com o trabalho já começado.",
                        concept = Concept.Priorizacao, target = EventTarget.CardInFirstWorkColumn,
                        options = new[]
                        {
                            new EventOptionDef { label = "Renegociar o escopo", outcome = OutcomeKind.Correct, scoreDelta = 60,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 1,
                                explanation = "Acerto. Mudança entra no quadro com custo visível: +1 dia combinado com o cliente." },
                            new EventOptionDef { label = "Aceitar tudo", outcome = OutcomeKind.Wrong, scoreDelta = -50, budgetDelta = -300,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 2,
                                explanation = "Erro. Aceitar sem renegociar esconde o custo: +2 dias e R$ 300 de retrabalho." },
                            new EventOptionDef { label = "Ignorar a mudança", outcome = OutcomeKind.Wrong, scoreDelta = -80, budgetDelta = -1200,
                                explanation = "Erro. Entregar o que o cliente já não quer custa R$ 1.200 de refação." }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-homologacao", day = 3, forced = true, title = "Homologação caiu",
                        description = "O servidor de homologação parou. Sem ele nada é aprovado: decida como reagir.",
                        concept = Concept.Impedimentos,
                        options = new[]
                        {
                            new EventOptionDef { label = "Pagar o conserto", outcome = OutcomeKind.Correct, scoreDelta = 0, budgetDelta = -700,
                                explanation = "Menor dano. Custou R$ 700, mas o fluxo não parou." },
                            new EventOptionDef { label = "Esperar o suporte", outcome = OutcomeKind.Partial, scoreDelta = -40,
                                effect = EventEffect.AddWorkToColumn, effectAmount = 1, columnId = Test,
                                explanation = "Parcial. Economizou, mas cada cartão em Testes ganhou +1 dia." }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-hotfix-seguranca", day = 5, forced = true, title = "Falha de segurança em produção",
                        description = "Sessões de alunos estão vazando. Correção crítica: entra agora e tem 4 dias de prazo.",
                        concept = Concept.Priorizacao,
                        injectCard = new CardDef("HF-01", "Corrigir vazamento de sessões", "Crítico: bloqueia a entrada de outros cartões até ser puxado", CardKind.Critico, 1, 1) { dueDays = 4 },
                        options = new[]
                        {
                            new EventOptionDef { label = "Colocar no topo do A Fazer", outcome = OutcomeKind.Correct, scoreDelta = 0,
                                effect = EventEffect.InjectCard, columnId = Todo,
                                explanation = "Ordem cumprida. Nada entra em Desenvolvimento antes de HF-01. Se perder o prazo, a multa é pesada." }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-ferias", day = 6, title = "Desenvolvedor saiu de férias",
                        description = "Sobraram menos pessoas para o resto do projeto. O que muda no quadro?",
                        concept = Concept.LimiteWip,
                        options = new[]
                        {
                            new EventOptionDef { label = "Reduzir o WIP para 2", outcome = OutcomeKind.Correct, scoreDelta = 60,
                                effect = EventEffect.ReduceWip, effectAmount = 1, columnId = Dev,
                                explanation = "Acerto. O limite acompanha a capacidade real da equipe." },
                            new EventOptionDef { label = "Contratar temporário", outcome = OutcomeKind.Partial, scoreDelta = 0, budgetDelta = -1500,
                                explanation = "Parcial. Mantém o ritmo, mas custa R$ 1.500." },
                            new EventOptionDef { label = "Fingir que nada mudou", outcome = OutcomeKind.Wrong, scoreDelta = -60,
                                effect = EventEffect.AddWorkToColumn, effectAmount = 1, columnId = Dev,
                                explanation = "Erro. O quadro mente sobre a capacidade: cada cartão em Desenvolvimento ganhou +1 dia." }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-demo", day = 8, title = "Diretoria quer uma demo amanhã",
                        description = "A demo não estava no plano. Parar para prepará-la atrasa o que está em andamento.",
                        concept = Concept.Fluxo,
                        options = new[]
                        {
                            new EventOptionDef { label = "Mostrar o que está pronto", outcome = OutcomeKind.Correct, scoreDelta = 60,
                                explanation = "Acerto. Quem está no fluxo não para: a demo mostra o que já chegou em Pronto." },
                            new EventOptionDef { label = "Parar para preparar", outcome = OutcomeKind.Partial, scoreDelta = -20,
                                effect = EventEffect.AddWorkToColumn, effectAmount = 1, columnId = Dev,
                                explanation = "Parcial. A demo ficou bonita, mas cada cartão em Desenvolvimento ganhou +1 dia." },
                            new EventOptionDef { label = "Fazer tela falsa", outcome = OutcomeKind.Wrong, scoreDelta = -80, budgetDelta = -600,
                                explanation = "Erro. Vendeu o que não existe e agora há R$ 600 de trabalho para sustentar a mentira." }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-auditoria", day = 10, forced = true, title = "Auditoria da reitoria",
                        description = "A auditoria é obrigatória e não pode esperar. Escolha quem paga a conta.",
                        concept = Concept.Impedimentos,
                        options = new[]
                        {
                            new EventOptionDef { label = "Contratar consultoria", outcome = OutcomeKind.Correct, scoreDelta = 0, budgetDelta = -800,
                                explanation = "Menor dano. R$ 800 para a equipe seguir trabalhando." },
                            new EventOptionDef { label = "Equipe atende", outcome = OutcomeKind.Partial, scoreDelta = -30,
                                effect = EventEffect.AddWorkToAllColumns, effectAmount = 1,
                                explanation = "Parcial. Sem custo direto, mas todo cartão em andamento ganhou +1 dia." }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-hotfix-notas", day = 11, forced = true, title = "Notas erradas em produção",
                        description = "O fechamento do semestre publicou notas erradas. Correção crítica com 3 dias de prazo.",
                        concept = Concept.Priorizacao,
                        injectCard = new CardDef("HF-02", "Republicar notas do semestre", "Crítico: bloqueia a entrada de outros cartões até ser puxado", CardKind.Critico, 1, 1) { dueDays = 3 },
                        options = new[]
                        {
                            new EventOptionDef { label = "Colocar no topo do A Fazer", outcome = OutcomeKind.Correct, scoreDelta = 0,
                                effect = EventEffect.InjectCard, columnId = Todo,
                                explanation = "Ordem cumprida. HF-02 passa na frente de tudo que está na fila." }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-fornecedor", day = 12, title = "Fornecedor atrasou a API",
                        description = "\"{card}\" depende de uma API que não chegou. O que a equipe faz?",
                        concept = Concept.Impedimentos, target = EventTarget.CardInFirstWorkColumn,
                        options = new[]
                        {
                            new EventOptionDef { label = "Escalar o impedimento", outcome = OutcomeKind.Correct, scoreDelta = 60, budgetDelta = -300,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 1,
                                explanation = "Acerto. Impedimento visível e cobrado: +1 dia e R$ 300." },
                            new EventOptionDef { label = "Esperar calado", outcome = OutcomeKind.Wrong, scoreDelta = -60,
                                effect = EventEffect.AddWorkToTarget, effectAmount = 3,
                                explanation = "Erro. Ninguém sabia do bloqueio: +3 dias no cartão." }
                        }
                    },
                    new EventDef
                    {
                        id = "pes-escopo", day = 13, title = "Reitoria pediu mais uma tela",
                        description = "Faltando poucos dias, pediram um painel novo \"bem simples\".",
                        concept = Concept.Priorizacao,
                        injectCard = new CardDef("CR-01", "Painel da reitoria", "Pedido fora do escopo", CardKind.Urgente, 2, 1),
                        options = new[]
                        {
                            new EventOptionDef { label = "Negociar para depois", outcome = OutcomeKind.Correct, scoreDelta = 60,
                                explanation = "Acerto. O quadro mostra que não cabe; o pedido vai para a próxima entrega." },
                            new EventOptionDef { label = "Aceitar no Backlog", outcome = OutcomeKind.Wrong, scoreDelta = -40,
                                effect = EventEffect.InjectCard, columnId = Backlog,
                                explanation = "Erro. Mais um cartão para entregar no mesmo prazo." }
                        }
                    }
                }
            };
        }
    }
}
