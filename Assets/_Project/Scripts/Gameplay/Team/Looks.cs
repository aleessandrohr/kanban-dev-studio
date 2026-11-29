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
        Bald,
        Parted
    }

    public enum Beard
    {
        None,
        Stubble,
        Mustache,
        Full
    }

    public enum FaceShape
    {
        Straight,
        Rounded,
        Tapered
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
        public FaceShape Face;
        public Beard Beard;
        public bool Glasses;
        public Accessory Accessory;
        public DeskProp Prop;
    }

    /// <summary>
    /// Aparência de cada pessoa (ADR-0080): elenco com modelos fixos e variação por índice para figuras anônimas.
    /// </summary>
    public static class Looks
    {
        public const int Skins = 6, HairColors = 8, Shirts = 8, Gears = 4;

        /// <summary>Índices fixos fora da equipe: o Téo (mentor) e quem fez o jogo (créditos).</summary>
        public const int Mentor = 999, Developer = 1000;

        static readonly Look[] fixedLooks =
        {
            new Look { Skin = 0, HairColor = 1, Shirt = 0, Hair = HairStyle.Long, Face = FaceShape.Tapered, Prop = DeskProp.Coffee },               // Ana
            new Look { Skin = 3, HairColor = 0, Shirt = 1, Hair = HairStyle.Spiky, Face = FaceShape.Rounded, Accessory = Accessory.Headphones, Prop = DeskProp.Phone }, // Beto
            new Look { Skin = 1, HairColor = 3, Shirt = 2, Hair = HairStyle.Curly, Beard = Beard.Full, Prop = DeskProp.Book },                     // Caio
            new Look { Skin = 2, HairColor = 4, Shirt = 3, Hair = HairStyle.Bun, Face = FaceShape.Rounded, Glasses = true, Accessory = Accessory.Earring, Prop = DeskProp.Duck }, // Duda
            new Look { Skin = 4, HairColor = 2, Shirt = 4, Hair = HairStyle.Ponytail, Face = FaceShape.Tapered, Prop = DeskProp.Tea },             // Eli

            // Mesma ordem dos nomes de Hiring, incluindo os nomes de reserva.
            new Look { Skin = 4, HairColor = 0, Shirt = 2, Hair = HairStyle.Afro, Face = FaceShape.Rounded, Accessory = Accessory.Earring, Prop = DeskProp.Book }, // Fia
            new Look { Skin = 3, HairColor = 1, Shirt = 4, Hair = HairStyle.Curly, Face = FaceShape.Rounded, Beard = Beard.Stubble, Prop = DeskProp.Tea }, // Gui
            new Look { Skin = 1, HairColor = 3, Shirt = 6, Hair = HairStyle.Bob, Face = FaceShape.Tapered, Glasses = true, Prop = DeskProp.Phone }, // Hana
            new Look { Skin = 0, HairColor = 3, Shirt = 2, Hair = HairStyle.Short, Beard = Beard.Full, Prop = DeskProp.Coffee },                   // Igor
            new Look { Skin = 0, HairColor = 4, Shirt = 1, Hair = HairStyle.Buzz, Face = FaceShape.Rounded, Accessory = Accessory.Earring, Prop = DeskProp.Duck }, // Ju
            new Look { Skin = 2, HairColor = 3, Shirt = 4, Hair = HairStyle.Long, Beard = Beard.Mustache, Face = FaceShape.Tapered, Prop = DeskProp.Tea }, // Kai
            new Look { Skin = 3, HairColor = 7, Shirt = 3, Hair = HairStyle.Ponytail, Face = FaceShape.Rounded, Accessory = Accessory.Headphones, Prop = DeskProp.Phone }, // Lia
            new Look { Skin = 3, HairColor = 0, Shirt = 5, Hair = HairStyle.Bald, Glasses = true, Prop = DeskProp.Duck },                           // Max
            new Look { Skin = 5, HairColor = 2, Shirt = 0, Hair = HairStyle.Curly, Face = FaceShape.Tapered, Prop = DeskProp.Book },                // Nina
            new Look { Skin = 1, HairColor = 4, Shirt = 7, Hair = HairStyle.Long, Face = FaceShape.Rounded, Accessory = Accessory.Earring, Prop = DeskProp.Tea }, // Bia
            new Look { Skin = 1, HairColor = 3, Shirt = 6, Hair = HairStyle.Curly, Beard = Beard.Full, Prop = DeskProp.Book },                      // Caio (reserva)
            new Look { Skin = 2, HairColor = 3, Shirt = 5, Hair = HairStyle.Bob, Face = FaceShape.Rounded, Accessory = Accessory.Earring, Prop = DeskProp.Phone }, // Dani
            new Look { Skin = 5, HairColor = 1, Shirt = 4, Hair = HairStyle.Short, Face = FaceShape.Tapered, Accessory = Accessory.Cap, Prop = DeskProp.Coffee }, // Enzo
            new Look { Skin = 3, HairColor = 4, Shirt = 7, Hair = HairStyle.Buzz, Beard = Beard.Mustache, Prop = DeskProp.Duck },                   // Luca
            new Look { Skin = 2, HairColor = 0, Shirt = 1, Hair = HairStyle.Bun, Face = FaceShape.Tapered, Prop = DeskProp.Book },                  // Mel
            new Look { Skin = 4, HairColor = 1, Shirt = 0, Hair = HairStyle.Bald, Beard = Beard.Full, Prop = DeskProp.Phone },                     // Oto
            new Look { Skin = 0, HairColor = 5, Shirt = 3, Hair = HairStyle.Short, Beard = Beard.Stubble, Glasses = true, Prop = DeskProp.Coffee }, // Rui
            new Look { Skin = 1, HairColor = 2, Shirt = 5, Hair = HairStyle.Short, Face = FaceShape.Tapered, Accessory = Accessory.Beanie, Prop = DeskProp.Tea }, // Sol
            new Look { Skin = 4, HairColor = 3, Shirt = 7, Hair = HairStyle.Afro, Face = FaceShape.Tapered, Glasses = true, Prop = DeskProp.Duck }, // Tetê
            new Look { Skin = 5, HairColor = 6, Shirt = 2, Hair = HairStyle.Bun, Face = FaceShape.Rounded, Accessory = Accessory.Earring, Prop = DeskProp.Book }, // Luna
            new Look { Skin = 2, HairColor = 5, Shirt = 6, Hair = HairStyle.Bob, Glasses = true, Accessory = Accessory.Headphones, Prop = DeskProp.Duck }, // Noa
            new Look { Skin = 0, HairColor = 2, Shirt = 4, Hair = HairStyle.Spiky, Face = FaceShape.Tapered, Beard = Beard.Stubble, Prop = DeskProp.Phone }, // Rafa
            new Look { Skin = 3, HairColor = 3, Shirt = 1, Hair = HairStyle.Long, Face = FaceShape.Rounded, Accessory = Accessory.Beanie, Prop = DeskProp.Tea } // Yara
        };

        public static int FixedCount => fixedLooks.Length;

        public static Look Of(int appearance)
        {
            if (appearance == Mentor)
                return new Look { Skin = 3, HairColor = 2, Shirt = 0, Hair = HairStyle.Curly, Beard = Beard.Stubble, Glasses = true, Gear = 1, Prop = DeskProp.Coffee };
            if (appearance == Developer)
                return new Look { Skin = 3, HairColor = 0, Shirt = 8, Hair = HairStyle.Parted, Face = FaceShape.Tapered, Glasses = false, Prop = DeskProp.Coffee };
            if (appearance >= 0 && appearance < fixedLooks.Length) return fixedLooks[appearance];

            uint h = Mix((uint)appearance);
            var look = new Look
            {
                Skin = (int)(h % Skins),
                HairColor = (int)((h >> 3) % HairColors),
                Hair = (HairStyle)((h >> 6) % 11),
                Face = (FaceShape)(h % 3),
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
