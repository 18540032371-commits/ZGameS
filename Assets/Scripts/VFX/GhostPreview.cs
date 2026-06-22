using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Semi-transparent cluster preview on the grid (doc V1/V15). Cyan when valid, red when not.</summary>
    public class GhostPreview : MonoBehaviour
    {
        private GridManager _grid;
        private ColorPaletteSO _palette;
        private RectTransform _root;
        private readonly List<Image> _cells = new List<Image>();
        private bool _visible;
        private bool _valid;
        private float _pulse;

        public void Init(RectTransform parent, GridManager grid, ColorPaletteSO palette)
        {
            _grid = grid;
            _palette = palette;
            var go = new GameObject("GhostLayer", typeof(RectTransform));
            _root = go.GetComponent<RectTransform>();
            _root.SetParent(parent, false);
            _root.anchorMin = _root.anchorMax = new Vector2(0.5f, 0.5f);
            _root.sizeDelta = Vector2.zero;
            for (int i = 0; i < 9; i++)
            {
                var cg = new GameObject("G" + i, typeof(RectTransform), typeof(Image));
                var rt = (RectTransform)cg.transform;
                rt.SetParent(_root, false);
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(grid.CellPixel, grid.CellPixel);
                var img = cg.GetComponent<Image>();
                img.sprite = SpriteFactory.RadialGlow(64);
                img.type = Image.Type.Simple;
                img.raycastTarget = false;
                img.enabled = false;
                _cells.Add(img);
            }
        }

        public void Show(ShapeDef shape, Color color, int starIndex, int originRow, int originCol, bool valid)
        {
            _visible = true;
            _valid = valid;
            _grid.ShowPlacementHints(shape, originRow, originCol, valid);
            var starSprite = Services.StarSprites?.Get(starIndex);
            var targets = _grid.TargetCells(shape, originRow, originCol);
            for (int i = 0; i < _cells.Count; i++)
            {
                if (i < targets.Count)
                {
                    var t = targets[i];
                    _cells[i].enabled = true;
                    _cells[i].sprite = starSprite != null ? starSprite : _cells[i].sprite;
                    _cells[i].rectTransform.sizeDelta = new Vector2(_grid.CellPixel, _grid.CellPixel);
                    _cells[i].rectTransform.anchoredPosition = _grid.CellAnchoredPosition(t.x, t.y);
                    _cells[i].color = BaseColor(color);
                }
                else _cells[i].enabled = false;
            }
        }

        public void Hide()
        {
            _visible = false;
            _grid.ClearPlacementHints();
            foreach (var c in _cells) c.enabled = false;
        }

        private Color BaseColor(Color cluster)
        {
            return _valid ? new Color(cluster.r, cluster.g, cluster.b, 0.45f) : _palette.InvalidRed;
        }

        private void Update()
        {
            if (!_visible) return;
            _pulse += Time.unscaledDeltaTime * (_valid ? 6f : 12f);
            float a = _valid ? Mathf.Lerp(0.35f, 0.6f, (Mathf.Sin(_pulse) + 1f) * 0.5f)
                             : Mathf.Lerp(0.3f, 0.55f, (Mathf.Sin(_pulse) + 1f) * 0.5f);
            foreach (var c in _cells)
                if (c.enabled) { var col = c.color; col.a = a; c.color = col; }
        }
    }
}
