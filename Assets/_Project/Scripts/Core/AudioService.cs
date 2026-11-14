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
        Click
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
