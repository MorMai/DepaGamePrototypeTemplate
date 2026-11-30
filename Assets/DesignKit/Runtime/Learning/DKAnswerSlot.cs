using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A floor slot that reads the Answer on whatever is put on it (a carried or pushed number block)
    /// and sends it to the Challenge. Right answer = the challenge's 'On Correct' runs (bridge, door…).
    /// It is also a sensor: 'Then do…' runs for every block that lands on it.
    /// </summary>
    [DKInfo("L5.3", "Slot on the floor: set a block with an Answer on it to answer the Challenge (push or carry the right number).")]
    [AddComponentMenu("Design Kit/Learning/Answer Slot")]
    public class DKAnswerSlot : DKSensor
    {
        [Tooltip("Wiring: the challenge to answer. Empty = the Challenge in the parents, or the block's own.")]
        public DKChallenge challenge;
        [Tooltip("Part of this prefab: the top that lights up.")]
        public Renderer indicator;

        private readonly HashSet<DKAnswerBase> m_Inside = new HashSet<DKAnswerBase>();
        private readonly HashSet<DKAnswerBase> m_Given = new HashSet<DKAnswerBase>();
        private MaterialPropertyBlock m_Block;

        private void Reset()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(1.6f, 1.2f, 1.6f), new Vector3(0f, 0.6f, 0f));
        }

        private void Awake()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(1.6f, 1.2f, 1.6f), new Vector3(0f, 0.6f, 0f));
            if (challenge == null) challenge = GetComponentInParent<DKChallenge>();
            m_Block = new MaterialPropertyBlock();
            Paint(false);
        }

        private static DKAnswerBase AnswerOf(Collider other)
        {
            if (other == null) return null;
            Rigidbody body = other.attachedRigidbody;
            return body != null ? body.GetComponentInParent<DKAnswerBase>() : other.GetComponentInParent<DKAnswerBase>();
        }

        private void OnTriggerStay(Collider other)
        {
            DKAnswerBase answer = AnswerOf(other);
            if (answer == null) return;
            m_Inside.Add(answer);
            if (m_Given.Contains(answer)) return;

            // Wait until it is put down: carrying a block over the slot is not answering.
            DKCarryable carry = answer.GetComponent<DKCarryable>();
            if (carry != null && carry.IsHeld) return;

            m_Given.Add(answer);
            if (answer.challenge == null) answer.challenge = challenge;
            if (challenge != null && answer.challenge != challenge) answer.challenge = challenge;
            Paint(true);
            TryFire();
            answer.Submit();
        }

        private void OnTriggerExit(Collider other)
        {
            DKAnswerBase answer = AnswerOf(other);
            if (answer == null) return;
            m_Inside.Remove(answer);
            m_Given.Remove(answer);
            if (m_Inside.Count == 0) Paint(false);
        }

        private bool m_Hover;

        /// <summary>While the player carries an answer block over the slot, the slot lights up: "put it down here".</summary>
        private void Update()
        {
            DKCarryable held = DKCarryable.Held;
            bool hover = false;
            if (held != null && held.GetComponent<DKAnswerBase>() != null)
            {
                Vector3 d = held.transform.position - transform.position;
                d.y = 0f;
                hover = d.magnitude < 1.1f;
            }

            if (hover == m_Hover) return;
            m_Hover = hover;
            if (indicator == null) return;
            DKGameFeelData feel = DKGameFeelData.Active;
            if (hover) DKUtil.SetTintGlow(indicator, m_Block, feel.answerSelectedColor);
            else Paint(m_Inside.Count > 0);
        }

        private void Paint(bool on)
        {
            if (indicator == null) return;
            DKGameFeelData feel = DKGameFeelData.Active;
            DKUtil.SetTintGlow(indicator, m_Block, on ? feel.platePressedColor : feel.plateIdleColor);
        }

        public override string Explain()
        {
            return "When a block with an Answer is set down here, it answers " + (challenge != null ? "'" + challenge.name + "'" : "its Challenge") +
                   (onActivate.IsEmpty ? "." : ", then: " + onActivate.Describe() + ".");
        }

        public override void Validate(List<string> warnings)
        {
            if (challenge == null && GetComponentInParent<DKChallenge>() == null)
                warnings.Add("No Challenge: make the slot a child of a Challenge or drag one in.");
        }
    }
}
