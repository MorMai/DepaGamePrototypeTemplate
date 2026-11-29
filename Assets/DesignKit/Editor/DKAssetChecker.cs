using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// L4.1 – L4.3: checks a Meshy / Mixamo import against an Asset Spec:
    /// triangle budget, texture sizes, height (1 unit = 1 m), Humanoid rig, looping clips.
    /// Design Kit ▸ Check Selected Asset.
    /// </summary>
    public class DKAssetChecker : EditorWindow
    {
        private DKAssetSpecData m_Spec;
        private GameObject m_Target;
        private readonly List<KeyValuePair<bool, string>> m_Results = new List<KeyValuePair<bool, string>>();
        private Vector2 m_Scroll;

        [MenuItem("Design Kit/Check Selected Asset (L4 specs)", false, 50)]
        public static void Open()
        {
            DKAssetChecker w = GetWindow<DKAssetChecker>(false, "Asset Check", true);
            w.m_Target = Selection.activeGameObject;
            if (w.m_Spec == null) w.m_Spec = DKAssetFactory.Get().specCharacter;
            w.Run();
        }

        private void OnGUI()
        {
            DKEditorUI.Header(typeof(DKAssetSpecData), "Asset check");
            m_Spec = (DKAssetSpecData)EditorGUILayout.ObjectField("Spec", m_Spec, typeof(DKAssetSpecData), false);
            m_Target = (GameObject)EditorGUILayout.ObjectField("Model (asset or scene object)", m_Target, typeof(GameObject), true);
            if (GUILayout.Button("Check")) Run();
            if (m_Spec != null) DKEditorUI.ExplainBox(m_Spec.Explain());

            m_Scroll = EditorGUILayout.BeginScrollView(m_Scroll);
            for (int i = 0; i < m_Results.Count; i++)
            {
                EditorGUILayout.HelpBox(m_Results[i].Value, m_Results[i].Key ? MessageType.Info : MessageType.Warning);
            }

            EditorGUILayout.EndScrollView();
        }

        private void Pass(string s) { m_Results.Add(new KeyValuePair<bool, string>(true, "✓ " + s)); }
        private void Fail(string s) { m_Results.Add(new KeyValuePair<bool, string>(false, "✗ " + s)); }

        private void Run()
        {
            m_Results.Clear();
            if (m_Target == null || m_Spec == null)
            {
                Fail("Select a model and a spec.");
                return;
            }

            // Triangles
            int tris = 0;
            foreach (MeshFilter mf in m_Target.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh != null) tris += Triangles(mf.sharedMesh);
            }

            foreach (SkinnedMeshRenderer sm in m_Target.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (sm.sharedMesh != null) tris += Triangles(sm.sharedMesh);
            }

            string triText = tris + " triangles (budget " + m_Spec.minTriangles + "–" + m_Spec.maxTriangles + ")";
            if (tris > m_Spec.maxTriangles) Fail(triText + ": too heavy for real time. Reduce it (Meshy: lower polycount / remesh).");
            else if (tris < m_Spec.minTriangles) Fail(triText + ": lower than the budget. Fine for a prototype; check the silhouette.");
            else Pass(triText);

            // Textures
            HashSet<Texture> seen = new HashSet<Texture>();
            foreach (Renderer r in m_Target.GetComponentsInChildren<Renderer>(true))
            {
                foreach (Material m in r.sharedMaterials)
                {
                    if (m == null) continue;
                    foreach (string prop in m.GetTexturePropertyNames())
                    {
                        Texture t = m.GetTexture(prop);
                        if (t == null || !seen.Add(t)) continue;
                        int size = Mathf.Max(t.width, t.height);
                        string tt = "Texture '" + t.name + "' " + t.width + "×" + t.height + " (target " + m_Spec.minTextureSize + "–" + m_Spec.maxTextureSize + ")";
                        if (size > m_Spec.maxTextureSize || size < m_Spec.minTextureSize) Fail(tt);
                        else Pass(tt);
                    }
                }
            }

            if (seen.Count == 0) Fail("No textures found. Export with textures embedded (Meshy) or check the materials.");

            // Height (1 unit = 1 m)
            Bounds b = new Bounds(m_Target.transform.position, Vector3.zero);
            bool any = false;
            foreach (Renderer r in m_Target.GetComponentsInChildren<Renderer>(true))
            {
                if (!any) { b = r.bounds; any = true; }
                else b.Encapsulate(r.bounds);
            }

            if (any)
            {
                float h = b.size.y;
                float tol = m_Spec.expectedHeight * m_Spec.heightTolerancePercent / 100f;
                string ht = "Height " + h.ToString("0.00") + " m (expected ≈ " + m_Spec.expectedHeight + " m)";
                if (Mathf.Abs(h - m_Spec.expectedHeight) > tol) Fail(ht + ". Fix the import Scale Factor, or the scale in Meshy/Blender (1 unit = 1 m).");
                else Pass(ht);
                float pivotOffset = b.min.y - m_Target.transform.position.y;
                if (Mathf.Abs(pivotOffset) > 0.1f) Fail("Pivot is " + pivotOffset.ToString("0.00") + " m from the feet. Put the feet at the origin (L4.2 export check).");
                else Pass("Pivot at the feet");
            }

            // Rig & clips (model assets only)
            string path = AssetDatabase.GetAssetPath(m_Target);
            ModelImporter importer = string.IsNullOrEmpty(path) ? null : AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null)
            {
                if (m_Spec.requireHumanoidRig) Fail("Select the model ASSET (FBX) in the Project window to check the rig and clips.");
                return;
            }

            if (m_Spec.requireHumanoidRig)
            {
                if (importer.animationType == ModelImporterAnimationType.Human) Pass("Rig: Humanoid (can share animations)");
                else Fail("Rig is " + importer.animationType + ". Set Rig ▸ Animation Type ▸ Humanoid (L4.3).");
            }

            ModelImporterClipAnimation[] clips = importer.clipAnimations.Length > 0 ? importer.clipAnimations : importer.defaultClipAnimations;
            foreach (string needed in m_Spec.loopingClips)
            {
                bool found = false;
                foreach (ModelImporterClipAnimation c in clips)
                {
                    if (c.name.ToLowerInvariant().Contains(needed.ToLowerInvariant()))
                    {
                        found = true;
                        if (c.loopTime) Pass("Clip '" + c.name + "' loops");
                        else Fail("Clip '" + c.name + "' does not loop. Tick Loop Time (Mixamo: Loop on for Idle, Walk, Run).");
                    }
                }

                if (!found && clips.Length > 0) Fail("No clip named like '" + needed + "' in this file (fine if it is in another FBX).");
            }
        }

        private static int Triangles(Mesh mesh)
        {
            int count = 0;
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                count += (int)mesh.GetIndexCount(s) / 3;
            }

            return count;
        }
    }
}
