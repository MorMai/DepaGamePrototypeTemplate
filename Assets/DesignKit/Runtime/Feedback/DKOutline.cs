using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L2.2 Signifier: draws a coloured outline around this object (Linework Lite "Free Outline").
    /// Every Interactable already outlines itself when it is the one E will use (Game Feel Data → Outline Focused).
    /// Add this component to outline something else: a key item, the goal, a hint.
    /// The outline colour and width live in Assets/DesignKit/Rendering/DK_OutlineSettings (one look for the whole game).
    /// </summary>
    [DKInfo("L2.2", "Outlines this object. Interactables outline themselves when in range; use this for anything else you want to point out.")]
    [AddComponentMenu("Design Kit/Feedback/Outline")]
    [DisallowMultipleComponent]
    public class DKOutline : DKBehaviour
    {
        public enum When
        {
            Always,
            [InspectorName("Player is near")] PlayerIsNear,
        }

        /// <summary>Rendering layer the outline renderer feature draws (layer 1, named "DK Outline" in Tags & Layers).</summary>
        public const int RenderingLayer = 1;
        public const uint Bit = 1u << RenderingLayer;

        [Tooltip("Always, or only while the player is within Distance.")]
        public When show = When.Always;
        [Tooltip("Placement: used with 'Player is near'.")]
        [Min(0.5f)] public float distance = 5f;
        [Tooltip("Wiring: only outline while this is true (e.g. stop after the item is used).")]
        public DKConditionList showWhen = new DKConditionList();

        private Transform m_Player;
        private bool m_On;

        private void OnEnable()
        {
            m_On = false;
        }

        private void OnDisable()
        {
            Set(gameObject, false);
            m_On = false;
        }

        private void Update()
        {
            bool on = showWhen.Evaluate();
            if (on && show == When.PlayerIsNear)
            {
                if (m_Player == null)
                {
                    DKPlayerController p = FindFirstObjectByType<DKPlayerController>();
                    m_Player = p != null ? p.transform : null;
                }

                on = m_Player != null && Vector3.Distance(m_Player.position, transform.position) <= distance;
            }

            if (on != m_On)
            {
                m_On = on;
                Set(gameObject, on);
            }
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            showWhen.CollectSources(reads);
        }

        private static readonly List<Renderer> s_Renderers = new List<Renderer>();

        /// <summary>Turns the outline on or off for every mesh under <paramref name="root"/>. Text, lines and particles are skipped.</summary>
        public static void Set(GameObject root, bool on)
        {
            if (root == null) return;
            s_Renderers.Clear();
            root.GetComponentsInChildren(true, s_Renderers);
            for (int i = 0; i < s_Renderers.Count; i++)
            {
                Renderer r = s_Renderers[i];
                if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;
                if (r.GetComponent<TMP_Text>() != null) continue;
                if (on) r.renderingLayerMask |= Bit;
                else r.renderingLayerMask &= ~Bit;
            }

            s_Renderers.Clear();
        }

        public override string Explain()
        {
            string when = show == When.Always ? "Always outlined" : "Outlined while the player is within " + distance + " m";
            return when + (showWhen.IsEmpty ? "" : ", only while " + showWhen.Describe()) + ". Colour and width: DK_OutlineSettings.";
        }
    }
}
