namespace KanbanFactory.Gameplay
{
    // IA no desenvolvimento (ADR-0037): acelera, mas o risco depende da política (Code Review no quadro).
    public partial class GameState
    {
        /// <summary>Bugs novos vindos de cartões feitos com IA (a tela final mostra separado).</summary>
        public int AiBugs { get; private set; }

        public bool AiAvailable => HasTeam && Team.Def.aiAvailable;

        /// <summary>Liga ou desliga a IA para a pessoa (no menu da pessoa). Vale até mudar de novo.</summary>
        public bool SetAi(string developerId, bool on)
        {
            if (!AiAvailable) return false;

            var dev = EditableDeveloper(developerId);
            if (dev == null) return false;

            dev.UsingAi = on;
            Changed?.Invoke();
            return true;
        }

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
