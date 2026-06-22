using System.Collections.Generic;
using UnityEngine;

namespace BlockStars
{
    [System.Serializable]
    public struct ShapeDef
    {
        public int id;
        public string name;
        public Vector2Int[] cells;   // offsets, x = col, y = row
        public float hue;            // degrees
        public float weight;         // spawn weight
        public int placementScore;
    }

    /// <summary>12 star-cluster polyominoes (doc §3.2). Shapes are data, never a hardcoded switch.</summary>
    [CreateAssetMenu(fileName = "BlockConfigSO", menuName = "BlockStars/BlockConfig")]
    public class BlockConfigSO : ScriptableObject
    {
        public float saturation = 0.75f;
        public float lightness = 0.60f;
        public List<ShapeDef> shapes = new List<ShapeDef>();

        public Color ColorFor(ShapeDef s) => ColorUtil.FromHsl(s.hue, saturation, lightness);

        public ShapeDef RandomWeighted(System.Random rng, int maxCells = 99)
        {
            float total = 0f;
            for (int i = 0; i < shapes.Count; i++)
            {
                int n = shapes[i].cells != null ? shapes[i].cells.Length : 0;
                if (n > maxCells) continue;
                total += shapes[i].weight;
            }
            if (total <= 0f) return RandomWeighted(rng, 99);

            double r = rng.NextDouble() * total;
            for (int i = 0; i < shapes.Count; i++)
            {
                int n = shapes[i].cells != null ? shapes[i].cells.Length : 0;
                if (n > maxCells) continue;
                r -= shapes[i].weight;
                if (r <= 0) return shapes[i];
            }
            return shapes[shapes.Count - 1];
        }

        public ShapeDef RandomWeighted(System.Random rng) => RandomWeighted(rng, 99);

        private static Vector2Int[] V(params int[] xy)
        {
            var arr = new Vector2Int[xy.Length / 2];
            for (int i = 0; i < arr.Length; i++) arr[i] = new Vector2Int(xy[i * 2], xy[i * 2 + 1]);
            return arr;
        }

        public static BlockConfigSO CreateDefault()
        {
            var so = CreateInstance<BlockConfigSO>();
            so.shapes = new List<ShapeDef>
            {
                Mk(0, "Spark", V(0,0), 0f, 3f, 1),
                Mk(1, "Twin", V(0,0, 1,0), 30f, 3f, 3),
                Mk(2, "Trine", V(0,0, 1,0, 2,0), 60f, 3f, 5),
                Mk(3, "Beam", V(0,0, 1,0, 2,0, 3,0), 90f, 1f, 7),
                Mk(4, "Ray", V(0,0, 1,0, 2,0, 3,0, 4,0), 120f, 0.5f, 10),
                Mk(5, "Quad", V(0,0, 1,0, 0,1, 1,1), 150f, 1.2f, 7),
                Mk(6, "Bend", V(0,0, 1,0, 2,0, 2,1), 180f, 1f, 7),
                Mk(7, "BendR", V(0,0, 1,0, 2,0, 0,1), 210f, 1f, 7),
                Mk(8, "Arc", V(0,0, 1,0, 2,0, 1,1), 240f, 1f, 7),
                Mk(9, "Wave", V(0,1, 1,1, 1,0, 2,0), 270f, 1f, 7),
                Mk(10, "Zag", V(0,0, 1,0, 1,1, 2,1), 300f, 1f, 7),
                Mk(11, "Galaxy", V(0,0, 1,0, 2,0, 0,1, 1,1, 2,1, 0,2, 1,2, 2,2), 330f, 0.5f, 15),
            };
            return so;
        }

        private static ShapeDef Mk(int id, string name, Vector2Int[] cells, float hue, float weight, int score)
            => new ShapeDef { id = id, name = name, cells = cells, hue = hue, weight = weight, placementScore = score };
    }
}
