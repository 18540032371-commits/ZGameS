using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BlockStars
{
    public partial class GridManager
    {
        public void CheckLineClears()
        {
            var rows = new List<int>();
            var cols = new List<int>();

            for (int r = 0; r < Size; r++)
            {
                bool full = true;
                for (int c = 0; c < Size; c++) if (!_cells[r, c].isOccupied) { full = false; break; }
                if (full) rows.Add(r);
            }
            for (int c = 0; c < Size; c++)
            {
                bool full = true;
                for (int r = 0; r < Size; r++) if (!_cells[r, c].isOccupied) { full = false; break; }
                if (full) cols.Add(c);
            }

            int total = rows.Count + cols.Count;
            if (total > 0)
            {
                Services.Score?.OnLinesCleared(total);
                EventBus.OnComboStarted?.Invoke(total);
                StartCoroutine(ClearLinesSequence(rows, cols, total));
            }
            else
            {
                Services.Score?.OnNoClear();
                CheckGameOver();
            }
        }

        private IEnumerator ClearLinesSequence(List<int> rows, List<int> cols, int total)
        {
            // collect unique cells for accurate count + a center for popups
            var unique = new HashSet<int>();
            Vector3 centerSum = Vector3.zero;

            foreach (int r in rows)
                for (int c = 0; c < Size; c++) unique.Add(r * Size + c);
            foreach (int c in cols)
                for (int r = 0; r < Size; r++) unique.Add(r * Size + c);
            foreach (int idx in unique) centerSum += _cells[idx / Size, idx % Size].transform.position;
            Vector3 center = centerSum / Mathf.Max(1, unique.Count);

            // juice: shake scales with line count
            Haptics.Medium();
            if (total >= 3) EventBus.OnScreenShake?.Invoke(8f, 0.4f);
            EventBus.OnScreenShake?.Invoke(4f, 0.2f); // micro grid shake always
            EventBus.OnBloomSpike?.Invoke(total >= 3 ? 0.7f : 0.4f);

            // staggered sweep: rows L→R, cols T→B
            foreach (int r in rows)
                for (int c = 0; c < Size; c++)
                {
                    if (_cells[r, c].isOccupied) _cells[r, c].PlayClearAnimation();
                    yield return new WaitForSeconds(0.04f);
                }
            foreach (int c in cols)
                for (int r = 0; r < Size; r++)
                {
                    if (_cells[r, c].isOccupied) _cells[r, c].PlayClearAnimation();
                    yield return new WaitForSeconds(0.04f);
                }

            int cellsCleared = unique.Count;
            Services.Score?.AwardLineScore(cellsCleared, total, center);

            yield return new WaitForSeconds(0.2f);
            CheckGameOver();
        }

        public void CheckGameOver()
        {
            var shapes = Services.Spawner != null ? Services.Spawner.RemainingShapes() : null;
            if (shapes == null) return;
            if (!HasAnyValidPlacement(shapes))
                EventBus.OnGameOver?.Invoke();
        }
    }
}
