using System.Collections;
using UnityEngine;

namespace BlockStars
{
    public partial class VfxDirector
    {
        /// <summary>Undo reward: cyan rewind burst from button → grid + tray refresh.</summary>
        public void PlayUndoUsed()
        {
            var game = Services.UI?.Game;
            if (game == null) return;

            game.UndoFx?.PlaySuccess();
            Color cyan = _palette != null ? _palette.AccentCyan : Color.cyan;
            Vector3 btn = game.UndoButtonWorld;

            StarPop(btn, -1, cyan);
            PlaceGlow(game.SelectorWorld, -1, cyan, 140f);

            EventBus.OnBloomSpike?.Invoke(0.32f);
            EventBus.OnScreenShake?.Invoke(3f, 0.16f);
        }

        /// <summary>Shuffle reward: gold scatter at button + each selector slot.</summary>
        public void PlayShuffleUsed()
        {
            var game = Services.UI?.Game;
            if (game == null) return;

            game.ShuffleFx?.PlaySuccess();
            Color gold = _palette != null ? _palette.AccentGold : Color.yellow;
            Vector3 btn = game.ShuffleButtonWorld;

            StarPop(btn, -1, gold);
            PlaceGlow(btn, -1, gold, 100f);
            foreach (Vector3 slot in game.GetSlotWorldPositions())
            {
                StarPop(slot, Random.Range(0, 12), gold);
                PlaceGlow(slot, -1, gold, 72f);
            }
            PlaceGlow(game.SelectorWorld, -1, gold, 220f);

            int count = 14;
            for (int i = 0; i < count; i++)
            {
                var go = _pool.Get(PoolKey, _fxRoot);
                if (go == null) return;
                go.transform.position = game.SelectorWorld;
                float ang = (i / (float)count) * Mathf.PI * 2f;
                var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Color c = Random.value < 0.5f ? gold : Color.white;
                go.GetComponent<StarPopEffect>().Play(dir, c, Random.Range(80f, 140f), Random.Range(0.35f, 0.5f),
                    Random.Range(14f, 24f), Random.Range(-320f, 320f), 28f);
            }

            EventBus.OnBloomSpike?.Invoke(0.42f);
            EventBus.OnScreenShake?.Invoke(4f, 0.18f);
        }
    }
}
