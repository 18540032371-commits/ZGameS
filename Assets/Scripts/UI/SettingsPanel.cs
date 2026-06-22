using UnityEngine;

namespace BlockStars
{
    public class SettingsPanel : UIScreen
    {
        private const float Scale = 1.2f;
        private const float ContentBoost = 1.2f;
        private const float CloseBoost = 1.1f;
        private const float ToggleGraphicBoost = 1.1f;

        private static float S(float v) => v * Scale;
        private static float CS(float v) => v * Scale * ContentBoost;
        private static float UiScale => Scale * ContentBoost;

        public RectTransform PanelRect { get; private set; }

        protected override void Build()
        {
            float panelW = S(660f);
            float panelH = S(560f);
            float labelX = S(-170f);
            float labelW = CS(200f);
            float sliderX = S(140f);
            float sliderW = CS(240f);
            float toggleX = S(230f);
            float contentDown = S(60f);

            UIFactory.Overlay("Dim", Root, 0.6f);
            var panel = UIFactory.Panel("Panel", Root, new Vector2(panelW, panelH), new Vector2(0f, -S(30f)),
                Palette.PanelBg, Mathf.RoundToInt(S(25f)), true, Palette.PanelBorder, UIFactory.ModalPanelAlpha);
            PanelRect = (RectTransform)panel.transform;

            float top = panelH * 0.5f;
            UIFactory.Text("Title", PanelRect, StringKeys.Settings, CS(36f), Palette.White,
                new Vector2(0, top - S(56f) - contentDown), new Vector2(panelW - S(120f), CS(56f)), bold: true);

            Row("Music", StringKeys.Music, S(170f) - contentDown, labelX, labelW, sliderX, sliderW, AudioManager.MusicVolKey, 0.7f);
            Row("Sfx", StringKeys.Sfx, S(90f) - contentDown, labelX, labelW, sliderX, sliderW, AudioManager.SfxVolKey, 0.8f);
            ToggleRow("Vibration", StringKeys.Vibration, S(10f) - contentDown, labelX, labelW, toggleX, "Vibration", true);
            ToggleRow("Haptic", StringKeys.Haptic, S(-70f) - contentDown, labelX, labelW, toggleX, "Haptic", true);

            float inset = S(36f);
            float closeSize = S(52f) * CloseBoost;
            UIFactory.Button("Close", PanelRect, "X", new Vector2(closeSize, closeSize),
                new Vector2(panelW * 0.5f - inset, top - inset),
                Palette.PanelBg, Palette.White, S(24f) * CloseBoost, () => Services.UI.CloseSettings(), Mathf.RoundToInt(S(26f)));
        }

        private void Row(string name, string label, float y, float labelX, float labelW, float sliderX, float sliderW,
            string prefsKey, float def)
        {
            UIFactory.Text(name + "L", PanelRect, label, CS(24f), Palette.White,
                new Vector2(labelX, y), new Vector2(labelW, CS(44f)), TMPro.TextAlignmentOptions.Left);
            float val = PlayerPrefs.GetFloat(prefsKey, def);
            UIControls.Slider(PanelRect, new Vector2(sliderX, y), sliderW, val,
                Palette.ButtonSecondary, Palette.ButtonPrimary, Palette.AccentGold,
                v => { PlayerPrefs.SetFloat(prefsKey, v); Services.Audio?.ApplyVolumes(); }, UiScale);
        }

        private void ToggleRow(string name, string label, float y, float labelX, float labelW, float toggleX,
            string prefsKey, bool def)
        {
            UIFactory.Text(name + "L", PanelRect, label, CS(24f), Palette.White,
                new Vector2(labelX, y), new Vector2(labelW, CS(44f)), TMPro.TextAlignmentOptions.Left);
            bool val = PlayerPrefs.GetInt(prefsKey, def ? 1 : 0) == 1;
            UIControls.Toggle(PanelRect, new Vector2(toggleX, y), val,
                Palette.ButtonSecondary, Palette.AccentGold,
                v => { PlayerPrefs.SetInt(prefsKey, v ? 1 : 0); }, UiScale, ToggleGraphicBoost);
        }
    }
}
