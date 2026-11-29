using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>Lesson 3.4 "Enemy Config": speed, damage and patrol range for an enemy type.</summary>
    [DKInfo("L3.4", "Enemy Config: speed, damage, patrol range, stomp rules.")]
    [CreateAssetMenu(fileName = "Enemy_", menuName = "Design Kit/Data/Enemy Data", order = 22)]
    public class DKEnemyData : DKDataAsset
    {
        public string displayName = "Slime";
        [Min(0f)] public float moveSpeed = 2f;
        [Tooltip("Metres the enemy walks from its start point before turning around.")]
        [Min(0f)] public float patrolRange = 3f;
        [Tooltip("Seconds the enemy waits at each end.")]
        [Min(0f)] public float pauseAtEnds = 0.4f;
        [Min(0)] public int damage = 1;
        [Tooltip("Can the player defeat it by jumping on its head?")]
        public bool stompable = true;
        [Tooltip("How high the player bounces after a stomp.")]
        [Min(0f)] public float stompBounceHeight = 1.8f;
        public DKFeedbackData defeatFeedback;

        private static DKEnemyData s_Default;

        public static DKEnemyData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKEnemyData>();
                    s_Default.name = "Enemy (defaults)";
                }

                return s_Default;
            }
        }

        public override string Explain()
        {
            return "'" + displayName + "' walks " + patrolRange + " m each way at " + moveSpeed + " m/s, deals " + damage + " damage" +
                   (stompable ? ", can be stomped (bounce " + stompBounceHeight + " m)." : ", cannot be stomped.");
        }
    }
}
