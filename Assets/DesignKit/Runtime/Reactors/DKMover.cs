using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Moves an object along points. Moving platforms (always on), doors that slide open
    /// when a switch is ON, elevators that rise when 3 gems are collected.
    /// The player rides on top automatically.
    /// </summary>
    [DKInfo("L1.2", "Moving platform, sliding door or elevator. Moves along its points while the condition is true. Players ride on it.")]
    [AddComponentMenu("Design Kit/Reactors/Mover (Platform - Door - Elevator)")]
    [DefaultExecutionOrder(-50)]
    public class DKMover : DKReactor
    {
        [Header("Mover")]
        [Tooltip("How it moves: style, speed, wait, sound (Create ▸ Design Kit ▸ Data ▸ Mover Data).")]
        public DKMoverData data;
        [Tooltip("Placement: points relative to the start position. The first is usually (0,0,0).")]
        public List<Vector3> points = new List<Vector3> { Vector3.zero, new Vector3(0f, 0f, 4f) };

        private DKMoverData D
        {
            get { return data != null ? data : DKMoverData.Default; }
        }

        private Vector3 m_Origin;
        private int m_From;
        private int m_To = 1;
        private int m_Direction = 1;
        private float m_T;
        private float m_Wait;
        private bool m_Moving;

        private void Awake()
        {
            m_Origin = transform.position;
            if (points.Count < 2)
            {
                points = new List<Vector3> { Vector3.zero, new Vector3(0f, 0f, 4f) };
            }
        }

        protected override void OnActivate(bool instant)
        {
            m_Moving = true;
            if (D.style == DKMoverStyle.GoToEnd)
            {
                SetTarget(points.Count - 1, instant);
            }
            else if (!instant)
            {
                DKRuntime.PlaySound(D.moveSound);
            }
        }

        protected override void OnDeactivate(bool instant)
        {
            if (D.style == DKMoverStyle.GoToEnd)
            {
                m_Moving = true;
                SetTarget(0, instant);
            }
            else
            {
                m_Moving = false;
            }
        }

        private void SetTarget(int index, bool instant)
        {
            if (instant)
            {
                transform.position = m_Origin + points[index];
                m_From = index;
                m_To = index;
                m_T = 1f;
                return;
            }

            DKRuntime.PlaySound(D.moveSound);
            m_From = ClosestIndex();
            m_To = index;
            m_T = 0f;
            m_Wait = 0f;
        }

        private int ClosestIndex()
        {
            int best = 0;
            float bestDist = float.MaxValue;
            for (int i = 0; i < points.Count; i++)
            {
                float d = Vector3.Distance(transform.position, m_Origin + points[i]);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = i;
                }
            }

            return best;
        }

        private void Update()
        {
            if (!m_Moving || points.Count < 2)
            {
                return;
            }

            if (m_Wait > 0f)
            {
                m_Wait -= Time.deltaTime;
                return;
            }

            DKMoverData d = D;
            if (d.style == DKMoverStyle.GoToEnd && m_From == m_To)
            {
                return;
            }

            Vector3 a = d.style == DKMoverStyle.GoToEnd ? transform.position : m_Origin + points[m_From];
            Vector3 b = m_Origin + points[m_To];
            if (d.style == DKMoverStyle.GoToEnd)
            {
                // Constant speed straight to the target (can reverse mid-way).
                transform.position = Vector3.MoveTowards(transform.position, b, d.speed * Time.deltaTime);
                if ((transform.position - b).sqrMagnitude < 0.0001f)
                {
                    m_From = m_To;
                }

                return;
            }

            float length = Mathf.Max(0.01f, Vector3.Distance(a, b));
            m_T = Mathf.Min(1f, m_T + d.speed * Time.deltaTime / length);
            float k = d.smooth ? Mathf.SmoothStep(0f, 1f, m_T) : m_T;
            transform.position = Vector3.Lerp(a, b, k);

            if (m_T >= 1f)
            {
                m_T = 0f;
                m_Wait = d.waitAtPoints;
                NextSegment();
            }
        }

        private void NextSegment()
        {
            m_From = m_To;
            if (D.style == DKMoverStyle.Loop)
            {
                m_To = (m_To + 1) % points.Count;
                return;
            }

            if (m_To + m_Direction >= points.Count || m_To + m_Direction < 0)
            {
                m_Direction = -m_Direction;
            }

            m_To += m_Direction;
        }

        public override string Explain()
        {
            DKMoverData d = D;
            string src = data != null ? " ('" + data.name + "')" : " (no Mover Data: class defaults)";
            switch (d.style)
            {
                case DKMoverStyle.GoToEnd:
                    return WhenText() + ": slide to the last point. When not: return to the start. Speed " + d.speed + " m/s" + src + ".";
                case DKMoverStyle.Loop:
                    return WhenText() + ": loop through " + points.Count + " points at " + d.speed + " m/s" + src + ".";
            }

            return WhenText() + ": move back and forth through " + points.Count + " points at " + d.speed + " m/s" + src + ".";
        }

        public override void Validate(List<string> warnings)
        {
            if (data == null) warnings.Add("Assign Mover Data (e.g. Mover_SlowPlatform, Mover_Door) so speed lives in an asset (L3.4).");
        }

        private void OnDrawGizmos()
        {
            Vector3 origin = Application.isPlaying ? m_Origin : transform.position;
            Gizmos.color = DKPalette.Blue;
            for (int i = 0; i < points.Count; i++)
            {
                Gizmos.DrawWireSphere(origin + points[i], 0.2f);
                if (i > 0) Gizmos.DrawLine(origin + points[i - 1], origin + points[i]);
            }

            if (D.style == DKMoverStyle.Loop && points.Count > 2)
            {
                Gizmos.DrawLine(origin + points[points.Count - 1], origin + points[0]);
            }

            Renderer r = GetComponentInChildren<Renderer>();
            if (r != null && points.Count > 0)
            {
                Gizmos.color = new Color(0.18f, 0.55f, 0.94f, 0.5f);
                Vector3 offset = r.bounds.center - transform.position;
                Gizmos.DrawWireCube(origin + points[points.Count - 1] + offset, r.bounds.size);
            }
        }
    }
}
