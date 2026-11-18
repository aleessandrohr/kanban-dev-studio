using System;

namespace KanbanFactory.Gameplay
{
    /// <summary>Onde a fala do mentor aparece.</summary>
    public enum MentorPlace
    {
        Office,
        Board
    }

    /// <summary>Uma fala do mentor na campanha (ADR-0072): aparece uma vez por empresa, quando a condição vale.</summary>
    public class MentorTopic
    {
        public string Id;
        public MentorPlace Place;
        public string[] Lines;
        public Func<Company, bool> When;
    }

    /// <summary>
    /// Téo na campanha (ADR-0072; personagens.md: frases curtas, segunda pessoa, explica o porquê). Apresenta a empresa no
    /// primeiro escritório, o Kanban no primeiro quadro, e volta cada vez que uma melhoria ou o porte libera uma mecânica nova.
    /// </summary>
    public static class MentorGuide
    {
        public const string OfficeIntro = "escritorio", BoardIntro = "quadro";

        public static readonly MentorTopic[] Topics =
        {
            Office(OfficeIntro, c => true,
                "Oi! Eu sou o Téo, coach de agilidade. Vou te ajudar a tocar esta empresa de software, do primeiro contrato ao topo do mercado.",
                "O mural na parede tem as propostas. Aceitar paga um sinal de 30%; não entregar tudo no prazo custa multa. A segura paga menos e arrisca menos; a ambiciosa paga mais e arrisca mais.",
                "O caixa paga a folha todo dia de projeto. Em Finanças você vê quantos dias de fôlego tem, o banco e os investidores. Sem caixa e sem crédito, a empresa quebra.",
                "A equipe começa com três júniores: dois devs e uma pessoa de QA. Clique numa pessoa para ver o perfil, e numa mesa vazia para contratar. Stamina e moral fazem o rendimento de cada um.",
                "Melhorias deixam o trabalho mais rápido e mais seguro. Cada uma tem níveis, e o porte da empresa libera os próximos. O porte sobe cumprindo as metas da placa Porte.",
                "Com o contrato escolhido, entre na sala do projeto, no centro: lá fica o quadro Kanban. Durante o contrato, melhorias e equipe ficam como estão. Comece pelo mural!"),

            Board(BoardIntro, c => true,
                "Este é o quadro do contrato. Cada coluna é uma etapa: o cartão vai do Backlog até Pronto.",
                "Arraste o cartão uma coluna por vez, da esquerda para a direita. Cada coluna de trabalho aceita até o número de pessoas da área: esse é o limite de WIP.",
                "A escala é sua: clique no avatar fantasma do cartão e escolha quem trabalha nele, ou clique na pessoa e escolha o cartão. Cartão sem ninguém não anda.",
                "ENCERRAR DIA faz a equipe trabalhar e paga a folha. A borda verde mostra a etapa pronta para puxar adiante.",
                "O QA pode reprovar o cartão com defeito: ele volta para Desenvolvimento com retrabalho. Cada etapa concluída dá XP para quem trabalhou nela.",
                "Entregue tudo antes do prazo. Quando acabar, o resultado mostra como foi. Bom trabalho!"),

            Office("escala-dev", c => c.HasUpgrade(Tools.AutoDev),
                "Agora a escala de Dev pode ser automática. No quadro, o botão MANUAL no canto da coluna vira AUTO: quem está livre entra no cartão assim que ele chega.",
                "Automático poupa cliques, mas você deixa de escolher. Volte para o manual quando quiser pôr o sênior no cartão difícil."),
            Office("escala-qa", c => c.HasUpgrade(Tools.AutoQa),
                "A escala dos testes também pode ficar automática agora. O botão fica no canto da coluna de Testes."),
            Office("parados", c => c.HasUpgrade(Tools.StalledUpgrade),
                "Com o alerta de cartão parado, o cartão pronto há 2 dias sem ninguém puxar ganha o aviso PARADO. Gargalo à vista é gargalo que se resolve."),
            Office("cfd", c => c.HasUpgrade(Tools.FlowDiagram),
                "No fim de cada projeto, o resultado agora mostra o diagrama de fluxo cumulativo. A faixa que engorda é onde o trabalho acumulou."),
            Office("previsao", c => c.HasUpgrade(Tools.ForecastUpgrade),
                "O mural agora mostra a previsão Monte Carlo: o jogo simula o projeto muitas vezes e diz em quantas a equipe fecha no prazo. Previsão boa vem do histórico, não do chute."),
            Office("pr", c => c.HasUpgrade(Tools.PullRequest),
                "Com a Revisão por Pull Request, outra pessoa revisa cada mudança antes do teste. Menos bug, menos reprovação no QA, e o código feito com IA passa a correr o risco baixo."),
            Office("ia", c => c.Data.aiPlan != AiPlan.None,
                "Plano de IA ligado: toda a equipe usa. O dev rende mais, mas sem revisão o código erra mais.",
                "Junte a IA com a Revisão por Pull Request, na aba Qualidade, e com a Segurança da IA. Velocidade sem qualidade vira retrabalho."),
            Office("erp", c => c.HasUpgrade(Tools.Erp),
                "Com a gestão financeira, Finanças mostra a projeção do caixa e o orçamento de cada proposta. Veja antes de aceitar um contrato grande."),
            TierTopic(Tiers.Micro), TierTopic(Tiers.Small), TierTopic(Tiers.Medium), TierTopic(Tiers.Large), TierTopic(Tiers.Giant)
        };

        static MentorTopic Office(string id, Func<Company, bool> when, params string[] lines) =>
            new MentorTopic { Id = id, Place = MentorPlace.Office, When = when, Lines = lines };

        static MentorTopic Board(string id, Func<Company, bool> when, params string[] lines) =>
            new MentorTopic { Id = id, Place = MentorPlace.Board, When = when, Lines = lines };

        static MentorTopic TierTopic(int tier) => Office("porte-" + tier, c => c.Tier >= tier,
            "A empresa virou " + Tiers.Get(tier).Name.ToLowerInvariant() + "! O porte novo liberou níveis de melhoria, mais estações e candidatos mais experientes.",
            "Em Melhorias, as abas com NOVO têm o que dá para comprar agora. Na placa Porte estão as metas do próximo.");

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
