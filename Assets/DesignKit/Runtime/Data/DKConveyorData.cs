using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>How fast conveyor belts carry the player and boxes.</summary>
    [DKInfo("L3.4", "Conveyor belt speed for the player and for boxes.")]
    [CreateAssetMenu(fileName = "Conveyor_", menuName = "Design Kit/Data/Conveyor Data", order = 32)]
    public class DKConveyorData : DKDataAsset
    {
        [Tooltip("Metres per second along the belt (the arrow).")]
        public float speed = 2.5f;
        [Tooltip("Boxes (Rigidbodies) are carried too.")]
        public bool carriesBoxes = true;

        public static DKConveyorData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKConveyorData>();
                    s_Default.hideFlags = HideFlags.HideAndDontSave;
                }

                return s_Default;
            }
        }

        private static DKConveyorData s_Default;

        public override string Explain()
        {
            return "Carries the player" + (carriesBoxes ? " and boxes" : "") + " at " + speed + " m/s. Walking against it is slower.";
        }
    }
}
