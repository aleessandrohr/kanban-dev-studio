using System;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>Estado que atravessa as cenas: a fase escolhida no menu e as opções de linha de comando.</summary>
    public static class GameSession
    {
        public const string MenuScene = "01_Menu";
        public const string GameScene = "02_Game";

        public static PhaseConfig SelectedPhase;

        /// <summary>-autoplay: o jogador automático joga a fase (verificação do build).</summary>
        public static bool AutoPlay => HasArg("-autoplay");

        /// <summary>-autoshot &lt;pasta&gt;: salva capturas de tela em momentos-chave e fecha o jogo.</summary>
        public static string AutoShotDir => ArgValue("-autoshot");

        static string[] args;

        static string[] Args => args ?? (args = Environment.GetCommandLineArgs());

        public static bool HasArg(string name) => Array.IndexOf(Args, name) >= 0;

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
        }
    }
}
