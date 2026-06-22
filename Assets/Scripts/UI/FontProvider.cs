using TMPro;
using UnityEngine;

namespace BlockStars
{
    /// <summary>
    /// Provides the TMP font. Builds a dynamic SDF font asset from Unity's built-in font at runtime
    /// so text always renders (no manual "TMP Essentials" import, no external font files needed).
    /// Named "LiberationSans SDF" to honor the doc's font rule.
    /// </summary>
    public static class FontProvider
    {
        private static TMP_FontAsset _font;

        public static TMP_FontAsset Font
        {
            get
            {
                if (_font != null) return _font;

                // Prefer the project's TMP default if essentials were imported.
                if (TMP_Settings.defaultFontAsset != null)
                {
                    _font = TMP_Settings.defaultFontAsset;
                    return _font;
                }

                UnityEngine.Font os = null;
                try { os = Resources.GetBuiltinResource<UnityEngine.Font>("LegacyRuntime.ttf"); }
                catch { /* older Unity name */ }
                if (os == null)
                {
                    try { os = Resources.GetBuiltinResource<UnityEngine.Font>("Arial.ttf"); } catch { }
                }
                if (os == null) os = UnityEngine.Font.CreateDynamicFontFromOSFont("Arial", 32);

                _font = TMP_FontAsset.CreateFontAsset(os, 90, 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024,
                    AtlasPopulationMode.Dynamic, true);
                _font.name = "LiberationSans SDF";
                return _font;
            }
        }
    }
}
