using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>Trilha por tela (ADR-0054).</summary>
    public enum Track
    {
        None,
        Menu,
        Office,
        Board,
        Tension,
        /// <summary>Quadro com o WIP no limite (ADR-0106, etapa 7): a trilha do quadro com mais pulso.</summary>
        Busy,
        /// <summary>Entrega ao cliente concluída (ADR-0106, etapa 7): tom maior e arpejo, depois do jingle.</summary>
        Delivery
    }

    public enum Voice
    {
        Pad,
        Bass,
        Lead,
        Kick,
        Snare,
        Hat
    }

    /// <summary>Uma nota da trilha: começo e duração em passos de semicolcheia, altura MIDI e volume.</summary>
    public struct Note
    {
        public Voice Voice;
        public int Step;
        public int Length;
        public int Midi;
        public float Velocity;
    }

    /// <summary>Receita de uma trilha: andamento, tom, progressão e quanto cada instrumento toca.</summary>
    public class TrackDef
    {
        public Track Track;
        public int Bpm;
        /// <summary>Tônica em MIDI (60 = dó central).</summary>
        public int Root;
        public bool Minor;
        /// <summary>Graus da escala (0 a 6) de cada acorde; cada acorde dura <see cref="BarsPerChord"/> compassos.</summary>
        public int[] Progression;
        public int BarsPerChord = 2;
        /// <summary>Chance de nota da melodia em cada colcheia, de 0 a 1.</summary>
        public float LeadDensity;
        public bool LeadArpeggio;
        /// <summary>Baixo em colcheias (tensão) em vez de semínimas.</summary>
        public bool DrivingBass;
        public bool FourOnTheFloor;
        public bool Snare;
        /// <summary>Chimbal: 0 nenhum, 4 por compasso, 8 ou 16.</summary>
        public int HatsPerBar;
        public int Seed;
    }

    /// <summary>
    /// Compositor da trilha original (ADR-0054): tudo é gerado por regra, com semente fixa, sem amostra de
    /// terceiros. Separado da Unity para ser testado: a mesma receita sempre dá as mesmas notas.
    /// </summary>
    public static class MusicComposer
    {
        public const int StepsPerBar = 16, Bars = 8;
        public const int LoopSteps = StepsPerBar * Bars;

        static readonly int[] MajorScale = { 0, 2, 4, 5, 7, 9, 11 };
        static readonly int[] MinorScale = { 0, 2, 3, 5, 7, 8, 10 };

        public static TrackDef Def(Track t)
        {
            switch (t)
            {
                case Track.Menu:
                    return new TrackDef { Track = t, Bpm = 84, Root = 60, Progression = new[] { 0, 5, 3, 4 }, LeadDensity = 0.35f, HatsPerBar = 4, Seed = 11 };
                case Track.Office:
                    return new TrackDef { Track = t, Bpm = 96, Root = 65, Progression = new[] { 0, 2, 5, 3 }, LeadDensity = 0.5f, HatsPerBar = 8, Snare = true, Seed = 23 };
                case Track.Board:
                    return new TrackDef { Track = t, Bpm = 108, Root = 57, Minor = true, Progression = new[] { 0, 5, 2, 6 }, LeadDensity = 0.45f, HatsPerBar = 8, Snare = true, Seed = 37 };
                case Track.Busy:
                    return new TrackDef { Track = t, Bpm = 116, Root = 57, Minor = true, Progression = new[] { 0, 5, 2, 6 }, LeadDensity = 0.6f, DrivingBass = true, HatsPerBar = 16, Snare = true, Seed = 37 };
                case Track.Delivery:
                    return new TrackDef { Track = t, Bpm = 104, Root = 62, Progression = new[] { 0, 3, 4, 0 }, LeadDensity = 0.55f, LeadArpeggio = true, HatsPerBar = 8, Snare = true, Seed = 53 };
                case Track.Tension:
                    return new TrackDef
                    {
                        Track = t, Bpm = 128, Root = 57, Minor = true, Progression = new[] { 0, 6, 5, 4 }, BarsPerChord = 2, LeadDensity = 0.8f, LeadArpeggio = true,
                        DrivingBass = true, FourOnTheFloor = true, Snare = true, HatsPerBar = 16, Seed = 41
                    };
                default: return null;
            }
        }

        /// <summary>Trilha do quadro (ADR-0106, etapa 7): prazo apertado manda; senão, WIP no limite pede a de mais pulso.</summary>
        public static Track BoardTrack(bool tense, bool wipPressure) => tense ? Track.Tension : wipPressure ? Track.Busy : Track.Board;

        public static int[] Scale(TrackDef d) => d.Minor ? MinorScale : MajorScale;

        /// <summary>Tríade do grau (fundamental, terça e quinta da escala), em MIDI a partir da tônica.</summary>
        public static int[] Chord(TrackDef d, int degree)
        {
            var s = Scale(d);
            int At(int k) => d.Root + s[k % 7] + 12 * (k / 7);
            return new[] { At(degree), At(degree + 2), At(degree + 4) };
        }

        public static float SecondsPerStep(TrackDef d) => 60f / d.Bpm / 4f;

        public static float LoopSeconds(TrackDef d) => SecondsPerStep(d) * LoopSteps;

        /// <summary>As notas de um loop de 8 compassos.</summary>
        public static List<Note> Compose(TrackDef d)
        {
            var notes = new List<Note>();
            var rng = new System.Random(d.Seed);
            for (int bar = 0; bar < Bars; bar++)
            {
                int degree = d.Progression[(bar / d.BarsPerChord) % d.Progression.Length];
                var chord = Chord(d, degree);
                int start = bar * StepsPerBar;
                AddPad(notes, chord, start);
                AddBass(notes, d, chord[0], start);
                AddDrums(notes, d, start);
                AddLead(notes, d, chord, start, bar, rng);
            }
            return notes;
        }

        static void AddPad(List<Note> notes, int[] chord, int start)
        {
            foreach (int m in chord) notes.Add(new Note { Voice = Voice.Pad, Step = start, Length = StepsPerBar, Midi = m, Velocity = 0.09f });
        }

        static void AddBass(List<Note> notes, TrackDef d, int root, int start)
        {
            int low = root - 24;
            int every = d.DrivingBass ? 2 : 4;
            for (int s = 0; s < StepsPerBar; s += every)
            {
                // Oitava acima no contratempo: o baixo anda sem sair do acorde.
                int midi = (s / every) % 4 == 3 ? low + 12 : low;
                notes.Add(new Note { Voice = Voice.Bass, Step = start + s, Length = every, Midi = midi, Velocity = 0.26f });
            }
        }

        static void AddDrums(List<Note> notes, TrackDef d, int start)
        {
            int kickEvery = d.FourOnTheFloor ? 4 : 8;
            for (int s = 0; s < StepsPerBar; s += kickEvery) notes.Add(new Note { Voice = Voice.Kick, Step = start + s, Length = 2, Velocity = 0.5f });
            if (d.Snare)
                for (int s = 4; s < StepsPerBar; s += 8) notes.Add(new Note { Voice = Voice.Snare, Step = start + s, Length = 2, Velocity = 0.22f });
            if (d.HatsPerBar > 0)
            {
                int every = StepsPerBar / d.HatsPerBar;
                for (int s = 0; s < StepsPerBar; s += every)
                    notes.Add(new Note { Voice = Voice.Hat, Step = start + s, Length = 1, Velocity = s % 4 == 0 ? 0.09f : 0.06f });
            }
        }

        /// <summary>
        /// Melodia em colcheias: nota do acorde no tempo forte, nota da escala vizinha no resto. O último compasso
        /// volta para a tônica, para o loop fechar sem emenda aparente.
        /// </summary>
        static void AddLead(List<Note> notes, TrackDef d, int[] chord, int start, int bar, System.Random rng)
        {
            var scale = Scale(d);
            int octave = 12;
            for (int s = 0; s < StepsPerBar; s += 2)
            {
                bool last = bar == Bars - 1 && s >= StepsPerBar - 4;
                if (!last && rng.NextDouble() > d.LeadDensity) continue;

                int midi;
                if (last) midi = d.Root + octave;
                else if (d.LeadArpeggio) midi = chord[(s / 2) % 3] + octave;
                else if (s % 4 == 0) midi = chord[rng.Next(3)] + octave;
                else midi = d.Root + octave + scale[rng.Next(7)];
                int length = last ? 4 : rng.NextDouble() < 0.3 ? 4 : 2;
                notes.Add(new Note { Voice = Voice.Lead, Step = start + s, Length = length, Midi = midi, Velocity = 0.13f });
                if (last) break;
            }
        }

        public static float Hz(int midi) => 440f * Mathf.Pow(2f, (midi - 69) / 12f);

        /// <summary>Soma a nota no buffer. O que passa do fim volta para o começo: o loop não estala.</summary>
        public static void Render(float[] buffer, Note n, TrackDef d, int rate, System.Random noise)
        {
            int perStep = Mathf.RoundToInt(SecondsPerStep(d) * rate);
            int begin = n.Step * perStep;
            int length = n.Length * perStep + Release(n.Voice, rate);
            float hz = Hz(n.Midi);
            for (int i = 0; i < length; i++)
            {
                float t = (float)i / rate;
                float v = Sample(n.Voice, hz, t, (float)n.Length * perStep / rate, noise) * n.Velocity;
                int k = (begin + i) % buffer.Length;
                buffer[k] += v;
            }
        }

        static int Release(Voice v, int rate) => v == Voice.Pad ? rate / 4 : v == Voice.Lead ? rate / 10 : rate / 50;

        static float Sample(Voice v, float hz, float t, float held, System.Random noise)
        {
            switch (v)
            {
                case Voice.Pad:
                    // Triângulo suave com ataque lento: fundo morno.
                    return Triangle(hz, t) * Adsr(t, held, 0.25f, 0.3f);
                case Voice.Bass:
                    return (Triangle(hz, t) * 0.7f + Pulse(hz, t, 0.5f) * 0.3f) * Adsr(t, held, 0.005f, 0.05f);
                case Voice.Lead:
                    // Pulso de 25% com vibrato leve: timbre de videogame.
                    float vib = 1f + 0.004f * Mathf.Sin(2f * Mathf.PI * 5f * t);
                    return Pulse(hz * vib, t, 0.25f) * Adsr(t, held, 0.01f, 0.08f);
                case Voice.Kick:
                    float f = 110f * Mathf.Exp(-t * 28f) + 45f;
                    return Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t * 14f);
                case Voice.Snare:
                    return ((float)(noise.NextDouble() * 2 - 1) * 0.8f + Mathf.Sin(2f * Mathf.PI * 190f * t) * 0.3f) * Mathf.Exp(-t * 22f);
                default:
                    return (float)(noise.NextDouble() * 2 - 1) * Mathf.Exp(-t * 90f);
            }
        }

        static float Triangle(float hz, float t)
        {
            float p = hz * t % 1f;
            return 4f * Mathf.Abs(p - 0.5f) - 1f;
        }

        static float Pulse(float hz, float t, float duty) => hz * t % 1f < duty ? 1f : -1f;

        /// <summary>Ataque, sustentação enquanto a nota dura e soltura depois.</summary>
        static float Adsr(float t, float held, float attack, float release)
        {
            if (t < attack) return t / attack;
            if (t < held) return 1f - 0.2f * Mathf.Clamp01((t - attack) / Mathf.Max(0.001f, held - attack));
            return 0.8f * Mathf.Clamp01(1f - (t - held) / release);
        }

        /// <summary>Limita o pico sem cortar seco (curva suave perto de ±1).</summary>
        public static void SoftClip(float[] buffer)
        {
            for (int i = 0; i < buffer.Length; i++)
            {
                float x = buffer[i] * 1.2f;
                buffer[i] = x / (1f + Mathf.Abs(x));
            }
        }
    }

    /// <summary>
    /// Toca a trilha em loop e troca com fade entre telas (ADR-0054). Cada loop é gerado uma vez, aos poucos,
    /// numa corrotina, para não travar o navegador; depois fica guardado. No WebGL usa clipe pronto (sem stream).
    /// </summary>
    public class MusicPlayer : MonoBehaviour
    {
        const int Rate = 22050;
        const int NotesPerFrame = 6;
        const float Fade = 1.2f, MaxVolume = 0.45f;

        static MusicPlayer instance;

        readonly Dictionary<Track, AudioClip> clips = new Dictionary<Track, AudioClip>();
        AudioSource a, b;
        Track current = Track.None, wanted = Track.None;
        bool rendering;

        public static MusicPlayer Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("Music");
                    DontDestroyOnLoad(go);
                    instance = go.AddComponent<MusicPlayer>();
                }
                return instance;
            }
        }

        /// <summary>Troca a trilha (None para em silêncio). Pedir a que já toca não faz nada.</summary>
        public static void Play(Track t) => Instance.Want(t);

        public static Track Current => instance == null ? Track.None : instance.current;

        void Awake()
        {
            a = Source();
            b = Source();
        }

        AudioSource Source()
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.loop = true;
            s.playOnAwake = false;
            s.volume = 0;
            return s;
        }

        static float Target => OptionsStore.Current.Music01 * MaxVolume;

        void Want(Track t)
        {
            wanted = t;
            if (t == current) return;
            if (t != Track.None && !clips.ContainsKey(t))
            {
                if (!rendering) StartCoroutine(RenderThenSwitch(t));
                return;
            }
            Switch(t);
        }

        IEnumerator RenderThenSwitch(Track t)
        {
            rendering = true;
            var d = MusicComposer.Def(t);
            var notes = MusicComposer.Compose(d);
            var buffer = new float[Mathf.RoundToInt(MusicComposer.LoopSeconds(d) * Rate)];
            var noise = new System.Random(d.Seed);
            for (int i = 0; i < notes.Count; i++)
            {
                MusicComposer.Render(buffer, notes[i], d, Rate, noise);
                if (i % NotesPerFrame == NotesPerFrame - 1) yield return null;
            }
            MusicComposer.SoftClip(buffer);
            var clip = AudioClip.Create("music-" + t, buffer.Length, 1, Rate, false);
            clip.SetData(buffer, 0);
            clips[t] = clip;
            rendering = false;
            // Enquanto gerava, a tela pode ter pedido outra trilha.
            Want(wanted);
        }

        void Switch(Track t)
        {
            var from = a;
            var to = b;
            a = to;
            b = from;
            current = t;
            if (t != Track.None)
            {
                to.clip = clips[t];
                to.volume = 0;
                to.Play();
            }
            StopAllCoroutinesExceptRender();
            StartCoroutine(Crossfade(from, t == Track.None ? null : to));
        }

        void StopAllCoroutinesExceptRender()
        {
            // O fade anterior é substituído; a geração continua (flag rendering cuida dela).
            if (!rendering) StopAllCoroutines();
        }

        IEnumerator Crossfade(AudioSource from, AudioSource to)
        {
            float start = from.volume;
            for (float t = 0; t < Fade; t += Time.unscaledDeltaTime)
            {
                float k = t / Fade;
                from.volume = start * (1 - k);
                if (to != null) to.volume = Target * k;
                yield return null;
            }
            from.volume = 0;
            from.Stop();
            if (to != null) to.volume = Target;
        }

        /// <summary>Volume novo das opções vale na hora.</summary>
        public static void ApplyVolume()
        {
            if (instance == null || instance.current == Track.None) return;
            instance.a.volume = Target;
        }
    }
}
