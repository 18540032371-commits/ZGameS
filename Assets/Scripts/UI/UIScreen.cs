using UnityEngine;

namespace BlockStars
{
    /// <summary>Base for self-building UI screens. Each holds a CanvasGroup root.</summary>
    public abstract class UIScreen : MonoBehaviour
    {
        public CanvasGroup Group { get; protected set; }
        public RectTransform RootRect => Root;
        protected ColorPaletteSO Palette;
        protected RectTransform Root;

        public void Construct(Transform parent, ColorPaletteSO palette)
        {
            Palette = palette;
            Group = UIFactory.ScreenRoot(GetType().Name, parent);
            Root = (RectTransform)Group.transform;
            Build();
            SetVisible(false, true);
        }

        protected abstract void Build();

        public virtual void SetVisible(bool visible, bool instant = false)
        {
            if (Group == null) return;
            Group.alpha = visible ? 1f : 0f;
            Group.interactable = visible;
            Group.blocksRaycasts = visible;
        }
    }
}
