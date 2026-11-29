using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>A platform that shakes, falls after the player stands on it, then comes back. Timing comes from Falling Platform Data.</summary>
    [DKInfo("L1.3", "Shakes, then falls after the player lands on it; comes back later (forgiving). Timing comes from Falling Platform Data.")]
    [AddComponentMenu("Design Kit/Level/Falling Platform")]
    public class DKFallingPlatform : DKBehaviour, IDKStandable
    {
        public DKFallingPlatformData data;

        private const float k_RegrowSpeed = 4f;

        private Vector3 m_Start;
        private Quaternion m_StartRotation;
        private Vector3 m_StartScale = Vector3.one;
        private bool m_Triggered;

        private DKFallingPlatformData D
        {
            get { return data != null ? data : DKFallingPlatformData.Default; }
        }

        private void Awake()
        {
            m_Start = transform.position;
            m_StartRotation = transform.rotation;
            m_StartScale = transform.localScale;
        }

        public void OnPlayerLanded(DKPlayerController player)
        {
            Drop();
        }

        public void OnPlayerLeft(DKPlayerController player)
        {
        }

        public void Drop()
        {
            if (!m_Triggered && isActiveAndEnabled)
            {
                StartCoroutine(FallRoutine());
            }
        }

        private IEnumerator FallRoutine()
        {
            DKFallingPlatformData d = D;
            m_Triggered = true;
            if (d.feedback != null)
            {
                d.feedback.Play(transform.position);
            }

            float t = 0f;
            while (t < d.delay)
            {
                t += Time.deltaTime;
                transform.position = m_Start + Random.insideUnitSphere * d.shakeAmount;
                yield return null;
            }

            DKRuntime.PlaySound(d.fallSound);
            float velocity = 0f;
            while (transform.position.y > m_Start.y - d.fallDistance)
            {
                velocity += d.fallAcceleration * Time.deltaTime;
                transform.position += Vector3.down * (velocity * Time.deltaTime);
                yield return null;
            }

            if (d.respawnAfter <= 0f)
            {
                gameObject.SetActive(false);
                yield break;
            }

            DKUtil.SetVisibleAndSolid(gameObject, false);
            yield return new WaitForSeconds(d.respawnAfter);
            transform.SetPositionAndRotation(m_Start, m_StartRotation);
            transform.localScale = Vector3.zero;
            DKUtil.SetVisibleAndSolid(gameObject, true);
            float grow = 0f;
            while (grow < 1f)
            {
                grow += Time.deltaTime * k_RegrowSpeed;
                transform.localScale = m_StartScale * Mathf.SmoothStep(0f, 1f, grow);
                yield return null;
            }

            transform.localScale = m_StartScale;
            m_Triggered = false;
        }

        public override string Explain()
        {
            DKFallingPlatformData d = D;
            return "After the player lands, shakes for " + d.delay + " s then falls" +
                   (d.respawnAfter > 0f ? ", and returns after " + d.respawnAfter + " s." : " for good.");
        }

        public override void Validate(List<string> warnings)
        {
            if (data == null) warnings.Add("Assign Falling Platform Data (L3.4).");
        }
    }
}
