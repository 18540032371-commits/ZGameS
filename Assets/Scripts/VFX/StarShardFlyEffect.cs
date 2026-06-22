using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Star shard with fading trail dots that arc toward the score HUD.</summary>
    public class StarShardFlyEffect : MonoBehaviour
    {
        public const string PoolKey = "shardfly";
        public const string TrailPoolKey = "traildot";
        private Image _img;
        private Image _glow;
        private RectTransform _rt;
        private float _trailTimer;
        private Color _trailColor;

        private void Ensure()
        {
            if (_img != null) return;
            _rt = (RectTransform)transform;
            _img = GetComponent<Image>();
            _img.raycastTarget = false;

            var glowGo = new GameObject("Glow", typeof(RectTransform), typeof(Image));
            var glowRt = (RectTransform)glowGo.transform;
            glowRt.SetParent(_rt, false);
            glowRt.anchorMin = Vector2.zero; glowRt.anchorMax = Vector2.one;
            glowRt.offsetMin = new Vector2(-8f, -8f);
            glowRt.offsetMax = new Vector2(8f, 8f);
            _glow = glowGo.GetComponent<Image>();
            _glow.sprite = SpriteFactory.RadialGlow(48);
            _glow.type = Image.Type.Simple;
            _glow.raycastTarget = false;
        }

        public void Play(Vector3 startWorld, Vector3 endWorld, Color color, Sprite sprite, float size = 36f)
        {
            Ensure();
            _trailColor = color;
            _rt.sizeDelta = new Vector2(size, size);
            if (sprite != null) { _img.sprite = sprite; _img.color = Color.white; }
            else
            {
                _img.sprite = SpriteFactory.Star(Mathf.RoundToInt(size), color);
                _img.color = Color.white;
            }
            var gc = ColorUtil.Lighten(color, 0.35f);
            gc.a = 0.55f;
            _glow.color = gc;
            _rt.position = startWorld;
            _rt.localScale = Vector3.one * 1.2f;
            _trailTimer = 0f;
            StopAllCoroutines();
            StartCoroutine(Run(startWorld, endWorld, color));
        }

        private IEnumerator Run(Vector3 start, Vector3 end, Color color)
        {
            Vector3 mid = (start + end) * 0.5f + Vector3.up * Random.Range(120f, 190f);
            float dur = Random.Range(0.52f, 0.72f);
            float spin = Random.Range(-520f, 520f);
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = Ease.InOutCubic(Mathf.Clamp01(t / dur));
                transform.position = QuadBezier(start, mid, end, k);
                _rt.localRotation = Quaternion.Euler(0f, 0f, spin * k);
                float s = Mathf.Lerp(1.25f, 0.55f, k);
                _rt.localScale = Vector3.one * s;
                var c = _img.color; c.a = 1f - k * 0.55f; _img.color = c;
                var g = _glow.color; g.a = 0.55f * (1f - k * 0.7f); _glow.color = g;

                _trailTimer -= Time.unscaledDeltaTime;
                if (_trailTimer <= 0f)
                {
                    _trailTimer = 0.016f;
                    SpawnTrail(transform.position, _trailColor, 1f - k * 0.5f);
                    if (Random.value < 0.45f)
                        SpawnTrail(transform.position, Color.white, (1f - k) * 0.6f);
                }
                yield return null;
            }
            SpawnTrail(end, _trailColor, 0.65f);
            Services.UI?.Game?.NotifyScoreShardArrived();
            Services.Pool?.Return(PoolKey, gameObject);
        }

        private static Vector3 QuadBezier(Vector3 a, Vector3 b, Vector3 c, float t)
        {
            float u = 1f - t;
            return u * u * a + 2f * u * t * b + t * t * c;
        }

        private void SpawnTrail(Vector3 pos, Color color, float alpha)
        {
            var go = Services.Pool?.Get(TrailPoolKey, transform.parent);
            if (go == null) return;
            go.transform.position = pos;
            go.GetComponent<TrailDotEffect>().Play(color, alpha);
        }
    }
}
