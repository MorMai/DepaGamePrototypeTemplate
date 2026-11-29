using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L1.3 / L2.2 Forgiveness: touching it saves the respawn point. Falls and deaths come back here.
    /// Optional flag object rises when activated (visual feedback), plus a feedback (rising chime).
    /// </summary>
    [DKInfo("L3.3", "Saves the respawn point when touched (forgiveness). The flag rises to show it worked.")]
    [AddComponentMenu("Design Kit/Level/Checkpoint")]
    public class DKCheckpoint : DKSensor
    {
        [Header("Checkpoint")]
        [Tooltip("Part of this prefab that rises when activated (e.g. a flag). Rise height is in Game Feel Data.")]
        public Transform flag;
        [Tooltip("Placement: where the player respawns, relative to this object.")]
        public Vector3 respawnOffset = new Vector3(0f, 0.2f, 0f);

        private Vector3 m_FlagStart;
        private bool m_Active;

        private void Reset()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(2f, 3f, 2f), new Vector3(0f, 1.5f, 0f));
        }

        private void Awake()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(2f, 3f, 2f), new Vector3(0f, 1.5f, 0f));
            if (flag != null)
            {
                m_FlagStart = flag.localPosition;
            }
        }

        private void Update()
        {
            if (flag != null)
            {
                Vector3 target = m_FlagStart + (m_Active ? Vector3.up * DKGameFeelData.Active.checkpointFlagRise : Vector3.zero);
                flag.localPosition = Vector3.Lerp(flag.localPosition, target, Time.deltaTime * 6f);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (m_Active || !IsPlayer(other))
            {
                return;
            }

            TryFire();
        }

        protected override void OnFired()
        {
            m_Active = true;
            DKGame.Instance.SetCheckpoint(this, transform.TransformPoint(respawnOffset),
                Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
            string message = DKGameFeelData.Active.checkpointToast;
            if (!string.IsNullOrEmpty(message))
            {
                DKScreens.Toast(message, DKPalette.Green);
            }
        }

        public override string Explain()
        {
            return "When the player touches it: save this spot as the respawn point" + RequiresText() +
                   (onActivate.IsEmpty ? "." : ", then " + onActivate.Describe() + ".");
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            if (feedback == null && flag == null)
            {
                warnings.Add("Add a Feedback or a Flag so the player knows the checkpoint worked (L1.3: every event needs a sound).");
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = DKPalette.Green;
            Gizmos.DrawWireSphere(transform.TransformPoint(respawnOffset), 0.3f);
#if UNITY_EDITOR
            DKUtil.Label(transform.position + Vector3.up * 3.2f, "CHECKPOINT", DKPalette.Green);
#endif
        }
    }
}
