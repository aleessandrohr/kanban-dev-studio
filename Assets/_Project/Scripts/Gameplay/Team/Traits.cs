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
            new TraitDef { Trait = Trait.None, Name = "Sem destaque", Detail = "Faz o trabalho do nível, sem surpresa." },
            new TraitDef { Trait = Trait.Fast, Name = "Veloz", Detail = "Rende 20% a mais, mas o código sai com 30% mais chance de bug.", OutputPercent = 120, BugModifier = 1.3 },
            new TraitDef { Trait = Trait.Careful, Name = "Detalhista", Detail = "Revisa tudo: 30% menos chance de bug, rendendo 10% a menos.", OutputPercent = 90, BugModifier = 0.7 },
            new TraitDef { Trait = Trait.Tireless, Name = "Incansável", Detail = "A stamina cai 30% mais devagar: aguenta a reta final.", StaminaPercent = 70 },
            new TraitDef { Trait = Trait.Mentor, Name = "Ensina bem", Detail = "Ensina quem está perto: o resto da equipe ganha 20% a mais de XP.", TeamXpPercent = 120 },
            new TraitDef { Trait = Trait.Versatile, Name = "Versátil", Detail = "Se vira no que é difícil: acima da própria complexidade rende 75% em vez de 50%.", OverComplexityBonus = 25 },
            new TraitDef { Trait = Trait.Communicator, Name = "Boa comunicação", Detail = "Pega o contexto rápido: trocar de cartão rende 20 pontos a mais.", SwitchBonus = 20 }
        };

        public static TraitDef Get(Trait t) => Array.Find(All, d => d.Trait == t) ?? All[0];

        /// <summary>Traço do candidato <paramref name="index"/> da rodada: segue uma ordem fixa, sem sorteio.</summary>
        public static Trait ForCandidate(int round, int index) => (Trait)(1 + (round * 3 + index * 2) % (All.Length - 1));
    }
}
