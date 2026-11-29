using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>Lesson 3.4 "Item Stats": what a collectible is worth, how it sounds/looks when picked up and how it idles.</summary>
    [DKInfo("L3.4", "Item Stats: value, pickup feedback and idle animation of a collectible.")]
    [CreateAssetMenu(fileName = "Item_", menuName = "Design Kit/Data/Item Data", order = 21)]
    public class DKItemData : DKDataAsset
    {
        public string displayName = "Coin";
        [Tooltip("How much is added to the counter when picked up.")]
        public int value = 1;
        [Tooltip("Pickup feedback (L2.3: bright ding + sparkle + '+{value}').")]
        public DKFeedbackData pickupFeedback;
        [Tooltip("Shown on the HUD item slot (optional).")]
        public Sprite icon;

        [Header("Idle animation")]
        [Tooltip("Degrees per second. 0 = no spin.")]
        public float spinSpeed = 180f;
        [Tooltip("Metres up and down. 0 = no bob.")]
        [Min(0f)] public float bobHeight = 0.15f;
        [Min(0f)] public float bobSpeed = 4.7f;

        private static DKItemData s_Default;

        public static DKItemData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKItemData>();
                    s_Default.name = "Item (defaults)";
                }

                return s_Default;
            }
        }

        public override string Explain()
        {
            return "'" + displayName + "' is worth " + value + ". Pickup: " + (pickupFeedback != null ? pickupFeedback.Describe() : "no feedback") + ".";
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            if (pickupFeedback == null) warnings.Add("No pickup feedback. Coin = bright ding (L1.3).");
        }
    }
}
