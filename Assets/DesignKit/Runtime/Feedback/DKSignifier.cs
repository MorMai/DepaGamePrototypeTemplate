using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L2.2 Affordance & Signifier: shows the player "you can use this" with a colour pulse and a bobbing
    /// marker above the object (like yellow paint on climbable ledges). The look is the SAME for every
    /// signifier in the game (Game Feel Data), because consistent signifiers are learned once (L2.2).
    /// </summary>
    [DKInfo("L2.2", "Signifier: pulses a colour and floats a marker so players know they can use it. Look is shared in Game Feel Data.")]
    [AddComponentMenu("Design Kit/Feedback/Signifier (Glow + Marker)")]
    public class DKSignifier : DKBehaviour
    {
        [Tooltip("Parts of this object to pulse. Empty = all renderers in children.")]
        public List<Renderer> renderers = new List<Renderer>();
        public bool showMarker = true;
        [Tooltip("Placement: marker height above this object.")]
        public float markerHeight = 2.2f;
        [Tooltip("Wiring: only show while this is true (e.g. hide after the lever is used).")]
        public DKConditionList showWhen = new DKConditionList();

        private const float k_MarkerBobSpeed = 4f;
        private const float k_MarkerBobHeight = 0.15f;

        private MaterialPropertyBlock m_Block;
        private readonly List<Color> m_BaseColors = new List<Color>();
        private TextMeshPro m_Marker;
        private Transform m_Player;

        private void Awake()
        {
            if (renderers.Count == 0)
            {
                renderers.AddRange(GetComponentsInChildren<Renderer>());
            }

            m_Block = new MaterialPropertyBlock();
            for (int i = 0; i < renderers.Count; i++)
            {
                m_BaseColors.Add(DKUtil.GetBaseColor(renderers[i]));
            }

            if (showMarker)
            {
                DKGameFeelData feel = DKGameFeelData.Active;
                GameObject go = new GameObject("Signifier Marker");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = Vector3.up * markerHeight;
                m_Marker = go.AddComponent<TextMeshPro>();
                m_Marker.text = feel.signifierMarker;
                m_Marker.fontSize = 6f;
                m_Marker.alignment = TextAlignmentOptions.Center;
                m_Marker.color = feel.signifierColor;
                m_Marker.rectTransform.sizeDelta = new Vector2(2f, 2f);
            }
        }

        private void Update()
        {
            DKGameFeelData feel = DKGameFeelData.Active;
            bool show = showWhen.Evaluate();
            if (show && feel.signifierDistance > 0f)
            {
                if (m_Player == null)
                {
                    DKPlayerController p = FindFirstObjectByType<DKPlayerController>();
                    m_Player = p != null ? p.transform : null;
                }

                show = m_Player != null && Vector3.Distance(m_Player.position, transform.position) <= feel.signifierDistance;
            }

            float pulse = show ? (Mathf.Sin(Time.time * feel.signifierPulseSpeed) * 0.5f + 0.5f) * feel.signifierStrength : 0f;
            for (int i = 0; i < renderers.Count; i++)
            {
                Renderer r = renderers[i];
                if (r == null) continue;
                DKUtil.SetTint(r, m_Block, Color.Lerp(m_BaseColors[i], feel.signifierColor, pulse));
            }

            if (m_Marker != null)
            {
                m_Marker.enabled = show;
                m_Marker.transform.localPosition = Vector3.up * (markerHeight + Mathf.Sin(Time.time * k_MarkerBobSpeed) * k_MarkerBobHeight);
                Camera cam = Camera.main;
                if (cam != null) m_Marker.transform.rotation = cam.transform.rotation;
            }
        }

        public override string Explain()
        {
            DKGameFeelData feel = DKGameFeelData.Active;
            string s = "Pulses " + (renderers.Count == 0 ? "all its renderers" : renderers.Count + " renderer(s)") + " towards the signifier colour";
            if (showMarker) s += " and floats '" + feel.signifierMarker + "' above it";
            if (feel.signifierDistance > 0f) s += " when the player is within " + feel.signifierDistance + " m";
            if (!showWhen.IsEmpty) s += ", only while " + showWhen.Describe();
            return s + ". (Look: Game Feel Data.)";
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            showWhen.CollectSources(reads);
        }
    }
}
