using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>L1.3 "Start": a safe area where the player appears. The blue arrow shows which way they face.</summary>
    [DKInfo("L1.3", "Where the player appears when the level starts. Put it in a safe place that teaches the controls.")]
    [AddComponentMenu("Design Kit/Level/Start Point")]
    public class DKStartPoint : DKBehaviour
    {
        public override string Explain()
        {
            return "The player starts here, facing the blue arrow.";
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = DKPalette.Cyan;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.5f, 0.5f);
            Gizmos.DrawLine(transform.position + Vector3.up * 0.5f, transform.position + Vector3.up * 0.5f + transform.forward * 1.5f);
#if UNITY_EDITOR
            DKUtil.Label(transform.position + Vector3.up * 1.6f, "START", DKPalette.Cyan);
#endif
        }
    }
}
