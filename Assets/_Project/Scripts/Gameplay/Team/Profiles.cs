namespace KanbanFactory.Gameplay
{
    /// <summary>O texto do perfil de uma pessoa: de onde vem, do que gosta, a ferramenta favorita, a mania e uma frase.</summary>
    public struct ProfileInfo
    {
        public string Hometown;
        public string Likes;
        public string Favorite;
        public string Quote;
        public string Birthday;
        /// <summary>Mania de personalidade (ADR-0079): só jeito de ser, não muda número nenhum.</summary>
        public string Mania;
        /// <summary>O que a pessoa diz sobre a própria mania.</summary>
        public string ManiaQuote;
    }

    /// <summary>
    /// Perfil descritivo de cada pessoa (ADR-0058, ADR-0079), como a ficha de um personagem: sai do id, sempre igual
    /// para a mesma pessoa, sem sorteio. Só ambiente: não muda nenhum número do jogo.
    /// </summary>
    public static class Profiles
    {
        public const int Towns = 12, Hobbies = 12, Tools = 8, Manias = 12;

        public static ProfileInfo Of(DeveloperDef d)
        {
            int h = Hash(d.id + d.name);
            int mania = (h / 41) % Manias;
            return new ProfileInfo
            {
                Hometown = GameText.Get("pessoas.profile.town." + h % Towns),
                Likes = GameText.Get("pessoas.profile.hobby." + (h / 7) % Hobbies),
                Favorite = GameText.Get("pessoas.profile.tool." + (h / 13) % Tools),
                Birthday = GameText.Format("pessoas.profile.birthday", 1 + (h / 17) % 28, GameText.Get("pessoas.profile.month." + (h / 31) % 12)),
                Mania = GameText.Get("pessoas.profile.mania." + mania),
                ManiaQuote = GameText.Get("pessoas.profile.mania_quote." + mania),
                Quote = QuoteOf(d)
            };
        }

        /// <summary>A frase da pessoa sai do traço; sem traço, da especialidade.</summary>
        static string QuoteOf(DeveloperDef d)
        {
            if (d.trait != Trait.None) return GameText.Get("pessoas.trait." + Traits.Get(d.trait).Key + ".quote");
            return GameText.Get(d.skill == Skill.Testing ? "pessoas.profile.quote.testing" : "pessoas.profile.quote.dev");
        }

        static int Hash(string s)
        {
            int h = 17;
            foreach (char c in s ?? "") h = (h * 31 + c) & 0x7FFFFFFF;
            return h;
        }
    }
}
