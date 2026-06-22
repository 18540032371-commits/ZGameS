using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BlockStars
{
    /// <summary>Builds the procedural SFX table + music loop and plays them. Volumes via PlayerPrefs.</summary>
    public partial class AudioManager : MonoBehaviour
    {
        private readonly Dictionary<string, AudioClip> _sfx = new Dictionary<string, AudioClip>();
        private AudioSource _sfxSource;
        private AudioSource _musicSource;
        private float _baseMusicPitch = 1f;
        private float _lastScoreTick;
        public bool SuppressSelectorRefreshSfx;

        public const string MusicVolKey = "MusicVol";
        public const string SfxVolKey = "SFXVol";

        public void Init()
        {
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;

            BuildSfx();
            _musicSource.loop = true;
            _musicSource.priority = 0;
            _musicSource.spatialBlend = 0f;
            ApplyVolumes();
            WireEvents();
        }

        private void OnDestroy() => UnwireEvents();

        public void PlaySfx(string name, float scale = 1f)
        {
            if (_sfxSource == null) return;
            if (_sfx.TryGetValue(name, out var clip) && clip != null)
                _sfxSource.PlayOneShot(clip, Mathf.Clamp01(scale));
        }

        public void PlayMusic()
        {
            if (_musicSource == null) return;
            EnsureMusicClip();
            if (_musicSource.clip == null) return;
            _musicSource.loop = true;
            if (!_musicSource.isPlaying)
                _musicSource.Play();
        }

        public IEnumerator PrepareMusicRoutine()
        {
            yield return null;
            EnsureMusicClip();
            PlayMusic();
        }

        private void EnsureMusicClip()
        {
            if (_musicSource == null || _musicSource.clip != null) return;
            _musicSource.clip = BgmAudio.Load();
        }

        public void ApplyVolumes()
        {
            float music = PlayerPrefs.GetFloat(MusicVolKey, 0.7f);
            float sfx = PlayerPrefs.GetFloat(SfxVolKey, 0.8f);
            if (_musicSource != null) _musicSource.volume = music;
            if (_sfxSource != null) _sfxSource.volume = sfx;
        }

        private void BuildSfx()
        {
            // --- Drag & place ---
            _sfx["drag_start"] = SynthAudio.Pluck("drag_start", 392f, 0.09f, 0.32f);
            _sfx["drag_tick"] = SynthAudio.Pluck("drag_tick", 587f, 0.05f, 0.22f);
            _sfx["place"] = SynthAudio.WarmPlace("place", 329.63f, 0.12f, 0.46f);
            _sfx["invalid"] = SynthAudio.NoiseBurst("invalid", 0.09f, 0.28f, 0.22f);

            // --- Line clear & combo ---
            _sfx["clear_single"] = SynthAudio.Chime("clear_single", 440f, 0.1f, 0.38f);
            _sfx["clear_line"] = SynthAudio.Arpeggio("clear_line", new[] { 523f, 659f, 784f, 988f }, 0.055f);
            _sfx["combo2"] = SynthAudio.Arpeggio("combo2", new[] { 523f, 659f, 784f }, 0.065f);
            _sfx["combo3"] = SynthAudio.Arpeggio("combo3", new[] { 523f, 622f, 740f, 880f }, 0.05f);
            _sfx["combo_supernova"] = SynthAudio.Arpeggio("combo_supernova",
                new[] { 523f, 659f, 784f, 988f, 1175f, 1319f }, 0.038f, Wave.Triangle, 0.48f);

            // --- Score & streak ---
            _sfx["score_tick"] = SynthAudio.Pluck("score_tick", 880f, 0.04f, 0.18f);
            _sfx["score_bonus"] = SynthAudio.Chime("score_bonus", 659.25f, 0.14f, 0.3f);
            _sfx["streak_fire"] = SynthAudio.Arpeggio("streak_fire", new[] { 587f, 740f, 880f, 1047f }, 0.048f);
            _sfx["streak_burst"] = SynthAudio.Arpeggio("streak_burst",
                new[] { 587f, 698f, 880f, 1047f, 1175f, 1319f }, 0.036f, Wave.Triangle, 0.45f);

            // --- UI ---
            _sfx["button"] = SynthAudio.Blip("button", 740f, 880f, 0.05f, 0.34f);
            _sfx["panel_open"] = SynthAudio.Blip("panel_open", 523f, 659f, 0.1f, 0.3f);
            _sfx["panel_close"] = SynthAudio.Blip("panel_close", 659f, 523f, 0.09f, 0.28f);
            _sfx["toast"] = SynthAudio.Pluck("toast", 1047f, 0.035f, 0.14f);
            _sfx["pause_in"] = SynthAudio.Sweep("pause_in", 440f, 330f, 0.18f, Wave.Sine, 0.26f);
            _sfx["pause_out"] = SynthAudio.Sweep("pause_out", 330f, 440f, 0.16f, Wave.Sine, 0.26f);

            // --- Game flow ---
            _sfx["selector_refresh"] = SynthAudio.Arpeggio("selector_refresh",
                new[] { 392f, 494f, 587f, 740f }, 0.045f, Wave.Sine, 0.32f);
            _sfx["enter_game"] = SynthAudio.Sweep("enter_game", 220f, 440f, 0.35f, Wave.Sine, 0.22f);
            _sfx["undo"] = SynthAudio.Sweep("undo", 523f, 349f, 0.22f, Wave.Triangle, 0.34f);
            _sfx["shuffle"] = SynthAudio.Arpeggio("shuffle",
                new[] { 740f, 880f, 659f, 988f, 784f }, 0.04f, Wave.Sine, 0.3f);
            _sfx["continue"] = SynthAudio.Arpeggio("continue", new[] { 392f, 494f, 587f, 784f, 988f }, 0.07f);
            _sfx["gameover"] = SynthAudio.Sweep("gameover", 392f, 165f, 0.75f, Wave.Saw, 0.36f);
            _sfx["new_best"] = SynthAudio.Arpeggio("new_best", new[] { 523f, 659f, 784f, 1047f, 1319f }, 0.09f);
            _sfx["daily_complete"] = SynthAudio.Arpeggio("daily_complete",
                new[] { 440f, 554f, 659f, 880f }, 0.08f, Wave.Sine, 0.4f);
        }
    }
}
