namespace BlockStars
{
    /// <summary>
    /// Minimal service locator populated by GameBootstrap. Avoids scene-reference wiring
    /// while keeping systems decoupled (they still communicate via EventBus where possible).
    /// </summary>
    public static class Services
    {
        public static BlockConfigSO BlockConfig;
        public static GameConfigSO GameConfig;
        public static ColorPaletteSO Palette;
        public static StarSpriteSO StarSprites;
        public static UIButtonSO UIButtons;

        public static GameManager Game;
        public static GridManager Grid;
        public static BlockSpawner Spawner;
        public static ScoreManager Score;
        public static DailyChallengeManager Daily;
        public static AudioManager Audio;
        public static AdManager Ads;
        public static UIManager UI;
        public static PopupManager Popup;
        public static ObjectPool Pool;
        public static VfxDirector Vfx;

        public static void Clear()
        {
            BlockConfig = null; GameConfig = null; Palette = null; StarSprites = null; UIButtons = null;
            Game = null; Grid = null; Spawner = null; Score = null; Daily = null;
            Audio = null; Ads = null; UI = null; Popup = null; Pool = null; Vfx = null;
        }
    }
}
