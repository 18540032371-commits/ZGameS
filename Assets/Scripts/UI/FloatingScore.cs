using System.Collections;
using TMPro;
using UnityEngine;

namespace BlockStars
{
    /// <summary>Pooled floating "+score" popup (doc V7): scale bounce, rise, fade.</summary>
    public class FloatingScore : MonoBehaviour
    {
        public const string PoolKey = "floating";
        private TextMeshProUGUI _tmp;
        private RectTransform _rt;

        private void Ensure()
        {
            if (_tmp == null)
            {
                _rt = (RectTransform)transform;
                _tmp = GetComponent<TextMeshProUGUI>();
            }
        }

        public void Play(Vector3 worldPos, string text, Color color)
        {
            Ensure();
            transform.position = worldPos;
            _tmp.text = text;
            _tmp.color = color;
            StopAllCoroutines();
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            Vector2 start = _rt.anchoredPosition;
            yield return Ease.Scale(_rt, Vector3.one * 0.5f, Vector3.one * 1.3f, 0.18f, Ease.OutBack);
            StartCoroutine(Ease.Scale(_rt, Vector3.one * 1.3f, Vector3.one, 0.12f, Ease.OutCubic));

            float t = 0f, dur = 0.8f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = t / dur;
                _rt.anchoredPosition = start + new Vector2(0f, 60f * Ease.OutCubic(k));
                var c = _tmp.color;
                c.a = k < 0.4f ? 1f : 1f - (k - 0.4f) / 0.6f;
                _tmp.color = c;
                yield return null;
            }
            Services.Pool?.Return(PoolKey, gameObject);
        }
    }
}
