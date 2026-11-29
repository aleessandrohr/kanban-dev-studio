namespace KanbanFactory.Gameplay
{
    // Caixa da empresa na campanha (beta.76): sem banco, o orçamento do quadro pode ficar negativo durante o projeto, e a
    // falência só é decidida no acerto do contrato. Fora da campanha (Partida rápida, modo clássico), orçamento esgotado encerra.
    public partial class GameState
    {
        /// <summary>O quadro usa o caixa da empresa: o orçamento pode ficar abaixo de zero até o fim do contrato.</summary>
        public bool UsesCompanyCash { get; private set; }

        /// <summary>Liga o caixa da empresa antes de começar (só na campanha).</summary>
        public void UseCompanyCash()
        {
            if (Phase == GamePhase.Briefing) UsesCompanyCash = true;
        }

        /// <summary>Caixa zerado encerra a partida, menos na campanha, onde o acerto do contrato decide.</summary>
        bool IsBroke() => Budget <= 0 && !UsesCompanyCash;
    }
}
