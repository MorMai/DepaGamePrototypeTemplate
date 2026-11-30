using System.Collections;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// One answer of a Challenge: a platform with a label/number. The player answers by jumping on it.
    /// The label and value are CONTENT placed in the level; the rules live in the Challenge's Challenge Data.
    /// </summary>
    [DKInfo("L5.3", "An answer you jump on. Holds its label/number; the parent Challenge decides if it is right.")]
    [AddComponentMenu("Design Kit/Learning/Answer Platform")]
    public class DKAnswerPlatform : DKAnswerBase, IDKStandable
    {
        private const float k_DropDistance = 12f;
        private const float k_DropSpeed = 14f;

        private Vector3 m_Start;
        private bool m_Dropped;

        public override bool IsDropped
        {
            get { return m_Dropped; }
        }

        protected override void Awake()
        {
            m_Start = transform.position;
            base.Awake();
        }

        public void OnPlayerLanded(DKPlayerController player)
        {
            if (!m_Dropped) Submit();
        }

        public void OnPlayerLeft(DKPlayerController player)
        {
        }

        /// <summary>Wrong answer: drop, then come back after the given seconds.</summary>
        public override void DropAndReturn(float returnAfter)
        {
            if (!m_Dropped && isActiveAndEnabled)
            {
                StartCoroutine(DropRoutine(returnAfter));
            }
        }

        private IEnumerator DropRoutine(float returnAfter)
        {
            m_Dropped = true;
            float v = 0f;
            while (transform.position.y > m_Start.y - k_DropDistance)
            {
                v += k_DropSpeed * Time.deltaTime;
                transform.position += Vector3.down * (v * Time.deltaTime);
                yield return null;
            }

            DKUtil.SetVisibleAndSolid(gameObject, false);
            yield return new WaitForSeconds(returnAfter);
            transform.position = m_Start;
            DKUtil.SetVisibleAndSolid(gameObject, true);
            SetLook(DKAnswerLook.Idle);
            m_Dropped = false;
        }

        public override string Explain()
        {
            string role = challenge == null ? "(no Challenge parent!)" : "answer for '" + challenge.name + "'";
            return "Jump on it to answer. Shows '" + label + "' (value " + value + (isCorrect ? ", marked correct" : "") + "). " + role + ".";
        }
    }
}
