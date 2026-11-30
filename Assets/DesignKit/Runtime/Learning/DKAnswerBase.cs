using TMPro;
using UnityEngine;

namespace DepaGame.DesignKit
{
    public enum DKAnswerLook
    {
        Idle,
        Selected,
        Correct,
        Wrong
    }

    /// <summary>
    /// Shared part of every answer a Challenge can receive: its label, its number and whether it is the right one.
    /// Answer Platform (jump on it) and Answer (any sensor: lever, number block, rope socket) build on this.
    /// </summary>
    public abstract class DKAnswerBase : DKBehaviour
    {
        [Tooltip("Shown above the answer, e.g. '7', '½', 'Paris'.")]
        public string label = "7";
        [Tooltip("Used by 'add up to the target'.")]
        public float value = 7f;
        [Tooltip("Used by 'pick the correct one'.")]
        public bool isCorrect;
        [Tooltip("Wiring: the challenge this belongs to. Found in parents if empty.")]
        public DKChallenge challenge;
        [Tooltip("Part of this prefab: the renderer that changes colour (idle, selected, right, wrong).")]
        public Renderer surface;

        private const float k_LabelHeight = 0.35f;

        protected TextMeshPro m_Label;
        protected MaterialPropertyBlock m_Block;

        public virtual bool IsDropped
        {
            get { return false; }
        }

        protected virtual void Awake()
        {
            if (challenge == null) challenge = GetComponentInParent<DKChallenge>();
            if (surface == null) surface = FindSurface();
            m_Block = new MaterialPropertyBlock();
            BuildLabel();
            SetLook(DKAnswerLook.Idle);
        }

        /// <summary>Sends this answer to its challenge (the challenge decides if it is right).</summary>
        public void Submit()
        {
            if (challenge != null && !IsDropped) challenge.OnAnswerStepped(this);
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

        protected Renderer FindSurface()
        {
            Renderer[] all = GetComponentsInChildren<Renderer>();
            for (int i = 0; i < all.Length; i++)
            {
                if (!(all[i] is MeshRenderer) || all[i].GetComponent<TextMeshPro>() != null) continue;
                return all[i];
            }

            return null;
        }

        protected virtual void LateUpdate()
        {
            Camera cam = Camera.main;
            if (m_Label != null && cam != null)
            {
                m_Label.transform.rotation = cam.transform.rotation;
            }
        }

        public virtual void SetLook(DKAnswerLook look)
        {
            if (surface == null) return;
            if (m_Block == null) m_Block = new MaterialPropertyBlock();
            DKGameFeelData feel = DKGameFeelData.Active;
            Color c = feel.answerIdleColor;
            if (look == DKAnswerLook.Selected) c = feel.answerSelectedColor;
            if (look == DKAnswerLook.Correct) c = feel.answerCorrectColor;
            if (look == DKAnswerLook.Wrong) c = feel.answerWrongColor;
            DKUtil.SetTint(surface, m_Block, c);
        }

        /// <summary>Wrong answer: platforms drop and come back. Other answers ignore this.</summary>
        public virtual void DropAndReturn(float returnAfter)
        {
        }

        /// <summary>Called after a wrong answer settles, e.g. a lever flips back.</summary>
        public virtual void ResetAfterWrong()
        {
        }

        protected virtual void OnValidate()
        {
            if (m_Label != null) m_Label.text = "<b>" + label + "</b>";
        }
    }
}
