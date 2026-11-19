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
                case Concept.Fluxo: return GameText.Get("mentor.concepts.fluxo_puxado");
                case Concept.LimiteWip: return GameText.Get("mentor.concepts.limite_de_wip");
                case Concept.DefinicaoDePronto: return GameText.Get("mentor.concepts.definicao_de_pronto");
                case Concept.Impedimentos: return "Impedimentos";
                case Concept.Priorizacao: return GameText.Get("mentor.concepts.priorizacao");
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
                case Concept.Fluxo: return GameText.Get("mentor.concepts.o_trabalho_anda_da_esquerda");
                case Concept.LimiteWip: return GameText.Get("mentor.concepts.termine_antes_de_comecar_respeite");
                case Concept.DefinicaoDePronto: return GameText.Get("mentor.concepts.um_cartao_so_sai_da");
                case Concept.Impedimentos: return GameText.Get("mentor.concepts.problema_visivel_no_quadro_e");
                case Concept.Priorizacao: return GameText.Get("mentor.concepts.o_urgente_entra_no_topo");
                default: return "";
            }
        }
    }
}
