using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>One board cell. API kept Block Blast-compatible: row/col, isOccupied, starColor.</summary>
    public class GridCell : MonoBehaviour
    {
        public int row, col;
        public bool isOccupied;
        public Color starColor = Color.white;
        public int starIndex = -1;

        private Image _bg;
        private Image _highlight;
        private Image _idleGlow;
        private Image _star;
        private RectTransform _starRt;
        private int _pixel;
        private float _glowSize;
        private Color _emptyColor;
        private bool _highlightOn;
        private Color _highlightBase;
        private float _highlightPulse;
        private float _idlePhase;
        private Coroutine _anim;

        public void Setup(int r, int c, int pixel, Color emptyColor, Color lineColor)
        {
            row = r; col = c; _pixel = pixel;
            _glowSize = pixel * 1.35f;
            _emptyColor = emptyColor;

            _bg = GetComponent<Image>();
            _bg.sprite = SpriteFactory.RoundedRect(6, 1, true);
            _bg.type = Image.Type.Sliced;
            _bg.color = emptyColor;

            _highlight = MakeOverlay("Highlight", 0);
            _highlight.sprite = SpriteFactory.RadialGlow(64);
            _highlight.type = Image.Type.Simple;
            _highlight.enabled = false;

            _idleGlow = MakeOverlay("IdleGlow", 1);
            _idleGlow.sprite = SpriteFactory.RadialGlow(48);
            _idleGlow.type = Image.Type.Simple;
            _idleGlow.enabled = false;

            var starGo = new GameObject("Star", typeof(RectTransform), typeof(Image));
            _starRt = starGo.GetComponent<RectTransform>();
            _starRt.SetParent(transform, false);
            _starRt.anchorMin = Vector2.zero; _starRt.anchorMax = Vector2.one;
            _starRt.offsetMin = Vector2.zero; _starRt.offsetMax = Vector2.zero;
            _star = starGo.GetComponent<Image>();
            _star.raycastTarget = false;
            _star.enabled = false;
        }

        private Image MakeOverlay(string name, int sibling)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(transform, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            rt.SetSiblingIndex(sibling);
            var img = go.GetComponent<Image>();
            img.raycastTarget = false;
            return img;
        }

        public RectTransform Rect => (RectTransform)transform;

        public void SetOccupied(Color color, int starIndex, bool animate)
        {
            isOccupied = true;
            starColor = color;
            this.starIndex = starIndex;
            _star.sprite = ResolveStarSprite(starIndex, color);
            _star.color = Color.white;
            _star.enabled = true;
            _idlePhase = Random.Range(0f, Mathf.PI * 2f);
            EnableIdleGlow(true);
            if (animate) PlayPlaceAnimation();
            else _starRt.localScale = Vector3.one;
        }

        private Sprite ResolveStarSprite(int index, Color color)
        {
            var sprite = Services.StarSprites?.Get(index);
            return sprite != null ? sprite : SpriteFactory.OccupiedCell(_pixel, color);
        }

        public void SetEmpty()
        {
            isOccupied = false;
            starIndex = -1;
            _star.enabled = false;
            _starRt.localScale = Vector3.one;
            _starRt.localRotation = Quaternion.identity;
            _star.color = Color.white;
            EnableIdleGlow(false);
        }

        public void SetPlacementHighlight(bool on, Color hintColor)
        {
            _highlightOn = on;
            _highlight.enabled = on;
            _highlightBase = hintColor;
            if (!on) _bg.color = _emptyColor;
        }

        public void SetDim(float factor)
        {
            if (_star != null) _star.color = new Color(factor, factor, factor, 1f);
            if (_idleGlow != null)
            {
                var c = _idleGlow.color;
                c.a *= factor;
                _idleGlow.color = c;
            }
        }

        private void EnableIdleGlow(bool on)
        {
            if (_idleGlow == null) return;
            _idleGlow.enabled = on;
            if (!on) return;
            Color c = Services.StarSprites != null
                ? Services.StarSprites.GetParticleColor(starIndex, starColor)
                : starColor;
            c = ColorUtil.Lighten(c, 0.2f);
            c.a = 0.22f;
            _idleGlow.color = c;
        }

        private void Update()
        {
            if (_highlightOn) PulseHighlight();
            if (isOccupied && _anim == null) PulseIdle();
        }

        private void PulseHighlight()
        {
            _highlightPulse += Time.unscaledDeltaTime * 7f;
            float k = (Mathf.Sin(_highlightPulse) + 1f) * 0.5f;
            var c = _highlightBase;
            c.a = Mathf.Lerp(0.22f, 0.58f, k);
            _highlight.color = c;
            _bg.color = Color.Lerp(_emptyColor, ColorUtil.Lighten(_highlightBase, 0.15f), 0.25f + k * 0.35f);
        }

        private void PulseIdle()
        {
            _idlePhase += Time.unscaledDeltaTime * 2.1f;
            float breathe = 1f + 0.035f * Mathf.Sin(_idlePhase);
            float tilt = Mathf.Sin(_idlePhase * 0.65f) * 2.2f;
            _starRt.localScale = Vector3.one * breathe;
            _starRt.localRotation = Quaternion.Euler(0f, 0f, tilt);

            if (_idleGlow.enabled)
            {
                var c = _idleGlow.color;
                c.a = 0.14f + 0.1f * ((Mathf.Sin(_idlePhase * 1.3f) + 1f) * 0.5f);
                _idleGlow.color = c;
                _idleGlow.rectTransform.localScale = Vector3.one * (0.92f + 0.08f * Mathf.Sin(_idlePhase));
            }
        }

        public void PlayPlaceAnimation()
        {
            Services.Vfx?.PlaceSparkle(_star.transform.position, starIndex, starColor);
            Services.Vfx?.PlaceGlow(_star.transform.position, starIndex, starColor, _glowSize);
            if (_anim != null) StopCoroutine(_anim);
            _anim = StartCoroutine(PlaceRoutine());
        }

        private IEnumerator PlaceRoutine()
        {
            float tilt = Random.Range(-10f, 10f);
            _starRt.localRotation = Quaternion.Euler(0f, 0f, tilt);
            yield return Ease.Scale(_starRt, Vector3.zero, Vector3.one * 1.18f, 0.14f, Ease.OutBack);

            float t = 0f;
            float settle = 0.14f;
            while (t < settle)
            {
                t += Time.unscaledDeltaTime;
                float k = Ease.OutCubic(t / settle);
                float wobble = Mathf.Sin(k * Mathf.PI * 3f) * (1f - k) * 6f;
                _starRt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(tilt, 0f, k) + wobble);
                yield return null;
            }

            yield return Ease.Scale(_starRt, _starRt.localScale, Vector3.one, 0.08f, Ease.OutCubic);
            _starRt.localRotation = Quaternion.identity;
            _anim = null;
        }

        public void PlayClearAnimation()
        {
            EnableIdleGlow(false);
            Services.Vfx?.StarPop(_star.transform.position, starIndex, starColor);
            EventBus.OnCellCleared?.Invoke(row * 100 + col, starColor);
            if (_anim != null) StopCoroutine(_anim);
            _anim = StartCoroutine(ClearRoutine());
        }

        private IEnumerator ClearRoutine()
        {
            yield return Ease.Scale(_starRt, Vector3.one, Vector3.one * 1.3f, 0.1f, Ease.OutCubic);
            yield return Ease.Scale(_starRt, Vector3.one * 1.3f, Vector3.zero, 0.15f, Ease.InCubic);
            SetEmpty();
            _anim = null;
        }

        public void FlashHighlight(Color c) => _bg.color = c;
    }
}
