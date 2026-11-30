using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A belt that carries whatever stands on it along its forward arrow (blue axis).
    /// Speed comes from Conveyor Data. Can be turned on/off with a condition (e.g. a lever).
    /// </summary>
    [DKInfo("L1.3", "Belt that carries the player and boxes along its forward arrow. Speed from Conveyor Data; optional 'Runs while' condition.")]
    [AddComponentMenu("Design Kit/Level/Conveyor Belt")]
    public class DKConveyor : DKBehaviour, IDKStandable
    {
        [Tooltip("Speed and box rules (Create ▸ Design Kit ▸ Data ▸ Conveyor Data).")]
        public DKConveyorData data;
        [Tooltip("Optional wiring: only runs while this is true. Empty = always.")]
        public DKConditionList runsWhile = new DKConditionList();
        [Tooltip("Part of this prefab: arrow markers that slide along to show the direction.")]
        public List<Transform> arrows = new List<Transform>();
        [Tooltip("Belt length in metres (for the Scene view arrow).")]
        [Min(0.5f)] public float length = 4f;

        private DKPlayerController m_Rider;
        private readonly List<Vector3> m_ArrowStart = new List<Vector3>();

        private DKConveyorData D
        {
            get { return data != null ? data : DKConveyorData.Default; }
        }

        private Vector3 Direction
        {
            get
            {
                Vector3 f = transform.forward;
                f.y = 0f;
                return f.normalized;
            }
        }

        private bool Running
        {
            get { return runsWhile.Evaluate(); }
        }

        private void Awake()
        {
            for (int i = 0; i < arrows.Count; i++) m_ArrowStart.Add(arrows[i] != null ? arrows[i].localPosition : Vector3.zero);
        }

        public void OnPlayerLanded(DKPlayerController player)
        {
            m_Rider = player;
        }

        public void OnPlayerLeft(DKPlayerController player)
        {
            if (m_Rider == player) m_Rider = null;
        }

        private void Update()
        {
            bool running = Running;
            if (running && m_Rider != null && m_Rider.IsGrounded)
            {
                m_Rider.AddExternalMotion(Direction * (D.speed * Time.deltaTime));
            }

            if (!running) return;
            // Arrows slide along their own belt tile (local Z, one tile = 1 unit) and wrap around.
            for (int i = 0; i < arrows.Count; i++)
            {
                Transform a = arrows[i];
                if (a == null) continue;
                float tile = a.parent != null ? Mathf.Max(0.01f, a.parent.lossyScale.z) : 1f;
                Vector3 s0 = m_ArrowStart[i];
                float z = Mathf.Repeat(a.localPosition.z + D.speed * Time.deltaTime / tile + 0.5f, 1f) - 0.5f;
                a.localPosition = new Vector3(s0.x, s0.y, z);
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            Rigidbody body = collision.rigidbody;
            if (body == null || body.isKinematic || !D.carriesBoxes || !Running) return;
            Vector3 v = body.linearVelocity;
            Vector3 along = Direction * D.speed;
            body.linearVelocity = new Vector3(Mathf.MoveTowards(v.x, along.x, 20f * Time.fixedDeltaTime), v.y, Mathf.MoveTowards(v.z, along.z, 20f * Time.fixedDeltaTime));
        }

        public override string Explain()
        {
            return D.Explain() + (runsWhile.IsEmpty ? "" : " Runs only while " + runsWhile.Describe() + ".");
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            runsWhile.CollectSources(reads);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = DKPalette.Yellow;
            Vector3 p = transform.position + Vector3.up * 0.4f;
            Gizmos.DrawLine(p - Direction * length * 0.5f, p + Direction * length * 0.5f);
            Gizmos.DrawWireSphere(p + Direction * length * 0.5f, 0.15f);
        }
    }
}
