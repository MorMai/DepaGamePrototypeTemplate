using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A physics rope tied to an anchor. Its free end (a Rope End child) can be picked up with E,
    /// carried (the rope drapes over the floor and edges) and plugged into a Rope Socket.
    /// The socket is a sensor, so a plugged rope can turn a switch ON, open a door or answer a challenge.
    /// Numbers (length, sag, stiffness) live in a Rope Data asset.
    /// How it works: a chain of points pulled down by gravity and held together at equal distances
    /// (verlet rope), drawn with a Line Renderer.
    /// </summary>
    [DKInfo("L3.3", "Physics rope from an anchor to a Rope End you can carry. Plug the end into a Rope Socket (sensor).")]
    [AddComponentMenu("Design Kit/Level/Rope")]
    [RequireComponent(typeof(LineRenderer))]
    public class DKRope : DKBehaviour
    {
        [Tooltip("Length, sag, stiffness, thickness, colour (Create ▸ Design Kit ▸ Data ▸ Rope Data).")]
        public DKRopeData data;
        [Tooltip("Part of this prefab: where the rope is tied. Defaults to this object.")]
        public Transform anchor;
        [Tooltip("Part of this prefab: the end you carry.")]
        public DKRopeEnd end;

        private const float k_PointRadius = 0.07f;
        private const int k_MaxOverlaps = 8;

        private Vector3[] m_Points;
        private Vector3[] m_Previous;
        private LineRenderer m_Line;
        private readonly Collider[] m_Overlaps = new Collider[k_MaxOverlaps];

        private DKRopeData D
        {
            get { return data != null ? data : DKRopeData.Default; }
        }

        public Vector3 AnchorPosition
        {
            get { return anchor != null ? anchor.position : transform.position; }
        }

        /// <summary>Where the free end is right now (the last point of the rope).</summary>
        public Vector3 EndPoint
        {
            get { return m_Points != null ? m_Points[m_Points.Length - 1] : (end != null ? end.transform.position : AnchorPosition); }
        }

        private void Awake()
        {
            if (anchor == null) anchor = transform;
            if (end == null) end = GetComponentInChildren<DKRopeEnd>();
            if (end != null) end.rope = this;
            m_Line = GetComponent<LineRenderer>();
            Init();
        }

        private void Init()
        {
            int n = D.segments + 1;
            m_Points = new Vector3[n];
            m_Previous = new Vector3[n];
            Vector3 a = AnchorPosition;
            Vector3 b = end != null ? end.transform.position : a + Vector3.down * D.length;
            for (int i = 0; i < n; i++)
            {
                m_Points[i] = Vector3.Lerp(a, b, i / (float)(n - 1));
                m_Previous[i] = m_Points[i];
            }

            ApplyLook();
        }

        private void ApplyLook()
        {
            if (m_Line == null) return;
            DKRopeData d = D;
            m_Line.positionCount = m_Points != null ? m_Points.Length : 0;
            m_Line.startWidth = d.thickness;
            m_Line.endWidth = d.thickness;
            m_Line.startColor = d.color;
            m_Line.endColor = d.color;
            m_Line.numCornerVertices = 2;
            m_Line.numCapVertices = 2;
            m_Line.useWorldSpace = true;
        }

        private void FixedUpdate()
        {
            Simulate(Time.fixedDeltaTime);
        }

        private void Simulate(float dt)
        {
            if (m_Points == null || m_Points.Length != D.segments + 1) Init();
            DKRopeData d = D;
            int n = m_Points.Length;
            float segment = d.length / (n - 1);
            Vector3 gravity = Physics.gravity * d.gravity * dt * dt;

            // 1. Move every free point by its own speed plus gravity (verlet).
            for (int i = 1; i < n; i++)
            {
                Vector3 velocity = (m_Points[i] - m_Previous[i]) * d.damping;
                m_Previous[i] = m_Points[i];
                m_Points[i] += velocity + gravity;
            }

            // 2. Pin the ends: the anchor, and the end if it is held or plugged in.
            bool endPinned = end != null && (end.IsHeld || end.IsPlugged);
            for (int k = 0; k < d.stiffness; k++)
            {
                m_Points[0] = AnchorPosition;
                if (endPinned) m_Points[n - 1] = end.PinPosition;

                // 3. Keep neighbours at the same distance.
                for (int i = 0; i < n - 1; i++)
                {
                    Vector3 delta = m_Points[i + 1] - m_Points[i];
                    float dist = delta.magnitude;
                    if (dist < 0.0001f) continue;
                    float error = (dist - segment) / dist;
                    bool fixedA = i == 0;
                    bool fixedB = i + 1 == n - 1 && endPinned;
                    if (fixedA && fixedB) continue;
                    if (fixedA) m_Points[i + 1] -= delta * error;
                    else if (fixedB) m_Points[i] += delta * error;
                    else
                    {
                        m_Points[i] += delta * (error * 0.5f);
                        m_Points[i + 1] -= delta * (error * 0.5f);
                    }
                }
            }

            // 4. Rest on the floor and drape over edges.
            if (d.collides)
            {
                for (int i = 1; i < n; i++)
                {
                    if (i == n - 1 && endPinned) continue;
                    m_Points[i] = PushOut(m_Points[i]);
                }
            }

            m_Points[0] = AnchorPosition;
            if (endPinned) m_Points[n - 1] = end.PinPosition;
            else if (end != null) end.FollowRope(m_Points[n - 1]);

            PullHolderBack(d, dt);
        }

        private Vector3 PushOut(Vector3 p)
        {
            int count = Physics.OverlapSphereNonAlloc(p, k_PointRadius, m_Overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int c = 0; c < count; c++)
            {
                Collider col = m_Overlaps[c];
                if (col == null || col is CharacterController || col is MeshCollider && !((MeshCollider)col).convex) continue;
                if (end != null && col.transform.IsChildOf(end.transform)) continue;
                Vector3 closest = col.ClosestPoint(p);
                Vector3 away = p - closest;
                float dist = away.magnitude;
                if (dist < 0.0001f)
                {
                    // Inside the collider: move up to its top.
                    p.y = col.bounds.max.y + k_PointRadius;
                    continue;
                }

                if (dist < k_PointRadius) p = closest + away / dist * k_PointRadius;
            }

            return p;
        }

        /// <summary>A tight rope pulls the player back; far too far and they let go.</summary>
        private void PullHolderBack(DKRopeData d, float dt)
        {
            if (end == null || !end.IsHeld || end.Holder == null) return;
            Vector3 toAnchor = AnchorPosition - end.PinPosition;
            float excess = toAnchor.magnitude - d.length;
            if (excess <= 0f) return;

            if (excess > d.letGoDistance)
            {
                end.Drop();
                if (!string.IsNullOrEmpty(d.letGoMessage)) DKScreens.ShowMessage(d.letGoMessage);
                return;
            }

            Vector3 pull = toAnchor.normalized * (excess * d.pullBack * dt);
            pull.y = 0f;
            end.Holder.AddExternalMotion(pull);
        }

        private void LateUpdate()
        {
            if (m_Line == null || m_Points == null) return;
            if (m_Line.positionCount != m_Points.Length) ApplyLook();
            m_Line.SetPositions(m_Points);
        }

        private void OnValidate()
        {
            if (m_Line == null) m_Line = GetComponent<LineRenderer>();
        }

        public override string Explain()
        {
            DKRopeData d = D;
            return "A " + d.length + " m rope tied here. Carry its end with E; plug it into a Rope Socket to fire the socket's actions." +
                   (data == null ? " (No Rope Data: class defaults.)" : "");
        }

        public override void Validate(List<string> warnings)
        {
            if (end == null && GetComponentInChildren<DKRopeEnd>() == null) warnings.Add("No Rope End child: add one so the player can carry the rope.");
            if (data == null) warnings.Add("Assign Rope Data (Create ▸ Design Kit ▸ Data ▸ Rope Data) to tune the rope without code.");
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = DKPalette.Yellow;
            Gizmos.DrawWireSphere(AnchorPosition, D.length);
        }
    }
}
