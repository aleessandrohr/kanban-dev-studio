namespace KanbanFactory.Gameplay
{
    public enum HairStyle
    {
        Short,
        Long,
        Curly,
        Bun,
        Buzz,
        Ponytail,
        Spiky,
        Afro,
        Bob,
        Bald
    }

    public enum Beard
    {
        None,
        Stubble,
        Mustache,
        Full
    }

    public enum Accessory
    {
        None,
        Headphones,
        Beanie,
        Earring,
        Cap
    }

    /// <summary>O que a pessoa tem na mesa quando está livre: o jeito dela de esperar.</summary>
    public enum DeskProp
    {
        Coffee,
        Phone,
        Duck,
        Book,
        Tea
    }

    /// <summary>
    /// Visual de uma pessoa em pixel art (ADR-0080): só índices de paleta e formas, desenhados por <c>UI/Crew</c>.
    /// Sai do índice de aparência, sempre igual para a mesma pessoa, sem sorteio.
    /// </summary>
    public struct Look
    {
        public int Skin, HairColor, Shirt, Gear;
        public HairStyle Hair;
        public Beard Beard;
        public bool Glasses;
        public Accessory Accessory;
        public DeskProp Prop;
    }

    /// <summary>
    /// Aparência de cada pessoa (ADR-0080). A equipe inicial e o Téo têm desenho fixo; todo o resto sai de um hash
    /// do índice, com 6 tons de pele, 8 cores e 10 cortes de cabelo, barba, óculos, acessório e objeto de mesa.
    /// </summary>
    public static class Looks
    {
        public const int Skins = 6, HairColors = 8, Shirts = 8, Gears = 4;

        /// <summary>Índices fixos fora da equipe: o Téo (mentor) e quem fez o jogo (créditos).</summary>
        public const int Mentor = 999, Developer = 1000;

        static readonly Look[] fixedLooks =
        {
            new Look { Skin = 0, HairColor = 1, Shirt = 0, Hair = HairStyle.Long, Prop = DeskProp.Coffee },                                        // Ana
            new Look { Skin = 3, HairColor = 0, Shirt = 1, Hair = HairStyle.Spiky, Accessory = Accessory.Headphones, Prop = DeskProp.Phone },     // Beto
            new Look { Skin = 1, HairColor = 3, Shirt = 2, Hair = HairStyle.Curly, Beard = Beard.Full, Prop = DeskProp.Book },                     // Caio
            new Look { Skin = 2, HairColor = 4, Shirt = 3, Hair = HairStyle.Bun, Glasses = true, Accessory = Accessory.Earring, Prop = DeskProp.Duck }, // Duda
            new Look { Skin = 4, HairColor = 2, Shirt = 4, Hair = HairStyle.Ponytail, Prop = DeskProp.Tea }                                        // Eli
        };

        public static int FixedCount => fixedLooks.Length;

        public static Look Of(int appearance)
        {
            if (appearance == Mentor)
                return new Look { Skin = 3, HairColor = 2, Shirt = 0, Hair = HairStyle.Curly, Beard = Beard.Stubble, Glasses = true, Gear = 1, Prop = DeskProp.Coffee };
            if (appearance == Developer)
                return new Look { Skin = 1, HairColor = 0, Shirt = 3, Hair = HairStyle.Short, Glasses = true, Prop = DeskProp.Coffee };
            if (appearance >= 0 && appearance < fixedLooks.Length) return fixedLooks[appearance];

            uint h = Mix((uint)appearance);
            var look = new Look
            {
                Skin = (int)(h % Skins),
                HairColor = (int)((h >> 3) % HairColors),
                Hair = (HairStyle)((h >> 6) % 10),
                Shirt = (int)((h >> 10) % Shirts),
                Gear = (int)((h >> 13) % Gears),
                Glasses = (h >> 15) % 10 < 3,
                Beard = (h >> 17) % 10 < 6 ? Beard.None : (Beard)(1 + (h >> 20) % 3),
                Accessory = (h >> 22) % 10 < 6 ? Accessory.None : (Accessory)(1 + (h >> 25) % 4),
                Prop = (DeskProp)((h >> 27) % 5)
            };
            // Gorro e boné cobrem o alto da cabeça: com eles o cabelo é curto ou comprido, para o desenho caber.
            if ((look.Accessory == Accessory.Beanie || look.Accessory == Accessory.Cap) && look.Hair != HairStyle.Long) look.Hair = HairStyle.Short;
            return look;
        }

        /// <summary>Embaralha o índice (murmur3 finalizer): vizinhos ficam bem diferentes.</summary>
        static uint Mix(uint x)
        {
            x += 0x9E3779B9;
            x ^= x >> 16;
            x *= 0x85EBCA6B;
            x ^= x >> 13;
            x *= 0xC2B2AE35;
            x ^= x >> 16;
            return x;
        }
    }
}
