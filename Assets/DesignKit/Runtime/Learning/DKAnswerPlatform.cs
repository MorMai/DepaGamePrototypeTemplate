using System.Collections;
using TMPro;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// One answer of a Challenge: a platform with a label/number. The player answers by jumping on it.
    /// The label and value are CONTENT placed in the level; the rules live in the Challenge's Challenge Data.
    /// </summary>
    [DKInfo("L5.3", "An answer you jump on. Holds its label/number; the parent Challenge decides if it is right.")]
    [AddComponentMenu("Design Kit/Learning/Answer Platform")]
    public class DKAnswerPlatform : DKBehaviour, IDKStandable
    {
        [Tooltip("Shown on the platform, e.g. '7', '½', 'Paris'.")]
        public string label = "7";
        [Tooltip("Used by 'add up to the target'.")]
        public float value = 7f;
        [Tooltip("Used by 'pick the correct platform'.")]
        public bool isCorrect;
        [Tooltip("Wiring: the challenge this belongs to. Found in parents if empty.")]
        public DKChallenge challenge;
        [Tooltip("Part of this prefab: the renderer that changes colour.")]
        public Renderer surface;

        public enum Look
        {
            Idle,
            Selected,
            Correct,
            Wrong
        }

        private const float k_LabelHeight = 0.35f;
        private const float k_DropDistance = 12f;
        private const float k_DropSpeed = 14f;

        private TextMeshPro m_Label;
        private MaterialPropertyBlock m_Block;
        private Vector3 m_Start;
        private bool m_Dropped;

        public bool IsDropped
        {
            get { return m_Dropped; }
        }

        private void Awake()
        {
            if (challenge == null) challenge = GetComponentInParent<DKChallenge>();
            if (surface == null) surface = FindSurface();
            m_Block = new MaterialPropertyBlock();
            m_Start = transform.position;
            BuildLabel();
            SetLook(Look.Idle);
        }

        /// <summary>Creates/updates the floating label (the scene builder calls this so it shows in the Scene view).</summary>
        public void BuildLabel()
        {
            Transform existing = transform.Find("Answer Label");
            GameObject go = existing != null ? existing.gameObject : new GameObject("Answer Label");
            go.transform.SetParent(transform, false);
            Renderer r = surface != null ? surface : FindSurface();
            Bounds b = r != null ? r.bounds : new Bounds(transform.position, Vector3.one);
            go.transform.position = new Vector3(b.center.x, b.max.y + k_LabelHeight, b.center.z);
            m_Label = go.GetComponent<TextMeshPro>();
            if (m_Label == null) m_Label = go.AddComponent<TextMeshPro>();
            m_Label.text = "<b>" + label + "</b>";
            m_Label.fontSize = 8f;
            m_Label.alignment = TextAlignmentOptions.Center;
            m_Label.color = Color.white;
            if (Application.isPlaying)
            {
                // Setting the outline clones the font material; only do it at runtime (not in edit mode).
                m_Label.outlineWidth = 0.25f;
                m_Label.outlineColor = new Color32(0, 15, 51, 255);
            }
            m_Label.rectTransform.sizeDelta = new Vector2(3f, 2f);
        }

        private Renderer FindSurface()
        {
            Renderer[] all = GetComponentsInChildren<Renderer>();
            for (int i = 0; i < all.Length; i++)
            {
                if (!(all[i] is MeshRenderer) || all[i].GetComponent<TextMeshPro>() != null) continue;
                return all[i];
            }

            return null;
        }

        private void LateUpdate()
        {
            Camera cam = Camera.main;
            if (m_Label != null && cam != null)
            {
                m_Label.transform.rotation = cam.transform.rotation;
            }
        }

        public void SetLook(Look look)
        {
            if (surface == null) return;
            DKGameFeelData feel = DKGameFeelData.Active;
            Color c = feel.answerIdleColor;
            if (look == Look.Selected) c = feel.answerSelectedColor;
            if (look == Look.Correct) c = feel.answerCorrectColor;
            if (look == Look.Wrong) c = feel.answerWrongColor;
            DKUtil.SetTint(surface, m_Block, c);
        }

        public void OnPlayerLanded(DKPlayerController player)
        {
            if (challenge != null && !m_Dropped)
            {
                challenge.OnAnswerStepped(this);
            }
        }

        public void OnPlayerLeft(DKPlayerController player)
        {
        }

        /// <summary>Wrong answer: drop, then come back after the given seconds.</summary>
        public void DropAndReturn(float returnAfter)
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
            SetLook(Look.Idle);
            m_Dropped = false;
        }

        private void OnValidate()
        {
            if (m_Label != null) m_Label.text = "<b>" + label + "</b>";
        }

        public override string Explain()
        {
            string role = challenge == null ? "(no Challenge parent!)" : "answer for '" + challenge.name + "'";
            return "Shows '" + label + "' (value " + value + (isCorrect ? ", marked correct" : "") + "). " + role + ".";
        }
    }
}
