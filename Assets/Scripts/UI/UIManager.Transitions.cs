using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace BlockStars
{
    public partial class UIManager
    {
        public IEnumerator RunBoot(Action onDone)
        {
            Loading.SetVisible(true, true);
            yield return null;
            if (Services.Audio != null)
                yield return Services.Audio.PrepareMusicRoutine();
            yield return Loading.RunFill(LoadingScreen.MinDuration);
            yield return Ease.Alpha(Loading.Group, 1f, 0f, 0.5f, Ease.OutCubic);
            Loading.SetVisible(false, true);
            ShowHome();
            onDone?.Invoke();
        }

        public void ShowHome()
        {
            Game.SetVisible(false);
            Services.Audio?.PlayMusic();
            StartCoroutine(FadeIn(Home, 0.4f));
        }

        public void ShowGameScreen()
        {
            Home.SetVisible(false);
            Services.Audio?.PlayMusic();
            Services.Audio?.PlayEnterGame();
            StartCoroutine(FadeIn(Game, 0.4f));
        }

        public void OpenSettings()
        {
            Settings.SetVisible(true);
            Settings.Group.alpha = 1f;
            Services.Audio?.PlayPanelOpen();
            StartCoroutine(Ease.Scale(Settings.PanelRect, Vector3.one * 0.6f, Vector3.one, 0.35f, Ease.OutBack));
        }

        public void CloseSettings()
        {
            Services.Audio?.PlayPanelClose();
            StartCoroutine(FadeOut(Settings, 0.2f));
        }

        public void ShowPause()
        {
            Pause.SetVisible(true);
            Pause.Group.alpha = 1f;
            Services.Audio?.PlayPauseIn();
            StartCoroutine(Ease.Scale(Pause.PanelRect, Vector3.one * 0.6f, Vector3.one, 0.35f, Ease.OutBack));
        }

        public void ClosePause()
        {
            Services.Audio?.PlayPauseOut();
            StartCoroutine(FadeOut(Pause, 0.2f));
        }

        public void ShowGameOver(int score, int best, bool newBest, bool dailyMode = false, int target = 0, bool dailyWon = false)
        {
            GameOver.Refresh(score, best, newBest, dailyMode, target, dailyWon);
            GameOver.SetVisible(true);
            GameOver.Group.alpha = 1f;
            StartCoroutine(Ease.Scale(GameOver.PanelRect, Vector3.one * 0.5f, Vector3.one, 0.55f, Ease.OutBounce));
        }

        public void CloseGameOver() => StartCoroutine(FadeOut(GameOver, 0.3f));

        private IEnumerator FadeIn(UIScreen s, float dur)
        {
            s.SetVisible(true);
            yield return Ease.Alpha(s.Group, 0f, 1f, dur, Ease.OutCubic);
        }

        private IEnumerator FadeOut(UIScreen s, float dur)
        {
            yield return Ease.Alpha(s.Group, s.Group.alpha, 0f, dur, Ease.OutCubic);
            s.SetVisible(false, true);
        }

        // --- Juice ---

        private void ShowComboText(int lines)
        {
            if (lines < 2) return;
            string txt = lines >= 4 ? StringKeys.Supernova : (lines == 3 ? StringKeys.ComboThree : StringKeys.ComboTwo);
            _comboText.text = txt;
            _comboText.color = lines >= 4 ? _palette.AccentCyan : _palette.AccentGold;
            _comboText.gameObject.SetActive(true);
            StartCoroutine(PopAndFade(_comboText, 1.6f, 1.2f));
            if (lines >= 4) StartCoroutine(RainbowText(_comboText, 1.7f));
        }

        private void ShowStreakBanner(int streak)
        {
            var cfg = Services.GameConfig;
            if (cfg == null) return;
            if (streak >= cfg.starburstStreak)
            {
                _streakBanner.text = StringKeys.Starburst;
                Services.Audio?.PlaySfx("streak_burst");
            }
            else if (streak == cfg.onFireStreak)
            {
                _streakBanner.text = StringKeys.OnFire;
                Services.Audio?.PlaySfx("streak_fire");
            }
            else return;

            _streakBanner.gameObject.SetActive(true);
            StartCoroutine(PopAndFade(_streakBanner, 1.4f, 1.1f));
        }

        private IEnumerator RainbowText(TextMeshProUGUI tmp, float dur)
        {
            float t = 0f;
            while (t < dur && tmp.gameObject.activeSelf)
            {
                t += Time.unscaledDeltaTime;
                float hue = Mathf.Repeat(t * 240f, 360f);
                float a = tmp.color.a;
                var c = ColorUtil.FromHsl(hue, 0.85f, 0.65f); c.a = a;
                tmp.color = c;
                yield return null;
            }
        }

        private IEnumerator PopAndFade(TextMeshProUGUI tmp, float overshoot, float settle)
        {
            var rt = (RectTransform)tmp.transform;
            var c = tmp.color; c.a = 1f; tmp.color = c;
            yield return Ease.Scale(rt, Vector3.zero, Vector3.one * overshoot, 0.25f, Ease.OutBack);
            yield return Ease.Scale(rt, Vector3.one * overshoot, Vector3.one * settle, 0.15f, Ease.OutCubic);
            yield return new WaitForSecondsRealtime(0.6f);
            float t = 0f;
            while (t < 0.3f)
            {
                t += Time.unscaledDeltaTime;
                c.a = 1f - t / 0.3f; tmp.color = c;
                yield return null;
            }
            tmp.gameObject.SetActive(false);
        }

        private IEnumerator NewBestBurst()
        {
            Services.Vfx?.StarPop(FxRoot.position, -1, _palette.AccentGold);
            var tmp = UIFactory.Text("NewBestBurst", FxRoot, StringKeys.NewBest, 60f, _palette.AccentGold,
                new Vector2(0, 80), new Vector2(800, 120), bold: true);
            var rt = (RectTransform)tmp.transform;
            yield return Ease.Scale(rt, Vector3.zero, Vector3.one * 1.5f, 0.5f, Ease.OutBack);
            yield return Ease.Scale(rt, Vector3.one * 1.5f, Vector3.one * 1.2f, 0.2f, Ease.OutCubic);
            yield return new WaitForSecondsRealtime(1.6f);
            yield return Ease.Scale(rt, Vector3.one * 1.2f, Vector3.zero, 0.3f, Ease.InCubic);
            Destroy(tmp.gameObject);
        }
    }
}
