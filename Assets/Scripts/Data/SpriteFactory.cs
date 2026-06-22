using System.Collections.Generic;
using UnityEngine;

namespace BlockStars
{
    /// <summary>
    /// Procedural Texture2D sprite generation (doc §12). Zero external .png.
    /// Glow/bloom is baked into textures so the look holds without URP post-processing.
    /// All generated sprites are cached.
    /// </summary>
    public static partial class SpriteFactory
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static void ClearCache()
        {
            Cache.Clear();
        }

        private static Sprite Finish(Texture2D tex, string key, float ppu = 100f, Vector4 border = default)
        {
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.Apply();
            var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * 0.5f, ppu,
                0, SpriteMeshType.FullRect, border);
            Cache[key] = sp;
            return sp;
        }

        private static int ColorKey(Color c) => (Mathf.RoundToInt(c.r * 255) << 16) | (Mathf.RoundToInt(c.g * 255) << 8) | Mathf.RoundToInt(c.b * 255);

        /// <summary>Occupied-cell sprite: round glowing star orb + 4-point sparkle + white core + glossy highlight.</summary>
        public static Sprite OccupiedCell(int size, Color color)
        {
            string key = "occ_" + size + "_" + ColorKey(color);
            if (Cache.TryGetValue(key, out var s)) return s;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var px = new Color[size * size];
            float cx = (size - 1) * 0.5f, cy = (size - 1) * 0.5f;
            float half = size * 0.5f;
            float bodyR = half * 0.86f;          // orb radius (leaves a small gap between cells)
            float edge = Mathf.Max(1.2f, size * 0.04f);
            Color body = color; body.a = 1f;
            Color deep = color * 0.55f; deep.a = 1f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    Color outc = Color.clear;

                    if (d <= bodyR + edge)
                    {
                        // radial shading: brighter center, deeper rim — spherical look
                        float rn = Mathf.Clamp01(d / bodyR);
                        Color sphere = Color.Lerp(ColorUtil.Lighten(body, 0.12f), deep, rn * rn);

                        // 4-point sparkle overlay + soft halo
                        float star = StarField(dx, dy, half);
                        float halo = Mathf.Clamp01(1f - rn); halo *= halo;
                        sphere = Color.Lerp(sphere, ColorUtil.Lighten(body, 0.3f), Mathf.Clamp01(star + halo * 0.25f) * 0.85f);

                        // white twinkle core
                        float core = Mathf.Clamp01(1f - rn * 3.2f);
                        sphere = Color.Lerp(sphere, Color.white, core);

                        // top-left glossy highlight
                        float gx = (x - cx * 0.5f), gy = (y - (size - cy * 0.5f));
                        float gloss = Mathf.Clamp01(1f - Mathf.Sqrt(gx * gx + gy * gy) / (bodyR * 0.7f));
                        sphere = ColorUtil.Lighten(sphere, gloss * 0.18f);

                        // antialiased circular edge
                        float a = Mathf.Clamp01((bodyR + edge - d) / edge);
                        sphere.a = a;
                        outc = sphere;
                    }
                    px[y * size + x] = outc;
                }
            }
            tex.SetPixels(px);
            return Finish(tex, key);
        }

        /// <summary>Returns 0..1 intensity for a 4-point sparkle star centered at origin.</summary>
        private static float StarField(float dx, float dy, float half)
        {
            float ax = Mathf.Abs(dx), ay = Mathf.Abs(dy);
            // tapered spikes along the two axes
            float spikeH = Mathf.Clamp01(1f - ay / (half * 0.22f)) * Mathf.Clamp01(1f - ax / half);
            float spikeV = Mathf.Clamp01(1f - ax / (half * 0.22f)) * Mathf.Clamp01(1f - ay / half);
            return Mathf.Clamp01(Mathf.Max(spikeH, spikeV));
        }

        public static bool InRoundedRect(int x, int y, int w, int h, int radius)
        {
            int rx = Mathf.Min(radius, w / 2);
            int ry = Mathf.Min(radius, h / 2);
            // corners
            if (x < rx && y < ry) return (rx - x) * (rx - x) + (ry - y) * (ry - y) <= rx * ry;
            if (x >= w - rx && y < ry) { int ex = x - (w - 1 - rx); return ex * ex + (ry - y) * (ry - y) <= rx * ry; }
            if (x < rx && y >= h - ry) { int ey = y - (h - 1 - ry); return (rx - x) * (rx - x) + ey * ey <= rx * ry; }
            if (x >= w - rx && y >= h - ry) { int ex = x - (w - 1 - rx); int ey = y - (h - 1 - ry); return ex * ex + ey * ey <= rx * ry; }
            return true;
        }
    }
}
