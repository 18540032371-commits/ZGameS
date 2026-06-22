using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Screen-edge combo flash (doc V5). Gold for 3+ lines, cyan for 2.</summary>
    public class ComboEffect : MonoBehaviour
    {
        private Image[] _edges;
        private ColorPaletteSO _palette;

        public void Init(RectTransform parent, ColorPaletteSO palette)
        {
            _palette = palette;
            var go = new GameObject("ComboFlash", typeof(RectTransform));
            var root = (RectTransform)go.transform;
            root.SetParent(parent, false);
            root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero; root.offsetMax = Vector2.zero;

            _edges = new Image[4];
            // top, bottom, left, right thin glow strips
            _edges[0] = MakeEdge(root, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -180), new Vector2(0, 180));
            _edges[1] = MakeEdge(root, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 0), new Vector2(0, 180));
            _edges[2] = MakeEdge(root, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0), new Vector2(180, 0));
            _edges[3] = MakeEdge(root, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-180, 0), new Vector2(0, 0));

            EventBus.OnComboStarted += OnCombo;
        }

        private void OnDestroy() { EventBus.OnComboStarted -= OnCombo; }

        private Image MakeEdge(RectTransform parent, Vector2 aMin, Vector2 aMax, Vector2 offMin, Vector2 offMax)
        {
            var go = new GameObject("Edge", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = aMin; rt.anchorMax = aMax;
            rt.offsetMin = offMin; rt.offsetMax = offMax;
            var img = go.GetComponent<Image>();
            img.sprite = SpriteFactory.RadialGlow(64);
            img.raycastTarget = false;
            img.color = new Color(1, 1, 1, 0);
            return img;
        }

        private void OnCombo(int lines)
        {
            if (lines < 2) return;
            Color c = lines >= 3 ? _palette.AccentGold : _palette.AccentCyan;
            StopAllCoroutines();
            StartCoroutine(Flash(c, 0.6f));
        }

        private IEnumerator Flash(Color c, float peak)
        {
            float t = 0f, dur = 0.3f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = t / dur;
                float a = (k < 0.4f ? k / 0.4f : 1f - (k - 0.4f) / 0.6f) * peak;
                foreach (var e in _edges) { var col = c; col.a = a; e.color = col; }
                yield return null;
            }
            foreach (var e in _edges) { var col = c; col.a = 0f; e.color = col; }
        }
    }
}
