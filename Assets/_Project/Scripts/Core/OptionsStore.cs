using System;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>Velocidade do texto da caixa de diálogo; Instantâneo mostra a fala inteira de uma vez (acessibilidade).</summary>
    public enum TextSpeed
    {
        Slow,
        Normal,
        Instant
    }

    /// <summary>Opções do jogador, guardadas no aparelho junto com o progresso.</summary>
    [Serializable]
    public class GameOptions
    {
        public const int VolumeSteps = 10;

        /// <summary>Volume dos sons, de 0 a <see cref="VolumeSteps"/>.</summary>
        public int volume = 7;
        /// <summary>Volume da trilha, de 0 a <see cref="VolumeSteps"/> (ADR-0054); multiplica o volume geral.</summary>
        public int music = 5;
        public TextSpeed textSpeed = TextSpeed.Normal;
        /// <summary>Desliga pulinhos, tremidas e contagens animadas.</summary>
        public bool reduceMotion;
        /// <summary>Pula a daily no início do dia (ADR-0036).</summary>
        public bool skipDaily;
        /// <summary>Língua dos textos (ADR-0078); só pt-BR por enquanto.</summary>
        public string language = "pt-BR";

        public float Volume01 => Mathf.Clamp(volume, 0, VolumeSteps) / (float)VolumeSteps;

        public float Music01 => Mathf.Clamp(music, 0, VolumeSteps) / (float)VolumeSteps;

        /// <summary>Letras por segundo na caixa de diálogo; 0 = texto inteiro na hora.</summary>
        public float CharsPerSecond => textSpeed == TextSpeed.Slow ? 30f : textSpeed == TextSpeed.Normal ? 60f : 0f;
    }

    /// <summary>Lê, aplica e grava as opções (chave <c>options</c>).</summary>
    public static class OptionsStore
    {
        public const string Key = "options";

        static GameOptions current;

        public static GameOptions Current => current ?? (current = Load(Storage.Current));

        public static GameOptions Load(IStorage storage)
        {
            string json = storage.Read(Key);
            if (string.IsNullOrEmpty(json)) return new GameOptions();

            try
            {
                return JsonUtility.FromJson<GameOptions>(json) ?? new GameOptions();
            }
            catch (ArgumentException)
            {
                return new GameOptions();
            }
        }

        public static void Save()
        {
            Storage.Current.Write(Key, JsonUtility.ToJson(Current));
            Apply();
        }

        /// <summary>Aplica o que vale para o jogo inteiro: volume e daily.</summary>
        public static void Apply()
        {
            AudioListener.volume = Current.Volume01;
            MusicPlayer.ApplyVolume();
            GameSession.SkipDaily = Current.skipDaily;
        }

        /// <summary>Esquece as opções carregadas (testes e "apagar dados").</summary>
        public static void Reset() => current = null;

        /// <summary>Instala a língua salva antes da primeira cena montar as telas (ADR-0078).</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void BootLanguage()
        {
            try { Texts.Use(Current.language); }
            catch (Exception e) { Debug.LogWarning("[KanbanFactory] Língua salva não aplicada: " + e.Message); }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() => Apply();
    }
}
