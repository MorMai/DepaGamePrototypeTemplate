using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Spikes that pop up on a rhythm (safe → warning → danger). Only hurts while the spikes are up.
    /// The rhythm lives in Trap Timing Data; damage and feedback in Hazard Data (it is a Hazard).
    /// Use 'Start Delay' to make a row of traps ripple one after another.
    /// </summary>
    [DKInfo("L1.3", "Hazard on a timer: spikes go up and down. Rhythm from Trap Timing Data, damage from Hazard Data.")]
    [AddComponentMenu("Design Kit/Level/Timed Spike Trap")]
    public class DKTimedTrap : DKHazard
    {
        [Header("Timed Trap")]
        [Tooltip("Safe / warning / danger seconds and raise height (Create ▸ Design Kit ▸ Data ▸ Trap Timing Data).")]
        public DKTrapTimingData timing;
        [Tooltip("Placement: seconds to wait before the first cycle. Give neighbours different delays for a wave.")]
        [Min(0f)] public float startDelay;
        [Tooltip("Part of this prefab: the spikes that move up and down.")]
        public Transform spikes;

        private const float k_WarnPeek = 0.25f;
        private const float k_MoveSpeed = 22f;

        private enum Phase { Safe, Warn, Danger }

        private Vector3 m_Down;
        private float m_Time;
        private Phase m_Phase = Phase.Safe;

        private DKTrapTimingData T
        {
            get { return timing != null ? timing : DKTrapTimingData.Default; }
        }

        protected override void Awake()
        {
            base.Awake();
            if (spikes != null) m_Down = spikes.localPosition;
            m_Time = -startDelay;
        }

        public override bool IsDangerousNow()
        {
            return m_Phase == Phase.Danger && base.IsDangerousNow();
        }

        private void Update()
        {
            DKTrapTimingData t = T;
            m_Time += Time.deltaTime;
            Phase phase = Phase.Safe;
            if (m_Time >= 0f)
            {
                float c = Mathf.Repeat(m_Time, t.Cycle);
                if (c >= t.safeSeconds + t.warnSeconds) phase = Phase.Danger;
                else if (c >= t.safeSeconds) phase = Phase.Warn;
            }

            if (phase != m_Phase)
            {
                m_Phase = phase;
                if (phase == Phase.Warn && t.warnFeedback != null) t.warnFeedback.Play(transform.position);
                if (phase == Phase.Danger && t.upFeedback != null) t.upFeedback.Play(transform.position);
            }

            if (spikes == null) return;
            float lift = phase == Phase.Danger ? t.raiseHeight : phase == Phase.Warn ? t.raiseHeight * k_WarnPeek : 0f;
            // Raise Height is in metres; the spikes may sit inside a scaled model.
            float parentScale = spikes.parent != null ? Mathf.Max(0.01f, spikes.parent.lossyScale.y) : 1f;
            Vector3 target = m_Down + Vector3.up * (lift / parentScale);
            if (phase == Phase.Warn) target += Random.insideUnitSphere * (0.02f / parentScale);
            spikes.localPosition = Vector3.Lerp(spikes.localPosition, target, Time.deltaTime * k_MoveSpeed);
        }

        public override string Explain()
        {
            return T.Explain() + " Only hurts while up." + (startDelay > 0f ? " Starts after " + startDelay + " s." : "") + " " + base.Explain();
        }
    }
}
