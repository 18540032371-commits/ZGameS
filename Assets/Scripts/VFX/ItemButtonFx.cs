using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Idle glow + rotating sweep for rewarded item buttons (Undo / Shuffle).</summary>
    public class ItemButtonFx : MonoBehaviour
    {
        private RectTransform _rt;
        private Vector3 _baseScale;
        private Image _glow;
        private RectTransform _sweepRt;
        private Image _sweep;
        private float _phase;
        private Coroutine _punch;
        private Color _accent;

        public void Init(Color accent)
        {
            _rt = (RectTransform)transform;
            _baseScale = _rt.localScale;
            _accent = accent;

            var glowRt = UIFactory.Rect("Glow", _rt, _rt.sizeDelta * 1.38f, Vector2.zero);
            glowRt.SetAsFirstSibling();
            _glow = glowRt.gameObject.AddComponent<Image>();
            _glow.sprite = SpriteFactory.RadialGlow(64);
            _glow.raycastTarget = false;
            var gc = ColorUtil.Lighten(accent, 0.15f);
            gc.a = 0.3f;
            _glow.color = gc;

            _sweepRt = UIFactory.Rect("Sweep", _rt, _rt.sizeDelta * 0.58f, Vector2.zero);
            _sweep = _sweepRt.gameObject.AddComponent<Image>();
            _sweep.sprite = SpriteFactory.RadialGlow(48);
            _sweep.color = new Color(1f, 1f, 1f, 0.38f);
            _sweep.raycastTarget = false;

            var btn = GetComponent<Button>();
            if (btn != null)
                btn.onClick.AddListener(Pulse);
        }

        private void Update()
        {
            _phase += Time.unscaledDeltaTime;
            float wave = 0.5f + 0.5f * Mathf.Sin(_phase * 2.1f);
            if (_glow != null)
            {
                _glow.rectTransform.localScale = Vector3.one * (0.9f + 0.1f * wave);
                var c = _glow.color;
                c.a = 0.16f + 0.18f * wave;
                _glow.color = c;
            }
            if (_sweepRt != null)
                _sweepRt.localRotation = Quaternion.Euler(0f, 0f, _phase * 62f);
        }

        public void Pulse()
        {
            if (_punch != null) StopCoroutine(_punch);
            _punch = StartCoroutine(PunchRoutine(1.08f, 0.72f));
        }

        /// <summary>Stronger feedback when the rewarded item actually takes effect.</summary>
        public void PlaySuccess()
        {
            if (_punch != null) StopCoroutine(_punch);
            _punch = StartCoroutine(SuccessRoutine());
        }

        private IEnumerator SuccessRoutine()
        {
            if (_glow != null)
            {
                var gc = _glow.color;
                gc.a = 0.55f;
                _glow.color = gc;
                _glow.rectTransform.localScale = Vector3.one * 1.25f;
            }
            if (_sweep != null)
            {
                var sc = _sweep.color;
                sc.a = 0.85f;
                _sweep.color = sc;
            }
            yield return Ease.Scale(_rt, _rt.localScale, _baseScale * 1.14f, 0.1f, Ease.OutBack);
            yield return Ease.Scale(_rt, _rt.localScale, _baseScale, 0.2f, Ease.OutCubic);
            if (_glow != null)
            {
                var gc = _glow.color;
                gc.a = 0.3f;
                _glow.color = gc;
            }
            if (_sweep != null)
            {
                var sc = _sweep.color;
                sc.a = 0.38f;
                _sweep.color = sc;
            }
            _punch = null;
        }

        private IEnumerator PunchRoutine(float peak, float sweepAlpha)
        {
            if (_sweep != null)
            {
                var sc = _sweep.color;
                sc.a = sweepAlpha;
                _sweep.color = sc;
            }
            yield return Ease.Scale(_rt, _rt.localScale, _baseScale * peak, 0.08f, Ease.OutCubic);
            yield return Ease.Scale(_rt, _rt.localScale, _baseScale, 0.14f, Ease.OutBack);
            if (_sweep != null)
            {
                var sc = _sweep.color;
                sc.a = 0.38f;
                _sweep.color = sc;
            }
            _punch = null;
        }
    }
}
