using System;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Traço de personalidade de uma pessoa da equipe (ADR-0058, ADR-0079). Sem traço, tudo neutro. Os valores ficam
    /// gravados no save como número: traço novo entra sempre no fim.
    /// </summary>
    public enum Trait
    {
        None,
        Fast,
        Careful,
        Tireless,
        Mentor,
        Versatile,
        Communicator,
        Ambitious,
        Calm,
        Focused,
        Newcomer
    }

    /// <summary>
    /// O que o traço muda no trabalho (ADR-0079): uma vantagem e um custo, os dois em número. Percentuais
    /// multiplicam (100 = neutro); bônus somam pontos percentuais.
    /// </summary>
    public class TraitDef
    {
        public Trait Trait;
        /// <summary>Chave do traço na central de textos: <c>pessoas.trait.&lt;Key&gt;.name</c>, <c>.pro</c> e <c>.con</c>.</summary>
        public string Key;
        public string Name => GameText.Get("pessoas.trait." + Key + ".name");
        /// <summary>A vantagem, numa frase.</summary>
        public string Pro => GameText.Get("pessoas.trait." + Key + ".pro");
        /// <summary>O custo, numa frase (vazio no traço neutro).</summary>
        public string Con => GameText.Get("pessoas.trait." + Key + ".con");
        /// <summary>Vantagem e custo juntos, para o perfil e o cartão do candidato.</summary>
        public string Detail => Trait == Trait.None ? Pro : Pro + " " + Con;

        public int OutputPercent = 100;
        public double BugModifier = 1.0;
        public int StaminaPercent = 100;
        /// <summary>Pontos percentuais somados ao rendimento acima da própria complexidade (ADR-0063).</summary>
        public int OverComplexityBonus;
        /// <summary>Pontos percentuais somados (ou tirados) do rendimento no dia seguinte a trocar de cartão.</summary>
        public int SwitchBonus;
        /// <summary>XP a mais que o resto da equipe ganha com esta pessoa por perto, em %.</summary>
        public int TeamXpPercent = 100;
        /// <summary>XP que a própria pessoa ganha, em %.</summary>
        public int OwnXpPercent = 100;
        /// <summary>Quanto pesa cada queda de moral, em %.</summary>
        public int MoraleLossPercent = 100;
        /// <summary>Quanto a pessoa pede de salário ao ser contratada, em % do que pediria sem o traço.</summary>
        public int PayAskPercent = 100;
    }

    /// <summary>
    /// Traços dos candidatos e da equipe (ADR-0058, ADR-0079). Cada candidato tem um; a entrevista revela qual antes
    /// de contratar. Todo traço tem vantagem e custo, para contratar ser escolha de perfil e não de "o melhor".
    /// </summary>
    public static class Traits
    {
        public static readonly TraitDef[] All =
        {
            new TraitDef { Trait = Trait.None, Key = "none" },
            new TraitDef { Trait = Trait.Fast, Key = "fast", OutputPercent = 120, BugModifier = 1.3 },
            new TraitDef { Trait = Trait.Careful, Key = "careful", OutputPercent = 90, BugModifier = 0.7 },
            new TraitDef { Trait = Trait.Tireless, Key = "tireless", StaminaPercent = 70, MoraleLossPercent = 130 },
            new TraitDef { Trait = Trait.Mentor, Key = "mentor", TeamXpPercent = 120, OutputPercent = 90 },
            new TraitDef { Trait = Trait.Versatile, Key = "versatile", OverComplexityBonus = 25, OwnXpPercent = 80 },
            new TraitDef { Trait = Trait.Communicator, Key = "communicator", SwitchBonus = 20, OutputPercent = 95 },
            new TraitDef { Trait = Trait.Ambitious, Key = "ambitious", OwnXpPercent = 140, PayAskPercent = 120 },
            new TraitDef { Trait = Trait.Calm, Key = "calm", MoraleLossPercent = 50, OutputPercent = 95 },
            new TraitDef { Trait = Trait.Focused, Key = "focused", OutputPercent = 115, SwitchBonus = -25 },
            new TraitDef { Trait = Trait.Newcomer, Key = "newcomer", PayAskPercent = 85, BugModifier = 1.2 }
        };

        public static TraitDef Get(Trait t) => Array.Find(All, d => d.Trait == t) ?? All[0];

        /// <summary>Traço do candidato <paramref name="index"/> da rodada: segue uma ordem fixa, sem sorteio.</summary>
        public static Trait ForCandidate(int round, int index) => (Trait)(1 + (round * 3 + index * 2) % (All.Length - 1));

        /// <summary>Uma queda de moral com o peso do traço; alta passa inteira.</summary>
        public static int MoraleDelta(Trait t, int delta) => delta < 0 ? delta * Get(t).MoraleLossPercent / 100 : delta;
    }
}
