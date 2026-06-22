using UnityEngine;

namespace BlockStars
{
    /// <summary>Device vibration gated by the Settings toggles (doc §6.3). No-op on desktop.</summary>
    public static class Haptics
    {
        private static bool VibrationOn => PlayerPrefs.GetInt("Vibration", 1) == 1;
        private static bool HapticOn => PlayerPrefs.GetInt("Haptic", 1) == 1;

        public static void Light()
        {
            if (!HapticOn) return;
            Vibrate();
        }

        public static void Medium()
        {
            if (!VibrationOn) return;
            Vibrate();
        }

        private static void Vibrate()
        {
#if UNITY_ANDROID || UNITY_IOS
            try { Handheld.Vibrate(); } catch { }
#endif
        }
    }
}
