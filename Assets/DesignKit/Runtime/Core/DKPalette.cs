using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// The course colours (same as the Game Designer Course slides), used by the HUD, screens,
    /// signposts and blockout materials so the prototype looks like the lessons.
    /// </summary>
    public static class DKPalette
    {
        public static readonly Color Navy = Hex(0x000F33);       // slide background
        public static readonly Color Card = Hex(0x1E2858);       // card / panel
        public static readonly Color CardLight = Hex(0x2B3670);
        public static readonly Color Magenta = Hex(0xE86AF0);    // accent, lesson 1
        public static readonly Color Cyan = Hex(0x2EC4F0);       // small caps labels
        public static readonly Color Green = Hex(0x6ACB5A);      // positive
        public static readonly Color Blue = Hex(0x2D8CF0);
        public static readonly Color Orange = Hex(0xF59A3A);
        public static readonly Color Yellow = Hex(0xF5C842);
        public static readonly Color Red = Hex(0xF0505A);        // negative / danger
        public static readonly Color Purple = Hex(0x3D2A6E);     // big numerals
        public static readonly Color White = Color.white;
        public static readonly Color Muted = Hex(0xA9B1D6);

        public static Color ForKind(DKFeedbackKind kind)
        {
            switch (kind)
            {
                case DKFeedbackKind.Positive: return Green;
                case DKFeedbackKind.Negative: return Red;
            }

            return Cyan;
        }

        public static Color Hex(int rgb)
        {
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
        }

        public static string ToHtml(Color c)
        {
            return "#" + ColorUtility.ToHtmlStringRGB(c);
        }
    }
}
