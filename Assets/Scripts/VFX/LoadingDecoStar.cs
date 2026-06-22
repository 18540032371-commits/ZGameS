using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Loading-screen deco star: breathe scale, slow spin, looping sweep highlight.</summary>
    public class LoadingDecoStar : MonoBehaviour
    {
        private RectTransform _rt;
        private RectTransform _starRt;
        private Image _glow;
        private Image _sweep;
        private float _phase;
        private float _rotSpeed;
        private float _breatheSpeed;
        private float _baseScale;

        public void Init(Sprite sprite, float baseScale = 1f)
        {
            _rt = (RectTransform)transform;
            _baseScale = baseScale;
            _phase = Random.Range(0f, Mathf.PI * 2f);
            _rotSpeed = Random.Range(14f, 24f) * (Random.value < 0.5f ? -1f : 1f);
            _breatheSpeed = Random.Range(1.5f, 2.3f);

            var glowRt = UIFactory.Rect("Glow", _rt, _rt.sizeDelta * 1.2f, Vector2.zero);
            _glow = glowRt.gameObject.AddComponent<Image>();
            _glow.sprite = SpriteFactory.RadialGlow(64);
            _glow.color = new Color(1f, 1f, 1f, 0.18f);
            _glow.raycastTarget = false;

            _starRt = UIFactory.Rect("Star", _rt, _rt.sizeDelta, Vector2.zero);
            var star = _starRt.gameObject.AddComponent<Image>();
            star.sprite = sprite != null ? sprite : SpriteFactory.Star(48, Color.white);
            star.color = Color.white;
            star.raycastTarget = false;

            var sweepRt = UIFactory.Rect("Sweep", _rt, _rt.sizeDelta * 0.52f, Vector2.zero);
            _sweep = sweepRt.gameObject.AddComponent<Image>();
            _sweep.sprite = SpriteFactory.RadialGlow(48);
            _sweep.color = new Color(1f, 1f, 1f, 0.5f);
            _sweep.raycastTarget = false;
        }

        private void Update()
        {
            _phase += Time.unscaledDeltaTime;
            float breathe = 1f + 0.09f * Mathf.Sin(_phase * _breatheSpeed);
            _rt.localScale = Vector3.one * (_baseScale * breathe);

            float rot = _phase * _rotSpeed;
            if (_starRt != null)
                _starRt.localRotation = Quaternion.Euler(0f, 0f, rot);

            if (_sweep != null)
            {
                _sweep.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -rot * 2.1f);
                var sc = _sweep.color;
                sc.a = 0.28f + 0.42f * (0.5f + 0.5f * Mathf.Sin(_phase * 2.4f + 0.6f));
                _sweep.color = sc;
            }

            if (_glow != null)
            {
                var gc = _glow.color;
                gc.a = 0.12f + 0.14f * (0.5f + 0.5f * Mathf.Sin(_phase * _breatheSpeed * 1.15f));
                _glow.color = gc;
                _glow.rectTransform.localScale = Vector3.one * (0.94f + 0.08f * Mathf.Sin(_phase * _breatheSpeed));
            }
        }
    }
}
