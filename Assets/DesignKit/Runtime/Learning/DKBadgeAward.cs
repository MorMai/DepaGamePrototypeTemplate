using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>Awards a badge when a condition becomes true, e.g. 'Correct Answers ≥ 3'.</summary>
    [DKInfo("L5.2", "Awards a badge (once) when the condition is true, e.g. 'Correct Answers ≥ 3'.")]
    [AddComponentMenu("Design Kit/Learning/Badge Award")]
    public class DKBadgeAward : DKReactor
    {
        [Header("Badge")]
        public DKBadge badge;

        private void Reset()
        {
            mode = DKReactMode.OnceWhenTrue;
        }

        protected override void OnActivate(bool instant)
        {
            if (badge != null && !when.IsEmpty)
            {
                DKLearningTracker.Instance.AwardBadge(badge);
            }
        }

        public override string Explain()
        {
            return WhenText() + ": award badge '" + (badge != null ? badge.title : "(none)") + "'" +
                   (badge != null && badge.points != 0 ? " (+" + badge.points + " points)." : ".");
        }

        public override void Validate(List<string> warnings)
        {
            if (badge == null) warnings.Add("Assign a Badge asset (Create ▸ Design Kit ▸ Learning ▸ Badge).");
            if (when.IsEmpty) warnings.Add("Add a condition, otherwise the badge is never awarded.");
        }
    }
}
