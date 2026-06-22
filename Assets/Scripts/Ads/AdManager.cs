using System;
using System.Collections;
using UnityEngine;

namespace BlockStars
{
    /// <summary>
    /// 5 ad placements (doc §9). Ships with a non-blocking MOCK provider so the full reward
    /// flow works in-editor. Swap MockAdProvider for a real AdMob implementation of IAdProvider
    /// (Google Mobile Ads SDK) for production — gameplay never depends on a successful load.
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        public bool testMode = true;

        private IAdProvider _provider;
        private GameConfigSO _config;
        private int _gameOverCount;
        private int _undoUsed;
        private int _shuffleUsed;

        public void Init(GameConfigSO config)
        {
            _config = config;
            _provider = new MockAdProvider(this);
            _provider.Initialize();
            _provider.LoadBanner();
            _provider.LoadInterstitial();
            _provider.LoadRewarded();
        }

        public void ResetSession()
        {
            _undoUsed = 0;
            _shuffleUsed = 0;
        }

        public void ShowBanner() => _provider.ShowBanner();
        public void HideBanner() => _provider.HideBanner();

        public void NotifyGameOverForInterstitial(Action onClosed)
        {
            _gameOverCount++;
            if (_gameOverCount % Mathf.Max(1, _config.interstitialEveryNGameOvers) == 0)
                _provider.ShowInterstitial(onClosed);
            else
                onClosed?.Invoke();
        }

        public void ShowRewardedContinue(Action onReward, Action onFail)
        {
            RequestRewarded(onReward, onFail);
        }

        public bool CanUndo => _undoUsed < _config.undoPerSession;
        public bool CanShuffle => _shuffleUsed < _config.shufflePerSession;

        public void ShowRewardedUndo(Action onReward, Action onFail)
        {
            if (!CanUndo) { onFail?.Invoke(); return; }
            RequestRewarded(() => { _undoUsed++; onReward?.Invoke(); }, onFail);
        }

        public void ShowRewardedShuffle(Action onReward, Action onFail)
        {
            if (!CanShuffle) { onFail?.Invoke(); return; }
            RequestRewarded(() => { _shuffleUsed++; onReward?.Invoke(); }, onFail);
        }

        private void RequestRewarded(Action onReward, Action onFail)
        {
            if (_provider.IsRewardedReady)
            {
                _provider.ShowRewarded(onReward, onFail);
            }
            else
            {
                // never block gameplay: in test mode grant immediately, else fail gracefully
                if (testMode) onReward?.Invoke();
                else onFail?.Invoke();
                _provider.LoadRewarded();
            }
        }
    }

    public interface IAdProvider
    {
        bool IsRewardedReady { get; }
        void Initialize();
        void LoadBanner();
        void ShowBanner();
        void HideBanner();
        void LoadInterstitial();
        void ShowInterstitial(Action onClosed);
        void LoadRewarded();
        void ShowRewarded(Action onReward, Action onFail);
    }

    /// <summary>Simulated ads for development. Logs placements and grants rewards after a short delay.</summary>
    public class MockAdProvider : IAdProvider
    {
        private readonly MonoBehaviour _host;
        public bool IsRewardedReady { get; private set; }

        public MockAdProvider(MonoBehaviour host) { _host = host; }

        public void Initialize() => Debug.Log("[Ads] Mock provider initialized");
        public void LoadBanner() => Debug.Log("[Ads] Banner loaded");
        public void ShowBanner() => Debug.Log("[Ads] Banner shown");
        public void HideBanner() => Debug.Log("[Ads] Banner hidden");
        public void LoadInterstitial() => Debug.Log("[Ads] Interstitial loaded");

        public void ShowInterstitial(Action onClosed)
        {
            Debug.Log("[Ads] Interstitial shown");
            _host.StartCoroutine(After(0.2f, onClosed));
        }

        public void LoadRewarded()
        {
            IsRewardedReady = false;
            _host.StartCoroutine(After(0.3f, () => IsRewardedReady = true));
        }

        public void ShowRewarded(Action onReward, Action onFail)
        {
            Debug.Log("[Ads] Rewarded shown");
            IsRewardedReady = false;
            _host.StartCoroutine(After(0.2f, () => { onReward?.Invoke(); LoadRewarded(); }));
        }

        private IEnumerator After(float s, Action cb)
        {
            yield return new WaitForSecondsRealtime(s);
            cb?.Invoke();
        }
    }
}
