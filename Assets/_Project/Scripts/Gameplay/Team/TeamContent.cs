namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// A fase 1 com equipe de verdade (Fase 6 do plano): os mesmos cartões e eventos do modo clássico,
    /// com 5 pessoas de senioridade e especialidade diferentes e complexidade nos cartões.
    /// </summary>
    public static class TeamContent
    {
        public const string PhaseId = "fase1-equipe";

        public static PhaseDefinition Create()
        {
            var def = Phase1Content.Create();
            def.id = PhaseId;
            def.team = CreateTeam();
            foreach (var c in def.cards) c.complexity = ComplexityOf(c);
            Depend(def.cards, "KF-02", "KF-03");
            Depend(def.cards, "KF-06", "KF-01");
            return def;
        }

        /// <summary>Dependência escondida (ADR-0062): <paramref name="id"/> só termina o desenvolvimento depois de <paramref name="on"/>.</summary>
        public static void Depend(CardDef[] cards, string id, string on)
        {
            foreach (var c in cards)
                if (c.id == id) c.dependsOn = on;
        }

        /// <summary>Equipe inicial. Na Partida rápida com equipe a IA fica disponível (sem Code Review, ADR-0037).</summary>
        public static TeamDef CreateTeam() => new TeamDef
        {
            aiAvailable = true,
            members = new[]
            {
                new DeveloperDef("ana", "ANA", Seniority.Pleno, Skill.Development, 0),
                new DeveloperDef("beto", "BETO", Seniority.Junior, Skill.Development, 1),
                new DeveloperDef("caio", "CAIO", Seniority.Senior, Skill.Development, 2),
                new DeveloperDef("duda", "DUDA", Seniority.Pleno, Skill.Testing, 3),
                new DeveloperDef("eli", "ELI", Seniority.Junior, Skill.Testing, 4)
            }
        };

        /// <summary>Complexidade pelo tamanho do cartão: até 3 dias = 1, até 4 = 2, mais = 3.</summary>
        public static int ComplexityOf(CardDef c)
        {
            int days = 0;
            if (c.work != null)
                foreach (int w in c.work) days += w;

            if (days <= 3) return 1;
            return days <= 4 ? 2 : 3;
        }
    }
}
