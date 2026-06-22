using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    public class GameOverPanel : UIScreen
    {
        public RectTransform PanelRect { get; private set; }
        private TextMeshProUGUI _title;
        private TextMeshProUGUI _score;
        private TextMeshProUGUI _best;
        private TextMeshProUGUI _newBest;
        private Image[] _stars;
        private RectTransform _continueBtn;

        protected override void Build()
        {
            UIFactory.Overlay("Dim", Root, 0.78f);
            var panel = UIFactory.Panel("Panel", Root, new Vector2(620, 800), Vector2.zero,
                Palette.PanelBg, 25, true, Palette.PanelBorder, UIFactory.ModalPanelAlpha);
            PanelRect = (RectTransform)panel.transform;

            _title = UIFactory.Text("Title", PanelRect, StringKeys.GameOver, 42f, Palette.White, new Vector2(0, 330), new Vector2(560, 60), bold: true);
            _score = UIFactory.Text("Score", PanelRect, StringKeys.ScoreLine(0), 38f, Palette.AccentGold, new Vector2(0, 250), new Vector2(560, 60), bold: true);
            _best = UIFactory.Text("Best", PanelRect, StringKeys.BestLine(0), 26f, new Color(1, 1, 1, 0.7f), new Vector2(0, 190), new Vector2(560, 50));
            _newBest = UIFactory.Text("NewBest", PanelRect, StringKeys.NewBest, 32f, Palette.AccentGold, new Vector2(0, 140), new Vector2(560, 50), bold: true);

            _stars = new Image[3];
            float[] xs = { -90, 0, 90 };
            for (int i = 0; i < 3; i++)
            {
                var rt = UIFactory.Rect("Star" + i, PanelRect, new Vector2(80, 80), new Vector2(xs[i], 60));
                _stars[i] = rt.gameObject.AddComponent<Image>();
                _stars[i].sprite = SpriteFactory.Star(56, Palette.AccentGold);
                _stars[i].raycastTarget = false;
            }

            UIFactory.Button("Continue", PanelRect, StringKeys.WatchToContinue, new Vector2(420, 90), new Vector2(0, -50),
                Palette.ButtonPrimary, Palette.White, 24f, () => Services.Game.RequestContinue(), 20, UIFactory.BtnLevel2);
            _continueBtn = (RectTransform)PanelRect.Find("Continue");
            UIFactory.Button("Restart", PanelRect, StringKeys.Restart, new Vector2(320, 70), new Vector2(0, -160),
                Palette.ButtonSecondary, new Color(1, 1, 1, 0.85f), 24f, () => Services.Game.RestartGame(), 18, UIFactory.BtnLevel2);
            UIFactory.Button("Home", PanelRect, StringKeys.Home, new Vector2(320, 70), new Vector2(0, -250),
                Palette.ButtonSecondary, new Color(1, 1, 1, 0.85f), 24f, () => Services.Game.GoHome(), 18, UIFactory.BtnLevel2);
        }

        public void Refresh(int score, int best, bool isNewBest, bool dailyMode = false, int target = 0, bool dailyWon = false)
        {
            if (dailyMode)
            {
                _title.text = dailyWon ? StringKeys.DailyComplete : StringKeys.DailyFailed;
                _score.text = StringKeys.ScoreLine(score);
                _best.text = StringKeys.TargetLine(target);
                _newBest.gameObject.SetActive(dailyWon);
                _newBest.text = dailyWon ? StringKeys.DailyComplete : StringKeys.DailyFailed;
                _newBest.color = dailyWon ? Palette.AccentGold : Palette.InvalidRed;
            }
            else
            {
                _title.text = StringKeys.GameOver;
                _score.text = StringKeys.ScoreLine(score);
                _best.text = StringKeys.BestLine(best);
                _newBest.gameObject.SetActive(isNewBest);
                _newBest.text = StringKeys.NewBest;
                _newBest.color = Palette.AccentGold;
            }

            if (_continueBtn != null) _continueBtn.gameObject.SetActive(!dailyMode);

            int rating = 1;
            var cfg = Services.GameConfig;
            if (cfg != null)
            {
                if (dailyMode)
                    rating = dailyWon ? (score >= target * 1.5f ? 3 : 2) : 1;
                else if (score >= cfg.threeStarScore) rating = 3;
                else if (score >= cfg.twoStarScore) rating = 2;
            }
            for (int i = 0; i < _stars.Length; i++)
                _stars[i].color = i < rating ? Palette.AccentGold : new Color(1, 1, 1, 0.15f);
        }
    }
}
