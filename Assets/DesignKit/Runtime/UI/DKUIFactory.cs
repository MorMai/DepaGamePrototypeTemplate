using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Builds simple uGUI pieces in the course slide style (navy, cards, magenta accent).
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
            return tmp;
        }

        public static Button Button(Transform parent, string name, string label, Color background, Color textColor)
        {
            RectTransform rt = Rect(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(360f, 72f));
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = background;
            Button button = rt.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.85f);
            colors.selectedColor = new Color(1f, 1f, 1f, 0.85f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            button.colors = colors;

            TextMeshProUGUI tmp = Text(rt, "Label", label, 30f, textColor, TextAlignmentOptions.Center, true);
            tmp.margin = new Vector4(12f, 0f, 12f, 0f);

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

        /// <summary>A "slide card": dark card, cyan small header, white title, magenta underline.</summary>
        public static RectTransform Card(Transform parent, string name, string header, string title, Vector2 size,
            out TextMeshProUGUI titleText, out RectTransform body)
        {
            RectTransform card = Rect(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, size);
            Panel(card, DKPalette.Card);

            TextMeshProUGUI head = Text(card, "Header", header.ToUpper(), 22f, DKPalette.Cyan, TextAlignmentOptions.TopLeft, true);
            Inset(head.rectTransform, 56f, 40f, 56f, 0f, 30f);

            titleText = Text(card, "Title", title, 64f, Color.white, TextAlignmentOptions.TopLeft, true);
            Inset(titleText.rectTransform, 56f, 78f, 56f, 0f, 80f);

            RectTransform accent = Rect(card, "Accent", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(56f, -168f), new Vector2(72f, 6f));
            Panel(accent, DKPalette.Magenta);

            body = Rect(card, "Body", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            body.offsetMin = new Vector2(56f, 48f);
            body.offsetMax = new Vector2(-56f, -200f);
            return card;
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
