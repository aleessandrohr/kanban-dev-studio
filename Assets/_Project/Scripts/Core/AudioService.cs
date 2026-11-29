using System;
using System.Collections.Generic;
using UnityEngine;

namespace KanbanFactory.Core
{
    public enum Sfx
    {
        Pick,
        Drop,
        Error,
        Day,
        Event,
        Deliver,
        Hint,
        Win,
        Click,
        // ADR-0054: escritório, dinheiro e equipe.
        Coin,
        Purchase,
        LevelUp,
        Fire,
        Hover,
        Chat,
        Bug,
        Whoosh,
        Lose,
        // ADR-0106, etapa 7: recompensas que acompanham os efeitos da etapa 6.
        Star,
        Milestone,
        Finish
    }

    public interface IAudioService
    {
        void Play(Sfx sfx);
    }

    /// <summary>Sons sintetizados em código (sem arquivos de áudio de terceiros).</summary>
    public class SynthAudioService : MonoBehaviour, IAudioService
    {
        const int Rate = 44100;
        static SynthAudioService instance;

        AudioSource source;
        readonly Dictionary<Sfx, AudioClip> clips = new Dictionary<Sfx, AudioClip>();
        readonly System.Random rng = new System.Random(7);

        public static IAudioService Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("Audio");
                    DontDestroyOnLoad(go);
                    instance = go.AddComponent<SynthAudioService>();
                }
                return instance;
            }
        }

        void Awake()
        {
            // As câmeras são criadas por código (ProjectSetup) sem AudioListener: sem ele a Unity não toca som nenhum.
            // O ouvinte mora no objeto do áudio, que sobrevive à troca de cena.
            if (FindAnyObjectByType<AudioListener>() == null) gameObject.AddComponent<AudioListener>();
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.volume = 0.55f;
            clips[Sfx.Pick] = Make("pick", 0.05f, t => Sine(1250, t) * Env(t, 0.05f, 0.002f) * 0.5f + Noise() * Env(t, 0.015f, 0.001f) * 0.25f);
            clips[Sfx.Click] = Make("click", 0.04f, t => Sine(900, t) * Env(t, 0.04f, 0.002f) * 0.45f);
            clips[Sfx.Drop] = Make("drop", 0.16f, t => (t < 0.06f ? Sine(660, t) : Sine(880, t)) * Env(t, 0.16f, 0.004f) * 0.45f);
            clips[Sfx.Error] = Make("error", 0.24f, t => Square(150 - 40 * t, t) * Env(t, 0.24f, 0.004f) * 0.28f);
            clips[Sfx.Day] = Make("day", 0.2f, t => (Sine(95, t) * 0.8f + Noise() * 0.3f * Env(t, 0.03f, 0.001f)) * Env(t, 0.2f, 0.003f) * 0.6f);
            clips[Sfx.Event] = Make("event", 0.42f, t => (t % 0.21f < 0.1f ? Sine(520, t) : Sine(390, t)) * Env(t % 0.21f, 0.2f, 0.004f) * 0.4f);
            clips[Sfx.Deliver] = Make("deliver", 0.33f, t => Sine(t < 0.1f ? 523 : t < 0.2f ? 659 : 784, t) * Env(t, 0.33f, 0.004f) * 0.42f);
            clips[Sfx.Hint] = Make("hint", 0.28f, t => (Sine(990, t) + 0.3f * Sine(1980, t)) * Env(t, 0.28f, 0.003f) * 0.3f);
            clips[Sfx.Win] = Make("win", 0.9f, t =>
            {
                float[] notes = { 523, 659, 784, 1046, 1318 };
                int i = Mathf.Min(notes.Length - 1, (int)(t / 0.14f));
                return Sine(notes[i], t) * Env(t - i * 0.14f, i == notes.Length - 1 ? 0.34f : 0.14f, 0.004f) * 0.4f;
            });
            BuildOfficeSounds();
            BuildRewardSounds();
        }

        /// <summary>Recompensas (ADR-0106, etapa 7): estrela, marco da empresa e etapa concluída na semana.</summary>
        void BuildRewardSounds()
        {
            // Estrela: sino curto e brilhante, com a oitava por cima.
            clips[Sfx.Star] = Make("star", 0.35f, t => (Sine(1568, t) + 0.4f * Sine(3136, t)) * Env(t, 0.35f, 0.002f) * 0.28f);
            // Marco: acorde maior que abre em três notas e sustenta.
            clips[Sfx.Milestone] = Make("milestone", 0.8f, t =>
            {
                float a = Sine(523, t) * Env(t, 0.8f, 0.004f);
                float b = t > 0.08f ? Sine(659, t) * Env(t - 0.08f, 0.72f, 0.004f) : 0;
                float c = t > 0.16f ? Sine(784, t) * Env(t - 0.16f, 0.64f, 0.004f) : 0;
                return (a + b + c) * 0.18f;
            });
            // Etapa concluída: tique duplo e leve, para não competir com a entrega.
            clips[Sfx.Finish] = Make("finish", 0.14f, t => Pulse(t < 0.05f ? 1046 : 1318, t, 0.25f) * Env(t, 0.14f, 0.002f) * 0.12f);
        }

        /// <summary>Sons do escritório (ADR-0054): moeda, compra, promoção, demissão, hover, fala, bug, painel e derrota.</summary>
        void BuildOfficeSounds()
        {
            // Moeda: duas notas agudas rápidas, como ficha de fliperama.
            clips[Sfx.Coin] = Make("coin", 0.22f, t => Pulse(t < 0.07f ? 988 : 1319, t, 0.5f) * Env(t, 0.22f, 0.002f) * 0.22f);
            // Compra: "ka-tching" com ruído curto e acorde maior.
            clips[Sfx.Purchase] = Make("purchase", 0.3f, t =>
                (Noise() * Env(t, 0.03f, 0.001f) * 0.3f + (Sine(784, t) + Sine(1175, t) * 0.6f) * Env(t - 0.03f, 0.27f, 0.004f) * 0.28f));
            // Promoção: arpejo subindo em quintas, mais longo que a entrega.
            clips[Sfx.LevelUp] = Make("levelup", 0.6f, t =>
            {
                float[] notes = { 392, 523, 659, 784, 1046 };
                int i = Mathf.Min(notes.Length - 1, (int)(t / 0.1f));
                return Pulse(notes[i], t, 0.25f) * Env(t - i * 0.1f, i == notes.Length - 1 ? 0.2f : 0.1f, 0.003f) * 0.2f;
            });
            // Demissão: duas notas graves descendo.
            clips[Sfx.Fire] = Make("fire", 0.4f, t => Triangle(t < 0.18f ? 220 : 147, t) * Env(t, 0.4f, 0.005f) * 0.45f);
            // Hover: tique quase inaudível, para não cansar.
            clips[Sfx.Hover] = Make("hover", 0.03f, t => Sine(1600, t) * Env(t, 0.03f, 0.001f) * 0.12f);
            // Fala no balão: três bipes de "blá-blá".
            clips[Sfx.Chat] = Make("chat", 0.24f, t => Pulse(t % 0.08f < 0.05f ? 620 + 80 * Mathf.Floor(t / 0.08f) : 0, t, 0.5f) * (t % 0.08f < 0.05f ? 1 : 0) * Env(t, 0.24f, 0.002f) * 0.12f);
            // Bug: chiado eletrônico que desce.
            clips[Sfx.Bug] = Make("bug", 0.35f, t => Square(420 - 600 * t, t) * (0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * 30f * t)) * Env(t, 0.35f, 0.003f) * 0.2f);
            // Painel abrindo: sopro curto de ruído.
            clips[Sfx.Whoosh] = Make("whoosh", 0.18f, t => Noise() * Mathf.Sin(Mathf.PI * t / 0.18f) * 0.16f);
            // Projeto sem entregar: três notas menores descendo.
            clips[Sfx.Lose] = Make("lose", 0.8f, t =>
            {
                float[] notes = { 440, 392, 311 };
                int i = Mathf.Min(notes.Length - 1, (int)(t / 0.2f));
                return Triangle(notes[i], t) * Env(t - i * 0.2f, i == notes.Length - 1 ? 0.4f : 0.2f, 0.004f) * 0.38f;
            });
        }

        public void Play(Sfx sfx)
        {
            if (!clips.TryGetValue(sfx, out var clip)) return;
            source.pitch = 1f + (float)(rng.NextDouble() * 0.1 - 0.05);
            source.PlayOneShot(clip);
        }

        static AudioClip Make(string name, float seconds, Func<float, float> wave)
        {
            int n = Mathf.CeilToInt(seconds * Rate);
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(wave((float)i / Rate), -1f, 1f);
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static float Sine(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);
        static float Square(float hz, float t) => Mathf.Sign(Mathf.Sin(2f * Mathf.PI * hz * t));
        static float Pulse(float hz, float t, float duty) => hz <= 0 ? 0 : hz * t % 1f < duty ? 1f : -1f;
        static float Triangle(float hz, float t) => 4f * Mathf.Abs(hz * t % 1f - 0.5f) - 1f;
        static readonly System.Random noise = new System.Random(3);
        static float Noise() => (float)(noise.NextDouble() * 2 - 1);

        /// <summary>Envelope: ataque curto e decaimento até o fim.</summary>
        static float Env(float t, float length, float attack)
        {
            if (t < 0 || t > length) return 0;
            if (t < attack) return t / attack;
            float k = 1f - (t - attack) / (length - attack);
            return k * k;
        }
    }
}
