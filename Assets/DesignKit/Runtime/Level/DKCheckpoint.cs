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
        [Tooltip("Rise: the flag slides up. Pop: the flag starts hidden and pops up (good for one-piece models).")]
        public FlagStyle flagStyle = FlagStyle.Rise;
        [Tooltip("Placement: where the player respawns, relative to this object.")]
        public Vector3 respawnOffset = new Vector3(0f, 0.2f, 0f);

        public enum FlagStyle
        {
            Rise,
            Pop
        }

        private Vector3 m_FlagStart;
        private Vector3 m_FlagScale = Vector3.one;
        private float m_PopTime;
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
                m_FlagScale = flag.localScale;
                if (flagStyle == FlagStyle.Pop) flag.localScale = Vector3.zero;
            }
        }

        private void Update()
        {
            if (flag == null) return;
            if (flagStyle == FlagStyle.Pop)
            {
                if (!m_Active) return;
                // Overshoot a little, then settle (squash & stretch, L2.3).
                m_PopTime += Time.deltaTime;
                float t = Mathf.Clamp01(m_PopTime / 0.45f);
                float k = 1f + Mathf.Sin(t * Mathf.PI) * 0.35f * (1f - t);
                flag.localScale = m_FlagScale * (t < 1f ? Mathf.SmoothStep(0f, 1f, t * 2f) * k : 1f);
                return;
            }

            Vector3 target = m_FlagStart + (m_Active ? Vector3.up * DKGameFeelData.Active.checkpointFlagRise : Vector3.zero);
            flag.localPosition = Vector3.Lerp(flag.localPosition, target, Time.deltaTime * 6f);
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
