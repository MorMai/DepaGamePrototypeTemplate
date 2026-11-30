using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A ladder zone. Walk into it and push toward the ladder to climb; push away to go down; Jump to let go.
    /// At the top the player steps onto the ledge. Climb speed is in Player Data.
    /// Place it with its blue arrow (forward) pointing AWAY from the wall, toward where the player stands.
    /// </summary>
    [DKInfo("L1.3", "Climbable zone. Push toward it to climb, away to go down, Jump to let go. Speed: Player Data > Climb Speed.")]
    [AddComponentMenu("Design Kit/Level/Ladder")]
    public class DKLadder : DKBehaviour
    {
        [Tooltip("Height of the ladder in metres (the zone and the top step use it).")]
        [Min(0.5f)] public float height = 4f;

        /// <summary>The direction the player faces while climbing (into the wall).</summary>
        public Vector3 ClimbDirection
        {
            get
            {
                Vector3 f = -transform.forward;
                f.y = 0f;
                return f.sqrMagnitude > 0f ? f.normalized : Vector3.forward;
            }
        }

        public float TopY
        {
            get { return transform.position.y + height; }
        }

        public Vector3 ClosestPointOnLine(Vector3 p)
        {
            // The line the player climbs on: just in front of the ladder, centred on it.
            Vector3 basePoint = transform.position - ClimbDirection * 0.45f;
            return new Vector3(basePoint.x, p.y, basePoint.z);
        }

        private void Reset()
        {
            Fit();
        }

        private void Awake()
        {
            Fit();
        }

        private void Fit()
        {
            BoxCollider box = GetComponent<BoxCollider>();
            if (box == null) box = gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(1.2f, height + 0.6f, 1.2f);
            box.center = new Vector3(0f, (height + 0.6f) * 0.5f, 0.45f);
        }

        private void OnTriggerStay(Collider other)
        {
            DKPlayerController player = PlayerOf(other);
            if (player != null) player.EnterLadder(this);
        }

        private void OnTriggerExit(Collider other)
        {
            DKPlayerController player = PlayerOf(other);
            if (player != null) player.ExitLadder(this);
        }

        public override string Explain()
        {
            return "A " + height + " m ladder. Push toward it to climb; Jump lets go. Climb speed comes from Player Data.";
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = DKPalette.Yellow;
            Vector3 top = transform.position + Vector3.up * height;
            Gizmos.DrawLine(transform.position, top);
            Gizmos.DrawLine(top, top + ClimbDirection * 0.8f);
        }
    }
}
