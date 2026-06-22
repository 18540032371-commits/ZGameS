using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Scrolls the starfield + nebula and fires the occasional shooting star (doc V13/V16).</summary>
    public class BackgroundScroll : MonoBehaviour
    {
        private RawImage _starfield;
        private RectTransform _shootParent;
        private float _scrollSpeed = 0.012f;
        private float _nextShoot;

        public void Init(RawImage starfield, RectTransform shootParent)
        {
            _starfield = starfield;
            _shootParent = shootParent;
            _nextShoot = Time.unscaledTime + Random.Range(8f, 15f);
        }

        private void Update()
        {
            if (_starfield != null)
            {
                var uv = _starfield.uvRect;
                uv.y += _scrollSpeed * Time.unscaledDeltaTime;
                _starfield.uvRect = uv;
            }

            if (_shootParent != null && Time.unscaledTime >= _nextShoot)
            {
                _nextShoot = Time.unscaledTime + Random.Range(8f, 15f);
                StartCoroutine(ShootingStar());
            }
        }

        private IEnumerator ShootingStar()
        {
            var go = new GameObject("ShootingStar", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(_shootParent, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(36, 36);
            var img = go.GetComponent<Image>();
            img.sprite = SpriteFactory.Star(24, Color.white);
            img.raycastTarget = false;

            Vector2 size = _shootParent.rect.size;
            Vector2 start = new Vector2(Random.Range(-size.x * 0.4f, 0f), size.y * 0.5f);
            Vector2 end = start + new Vector2(size.x * 0.8f, -size.y * 0.7f);
            float t = 0f, dur = 0.8f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = t / dur;
                rt.anchoredPosition = Vector2.Lerp(start, end, Ease.OutCubic(k));
                var c = img.color; c.a = Mathf.Sin(k * Mathf.PI); img.color = c;
                yield return null;
            }
            Destroy(go);
        }
    }
}
