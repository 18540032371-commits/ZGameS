using System;
using System.Collections;
using UnityEngine;

namespace BlockStars
{
    /// <summary>Easing functions + shared coroutine tween helpers used across UI and VFX.</summary>
    public static class Ease
    {
        public static float Linear(float t) => t;
        public static float OutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);
        public static float InCubic(float t) => t * t * t;
        public static float InOutCubic(float t) => t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;

        public static float OutBack(float t)
        {
            const float c = 1.70158f;
            return 1f + (c + 1f) * Mathf.Pow(t - 1f, 3f) + c * Mathf.Pow(t - 1f, 2f);
        }

        public static float OutBounce(float t)
        {
            if (t < 1f / 2.75f) return 7.5625f * t * t;
            if (t < 2f / 2.75f) { t -= 1.5f / 2.75f; return 7.5625f * t * t + 0.75f; }
            if (t < 2.5f / 2.75f) { t -= 2.25f / 2.75f; return 7.5625f * t * t + 0.9375f; }
            t -= 2.625f / 2.75f; return 7.5625f * t * t + 0.984375f;
        }

        public static float OutElastic(float t)
        {
            if (t == 0f || t == 1f) return t;
            return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t - 0.075f) * (2f * Mathf.PI) / 0.3f) + 1f;
        }

        // --- Coroutine tween helpers ---

        public static IEnumerator Scale(Transform tr, Vector3 from, Vector3 to, float dur, Func<float, float> ease)
        {
            if (tr == null) yield break;
            float t = 0f;
            tr.localScale = from;
            while (t < dur)
            {
                if (tr == null) yield break;
                t += Time.unscaledDeltaTime;
                tr.localScale = Vector3.LerpUnclamped(from, to, ease(Mathf.Clamp01(t / dur)));
                yield return null;
            }
            if (tr != null) tr.localScale = to;
        }

        public static IEnumerator Alpha(CanvasGroup cg, float from, float to, float dur, Func<float, float> ease)
        {
            if (cg == null) yield break;
            float t = 0f;
            cg.alpha = from;
            while (t < dur)
            {
                if (cg == null) yield break;
                t += Time.unscaledDeltaTime;
                cg.alpha = Mathf.LerpUnclamped(from, to, ease(Mathf.Clamp01(t / dur)));
                yield return null;
            }
            if (cg != null) cg.alpha = to;
        }

        public static IEnumerator AnchoredMove(RectTransform rt, Vector2 from, Vector2 to, float dur, Func<float, float> ease)
        {
            if (rt == null) yield break;
            float t = 0f;
            rt.anchoredPosition = from;
            while (t < dur)
            {
                if (rt == null) yield break;
                t += Time.unscaledDeltaTime;
                rt.anchoredPosition = Vector2.LerpUnclamped(from, to, ease(Mathf.Clamp01(t / dur)));
                yield return null;
            }
            if (rt != null) rt.anchoredPosition = to;
        }

        public static IEnumerator ButtonPress(Transform btn)
        {
            yield return Scale(btn, Vector3.one, Vector3.one * 0.9f, 0.05f, OutCubic);
            yield return Scale(btn, Vector3.one * 0.9f, Vector3.one, 0.12f, OutBack);
        }
    }
}
