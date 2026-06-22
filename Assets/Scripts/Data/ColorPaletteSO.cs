using UnityEngine;

namespace BlockStars
{
    /// <summary>Full deep-space palette (doc §4.1). Values stored as hex strings, resolved to Color.</summary>
    [CreateAssetMenu(fileName = "ColorPaletteSO", menuName = "BlockStars/ColorPalette")]
    public class ColorPaletteSO : ScriptableObject
    {
        public string bgTop = "#0B0B1F";
        public string bgBottom = "#131334";
        public string nebulaTint = "#2A1B4E";
        public string gridBackground = "#10103A";
        public string cellEmpty = "#15153C";
        public string constellationLine = "#2E2E66";
        public string panelBg = "#1C1C42";
        public string panelBorder = "#3A3A7A";
        public string accentGold = "#FFD66B";
        public string accentCyan = "#4DE0FF";
        public string buttonPrimary = "#7B5CFF";
        public string buttonSecondary = "#1C3A6E";
        public string invalidRed = "#FF4D6A";
        public string white = "#FFFFFF";

        public Color BgTop => ColorUtil.Hex(bgTop);
        public Color BgBottom => ColorUtil.Hex(bgBottom);
        public Color NebulaTint => ColorUtil.Hex(nebulaTint, 0.25f);
        public Color GridBackground => ColorUtil.Hex(gridBackground);
        public Color CellEmpty => ColorUtil.Hex(cellEmpty);
        public Color ConstellationLine => ColorUtil.Hex(constellationLine, 0.35f);
        public Color PanelBg => ColorUtil.Hex(panelBg);
        public Color PanelBorder => ColorUtil.Hex(panelBorder);
        public Color AccentGold => ColorUtil.Hex(accentGold);
        public Color AccentCyan => ColorUtil.Hex(accentCyan);
        public Color ButtonPrimary => ColorUtil.Hex(buttonPrimary);
        public Color ButtonSecondary => ColorUtil.Hex(buttonSecondary);
        public Color InvalidRed => ColorUtil.Hex(invalidRed);
        public Color White => Color.white;

        public static ColorPaletteSO CreateDefault() => CreateInstance<ColorPaletteSO>();
    }
}
