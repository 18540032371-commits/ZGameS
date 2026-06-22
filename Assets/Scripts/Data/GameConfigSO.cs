using UnityEngine;

namespace BlockStars
{
    /// <summary>Numeric tuning (doc §3.3, §11). All gameplay numbers live here.</summary>
    [CreateAssetMenu(fileName = "GameConfigSO", menuName = "BlockStars/GameConfig")]
    public class GameConfigSO : ScriptableObject
    {
        [Header("Board")]
        public int gridSize = 8;

        [Header("Line scoring")]
        public int perCellLineValue = 10;

        [Header("Streak multiplier table (index = streak count, clamped)")]
        public float[] streakMultipliers = { 1f, 1f, 1.5f, 2f, 3f, 5f };

        [Header("Streak banner tiers")]
        public int onFireStreak = 3;
        public int starburstStreak = 5;

        [Header("Star thresholds for game-over rating")]
        public int twoStarScore = 1500;
        public int threeStarScore = 4000;

        [Header("Daily challenge (scaled by personal best)")]
        public int dailySkillFloor = 500;
        public int dailyBaseFill = 14;
        public float dailyFillPerBestPoint = 0.005f;
        public int dailyMinFill = 10;
        public int dailyMaxFill = 26;
        public float dailyTargetRatio = 0.35f;
        public float dailyTargetMaxRatio = 0.75f;
        public int dailyTargetMin = 350;

        [Header("Ad limits")]
        public int interstitialEveryNGameOvers = 5;
        public int undoPerSession = 5;
        public int shufflePerSession = 3;

        public int LineMultiplier(int lines)
        {
            switch (lines)
            {
                case 1: return 1;
                case 2: return 2;
                case 3: return 4;
                default: return 8;
            }
        }

        public float StreakMultiplier(int streak)
        {
            if (streak <= 0) return 1f;
            int i = Mathf.Min(streak, streakMultipliers.Length - 1);
            return streakMultipliers[i];
        }

        public static GameConfigSO CreateDefault() => CreateInstance<GameConfigSO>();
    }
}
