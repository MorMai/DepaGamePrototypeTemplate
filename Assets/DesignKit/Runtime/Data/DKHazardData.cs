using UnityEngine;

namespace DepaGame.DesignKit
{
    public enum DKHazardEffect
    {
        [InspectorName("Damage (lose health, get knocked back)")] Damage,
        [InspectorName("Respawn at checkpoint (no health loss)")] Respawn,
        [InspectorName("Damage + respawn at checkpoint")] DamageAndRespawn
    }

    /// <summary>What a kind of hazard does: "Spikes" (1 damage), "Lava" (damage + respawn), "Water" (respawn only).</summary>
    [DKInfo("L3.2", "What a kind of hazard does: damage and/or respawn, plus its negative feedback.")]
    [CreateAssetMenu(fileName = "Hazard_", menuName = "Design Kit/Data/Hazard Data", order = 25)]
    public class DKHazardData : DKDataAsset
    {
        public string displayName = "Spikes";
        [Tooltip("L3.3 hands-on: hitting a hazard sends you back to the checkpoint.")]
        public DKHazardEffect effect = DKHazardEffect.DamageAndRespawn;
        [Min(0)] public int damage = 1;
        [Tooltip("Keep hurting while the player stays inside (after their invulnerable time).")]
        public bool hurtWhileInside = true;
        [Tooltip("Negative feedback should teach (L2.3): red flash + hit sound.")]
        public DKFeedbackData feedback;

        private static DKHazardData s_Default;

        public static DKHazardData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKHazardData>();
                    s_Default.name = "Hazard (defaults)";
                }

                return s_Default;
            }
        }

        public override string Explain()
        {
            string what = effect == DKHazardEffect.Respawn ? "sends the player back to the checkpoint"
                : effect == DKHazardEffect.DamageAndRespawn ? "costs " + damage + " health and sends the player back to the checkpoint"
                : "costs " + damage + " health and knocks the player back";
            return "'" + displayName + "' " + what + ".";
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            if (feedback == null) warnings.Add("Negative feedback should teach (L2.3): add a red flash + low hit sound.");
        }
    }
}
