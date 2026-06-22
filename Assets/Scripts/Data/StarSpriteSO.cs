using UnityEngine;

namespace BlockStars
{
    /// <summary>star-1 … star-12 sprites; one index is picked per spawned piece cluster.</summary>
    [CreateAssetMenu(fileName = "StarSprites", menuName = "BlockStars/StarSprites")]
    public class StarSpriteSO : ScriptableObject
    {
        public Sprite[] sprites = new Sprite[12];
        public Color[] particleColors = new Color[12];

        public Sprite Get(int index)
        {
            if (sprites == null || index < 0 || index >= sprites.Length) return null;
            return sprites[index];
        }

        /// <summary>Average tint sampled from the star sprite (used by VFX particles).</summary>
        public Color GetParticleColor(int index, Color fallback = default)
        {
            if (particleColors != null && index >= 0 && index < particleColors.Length && particleColors[index].a > 0f)
                return particleColors[index];
            return fallback.a > 0f ? fallback : Color.white;
        }

        public static int HueToIndex(float hue) => ((Mathf.RoundToInt(hue / 30f) % 12) + 12) % 12;

        public Sprite ForHue(float hue) => Get(HueToIndex(hue));

        public int RandomIndex()
        {
            int n = sprites != null ? sprites.Length : 0;
            return n > 0 ? Random.Range(0, n) : 0;
        }

        public Sprite GetRandom() => Get(RandomIndex());

        public static StarSpriteSO Load()
        {
            var so = Resources.Load<StarSpriteSO>("StarSprites");
#if UNITY_EDITOR
            if (so == null || !so.HasSprites())
                so = LoadFromImages();
            else if (!so.HasParticleColors())
                so.RefreshParticleColors();
#endif
            return so;
        }

        private bool HasSprites()
        {
            if (sprites == null || sprites.Length == 0) return false;
            return sprites[0] != null;
        }

        private bool HasParticleColors()
        {
            if (particleColors == null || particleColors.Length == 0) return false;
            return particleColors[0].a > 0f;
        }

#if UNITY_EDITOR
        private static StarSpriteSO LoadFromImages()
        {
            var so = CreateInstance<StarSpriteSO>();
            so.sprites = new Sprite[12];
            for (int i = 0; i < 12; i++)
            {
                so.sprites[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(
                    $"Assets/Images/star-{i + 1}.png");
            }
            so.RefreshParticleColors();
            return so;
        }

        public void RefreshParticleColors()
        {
            if (sprites == null) return;
            if (particleColors == null || particleColors.Length != sprites.Length)
                particleColors = new Color[sprites.Length];
            for (int i = 0; i < sprites.Length; i++)
                particleColors[i] = SpriteColorUtil.SampleAverage(sprites[i]);
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
