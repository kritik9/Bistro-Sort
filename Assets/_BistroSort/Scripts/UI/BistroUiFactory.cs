using UnityEngine;
using UnityEngine.UI;

namespace BistroSort.UI
{
    public static class BistroUiFactory
    {
        private static Font _defaultFont;

        public static Font DefaultFont
        {
            get
            {
                if (_defaultFont == null)
                {
                    _defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    if (_defaultFont == null)
                    {
                        _defaultFont = Font.CreateDynamicFontFromOSFont("Segoe UI", 16);
                    }
                    if (_defaultFont == null)
                    {
                        _defaultFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
                    }
                }
                return _defaultFont;
            }
        }

        public static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.white;
        }

        public static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        public static void SetTopLeft(RectTransform rt, float x, float yDown, float w, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -yDown);
            rt.sizeDelta = new Vector2(w, h);
        }

        public static void SetTopCenter(RectTransform rt, float cx, float cyDown, float w, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(cx, -cyDown);
            rt.sizeDelta = new Vector2(w, h);
        }

        public static void Stretch(RectTransform rt, float padX = 0f, float padY = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padX, padY);
            rt.offsetMax = new Vector2(-padX, -padY);
        }

        public static Image CreateImage(string name, Transform parent, Sprite sprite, Color color, Image.Type type = Image.Type.Simple, bool raycast = false)
        {
            var rt = CreateRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = type;
            img.raycastTarget = raycast;
            return img;
        }

        public static Text CreateText(string name, Transform parent, string content, int fontSize, Color color, FontStyle style = FontStyle.Bold, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var rt = CreateRect(name, parent);
            var txt = rt.gameObject.AddComponent<Text>();
            txt.font = DefaultFont;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.fontStyle = style;
            txt.alignment = align;
            txt.raycastTarget = false;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        public static Button CreateRoundedButton(
            string name,
            Transform parent,
            Sprite fillSprite,
            Sprite borderSprite,
            Color fillColor,
            Color borderColor,
            out Image bgImage,
            out Image borderImage)
        {
            var rt = CreateRect(name, parent);
            bgImage = rt.gameObject.AddComponent<Image>();
            bgImage.sprite = fillSprite;
            bgImage.type = Image.Type.Sliced;
            bgImage.color = fillColor;
            bgImage.raycastTarget = true;

            borderImage = null;
            if (borderSprite != null)
            {
                borderImage = CreateImage("Border", rt, borderSprite, borderColor, Image.Type.Sliced, false);
                Stretch(borderImage.rectTransform);
            }

            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = bgImage;
            btn.transition = Selectable.Transition.ColorTint;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.98f, 0.95f, 1f);
            colors.pressedColor = new Color(0.90f, 0.86f, 0.82f, 1f);
            colors.disabledColor = Color.white;
            btn.colors = colors;
            return btn;
        }
    }
}
