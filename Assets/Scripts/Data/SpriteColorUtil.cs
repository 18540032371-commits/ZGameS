using UnityEngine;

namespace BlockStars
{
    /// <summary>Sample dominant colors from UI sprites (editor-baked for non-readable textures).</summary>
    public static class SpriteColorUtil
    {
        public static Color SampleAverage(Sprite sprite)
        {
            if (sprite == null || sprite.texture == null) return Color.white;

#if UNITY_EDITOR
            return SampleAverageEditor(sprite);
#else
            return Color.white;
#endif
        }

#if UNITY_EDITOR
        private static Color SampleAverageEditor(Sprite sprite)
        {
            var path = UnityEditor.AssetDatabase.GetAssetPath(sprite.texture);
            var importer = UnityEditor.AssetImporter.GetAtPath(path) as UnityEditor.TextureImporter;
            if (importer == null) return Color.white;

            bool wasReadable = importer.isReadable;
            if (!wasReadable)
            {
                importer.isReadable = true;
                UnityEditor.AssetDatabase.ImportAsset(path);
            }

            var tex = sprite.texture;
            var rect = sprite.textureRect;
            int x0 = Mathf.FloorToInt(rect.x);
            int y0 = Mathf.FloorToInt(rect.y);
            int w = Mathf.Max(1, Mathf.FloorToInt(rect.width));
            int h = Mathf.Max(1, Mathf.FloorToInt(rect.height));
            var pixels = tex.GetPixels(x0, y0, w, h);

            float r = 0f, g = 0f, b = 0f, weight = 0f;
            foreach (var p in pixels)
            {
                if (p.a <= 0.06f) continue;
                float wgt = p.a;
                r += p.r * wgt;
                g += p.g * wgt;
                b += p.b * wgt;
                weight += wgt;
            }

            if (!wasReadable)
            {
                importer.isReadable = false;
                UnityEditor.AssetDatabase.ImportAsset(path);
            }

            if (weight <= 0f) return Color.white;
            return new Color(r / weight, g / weight, b / weight, 1f);
        }
#endif
    }
}
