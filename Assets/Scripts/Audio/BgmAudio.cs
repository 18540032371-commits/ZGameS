using UnityEngine;

namespace BlockStars
{
    /// <summary>Loads loop BGM from Resources/bgm (built from bgm.mp3).</summary>
    public static class BgmAudio
    {
        private const string ResourceId = "bgm";

#if UNITY_EDITOR
        private const string EditorPath = "Assets/Scripts/Audio/bgm.mp3";
#endif

        public static AudioClip Load()
        {
            var clip = Resources.Load<AudioClip>(ResourceId);
#if UNITY_EDITOR
            if (clip == null)
                clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(EditorPath);
#endif
            if (clip == null)
                Debug.LogWarning("[BgmAudio] bgm.mp3 not found in Resources/bgm — BGM disabled.");
            return clip;
        }
    }
}
