using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Manages the 3 selector slots: random generation, refill, consume, undo, shuffle.</summary>
    public class BlockSpawner : MonoBehaviour
    {
        private RectTransform _selectorRoot;
        private Vector2[] _slotPos;
        private float _slotSize;
        private BlockConfigSO _config;
        private GridManager _grid;
        private GhostPreview _ghost;
        private Canvas _canvas;
        private RectTransform _dragLayer;
        private System.Random _rng;
        private System.Random _sessionRng;

        private readonly BlockPiece[] _slots = new BlockPiece[3];

        private struct SlotSnap { public ShapeDef shape; public Color color; public int starIndex; public bool consumed; }
        private SlotSnap[] _undoSnap;

        public void Init(RectTransform selectorRoot, Vector2[] slotPos, float slotSize, BlockConfigSO config,
            GridManager grid, GhostPreview ghost, Canvas canvas, RectTransform dragLayer)
        {
            _selectorRoot = selectorRoot; _slotPos = slotPos; _slotSize = slotSize;
            _config = config; _grid = grid; _ghost = ghost; _canvas = canvas; _dragLayer = dragLayer;
            _rng = new System.Random();
        }

        public void GenerateAll()
        {
            var rng = _sessionRng ?? _rng;
            bool[,] occupied = _grid.GetOccupancy();
            float fill = _grid.FillRatio();
            ShapeDef[] tray = null;

            for (int attempt = 0; attempt < 48; attempt++)
            {
                var candidate = DailyChallengeLayout.RollTray(_config, rng, fill);
                if (DailyChallengeLayout.IsTraySolvable(occupied, candidate))
                {
                    tray = candidate;
                    break;
                }
            }

            if (tray == null)
            {
                tray = new ShapeDef[3];
                for (int i = 0; i < 3; i++)
                    tray[i] = _config.RandomWeighted(rng, fill >= 0.55f ? 4 : 7);
            }

            for (int i = 0; i < 3; i++)
            {
                DestroySlot(i);
                SpawnPiece(i, tray[i], true);
            }
            EventBus.OnSelectorRefreshed?.Invoke();
        }

        public void SetSessionRng(System.Random rng) => _sessionRng = rng;

        public void ClearSessionRng() => _sessionRng = null;

        private void SpawnPiece(int slot, ShapeDef shape, bool slideIn, int starIndex = -1)
        {
            var rng = _sessionRng ?? _rng;
            if (starIndex < 0) starIndex = rng.Next(12);

            var go = new GameObject("Piece_" + slot, typeof(RectTransform), typeof(Image), typeof(BlockPiece), typeof(DragHandler));
            var rt = (RectTransform)go.transform;
            rt.SetParent(_selectorRoot, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(_slotSize, _slotSize);
            rt.anchoredPosition = _slotPos[slot];

            var grab = go.GetComponent<Image>();
            grab.color = new Color(0, 0, 0, 0); // transparent grab area
            grab.raycastTarget = true;

            var piece = go.GetComponent<BlockPiece>();
            piece.SlotIndex = slot;
            piece.SlotAnchoredPos = _slotPos[slot];
            piece.Build(shape, _config.ColorFor(shape), starIndex, _grid.CellPixel, _slotSize * 0.82f);

            var drag = go.GetComponent<DragHandler>();
            drag.Init(_grid, _ghost, this, _canvas, _dragLayer);

            _slots[slot] = piece;

            if (slideIn)
                StartCoroutine(Ease.Scale(rt, Vector3.zero, Vector3.one, 0.25f, Ease.OutBack));
        }

        public void ConsumeSlot(BlockPiece piece)
        {
            CaptureUndo();
            int slot = piece.SlotIndex;
            piece.Consumed = true;
            DestroySlot(slot);

            bool allUsed = true;
            for (int i = 0; i < 3; i++) if (_slots[i] != null) { allUsed = false; break; }
            if (allUsed) GenerateAll();
        }

        private void DestroySlot(int i)
        {
            if (_slots[i] != null)
            {
                Destroy(_slots[i].gameObject);
                _slots[i] = null;
            }
        }

        public IEnumerable<ShapeDef> RemainingShapes()
        {
            for (int i = 0; i < 3; i++)
                if (_slots[i] != null) yield return _slots[i].Shape;
        }

        // --- Reward actions ---

        public void ResetClusters()
        {
            if (Services.Audio != null) Services.Audio.SuppressSelectorRefreshSfx = true;
            GenerateAll();
        }
        public void Shuffle()
        {
            if (Services.Audio != null) Services.Audio.SuppressSelectorRefreshSfx = true;
            Services.Audio?.PlayShuffle();
            Services.Vfx?.PlayShuffleUsed();
            GenerateAll();
        }

        // --- Undo ---

        private void CaptureUndo()
        {
            _undoSnap = new SlotSnap[3];
            for (int i = 0; i < 3; i++)
            {
                if (_slots[i] != null)
                    _undoSnap[i] = new SlotSnap { shape = _slots[i].Shape, color = _slots[i].Color, starIndex = _slots[i].StarIndex, consumed = false };
                else
                    _undoSnap[i] = new SlotSnap { consumed = true };
            }
            Services.Score?.SaveUndoPoint();
        }

        public bool CanUndo => _undoSnap != null && _grid.CanUndo;

        public bool Undo()
        {
            if (!CanUndo) return false;
            _grid.RestoreUndoSnapshot();
            Services.Score?.RestoreUndoPoint();
            for (int i = 0; i < 3; i++)
            {
                DestroySlot(i);
                if (!_undoSnap[i].consumed)
                    SpawnPiece(i, _undoSnap[i].shape, false, _undoSnap[i].starIndex);
            }
            _undoSnap = null;
            Services.Audio?.PlayUndo();
            Services.Vfx?.PlayUndoUsed();
            return true;
        }
    }
}
