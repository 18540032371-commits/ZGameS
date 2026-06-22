using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlockStars
{
    /// <summary>Touch drag → ghost preview → snap → place, for one BlockPiece (doc §6 / §11).</summary>
    public class DragHandler : MonoBehaviour, IPointerDownHandler, IDragHandler, IEndDragHandler, IBeginDragHandler
    {
        private BlockPiece _piece;
        private GridManager _grid;
        private GhostPreview _ghost;
        private BlockSpawner _spawner;
        private Canvas _canvas;
        private RectTransform _dragLayer;

        private bool _dragging;
        private int _lastRow = -999, _lastCol = -999;
        private bool _lastValid;
        private Transform _slotParent;

        public void Init(GridManager grid, GhostPreview ghost, BlockSpawner spawner, Canvas canvas, RectTransform dragLayer)
        {
            _piece = GetComponent<BlockPiece>();
            _grid = grid; _ghost = ghost; _spawner = spawner; _canvas = canvas; _dragLayer = dragLayer;
        }

        public void OnPointerDown(PointerEventData e) { }

        public void OnBeginDrag(PointerEventData e)
        {
            if (_piece.Consumed || Services.Game == null || !Services.Game.IsPlaying) return;
            _dragging = true;
            _slotParent = transform.parent;
            transform.SetParent(_dragLayer, true);
            _piece.SetDragging(true);
            Services.Audio?.PlaySfx("drag_start");
            UpdateDrag(e);
        }

        public void OnDrag(PointerEventData e)
        {
            if (_dragging) UpdateDrag(e);
        }

        private void UpdateDrag(PointerEventData e)
        {
            float scale = _canvas != null ? _canvas.scaleFactor : 1f;
            float liftPixels = _grid.CellPixel * 1.6f * scale;
            Vector2 lifted = e.position + new Vector2(0f, liftPixels);

            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(_dragLayer, lifted, _canvas.worldCamera, out var world))
                transform.position = world;

            if (_grid.ScreenToPlacement(lifted, _canvas.worldCamera, _piece.CenterOffset(), out int originRow, out int originCol))
            {
                bool valid = _grid.CanPlaceBlock(_piece.Shape, originRow, originCol);
                if (originRow != _lastRow || originCol != _lastCol)
                {
                    _lastRow = originRow; _lastCol = originCol;
                    Services.Audio?.PlaySfx("drag_tick");
                }
                if (valid != _lastValid && !valid) Services.Audio?.PlaySfx("invalid");
                _lastValid = valid;
                _ghost.Show(_piece.Shape, _piece.Color, _piece.StarIndex, originRow, originCol, valid);
            }
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!_dragging) return;
            _dragging = false;
            _piece.SetDragging(false);
            _ghost.Hide();

            bool placed = false;
            float scale = _canvas != null ? _canvas.scaleFactor : 1f;
            Vector2 lifted = e.position + new Vector2(0f, _grid.CellPixel * 1.6f * scale);
            if (_grid.ScreenToPlacement(lifted, _canvas.worldCamera, _piece.CenterOffset(), out int originRow, out int originCol))
            {
                if (_grid.CanPlaceBlock(_piece.Shape, originRow, originCol))
                {
                    // capture before consume (consume may destroy this piece / refill the selector)
                    ShapeDef shape = _piece.Shape;
                    Color color = _piece.Color;
                    int starIndex = _piece.StarIndex;
                    _spawner.ConsumeSlot(_piece);
                    _grid.PlaceBlock(shape, color, starIndex, originRow, originCol);
                    placed = true;
                }
            }
            _lastRow = _lastCol = -999;
            if (!placed) StartCoroutine(ReturnToSlot());
        }

        private IEnumerator ReturnToSlot()
        {
            transform.SetParent(_slotParent, true);
            var rt = _piece.Rect;
            Vector2 from = rt.anchoredPosition;
            yield return Ease.AnchoredMove(rt, from, _piece.SlotAnchoredPos, 0.18f, Ease.OutCubic);
            rt.anchoredPosition = _piece.SlotAnchoredPos;
        }
    }
}
