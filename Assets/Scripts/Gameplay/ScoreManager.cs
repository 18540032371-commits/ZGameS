using UnityEngine;

namespace BlockStars
{
    /// <summary>Scoring, combo, cosmic streak and high-score persistence (doc §3.3).</summary>
    public class ScoreManager : MonoBehaviour
    {
        public const string HighScoreKey = "BlockStars_HighScore";

        public int Score { get; private set; }
        public int Best { get; private set; }
        public int Streak { get; private set; }

        private GameConfigSO _config;
        private bool _newBestRaised;

        private int _undoScore, _undoStreak;

        public void Init(GameConfigSO config)
        {
            _config = config;
            Best = PlayerPrefs.GetInt(HighScoreKey, 0);
            EventBus.OnPlacementScore += OnPlacement;
        }

        private void OnDestroy()
        {
            EventBus.OnPlacementScore -= OnPlacement;
        }

        public void ResetForNewGame()
        {
            Score = 0;
            Streak = 0;
            _newBestRaised = false;
            EventBus.OnScoreChanged?.Invoke(Score, Best);
            EventBus.OnStreakChanged?.Invoke(0);
        }

        private void OnPlacement(int points)
        {
            Score += points;
            CheckBest();
            EventBus.OnScoreChanged?.Invoke(Score, Best);
        }

        /// <summary>Called by GridManager the moment a placement clears ≥1 line.</summary>
        public void OnLinesCleared(int totalLines)
        {
            Streak++;
            EventBus.OnStreakChanged?.Invoke(Streak);
        }

        public void OnNoClear()
        {
            if (Streak != 0)
            {
                Streak = 0;
                EventBus.OnStreakChanged?.Invoke(0);
            }
        }

        public void AwardLineScore(int cellsCleared, int totalLines, Vector3 worldCenter)
        {
            int lineBonus = cellsCleared * _config.perCellLineValue * _config.LineMultiplier(totalLines);
            float streakMult = _config.StreakMultiplier(Streak);
            int total = Mathf.RoundToInt(lineBonus * streakMult);
            Score += total;
            CheckBest();

            EventBus.OnLineClearScore?.Invoke(total, Streak);
            EventBus.OnScoreChanged?.Invoke(Score, Best);

            string suffix = streakMult > 1f ? $"  x{streakMult:0.#}" : "";
            Color shardColor = Services.Palette != null ? Services.Palette.AccentGold : Color.yellow;
            Services.Vfx?.ScoreShards(worldCenter, total, -1, shardColor);
            Services.UI?.ShowFloatingScore(worldCenter, "+" + total + suffix, shardColor);
        }

        private void CheckBest()
        {
            if (Score > Best)
            {
                Best = Score;
                PlayerPrefs.SetInt(HighScoreKey, Best);
                PlayerPrefs.Save();
                if (!_newBestRaised)
                {
                    _newBestRaised = true;
                    EventBus.OnNewHighScore?.Invoke();
                }
            }
        }

        public void SaveUndoPoint()
        {
            _undoScore = Score;
            _undoStreak = Streak;
        }

        public void RestoreUndoPoint()
        {
            Score = _undoScore;
            Streak = _undoStreak;
            EventBus.OnScoreChanged?.Invoke(Score, Best);
            EventBus.OnStreakChanged?.Invoke(Streak);
        }
    }
}
