namespace KanbanFactory.Gameplay
{
    // IA no desenvolvimento (ADR-0037, ADR-0063): é um plano da empresa, não uma escolha por pessoa. Com o plano,
    // todo mundo trabalha com IA; o risco depende da revisão por Pull Request.
    public partial class GameState
    {
        /// <summary>Bugs novos vindos de cartões feitos com IA (a tela final mostra separado).</summary>
        public int AiBugs { get; private set; }

        /// <summary>A empresa trabalha com IA neste projeto.</summary>
        public bool AiAvailable => HasTeam && Team.Def.aiAvailable;

        /// <summary>Marca o cartão desenvolvido com IA, para contar os bugs que ele trouxer.</summary>
        static void MarkAiWork(Card card, System.Collections.Generic.List<Developer> devs, Column col)
        {
            if (col.Area == Skill.Development && devs.Exists(d => d.UsingAi)) card.AiTouched = true;
        }

        void CountAiBug(Card origin, Card bug)
        {
            if (bug != null && origin.AiTouched) AiBugs++;
        }
    }
}
