using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Lesson 3.4: every number that decides how the player feels, kept OUT of the code.
    /// Duplicate this asset (Ctrl+D) to try a different feel without touching scripts.
    /// </summary>
    [DKInfo("L3.4", "Player Data: every number that decides how the player feels. Duplicate it to try another feel.")]
    [CreateAssetMenu(fileName = "PlayerData", menuName = "Design Kit/Data/Player Data", order = 20)]
    public class DKPlayerData : DKDataAsset
    {
        [Header("Movement feel (L3.3)")]
        [Tooltip("Top running speed in metres per second.")]
        [Min(0f)] public float moveSpeed = 5f;
        [Tooltip("How quickly the player reaches top speed. Higher = snappier.")]
        [Min(0f)] public float acceleration = 45f;
        [Tooltip("How quickly the player stops when you let go.")]
        [Min(0f)] public float deceleration = 60f;
        [Tooltip("How much you can steer in the air. 0 = none, 1 = same as on the ground.")]
        [Range(0f, 1f)] public float airControl = 0.6f;
        [Tooltip("How fast the character turns to face where it moves.")]
        [Min(0f)] public float turnSpeed = 12f;

        [Header("Jump (testable numbers, L1.4)")]
        [Tooltip("Jump peak height in metres. The course example uses 2.5 m.")]
        [Min(0.1f)] public float jumpHeight = 2.5f;
        [Tooltip("Seconds to reach the peak. The course example uses 0.4 s.")]
        [Min(0.05f)] public float timeToPeak = 0.4f;
        [Tooltip("Gravity is multiplied by this while falling. >1 makes jumps feel less floaty.")]
        [Min(1f)] public float fallGravityMultiplier = 1.6f;
        [Min(1f)] public float maxFallSpeed = 25f;
        [Tooltip("1 = single jump, 2 = double jump, 3 = triple jump...")]
        [Range(1, 5)] public int maxJumps = 2;
        [Tooltip("Air jump strength compared to the first jump. The course example: 2nd jump = 70% height.")]
        [Range(0.1f, 1.5f)] public float airJumpHeightRatio = 0.7f;

        [Header("Jumps that feel fair (L3.3)")]
        [Tooltip("Coyote time: you can still jump this many seconds after walking off a ledge.")]
        [Range(0f, 0.3f)] public float coyoteTime = 0.12f;
        [Tooltip("Jump buffer: press jump this many seconds before landing and it still jumps.")]
        [Range(0f, 0.3f)] public float jumpBuffer = 0.12f;
        [Tooltip("Variable height: releasing jump early makes a shorter jump.")]
        public bool variableJumpHeight = true;
        [Tooltip("Upward speed is multiplied by this when you release jump early.")]
        [Range(0.1f, 1f)] public float jumpCutMultiplier = 0.5f;

        [Header("Health & forgiveness (L2.2)")]
        [Min(1)] public int maxHealth = 3;
        [Tooltip("Seconds the player cannot be hurt again after a hit.")]
        [Min(0f)] public float invulnerableTime = 1f;
        [Tooltip("How hard a hit pushes the player away.")]
        [Min(0f)] public float knockback = 7f;
        [Tooltip("How fast the knockback push fades (m/s per second).")]
        [Min(0f)] public float knockbackRecovery = 20f;
        [Tooltip("Small upward hop when hurt (m/s).")]
        [Min(0f)] public float hurtHop = 4f;

        [Header("Physics objects (L3.2)")]
        [Tooltip("How hard the player pushes objects that have a Rigidbody (boxes).")]
        [Min(0f)] public float pushStrength = 2.5f;

        [Header("Ladders")]
        [Tooltip("Metres per second up and down a ladder.")]
        [Min(0.5f)] public float climbSpeed = 3.5f;

        [Header("Juice: squash & stretch (L2.3)")]
        [Tooltip("Stretch when jumping. 0.4 = 40% taller and thinner.")]
        [Range(0f, 0.8f)] public float jumpStretch = 0.4f;
        [Tooltip("Squash when landing. 0.3 = 30% flatter and wider.")]
        [Range(0f, 0.8f)] public float landSquash = 0.3f;
        [Tooltip("Only landings faster than this (m/s) squash and play the land feedback.")]
        [Min(0f)] public float landFeedbackMinSpeed = 2f;

        [Header("Feedback assets (L2.3)")]
        public DKFeedbackData jumpFeedback;
        public DKFeedbackData landFeedback;
        public DKFeedbackData hurtFeedback;

        /// <summary>Gravity that gives exactly jumpHeight at timeToPeak.</summary>
        public float Gravity
        {
            get { return 2f * jumpHeight / (timeToPeak * timeToPeak); }
        }

        /// <summary>Upward speed needed to reach jumpHeight.</summary>
        public float JumpVelocity
        {
            get { return 2f * jumpHeight / timeToPeak; }
        }

        private static DKPlayerData s_Default;

        /// <summary>Used when no asset is assigned. The numbers are the field defaults above (one source of truth).</summary>
        public static DKPlayerData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKPlayerData>();
                    s_Default.name = "PlayerData (defaults)";
                }

                return s_Default;
            }
        }

        public override string Explain()
        {
            return string.Format("Runs {0} m/s (accel {1}, air control {2:0%}). Testable jump: peak {3} m, {4} s to peak " +
                                 "(gravity {5:0.0} m/s²). {6} jump(s); air jumps {7:0%} height. Coyote {8} s, buffer {9} s. {10} health.",
                moveSpeed, acceleration, airControl, jumpHeight, timeToPeak, Gravity, maxJumps, airJumpHeightRatio, coyoteTime, jumpBuffer, maxHealth);
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            if (jumpFeedback == null || landFeedback == null || hurtFeedback == null)
                warnings.Add("Assign jump / land / hurt Feedback Data: every event needs a sound (L1.3).");
        }
    }
}
