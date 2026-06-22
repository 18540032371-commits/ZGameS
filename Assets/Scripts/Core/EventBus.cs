using System;
using UnityEngine;

namespace BlockStars
{
    /// <summary>
    /// Static, decoupled event hub. Gameplay raises events; VFX/Audio/UI/Score subscribe.
    /// Reset() is called on a fresh game boot to avoid stale listeners after domain reload is off.
    /// </summary>
    public static class EventBus
    {
        // --- Scoring ---
        public static Action<int> OnPlacementScore;          // raw placement points
        public static Action<int, int> OnLineClearScore;     // total line score, streak count
        public static Action<int, int> OnScoreChanged;       // current score, best score

        // --- Gameplay flow ---
        public static Action<BlockPiece, int, int> OnBlockPlaced; // piece, originRow, originCol
        public static Action<int> OnComboStarted;            // number of lines cleared this placement
        public static Action<int, Color> OnCellCleared;      // flat index (row*8+col), star color
        public static Action OnSelectorRefreshed;
        public static Action OnGameOver;
        public static Action OnNewHighScore;

        // --- Streak banners ---
        public static Action<int> OnStreakChanged;           // streak tier

        // --- Juice triggers ---
        public static Action<Vector2, int, int> OnLinesClearedAt; // screen pos, lineCount, cellsCleared
        public static Action<float> OnBloomSpike;            // intensity 0..1
        public static Action<float, float> OnScreenShake;    // amplitude px, duration s

        public static void Reset()
        {
            OnPlacementScore = null;
            OnLineClearScore = null;
            OnScoreChanged = null;
            OnBlockPlaced = null;
            OnComboStarted = null;
            OnCellCleared = null;
            OnSelectorRefreshed = null;
            OnGameOver = null;
            OnNewHighScore = null;
            OnStreakChanged = null;
            OnLinesClearedAt = null;
            OnBloomSpike = null;
            OnScreenShake = null;
        }
    }
}
