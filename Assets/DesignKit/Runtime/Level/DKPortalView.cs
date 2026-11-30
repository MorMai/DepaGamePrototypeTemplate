using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A doorway you can see through: the start room's doors show a look-only copy of the room they lead to.
    /// How it works (stencil buffer): the invisible Mask quad in the doorway writes a number (Stencil Ref) on the screen
    /// and pushes the depth back; the copy behind the door uses a shader that only draws where that number is.
    /// So the copy is visible through the doorway and nowhere else. The Ripple quad adds rings that run inward from the frame.
    /// In Edit mode the copy is hidden (it would float behind the door); press Play to see it.
    /// </summary>
    [DKInfo("L2.2", "See-through doorway (stencil). Shows the look-only copy behind the door only inside the doorway, with a ripple on the frame.")]
    [AddComponentMenu("Design Kit/Level/Portal View (stencil doorway)")]
    [ExecuteAlways]
    public class DKPortalView : DKBehaviour
    {
        [Tooltip("One number per doorway (1–255). Doors that can be seen at the same time need different numbers.")]
        [Range(1, 255)] public int stencilRef = 1;
        [Tooltip("Part of this prefab: the invisible quad in the doorway.")]
        public Renderer mask;
        [Tooltip("Wiring: the look-only copy of the room (only drawn through the doorway).")]
        public Transform interior;
        [Tooltip("Shader of the mask ('Design Kit/Portal Mask').")]
        public Shader maskShader;
        [Tooltip("Shader for the copy ('Design Kit/Portal Interior').")]
        public Shader interiorShader;
        [Tooltip("Show the copy in the Scene view too (it floats behind the door).")]
        public bool previewInEditor;

        private static readonly Dictionary<long, Material> s_Cache = new Dictionary<long, Material>();
        private static readonly string[] s_TextureNames = { "_BaseMap", "baseColorTexture", "_MainTex" };
        private static readonly string[] s_ColorNames = { "_BaseColor", "baseColorFactor", "_Color" };

        private readonly List<Renderer> m_Renderers = new List<Renderer>();
        private readonly List<Material[]> m_Original = new List<Material[]>();
        private Material m_MaskMaterial;
        private Material m_MaskOriginal;

        private void OnEnable()
        {
            m_Renderers.Clear();
            if (interior != null) interior.GetComponentsInChildren(true, m_Renderers);
            if (!Application.isPlaying)
            {
                for (int i = 0; i < m_Renderers.Count; i++) m_Renderers[i].forceRenderingOff = !previewInEditor;
                return;
            }

            Apply();
        }

        /// <summary>Re-reads the copy's renderers (call after changing Interior in the editor).</summary>
        public void Refresh()
        {
            if (Application.isPlaying) return;
            OnEnable();
        }

        private void OnDisable()
        {
            if (!Application.isPlaying) return;
            for (int i = 0; i < m_Renderers.Count && i < m_Original.Count; i++)
            {
                if (m_Renderers[i] != null) m_Renderers[i].sharedMaterials = m_Original[i];
            }

            if (mask != null && m_MaskOriginal != null) mask.sharedMaterial = m_MaskOriginal;
            m_Original.Clear();
        }

        private void Apply()
        {
            if (maskShader == null) maskShader = Shader.Find("Design Kit/Portal Mask");
            if (interiorShader == null) interiorShader = Shader.Find("Design Kit/Portal Interior");
            if (maskShader == null || interiorShader == null) return;

            if (mask != null)
            {
                m_MaskOriginal = mask.sharedMaterial;
                if (m_MaskMaterial == null)
                {
                    m_MaskMaterial = new Material(maskShader);
                    m_MaskMaterial.name = "Portal Mask " + stencilRef;
                    m_MaskMaterial.hideFlags = HideFlags.DontSave;
                    m_MaskMaterial.SetFloat("_StencilRef", stencilRef);
                }

                mask.sharedMaterial = m_MaskMaterial;
                mask.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            m_Original.Clear();
            for (int i = 0; i < m_Renderers.Count; i++)
            {
                Renderer r = m_Renderers[i];
                m_Original.Add(r.sharedMaterials);
                Material[] src = r.sharedMaterials;
                Material[] dst = new Material[src.Length];
                for (int m = 0; m < src.Length; m++) dst[m] = InteriorMaterial(src[m]);
                r.sharedMaterials = dst;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.forceRenderingOff = false;
            }
        }

        /// <summary>One shared copy-material per (original material, stencil number).</summary>
        private Material InteriorMaterial(Material source)
        {
            long key = ((long)(source != null ? source.GetInstanceID() : 0) << 8) ^ stencilRef;
            Material m;
            if (s_Cache.TryGetValue(key, out m) && m != null) return m;
            m = new Material(interiorShader);
            m.hideFlags = HideFlags.DontSave;
            m.name = "Portal " + stencilRef + " · " + (source != null ? source.name : "none");
            m.SetFloat("_StencilRef", stencilRef);
            if (source != null)
            {
                for (int i = 0; i < s_TextureNames.Length; i++)
                {
                    if (!source.HasProperty(s_TextureNames[i])) continue;
                    Texture t = source.GetTexture(s_TextureNames[i]);
                    if (t == null) continue;
                    m.SetTexture("_BaseMap", t);
                    break;
                }

                for (int i = 0; i < s_ColorNames.Length; i++)
                {
                    if (!source.HasProperty(s_ColorNames[i])) continue;
                    m.SetColor("_BaseColor", source.GetColor(s_ColorNames[i]));
                    break;
                }
            }

            s_Cache[key] = m;
            return m;
        }

        public override string Explain()
        {
            return "Doorway " + stencilRef + ": shows '" + (interior != null ? interior.name : "(no copy)") + "' only through the doorway (stencil). " +
                   "Visible in Play" + (previewInEditor ? " and in the Scene view." : "; tick Preview In Editor to see it in the Scene view.");
        }

        public override void Validate(List<string> warnings)
        {
            if (mask == null) warnings.Add("No Mask: add a quad in the doorway and drag it here.");
            if (interior == null) warnings.Add("No Interior: nothing to show through the doorway.");
        }
    }
}
