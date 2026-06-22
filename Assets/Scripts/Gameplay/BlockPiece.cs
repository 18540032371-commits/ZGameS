using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>A draggable star cluster shown in a selector slot. Tag "BlockPiece".</summary>
    public class BlockPiece : MonoBehaviour
    {
        public ShapeDef Shape { get; private set; }
        public Color Color { get; private set; }
        public int StarIndex { get; private set; }
        public int SlotIndex { get; set; }
        public bool Consumed { get; set; }

        public RectTransform Rect => (RectTransform)transform;
        public Vector2 SlotAnchoredPos { get; set; }
        public float SlotScale { get; private set; } = 1f;

        private RectTransform _visual;   // scaled to fit slot; set to 1 while dragging
        private Vector2 _min, _max;

        public void Build(ShapeDef shape, Color color, int starIndex, int gridCellPixel, float slotSize)
        {
            Shape = shape;
            Color = color;
            StarIndex = starIndex;
            Consumed = false;

            _min = new Vector2(float.MaxValue, float.MaxValue);
            _max = new Vector2(float.MinValue, float.MinValue);
            foreach (var o in shape.cells)
            {
                _min = Vector2.Min(_min, o);
                _max = Vector2.Max(_max, o);
            }

            var vgo = new GameObject("Visual", typeof(RectTransform));
            _visual = vgo.GetComponent<RectTransform>();
            _visual.SetParent(transform, false);
            _visual.anchorMin = _visual.anchorMax = new Vector2(0.5f, 0.5f);

            Vector2 c = CenterOffset();
            var sprite = Services.StarSprites?.Get(starIndex);
            if (sprite == null) sprite = SpriteFactory.OccupiedCell(gridCellPixel, color);
            foreach (var o in shape.cells)
            {
                var cellGo = new GameObject("S", typeof(RectTransform), typeof(Image));
                var rt = (RectTransform)cellGo.transform;
                rt.SetParent(_visual, false);
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(gridCellPixel, gridCellPixel);
                rt.anchoredPosition = new Vector2((o.x - c.x) * gridCellPixel, (c.y - o.y) * gridCellPixel);
                var img = cellGo.GetComponent<Image>();
                img.sprite = sprite;
                img.color = Color.white;
                img.raycastTarget = false;
            }

            float wCells = _max.x - _min.x + 1f;
            float hCells = _max.y - _min.y + 1f;
            float spanPixels = Mathf.Max(wCells, hCells) * gridCellPixel;
            SlotScale = Mathf.Min(1f, slotSize / spanPixels);
            _visual.localScale = Vector3.one * SlotScale;
        }

        /// <summary>Center offset of the shape in cell units (aligns ghost under finger).</summary>
        public Vector2 CenterOffset() => new Vector2((_min.x + _max.x) * 0.5f, (_min.y + _max.y) * 0.5f);

        public void SetDragging(bool dragging)
        {
            _visual.localScale = Vector3.one * (dragging ? 1f : SlotScale);
        }
    }
}
