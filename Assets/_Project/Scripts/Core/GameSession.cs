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

        /// <summary>O quadro joga o contrato aceito no escritório (ADR-0043); o fim volta para o escritório.</summary>
        public static bool OfficeRun;

        /// <summary>O jogador pediu para pular as dailies (ADR-0036); vale até fechar o jogo.</summary>
        public static bool SkipDaily;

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
        }
    }
}
