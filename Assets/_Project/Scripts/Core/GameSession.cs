using System;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>Estado que atravessa as cenas: a fase escolhida no menu e as opções de linha de comando.</summary>
    public static class GameSession
    {
        public const string MenuScene = "01_Menu";
        public const string GameScene = "02_Game";
        public const string OfficeScene = "03_Office";

        public static PhaseConfig SelectedPhase;
        public static Gameplay.Difficulty SelectedDifficulty = Gameplay.Difficulty.Normal;

        /// <summary>Joga a fase com equipe de verdade (ADR-0030) em vez do modo clássico. <c>?equipe</c> na URL também liga.</summary>
        public static bool TeamMode;

        /// <summary>O quadro joga o contrato aceito no escritório.</summary>
        public static bool OfficeRun;

        public static string SettledCompanyId;

        /// <summary>O menu abre já na fundação de empresa (depois de uma falência no escritório).</summary>
        public static bool OpenNewCampaign;

        /// <summary>O jogador pediu para pular as dailies (ADR-0036); vale até fechar o jogo.</summary>
        public static bool SkipDaily;

        /// <summary>Lição do Tutorial em jogo (ADR-0028); -1 fora do tutorial.</summary>
        public static int TutorialLesson = -1;

        /// <summary>Semente usada na validação em sala (ADR-0028/0029): mesma semente, mesma partida.</summary>
        public const int ValidationSeed = 2026;

        /// <summary>Partida rápida com semente fixa; 0 = sorteada. <c>-semente N</c> ou <c>?semente=N</c> escolhem outra.</summary>
        public static int FixedSeed;

        /// <summary>-autoplay: o jogador automático joga a fase (verificação do build).</summary>
        public static bool AutoPlay => HasArg("-autoplay");

        /// <summary>-autoshot &lt;pasta&gt;: salva capturas de tela em momentos-chave e fecha o jogo.</summary>
        public static string AutoShotDir => ArgValue("-autoshot");

        static string[] args;

        static string[] Args => args ?? (args = Environment.GetCommandLineArgs());

        /// <summary>Opção de linha de comando (desktop) ou da URL no navegador (ex.: index.html?autoplay).</summary>
        public static bool HasArg(string name) => Array.IndexOf(Args, name) >= 0 || UrlHas(name.TrimStart('-'));

        static bool UrlHas(string key)
        {
            var url = Application.absoluteURL;
            if (string.IsNullOrEmpty(url)) return false;
            int q = url.IndexOf('?');
            if (q < 0) return false;
            foreach (var part in url.Substring(q + 1).Split('&'))
                if (part == key || part.StartsWith(key + "=")) return true;
            return false;
        }

        public static string ArgValue(string name)
        {
            int i = Array.IndexOf(Args, name);
            return i >= 0 && i + 1 < Args.Length ? Args[i + 1] : null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 1;
            // -facil / -dificil (ou ?facil / ?dificil na URL) já abrem com a dificuldade escolhida.
            if (HasArg("-facil")) SelectedDifficulty = Gameplay.Difficulty.Facil;
            else if (HasArg("-dificil")) SelectedDifficulty = Gameplay.Difficulty.Dificil;
            else if (HasArg("-pesadelo")) SelectedDifficulty = Gameplay.Difficulty.Pesadelo;
            if (HasArg("-equipe")) TeamMode = true;
            FixedSeed = SeedArg();
        }

        /// <summary><c>-semente 123</c> na linha de comando ou <c>?semente=123</c> na URL; só <c>?semente</c> usa a de validação.</summary>
        static int SeedArg()
        {
            if (int.TryParse(ArgValue("-semente"), out int n) && n > 0) return n;

            string url = Application.absoluteURL;
            int at = string.IsNullOrEmpty(url) ? -1 : url.IndexOf("semente", StringComparison.Ordinal);
            if (at < 0) return 0;

            int eq = at + "semente".Length;
            if (eq >= url.Length || url[eq] != '=') return ValidationSeed;

            int end = url.IndexOf('&', eq);
            string value = end < 0 ? url.Substring(eq + 1) : url.Substring(eq + 1, end - eq - 1);
            return int.TryParse(value, out n) && n > 0 ? n : ValidationSeed;
        }
    }
}
