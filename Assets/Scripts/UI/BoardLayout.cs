using UnityEngine;

namespace BlockStars
{
    /// <summary>Scene-tunable board band + cell metrics (canvas-local px).</summary>
    [System.Serializable]
    public struct BoardLayoutSettings
    {
        public float HudGridGap;
        public float SideInset;
        public float CellGap;
        public float CellSize;

        public static BoardLayoutSettings Default => new BoardLayoutSettings
        {
            HudGridGap = 12f,
            SideInset = 8f,
            CellGap = 8f,
            CellSize = 0f
        };
    }

    public static class BoardLayoutSolver
    {
        public struct Result
        {
            public float ContainerSize;
            public int CellPixel;
            public float Pitch;
        }

        public static Result Solve(int gridCells, float availW, float availH, float cellGap, float cellSizeOverride, int minContainer = 480)
        {
            cellGap = Mathf.Max(0f, cellGap);
            float limit = Mathf.Max(minContainer, Mathf.Min(availW, availH));

            int cellPixel = cellSizeOverride > 0f
                ? Mathf.Max(1, Mathf.RoundToInt(cellSizeOverride))
                : Mathf.Max(1, Mathf.FloorToInt((limit - (gridCells - 1) * cellGap) / gridCells));

            float pitch = cellPixel + cellGap;
            float container = (gridCells - 1) * pitch + cellPixel;

            if (container > limit)
            {
                float scale = limit / container;
                cellPixel = Mathf.Max(1, Mathf.RoundToInt(cellPixel * scale));
                pitch = cellPixel + cellGap;
                container = (gridCells - 1) * pitch + cellPixel;
            }

            return new Result
            {
                ContainerSize = container,
                CellPixel = cellPixel,
                Pitch = pitch
            };
        }
    }
}
