using UnityEngine;

namespace BlockStars
{
    /// <summary>Procedural chill BGM — chord pads, walking bass, pentatonic plucks, soft rhythm.</summary>
    public static partial class SynthAudio
    {
        /// <summary>20s seamless loop @ 96 BPM — one 8-bar phrase (keeps clip under 1M samples).</summary>
        public static AudioClip MusicLoop(string name, float dur = 20f, float vol = 0.42f)
        {
            const float bpm = 96f;
            float beat = 60f / bpm;
            const int phraseBeats = 32;
            float phraseDur = phraseBeats * beat;
            int phrases = Mathf.Max(1, Mathf.RoundToInt(dur / phraseDur));
            dur = phrases * phraseDur;
            int n = Mathf.CeilToInt(SampleRate * dur);

            // Cmaj7 → Gmaj7 → Am7 → Fmaj7 (2 bars each)
            float[][] chords =
            {
                new[] { 130.81f, 164.81f, 196f, 246.94f },
                new[] { 98f, 123.47f, 146.83f, 185f },
                new[] { 110f, 130.81f, 164.81f, 196f },
                new[] { 87.31f, 110f, 130.81f, 164.81f }
            };
            float[] bassRoots = { 65.41f, 49f, 55f, 43.65f };
            float[] pent = { 1f, 1.125f, 1.25f, 1.5f, 1.667f };
            int[] melodyA = { 0, 2, 4, 4, 2, 0, 3, 2, 0, 4, 3, 2, 1, 0, 2, 0 };
            int[] melodyB = { 2, 4, 3, 2, 0, 1, 0, 2, 4, 3, 4, 2, 0, 1, 0, 3 };

            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                float beatPhase = t / beat;
                int beatIdx = Mathf.FloorToInt(beatPhase);
                float bf = beatPhase - beatIdx;
                int chordIdx = (beatIdx / 4) % 4;
                int phrase = beatIdx / phraseBeats;
                int[] melody = (phrase % 2 == 0) ? melodyA : melodyB;

                float s = 0f;
                float lfo = 0.85f + 0.15f * Mathf.Sin(t * 0.4f);

                // Warm pad
                foreach (float f in chords[chordIdx])
                    s += Osc(Wave.Sine, f, t) * 0.055f * lfo;

                // Soft bass on beat 1 & 3
                if (bf < 0.12f && beatIdx % 2 == 0)
                {
                    float be = 1f - bf / 0.12f;
                    s += Osc(Wave.Sine, bassRoots[chordIdx], t) * 0.2f * be;
                    s += Osc(Wave.Sine, bassRoots[chordIdx] * 2f, t) * 0.04f * be;
                }

                // Gentle kick
                if (bf < 0.06f && beatIdx % 4 == 0)
                    s += Osc(Wave.Sine, 55f, t) * Mathf.Exp(-bf * beat * 55f) * 0.14f;

                // Hi-hat on 8ths (very soft)
                float eighth = bf * 4f;
                if (eighth - Mathf.Floor(eighth) < 0.04f)
                    s += SoftHat(t, beatIdx) * 0.035f;

                // Pentatonic pluck on off-beats
                if (beatIdx % 2 == 1 && bf < 0.22f)
                {
                    int m = melody[(beatIdx / 2) % melody.Length];
                    float freq = 261.63f * pent[m];
                    float local = bf * beat;
                    float pe = Mathf.Exp(-local * 11f);
                    s += Osc(Wave.Triangle, freq, t) * 0.16f * pe;
                    s += Osc(Wave.Sine, freq * 2.01f, t) * 0.05f * pe;
                }

                // Occasional shimmer arp every 8 bars
                if (beatIdx % 32 == 28 && bf < 0.18f)
                {
                    int step = Mathf.FloorToInt(bf * beat / 0.045f) % 4;
                    float[] arp = { 523.25f, 659.25f, 783.99f, 1046.5f };
                    float local = bf * beat - step * 0.045f;
                    if (local >= 0f)
                        s += Osc(Wave.Sine, arp[step], t) * Mathf.Exp(-local * 16f) * 0.09f;
                }

                // Subtle phrase-end swell
                float phraseT = Mathf.Repeat(t, phraseDur) / phraseDur;
                if (phraseT > 0.92f)
                    s += Osc(Wave.Sine, 130.81f, t) * (phraseT - 0.92f) / 0.08f * 0.03f;

                data[i] = Mathf.Clamp(s, -1f, 1f) * vol;
            }
            return Make(name, data, true);
        }

        private static float SoftHat(float t, int beatIdx)
        {
            float n = Mathf.PerlinNoise(beatIdx * 0.17f, t * 120f) * 2f - 1f;
            return n * Mathf.Exp(-Mathf.Repeat(t * 200f, 1f) * 8f);
        }
    }
}
