using UnityEngine;

namespace BlockStars
{
    public static class ColorUtil
    {
        /// <summary>Parse a "#RRGGBB" or "RRGGBB" hex string (optionally with alpha) to a Color.</summary>
        public static Color Hex(string hex, float alpha = 1f)
        {
            hex = hex.Replace("#", "");
            byte r = (byte)System.Convert.ToInt32(hex.Substring(0, 2), 16);
            byte g = (byte)System.Convert.ToInt32(hex.Substring(2, 2), 16);
            byte b = (byte)System.Convert.ToInt32(hex.Substring(4, 2), 16);
            float a = alpha;
            if (hex.Length >= 8) a = System.Convert.ToInt32(hex.Substring(6, 2), 16) / 255f;
            return new Color(r / 255f, g / 255f, b / 255f, a);
        }

        /// <summary>HSL → RGB. h in degrees [0,360), s,l in [0,1].</summary>
        public static Color FromHsl(float h, float s, float l, float a = 1f)
        {
            h = Mathf.Repeat(h, 360f) / 360f;
            float r, g, b;
            if (s <= 0f) { r = g = b = l; }
            else
            {
                float q = l < 0.5f ? l * (1f + s) : l + s - l * s;
                float p = 2f * l - q;
                r = HueToRgb(p, q, h + 1f / 3f);
                g = HueToRgb(p, q, h);
                b = HueToRgb(p, q, h - 1f / 3f);
            }
            return new Color(r, g, b, a);
        }

        private static float HueToRgb(float p, float q, float t)
        {
            if (t < 0f) t += 1f;
            if (t > 1f) t -= 1f;
            if (t < 1f / 6f) return p + (q - p) * 6f * t;
            if (t < 1f / 2f) return q;
            if (t < 2f / 3f) return p + (q - p) * (2f / 3f - t) * 6f;
            return p;
        }

        public static Color Lighten(Color c, float amount)
        {
            return new Color(
                Mathf.Clamp01(c.r + amount),
                Mathf.Clamp01(c.g + amount),
                Mathf.Clamp01(c.b + amount), c.a);
        }
    }
}
