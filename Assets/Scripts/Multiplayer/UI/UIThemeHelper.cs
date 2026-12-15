using UnityEngine;
using UnityEngine.UI;

namespace Granny3.Multiplayer.UI
{
    public static class UIThemeHelper
    {
        public static readonly Color BgDark = new Color(0.07f, 0.08f, 0.10f, 0.96f);
        public static readonly Color PanelBg = new Color(0.12f, 0.14f, 0.18f, 0.95f);
        public static readonly Color CardBg = new Color(0.16f, 0.18f, 0.23f, 1f);
        public static readonly Color AccentCrimson = new Color(0.72f, 0.11f, 0.14f, 1f);
        public static readonly Color AccentGreen = new Color(0.16f, 0.62f, 0.34f, 1f);
        public static readonly Color AccentBlue = new Color(0.18f, 0.45f, 0.78f, 1f);
        public static readonly Color ButtonSecondary = new Color(0.22f, 0.25f, 0.31f, 1f);
        public static readonly Color TextPrimary = new Color(0.95f, 0.96f, 0.98f, 1f);
        public static readonly Color TextMuted = new Color(0.68f, 0.71f, 0.77f, 1f);

        private static Font _defaultFont;
        public static Font DefaultFont
        {
            get
            {
                if (_defaultFont == null)
                    _defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return _defaultFont;
            }
        }

        public static Canvas CreateResponsiveCanvas(string name)
        {
            GameObject go = new GameObject(name);
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = color;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return go;
        }

        public static Text CreateText(Transform parent, string name, string content, int fontSize, Color color, TextAnchor anchor = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Text txt = go.AddComponent<Text>();
            txt.font = DefaultFont;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = anchor;
            txt.fontStyle = style;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        public static Button CreateButton(Transform parent, string name, string label, Color bgColor, int fontSize = 30)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = bgColor;

            Button btn = go.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = bgColor;
            cb.highlightedColor = bgColor * 1.15f;
            cb.pressedColor = bgColor * 0.8f;
            cb.disabledColor = new Color(bgColor.r * 0.5f, bgColor.g * 0.5f, bgColor.b * 0.5f, 0.6f);
            btn.colors = cb;

            Text txt = CreateText(go.transform, "Label", label, fontSize, TextPrimary, TextAnchor.MiddleCenter, FontStyle.Bold);
            RectTransform trt = txt.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(12f, 4f);
            trt.offsetMax = new Vector2(-12f, -4f);

            return btn;
        }

        public static InputField CreateInputField(Transform parent, string name, string placeholderText, int fontSize = 26)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.09f, 0.10f, 0.13f, 1f);

            InputField input = go.AddComponent<InputField>();

            Text placeholder = CreateText(go.transform, "Placeholder", placeholderText, fontSize, TextMuted, TextAnchor.MiddleLeft, FontStyle.Italic);
            RectTransform prt = placeholder.GetComponent<RectTransform>();
            prt.anchorMin = Vector2.zero;
            prt.anchorMax = Vector2.one;
            prt.offsetMin = new Vector2(16f, 4f);
            prt.offsetMax = new Vector2(-16f, -4f);

            Text textComp = CreateText(go.transform, "Text", "", fontSize, TextPrimary, TextAnchor.MiddleLeft);
            textComp.supportRichText = false;
            RectTransform trt = textComp.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(16f, 4f);
            trt.offsetMax = new Vector2(-16f, -4f);

            input.placeholder = placeholder;
            input.textComponent = textComp;
            return input;
        }
    }
}
