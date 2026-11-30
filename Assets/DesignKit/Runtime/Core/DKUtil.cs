using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>Small helpers shared by components.</summary>
    public static class DKUtil
    {
        /// <summary>Makes sure the object has a trigger collider (adds a box if it has none).</summary>
        public static Collider EnsureTrigger(GameObject go, Vector3 size, Vector3 center)
        {
            Collider col = go.GetComponent<Collider>();
            if (col == null)
            {
                BoxCollider box = go.AddComponent<BoxCollider>();
                box.size = size;
                box.center = center;
                col = box;
            }

            // A non-convex Mesh Collider cannot be a trigger.
            MeshCollider mesh = col as MeshCollider;
            if (mesh != null)
            {
                mesh.convex = true;
            }

            col.isTrigger = true;
            return col;
        }

        /// <summary>Turns renderers and colliders of a whole hierarchy on or off (keeps scripts running).</summary>
        public static void SetVisibleAndSolid(GameObject root, bool on)
        {
            if (root == null)
            {
                return;
            }

            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = on;
            }

            Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = on;
            }
        }

        // URP Lit uses _BaseColor, Built-in uses _Color, glTFast (Kenney models) uses baseColorFactor.
        private static readonly string[] s_ColorProperties = { "_BaseColor", "_Color", "baseColorFactor" };

        /// <summary>Tints a renderer with a property block (works for URP, Built-in and glTF materials).</summary>
        public static void SetTint(Renderer renderer, MaterialPropertyBlock block, Color color)
        {
            if (renderer == null) return;
            renderer.GetPropertyBlock(block);
            for (int i = 0; i < s_ColorProperties.Length; i++)
            {
                block.SetColor(s_ColorProperties[i], color);
            }

            renderer.SetPropertyBlock(block);
        }

        private static readonly int s_EmissionColor = Shader.PropertyToID("_EmissionColor");

        /// <summary>
        /// Tint + glow for state colours (plate pressed, socket plugged). The glow only shows on materials with emission
        /// turned on (the kit's "State colour" material), so the colour stays clear in shadow.
        /// </summary>
        public static void SetTintGlow(Renderer renderer, MaterialPropertyBlock block, Color color)
        {
            if (renderer == null) return;
            SetTint(renderer, block, color);
            renderer.GetPropertyBlock(block);
            block.SetColor(s_EmissionColor, color * DKGameFeelData.Active.stateGlow);
            renderer.SetPropertyBlock(block);
        }

        /// <summary>The material's own colour (for blending back to it).</summary>
        public static Color GetBaseColor(Renderer renderer)
        {
            Material m = renderer != null ? renderer.sharedMaterial : null;
            if (m == null) return Color.white;
            for (int i = 0; i < s_ColorProperties.Length; i++)
            {
                if (m.HasProperty(s_ColorProperties[i])) return m.GetColor(s_ColorProperties[i]);
            }

            return Color.white;
        }

        public static string Name(Object obj)
        {
            return obj != null ? obj.name : "(none)";
        }

#if UNITY_EDITOR
        /// <summary>Editor-only: draws a text label in the Scene view.</summary>
        public static void Label(Vector3 position, string text, Color color)
        {
            GUIStyle style = new GUIStyle(UnityEditor.EditorStyles.boldLabel);
            style.normal.textColor = color;
            style.alignment = TextAnchor.MiddleCenter;
            UnityEditor.Handles.Label(position, text, style);
        }
#endif
    }
}
