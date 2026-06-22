using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Fading dot left behind flying score shards.</summary>
    public class TrailDotEffect : MonoBehaviour
    {
        public const string PoolKey = StarShardFlyEffect.TrailPoolKey;
        private Image _img;
        private RectTransform _rt;

        private void Ensure()
        {
            if (_img != null) return;
            _rt = (RectTransform)transform;
            _img = GetComponent<Image>();
            _img.sprite = SpriteFactory.RadialGlow(32);
            _img.type = Image.Type.Simple;
            _img.raycastTarget = false;
        }

        public void Play(Color color, float alpha)
        {
            Ensure();
            float s = Random.Range(11f, 18f);
            _rt.sizeDelta = new Vector2(s, s);
            color = ColorUtil.Lighten(color, 0.15f);
            color.a = alpha * Random.Range(0.65f, 0.95f);
            _img.color = color;
            _rt.localScale = Vector3.one;
            StopAllCoroutines();
            StartCoroutine(Fade());
        }

        private IEnumerator Fade()
        {
            float dur = 0.38f;
            float t = 0f;
            Color start = _img.color;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = t / dur;
                var c = start; c.a = start.a * (1f - k);
                _img.color = c;
                _rt.localScale = Vector3.one * (1f + k * 0.65f);
                yield return null;
            }
            Services.Pool?.Return(PoolKey, gameObject);
        }
    }
}
