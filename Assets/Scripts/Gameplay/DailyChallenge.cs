using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlockStars
{
    public struct DailyCell
    {
        public int row, col;
        public float hue;
    }

    /// <summary>Deterministic daily level derived from calendar date + personal best score.</summary>
    public class DailyChallengeData
    {
        public int DateKey;
        public int Seed;
        public int SpawnSeed;
        public int TargetScore;
        public int FillCount;
        public readonly List<DailyCell> Cells = new List<DailyCell>();

        public System.Random SpawnRng() => new System.Random(SpawnSeed);
    }

    /// <summary>Builds and tracks today's challenge (doc: daily level from historical best).</summary>
    public class DailyChallengeManager : MonoBehaviour
    {
        public const string CompletedDateKey = "BlockStars_DailyCompletedDate";
        public const string CompletedScoreKey = "BlockStars_DailyCompletedScore";

        public DailyChallengeData Current { get; private set; }
        public bool IsActive { get; set; }
        public bool WonToday { get; private set; }

        public DailyChallengeData GenerateToday(int bestScore, GameConfigSO cfg, BlockConfigSO blocks)
        {
            int dateKey = TodayKey();
            int skill = Mathf.Max(bestScore, cfg.dailySkillFloor);
            int baseSeed = unchecked(dateKey * 1009 + skill * 7919);
            int fillCount = ComputeFillCount(skill, cfg);
            int target = ComputeTarget(skill, cfg);

            DailyChallengeData data = null;
            for (int attempt = 0; attempt < 48; attempt++)
            {
                if (attempt > 0 && attempt % 10 == 0 && fillCount > cfg.dailyMinFill)
                    fillCount--;

                int layoutSeed = unchecked(baseSeed + attempt * 1337);
                if (!TryBuild(layoutSeed, fillCount, target, dateKey, cfg, blocks, out data))
                    continue;
                break;
            }

            if (data == null)
                data = BuildFallback(baseSeed, target, dateKey, cfg, blocks);

            Current = data;
            return data;
        }

        public DailyChallengeData PeekToday()
        {
            if (Current != null && Current.DateKey == TodayKey()) return Current;
            return GenerateToday(Services.Score.Best, Services.GameConfig, Services.BlockConfig);
        }

        public bool IsTodayCompleted() => PlayerPrefs.GetInt(CompletedDateKey, 0) == TodayKey();

        public int TodayCompletedScore() => PlayerPrefs.GetInt(CompletedScoreKey, 0);

        public void MarkCompleted(int score)
        {
            WonToday = true;
            PlayerPrefs.SetInt(CompletedDateKey, TodayKey());
            PlayerPrefs.SetInt(CompletedScoreKey, score);
            PlayerPrefs.Save();
        }

        public void ClearSession() { IsActive = false; }

        public static int TodayKey()
        {
            var now = DateTime.Now;
            return now.Year * 10000 + now.Month * 100 + now.Day;
        }

        private static bool TryBuild(int layoutSeed, int fillCount, int target, int dateKey,
            GameConfigSO cfg, BlockConfigSO blocks, out DailyChallengeData data)
        {
            data = new DailyChallengeData { DateKey = dateKey, Seed = layoutSeed, TargetScore = target };
            if (!DailyChallengeLayout.TryPlaceLayout(layoutSeed, fillCount, cfg.gridSize, blocks,
                    data.Cells, out _, out int spawnSeed))
                return false;

            data.SpawnSeed = spawnSeed;
            data.FillCount = data.Cells.Count;
            return true;
        }

        private static DailyChallengeData BuildFallback(int baseSeed, int target, int dateKey,
            GameConfigSO cfg, BlockConfigSO blocks)
        {
            int fill = cfg.dailyMinFill;
            for (int attempt = 0; attempt < 24; attempt++)
            {
                int layoutSeed = unchecked(baseSeed + 0xBAD5EED + attempt * 911);
                if (TryBuild(layoutSeed, fill, target, dateKey, cfg, blocks, out var data))
                    return data;
                fill = Mathf.Max(6, fill - 1);
            }

            var sparse = new DailyChallengeData
            {
                DateKey = dateKey,
                Seed = baseSeed,
                TargetScore = target,
                FillCount = 0,
                SpawnSeed = baseSeed ^ 0x5DEECE66
            };
            return sparse;
        }

        private static int ComputeFillCount(int skill, GameConfigSO cfg)
        {
            int fill = cfg.dailyBaseFill + Mathf.RoundToInt(skill * cfg.dailyFillPerBestPoint);
            return Mathf.Clamp(fill, cfg.dailyMinFill, cfg.dailyMaxFill);
        }

        private static int ComputeTarget(int skill, GameConfigSO cfg)
        {
            int target = Mathf.RoundToInt(skill * cfg.dailyTargetRatio);
            target = Mathf.Max(cfg.dailyTargetMin, target);
            int cap = Mathf.RoundToInt(skill * cfg.dailyTargetMaxRatio);
            if (cap > 0) target = Mathf.Min(target, cap);
            return Mathf.Max(target, cfg.dailyTargetMin);
        }
    }
}
