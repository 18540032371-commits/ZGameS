using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>
    /// Single entry point placed in the scene. Builds the camera, canvas, all managers and UI at
    /// runtime so the game is fully code-driven (procedural, no hand-authored prefabs/assets).
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        [Header("Board layout (canvas-local px)")]
        [SerializeField] private float hudGridGap = 12f;
        [SerializeField] private float sideInset = 8f;

        [Header("Board cells")]
        [Tooltip("Gap between star cells in pixels.")]
        [SerializeField] private float cellGap = 8f;
        [Tooltip("Star cell size in pixels. 0 = auto-fit to available area.")]
        [SerializeField] private float cellSize = 0f;

        [Header("Last applied (Play mode)")]
        [SerializeField] private float _appliedContainer;
        [SerializeField] private int _appliedCellPixel;
        [SerializeField] private float _appliedPitch;
        [SerializeField] private float _appliedAvailW;
        [SerializeField] private float _appliedAvailH;

        public BoardLayoutSettings LayoutSettings => new BoardLayoutSettings
        {
            HudGridGap = hudGridGap,
            SideInset = sideInset,
            CellGap = cellGap,
            CellSize = cellSize
        };

        private void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;

            EventBus.Reset();
            Services.Clear();
            SpriteFactory.ClearCache();

            // --- Config (runtime ScriptableObjects; designers may override with .asset later) ---
            Services.BlockConfig = BlockConfigSO.CreateDefault();
            Services.GameConfig = GameConfigSO.CreateDefault();
            Services.Palette = ColorPaletteSO.CreateDefault();
            Services.StarSprites = StarSpriteSO.Load();
            Services.UIButtons = UIButtonSO.Load();

            EnsureCamera();
            EnsureEventSystem();
            var canvas = BuildCanvas();

            // --- Pool ---
            Services.Pool = new GameObject("ObjectPool").AddComponent<ObjectPool>();
            Services.Pool.transform.SetParent(transform, false);

            // --- Managers ---
            Services.Audio = gameObject.AddComponent<AudioManager>();
            Services.Audio.Init();

            Services.Ads = gameObject.AddComponent<AdManager>();
            Services.Ads.Init(Services.GameConfig);

            Services.Score = gameObject.AddComponent<ScoreManager>();
            Services.Score.Init(Services.GameConfig);

            Services.Daily = gameObject.AddComponent<DailyChallengeManager>();

            Services.Grid = gameObject.AddComponent<GridManager>();
            Services.Spawner = gameObject.AddComponent<BlockSpawner>();

            // --- UI ---
            Services.UI = gameObject.AddComponent<UIManager>();
            Services.UI.BuildUI(canvas, Services.Palette);

            ApplyBoardLayout();

            var dragLayer = UIFactory.ScreenRoot("DragLayer", Services.UI.FxRoot).GetComponent<RectTransform>();
            dragLayer.GetComponent<CanvasGroup>().blocksRaycasts = false;
            dragLayer.GetComponent<CanvasGroup>().alpha = 1f;

            // --- VFX ---
            Services.Vfx = gameObject.AddComponent<VfxDirector>();
            Services.Vfx.Init(Services.UI.FxRoot, Services.UI.Game.RootRect, Services.Pool, Services.Palette);

            // --- Ghost + gameplay wiring ---
            var ghost = gameObject.AddComponent<GhostPreview>();
            ghost.Init(Services.UI.Game.GridContainer, Services.Grid, Services.Palette);

            Services.Spawner.Init(Services.UI.Game.SelectorRoot, Services.UI.Game.SlotPositions,
                Services.UI.Game.SlotSize, Services.BlockConfig, Services.Grid, ghost, canvas, dragLayer);

            // --- Game flow ---
            Services.Game = gameObject.AddComponent<GameManager>();
            Services.Game.Init();
            Services.Game.Boot();
        }

        /// <summary>Read scene layout fields and rebuild the board grid once.</summary>
        public void ApplyBoardLayout()
        {
            if (Services.UI?.Game == null || Services.UI.ContentRoot == null ||
                Services.Grid == null || Services.GameConfig == null)
                return;

            var layout = LayoutSettings;
            var game = Services.UI.Game;
            game.ApplyGridLayout(Services.UI.ContentRoot, layout);

            Services.Grid.Build(game.GridContainer, Services.GameConfig.gridSize, Services.Palette,
                game.LayoutCellPixel, game.LayoutPitch);

            _appliedContainer = game.GridPixelSize;
            _appliedCellPixel = game.LayoutCellPixel;
            _appliedPitch = game.LayoutPitch;
            game.GetLayoutDebug(out _appliedAvailW, out _appliedAvailH);

#if UNITY_EDITOR
            Debug.Log($"[BoardLayout] hudGap={layout.HudGridGap} inset={layout.SideInset} " +
                      $"cellGap={layout.CellGap} cellSize={layout.CellSize} => " +
                      $"avail={_appliedAvailW:F0}x{_appliedAvailH:F0} container={_appliedContainer:F0} " +
                      $"cellPx={_appliedCellPixel} pitch={_appliedPitch:F1}");
#endif
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void EnsureCamera()
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.backgroundColor = Services.Palette.BgBottom;
                if (cam.GetComponent<AudioListener>() == null)
                    cam.gameObject.AddComponent<AudioListener>();
                return;
            }
            var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            go.tag = "MainCamera";
            cam = go.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 9.6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Services.Palette.BgBottom;
            go.transform.position = new Vector3(0, 0, -10);
        }

        private void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            go.transform.SetParent(transform, false);
        }

        private Canvas BuildCanvas()
        {
            var go = new GameObject("Canvas_Main", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }
    }
}
