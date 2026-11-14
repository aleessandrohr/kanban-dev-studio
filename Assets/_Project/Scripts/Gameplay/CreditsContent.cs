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
            new CreditsSection("PROJETO",
                "Começou como trabalho de Engenharia de Software (P2/T3, 2026)",
                "Feito por um dev solo"),
            new CreditsSection("FERRAMENTAS",
                "Unity 6000.6.5f1 (URP 2D, UGUI, Input System, Test Framework)",
                "C# e .NET · versão para navegador em WebGL"),
            new CreditsSection("FONTES (SIL OPEN FONT LICENSE 1.1)",
                "Big Shoulders · The Big Shoulders Project Authors",
                "Work Sans · The Work Sans Project Authors",
                "IBM Plex Mono · IBM Corp."),
            new CreditsSection("ARTE E SOM",
                "Sprites, personagens, efeitos sonoros e trilha sonora desenhados e gerados em código para este jogo",
                "Textos, cartões e eventos escritos para o jogo, sem asset de outro jogo"),
            new CreditsSection("REFERÊNCIAS",
                "GameES: questionário de validação de jogos educativos (SBIE 2013)",
                "MEEGA+: modelo de avaliação de jogos educacionais"),
            new CreditsSection("USO DE IA",
                "IA ajudou a escrever código e documentação.",
                "As decisões e a revisão foram do desenvolvedor (docs/development/uso-de-ia.md)")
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
