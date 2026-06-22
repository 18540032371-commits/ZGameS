using TMPro;
using UnityEngine;

namespace BlockStars
{
    public class GameScreen : UIScreen
    {
        public RectTransform GridContainer { get; private set; }
        public float GridPixelSize { get; private set; } = 640f;
        public int LayoutCellPixel { get; private set; }
        public float LayoutPitch { get; private set; }
        public Vector3 ScoreFlyWorldPosition =>
            _scoreValue != null ? _scoreValue.transform.position : Vector3.zero;
        private float _debugAvailW;
        private float _debugAvailH;

        // Canvas-local Y bounds for HUD / action row (GameScreen.Build).
        private const float HudBottomY = 780f;       // ScoreValue bottom (center 820 − half 40)
        private const float UndoRowTopY = -320f;     // Undo/Shuffle button top (center −360 + half 40)
        private const float UndoGridGap = 4f;        // minimal gap above undo row
        private const float MinGridSize = 480f;

        public RectTransform SelectorRoot { get; private set; }
        public Vector2[] SlotPositions { get; private set; }
        public float SlotSize { get; private set; } = 200f;

        private TextMeshProUGUI _scoreValue;
        private RectTransform _scoreRt;
        private Color _scoreBaseColor;
        private TextMeshProUGUI _bestValue;
        private TextMeshProUGUI _bestLabel;
        private TextMeshProUGUI _targetLabel;
        private TextMeshProUGUI _targetValue;
        private bool _dailyMode;
        private int _dailyTarget;
        private RectTransform _undoBtnRt;
        private RectTransform _shuffleBtnRt;

        public ItemButtonFx UndoFx { get; private set; }
        public ItemButtonFx ShuffleFx { get; private set; }
        public Vector3 UndoButtonWorld => _undoBtnRt != null ? _undoBtnRt.position : Vector3.zero;
        public Vector3 ShuffleButtonWorld => _shuffleBtnRt != null ? _shuffleBtnRt.position : Vector3.zero;
        public Vector3 SelectorWorld => SelectorRoot != null ? SelectorRoot.position : Vector3.zero;
        public Vector3 GridWorld => GridContainer != null ? GridContainer.position : Vector3.zero;

        public Vector3[] GetSlotWorldPositions()
        {
            if (SelectorRoot == null || SlotPositions == null) return System.Array.Empty<Vector3>();
            var pts = new Vector3[SlotPositions.Length];
            for (int i = 0; i < SlotPositions.Length; i++)
                pts[i] = SelectorRoot.TransformPoint(SlotPositions[i]);
            return pts;
        }

        protected override void Build()
        {
            // grid board — size/position finalized in ApplyGridLayout
            GridContainer = UIFactory.Rect("GridContainer", Root, new Vector2(GridPixelSize, GridPixelSize), Vector2.zero);
            var board = GridContainer.gameObject.AddComponent<UnityEngine.UI.Image>();
            board.sprite = SpriteFactory.RoundedRect(12); board.type = UnityEngine.UI.Image.Type.Sliced;
            board.color = Palette.GridBackground; board.raycastTarget = false;

            // top HUD
            UIFactory.Button("PauseButton", Root, "II", new Vector2(88, 88), new Vector2(-410, 840),
                Palette.PanelBg, Palette.White, 33f, () => Services.Game.PauseGame(), 44);
            UIFactory.Text("ScoreLabel", Root, StringKeys.Score, 22f, new Color(1, 1, 1, 0.6f), new Vector2(0, 880), new Vector2(300, 40));
            _scoreValue = UIFactory.Text("ScoreValue", Root, "0", 56f, Palette.White, new Vector2(0, 820), new Vector2(500, 80), bold: true);
            _scoreRt = (RectTransform)_scoreValue.transform;
            _scoreBaseColor = Palette.White;
            _bestLabel = UIFactory.Text("BestLabel", Root, StringKeys.Best, 18f, new Color(1f, 0.84f, 0.42f, 0.6f), new Vector2(380, 880), new Vector2(200, 36));
            _bestValue = UIFactory.Text("BestValue", Root, "0", 28f, Palette.AccentGold, new Vector2(380, 835), new Vector2(200, 44), bold: true);
            _targetLabel = UIFactory.Text("TargetLabel", Root, StringKeys.Target, 18f, new Color(0.3f, 0.88f, 1f, 0.6f), new Vector2(380, 880), new Vector2(200, 36));
            _targetValue = UIFactory.Text("TargetValue", Root, "0", 28f, Palette.AccentCyan, new Vector2(380, 835), new Vector2(200, 44), bold: true);
            _targetLabel.gameObject.SetActive(false);
            _targetValue.gameObject.SetActive(false);

            // action bar (rewarded-ad gated) — item buttons 10% wider on X
            const float itemBtnW = 176f;
            const float itemBtnH = 80f;
            var undoBtn = UIFactory.Button("UndoButton", Root, StringKeys.Undo, new Vector2(itemBtnW, itemBtnH), new Vector2(-280, -360),
                Palette.ButtonSecondary, Palette.White, 26f, () => Services.Game.RequestUndo(), 20, UIFactory.BtnLevel2);
            _undoBtnRt = undoBtn.GetComponent<RectTransform>();
            UndoFx = undoBtn.gameObject.AddComponent<ItemButtonFx>();
            UndoFx.Init(Palette.AccentCyan);
            var shuffleBtn = UIFactory.Button("ShuffleButton", Root, StringKeys.Shuffle, new Vector2(itemBtnW, itemBtnH), new Vector2(280, -360),
                Palette.ButtonSecondary, Palette.White, 26f, () => Services.Game.RequestShuffle(), 20, UIFactory.BtnLevel2);
            _shuffleBtnRt = shuffleBtn.GetComponent<RectTransform>();
            ShuffleFx = shuffleBtn.gameObject.AddComponent<ItemButtonFx>();
            ShuffleFx.Init(Palette.AccentGold);

            // selector tray
            var tray = UIFactory.Rect("BlockSelector", Root, new Vector2(1040, 260), new Vector2(0, -660));
            var trayImg = tray.gameObject.AddComponent<UnityEngine.UI.Image>();
            trayImg.sprite = SpriteFactory.RoundedRect(20); trayImg.type = UnityEngine.UI.Image.Type.Sliced;
            trayImg.color = Palette.PanelBg; trayImg.raycastTarget = false;
            UIFactory.Text("SelectorLabel", tray, StringKeys.DragToPlace, 18f, new Color(1, 1, 1, 0.5f), new Vector2(0, 100), new Vector2(400, 30));

            SelectorRoot = UIFactory.Rect("Slots", tray, new Vector2(1040, 220), new Vector2(0, -10));
            SlotPositions = new[] { new Vector2(-330, 0), new Vector2(0, 0), new Vector2(330, 0) };

            EventBus.OnScoreChanged += OnScore;
        }

        /// <summary>Fit the board inside the safe band; cell size/gap come from scene settings.</summary>
        public void ApplyGridLayout(RectTransform canvasRoot, BoardLayoutSettings layout)
        {
            if (GridContainer == null || canvasRoot == null) return;

            Rect safe = SafeAreaUtil.GetLocalRect(canvasRoot);
            float gridTop = Mathf.Min(HudBottomY - layout.HudGridGap, safe.yMax - layout.SideInset);
            float gridBottom = Mathf.Max(UndoRowTopY + UndoGridGap, safe.yMin + layout.SideInset);
            float availW = safe.width - layout.SideInset * 2f;
            float availH = gridTop - gridBottom;
            _debugAvailW = availW;
            _debugAvailH = availH;
            int cells = Services.GameConfig != null ? Services.GameConfig.gridSize : 8;

            var solved = BoardLayoutSolver.Solve(cells, availW, availH, layout.CellGap, layout.CellSize, Mathf.RoundToInt(MinGridSize));
            GridPixelSize = solved.ContainerSize;
            LayoutCellPixel = solved.CellPixel;
            LayoutPitch = solved.Pitch;

            float centerY = (gridTop + gridBottom) * 0.5f;
            GridContainer.sizeDelta = new Vector2(GridPixelSize, GridPixelSize);
            GridContainer.anchoredPosition = new Vector2(safe.center.x, centerY);
        }

        public void GetLayoutDebug(out float availW, out float availH)
        {
            availW = _debugAvailW;
            availH = _debugAvailH;
        }

        public void SetDailyMode(int target, bool active)
        {
            _dailyMode = active;
            _dailyTarget = target;
            if (_bestLabel != null) _bestLabel.gameObject.SetActive(!active);
            if (_bestValue != null) _bestValue.gameObject.SetActive(!active);
            if (_targetLabel != null) _targetLabel.gameObject.SetActive(active);
            if (_targetValue != null)
            {
                _targetValue.gameObject.SetActive(active);
                _targetValue.color = Palette.AccentCyan;
                if (active) _targetValue.text = target.ToString();
            }
        }

        private void OnDestroy() { EventBus.OnScoreChanged -= OnScore; }

        private int _displayed;
        private Coroutine _roll;
        private Coroutine _shardPunch;

        /// <summary>Called when a score shard reaches the HUD — brief glow punch.</summary>
        public void NotifyScoreShardArrived()
        {
            if (_scoreRt == null || !gameObject.activeInHierarchy) return;
            if (_shardPunch != null) StopCoroutine(_shardPunch);
            _shardPunch = StartCoroutine(ShardArrivePunch());
        }

        private System.Collections.IEnumerator ShardArrivePunch()
        {
            Color gold = Palette.AccentGold;
            _scoreValue.color = Color.Lerp(_scoreBaseColor, gold, 0.85f);
            yield return Ease.Scale(_scoreRt, _scoreRt.localScale, Vector3.one * 1.12f, 0.06f, Ease.OutCubic);
            yield return Ease.Scale(_scoreRt, _scoreRt.localScale, Vector3.one, 0.1f, Ease.OutBack);
            if (_roll == null)
                _scoreValue.color = _scoreBaseColor;
            _shardPunch = null;
        }

        private void OnScore(int score, int best)
        {
            if (_bestValue != null && !_dailyMode) _bestValue.text = best.ToString();
            if (_targetValue != null && _dailyMode && score >= _dailyTarget)
                _targetValue.color = Palette.AccentGold;
            if (_scoreValue == null) return;
            if (!gameObject.activeInHierarchy) { _displayed = score; _scoreValue.text = score.ToString(); return; }
            if (_roll != null) StopCoroutine(_roll);
            _roll = StartCoroutine(RollScore(score));
        }

        private System.Collections.IEnumerator RollScore(int target)
        {
            int from = _displayed;
            int delta = Mathf.Abs(target - from);
            Color gold = Palette.AccentGold;

            if (target <= from)
            {
                _displayed = target;
                _scoreValue.text = target.ToString();
                yield return ScorePunch(gold, 1.08f);
                _roll = null;
                yield break;
            }

            float dur = Mathf.Clamp(0.22f + delta * 0.018f, 0.28f, 0.55f);
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = Ease.OutCubic(Mathf.Clamp01(t / dur));
                int v = Mathf.RoundToInt(Mathf.Lerp(from, target, k));
                _scoreValue.text = v.ToString();
                float flash = Mathf.Sin(k * Mathf.PI);
                _scoreValue.color = Color.Lerp(_scoreBaseColor, gold, flash * 0.75f);
                float scale = 1f + flash * 0.08f;
                _scoreRt.localScale = Vector3.one * scale;
                yield return null;
            }

            _displayed = target;
            _scoreValue.text = target.ToString();
            yield return ScorePunch(gold, 1.22f);
            _roll = null;
        }

        private System.Collections.IEnumerator ScorePunch(Color gold, float peakScale)
        {
            _scoreValue.color = gold;
            yield return Ease.Scale(_scoreRt, Vector3.one, Vector3.one * peakScale, 0.1f, Ease.OutBack);
            yield return Ease.Scale(_scoreRt, _scoreRt.localScale, Vector3.one, 0.14f, Ease.OutCubic);
            _scoreValue.color = _scoreBaseColor;
        }
    }
}
