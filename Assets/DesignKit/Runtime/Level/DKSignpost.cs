using TMPro;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A floating text panel in the world that always faces the camera.
    /// The learner scenes use these to explain what each part of the level demonstrates.
    /// </summary>
    [DKInfo("Guide", "Floating text in the world that faces the camera. Use it for tutorial hints or to explain a demo.")]
    [AddComponentMenu("Design Kit/Level/Signpost (World Text)")]
    [ExecuteAlways]
    public class DKSignpost : DKBehaviour
    {
        [Tooltip("Small cyan label above the title, like the slide headers (e.g. 'L3.2 · COMPONENTS').")]
        public string header = "DESIGN KIT";
        public string title = "Title";
        [TextArea(2, 8)] public string body = "Explain what the player or designer should notice here.";
        [Tooltip("Only show when the player is this close. 0 = always.")]
        [Min(0f)] public float showDistance;
        public float width = 4f;
        public bool faceCamera = true;
        [Tooltip("Also tilt to face a camera that looks down on the player, so the text stays square on screen.")]
        public bool tiltToCamera = true;

        [SerializeField, HideInInspector] private TextMeshPro m_Text;
        [SerializeField, HideInInspector] private Transform m_Backing;

        private Transform m_Player;

        private void OnEnable()
        {
            Refresh();
        }

        private bool m_Dirty;

        private void OnValidate()
        {
            // Creating objects inside OnValidate is not allowed, so refresh on the next Update.
            m_Dirty = true;
        }

        private void Update()
        {
            if (m_Dirty)
            {
                m_Dirty = false;
                Refresh();
            }
        }

        /// <summary>Builds/updates the text and backing card.</summary>
        public void Refresh()
        {
            if (m_Text == null)
            {
                Transform existing = transform.Find("Text");
                if (existing != null)
                {
                    m_Text = existing.GetComponent<TextMeshPro>();
                }

                if (m_Text == null)
                {
                    GameObject go = new GameObject("Text");
                    go.transform.SetParent(transform, false);
                    m_Text = go.AddComponent<TextMeshPro>();
                }
            }

            m_Text.rectTransform.sizeDelta = new Vector2(width, 3f);
            m_Text.textWrappingMode = TextWrappingModes.Normal;
            m_Text.alignment = TextAlignmentOptions.TopLeft;
            m_Text.fontSize = 2.2f;
            m_Text.color = Color.white;
            m_Text.text =
                "<size=60%><color=" + DKPalette.ToHtml(DKPalette.Cyan) + "><b>" + header.ToUpper() + "</b></color></size>\n" +
                "<b>" + title + "</b>\n" +
                "<size=70%>" + body + "</size>";
            m_Text.ForceMeshUpdate();
            m_Text.rectTransform.sizeDelta = new Vector2(width, Mathf.Max(1f, m_Text.preferredHeight));
            m_Text.transform.localPosition = new Vector3(0f, 0f, -0.02f);

            if (m_Backing == null)
            {
                Transform existing = transform.Find("Card");
                if (existing != null)
                {
                    m_Backing = existing;
                }
            }

            if (m_Backing != null)
            {
                m_Backing.localScale = new Vector3(width + 0.4f, m_Text.rectTransform.sizeDelta.y + 0.4f, 0.02f);
            }
        }

        /// <summary>Optional dark card behind the text (created by the scene builder).</summary>
        public void SetBacking(Transform card)
        {
            m_Backing = card;
            Refresh();
        }

        private void LateUpdate()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            Camera cam = Camera.main;
            if (faceCamera && cam != null)
            {
                Vector3 forward = transform.position - cam.transform.position;
                if (!tiltToCamera) forward.y = 0f;
                if (forward.sqrMagnitude > 0.001f)
                {
                    transform.rotation = Quaternion.LookRotation(forward);
                }
            }

            if (showDistance > 0f)
            {
                if (m_Player == null)
                {
                    DKPlayerController p = FindFirstObjectByType<DKPlayerController>();
                    m_Player = p != null ? p.transform : null;
                }

                bool show = m_Player != null && Vector3.Distance(m_Player.position, transform.position) <= showDistance;
                if (m_Text != null) m_Text.enabled = show;
                if (m_Backing != null)
                {
                    Renderer r = m_Backing.GetComponent<Renderer>();
                    if (r != null) r.enabled = show;
                }
            }
        }

        public override string Explain()
        {
            return showDistance > 0f
                ? "Shows '" + title + "' when the player is within " + showDistance + " m."
                : "Always shows '" + title + "'.";
        }
    }
}
