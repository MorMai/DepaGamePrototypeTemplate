using TMPro;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// The look of the in-game UI (HUD, messages, prompts, menus): sprites from the Kenney UI Pack,
    /// the Kenney Future fonts, colours and UI sounds. Swap the sprites to re-skin every screen at once,
    /// then run Design Kit ▸ Rebuild HUD &amp; Screens. The kit's skin lives in Data/Resources (DK_UISkin).
    /// </summary>
    [DKInfo("L2.4", "The game UI's look: panel and button sprites, fonts, icon set, colours and UI sounds. One asset re-skins every screen.")]
    [CreateAssetMenu(fileName = "UISkin_", menuName = "Design Kit/Data/UI Skin", order = 40)]
    public class DKUISkin : DKDataAsset
    {
        public const string ResourceName = "DK_UISkin";

        [Header("Panels & buttons (9-sliced sprites)")]
        [Tooltip("Main panel: HUD boxes, screens.")]
        public Sprite panel;
        [Tooltip("Light panel: objective strip, dialogue box.")]
        public Sprite panelLight;
        [Tooltip("Highlight panel: coins, prompt.")]
        public Sprite panelAccent;
        public Sprite buttonPrimary;
        public Sprite buttonSecondary;
        [Tooltip("Square key cap that shows which key to press (E).")]
        public Sprite keyCap;

        [Header("Icons")]
        public Sprite heart;
        public Sprite coin;
        public Sprite timer;
        public Sprite star;
        public Sprite item;
        [Tooltip("Shown at the start of a dialogue message (a speech bubble).")]
        public Sprite speech;

        [Header("Fonts (TextMesh Pro)")]
        [Tooltip("Titles, numbers, buttons.")]
        public TMP_FontAsset titleFont;
        [Tooltip("Messages and longer text.")]
        public TMP_FontAsset bodyFont;

        [Header("Colours")]
        public Color panelColor = Color.white;
        public Color textOnPanel = Color.white;
        public Color textOnLight = new Color(0.16f, 0.2f, 0.32f);
        public Color textOnAccent = new Color(0.29f, 0.2f, 0.04f);
        public Color outline = new Color(0.1f, 0.14f, 0.27f);
        public Color heartFull = new Color(0.95f, 0.3f, 0.35f);
        public Color heartEmpty = new Color(0.2f, 0.24f, 0.38f, 0.7f);
        public Color backdrop = new Color(0.04f, 0.08f, 0.2f, 0.72f);
        [Tooltip("Pixels per unit multiplier for sliced sprites: higher = smaller rounded corners.")]
        [Range(0.3f, 3f)] public float cornerScale = 0.8f;

        [Header("Sounds")]
        public AudioClip buttonClick;
        public AudioClip buttonHover;
        public AudioClip messagePop;

        private static DKUISkin s_Active;

        /// <summary>The kit skin from Resources (null if it was never built: the UI then uses flat colours).</summary>
        public static DKUISkin Active
        {
            get
            {
                if (s_Active == null) s_Active = Resources.Load<DKUISkin>(ResourceName);
                return s_Active;
            }
            set { s_Active = value; }
        }

        public override string Explain()
        {
            return "Re-skins the HUD, messages, prompt, pause/result screens and menus. After changing it, run Design Kit > Rebuild HUD & Screens.";
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            if (panel == null || buttonPrimary == null) warnings.Add("Panel and Button sprites are empty: the UI falls back to flat boxes.");
            if (titleFont == null) warnings.Add("No Title Font: TextMesh Pro's default font is used.");
        }
    }
}
