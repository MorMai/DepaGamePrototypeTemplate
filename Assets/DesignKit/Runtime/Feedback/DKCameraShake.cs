using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Adds screen shake on top of whatever moves the camera. Put it on the Main Camera
    /// (added automatically the first time something shakes).
    /// </summary>
    [DKInfo("L2.3", "Screen shake for juicy feedback. Added to the Main Camera automatically when needed.")]
    [AddComponentMenu("Design Kit/Feedback/Camera Shake")]
    [DefaultExecutionOrder(10000)]
    public class DKCameraShake : DKBehaviour
    {

        private float m_Trauma;
        private Vector3 m_AppliedOffset;
        private Quaternion m_AppliedTilt = Quaternion.identity;
        private Vector3 m_LastPosition;
        private Quaternion m_LastRotation;

        public static void Shake(float strength)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            DKCameraShake shake = cam.GetComponent<DKCameraShake>();
            if (shake == null)
            {
                shake = cam.gameObject.AddComponent<DKCameraShake>();
            }

            shake.m_Trauma = Mathf.Clamp01(shake.m_Trauma + strength);
        }

        private void LateUpdate()
        {
            // Undo last frame's shake only if nothing else moved the camera since (a follow camera
            // usually sets the position fresh every frame, so there is nothing to undo).
            if (transform.localPosition == m_LastPosition && transform.localRotation == m_LastRotation)
            {
                transform.localPosition -= m_AppliedOffset;
                transform.localRotation = transform.localRotation * Quaternion.Inverse(m_AppliedTilt);
            }

            m_AppliedOffset = Vector3.zero;
            m_AppliedTilt = Quaternion.identity;

            if (m_Trauma <= 0f)
            {
                m_LastPosition = transform.localPosition;
                m_LastRotation = transform.localRotation;
                return;
            }

            DKGameFeelData feel = DKGameFeelData.Active;
            float amount = m_Trauma * m_Trauma;
            float t = Time.unscaledTime * 25f;
            m_AppliedOffset = transform.localRotation * new Vector3(
                (Mathf.PerlinNoise(t, 0f) - 0.5f) * 2f,
                (Mathf.PerlinNoise(0f, t) - 0.5f) * 2f,
                0f) * (feel.shakeMaxOffset * amount);
            m_AppliedTilt = Quaternion.Euler(0f, 0f, (Mathf.PerlinNoise(t, t) - 0.5f) * 2f * feel.shakeMaxTilt * amount);

            transform.localPosition += m_AppliedOffset;
            transform.localRotation = transform.localRotation * m_AppliedTilt;
            m_LastPosition = transform.localPosition;
            m_LastRotation = transform.localRotation;
            m_Trauma = Mathf.Max(0f, m_Trauma - feel.shakeRecovery * Time.unscaledDeltaTime);
        }

        public override string Explain()
        {
            DKGameFeelData feel = DKGameFeelData.Active;
            return "Shakes this camera when feedback asks for it. Strength 1 = " + feel.shakeMaxOffset + " m / " + feel.shakeMaxTilt +
                   "° (tune in Game Feel Data).";
        }
    }
}
