using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>A pile of bricks: press E to take one (it goes straight into your hands).</summary>
    [DKInfo("L1.2", "Press E to take a brick from the pile. Endless, or a set number.")]
    [AddComponentMenu("Design Kit/Gameplay/Brick Pile")]
    public class DKBrickPile : DKInteractable
    {
        [Header("Brick Pile")]
        [Tooltip("The brick prefab handed to the player (needs a Brick component).")]
        public GameObject brickPrefab;
        [Tooltip("Bricks in the pile. 0 = endless.")]
        [Min(0)] public int bricks;

        private int m_Taken;

        private void Awake()
        {
            if (prompt == "Press E to use") prompt = "Press E to take a brick";
        }

        protected override bool CanFocus()
        {
            return brickPrefab != null && (bricks == 0 || m_Taken < bricks);
        }

        protected override void OnFired()
        {
            DKPlayerController player = FindFirstObjectByType<DKPlayerController>();
            if (brickPrefab == null || player == null) return;
            m_Taken++;
            GameObject go = Instantiate(brickPrefab, transform.position + Vector3.up, Quaternion.identity);
            go.name = brickPrefab.name;
            DKCarryable c = go.GetComponent<DKCarryable>();
            if (c != null) c.PickUp(player);
        }

        public override string Explain()
        {
            return "Press E to take a brick" + (bricks > 0 ? " (" + bricks + " in the pile)" : " (endless)") + ". Put it on a Build Grid.";
        }
    }
}
