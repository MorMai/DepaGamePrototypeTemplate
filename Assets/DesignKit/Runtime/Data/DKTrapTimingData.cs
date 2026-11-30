using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Rhythm of a timed trap: safe → warning → danger → safe… (L1.3 Teach/Test: a readable pattern the player can learn).
    /// </summary>
    [DKInfo("L3.4", "Timed trap rhythm: seconds safe, seconds of warning, seconds dangerous. Same asset = same rhythm everywhere.")]
    [CreateAssetMenu(fileName = "TrapTiming_", menuName = "Design Kit/Data/Trap Timing Data", order = 31)]
    public class DKTrapTimingData : DKDataAsset
    {
        [Tooltip("Seconds the trap is down and safe.")]
        [Min(0.1f)] public float safeSeconds = 1.6f;
        [Tooltip("Seconds of warning (spikes peek out and rattle) before it becomes dangerous. Fair traps warn.")]
        [Min(0f)] public float warnSeconds = 0.5f;
        [Tooltip("Seconds the trap is up and hurts.")]
        [Min(0.1f)] public float dangerSeconds = 1.2f;
        [Tooltip("How far the spikes move up (metres).")]
        [Min(0.05f)] public float raiseHeight = 0.5f;
        [Tooltip("Optional: played when the spikes shoot up.")]
        public DKFeedbackData upFeedback;
        [Tooltip("Optional: played when the warning starts.")]
        public DKFeedbackData warnFeedback;

        public float Cycle
        {
            get { return safeSeconds + warnSeconds + dangerSeconds; }
        }

        public static DKTrapTimingData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKTrapTimingData>();
                    s_Default.hideFlags = HideFlags.HideAndDontSave;
                }

                return s_Default;
            }
        }

        private static DKTrapTimingData s_Default;

        public override string Explain()
        {
            return "Safe " + safeSeconds + " s → warning " + warnSeconds + " s → dangerous " + dangerSeconds + " s (one cycle = " + Cycle.ToString("0.##") + " s).";
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            if (warnSeconds <= 0f) warnings.Add("No warning time: players cannot read the trap (L2.2). Try 0.3–0.6 s.");
        }
    }
}
