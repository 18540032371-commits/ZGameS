using UnityEngine;

namespace BlockStars
{
    public static partial class SpriteFactory
    {
        private static Sprite _white;

        /// <summary>1px white sprite for solid-color UI (panels tinted via Image.color, lines, overlays, bars).</summary>
        public static Sprite White()
        {
            if (_white != null) return _white;
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var px = new Color[16];
            for (int i = 0; i < 16; i++) px[i] = Color.white;
            tex.SetPixels(px);
            _white = Finish(tex, "white");
            return _white;
        }

        /// <summary>9-sliced rounded rectangle with optional border, tintable via Image.color.</summary>
        public static Sprite RoundedRect(int radius = 24, int border = 0, bool hasBorder = false)
        {
            string key = "rr_" + radius + "_" + border + "_" + hasBorder;
            if (Cache.TryGetValue(key, out var s)) return s;
            int pad = radius + border + 2;
            int size = pad * 2 + 4;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    Color c = Color.clear;
                    if (InRoundedRect(x, y, size, size, radius + border))
                    {
                        bool inner = InRoundedRect(x - border, y - border, size - border * 2, size - border * 2, radius);
                        c = (hasBorder && !inner) ? new Color(1f, 1f, 1f, 1f) : Color.white;
                        if (hasBorder && !inner) c = new Color(0.5f, 0.5f, 0.5f, 1f); // border marked darker; tinted at use
                    }
                    px[y * size + x] = c;
                }
            tex.SetPixels(px);
            float b = radius + border;
            return Finish(tex, key, 100f, new Vector4(b, b, b, b));
        }

        /// <summary>Standalone 4-point sparkle star on transparent bg (selector pieces, deco, particles).</summary>
        public static Sprite Star(int size, Color color)
        {
            string key = "star_" + size + "_" + ColorKey(color);
            if (Cache.TryGetValue(key, out var s)) return s;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var px = new Color[size * size];
            float cx = (size - 1) * 0.5f, cy = (size - 1) * 0.5f, half = size * 0.5f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy) / half;
                    float star = StarField(dx, dy, half);
                    float halo = Mathf.Clamp01(1f - dist); halo *= halo;
                    float a = Mathf.Clamp01(star + halo * 0.45f);
                    Color c = Color.Lerp(color, Color.white, Mathf.Clamp01(1f - dist * 4f));
                    c.a = a;
                    px[y * size + x] = c;
                }
            tex.SetPixels(px);
            return Finish(tex, key);
        }

        /// <summary>8-tooth gear icon for settings buttons.</summary>
        public static Sprite Gear(int size, Color color)
        {
            string key = "gear_" + size + "_" + ColorKey(color);
            if (Cache.TryGetValue(key, out var s)) return s;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var px = new Color[size * size];
            float cx = (size - 1) * 0.5f, cy = (size - 1) * 0.5f, half = size * 0.5f;
            const int teeth = 8;
            float outerR = half * 0.88f;
            float innerR = half * 0.68f;
            float holeR = half * 0.28f;
            float aa = Mathf.Max(1f, size * 0.05f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float mod = 0.5f + 0.5f * Mathf.Cos(Mathf.Atan2(dy, dx) * teeth);
                    float gearR = Mathf.Lerp(innerR, outerR, mod);

                    float a = 0f;
                    if (dist >= holeR && dist <= gearR + aa)
                    {
                        float outerEdge = Mathf.Clamp01((gearR + aa - dist) / aa);
                        float innerEdge = Mathf.Clamp01((dist - holeR) / aa);
                        a = outerEdge * innerEdge;
                    }
                    Color c = color;
                    c.a = a;
                    px[y * size + x] = c;
                }
            }
            tex.SetPixels(px);
            return Finish(tex, key);
        }

        /// <summary>Soft radial glow (white, tintable). Used for nebula, halos, score sparkles.</summary>
        public static Sprite RadialGlow(int size = 128)
        {
            string key = "glow_" + size;
            if (Cache.TryGetValue(key, out var s)) return s;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var px = new Color[size * size];
            float cx = (size - 1) * 0.5f, cy = (size - 1) * 0.5f, half = size * 0.5f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / half;
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a;
                    px[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            tex.SetPixels(px);
            return Finish(tex, key);
        }

        /// <summary>Vertical gradient sprite, top→bottom, stretched as full-screen background.</summary>
        public static Sprite VerticalGradient(Color top, Color bottom, int h = 256)
        {
            string key = "grad_" + ColorKey(top) + "_" + ColorKey(bottom);
            if (Cache.TryGetValue(key, out var s)) return s;
            var tex = new Texture2D(4, h, TextureFormat.RGBA32, false);
            var px = new Color[4 * h];
            for (int y = 0; y < h; y++)
            {
                Color c = Color.Lerp(bottom, top, y / (float)(h - 1));
                for (int x = 0; x < 4; x++) px[y * 4 + x] = c;
            }
            tex.SetPixels(px);
            return Finish(tex, key);
        }

        /// <summary>Tileable twinkling starfield on transparent bg for scrolling background.</summary>
        public static Texture2D Starfield(int size = 256, int seed = 1234)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var px = new Color[size * size];
            for (int i = 0; i < px.Length; i++) px[i] = Color.clear;
            var rng = new System.Random(seed);
            int stars = size * size / 380;
            for (int i = 0; i < stars; i++)
            {
                int x = rng.Next(size), y = rng.Next(size);
                float b = 0.4f + (float)rng.NextDouble() * 0.6f;
                int r = rng.NextDouble() < 0.15 ? 1 : 0;
                for (int oy = -r; oy <= r; oy++)
                    for (int ox = -r; ox <= r; ox++)
                    {
                        int xx = (x + ox + size) % size, yy = (y + oy + size) % size;
                        float fall = (ox == 0 && oy == 0) ? 1f : 0.4f;
                        px[yy * size + xx] = new Color(1f, 1f, 1f, b * fall);
                    }
            }
            tex.SetPixels(px);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            tex.Apply();
            return tex;
        }
    }
}
