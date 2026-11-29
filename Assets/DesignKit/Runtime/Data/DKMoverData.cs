using UnityEngine;

namespace DepaGame.DesignKit
{
    public enum DKMoverStyle
    {
        [InspectorName("Back and forth while active (platform)")] PingPong,
        [InspectorName("Loop through points while active")] Loop,
        [InspectorName("Go to the last point while active, return when not (door)")] GoToEnd
    }

    /// <summary>How a kind of moving thing moves: "Slow Platform", "Fast Platform", "Heavy Door", "Elevator".
    /// The path (points) stays on the object in the scene, because it is placement, not tuning.</summary>
    [DKInfo("L1.2", "How a kind of moving thing moves: style, speed, wait, sound.")]
    [CreateAssetMenu(fileName = "Mover_", menuName = "Design Kit/Data/Mover Data", order = 26)]
    public class DKMoverData : DKDataAsset
    {
        public DKMoverStyle style = DKMoverStyle.PingPong;
        [Min(0.01f)] public float speed = 2f;
        [Tooltip("Seconds to wait at each point.")]
        [Min(0f)] public float waitAtPoints = 0.5f;
        [Tooltip("Ease in/out at each point.")]
        public bool smooth = true;
        public AudioClip moveSound;

        private static DKMoverData s_Default;

        public static DKMoverData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKMoverData>();
                    s_Default.name = "Mover (defaults)";
                }

                return s_Default;
            }
        }

        public override string Explain()
        {
            return style + " at " + speed + " m/s, waits " + waitAtPoints + " s at each point" + (smooth ? ", eases in/out." : ".");
        }
    }
}
