using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L4.1 Asset Requirements for Real-Time Games, as data: "Set the targets before you generate, not after."
    /// Used by Design Kit ▸ Check Selected Asset to check a Meshy / Mixamo import.
    /// </summary>
    [DKInfo("L4.1", "Asset requirements: polygon budget, texture size, scale, rig. Set targets before you generate.")]
    [CreateAssetMenu(fileName = "AssetSpec_", menuName = "Design Kit/Data/Asset Spec (L4)", order = 29)]
    public class DKAssetSpecData : DKDataAsset
    {
        public enum AssetRole
        {
            [InspectorName("Player / hero character")] Character,
            [InspectorName("Enemy")] Enemy,
            [InspectorName("Prop")] Prop
        }

        public AssetRole role = AssetRole.Character;

        [Header("Polygon budget (triangles)")]
        public int minTriangles = 10000;
        public int maxTriangles = 30000;

        [Header("Textures")]
        public int minTextureSize = 1024;
        public int maxTextureSize = 2048;

        [Header("Scale (1 unit = 1 m)")]
        [Tooltip("Expected height in metres (player ≈ 1.8, small enemy ≈ 0.8).")]
        public float expectedHeight = 1.8f;
        [Tooltip("Allowed difference, in percent.")]
        [Range(0, 100)] public int heightTolerancePercent = 25;

        [Header("Rig & animation (L4.3)")]
        public bool requireHumanoidRig = true;
        [Tooltip("Clip names that must loop (Mixamo: tick 'Loop' / Loop Time).")]
        public string[] loopingClips = { "Idle", "Walk", "Run" };

        public override string Explain()
        {
            return role + ": " + minTriangles + "–" + maxTriangles + " tris, textures " + minTextureSize + "–" + maxTextureSize +
                   " px, about " + expectedHeight + " m tall (1 unit = 1 m)" + (requireHumanoidRig ? ", Humanoid rig." : ".");
        }
    }
}
