using UnityEngine;

namespace BlockStars
{
    public enum Wave { Sine, Triangle, Square, Saw }

    /// <summary>PCM synthesis (doc §8). Builds AudioClips at runtime — zero external audio files.</summary>
    public static partial class SynthAudio
    {
        public const int SampleRate = 44100;

        public static AudioClip Tone(string name, float freq, float dur, Wave wave = Wave.Sine, float vol = 0.5f)
        {
            int n = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                data[i] = Osc(wave, freq, t) * Env(i, n) * vol;
            }
            return Make(name, data);
        }

        public static AudioClip Sweep(string name, float f0, float f1, float dur, Wave wave = Wave.Sine, float vol = 0.5f)
        {
            int n = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[n];
            float phase = 0f;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                float f = Mathf.Lerp(f0, f1, u);
                phase += f / SampleRate;
                data[i] = OscPhase(wave, phase) * Env(i, n) * vol;
            }
            return Make(name, data);
        }

        public static AudioClip NoiseBurst(string name, float dur, float vol = 0.4f, float lp = 0.3f)
        {
            int n = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[n];
            var rng = new System.Random(name.GetHashCode());
            float filt = 0f;
            for (int i = 0; i < n; i++)
            {
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                filt = Mathf.Lerp(filt, white, lp);
                data[i] = filt * Env(i, n) * vol;
            }
            return Make(name, data);
        }

        public static AudioClip Arpeggio(string name, float[] freqs, float perNote, Wave wave = Wave.Triangle, float vol = 0.5f)
        {
            int noteN = Mathf.CeilToInt(SampleRate * perNote);
            var data = new float[noteN * freqs.Length];
            for (int k = 0; k < freqs.Length; k++)
                for (int i = 0; i < noteN; i++)
                {
                    float t = i / (float)SampleRate;
                    data[k * noteN + i] = Osc(wave, freqs[k], t) * Env(i, noteN) * vol;
                }
            return Make(name, data);
        }

        /// <summary>Kalimba-like pluck with harmonic shimmer.</summary>
        public static AudioClip Pluck(string name, float freq, float dur, float vol = 0.45f)
        {
            int n = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                float e = Mathf.Exp(-t * 14f);
                float s = Osc(Wave.Triangle, freq, t) * 0.75f + Osc(Wave.Sine, freq * 2.02f, t) * 0.25f;
                data[i] = s * e * vol;
            }
            return Make(name, data);
        }

        /// <summary>Soft cosmic chime — root + 5th + octave.</summary>
        public static AudioClip Chime(string name, float root, float dur, float vol = 0.42f)
        {
            int n = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[n];
            float[] ratios = { 1f, 1.5f, 2f };
            float[] gains = { 1f, 0.45f, 0.25f };
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                float e = Mathf.Exp(-t * 9f);
                float s = 0f;
                for (int h = 0; h < ratios.Length; h++)
                    s += Osc(Wave.Sine, root * ratios[h], t) * gains[h];
                data[i] = s * e * vol;
            }
            return Make(name, data);
        }

        /// <summary>Two-tone UI blip (attack + resolve).</summary>
        public static AudioClip Blip(string name, float f0, float f1, float dur, float vol = 0.38f)
        {
            int n = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[n];
            int mid = n / 2;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                float f = i < mid ? f0 : f1;
                float e = Env(i, n);
                data[i] = Osc(Wave.Sine, f, t) * e * vol;
            }
            return Make(name, data);
        }

        /// <summary>Layered tone + airy overtone for placement feel.</summary>
        public static AudioClip WarmPlace(string name, float freq, float dur, float vol = 0.48f)
        {
            int n = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                float e = Env(i, n);
                float body = Osc(Wave.Triangle, freq, t) * 0.6f;
                float air = Osc(Wave.Sine, freq * 2.5f, t) * 0.25f;
                float sub = Osc(Wave.Sine, freq * 0.5f, t) * 0.15f;
                data[i] = (body + air + sub) * e * vol;
            }
            return Make(name, data);
        }

        private static float Osc(Wave w, float freq, float t) => OscPhase(w, freq * t);

        private static float OscPhase(Wave w, float phase)
        {
            float p = phase - Mathf.Floor(phase);
            switch (w)
            {
                case Wave.Sine: return Mathf.Sin(p * 2f * Mathf.PI);
                case Wave.Triangle: return 4f * Mathf.Abs(p - 0.5f) - 1f;
                case Wave.Square: return p < 0.5f ? 1f : -1f;
                case Wave.Saw: return 2f * p - 1f;
                default: return 0f;
            }
        }

        private static float Env(int i, int n)
        {
            int atk = Mathf.Max(1, n / 50);
            int rel = Mathf.Max(1, n / 4);
            if (i < atk) return i / (float)atk;
            if (i > n - rel) return (n - i) / (float)rel;
            return 1f;
        }

        private static AudioClip Make(string name, float[] data, bool loop = false)
        {
            var clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
