using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A crate (or vase, wall…) that breaks when the player jumps onto it or a blaster dart hits it.
    /// Breaking counts as this sensor firing: run actions and drop a reward (e.g. coins).
    /// </summary>
    [DKInfo("L1.1", "Breaks when jumped on or shot. Plays its feedback, runs 'Then do…' and drops a reward (coins).")]
    [AddComponentMenu("Design Kit/Sensors/Breakable (Crate)")]
    public class DKBreakable : DKSensor, IDKStandable
    {
        [Header("Breakable")]
        [Tooltip("Break when the player lands on top of it.")]
        public bool breakWhenJumpedOn = true;
        [Tooltip("Break when a blaster dart hits it.")]
        public bool breakWhenShot = true;
        [Tooltip("Hits needed (jumps or darts).")]
        [Min(1)] public int hitsToBreak = 1;
        [Tooltip("Prefab dropped when it breaks (e.g. DK Coin). Empty = nothing.")]
        public GameObject reward;
        [Tooltip("How many rewards drop.")]
        [Min(0)] public int rewardCount = 3;
        [Tooltip("Player bounces this high (metres) after breaking it by jumping. 0 = no bounce.")]
        [Min(0f)] public float bounceHeight = 1.2f;

        private int m_Hits;
        private bool m_Broken;

        private void Reset()
        {
            onlyOnce = true;
        }

        public void OnPlayerLanded(DKPlayerController player)
        {
            if (!breakWhenJumpedOn || m_Broken) return;
            if (player.transform.position.y < transform.position.y + 0.2f) return;
            if (Hit() && bounceHeight > 0f) player.Bounce(bounceHeight);
        }

        public void OnPlayerLeft(DKPlayerController player)
        {
        }

        /// <summary>Called by darts. Returns true if this hit broke it.</summary>
        public bool Shot()
        {
            return breakWhenShot && Hit();
        }

        private bool Hit()
        {
            if (m_Broken) return false;
            m_Hits++;
            if (m_Hits < hitsToBreak)
            {
                DKRuntime.Run(Wobble());
                return false;
            }

            if (!TryFire())
            {
                m_Hits--;
                return false;
            }

            return true;
        }

        protected override void OnFired()
        {
            m_Broken = true;
            for (int i = 0; reward != null && i < rewardCount; i++)
            {
                float angle = i * Mathf.PI * 2f / Mathf.Max(1, rewardCount);
                Vector3 pos = transform.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 0.9f;
                GameObject r = Instantiate(reward, pos, Quaternion.identity);
                r.name = reward.name;
            }

            DKUtil.SetVisibleAndSolid(gameObject, false);
        }

        private System.Collections.IEnumerator Wobble()
        {
            Vector3 s = transform.localScale;
            for (float t = 0f; t < 0.2f && this != null; t += Time.deltaTime)
            {
                float k = Mathf.Sin(t / 0.2f * Mathf.PI) * 0.15f;
                transform.localScale = Vector3.Scale(s, new Vector3(1f + k, 1f - k, 1f + k));
                yield return null;
            }

            if (this != null) transform.localScale = s;
        }

        public override string Explain()
        {
            string how = breakWhenJumpedOn && breakWhenShot ? "jumped on or shot" : breakWhenJumpedOn ? "jumped on" : breakWhenShot ? "shot" : "(nothing: turn on a way to break it)";
            return "Breaks when " + how + (hitsToBreak > 1 ? " " + hitsToBreak + " times" : "") + RequiresText() +
                   (reward != null ? ", drops " + rewardCount + " × " + reward.name : "") + (onActivate.IsEmpty ? "." : ", then " + onActivate.Describe() + ".");
        }

        public override void Validate(List<string> warnings)
        {
            if (feedback == null) warnings.Add("No feedback: breaking needs a crunch and particles (L2.3).");
        }
    }
}
