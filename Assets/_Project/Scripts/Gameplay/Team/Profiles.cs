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
            GameText.Get("pessoas.profiles.recife_pe"), GameText.Get("pessoas.profiles.belo_horizonte_mg"), GameText.Get("pessoas.profiles.porto_alegre_rs"), GameText.Get("pessoas.profiles.fortaleza_ce"), GameText.Get("pessoas.profiles.manaus_am"), GameText.Get("pessoas.profiles.curitiba_pr"),
            GameText.Get("pessoas.profiles.salvador_ba"), GameText.Get("pessoas.profiles.goiania_go"), GameText.Get("pessoas.profiles.florianopolis_sc"), GameText.Get("pessoas.profiles.belem_pa"), GameText.Get("pessoas.profiles.campinas_sp"), GameText.Get("pessoas.profiles.natal_rn")
        };

        static readonly string[] Hobbies =
        {
            GameText.Get("pessoas.profiles.cafe_coado_e_teclado_mecanico"), GameText.Get("pessoas.profiles.trilha_no_fim_de_semana"), GameText.Get("pessoas.profiles.jogos_de_tabuleiro"), GameText.Get("pessoas.profiles.cozinhar_para_os_amigos"),
            GameText.Get("pessoas.profiles.fotografia_de_rua"), GameText.Get("pessoas.profiles.maratonar_series_de_ficcao_cientifica"), GameText.Get("pessoas.profiles.skate_no_fim_da_tarde"), GameText.Get("pessoas.profiles.violao_e_karaoke"),
            GameText.Get("pessoas.profiles.plantas_na_varanda"), GameText.Get("pessoas.profiles.corrida_de_rua"), "quadrinhos", GameText.Get("pessoas.profiles.pao_de_queijo_as_16h")
        };

        static readonly string[] Tools = { "Git", GameText.Get("pessoas.profiles.o_terminal"), GameText.Get("pessoas.profiles.o_quadro_kanban"), GameText.Get("pessoas.profiles.testes_automatizados"), GameText.Get("pessoas.profiles.a_wiki_da_equipe"), GameText.Get("pessoas.profiles.o_debugger"), "post-its", GameText.Get("pessoas.profiles.um_bom_cafe") };

        static readonly string[] Months = { "janeiro", "fevereiro", GameText.Get("pessoas.profiles.marco"), "abril", "maio", "junho", "julho", "agosto", "setembro", "outubro", "novembro", "dezembro" };

        public static ProfileInfo Of(DeveloperDef d)
        {
            int h = Hash(d.id + d.name);
            return new ProfileInfo
            {
                Hometown = Towns[h % Towns.Length],
                Likes = Hobbies[(h / 7) % Hobbies.Length],
                Favorite = Tools[(h / 13) % Tools.Length],
                Birthday = (1 + (h / 17) % 28) + (" " + GameText.Get("pessoas.profiles.de") + " ") + Months[(h / 31) % Months.Length],
                Quote = QuoteOf(d)
            };
        }

        /// <summary>A frase da pessoa sai do traço e da especialidade.</summary>
        static string QuoteOf(DeveloperDef d)
        {
            switch (d.trait)
            {
                case Trait.Fast: return GameText.Get("pessoas.profiles.manda_o_proximo_cartao_esse");
                case Trait.Careful: return GameText.Get("pessoas.profiles.antes_de_mover_para_pronto");
                case Trait.Tireless: return GameText.Get("pessoas.profiles.prazo_apertado_respira_a_gente");
                case Trait.Mentor: return GameText.Get("pessoas.profiles.senta_aqui_que_eu_te");
                case Trait.Versatile: return GameText.Get("pessoas.profiles.cartao_cabeludo_deixa_comigo_que");
                case Trait.Communicator: return GameText.Get("pessoas.profiles.me_conta_onde_voce_parou");
                default: return d.skill == Skill.Testing ? GameText.Get("pessoas.profiles.achei_um_bug_calma_e") : GameText.Get("pessoas.profiles.funciona_na_minha_maquina");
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
