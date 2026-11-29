using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>L1.2 "One mechanic, different rules": a pad that throws the player up. Height comes from Bounce Pad Data.</summary>
    [DKInfo("L1.2", "Throws the player up when they land on it. Height and feedback come from Bounce Pad Data.")]
    [AddComponentMenu("Design Kit/Level/Bounce Pad")]
    public class DKBouncePad : DKBehaviour, IDKStandable
    {
        public DKBouncePadData data;
        [Tooltip("Optional wiring: only bounces while this is true.")]
        public DKConditionList activeWhen = new DKConditionList();
        [Tooltip("The visual part that squashes (part of this prefab).")]
        public Transform visual;

        private const float k_ScaleRecovery = 10f;
        private Vector3 m_VisualScale = Vector3.one;

        private DKBouncePadData D
        {
            get { return data != null ? data : DKBouncePadData.Default; }
        }

        private void Awake()
        {
            if (visual != null)
            {
                m_VisualScale = visual.localScale;
            }
        }

        private void Update()
        {
            if (visual != null)
            {
                visual.localScale = Vector3.Lerp(visual.localScale, m_VisualScale, Time.deltaTime * k_ScaleRecovery);
            }
        }

        public void OnPlayerLanded(DKPlayerController player)
        {
            if (!activeWhen.Evaluate())
            {
                return;
            }

            DKBouncePadData d = D;
            player.Bounce(d.bounceHeight);
            if (visual != null)
            {
                visual.localScale = Vector3.Scale(m_VisualScale, new Vector3(1f + d.squash * 0.6f, 1f - d.squash, 1f + d.squash * 0.6f));
            }

            if (d.feedback != null)
            {
                d.feedback.Play(transform.position);
            }
        }

        public void OnPlayerLeft(DKPlayerController player)
        {
        }

        public override string Explain()
        {
            return "Landing on it throws the player " + D.bounceHeight + " m up" +
                   (activeWhen.IsEmpty ? "." : " (only while " + activeWhen.Describe() + ").");
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            activeWhen.CollectSources(reads);
        }

        public override void Validate(List<string> warnings)
        {
            if (data == null) warnings.Add("Assign Bounce Pad Data (L3.4).");
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = DKPalette.Magenta;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * D.bounceHeight);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * D.bounceHeight, 0.3f);
        }
    }
}
