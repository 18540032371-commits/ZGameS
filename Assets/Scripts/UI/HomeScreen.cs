using TMPro;
using UnityEngine;

namespace BlockStars
{
    public class HomeScreen : UIScreen
    {
        private TextMeshProUGUI _highScore;
        private TextMeshProUGUI _dailyStatus;

        protected override void Build()
        {
            const float textScale = 1.2f;
            const float btnScale = 1.1f;

            UIFactory.Text("Title", Root, StringKeys.Title, 78f * textScale, Palette.White,
                new Vector2(0, 560), new Vector2(1000, 120) * textScale, bold: true);
            UIFactory.Text("Subtitle", Root, StringKeys.Subtitle, 24f * textScale, new Color(1, 1, 1, 0.7f),
                new Vector2(0, 440), new Vector2(820, 80) * textScale);
            _highScore = UIFactory.Text("HighScore", Root, StringKeys.BestPrefix + "0", 34f * textScale, Palette.AccentGold,
                new Vector2(0, 330), new Vector2(600, 60) * textScale, bold: true);

            UIFactory.Button("PlayButton", Root, StringKeys.Play, new Vector2(420, 110) * btnScale, new Vector2(0, 60),
                Palette.ButtonPrimary, Palette.White, 42f * btnScale, () => Services.Game.StartGame(), Mathf.RoundToInt(28 * btnScale),
                UIFactory.BtnLevel1);

            UIFactory.Button("DailyChallenge", Root, StringKeys.DailyChallenge, new Vector2(320, 76) * btnScale, new Vector2(0, -90),
                Palette.ButtonSecondary, Palette.AccentGold, 24f * btnScale, OnDailyChallenge, Mathf.RoundToInt(20 * btnScale),
                UIFactory.BtnLevel1);
            _dailyStatus = UIFactory.Text("DailyStatus", Root, "", 18f * textScale, new Color(1f, 0.84f, 0.42f, 0.75f),
                new Vector2(0, -150), new Vector2(500, 36) * textScale);

            UIFactory.IconButton("SettingsButton", Root, SpriteFactory.Gear(64, Color.white), new Vector2(44, 44) * btnScale,
                new Vector2(80, 80) * btnScale, new Vector2(400, 840),
                Palette.PanelBg, Palette.White, () => Services.UI.OpenSettings(), Mathf.RoundToInt(40 * btnScale));

            UIFactory.Text("Version", Root, StringKeys.Version, 18f * textScale, new Color(1, 1, 1, 0.4f),
                new Vector2(470, -900), new Vector2(120, 40) * textScale);
        }

        private void OnDailyChallenge()
        {
            if (Services.Daily == null) return;
            if (Services.Daily.IsTodayCompleted())
            {
                Services.Popup.ShowMessage(
                    StringKeys.DailyDoneLine(Services.Daily.TodayCompletedScore()),
                    StringKeys.DailyChallenge);
                return;
            }

            var data = Services.Daily.PeekToday();
            Services.Popup.ShowConfirm(
                StringKeys.DailyChallenge,
                StringKeys.DailyBrief(data.TargetScore, data.FillCount),
                () => Services.Game.StartDailyChallenge(),
                null,
                StringKeys.Play,
                StringKeys.Cancel);
        }

        public override void SetVisible(bool visible, bool instant = false)
        {
            base.SetVisible(visible, instant);
            if (!visible || _highScore == null) return;
            _highScore.text = StringKeys.BestPrefix + (Services.Score != null ? Services.Score.Best : 0);
            if (_dailyStatus != null)
            {
                bool done = Services.Daily != null && Services.Daily.IsTodayCompleted();
                _dailyStatus.text = done ? StringKeys.DailyDoneLine(Services.Daily.TodayCompletedScore()) : "";
            }
        }
    }
}
