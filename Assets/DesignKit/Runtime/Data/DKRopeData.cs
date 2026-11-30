using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// How a rope behaves: its length, how heavy it hangs and how it looks.
    /// One asset can be shared by every rope in your game.
    /// </summary>
    [DKInfo("L3.4", "Rope numbers: length, sag, thickness, colour and what happens when you pull too far.")]
    [CreateAssetMenu(fileName = "Rope_", menuName = "Design Kit/Data/Rope Data", order = 30)]
    public class DKRopeData : DKDataAsset
    {
        [Header("Shape")]
        [Tooltip("Metres from the anchor to the end. The player cannot carry the end further than this.")]
        [Min(1f)] public float length = 9f;
        [Tooltip("Points along the rope. More = smoother drape, a little more work for the computer.")]
        [Range(6, 48)] public int segments = 22;
        [Tooltip("Thickness of the drawn rope in metres.")]
        [Range(0.02f, 0.4f)] public float thickness = 0.09f;
        public Color color = new Color(0.62f, 0.42f, 0.25f);

        [Header("Physics feel")]
        [Tooltip("1 = normal gravity. Lower = floaty rope, higher = heavy cable.")]
        [Range(0f, 3f)] public float gravity = 1f;
        [Tooltip("How much speed each point keeps per step. Lower = calmer, less swinging.")]
        [Range(0.8f, 1f)] public float damping = 0.97f;
        [Tooltip("Solver passes per frame. More = stiffer, less stretchy rope.")]
        [Range(4, 60)] public int stiffness = 24;
        [Tooltip("Does the rope rest on the floor and drape over edges?")]
        public bool collides = true;

        [Header("Pulling too far")]
        [Tooltip("When the rope is tight, the player is pulled back this strongly (metres per second per metre too far).")]
        [Min(0f)] public float pullBack = 8f;
        [Tooltip("If the player gets this many metres past the length, they let go.")]
        [Min(0.2f)] public float letGoDistance = 2.5f;
        [Tooltip("Message shown when the player lets go because they went too far. Empty = none.")]
        public string letGoMessage = "Too far: the rope slipped out of your hands.";

        public static DKRopeData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKRopeData>();
                    s_Default.hideFlags = HideFlags.HideAndDontSave;
                }

                return s_Default;
            }
        }

        private static DKRopeData s_Default;

        public override string Explain()
        {
            return length + " m rope, " + segments + " points, gravity x" + gravity + ". Pulled back when tight; let go " + letGoDistance + " m past the length.";
        }
    }
}
