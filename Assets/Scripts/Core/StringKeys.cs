namespace BlockStars
{
    /// <summary>
    /// ALL user-facing English UI text. Never hardcode strings elsewhere.
    /// Keeps copy centralized and prevents garbled text.
    /// </summary>
    public static class StringKeys
    {
        // Branding
        public const string Title = "BLOCK STARS";
        public const string Tagline = "Align the stars. Light the sky.";
        public const string Subtitle = "Drag clusters. Complete constellations. Beat your score!";
        public const string Version = "v1.0";

        // Home
        public const string Play = "PLAY";
        public const string DailyChallenge = "DAILY CHALLENGE";
        public const string BestPrefix = "BEST: ";

        // Daily challenge
        public const string Target = "TARGET";
        public const string DailyTargetReached = "Daily target reached!";
        public const string DailyComplete = "CHALLENGE COMPLETE!";
        public const string DailyFailed = "CHALLENGE FAILED";
        public const string DailyAlreadyDone = "Today's challenge is already complete.";
        public static string TargetLine(int t) => "TARGET: " + t;
        public static string DailyBrief(int target, int fill) =>
            "Reach " + target + " points on a board with " + fill + " preset stars.\nScaled to your personal best.";
        public static string DailyDoneLine(int score) => "Completed with " + score + " points.";

        // HUD
        public const string Score = "SCORE";
        public const string Best = "BEST";
        public const string DragToPlace = "DRAG TO PLACE";
        public const string Undo = "UNDO";
        public const string Shuffle = "SHUFFLE";

        // Settings
        public const string Settings = "SETTINGS";
        public const string Music = "Music";
        public const string Sfx = "SFX";
        public const string Vibration = "Vibration";
        public const string Haptic = "Haptic Feedback";
        public const string Credits = "Block Stars v1.0";
        public const string PrivacyPolicy = "PRIVACY POLICY";

        // Pause
        public const string Paused = "PAUSED";
        public const string Resume = "RESUME";
        public const string Restart = "RESTART";
        public const string Home = "HOME";

        // Game over
        public const string GameOver = "GAME OVER";
        public const string NewBest = "NEW BEST!";
        public const string WatchToContinue = "WATCH TO CONTINUE";
        public static string ScoreLine(int s) => "SCORE: " + s;
        public static string BestLine(int s) => "BEST: " + s;

        // Combo / streak banners
        public const string ComboTwo = "COMBO x2!";
        public const string ComboThree = "COMBO x3!";
        public const string Supernova = "SUPERNOVA!";
        public const string OnFire = "ON FIRE!";
        public const string Starburst = "STARBURST!";

        // Generic popup / toast
        public const string Ok = "OK";
        public const string Cancel = "CANCEL";
        public const string Notice = "NOTICE";
        public const string NoUndo = "Nothing to undo.";
        public const string UndoLimit = "No undos left this session.";
        public const string ShuffleLimit = "No shuffles left this session.";
        public const string AdNotReady = "Ad not ready. Try again shortly.";
        public const string ComingSoon = "Coming soon!";

        // Loading tips
        public static readonly string[] Tips =
        {
            "Tip: Clear multiple lines at once for a SUPERNOVA combo.",
            "Tip: Keep clearing lines in a row to build a cosmic streak.",
            "Tip: Save large clusters room — the Galaxy needs 3x3 space.",
            "Tip: Plan ahead, the board never slides down.",
            "Tip: A full row AND column clears even more stars."
        };
    }
}
