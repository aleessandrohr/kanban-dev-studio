using System;

namespace KanbanFactory.Gameplay
{
    /// <summary>Traço de personalidade de uma pessoa da equipe (ADR-0058). Sem traço, tudo neutro.</summary>
    public enum Trait
    {
        None,
        Fast,
        Careful,
        Tireless,
        Mentor,
        Versatile,
        Communicator
    }

    /// <summary>O que o traço muda no trabalho. Percentuais multiplicam (100 = neutro); bônus somam pontos percentuais.</summary>
    public class TraitDef
    {
        public Trait Trait;
        public string Name;
        /// <summary>Frase curta para o perfil: a vantagem e, quando há, o custo.</summary>
        public string Detail;
        public int OutputPercent = 100;
        public double BugModifier = 1.0;
        public int StaminaPercent = 100;
        /// <summary>Pontos percentuais somados ao rendimento acima da própria complexidade (ADR-0063).</summary>
        public int OverComplexityBonus;
        public int SwitchBonus;
        /// <summary>XP a mais que o resto da equipe ganha com esta pessoa por perto, em %.</summary>
        public int TeamXpPercent = 100;
    }

    /// <summary>
    /// Traços dos candidatos e da equipe (ADR-0058). Cada candidato tem um; a entrevista revela qual antes de contratar.
    /// Os traços puxam para lados diferentes (rápido erra mais, cuidadoso rende menos), para contratar ser escolha de perfil.
    /// </summary>
    public static class Traits
    {
        public static readonly TraitDef[] All =
        {
            new TraitDef { Trait = Trait.None, Name = GameText.Get("pessoas.traits.sem_destaque"), Detail = GameText.Get("pessoas.traits.faz_o_trabalho_do_nivel") },
            new TraitDef { Trait = Trait.Fast, Name = "Veloz", Detail = GameText.Get("pessoas.traits.rende_20_a_mais_mas"), OutputPercent = 120, BugModifier = 1.3 },
            new TraitDef { Trait = Trait.Careful, Name = "Detalhista", Detail = GameText.Get("pessoas.traits.revisa_tudo_30_menos_chance"), OutputPercent = 90, BugModifier = 0.7 },
            new TraitDef { Trait = Trait.Tireless, Name = GameText.Get("pessoas.traits.incansavel"), Detail = GameText.Get("pessoas.traits.a_stamina_cai_30_mais"), StaminaPercent = 70 },
            new TraitDef { Trait = Trait.Mentor, Name = GameText.Get("pessoas.traits.ensina_bem"), Detail = GameText.Get("pessoas.traits.ensina_quem_esta_perto_o"), TeamXpPercent = 120 },
            new TraitDef { Trait = Trait.Versatile, Name = GameText.Get("pessoas.traits.versatil"), Detail = GameText.Get("pessoas.traits.se_vira_no_que_e"), OverComplexityBonus = 25 },
            new TraitDef { Trait = Trait.Communicator, Name = GameText.Get("pessoas.traits.boa_comunicacao"), Detail = GameText.Get("pessoas.traits.pega_o_contexto_rapido_trocar"), SwitchBonus = 20 }
        };

        public static TraitDef Get(Trait t) => Array.Find(All, d => d.Trait == t) ?? All[0];

        /// <summary>Traço do candidato <paramref name="index"/> da rodada: segue uma ordem fixa, sem sorteio.</summary>
        public static Trait ForCandidate(int round, int index) => (Trait)(1 + (round * 3 + index * 2) % (All.Length - 1));
    }
}
