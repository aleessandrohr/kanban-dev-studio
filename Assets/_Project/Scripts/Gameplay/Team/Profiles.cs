namespace KanbanFactory.Gameplay
{
    /// <summary>O texto do perfil de uma pessoa: de onde vem, do que gosta, a ferramenta favorita e uma frase.</summary>
    public struct ProfileInfo
    {
        public string Hometown;
        public string Likes;
        public string Favorite;
        public string Quote;
        public string Birthday;
    }

    /// <summary>
    /// Perfil descritivo de cada pessoa (ADR-0058), como a ficha de um personagem: sai do id, sempre igual para a
    /// mesma pessoa, sem sorteio. Só ambiente: não muda nenhum número do jogo.
    /// </summary>
    public static class Profiles
    {
        static readonly string[] Towns =
        {
            "Recife (PE)", "Belo Horizonte (MG)", "Porto Alegre (RS)", "Fortaleza (CE)", "Manaus (AM)", "Curitiba (PR)",
            "Salvador (BA)", "Goiânia (GO)", "Florianópolis (SC)", "Belém (PA)", "Campinas (SP)", "Natal (RN)"
        };

        static readonly string[] Hobbies =
        {
            "café coado e teclado mecânico", "trilha no fim de semana", "jogos de tabuleiro", "cozinhar para os amigos",
            "fotografia de rua", "maratonar séries de ficção científica", "skate no fim da tarde", "violão e karaokê",
            "plantas na varanda", "corrida de rua", "quadrinhos", "pão de queijo às 16h"
        };

        static readonly string[] Tools = { "Git", "o terminal", "o quadro Kanban", "testes automatizados", "a wiki da equipe", "o debugger", "post-its", "um bom café" };

        static readonly string[] Months = { "janeiro", "fevereiro", "março", "abril", "maio", "junho", "julho", "agosto", "setembro", "outubro", "novembro", "dezembro" };

        public static ProfileInfo Of(DeveloperDef d)
        {
            int h = Hash(d.id + d.name);
            return new ProfileInfo
            {
                Hometown = Towns[h % Towns.Length],
                Likes = Hobbies[(h / 7) % Hobbies.Length],
                Favorite = Tools[(h / 13) % Tools.Length],
                Birthday = (1 + (h / 17) % 28) + " de " + Months[(h / 31) % Months.Length],
                Quote = QuoteOf(d)
            };
        }

        /// <summary>A frase da pessoa sai do traço e da especialidade.</summary>
        static string QuoteOf(DeveloperDef d)
        {
            switch (d.trait)
            {
                case Trait.Fast: return "\"Manda o próximo cartão, esse eu já fecho hoje.\"";
                case Trait.Careful: return "\"Antes de mover para Pronto, deixa eu olhar mais uma vez.\"";
                case Trait.Tireless: return "\"Prazo apertado? Respira, a gente chega.\"";
                case Trait.Mentor: return "\"Senta aqui que eu te mostro como eu faria.\"";
                case Trait.Versatile: return "\"Se o gargalo está nos testes, eu ajudo nos testes.\"";
                case Trait.Communicator: return "\"Me conta onde você parou que eu continuo dali.\"";
                default: return d.skill == Skill.Testing ? "\"Achei um bug. Calma, é pequeno.\"" : "\"Funciona na minha máquina.\"";
            }
        }

        static int Hash(string s)
        {
            int h = 17;
            foreach (char c in s ?? "") h = (h * 31 + c) & 0x7FFFFFFF;
            return h;
        }
    }
}
