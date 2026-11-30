using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>A foam dart shot by a Blaster. Flies straight, hits the first thing in its way, then drops away.</summary>
    [DKInfo("L1.2", "Foam dart from a Blaster: hits Targets, breaks crates, can defeat enemies. Made by the Blaster at runtime.")]
    [AddComponentMenu("Design Kit/Gameplay/Dart")]
    public class DKDart : DKBehaviour
    {
        private const float k_Radius = 0.12f;

        private Vector3 m_Velocity;
        private float m_Left;
        private DKBlasterData m_Data;
        private DKPlayerController m_Owner;
        private bool m_Spent;

        public void Launch(Vector3 velocity, float range, DKBlasterData data, DKPlayerController owner)
        {
            m_Velocity = velocity;
            m_Left = range;
            m_Data = data;
            m_Owner = owner;
            Collider c = GetComponent<Collider>();
            if (c != null) c.enabled = false;
        }

        private void Update()
        {
            if (m_Spent)
            {
                m_Velocity += Physics.gravity * Time.deltaTime;
                transform.position += m_Velocity * Time.deltaTime;
                return;
            }

            float step = m_Velocity.magnitude * Time.deltaTime;
            if (step <= 0f) return;
            RaycastHit[] hits = Physics.SphereCastAll(transform.position, k_Radius, m_Velocity.normalized, step, ~0, QueryTriggerInteraction.Collide);
            float bestDist = float.MaxValue;
            Collider best = null;
            Vector3 bestPoint = Vector3.zero;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider c = hits[i].collider;
                if (c == null || (m_Owner != null && c.transform.IsChildOf(m_Owner.transform))) continue;
                bool solid = !c.isTrigger;
                bool hittable = c.GetComponentInParent<DKTarget>() != null || c.GetComponentInParent<DKPatrolEnemy>() != null || c.GetComponentInParent<DKBreakable>() != null;
                if (!solid && !hittable) continue;
                if (hits[i].distance < bestDist)
                {
                    bestDist = hits[i].distance;
                    best = c;
                    bestPoint = hits[i].distance > 0f ? hits[i].point : transform.position;
                }
            }

            if (best != null)
            {
                transform.position = bestPoint;
                HitSomething(best);
                return;
            }

            transform.position += m_Velocity * Time.deltaTime;
            m_Left -= step;
            if (m_Left <= 0f) Spend();
        }

        private void HitSomething(Collider c)
        {
            DKTarget target = c.GetComponentInParent<DKTarget>();
            if (target != null) target.Hit();
            DKBreakable crate = c.GetComponentInParent<DKBreakable>();
            if (crate != null) crate.Shot();
            DKPatrolEnemy enemy = c.GetComponentInParent<DKPatrolEnemy>();
            if (enemy != null && m_Data != null && m_Data.defeatsEnemies) enemy.Defeat(null);
            if (m_Data != null && m_Data.hitFeedback != null) m_Data.hitFeedback.Play(transform.position);
            Spend();
            m_Velocity = -m_Velocity * 0.15f + Vector3.up * 2f;
        }

        private void Spend()
        {
            if (m_Spent) return;
            m_Spent = true;
            Destroy(gameObject, 1.5f);
        }

        public override string Explain()
        {
            return "Made by a Blaster when it fires. Hits Targets, Breakables and (if allowed) enemies.";
        }
    }
}
