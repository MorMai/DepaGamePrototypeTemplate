using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// See-through doors for the start room (stencil portals).
    /// For each door: open the room's scene, copy its "--- LEVEL ---" objects near the start, strip everything
    /// but the meshes (no scripts, colliders, sounds or particles: a look-only copy), and place the copy behind the door.
    /// A Portal View on the door swaps the copy to the 'Portal Interior' shader in Play, so it only draws inside the doorway.
    /// </summary>
    public static partial class DKSceneBuilder
    {
        // How much of each room is copied, measured from the room's start point (metres).
        private const float k_CopyBehind = 4f;
        private const float k_CopyAhead = 42f;
        private const float k_CopySide = 16f;
        // The copy's start point sits this far behind the doorway.
        private const float k_CopyDepth = 7f;

        private static void PortalDoorway(Ctx c, Transform portal, string sceneName, Vector3 doorPos, int stencil)
        {
            GameObject root = new GameObject("Portal View (see-through doorway)");
            root.transform.SetParent(portal, false);
            root.transform.position = doorPos;

            // The invisible mask and the ripple overlay fill the doorway (posts are 2.4 m apart, the top bar starts at 3.2 m).
            GameObject mask = GameObject.CreatePrimitive(PrimitiveType.Quad);
            mask.name = "Doorway mask (invisible, writes the stencil)";
            Object.DestroyImmediate(mask.GetComponent<Collider>());
            mask.transform.SetParent(root.transform, false);
            mask.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            mask.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            mask.transform.localScale = new Vector3(2.4f, 3.2f, 1f);
            Renderer maskRenderer = mask.GetComponent<Renderer>();
            maskRenderer.sharedMaterial = c.k.portalMask;
            maskRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            GameObject ripple = GameObject.CreatePrimitive(PrimitiveType.Quad);
            ripple.name = "Doorway ripple (rings from the frame inward)";
            Object.DestroyImmediate(ripple.GetComponent<Collider>());
            ripple.transform.SetParent(root.transform, false);
            ripple.transform.localPosition = new Vector3(-0.03f, 1.6f, 0f);
            ripple.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            ripple.transform.localScale = new Vector3(2.4f, 3.2f, 1f);
            Renderer rippleRenderer = ripple.GetComponent<Renderer>();
            rippleRenderer.sharedMaterial = c.k.portalRipple;
            rippleRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            DKPortalView view = root.AddComponent<DKPortalView>();
            view.stencilRef = stencil;
            view.mask = maskRenderer;
            view.maskShader = Shader.Find("Design Kit/Portal Mask");
            view.interiorShader = Shader.Find("Design Kit/Portal Interior");
            view.interior = CopyRoom(sceneName, root.transform, doorPos);
            view.Refresh();
        }

        /// <summary>Look-only copy of a built room, placed behind the doorway. Null if the room is not built yet.</summary>
        private static Transform CopyRoom(string sceneName, Transform parent, Vector3 doorPos)
        {
            string path = ScenePath(sceneName);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) return null;

            Scene hub = SceneManager.GetActiveScene();
            Scene room = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            GameObject level = null;
            Vector3 start = new Vector3(-6f, 0f, -4f);
            foreach (GameObject go in room.GetRootGameObjects())
            {
                if (go.name == "--- LEVEL ---") level = go;
                DKStartPoint sp = go.GetComponentInChildren<DKStartPoint>(true);
                if (sp != null) start = sp.transform.position;
            }

            GameObject copy = null;
            if (level != null)
            {
                SceneManager.SetActiveScene(hub);
                copy = Object.Instantiate(level);
                SceneManager.MoveGameObjectToScene(copy, hub);
                copy.name = "Look-only copy · " + sceneName;
            }

            EditorSceneManager.CloseScene(room, true);
            SceneManager.SetActiveScene(hub);
            if (copy == null) return null;

            StripToMeshes(copy, start);
            copy.transform.SetParent(parent, true);
            copy.transform.position = doorPos + new Vector3(k_CopyDepth, 0f, 0f) - start;
            return copy.transform;
        }

        /// <summary>Keeps only mesh renderers near the room start. Everything else (scripts, colliders, sounds, particles, text) goes.</summary>
        private static void StripToMeshes(GameObject copy, Vector3 start)
        {
            // Whole objects that would draw outside the doorway or make noise.
            foreach (ParticleSystem ps in copy.GetComponentsInChildren<ParticleSystem>(true)) if (ps != null) Object.DestroyImmediate(ps.gameObject);
            foreach (TMPro.TMP_Text t in copy.GetComponentsInChildren<TMPro.TMP_Text>(true)) if (t != null) Object.DestroyImmediate(t.gameObject);

            // Scripts first (some require colliders or renderers), then physics, sound and animation.
            for (int pass = 0; pass < 3; pass++)
            {
                foreach (Component comp in copy.GetComponentsInChildren<Component>(true))
                {
                    if (comp == null || comp is Transform || comp is MeshFilter || comp is MeshRenderer || comp is SkinnedMeshRenderer) continue;
                    if (pass == 0 && !(comp is MonoBehaviour)) continue;
                    try { Object.DestroyImmediate(comp); } catch { /* removed in a later pass */ }
                }
            }

            // Only what you could see from the room start.
            foreach (Renderer r in copy.GetComponentsInChildren<Renderer>(true))
            {
                if (r == null) continue;
                Vector3 p = r.bounds.center;
                bool near = p.x > start.x - k_CopyBehind && p.x < start.x + k_CopyAhead && Mathf.Abs(p.z - start.z) < k_CopySide;
                // The long walkway starts behind the start point; keep it.
                if (!near && r.bounds.size.x < 30f)
                {
                    MeshFilter mf = r.GetComponent<MeshFilter>();
                    Object.DestroyImmediate(r);
                    if (mf != null) Object.DestroyImmediate(mf);
                }
            }

            foreach (Transform t in copy.GetComponentsInChildren<Transform>(true))
            {
                if (t != null) t.gameObject.isStatic = false;
            }
        }
    }
}
