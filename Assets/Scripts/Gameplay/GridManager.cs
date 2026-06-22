using System.Collections.Generic;
using UnityEngine;

namespace BlockStars
{
    /// <summary>8×8 board: builds cells, validates and applies placements, owns line-clear logic.</summary>
    public partial class GridManager : MonoBehaviour
    {
        public int Size { get; private set; }
        public int CellPixel { get; private set; }

        private GridCell[,] _cells;
        private RectTransform _container;
        private float _pitch;
        private ColorPaletteSO _palette;

        // single-step undo snapshot
        private bool[,] _undoOcc;
        private Color[,] _undoCol;
        private int[,] _undoStar;
        private bool _hasUndo;

        public void Build(RectTransform container, int size, ColorPaletteSO palette, int cellPixel, float pitch)
        {
            if (_cells != null)
                DestroyCells();

            _container = container;
            _palette = palette;
            Size = size;
            CellPixel = cellPixel;
            _pitch = pitch;
            _cells = new GridCell[size, size];
            _undoOcc = new bool[size, size];
            _undoCol = new Color[size, size];
            _undoStar = new int[size, size];

            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                {
                    var go = new GameObject($"Cell_{r}_{c}", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(GridCell));
                    var rt = (RectTransform)go.transform;
                    rt.SetParent(_container, false);
                    rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.sizeDelta = new Vector2(CellPixel, CellPixel);
                    rt.anchoredPosition = CellAnchoredPos(r, c);
                    var cell = go.GetComponent<GridCell>();
                    cell.Setup(r, c, CellPixel, _palette.CellEmpty, _palette.ConstellationLine);
                    cell.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
                    _cells[r, c] = cell;
                }
        }

        private Vector2 CellAnchoredPos(int r, int c)
        {
            float half = (Size - 1) * 0.5f;
            float x = (c - half) * _pitch;
            float y = (half - r) * _pitch; // row 0 at top
            return new Vector2(x, y);
        }

        public GridCell CellAt(int r, int c) => _cells[r, c];
        public Vector3 CellWorldPosition(int r, int c) => _cells[r, c].transform.position;
        public Vector2 CellAnchoredPosition(int r, int c) => CellAnchoredPos(r, c);
        public int CellPixelSize => CellPixel;

        public bool InBounds(int r, int c) => r >= 0 && r < Size && c >= 0 && c < Size;

        public bool CanPlaceBlock(ShapeDef shape, int originRow, int originCol)
        {
            foreach (var off in shape.cells)
            {
                int r = originRow + off.y;
                int c = originCol + off.x;
                if (!InBounds(r, c)) return false;
                if (_cells[r, c].isOccupied) return false;
            }
            return true;
        }

        public void PlaceBlock(ShapeDef shape, Color color, int starIndex, int originRow, int originCol)
        {
            SaveUndoSnapshot();
            Vector3 center = Vector3.zero;
            int n = 0;
            foreach (var off in shape.cells)
            {
                int r = originRow + off.y;
                int c = originCol + off.x;
                _cells[r, c].SetOccupied(color, starIndex, true);
                center += _cells[r, c].transform.position;
                n++;
            }
            if (n > 0) center /= n;

            EventBus.OnPlacementScore?.Invoke(shape.placementScore);
            Services.Vfx?.ScoreShards(center, shape.placementScore, starIndex, color);
            EventBus.OnBlockPlaced?.Invoke(null, originRow, originCol);
            Services.Audio?.PlaySfx("place");
            Haptics.Light();
            CheckLineClears();
        }

        /// <summary>Map screen point to shape origin via continuous cell coords and shape center.</summary>
        public bool ScreenToPlacement(Vector2 screenPos, Camera cam, Vector2 shapeCenterCell, out int originRow, out int originCol)
        {
            originRow = originCol = -1;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_container, screenPos, cam, out var local))
                return false;
            float half = (Size - 1) * 0.5f;
            float colF = local.x / _pitch + half;
            float rowF = half - local.y / _pitch;
            originCol = Mathf.RoundToInt(colF - shapeCenterCell.x);
            originRow = Mathf.RoundToInt(rowF - shapeCenterCell.y);
            return true;
        }

        public List<Vector2Int> TargetCells(ShapeDef shape, int originRow, int originCol)
        {
            var list = new List<Vector2Int>(shape.cells.Length);
            foreach (var off in shape.cells)
                list.Add(new Vector2Int(originRow + off.y, originCol + off.x));
            return list;
        }

        public bool HasAnyValidPlacement(IEnumerable<ShapeDef> shapes)
        {
            foreach (var shape in shapes)
                for (int r = 0; r < Size; r++)
                    for (int c = 0; c < Size; c++)
                        if (CanPlaceBlock(shape, r, c)) return true;
            return false;
        }

        public bool[,] GetOccupancy()
        {
            var occ = new bool[Size, Size];
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    occ[r, c] = _cells[r, c].isOccupied;
            return occ;
        }

        public float FillRatio() => DailyChallengeLayout.OccupiedRatio(GetOccupancy());

        public void ClearBoard()
        {
            _hasUndo = false;
            ClearPlacementHints();
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                {
                    _cells[r, c].SetEmpty();
                    _cells[r, c].SetDim(1f);
                }
        }

        /// <summary>Place seeded stars for the daily challenge starting layout.</summary>
        public void ApplyDailyLayout(IReadOnlyList<DailyCell> cells)
        {
            if (cells == null) return;
            foreach (var cell in cells)
            {
                if (!InBounds(cell.row, cell.col)) continue;
                int starIndex = StarSpriteSO.HueToIndex(cell.hue);
                var color = ColorUtil.FromHsl(cell.hue, Services.BlockConfig.saturation, Services.BlockConfig.lightness);
                _cells[cell.row, cell.col].SetOccupied(color, starIndex, false);
            }
        }

        /// <summary>Diagonal staggered cell entrance (doc U6 / §7.2).</summary>
        public System.Collections.IEnumerator PlayEntrance()
        {
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    _cells[r, c].transform.localScale = Vector3.zero;

            for (int d = 0; d <= 2 * (Size - 1); d++)
            {
                for (int r = 0; r < Size; r++)
                {
                    int c = d - r;
                    if (c < 0 || c >= Size) continue;
                    StartCoroutine(Ease.Scale(_cells[r, c].transform, Vector3.zero, Vector3.one, 0.2f, Ease.OutBack));
                }
                yield return new WaitForSecondsRealtime(0.03f);
            }
        }

        /// <summary>Dim occupied stars (doc V11 game over). factor 1 = full bright.</summary>
        public void DimStars(float factor)
        {
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    if (_cells[r, c].isOccupied) _cells[r, c].SetDim(factor);
        }

        private void SaveUndoSnapshot()
        {
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                {
                    _undoOcc[r, c] = _cells[r, c].isOccupied;
                    _undoCol[r, c] = _cells[r, c].starColor;
                    _undoStar[r, c] = _cells[r, c].starIndex;
                }
            _hasUndo = true;
        }

        public bool CanUndo => _hasUndo;

        public void RestoreUndoSnapshot()
        {
            if (!_hasUndo) return;
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                {
                    if (_undoOcc[r, c]) _cells[r, c].SetOccupied(_undoCol[r, c], _undoStar[r, c], false);
                    else _cells[r, c].SetEmpty();
                }
            _hasUndo = false;
        }

        private void DestroyCells()
        {
            if (_container == null) return;
            for (int i = _container.childCount - 1; i >= 0; i--)
            {
                var child = _container.GetChild(i);
                if (child.name.StartsWith("Cell_"))
                    Destroy(child.gameObject);
            }
            _cells = null;
        }
    }
}
