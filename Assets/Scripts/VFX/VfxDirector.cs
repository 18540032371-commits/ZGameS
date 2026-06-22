using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Central VFX orchestrator: star-pop particles, screen shake, bloom-spike overlay, combo flash.</summary>
    public partial class VfxDirector : MonoBehaviour
    {
        private const string PoolKey = "starpop";
        private const string GlowKey = PlaceGlowEffect.PoolKey;
        private const string ShardKey = StarShardFlyEffect.PoolKey;
        private const string TrailKey = TrailDotEffect.PoolKey;
        private RectTransform _fxRoot;
        private RectTransform _shakeTarget;
        private Image _bloom;
        private ObjectPool _pool;
        private ColorPaletteSO _palette;
        private Coroutine _shake;
        private Coroutine _bloomCo;

        public void Init(RectTransform fxRoot, RectTransform shakeTarget, ObjectPool pool, ColorPaletteSO palette)
        {
            _fxRoot = fxRoot; _shakeTarget = shakeTarget; _pool = pool; _palette = palette;

            // bloom-spike emulation overlay (additive look via bright white over dark scene)
            var bgo = new GameObject("BloomSpike", typeof(RectTransform), typeof(Image));
            var brt = (RectTransform)bgo.transform;
            brt.SetParent(_fxRoot, false);
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one;
            brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;
            _bloom = bgo.GetComponent<Image>();
            _bloom.sprite = SpriteFactory.RadialGlow(256);
            _bloom.raycastTarget = false;
            _bloom.color = new Color(1, 1, 1, 0);

            var combo = gameObject.AddComponent<ComboEffect>();
            combo.Init(_fxRoot, palette);

            _pool.Register(PoolKey, CreateParticle, 24);
            _pool.Register(GlowKey, CreateGlow, 16);
            _pool.Register(ShardKey, CreateShard, 20);
            _pool.Register(TrailKey, CreateTrailDot, 40);

            EventBus.OnScreenShake += OnShake;
            EventBus.OnBloomSpike += OnBloom;
            EventBus.OnComboStarted += OnCombo;
        }

        private void OnDestroy()
        {
            EventBus.OnScreenShake -= OnShake;
            EventBus.OnBloomSpike -= OnBloom;
            EventBus.OnComboStarted -= OnCombo;
        }

        private Color GoldOrWhite()
        {
            Color gold = _palette != null ? _palette.AccentGold : Color.yellow;
            return Random.value < 0.5f ? gold : Color.white;
        }

        private GameObject CreateParticle()
        {
            var go = new GameObject("StarPop", typeof(RectTransform), typeof(Image), typeof(StarPopEffect));
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(16, 16);
            go.GetComponent<Image>().raycastTarget = false;
            return go;
        }

        private static GameObject CreateGlow()
        {
            var go = new GameObject("PlaceGlow", typeof(RectTransform), typeof(Image), typeof(PlaceGlowEffect));
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(48, 48);
            go.GetComponent<Image>().raycastTarget = false;
            return go;
        }

        private static GameObject CreateShard()
        {
            var go = new GameObject("ShardFly", typeof(RectTransform), typeof(Image), typeof(StarShardFlyEffect));
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(22, 22);
            return go;
        }

        private static GameObject CreateTrailDot()
        {
            var go = new GameObject("TrailDot", typeof(RectTransform), typeof(Image), typeof(TrailDotEffect));
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(8, 8);
            go.GetComponent<Image>().raycastTarget = false;
            return go;
        }

        private (Sprite sprite, Color color) ResolveStarVfx(int starIndex, Color fallback)
        {
            var stars = Services.StarSprites;
            Sprite sprite = stars?.Get(starIndex);
            Color color = stars != null ? stars.GetParticleColor(starIndex, fallback) : fallback;
            return (sprite, color);
        }

        /// <summary>Star supernova burst: sprite + sampled block color, spinning outward, with a core flash.</summary>
        public void StarPop(Vector3 worldPos, int starIndex, Color fallbackColor)
        {
            var (sprite, baseColor) = ResolveStarVfx(starIndex, fallbackColor);

            var flash = _pool.Get(PoolKey, _fxRoot);
            if (flash != null)
            {
                flash.transform.position = worldPos;
                flash.GetComponent<StarPopEffect>().Play(Vector2.zero, baseColor, 6f, 0.22f, 30f, 0f, 0f, sprite);
            }

            int count = 9;
            for (int i = 0; i < count; i++)
            {
                var go = _pool.Get(PoolKey, _fxRoot);
                if (go == null) return;
                go.transform.position = worldPos;
                float ang = (i / (float)count) * Mathf.PI * 2f + Random.Range(-0.35f, 0.35f);
                var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                bool useSprite = sprite != null && i % 3 != 0;
                Color c = useSprite ? baseColor : ColorUtil.Lighten(baseColor, Random.Range(0.1f, 0.3f));
                go.GetComponent<StarPopEffect>().Play(dir, c, Random.Range(45f, 80f), Random.Range(0.3f, 0.45f),
                    Random.Range(12f, 22f), Random.Range(-260f, 260f), Random.Range(30f, 60f), useSprite ? sprite : null);
            }
        }

        /// <summary>Rotating light ring on a newly placed cell.</summary>
        public void PlaceGlow(Vector3 worldPos, int starIndex, Color fallbackColor, float size)
        {
            var go = _pool.Get(GlowKey, _fxRoot);
            if (go == null) return;
            go.transform.position = worldPos;
            var (_, color) = ResolveStarVfx(starIndex, fallbackColor);
            go.GetComponent<PlaceGlowEffect>().Play(size, color);
        }

        /// <summary>Star shards with trails flying to the score HUD.</summary>
        public void ScoreShards(Vector3 fromWorld, int points, int starIndex, Color fallbackColor)
        {
            if (points <= 0) return;
            Vector3 target = Services.UI?.Game != null ? Services.UI.Game.ScoreFlyWorldPosition : fromWorld;
            var (sprite, color) = ResolveStarVfx(starIndex, fallbackColor);
            color = ColorUtil.Lighten(color, 0.2f);
            int count = Mathf.Clamp(Mathf.RoundToInt(points / 12f) + 5, 6, 16);
            float size = Mathf.Clamp(32f + points * 0.04f, 34f, 44f);
            for (int i = 0; i < count; i++)
            {
                var go = _pool.Get(ShardKey, _fxRoot);
                if (go == null) return;
                Vector2 jitter = Random.insideUnitCircle * 40f;
                Vector3 start = fromWorld + new Vector3(jitter.x, jitter.y, 0f);
                go.transform.position = start;
                float delay = i * 0.035f;
                StartCoroutine(PlayShardDelayed(go, start, target, color, sprite, delay, size));
            }
        }

        private IEnumerator PlayShardDelayed(GameObject go, Vector3 start, Vector3 end, Color color, Sprite sprite, float delay, float size)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            if (go == null || !go.activeInHierarchy) yield break;
            go.GetComponent<StarShardFlyEffect>().Play(start, end, color, sprite, size);
        }

        /// <summary>Small twinkle puff when a cluster is placed (doc V2).</summary>
        public void PlaceSparkle(Vector3 worldPos, int starIndex, Color fallbackColor)
        {
            var (sprite, baseColor) = ResolveStarVfx(starIndex, fallbackColor);
            int count = 4;
            for (int i = 0; i < count; i++)
            {
                var go = _pool.Get(PoolKey, _fxRoot);
                if (go == null) return;
                go.transform.position = worldPos;
                float ang = Random.Range(0f, Mathf.PI * 2f);
                var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                go.GetComponent<StarPopEffect>().Play(dir, baseColor, Random.Range(18f, 34f), 0.3f,
                    Random.Range(8f, 14f), Random.Range(-200f, 200f), 20f, sprite);
            }
        }

        /// <summary>Center supernova starburst when lines clear; scales with combo size.</summary>
        private void OnCombo(int lines)
        {
            int count = 6 + lines * 6;
            Color gold = _palette != null ? _palette.AccentGold : Color.yellow;
            for (int i = 0; i < count; i++)
            {
                var go = _pool.Get(PoolKey, _fxRoot);
                if (go == null) return;
                go.transform.position = _fxRoot.position;
                float ang = (i / (float)count) * Mathf.PI * 2f;
                var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Color c = lines >= 4 ? (Random.value < 0.5f ? gold : _palette.AccentCyan) : GoldOrWhite();
                go.GetComponent<StarPopEffect>().Play(dir, c, Random.Range(120f, 220f) + lines * 30f, Random.Range(0.5f, 0.8f),
                    Random.Range(16f, 28f), Random.Range(-300f, 300f), Random.Range(20f, 50f));
            }
        }

        private void OnShake(float amp, float dur)
        {
            if (_shake != null) StopCoroutine(_shake);
            _shake = StartCoroutine(ShakeRoutine(amp, dur));
        }

        private IEnumerator ShakeRoutine(float amp, float dur)
        {
            Vector2 origin = _shakeTarget.anchoredPosition;
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float decay = 1f - t / dur;
                float x = Mathf.Sin(t * 80f) * amp * decay;
                _shakeTarget.anchoredPosition = origin + new Vector2(x, 0f);
                yield return null;
            }
            _shakeTarget.anchoredPosition = origin;
            _shake = null;
        }

        private void OnBloom(float intensity)
        {
            if (_bloomCo != null) StopCoroutine(_bloomCo);
            _bloomCo = StartCoroutine(BloomRoutine(intensity));
        }

        private IEnumerator BloomRoutine(float intensity)
        {
            float peak = Mathf.Clamp01(intensity) * 0.35f;
            float t = 0f, up = 0.08f, down = 0.4f;
            while (t < up) { t += Time.unscaledDeltaTime; SetBloom(Mathf.Lerp(0, peak, t / up)); yield return null; }
            t = 0f;
            while (t < down) { t += Time.unscaledDeltaTime; SetBloom(Mathf.Lerp(peak, 0, t / down)); yield return null; }
            SetBloom(0f);
            _bloomCo = null;
        }

        private void SetBloom(float a)
        {
            var c = _palette != null ? _palette.AccentCyan : Color.white;
            c.a = a;
            _bloom.color = c;
        }
    }
}
