using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    public class LoadingScreen : UIScreen
    {
        public const float MinDuration = 1f;

        private Image _fill;
        private float _barWidth = 650f;

        protected override void Build()
        {
            UIFactory.Text("Title", Root, StringKeys.Title, 84f, Palette.White, new Vector2(0, 260), new Vector2(1000, 120), bold: true);
            UIFactory.Text("Tagline", Root, StringKeys.Tagline, 30f, Palette.AccentGold, new Vector2(0, 170), new Vector2(900, 60));

            // deco stars — star-N sprites with breathe / spin / sweep
            float[] xs = { -240, 0, 240 };
            var stars = Services.StarSprites;
            for (int i = 0; i < 3; i++)
            {
                var rt = UIFactory.Rect("Deco" + i, Root, new Vector2(70, 70), new Vector2(xs[i], 20));
                var deco = rt.gameObject.AddComponent<LoadingDecoStar>();
                Sprite sprite = stars != null ? stars.GetRandom() : null;
                deco.Init(sprite);
            }

            var bg = UIFactory.Rect("BarBg", Root, new Vector2(_barWidth, 16), new Vector2(0, -360));
            var bgImg = bg.gameObject.AddComponent<Image>();
            bgImg.sprite = SpriteFactory.RoundedRect(8); bgImg.type = Image.Type.Sliced;
            bgImg.color = Palette.ButtonSecondary;

            var fillRt = UIFactory.Rect("BarFill", bg, Vector2.zero, Vector2.zero);
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(0f, 1f);
            fillRt.pivot = new Vector2(0f, 0.5f);
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            _fill = fillRt.gameObject.AddComponent<Image>();
            _fill.sprite = SpriteFactory.RoundedRect(8); _fill.type = Image.Type.Sliced;
            _fill.color = Palette.ButtonPrimary;

            int tip = Random.Range(0, StringKeys.Tips.Length);
            UIFactory.Text("Tip", Root, StringKeys.Tips[tip], 22f, new Color(1, 1, 1, 0.5f), new Vector2(0, -460), new Vector2(900, 60));
        }

        public IEnumerator RunFill(float dur)
        {
            dur = Mathf.Max(dur, MinDuration);
            var rt = _fill.rectTransform;
            float end = Time.unscaledTime + dur;
            while (Time.unscaledTime < end)
            {
                float k = 1f - (end - Time.unscaledTime) / dur;
                rt.offsetMax = new Vector2(_barWidth * Mathf.Clamp01(k), 0f);
                yield return null;
            }
            rt.offsetMax = new Vector2(_barWidth, 0f);
        }
    }
}
