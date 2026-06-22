using System.Collections.Generic;
using UnityEngine;

namespace BlockStars
{
    /// <summary>Validates daily pre-fill + opening tray against Block Blast placement rules.</summary>
    public static class DailyChallengeLayout
    {
        public static bool CanPlace(bool[,] occupied, ShapeDef shape, int originRow, int originCol)
        {
            int size = occupied.GetLength(0);
            if (shape.cells == null || shape.cells.Length == 0) return false;
            foreach (var off in shape.cells)
            {
                int r = originRow + off.y, c = originCol + off.x;
                if (r < 0 || r >= size || c < 0 || c >= size) return false;
                if (occupied[r, c]) return false;
            }
            return true;
        }

        public static bool HasAnyPlacement(bool[,] occupied, ShapeDef shape)
        {
            int size = occupied.GetLength(0);
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    if (CanPlace(occupied, shape, r, c)) return true;
            return false;
        }

        public static bool HasOpeningTray(bool[,] occupied, BlockConfigSO blocks, System.Random spawnRng)
        {
            float fill = OccupiedRatio(occupied);
            var tray = RollTray(blocks, spawnRng, fill);
            return IsTraySolvable(occupied, tray);
        }

        /// <summary>All three pieces can be placed in some order (no line-clear simulation).</summary>
        public static bool IsTraySolvable(bool[,] occupied, ShapeDef[] tray)
        {
            if (tray == null || tray.Length != 3) return false;
            int[] p = { 0, 1, 2 };
            return PermSolvable(occupied, tray, p, 0) ||
                   PermSolvable(occupied, tray, Swap(p, 0, 1), 0) ||
                   PermSolvable(occupied, tray, Swap(p, 0, 2), 0) ||
                   PermSolvable(occupied, tray, Swap(p, 1, 2), 0) ||
                   PermSolvable(occupied, tray, new[] { 1, 2, 0 }, 0) ||
                   PermSolvable(occupied, tray, new[] { 2, 0, 1 }, 0);
        }

        public static ShapeDef[] RollTray(BlockConfigSO blocks, System.Random rng, float fillRatio)
        {
            int maxCells = fillRatio >= 0.55f ? 4 : fillRatio >= 0.38f ? 7 : 99;
            var tray = new ShapeDef[3];
            for (int i = 0; i < 3; i++)
                tray[i] = blocks.RandomWeighted(rng, maxCells);
            return tray;
        }

        public static float OccupiedRatio(bool[,] occupied)
        {
            int size = occupied.GetLength(0);
            int n = 0;
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    if (occupied[r, c]) n++;
            return n / (float)(size * size);
        }

        private static bool PermSolvable(bool[,] occupied, ShapeDef[] tray, int[] order, int depth)
        {
            if (depth >= 3) return true;
            int size = occupied.GetLength(0);
            var shape = tray[order[depth]];
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                {
                    if (!CanPlace(occupied, shape, r, c)) continue;
                    if (PermSolvable(ApplyPlace(occupied, shape, r, c), tray, order, depth + 1))
                        return true;
                }
            return false;
        }

        private static bool[,] ApplyPlace(bool[,] occupied, ShapeDef shape, int originRow, int originCol)
        {
            int size = occupied.GetLength(0);
            var next = (bool[,])occupied.Clone();
            foreach (var off in shape.cells)
            {
                int r = originRow + off.y, c = originCol + off.x;
                next[r, c] = true;
            }
            return next;
        }

        private static int[] Swap(int[] p, int a, int b)
        {
            var x = (int[])p.Clone();
            int t = x[a]; x[a] = x[b]; x[b] = t;
            return x;
        }

        /// <summary>Find a spawn seed so at least one opening piece fits the pre-filled grid.</summary>
        public static bool TryResolveSpawnSeed(bool[,] occupied, BlockConfigSO blocks, int layoutSeed, out int spawnSeed)
        {
            int baseSpawn = layoutSeed ^ 0x5DEECE66;
            for (int i = 0; i < 48; i++)
            {
                spawnSeed = unchecked(baseSpawn + i * (int)0x9E3779B9);
                if (HasOpeningTray(occupied, blocks, new System.Random(spawnSeed)))
                    return true;
            }
            spawnSeed = baseSpawn;
            return false;
        }

        public static bool TryPlaceLayout(int layoutSeed, int fillCount, int gridSize, BlockConfigSO blocks,
            List<DailyCell> outCells, out bool[,] occupied, out int spawnSeed)
        {
            outCells.Clear();
            occupied = new bool[gridSize, gridSize];
            var rng = new System.Random(layoutSeed);
            int placed = 0, attempts = 0, maxAttempts = fillCount * 40;

            while (placed < fillCount && attempts < maxAttempts)
            {
                attempts++;
                int r = rng.Next(gridSize);
                int c = rng.Next(gridSize);
                if (occupied[r, c]) continue;
                occupied[r, c] = true;
                placed++;
                float hue = blocks.shapes[rng.Next(blocks.shapes.Count)].hue;
                outCells.Add(new DailyCell { row = r, col = c, hue = hue });
            }

            if (placed < Mathf.Min(fillCount, gridSize * gridSize / 3))
            {
                spawnSeed = 0;
                return false;
            }
            return TryResolveSpawnSeed(occupied, blocks, layoutSeed, out spawnSeed);
        }
    }
}
