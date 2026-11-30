using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>How a blaster shoots: rate, dart speed and range, aim help, ammo and feedback.</summary>
    [DKInfo("L3.4", "Blaster numbers: shots per second, dart speed and range, aim help, ammo, sounds.")]
    [CreateAssetMenu(fileName = "Blaster_", menuName = "Design Kit/Data/Blaster Data", order = 33)]
    public class DKBlasterData : DKDataAsset
    {
        [Tooltip("Shots per second while you keep pressing Fire.")]
        [Range(0.5f, 15f)] public float shotsPerSecond = 4f;
        [Tooltip("Dart speed in metres per second.")]
        [Min(1f)] public float dartSpeed = 24f;
        [Tooltip("How far a dart flies before it drops (metres).")]
        [Min(1f)] public float range = 22f;
        [Tooltip("Aim help: darts curve toward a target within this angle (degrees) of where you face. 0 = none.")]
        [Range(0f, 45f)] public float aimAssistAngle = 20f;
        [Tooltip("Darts per pickup. 0 = endless.")]
        [Min(0)] public int ammo;
        [Tooltip("Darts defeat enemies they hit.")]
        public bool defeatsEnemies = true;
        [Tooltip("Prefab of the dart (needs a Dart component).")]
        public GameObject dartPrefab;
        [Tooltip("Played on every shot.")]
        public DKFeedbackData fireFeedback;
        [Tooltip("Played where a dart hits something.")]
        public DKFeedbackData hitFeedback;
        [Tooltip("Played when the player picks the blaster up.")]
        public DKFeedbackData pickupFeedback;

        public static DKBlasterData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKBlasterData>();
                    s_Default.hideFlags = HideFlags.HideAndDontSave;
                }

                return s_Default;
            }
        }

        private static DKBlasterData s_Default;

        public override string Explain()
        {
            return shotsPerSecond + " shots/s, darts fly " + range + " m at " + dartSpeed + " m/s" + (aimAssistAngle > 0f ? ", aim help " + aimAssistAngle + "°" : "") +
                   (ammo > 0 ? ", " + ammo + " darts" : ", endless darts") + (defeatsEnemies ? ", defeats enemies." : ".");
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            if (dartPrefab == null) warnings.Add("No Dart Prefab: the blaster cannot shoot.");
            if (fireFeedback == null) warnings.Add("No Fire Feedback: every shot needs a sound (L2.3).");
        }
    }
}
