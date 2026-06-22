using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Rotating shimmer ring when a star cell is placed.</summary>
    public class PlaceGlowEffect : MonoBehaviour
    {
        public const string PoolKey = "placeglow";
        private Image _ring;
        private Image _sweep;
        private RectTransform _rt;

        private void Ensure()
        {
            if (_ring != null) return;
            _rt = (RectTransform)transform;
            _ring = GetComponent<Image>();
            _ring.raycastTarget = false;

            var sweepGo = new GameObject("Sweep", typeof(RectTransform), typeof(Image));
            var sweepRt = (RectTransform)sweepGo.transform;
            sweepRt.SetParent(_rt, false);
            sweepRt.anchorMin = sweepRt.anchorMax = new Vector2(0.5f, 0.5f);
            sweepRt.sizeDelta = _rt.sizeDelta * 0.55f;
            _sweep = sweepGo.GetComponent<Image>();
            _sweep.raycastTarget = false;
        }

        public void Play(float size, Color color)
        {
            Ensure();
            _rt.sizeDelta = new Vector2(size, size);
            _ring.sprite = SpriteFactory.RadialGlow(64);
            _ring.type = Image.Type.Simple;
            _sweep.sprite = SpriteFactory.RadialGlow(48);
            _sweep.type = Image.Type.Simple;
            Color ring = ColorUtil.Lighten(color, 0.35f);
            ring.a = 0.55f;
            Color sweep = Color.white;
            sweep.a = 0.7f;
            _ring.color = ring;
            _sweep.color = sweep;
            _rt.localScale = Vector3.one * 0.6f;
            _rt.localRotation = Quaternion.identity;
            StopAllCoroutines();
            StartCoroutine(Run(ring, sweep));
        }

        private IEnumerator Run(Color ringBase, Color sweepBase)
        {
            float dur = 0.38f;
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = t / dur;
                float pulse = 1f + 0.12f * Mathf.Sin(k * 18f);
                _rt.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.25f, Ease.OutCubic(k)) * pulse;
                _rt.localRotation = Quaternion.Euler(0f, 0f, k * 140f);
                _sweep.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -k * 220f);
                var rc = ringBase; rc.a = ringBase.a * (1f - k);
                var sc = sweepBase; sc.a = sweepBase.a * (1f - k * k);
                _ring.color = rc;
                _sweep.color = sc;
                yield return null;
            }
            Services.Pool?.Return(PoolKey, gameObject);
        }
    }
}
