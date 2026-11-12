namespace KanbanFactory.Gameplay
{
    /// <summary>Conceitos de Kanban avaliados no jogo. A tela final mostra o resultado por conceito (Q6).</summary>
    public enum Concept
    {
        Fluxo,
        LimiteWip,
        DefinicaoDePronto,
        Impedimentos,
        Priorizacao
    }

    public static class Concepts
    {
        public static readonly Concept[] All =
        {
            Concept.Fluxo, Concept.LimiteWip, Concept.DefinicaoDePronto, Concept.Impedimentos, Concept.Priorizacao
        };

        public static string Name(Concept c)
        {
            switch (c)
            {
                case Concept.Fluxo: return "Fluxo puxado";
                case Concept.LimiteWip: return "Limite de WIP";
                case Concept.DefinicaoDePronto: return "Definição de pronto";
                case Concept.Impedimentos: return "Impedimentos";
                case Concept.Priorizacao: return "Priorização";
                default: return c.ToString();
            }
        }

        public static string Code(Concept c)
        {
            switch (c)
            {
                case Concept.Fluxo: return "fluxo";
                case Concept.LimiteWip: return "limite_wip";
                case Concept.DefinicaoDePronto: return "definicao_de_pronto";
                case Concept.Impedimentos: return "impedimentos";
                case Concept.Priorizacao: return "priorizacao";
                default: return c.ToString().ToLowerInvariant();
            }
        }

        /// <summary>Uma frase sobre o conceito, usada na tela final quando houve erro.</summary>
        public static string Lesson(Concept c)
        {
            switch (c)
            {
                case Concept.Fluxo: return "O trabalho anda da esquerda para a direita, uma etapa por vez.";
                case Concept.LimiteWip: return "Termine antes de começar: respeite o máximo de cartões por coluna.";
                case Concept.DefinicaoDePronto: return "Um cartão só sai da coluna quando o trabalho dela terminou.";
                case Concept.Impedimentos: return "Problema visível no quadro é tratado na causa, não escondido.";
                case Concept.Priorizacao: return "O urgente entra no topo da fila, sem furar o limite de WIP.";
                default: return "";
            }
        }
    }
}
