using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A simple enemy that walks back and forth. Numbers come from an Enemy Data asset (L3.4).
    /// Touching it hurts; jumping on its head defeats it (if stompable).
    /// Swap its model for your Meshy enemy in L4.2.
    /// </summary>
    [DKInfo("L3.4", "Walks back and forth using Enemy Data (speed, damage, patrol range). Stomp it to defeat it.")]
    [AddComponentMenu("Design Kit/Level/Patrol Enemy")]
    public class DKPatrolEnemy : DKBehaviour
    {
        [Tooltip("Speed, damage, patrol range, stomp rules, defeat feedback (L3.4 Enemy Config).")]
        public DKEnemyData data;
        [Tooltip("Placement: local direction to patrol along.")]
        public Vector3 patrolDirection = Vector3.right;
        [Tooltip("Part of this prefab: Animator on the model gets a 'Speed' float.")]
        public Animator animator;
        [Tooltip("Wiring: actions when defeated (e.g. add 1 to Score).")]
        public DKActionList onDefeated = new DKActionList();

        private const float k_StompHeightMargin = 0.4f;
        private const float k_TurnSpeed = 10f;
        private const float k_SquashSeconds = 0.25f;

        private Vector3 m_Start;
        private Vector3 m_Axis;
        private float m_Offset;
        private int m_Direction = 1;
        private float m_Pause;
        private bool m_Defeated;
        private static readonly int k_Speed = Animator.StringToHash("Speed");

        private DKEnemyData D { get { return data != null ? data : DKEnemyData.Default; } }
        private float Speed { get { return D.moveSpeed; } }
        private float Range { get { return D.patrolRange; } }

        private void Awake()
        {
            m_Start = transform.position;
            m_Axis = transform.TransformDirection(patrolDirection.sqrMagnitude > 0f ? patrolDirection.normalized : Vector3.right);
            m_Axis.y = 0f;
            m_Axis.Normalize();
            DKUtil.EnsureTrigger(gameObject, new Vector3(1f, 1f, 1f), new Vector3(0f, 0.5f, 0f));
        }

        private void Update()
        {
            if (m_Defeated)
            {
                return;
            }

            if (m_Pause > 0f)
            {
                m_Pause -= Time.deltaTime;
                SetAnimSpeed(0f);
                return;
            }

            m_Offset += m_Direction * Speed * Time.deltaTime;
            if (Mathf.Abs(m_Offset) >= Range)
            {
                m_Offset = Mathf.Sign(m_Offset) * Range;
                m_Direction = -m_Direction;
                m_Pause = D.pauseAtEnds;
            }

            transform.position = m_Start + m_Axis * m_Offset;
            Vector3 facing = m_Axis * m_Direction;
            if (facing.sqrMagnitude > 0f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(facing), Time.deltaTime * k_TurnSpeed);
            }

            SetAnimSpeed(1f);
        }

        private void SetAnimSpeed(float v)
        {
            if (animator != null && animator.isActiveAndEnabled)
            {
                animator.SetFloat(k_Speed, v);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            Touch(other);
        }

        private void OnTriggerStay(Collider other)
        {
            Touch(other);
        }

        private void Touch(Collider other)
        {
            if (m_Defeated)
            {
                return;
            }

            DKPlayerController player = PlayerOf(other);
            if (player == null)
            {
                return;
            }

            bool fromAbove = player.VerticalVelocity < 0f && player.transform.position.y > transform.position.y + k_StompHeightMargin;
            bool stompable = D.stompable;
            if (stompable && fromAbove)
            {
                Defeat(player);
                return;
            }

            player.Damage(D.damage, transform.position);
        }

        /// <summary>Defeats the enemy. player = who stomped it (they bounce); null for darts and other causes.</summary>
        public void Defeat(DKPlayerController player)
        {
            if (m_Defeated) return;
            m_Defeated = true;
            if (player != null) player.Bounce(D.stompBounceHeight);
            if (D.defeatFeedback != null) D.defeatFeedback.Play(transform.position);
            onDefeated.Run(gameObject);
            StartCoroutine(Squash());
        }

        private System.Collections.IEnumerator Squash()
        {
            Vector3 start = transform.localScale;
            float t = 0f;
            while (t < k_SquashSeconds)
            {
                t += Time.deltaTime;
                float k = t / k_SquashSeconds;
                transform.localScale = Vector3.Scale(start, new Vector3(1f + k * 0.5f, 1f - k * 0.9f, 1f + k * 0.5f));
                yield return null;
            }

            gameObject.SetActive(false);
        }

        public override string Explain()
        {
            string n = data != null ? "'" + data.displayName + "'" : "Enemy (no data)";
            return n + " walks " + Range + " m each way at " + Speed + " m/s. Touch = -" + D.damage +
                   " health." + (D.stompable ? " Jump on its head to defeat it." : " Cannot be stomped.");
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            onDefeated.CollectWrites(writes);
        }

        public override void Validate(List<string> warnings)
        {
            if (data == null)
            {
                warnings.Add("Assign Enemy Data (Create ▸ Design Kit ▸ Data ▸ Enemy Data) so designers tune it without code.");
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 start = Application.isPlaying ? m_Start : transform.position;
            Vector3 axis = transform.TransformDirection(patrolDirection.sqrMagnitude > 0f ? patrolDirection.normalized : Vector3.right);
            axis.y = 0f;
            Gizmos.color = DKPalette.Red;
            Gizmos.DrawLine(start - axis.normalized * Range, start + axis.normalized * Range);
            Gizmos.DrawWireSphere(start - axis.normalized * Range, 0.2f);
            Gizmos.DrawWireSphere(start + axis.normalized * Range, 0.2f);
        }
    }
}
