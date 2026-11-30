using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Builds simple uGUI pieces. With a UI Skin (DKUISkin, Kenney UI Pack) they get rounded sprites, the Kenney fonts
    /// and button sounds; without one they fall back to flat boxes in the course colours.
    /// Used at runtime and by the editor scene builder, so the result is normal, editable UI.
    /// </summary>
    public static class DKUIFactory
    {
        public static Canvas CreateCanvas(Transform parent, string name, int sortOrder)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;
            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            es.transform.SetAsLastSibling();
        }

        public static RectTransform Rect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
            Vector2 anchoredPosition, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = size;
            return rt;
        }

        public static RectTransform Stretch(Transform parent, string name)
        {
            RectTransform rt = Rect(parent, name, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            return rt;
        }

        public static Image Panel(RectTransform rt, Color color)
        {
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            return img;
        }

        /// <summary>A rounded, 9-sliced panel from the skin; a flat box in fallbackColor without a sprite.</summary>
        public static Image SkinPanel(RectTransform rt, Sprite sprite, Color tint, Color fallbackColor)
        {
            Image img = rt.gameObject.AddComponent<Image>();
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
                DKUISkin skin = DKUISkin.Active;
                img.pixelsPerUnitMultiplier = skin != null ? skin.cornerScale : 1f;
                img.color = tint;
            }
            else
            {
                img.color = fallbackColor;
            }

            return img;
        }

        /// <summary>A small icon image (keeps its shape); null sprite = nothing is made.</summary>
        public static Image Icon(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 position, float size, Color tint)
        {
            if (sprite == null) return null;
            RectTransform rt = Rect(parent, name, anchor, anchor, new Vector2(0.5f, 0.5f), position, new Vector2(size, size));
            Image img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.color = tint;
            img.raycastTarget = false;
            return img;
        }

        public static TextMeshProUGUI Text(Transform parent, string name, string text, float size, Color color,
            TextAlignmentOptions align, bool bold)
        {
            RectTransform rt = Rect(parent, name, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            TextMeshProUGUI tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            DKUISkin skin = DKUISkin.Active;
            if (skin != null)
            {
                TMP_FontAsset font = bold ? skin.titleFont : skin.bodyFont;
                if (font == null) font = skin.titleFont;
                if (font != null)
                {
                    tmp.font = font;
                    // The Kenney fonts are already heavy; faux bold on top looks smudged.
                    tmp.fontStyle = FontStyles.Normal;
                }
            }

            return tmp;
        }

        public static Button Button(Transform parent, string name, string label, Color background, Color textColor)
        {
            RectTransform rt = Rect(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(360f, 72f));
            DKUISkin skin = DKUISkin.Active;
            // The first (main) button of a screen uses the accent colour in the flat style; with a skin it gets the primary sprite.
            bool primary = background == DKPalette.Magenta || background == DKPalette.Yellow;
            Sprite sprite = skin != null ? (primary ? skin.buttonPrimary : skin.buttonSecondary) : null;
            Image img = SkinPanel(rt, sprite, Color.white, background);
            if (sprite != null) textColor = primary ? skin.textOnAccent : skin.textOnLight;
            Button button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.9f, 0.95f, 1f, 1f);
            colors.selectedColor = new Color(0.9f, 0.95f, 1f, 1f);
            colors.pressedColor = new Color(0.75f, 0.78f, 0.85f, 1f);
            button.colors = colors;
            rt.gameObject.AddComponent<DKUISound>();

            TextMeshProUGUI tmp = Text(rt, "Label", label, 30f, textColor, TextAlignmentOptions.Center, true);
            tmp.margin = new Vector4(12f, 0f, 12f, sprite != null ? 6f : 0f);

            return button;
        }

        /// <summary>Vertical stack of children, like a menu.</summary>
        public static VerticalLayoutGroup VerticalStack(RectTransform rt, float spacing)
        {
            VerticalLayoutGroup v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.childAlignment = TextAnchor.UpperCenter;
            v.childControlHeight = false;
            v.childControlWidth = false;
            v.childForceExpandHeight = false;
            v.childForceExpandWidth = false;
            return v;
        }

        /// <summary>
        /// A screen card: title, small header line and a body area. Flat style: dark card, cyan header, magenta underline.
        /// With a UI Skin: a rounded Kenney panel with outlined title text.
        /// </summary>
        public static RectTransform Card(Transform parent, string name, string header, string title, Vector2 size,
            out TextMeshProUGUI titleText, out RectTransform body)
        {
            DKUISkin skin = DKUISkin.Active;
            RectTransform card = Rect(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, size);
            SkinPanel(card, skin != null ? skin.panel : null, skin != null ? skin.panelColor : Color.white, DKPalette.Card);

            bool skinned = skin != null && skin.panel != null;
            TextMeshProUGUI head = Text(card, "Header", skinned ? header : header.ToUpper(), 22f, skinned ? new Color(1f, 1f, 1f, 0.75f) : DKPalette.Cyan,
                TextAlignmentOptions.TopLeft, !skinned);
            Inset(head.rectTransform, 56f, 40f, 56f, 0f, 30f);

            titleText = Text(card, "Title", title, 64f, Color.white, TextAlignmentOptions.TopLeft, true);
            Inset(titleText.rectTransform, 56f, 78f, 56f, 0f, 80f);
            if (skinned) Outline(titleText, skin.outline, 0.22f);

            if (!skinned)
            {
                RectTransform accent = Rect(card, "Accent", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(56f, -168f), new Vector2(72f, 6f));
                Panel(accent, DKPalette.Magenta);
            }

            body = Rect(card, "Body", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            body.offsetMin = new Vector2(56f, 60f);
            body.offsetMax = new Vector2(-56f, -200f);
            return card;
        }

        /// <summary>Dark outline around text so it reads on any background (set at runtime only; it copies the font material).</summary>
        public static void Outline(TextMeshProUGUI text, Color color, float width)
        {
            if (text == null || !Application.isPlaying) return;
            text.outlineWidth = width;
            text.outlineColor = color;
        }

        /// <summary>Anchors a rect to the top edge with left/right insets.</summary>
        public static void Inset(RectTransform rt, float left, float top, float right, float bottomUnused, float height)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.offsetMin = new Vector2(left, -top - height);
            rt.offsetMax = new Vector2(-right, -top);
        }
    }
}
