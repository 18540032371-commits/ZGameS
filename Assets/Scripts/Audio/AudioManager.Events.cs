using UnityEngine;

namespace BlockStars
{
    public partial class AudioManager
    {
        private void WireEvents()
        {
            EventBus.OnComboStarted += OnCombo;
            EventBus.OnGameOver += OnGameOver;
            EventBus.OnNewHighScore += OnNewHighScore;
            EventBus.OnSelectorRefreshed += OnSelectorRefresh;
            EventBus.OnPlacementScore += OnPlacementScore;
            EventBus.OnLineClearScore += OnLineClearScore;
        }

        private void UnwireEvents()
        {
            EventBus.OnComboStarted -= OnCombo;
            EventBus.OnGameOver -= OnGameOver;
            EventBus.OnNewHighScore -= OnNewHighScore;
            EventBus.OnSelectorRefreshed -= OnSelectorRefresh;
            EventBus.OnPlacementScore -= OnPlacementScore;
            EventBus.OnLineClearScore -= OnLineClearScore;
        }

        private void OnCombo(int lines)
        {
            if (lines >= 4) PlaySfx("combo_supernova");
            else if (lines == 3) PlaySfx("combo3");
            else if (lines == 2) PlaySfx("combo2");
            else PlaySfx("clear_line");

            float target = Mathf.Min(1.22f, _baseMusicPitch + 0.04f * lines);
            if (_musicSource != null) _musicSource.pitch = target;
            CancelInvoke(nameof(ResetMusicPitch));
            Invoke(nameof(ResetMusicPitch), 1.4f);
        }

        private void OnGameOver() => PlaySfx("gameover");

        private void OnNewHighScore() => PlaySfx("new_best");

        private void OnSelectorRefresh()
        {
            if (SuppressSelectorRefreshSfx) { SuppressSelectorRefreshSfx = false; return; }
            PlaySfx("selector_refresh", 0.85f);
        }

        private void OnPlacementScore(int points)
        {
            if (points <= 0) return;
            if (Time.unscaledTime - _lastScoreTick < 0.05f) return;
            _lastScoreTick = Time.unscaledTime;
            PlaySfx("score_tick", 0.7f);
        }

        private void OnLineClearScore(int total, int streak)
        {
            if (total <= 0) return;
            PlaySfx("score_bonus", Mathf.Clamp(total / 120f, 0.35f, 0.9f));
        }

        private void ResetMusicPitch()
        {
            if (_musicSource != null) _musicSource.pitch = _baseMusicPitch;
        }

        public void PlayPanelOpen() => PlaySfx("panel_open");
        public void PlayPanelClose() => PlaySfx("panel_close");
        public void PlayPauseIn() => PlaySfx("pause_in");
        public void PlayPauseOut() => PlaySfx("pause_out");
        public void PlayEnterGame() => PlaySfx("enter_game", 0.75f);
        public void PlayUndo() => PlaySfx("undo");
        public void PlayShuffle() => PlaySfx("shuffle");
        public void PlayContinue() => PlaySfx("continue");
        public void PlayDailyComplete() => PlaySfx("daily_complete");
        public void PlayToast() => PlaySfx("toast", 0.65f);
    }
}
