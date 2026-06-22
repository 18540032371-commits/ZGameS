using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>Helpers to build UGUI hierarchies in code (keeps screen classes concise).</summary>
    public static class UIFactory
    {
        public static RectTransform Rect(string name, Transform parent, Vector2 size, Vector2 pos,
            Vector2? anchor = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            Vector2 a = anchor ?? new Vector2(0.5f, 0.5f);
            rt.anchorMin = rt.anchorMax = a;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            return rt;
        }

        public static Image FullStretch(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.sprite = sprite; img.color = color; img.raycastTarget = false;
            return img;
        }

        public static Image Panel(string name, Transform parent, Vector2 size, Vector2 pos, Color color,
            int radius = 24, bool border = false, Color borderColor = default, float alpha = 1f)
        {
            var rt = Rect(name, parent, size, pos);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = SpriteFactory.RoundedRect(radius, border ? 2 : 0, border);
            img.type = Image.Type.Sliced;
            color.a = alpha;
            img.color = color;
            return img;
        }

        public const float ModalPanelAlpha = 0.6f;

        public static TextMeshProUGUI Text(string name, Transform parent, string content, float size, Color color,
            Vector2 pos, Vector2 boxSize, TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = false)
        {
            var rt = Rect(name, parent, boxSize, pos);
            var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.font = FontProvider.Font;
            tmp.text = content;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            tmp.raycastTarget = false;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        public static Sprite BtnLevel1 => Services.UIButtons != null ? Services.UIButtons.Btn3 : null;
        public static Sprite BtnLevel2 => Services.UIButtons != null ? Services.UIButtons.Btn1 : null;
        public const float Btn1HeightScale = 1.1f;

        public static Vector2 Btn1Size(Vector2 size)
        {
            size.y *= Btn1HeightScale;
            return size;
        }

        private static Vector2 SizeForBgSprite(Vector2 size, Sprite bgSprite)
        {
            if (bgSprite != null && bgSprite == BtnLevel2)
                return Btn1Size(size);
            return size;
        }

        private static void ApplyButtonBg(Image img, Color bg, int radius, Sprite bgSprite)
        {
            if (bgSprite != null)
            {
                img.sprite = bgSprite;
                img.type = Image.Type.Simple;
                img.color = Color.white;
            }
            else
            {
                img.sprite = SpriteFactory.RoundedRect(radius, 0, false);
                img.type = Image.Type.Sliced;
                img.color = bg;
            }
        }

        public static Button Button(string name, Transform parent, string label, Vector2 size, Vector2 pos,
            Color bg, Color fontColor, float fontSize, Action onClick, int radius = 20, Sprite bgSprite = null)
        {
            size = SizeForBgSprite(size, bgSprite);
            var rt = Rect(name, parent, size, pos);
            var img = rt.gameObject.AddComponent<Image>();
            ApplyButtonBg(img, bg, radius, bgSprite);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;

            if (!string.IsNullOrEmpty(label))
            {
                var t = Text("Label", rt, label, fontSize, fontColor, Vector2.zero, size, TextAlignmentOptions.Center, true);
            }
            if (onClick != null)
            {
                btn.onClick.AddListener(() =>
                {
                    Services.Audio?.PlaySfx("button");
                    Services.UI?.PressButton(rt);
                    onClick();
                });
            }
            return btn;
        }

        public static Button IconButton(string name, Transform parent, Sprite icon, Vector2 iconSize, Vector2 size,
            Vector2 pos, Color bg, Color iconColor, Action onClick, int radius = 20, Sprite bgSprite = null)
        {
            size = SizeForBgSprite(size, bgSprite);
            var rt = Rect(name, parent, size, pos);
            var img = rt.gameObject.AddComponent<Image>();
            ApplyButtonBg(img, bg, radius, bgSprite);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;

            var iconRt = Rect("Icon", rt, iconSize, Vector2.zero);
            var iconImg = iconRt.gameObject.AddComponent<Image>();
            iconImg.sprite = icon;
            iconImg.color = iconColor;
            iconImg.raycastTarget = false;

            if (onClick != null)
            {
                btn.onClick.AddListener(() =>
                {
                    Services.Audio?.PlaySfx("button");
                    Services.UI?.PressButton(rt);
                    onClick();
                });
            }
            return btn;
        }

        public static CanvasGroup ScreenRoot(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return go.GetComponent<CanvasGroup>();
        }

        public static Image Overlay(string name, Transform parent, float alpha)
        {
            var img = FullStretch(name, parent, SpriteFactory.White(), new Color(0, 0, 0, alpha));
            img.raycastTarget = true; // block clicks behind modal
            return img;
        }
    }
}
