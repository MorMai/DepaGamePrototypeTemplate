using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>L5.2 Badges: mark a milestone. Awarded by a Challenge (first try / fast) or a Badge Award reactor.</summary>
    [DKInfo("L5.2", "A badge that marks a milestone and gives points.")]
    [CreateAssetMenu(fileName = "Badge", menuName = "Design Kit/Learning/Badge", order = 41)]
    public class DKBadge : DKDataAsset
    {
        public string title = "First Try!";
        [TextArea(1, 3)] public string description = "Solved a challenge on the first attempt.";
        public Sprite icon;
        [Tooltip("Points added to the tracker's Points counter when awarded.")]
        public int points = 10;

        public override string Explain()
        {
            return "Badge '" + title + "': " + description + " (+" + points + " points). Marks a milestone (L5.2).";
        }
    }
}
