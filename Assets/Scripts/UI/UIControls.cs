using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Builders for interactive sliders and toggles (used by SettingsPanel).</summary>
    public static class UIControls
    {
        public static UnityEngine.UI.Slider Slider(Transform parent, Vector2 pos, float width, float value,
            Color track, Color fill, Color handle, Action<float> onChange, float scale = 1f)
        {
            float rootH = 30f * scale;
            float trackH = 12f * scale;
            int trackR = Mathf.Max(1, Mathf.RoundToInt(6f * scale));
            int handleSize = Mathf.RoundToInt(28f * scale);
            int handleR = Mathf.Max(1, Mathf.RoundToInt(14f * scale));

            var root = UIFactory.Rect("Slider", parent, new Vector2(width, rootH), pos);
            var slider = root.gameObject.AddComponent<UnityEngine.UI.Slider>();

            var bg = UIFactory.Rect("Track", root, new Vector2(width, trackH), Vector2.zero);
            var bgImg = bg.gameObject.AddComponent<Image>();
            bgImg.sprite = SpriteFactory.RoundedRect(trackR); bgImg.type = Image.Type.Sliced; bgImg.color = track;

            var fillArea = UIFactory.Rect("FillArea", root, new Vector2(width, trackH), Vector2.zero);
            var fillRt = UIFactory.Rect("Fill", fillArea, Vector2.zero, Vector2.zero);
            fillRt.anchorMin = new Vector2(0, 0); fillRt.anchorMax = new Vector2(1, 1);
            fillRt.offsetMin = Vector2.zero; fillRt.offsetMax = Vector2.zero;
            var fillImg = fillRt.gameObject.AddComponent<Image>();
            fillImg.sprite = SpriteFactory.RoundedRect(trackR); fillImg.type = Image.Type.Sliced; fillImg.color = fill;

            var handleArea = UIFactory.Rect("HandleArea", root, new Vector2(width, rootH), Vector2.zero);
            var handleRt = UIFactory.Rect("Handle", handleArea, new Vector2(handleSize, handleSize), Vector2.zero);
            var handleImg = handleRt.gameObject.AddComponent<Image>();
            handleImg.sprite = SpriteFactory.RoundedRect(handleR); handleImg.type = Image.Type.Sliced; handleImg.color = handle;

            slider.fillRect = fillRt;
            slider.handleRect = handleRt;
            slider.targetGraphic = handleImg;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            slider.minValue = 0f; slider.maxValue = 1f; slider.value = value;
            slider.onValueChanged.AddListener(v => onChange?.Invoke(v));
            return slider;
        }

        public static UnityEngine.UI.Toggle Toggle(Transform parent, Vector2 pos, bool value, Color box, Color check,
            Action<bool> onChange, float scale = 1f, float graphicBoost = 1f)
        {
            int boxSize = Mathf.RoundToInt(50f * scale);
            int boxR = Mathf.Max(1, Mathf.RoundToInt(10f * scale));
            int checkSize = Mathf.RoundToInt(30f * scale * graphicBoost);
            int starSize = Mathf.RoundToInt(24f * scale * graphicBoost);

            var root = UIFactory.Rect("Toggle", parent, new Vector2(boxSize, boxSize), pos);
            var toggle = root.gameObject.AddComponent<UnityEngine.UI.Toggle>();

            var bg = UIFactory.Rect("Box", root, new Vector2(boxSize, boxSize), Vector2.zero);
            var bgImg = bg.gameObject.AddComponent<Image>();
            bgImg.sprite = SpriteFactory.RoundedRect(boxR); bgImg.type = Image.Type.Sliced; bgImg.color = box;

            var checkRt = UIFactory.Rect("Check", bg, new Vector2(checkSize, checkSize), Vector2.zero);
            var checkImg = checkRt.gameObject.AddComponent<Image>();
            checkImg.sprite = SpriteFactory.Star(starSize, check); checkImg.color = check;

            toggle.targetGraphic = bgImg;
            toggle.graphic = checkImg;
            toggle.isOn = value;
            toggle.onValueChanged.AddListener(v => onChange?.Invoke(v));
            return toggle;
        }
    }
}
