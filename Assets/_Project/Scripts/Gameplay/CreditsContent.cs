namespace KanbanFactory.Gameplay
{
    /// <summary>Uma seção da tela de créditos.</summary>
    public class CreditsSection
    {
        public readonly string Title;
        public readonly string[] Lines;

        public CreditsSection(string title, params string[] lines)
        {
            Title = title;
            Lines = lines;
        }
    }

    /// <summary>
    /// Texto da tela de créditos (ADR-0042). Os assets seguem docs/LICENSES.md; um teste confere que nenhum
    /// asset de lá ficou de fora.
    /// </summary>
    public static class CreditsContent
    {
        /// <summary>Quem fez o jogo (cartão do dev no topo dos créditos).</summary>
        public const string DevName = "aleessandrohr";
        public const string DevSite = "https://aleessandrohr.dev.br";
        public const string DevSiteLabel = "aleessandrohr.dev.br";

        public static readonly CreditsSection[] Sections =
        {
            new CreditsSection(GameText.Get("menu.credits_content.projeto"),
                GameText.Get("menu.credits_content.comecou_como_trabalho_de_engenharia"),
                GameText.Get("menu.credits_content.feito_por_um_dev_solo")),
            new CreditsSection(GameText.Get("menu.credits_content.ferramentas"),
                GameText.Get("menu.credits_content.unity_6000_6_9f1_urp"),
                GameText.Get("menu.credits_content.c_e_net_versao_para")),
            new CreditsSection(GameText.Get("menu.credits_content.fontes_sil_open_font_license"),
                GameText.Get("menu.credits_content.big_shoulders_the_big_shoulders"),
                GameText.Get("menu.credits_content.work_sans_the_work_sans"),
                GameText.Get("menu.credits_content.ibm_plex_mono_ibm_corp")),
            new CreditsSection(GameText.Get("menu.credits_content.arte_e_som"),
                GameText.Get("menu.credits_content.sprites_personagens_efeitos_sonoros_e"),
                GameText.Get("menu.credits_content.textos_cartoes_e_eventos_escritos")),
            new CreditsSection(GameText.Get("menu.credits_content.referencias"),
                GameText.Get("menu.credits_content.gamees_questionario_de_validacao_de"),
                GameText.Get("menu.credits_content.meega_modelo_de_avaliacao_de")),
            new CreditsSection(GameText.Get("menu.credits_content.uso_de_ia"),
                GameText.Get("menu.credits_content.ia_ajudou_a_escrever_codigo"),
                GameText.Get("menu.credits_content.as_decisoes_e_a_revisao"))
        };

        /// <summary>Todo o texto dos créditos numa string só (usado no teste contra LICENSES.md).</summary>
        public static string AllText
        {
            get
            {
                var sb = new System.Text.StringBuilder();
                foreach (var s in Sections)
                {
                    sb.AppendLine(s.Title);
                    foreach (var l in s.Lines) sb.AppendLine(l);
                }
                return sb.ToString();
            }
        }
    }
}
