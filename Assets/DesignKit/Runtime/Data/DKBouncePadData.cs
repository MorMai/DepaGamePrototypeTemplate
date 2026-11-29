using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>How high a kind of bounce pad throws the player.</summary>
    [DKInfo("L1.2", "How high a kind of bounce pad throws the player.")]
    [CreateAssetMenu(fileName = "BouncePad_", menuName = "Design Kit/Data/Bounce Pad Data", order = 28)]
    public class DKBouncePadData : DKDataAsset
    {
        [Tooltip("Height in metres the player is thrown to.")]
        [Min(0.5f)] public float bounceHeight = 6f;
        [Tooltip("How much the pad squashes when used.")]
        [Range(0f, 0.9f)] public float squash = 0.5f;
        public DKFeedbackData feedback;

        private static DKBouncePadData s_Default;

        public static DKBouncePadData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKBouncePadData>();
                    s_Default.name = "Bounce Pad (defaults)";
                }

                return s_Default;
            }
        }

        public override string Explain()
        {
            return "Throws the player " + bounceHeight + " m up.";
        }
    }
}
