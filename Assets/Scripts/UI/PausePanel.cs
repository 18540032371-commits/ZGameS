using UnityEngine;

namespace BlockStars
{
    public class PausePanel : UIScreen
    {
        public RectTransform PanelRect { get; private set; }

        protected override void Build()
        {
            UIFactory.Overlay("Dim", Root, 0.65f);
            var panel = UIFactory.Panel("Panel", Root, new Vector2(520, 520), Vector2.zero,
                Palette.PanelBg, 25, true, Palette.PanelBorder, UIFactory.ModalPanelAlpha);
            PanelRect = (RectTransform)panel.transform;

            UIFactory.Text("Title", PanelRect, StringKeys.Paused, 42f, Palette.White, new Vector2(0, 190), new Vector2(400, 60), bold: true);

            UIFactory.Button("Resume", PanelRect, StringKeys.Resume, new Vector2(360, 80), new Vector2(0, 80),
                Palette.ButtonPrimary, Palette.White, 30f, () => Services.Game.ResumeGame(), 20, UIFactory.BtnLevel2);
            UIFactory.Button("Restart", PanelRect, StringKeys.Restart, new Vector2(360, 80), new Vector2(0, -20),
                Palette.ButtonSecondary, Palette.White, 30f, () => Services.Game.RestartGame(), 20, UIFactory.BtnLevel2);
            UIFactory.Button("Home", PanelRect, StringKeys.Home, new Vector2(360, 80), new Vector2(0, -120),
                Palette.ButtonSecondary, new Color(1, 1, 1, 0.8f), 30f, () => Services.Game.GoHome(), 20, UIFactory.BtnLevel2);

            UIFactory.Button("Close", PanelRect, "X", new Vector2(56, 56), new Vector2(220, 220),
                Palette.PanelBg, Palette.White, 26f, () => Services.Game.ResumeGame(), 28);
        }
    }
}
