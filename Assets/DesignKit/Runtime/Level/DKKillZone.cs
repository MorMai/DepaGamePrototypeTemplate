using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>An invisible volume (pit, water, void). Entering it counts as falling off the level.</summary>
    [DKInfo("L3.3", "Invisible pit/water volume. Entering it counts as a fall: back to the last checkpoint.")]
    [AddComponentMenu("Design Kit/Level/Kill Zone")]
    public class DKKillZone : DKBehaviour
    {
        private void Reset()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(10f, 1f, 10f), Vector3.zero);
        }

        private void Awake()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(10f, 1f, 10f), Vector3.zero);
        }

        private void OnTriggerEnter(Collider other)
        {
            DKPlayerController player = PlayerOf(other);
            if (player != null)
            {
                DKGame.Instance.PlayerFell(player);
            }
        }

        public override string Explain()
        {
            return "Entering this volume counts as a fall (see Level Data > Fall Costs Health).";
        }

        private void OnDrawGizmos()
        {
            BoxCollider box = GetComponent<BoxCollider>();
            if (box == null) return;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(1f, 0.3f, 0.35f, 0.15f);
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.color = DKPalette.Red;
            Gizmos.DrawWireCube(box.center, box.size);
        }
    }
}
