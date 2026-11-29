using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>How a kind of falling platform behaves.</summary>
    [DKInfo("L1.3", "Timing of falling platforms: shake, fall, return.")]
    [CreateAssetMenu(fileName = "FallingPlatform_", menuName = "Design Kit/Data/Falling Platform Data", order = 27)]
    public class DKFallingPlatformData : DKDataAsset
    {
        [Tooltip("Seconds of shaking before it drops.")]
        [Min(0f)] public float delay = 0.6f;
        [Tooltip("How far it shakes, in metres.")]
        [Min(0f)] public float shakeAmount = 0.05f;
        public float fallAcceleration = 15f;
        [Tooltip("How far it falls before vanishing.")]
        public float fallDistance = 25f;
        [Tooltip("Seconds after falling before it returns. 0 = never returns.")]
        [Min(0f)] public float respawnAfter = 3f;
        public AudioClip fallSound;
        public DKFeedbackData feedback;

        private static DKFallingPlatformData s_Default;

        public static DKFallingPlatformData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKFallingPlatformData>();
                    s_Default.name = "Falling Platform (defaults)";
                }

                return s_Default;
            }
        }

        public override string Explain()
        {
            return "Shakes " + delay + " s, then falls" + (respawnAfter > 0f ? "; returns after " + respawnAfter + " s." : " for good.");
        }
    }
}
