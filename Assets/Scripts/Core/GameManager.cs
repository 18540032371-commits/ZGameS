using UnityEngine;

namespace BlockStars
{
    public enum GameState { Loading, Home, Settings, Playing, Paused, GameOver }
    public enum GameMode { Normal, DailyChallenge }

    /// <summary>Top-level state machine and flow controller (doc §10.2).</summary>
    public class GameManager : MonoBehaviour
    {
        public GameState State { get; private set; } = GameState.Loading;
        public GameMode Mode { get; private set; } = GameMode.Normal;
        public bool IsPlaying => State == GameState.Playing;

        private bool _achievedNewBest;
        private bool _dailyWon;

        public void Init()
        {
            EventBus.OnGameOver += HandleGameOver;
            EventBus.OnNewHighScore += () => _achievedNewBest = true;
            EventBus.OnScoreChanged += CheckDailyTarget;
        }

        private void OnDestroy()
        {
            EventBus.OnGameOver -= HandleGameOver;
            EventBus.OnScoreChanged -= CheckDailyTarget;
        }

        public void Boot()
        {
            State = GameState.Loading;
            StartCoroutine(Services.UI.RunBoot(() => State = GameState.Home));
        }

        public void StartGame()
        {
            Mode = GameMode.Normal;
            Services.Daily?.ClearSession();
            BeginSession(null);
        }

        public void StartDailyChallenge()
        {
            Mode = GameMode.DailyChallenge;
            var data = Services.Daily.PeekToday();
            Services.Daily.IsActive = true;
            _dailyWon = false;
            BeginSession(data);
        }

        private void BeginSession(DailyChallengeData daily)
        {
            _achievedNewBest = false;
            GameBootstrap.Instance?.ApplyBoardLayout();
            Services.Score.ResetForNewGame();
            Services.Grid.ClearBoard();
            Services.Spawner.ClearSessionRng();

            if (daily != null)
            {
                Services.Grid.ApplyDailyLayout(daily.Cells);
                Services.Spawner.SetSessionRng(daily.SpawnRng());
                Services.UI.Game.SetDailyMode(daily.TargetScore, true);
            }
            else
                Services.UI.Game.SetDailyMode(0, false);

            Services.Ads.ResetSession();
            Services.UI.ShowGameScreen();
            StartCoroutine(Services.Grid.PlayEntrance());
            Services.Spawner.GenerateAll();
            if (daily != null)
                Services.Grid.CheckGameOver();
            Services.Ads.ShowBanner();
            State = GameState.Playing;
        }

        public void PauseGame()
        {
            if (State != GameState.Playing) return;
            State = GameState.Paused;
            Services.UI.ShowPause();
        }

        public void ResumeGame()
        {
            if (State != GameState.Paused) return;
            Services.UI.ClosePause();
            State = GameState.Playing;
        }

        public void RestartGame()
        {
            Services.UI.ClosePause();
            Services.UI.CloseGameOver();
            if (Mode == GameMode.DailyChallenge) StartDailyChallenge();
            else StartGame();
        }

        public void GoHome()
        {
            bool fromGameOver = State == GameState.GameOver;
            Services.UI.ClosePause();
            Services.UI.CloseGameOver();
            Services.Ads.HideBanner();
            Services.Daily?.ClearSession();
            Services.UI.Game.SetDailyMode(0, false);
            Mode = GameMode.Normal;

            if (fromGameOver)
                Services.Ads.NotifyGameOverForInterstitial(() => { });

            Services.UI.ShowHome();
            State = GameState.Home;
        }

        private void CheckDailyTarget(int score, int best)
        {
            if (Mode != GameMode.DailyChallenge || State != GameState.Playing || _dailyWon) return;
            var daily = Services.Daily?.Current;
            if (daily == null || score < daily.TargetScore) return;

            _dailyWon = true;
            Services.Daily.MarkCompleted(score);
            Services.Popup.ShowToast(StringKeys.DailyTargetReached);
            Services.Audio?.PlayDailyComplete();
            Haptics.Medium();
        }

        private void HandleGameOver()
        {
            if (State == GameState.GameOver) return;
            State = GameState.GameOver;
            Services.Ads.HideBanner();
            Services.Grid.DimStars(0.7f);
            Haptics.Medium();

            bool daily = Mode == GameMode.DailyChallenge;
            int target = daily && Services.Daily.Current != null ? Services.Daily.Current.TargetScore : 0;
            Services.UI.ShowGameOver(Services.Score.Score, Services.Score.Best, _achievedNewBest, daily, target, _dailyWon);
        }

        // --- Rewarded actions ---

        public void RequestContinue()
        {
            if (Mode == GameMode.DailyChallenge) return;
            Services.Ads.ShowRewardedContinue(
                onReward: () =>
                {
                    Services.Audio?.PlayContinue();
                    Services.UI.CloseGameOver();
                    Services.Grid.DimStars(1f);
                    Services.Spawner.ResetClusters();
                    Services.Ads.ShowBanner();
                    State = GameState.Playing;
                },
                onFail: () => Services.Popup.ShowToast(StringKeys.AdNotReady));
        }

        public void RequestUndo()
        {
            if (State != GameState.Playing) return;
            if (!Services.Spawner.CanUndo) { Services.Popup.ShowToast(StringKeys.NoUndo); return; }
            if (!Services.Ads.CanUndo) { Services.Popup.ShowToast(StringKeys.UndoLimit); return; }
            Services.Ads.ShowRewardedUndo(
                onReward: () => Services.Spawner.Undo(),
                onFail: () => Services.Popup.ShowToast(StringKeys.AdNotReady));
        }

        public void RequestShuffle()
        {
            if (State != GameState.Playing) return;
            if (!Services.Ads.CanShuffle) { Services.Popup.ShowToast(StringKeys.ShuffleLimit); return; }
            Services.Ads.ShowRewardedShuffle(
                onReward: () =>
                {
                    Services.Spawner.Shuffle();
                    Services.Grid.CheckGameOver();
                },
                onFail: () => Services.Popup.ShowToast(StringKeys.AdNotReady));
        }
    }
}
