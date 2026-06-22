using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>A single pooled sparkle particle that flies outward and fades (doc V3).</summary>
    public class StarPopEffect : MonoBehaviour
    {
        private Image _img;
        private RectTransform _rt;
        private const string PoolKey = "starpop";

        private void Ensure()
        {
            if (_img == null)
            {
                _rt = (RectTransform)transform;
                _img = GetComponent<Image>();
            }
        }

        public void Play(Vector2 dir, Color color, float distance, float dur, float starSize = 16f, float spin = 180f, float gravity = 40f, Sprite sprite = null)
        {
            Ensure();
            _rt.sizeDelta = new Vector2(starSize, starSize);
            if (sprite != null)
            {
                _img.sprite = sprite;
                _img.color = Color.white;
            }
            else
            {
                _img.sprite = SpriteFactory.Star(Mathf.RoundToInt(Mathf.Clamp(starSize, 8f, 32f)), color);
                _img.color = Color.white;
            }
            StopAllCoroutines();
            StartCoroutine(Run(dir, distance, dur, spin, gravity));
        }

        private IEnumerator Run(Vector2 dir, float distance, float dur, float spin, float gravity)
        {
            Vector2 start = _rt.anchoredPosition;
            Vector2 end = start + dir * distance;
            float t = 0f;
            float baseScale = _rt.localScale.x <= 0f ? 1f : 1f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / dur);
                // arc outward then drift down slightly (cosmic drift)
                Vector2 p = Vector2.LerpUnclamped(start, end, Ease.OutCubic(k));
                p.y -= gravity * k * k;
                _rt.anchoredPosition = p;
                // twinkle: shrink with an overlaid sparkle pulse
                float shrink = Mathf.Lerp(1.2f, 0.1f, k);
                float twinkle = 1f + 0.25f * Mathf.Sin(k * 28f);
                _rt.localScale = Vector3.one * shrink * twinkle;
                _rt.localRotation = Quaternion.Euler(0, 0, spin * dur * Ease.OutCubic(k));
                var c = _img.color; c.a = 1f - k * k; _img.color = c;
                yield return null;
            }
            _rt.localRotation = Quaternion.identity;
            Services.Pool?.Return(PoolKey, gameObject);
        }
    }
}
