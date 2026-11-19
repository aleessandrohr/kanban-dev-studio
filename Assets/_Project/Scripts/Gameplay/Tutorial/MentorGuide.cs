using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Onde a fala do mentor aparece.</summary>
    public enum MentorPlace
    {
        Office,
        Board
    }

    /// <summary>
    /// Um passo do tour do mentor (ADR-0075). O resto da tela escurece e o <see cref="Target"/> fica aceso. Num passo de clique,
    /// o mentor espera o jogador clicar no destaque; quando o <see cref="Panel"/> abre, ele fica nítido e o mentor dá os
    /// <see cref="Details"/>. No fim, o painel fecha pelo botão <see cref="Close"/>.
    /// </summary>
    public class MentorStep
    {
        /// <summary>A fala do passo.</summary>
        public string Text;

        /// <summary>Caminho do objeto da tela que fica aceso (null: só a tela escurecida). "*" no fim casa o começo do nome.</summary>
        public string Target;

        /// <summary>O que o jogador precisa fazer, na caixa de diálogo; com ele, o passo espera o clique no destaque.</summary>
        public string Task;

        /// <summary>Painel que abre com o clique e fica nítido nos detalhes.</summary>
        public string Panel;

        /// <summary>Botão do painel que o mentor usa para fechá-lo no fim do passo.</summary>
        public string Close;

        /// <summary>Falas com o painel aberto, à medida que o mentor mostra a mecânica.</summary>
        public string[] Details = new string[0];

        public bool WaitsForClick => !string.IsNullOrEmpty(Task);
    }

    /// <summary>Uma fala do mentor na campanha (ADR-0072): aparece uma vez por empresa, quando a condição vale.</summary>
    public class MentorTopic
    {
        public string Id;
        public MentorPlace Place;
        public MentorStep[] Steps;
        public Func<Company, bool> When;

        /// <summary>Todas as falas do tópico, na ordem (passos e detalhes).</summary>
        public string[] Lines
        {
            get
            {
                var list = new List<string>();
                foreach (var s in Steps)
                {
                    list.Add(s.Text);
                    list.AddRange(s.Details);
                }
                return list.ToArray();
            }
        }
    }

    /// <summary>
    /// Téo na campanha (ADR-0072, ADR-0075; personagens.md: frases curtas, segunda pessoa, explica o porquê). Apresenta a
    /// empresa no primeiro escritório num tour guiado, o Kanban no primeiro quadro, e volta cada vez que uma melhoria ou o
    /// porte libera uma mecânica nova.
    /// </summary>
    public static class MentorGuide
    {
        public const string OfficeIntro = "escritorio", BoardIntro = "quadro";

        public static readonly MentorTopic[] Topics =
        {
            Office(OfficeIntro, c => true,
                Say("Oi! Eu sou o Téo, coach de agilidade. Vou te mostrar a empresa, do primeiro contrato ao topo do mercado. Olhe para onde eu apontar."),
                Click("O mural na parede tem as propostas dos clientes. Clique nele.", "Mural", "clique no mural", "Offers/MURAL", "Offers/MURAL/Close",
                    "São três por vez: a segura paga menos e arrisca menos; a ambiciosa paga mais e arrisca mais.",
                    "Aceitar paga um sinal de 30% na hora. Não entregar tudo no prazo custa multa.",
                    "Vamos ver o resto da empresa primeiro. Eu fecho o mural; você volta nele quando quiser."),
                Click("O caixa paga a folha todo dia de projeto. Clique na placa de Finanças.", "TileFinance", "clique em finanças", "Bank/Panel", "Bank/Panel/Close",
                    "Aqui você vê quantos dias de fôlego o caixa tem, o banco e os investidores.",
                    "Sem caixa e sem crédito, a empresa quebra. De olho no fôlego antes de aceitar um projeto longo."),
                Say("Esta é a equipe: dois devs e uma pessoa de QA, todos júniores. Stamina e moral fazem o rendimento. Clique numa pessoa quando quiser ver o perfil.", "Worker *"),
                Click("Melhorias deixam o trabalho mais rápido e mais seguro. Clique na placa de Melhorias.", "TileUpgrades", "clique em melhorias", "ToolsPanel/Panel", "ToolsPanel/Panel/Close",
                    "Cada cartão é uma linha com níveis I, II e III. Clique nos blocos para ver o que cada nível traz.",
                    "Tudo é compra única: paga uma vez e vale em todo projeto. O porte da empresa libera os níveis de cima."),
                Say("O porte sobe cumprindo as metas desta placa. Porte novo traz mesas, candidatos melhores e melhorias novas.", "TileTier"),
                Say("Durante o contrato, melhorias e equipe ficam como estão. Escolha uma proposta no mural e entre na sala do projeto, no centro. Bom trabalho!", "Door")),

            Board(BoardIntro, c => true,
                Say("Este é o quadro do contrato. Cada coluna é uma etapa: o cartão vai do Backlog até Pronto.", "Board"),
                Say("Arraste o cartão uma coluna por vez. A coluna de trabalho aceita até o número de pessoas da área: esse é o limite de WIP.", "Column dev"),
                Say("A escala é sua: no cartão em Desenvolvimento, clique no avatar fantasma e escolha quem trabalha nele. Cartão sem ninguém não anda.", "Column dev"),
                Say("O QA pode reprovar o cartão com defeito: ele volta para Desenvolvimento com retrabalho. Cada etapa concluída dá XP para quem trabalhou.", "Column test"),
                Say("ENCERRAR DIA faz a equipe trabalhar e paga a folha. A borda verde mostra a etapa pronta para puxar adiante. Entregue tudo antes do prazo!", "EndDay")),

            Board("mapa", c => c.HasActive && c.Active.template != ProjectTemplates.Academic,
                Say("Este projeto tem mapa: os cartões vêm em camadas, como um diagrama de classes. Primeiro a base, depois o que usa a base.", "Map"),
                Say("Cartão com PRECISA DE só termina o desenvolvimento depois do outro. Puxar fora de ordem trava o cartão ocupando WIP.", "Column backlog"),
                Say("Cada camada é um marco. Fechou todos os cartões da camada, o cliente paga a parcela na hora. Atrasou o marco, paga 80%.", "Metrics")),

            Office("escala-dev", c => c.HasUpgrade(Tools.AutoDev),
                Say("Agora a escala de Dev pode ser automática. No quadro, o botão MANUAL no canto da coluna vira AUTO: quem está livre entra no cartão assim que ele chega."),
                Say("Automático poupa cliques, mas você deixa de escolher. Volte para o manual quando quiser pôr o sênior no cartão difícil.")),
            Office("escala-qa", c => c.HasUpgrade(Tools.AutoQa),
                Say("A escala dos testes também pode ficar automática agora. O botão fica no canto da coluna de Testes.")),
            Office("parados", c => c.HasUpgrade(Tools.StalledUpgrade),
                Say("Com o alerta de cartão parado, o cartão pronto há 2 dias sem ninguém puxar ganha o aviso PARADO. Gargalo à vista é gargalo que se resolve.")),
            Office("cfd", c => c.HasUpgrade(Tools.FlowDiagram),
                Say("No fim de cada projeto, o resultado agora mostra o diagrama de fluxo cumulativo. A faixa que engorda é onde o trabalho acumulou.")),
            Office("previsao", c => c.HasUpgrade(Tools.ForecastUpgrade),
                Say("O mural agora mostra a previsão Monte Carlo: o jogo simula o projeto muitas vezes e diz em quantas a equipe fecha no prazo.", "Mural"),
                Say("Previsão boa vem do histórico, não do chute.", "Mural")),
            Office("pr", c => c.HasUpgrade(Tools.PullRequest),
                Say("Com a Revisão por Pull Request, outra pessoa revisa cada mudança antes do teste. Menos bug, menos reprovação no QA, e o código feito com IA passa a correr o risco baixo.")),
            Office("ia", c => c.Data.aiPlan != AiPlan.None,
                Say("Plano de IA ligado: toda a equipe usa. O dev rende mais, mas sem revisão o código erra mais.", "Worker *"),
                Say("Junte a IA com a Revisão por Pull Request, na aba Qualidade, e com a Segurança da IA. Velocidade sem qualidade vira retrabalho.", "TileUpgrades")),
            Office("erp", c => c.HasUpgrade(Tools.Erp),
                Say("Com a gestão financeira, Finanças mostra a projeção do caixa e o orçamento de cada proposta. Veja antes de aceitar um contrato grande.", "TileFinance")),
            TierTopic(Tiers.Micro), TierTopic(Tiers.Small), TierTopic(Tiers.Medium), TierTopic(Tiers.Large), TierTopic(Tiers.Giant)
        };

        /// <summary>Passo de fala, com destaque opcional.</summary>
        public static MentorStep Say(string text, string target = null) => new MentorStep { Text = text, Target = target };

        /// <summary>Passo que espera o clique no destaque e depois detalha o painel que abriu.</summary>
        public static MentorStep Click(string text, string target, string task, string panel, string close, params string[] details) =>
            new MentorStep { Text = text, Target = target, Task = task, Panel = panel, Close = close, Details = details };

        static MentorTopic Office(string id, Func<Company, bool> when, params MentorStep[] steps) =>
            new MentorTopic { Id = id, Place = MentorPlace.Office, When = when, Steps = steps };

        static MentorTopic Board(string id, Func<Company, bool> when, params MentorStep[] steps) =>
            new MentorTopic { Id = id, Place = MentorPlace.Board, When = when, Steps = steps };

        static MentorTopic TierTopic(int tier) => Office("porte-" + tier, c => c.Tier >= tier,
            Say("A empresa virou " + Tiers.Get(tier).Name.ToLowerInvariant() + "! O porte novo liberou níveis de melhoria, mais estações e candidatos mais experientes.", "TileTier"),
            Say("Em Melhorias, as abas com NOVO têm o que dá para comprar agora. Na placa Porte estão as metas do próximo.", "TileUpgrades"));

        /// <summary>A próxima fala ainda não vista neste lugar, ou null.</summary>
        public static MentorTopic Next(Company c, MentorPlace place)
        {
            if (c == null) return null;

            foreach (var t in Topics)
                if (t.Place == place && !c.HasSeenMentor(t.Id) && t.When(c)) return t;
            return null;
        }
    }
}
