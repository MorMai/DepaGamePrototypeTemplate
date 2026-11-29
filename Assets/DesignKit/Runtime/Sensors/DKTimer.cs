using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// RPG Maker's "Autorun / Parallel" trigger: fires after a delay, and can repeat.
    /// Delay 0 = runs its actions as soon as the level starts.
    /// </summary>
    [DKInfo("L3.3", "Runs its actions after a delay (0 = at level start). Can repeat every few seconds.")]
    [AddComponentMenu("Design Kit/Sensors/Timer")]
    public class DKTimer : DKSensor
    {
        [Header("Timer")]
        [Min(0f)] public float delay = 1f;
        public bool repeat;
        [Min(0.05f)] public float interval = 2f;

        private float m_Next;
        private bool m_Done;

        private void OnEnable()
        {
            m_Next = Time.time + delay;
            m_Done = false;
        }

        private void Update()
        {
            if (m_Done || Time.time < m_Next)
            {
                return;
            }

            TryFire();
            if (repeat)
            {
                m_Next = Time.time + interval;
            }
            else
            {
                m_Done = true;
            }
        }

        public override string Explain()
        {
            string s = delay <= 0f ? "As soon as the level starts" : "After " + delay + " s";
            if (repeat) s += ", then every " + interval + " s";
            return s + RequiresText() + ": " + onActivate.Describe() + ".";
        }
    }
}
