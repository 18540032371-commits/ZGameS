using System.Collections.Generic;
using UnityEngine;

namespace BlockStars
{
    public partial class GridManager
    {
        private readonly List<GridCell> _hintCells = new List<GridCell>(9);

        public void ShowPlacementHints(ShapeDef shape, int originRow, int originCol, bool valid)
        {
            ClearPlacementHints();
            if (shape.cells == null || shape.cells.Length == 0 || _palette == null) return;

            Color hint = valid
                ? new Color(_palette.AccentCyan.r, _palette.AccentCyan.g, _palette.AccentCyan.b, 0.42f)
                : new Color(_palette.InvalidRed.r, _palette.InvalidRed.g, _palette.InvalidRed.b, 0.38f);

            foreach (var t in TargetCells(shape, originRow, originCol))
            {
                if (!InBounds(t.x, t.y)) continue;
                var cell = _cells[t.x, t.y];
                cell.SetPlacementHighlight(true, hint);
                _hintCells.Add(cell);
            }
        }

        public void ClearPlacementHints()
        {
            for (int i = 0; i < _hintCells.Count; i++)
                _hintCells[i].SetPlacementHighlight(false, Color.clear);
            _hintCells.Clear();
        }
    }
}
