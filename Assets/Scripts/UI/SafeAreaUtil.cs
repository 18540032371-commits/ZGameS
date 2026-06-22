using UnityEngine;

namespace BlockStars
{
    /// <summary>Maps Screen.safeArea into canvas local coordinates (reference 1080×1920).</summary>
    public static class SafeAreaUtil
    {
        public static Rect GetLocalRect(RectTransform canvasRoot)
        {
            var canvas = canvasRoot.GetComponent<Canvas>();
            Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera
                : null;

            Rect sa = Screen.safeArea;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRoot, sa.min, cam, out var bl);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRoot, sa.max, cam, out var tr);
            return Rect.MinMaxRect(bl.x, bl.y, tr.x, tr.y);
        }
    }
}
