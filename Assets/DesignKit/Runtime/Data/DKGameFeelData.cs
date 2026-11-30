using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Project-wide "how the game communicates" numbers: message timing, shake strength, signifier look,
    /// pressure plate colours… Kept in ONE asset so every screen and object behaves the same way
    /// (L2.2 Consistency: learn it once) and designers tune it without code (L3.4).
    /// The Game Manager references it; if it doesn't, the asset named "DesignKit_GameFeel" in a Resources folder is used.
    /// </summary>
    [DKInfo("L2.2", "Project-wide feel: message timing, shake, signifier look, plate colours. One per project = consistency.")]
    [CreateAssetMenu(fileName = "DesignKit_GameFeel", menuName = "Design Kit/Data/Game Feel Data", order = 30)]
    public class DKGameFeelData : DKDataAsset
    {
        public const string ResourceName = "DesignKit_GameFeel";

        [Header("Messages & screens (L2.4)")]
        [Min(0.5f)] public float messageSeconds = 3.5f;
        [Min(0.3f)] public float toastSeconds = 1.6f;
        [Range(0f, 1f)] public float flashStrength = 0.45f;
        [Min(0.1f)] public float flashFadeSpeed = 1.5f;
        [Tooltip("Text shown when a checkpoint is reached. Empty = none.")]
        public string checkpointToast = "Checkpoint!";

        [Header("Respawn (L2.2 Forgiveness)")]
        [Tooltip("Seconds of fade before the player reappears at the checkpoint.")]
        [Min(0f)] public float respawnDelay = 0.15f;

        [Header("Juice (L2.3)")]
        [Min(0.05f)] public float punchSeconds = 0.3f;
        [Tooltip("Camera offset in metres at shake strength 1.")]
        public float shakeMaxOffset = 0.35f;
        [Tooltip("Camera tilt in degrees at shake strength 1.")]
        public float shakeMaxTilt = 2.5f;
        [Tooltip("How fast shake calms down.")]
        public float shakeRecovery = 2.5f;
        [Min(0.2f)] public float popTextSeconds = 0.9f;
        [Min(0.5f)] public float popTextSize = 5f;
        [Tooltip("Seconds for objects to pop in/out (Show/Hide reactor).")]
        [Min(0f)] public float showHideSeconds = 0.25f;
        [Tooltip("Height a checkpoint flag rises when activated.")]
        public float checkpointFlagRise = 1.2f;

        [Header("Signifiers (L2.2: same hint everywhere)")]
        public Color signifierColor = new Color(0.96f, 0.78f, 0.26f);
        [Range(0f, 1f)] public float signifierStrength = 0.6f;
        [Min(0.1f)] public float signifierPulseSpeed = 3f;
        [Tooltip("Signifiers show when the player is this close. 0 = always.")]
        [Min(0f)] public float signifierDistance = 8f;
        public string signifierMarker = "▼";
        [Tooltip("Outline the Interactable that E will use (lever, chest, rope end, block...). Colour and width: Assets/DesignKit/Rendering/DK_OutlineSettings.")]
        public bool outlineFocused = true;

        [Header("Interaction")]
        [Tooltip("How close the player must be to press E on an Interactable.")]
        [Min(0.5f)] public float interactRange = 2f;

        [Header("Pressure plates")]
        public Color plateIdleColor = new Color(0.96f, 0.6f, 0.23f);
        public Color platePressedColor = new Color(0.42f, 0.8f, 0.35f);
        public float platePressDepth = 0.08f;
        [Tooltip("How much plates, buttons, sockets and answer slots glow in their state colour, so the colour reads the same in light and shadow.")]
        [Range(0f, 1f)] public float stateGlow = 0.35f;

        [Header("Answer platforms (L5)")]
        public Color answerIdleColor = new Color(0.17f, 0.21f, 0.44f);
        public Color answerSelectedColor = new Color(0.18f, 0.77f, 0.94f);
        public Color answerCorrectColor = new Color(0.42f, 0.8f, 0.35f);
        public Color answerWrongColor = new Color(0.94f, 0.31f, 0.35f);

        private static DKGameFeelData s_Fallback;

        /// <summary>The feel asset in use: the Game Manager's, else Resources/DesignKit_GameFeel, else defaults.</summary>
        public static DKGameFeelData Active
        {
            get
            {
                DKGame game = DKGame.Current;
                if (game != null && game.feel != null)
                {
                    return game.feel;
                }

                if (s_Fallback == null)
                {
                    s_Fallback = Resources.Load<DKGameFeelData>(ResourceName);
                    if (s_Fallback == null)
                    {
                        s_Fallback = CreateInstance<DKGameFeelData>();
                        s_Fallback.name = "GameFeel (defaults)";
                    }
                }

                return s_Fallback;
            }
        }

        public override string Explain()
        {
            return "One per project. Every message, shake, signifier and plate uses these numbers, so the game behaves the same everywhere (L2.2 Consistency).";
        }
    }
}
