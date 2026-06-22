using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Builds and coordinates all screens, the shared background, transitions and on-screen juice.</summary>
    public partial class UIManager : MonoBehaviour
    {
        public LoadingScreen Loading { get; private set; }
        public HomeScreen Home { get; private set; }
        public SettingsPanel Settings { get; private set; }
        public GameScreen Game { get; private set; }
        public PausePanel Pause { get; private set; }
        public GameOverPanel GameOver { get; private set; }
        public RectTransform FxRoot { get; private set; }
        public RectTransform ContentRoot { get; private set; }

        private ColorPaletteSO _palette;
        private RawImage _starfield;
        private RectTransform _bgRoot;
        private TextMeshProUGUI _comboText;
        private TextMeshProUGUI _streakBanner;

        public void BuildUI(Canvas canvas, ColorPaletteSO palette)
        {
            _palette = palette;
            ContentRoot = (RectTransform)canvas.transform;

            BuildBackground();

            Loading = AddScreen<LoadingScreen>();
            Loading.SetVisible(true, true);

            Game = AddScreen<GameScreen>();
            Home = AddScreen<HomeScreen>();
            FxRoot = UIFactory.ScreenRoot("FxRoot", ContentRoot).GetComponent<RectTransform>();
            FxRoot.GetComponent<CanvasGroup>().blocksRaycasts = false;
            FxRoot.GetComponent<CanvasGroup>().alpha = 1f;
            Settings = AddScreen<SettingsPanel>();
            Pause = AddScreen<PausePanel>();
            GameOver = AddScreen<GameOverPanel>();

            Services.Popup = gameObject.AddComponent<PopupManager>();
            Services.Popup.Build(ContentRoot, _palette);

            BuildFxLabels();

            EventBus.OnComboStarted += ShowComboText;
            EventBus.OnStreakChanged += ShowStreakBanner;
            EventBus.OnNewHighScore += () => StartCoroutine(NewBestBurst());
        }

        private void OnDestroy()
        {
            EventBus.OnComboStarted -= ShowComboText;
            EventBus.OnStreakChanged -= ShowStreakBanner;
        }

        private T AddScreen<T>() where T : UIScreen
        {
            var s = gameObject.AddComponent<T>();
            s.Construct(ContentRoot, _palette);
            return s;
        }

        private void BuildBackground()
        {
            _bgRoot = UIFactory.ScreenRoot("Background", ContentRoot).GetComponent<RectTransform>();
            _bgRoot.GetComponent<CanvasGroup>().blocksRaycasts = false;
            UIFactory.FullStretch("Gradient", _bgRoot, SpriteFactory.VerticalGradient(_palette.BgTop, _palette.BgBottom), Color.white);

            var sfGo = new GameObject("Starfield", typeof(RectTransform), typeof(RawImage));
            var sfRt = (RectTransform)sfGo.transform;
            sfRt.SetParent(_bgRoot, false);
            sfRt.anchorMin = Vector2.zero; sfRt.anchorMax = Vector2.one;
            sfRt.offsetMin = Vector2.zero; sfRt.offsetMax = Vector2.zero;
            _starfield = sfGo.GetComponent<RawImage>();
            _starfield.texture = SpriteFactory.Starfield(256, 4242);
            _starfield.color = new Color(1, 1, 1, 0.8f);
            _starfield.uvRect = new Rect(0, 0, 2.2f, 4f);
            _starfield.raycastTarget = false;

            var nebula = UIFactory.Rect("Nebula", _bgRoot, new Vector2(1400, 1400), new Vector2(0, 500));
            var nImg = nebula.gameObject.AddComponent<Image>();
            nImg.sprite = SpriteFactory.RadialGlow(256);
            nImg.color = _palette.NebulaTint;
            nImg.raycastTarget = false;

            var scroll = gameObject.AddComponent<BackgroundScroll>();
            scroll.Init(_starfield, _bgRoot);
        }

        private void BuildFxLabels()
        {
            _comboText = UIFactory.Text("ComboText", FxRoot, "", 64f, _palette.AccentGold, new Vector2(0, 350), new Vector2(900, 120), bold: true);
            _comboText.gameObject.SetActive(false);
            _streakBanner = UIFactory.Text("StreakBanner", FxRoot, "", 56f, _palette.AccentGold, new Vector2(0, 230), new Vector2(900, 100), bold: true);
            _streakBanner.gameObject.SetActive(false);

            Services.Pool.Register(FloatingScore.PoolKey, () =>
            {
                var go = new GameObject("FloatingScore", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(FloatingScore));
                var tmp = go.GetComponent<TextMeshProUGUI>();
                tmp.font = FontProvider.Font;
                tmp.fontSize = 40f; tmp.alignment = TextAlignmentOptions.Center; tmp.fontStyle = FontStyles.Bold;
                tmp.raycastTarget = false;
                ((RectTransform)go.transform).sizeDelta = new Vector2(400, 80);
                return go;
            }, 15);
        }

        public void ShowFloatingScore(Vector3 worldPos, string text, Color color)
        {
            var go = Services.Pool.Get(FloatingScore.PoolKey, FxRoot);
            if (go != null) go.GetComponent<FloatingScore>().Play(worldPos, text, color);
        }

        public void PressButton(RectTransform rt)
        {
            StartCoroutine(Ease.ButtonPress(rt));
        }
    }
}
